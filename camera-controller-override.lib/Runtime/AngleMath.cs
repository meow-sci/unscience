using System;
using Brutal.Numerics;

namespace MeowSci.CameraControllerOverrideLib.Runtime;

/// <summary>Small angle/vector helpers for cutscene math (degrees in, radians internally).</summary>
public static class AngleMath
{
    public const double DegToRad = Math.PI / 180.0;
    public const double RadToDeg = 180.0 / Math.PI;

    /// <summary>Wrap to (-180, 180].</summary>
    public static double WrapDegrees(double degrees)
    {
        double wrapped = degrees % 360.0;
        if (wrapped > 180.0) wrapped -= 360.0;
        else if (wrapped <= -180.0) wrapped += 360.0;
        return wrapped;
    }

    /// <summary>Rotate <paramref name="v"/> about unit <paramref name="axis"/> by <paramref name="degrees"/> (right-handed, Rodrigues).</summary>
    public static double3 Rotate(double3 v, double3 axis, double degrees)
    {
        double radians = degrees * DegToRad;
        double cos = Math.Cos(radians), sin = Math.Sin(radians);
        return v * cos + double3.Cross(axis, v) * sin + axis * (double3.Dot(axis, v) * (1.0 - cos));
    }

    /// <summary>Signed angle (degrees) from <paramref name="from"/> to <paramref name="to"/> about unit <paramref name="axis"/>.</summary>
    public static double SignedAngle(double3 from, double3 to, double3 axis)
        => Math.Atan2(double3.Dot(axis, double3.Cross(from, to)), double3.Dot(from, to)) * RadToDeg;

    /// <summary>Hermite smoothstep: zero slope at both ends, so blend weights never kink velocity.</summary>
    public static double SmoothStep(double t)
    {
        t = Math.Clamp(t, 0.0, 1.0);
        return t * t * (3.0 - 2.0 * t);
    }

    /// <summary>Normalize, or return <paramref name="fallback"/> for a near-zero vector.</summary>
    public static double3 NormalizeOr(double3 v, double3 fallback)
    {
        double length = v.Length();
        return length > 1e-12 ? v / length : fallback;
    }
}
