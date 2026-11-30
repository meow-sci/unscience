using System;
using Brutal.Numerics;

namespace MeowSci.CameraControllerOverrideLib.Runtime;

/// <summary>
/// Camera pose in the cutscene frame, relative to the follow target. The camera sits at
/// <see cref="Distance"/> from <see cref="Focus"/> at the given azimuth/elevation and looks at the
/// focus, then rolls around its line of sight and turns by the look deviation.
/// </summary>
/// <remarks>
/// Every component is a plain number (angles in unwrapped degrees), so poses blend, extrapolate
/// and compose component-wise without wrap-around or quaternion artefacts.
/// </remarks>
public readonly record struct CameraPose(
    double3 Focus, double Distance, double Azimuth, double Elevation,
    double Roll, double LookYaw, double LookPitch)
{
    public static CameraPose operator +(CameraPose a, CameraPose b) => new(
        a.Focus + b.Focus, a.Distance + b.Distance, a.Azimuth + b.Azimuth, a.Elevation + b.Elevation,
        a.Roll + b.Roll, a.LookYaw + b.LookYaw, a.LookPitch + b.LookPitch);

    public static CameraPose operator -(CameraPose a, CameraPose b) => new(
        a.Focus - b.Focus, a.Distance - b.Distance, a.Azimuth - b.Azimuth, a.Elevation - b.Elevation,
        a.Roll - b.Roll, a.LookYaw - b.LookYaw, a.LookPitch - b.LookPitch);

    public static CameraPose operator *(CameraPose a, double s) => new(
        a.Focus * s, a.Distance * s, a.Azimuth * s, a.Elevation * s, a.Roll * s, a.LookYaw * s, a.LookPitch * s);

    public static CameraPose Lerp(CameraPose a, CameraPose b, double t) => a + (b - a) * t;

    /// <summary>Flatten to [focus x, y, z, distance, azimuth, elevation, roll, yaw, pitch].</summary>
    public double[] ToComponents()
        => new[] { Focus.X, Focus.Y, Focus.Z, Distance, Azimuth, Elevation, Roll, LookYaw, LookPitch };

    /// <summary>Inverse of <see cref="ToComponents"/>.</summary>
    public static CameraPose FromComponents(double[] c)
        => new(new double3(c[0], c[1], c[2]), c[3], c[4], c[5], c[6], c[7], c[8]);

    /// <summary>
    /// Shortest-way variant of <paramref name="target"/> as seen from <paramref name="from"/>:
    /// azimuth and roll are shifted by whole turns so interpolating never spins the long way.
    /// </summary>
    public static CameraPose NearestTurn(CameraPose from, CameraPose target) => target with
    {
        Azimuth = from.Azimuth + AngleMath.WrapDegrees(target.Azimuth - from.Azimuth),
        Roll = from.Roll + AngleMath.WrapDegrees(target.Roll - from.Roll),
        LookYaw = from.LookYaw + AngleMath.WrapDegrees(target.LookYaw - from.LookYaw),
    };

    /// <summary>
    /// True when the two poses describe the same shot (used to tell a continuous step boundary
    /// from a deliberate cut). Tolerances are relative for distance/focus, absolute for angles.
    /// </summary>
    public bool IsContinuousWith(CameraPose other)
    {
        double scale = Math.Max(1.0, Math.Max(Distance, other.Distance));
        const double angleTolerance = 0.05;
        return Math.Abs(Distance - other.Distance) <= 1e-3 * scale
            && (Focus - other.Focus).Length() <= 1e-3 * scale
            && Math.Abs(Azimuth - other.Azimuth) <= angleTolerance
            && Math.Abs(Elevation - other.Elevation) <= angleTolerance
            && Math.Abs(Roll - other.Roll) <= angleTolerance
            && Math.Abs(LookYaw - other.LookYaw) <= angleTolerance
            && Math.Abs(LookPitch - other.LookPitch) <= angleTolerance;
    }
}
