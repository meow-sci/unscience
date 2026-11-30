using System;

namespace MeowSci.CameraControllerOverrideLib.Runtime;

/// <summary>
/// Smooth bridge between two moving poses: a per-component cubic Hermite curve that matches
/// position and velocity at both ends, so speed and direction change continuously across a step
/// boundary even when the two steps meet at very different speeds.
/// </summary>
/// <remarks>
/// Tangents are limited with the Fritsch–Carlson condition: a component that keeps moving the
/// same way through the bridge (e.g. distance during a zoom-in) can never overshoot or reverse,
/// however large the speed mismatch. A component that genuinely turns round (e.g. +15° roll
/// followed by −15°) keeps its tangents and turns round smoothly.
/// </remarks>
public sealed class PoseBridge
{
    private readonly double[] _p0, _p1, _m0, _m1;

    /// <param name="from">Pose at the start of the bridge.</param>
    /// <param name="fromVelocity">Its velocity (per second).</param>
    /// <param name="to">Pose at the end of the bridge.</param>
    /// <param name="toVelocity">Its velocity (per second).</param>
    /// <param name="span">Bridge length in seconds.</param>
    public PoseBridge(CameraPose from, CameraPose fromVelocity, CameraPose to, CameraPose toVelocity, double span)
    {
        _p0 = from.ToComponents();
        _p1 = to.ToComponents();
        var v0 = fromVelocity.ToComponents();
        var v1 = toVelocity.ToComponents();
        _m0 = new double[_p0.Length];
        _m1 = new double[_p0.Length];
        for (int i = 0; i < _p0.Length; i++)
        {
            (double t0, double t1) = LimitTangents(_p1[i] - _p0[i], v0[i] * span, v1[i] * span);
            _m0[i] = t0;
            _m1[i] = t1;
        }
    }

    /// <summary>Pose at <paramref name="s"/> in [0, 1] along the bridge.</summary>
    public CameraPose Evaluate(double s)
    {
        s = Math.Clamp(s, 0.0, 1.0);
        double s2 = s * s, s3 = s2 * s;
        double h00 = 2 * s3 - 3 * s2 + 1, h10 = s3 - 2 * s2 + s, h01 = -2 * s3 + 3 * s2, h11 = s3 - s2;
        var c = new double[_p0.Length];
        for (int i = 0; i < c.Length; i++) c[i] = h00 * _p0[i] + h10 * _m0[i] + h01 * _p1[i] + h11 * _m1[i];
        return CameraPose.FromComponents(c);
    }

    /// <summary>Fritsch–Carlson limiting on tangents already scaled to the bridge span.</summary>
    private static (double, double) LimitTangents(double delta, double m0, double m1)
    {
        if (Math.Abs(delta) < 1e-12) return (m0, m1);
        double a = m0 / delta, b = m1 / delta;
        if (a < 0 || b < 0) return (m0, m1); // the component turns round: keep the real motion
        double r = a * a + b * b;
        if (r <= 9.0) return (m0, m1);
        double tau = 3.0 / Math.Sqrt(r);
        return (tau * m0, tau * m1);
    }
}
