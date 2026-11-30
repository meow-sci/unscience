using System;
using Brutal.Numerics;

namespace MeowSci.CameraControllerOverrideLib.Runtime;

/// <summary>Camera vectors in the cutscene frame (unit X/Y/Z = frame axes).</summary>
public readonly record struct CameraVectors(double3 Position, double3 Forward, double3 Up)
{
    /// <summary>Camera right axis (KSA convention: right = forward × up, camera looks down local -Z).</summary>
    public double3 Right => double3.Cross(Forward, Up);
}

/// <summary>
/// Conversions between <see cref="CameraPose"/> and camera vectors, all in frame coordinates.
/// Azimuth 0 / elevation 0 puts the camera on the frame's -X axis looking along +X; positive
/// azimuth swings it counter-clockwise seen from +Z; positive elevation raises it toward +Z.
/// </summary>
public static class PoseGeometry
{
    /// <summary>Elevation is clamped just short of the poles so azimuth stays meaningful.</summary>
    public const double MaxElevation = 89.9;
    public const double MinDistance = 0.1;

    /// <summary>Unit direction from the camera toward the focus.</summary>
    public static double3 ViewDirection(double azimuth, double elevation)
    {
        double a = azimuth * AngleMath.DegToRad, e = ClampElevation(elevation) * AngleMath.DegToRad;
        return new double3(Math.Cos(e) * Math.Cos(a), Math.Cos(e) * Math.Sin(a), -Math.Sin(e));
    }

    /// <summary>Camera up for a level (un-rolled) look along <see cref="ViewDirection"/>.</summary>
    public static double3 LevelUp(double azimuth, double elevation)
    {
        double a = azimuth * AngleMath.DegToRad, e = ClampElevation(elevation) * AngleMath.DegToRad;
        return new double3(Math.Cos(a) * Math.Sin(e), Math.Sin(a) * Math.Sin(e), Math.Cos(e));
    }

    public static double3 Position(CameraPose pose)
        => pose.Focus - ViewDirection(pose.Azimuth, pose.Elevation) * Math.Max(MinDistance, pose.Distance);

    /// <summary>Full camera vectors: level look at the focus, then roll, then yaw/pitch deviation.</summary>
    public static CameraVectors ToVectors(CameraPose pose)
    {
        double3 f0 = ViewDirection(pose.Azimuth, pose.Elevation);
        double3 u1 = AngleMath.Rotate(LevelUp(pose.Azimuth, pose.Elevation), f0, pose.Roll);
        double3 r1 = double3.Cross(f0, u1);

        double yaw = pose.LookYaw * AngleMath.DegToRad;
        double3 f2 = f0 * Math.Cos(yaw) + r1 * Math.Sin(yaw);

        double pitch = Math.Clamp(pose.LookPitch, -MaxElevation, MaxElevation) * AngleMath.DegToRad;
        double3 f3 = f2 * Math.Cos(pitch) + u1 * Math.Sin(pitch);
        double3 u3 = u1 * Math.Cos(pitch) - f2 * Math.Sin(pitch);
        return new CameraVectors(Position(pose), f3, u3);
    }

    /// <summary>
    /// Inverse of <see cref="ToVectors"/>: the pose that reproduces a camera at
    /// <paramref name="position"/> with the given forward/right axes, looking around
    /// <paramref name="focus"/>. <paramref name="azimuthHint"/> unwraps azimuth (and replaces it at
    /// the poles) so captured poses stay continuous with earlier ones.
    /// </summary>
    public static CameraPose FromCamera(double3 position, double3 forward, double3 right, double3 focus,
        double azimuthHint = 0, double rollHint = 0)
    {
        var (distance, azimuth, elevation) = Spherical(position, focus, forward, azimuthHint);
        double3 f0 = ViewDirection(azimuth, elevation);

        // Undo yaw/pitch: the actual right axis is perpendicular to the rolled up vector u1.
        double3 u0 = LevelUp(azimuth, elevation);
        double3 u1 = AngleMath.NormalizeOr(double3.Cross(right, f0), u0);
        double roll = rollHint + AngleMath.WrapDegrees(AngleMath.SignedAngle(u0, u1, f0) - rollHint);
        double3 r1 = double3.Cross(f0, u1);
        double yaw = Math.Atan2(double3.Dot(forward, r1), double3.Dot(forward, f0)) * AngleMath.RadToDeg;
        double pitch = Math.Asin(Math.Clamp(double3.Dot(forward, u1), -1.0, 1.0)) * AngleMath.RadToDeg;

        return new CameraPose(focus, distance, azimuth, elevation, roll, yaw, pitch);
    }

    /// <summary>Pose of a camera at <paramref name="position"/> looking straight at <paramref name="focus"/>, keeping <paramref name="style"/>'s roll and look deviation.</summary>
    public static CameraPose LookingAt(double3 position, double3 focus, CameraPose style)
    {
        var (distance, azimuth, elevation) = Spherical(position, focus, double3.UnitX, style.Azimuth);
        return style with { Focus = focus, Distance = distance, Azimuth = azimuth, Elevation = elevation };
    }

    /// <summary>Distance and unwrapped azimuth/elevation of <paramref name="position"/> around <paramref name="focus"/>.</summary>
    private static (double Distance, double Azimuth, double Elevation) Spherical(double3 position, double3 focus,
        double3 fallbackDirection, double azimuthHint)
    {
        double3 toFocus = focus - position;
        double distance = Math.Max(MinDistance, toFocus.Length());
        double3 f0 = AngleMath.NormalizeOr(toFocus, AngleMath.NormalizeOr(fallbackDirection, double3.UnitX));
        double elevation = Math.Asin(Math.Clamp(-f0.Z, -1.0, 1.0)) * AngleMath.RadToDeg;
        double azimuth = Math.Abs(elevation) >= MaxElevation ? azimuthHint
            : azimuthHint + AngleMath.WrapDegrees(Math.Atan2(f0.Y, f0.X) * AngleMath.RadToDeg - azimuthHint);
        return (distance, azimuth, ClampElevation(elevation));
    }

    public static double ClampElevation(double elevation) => Math.Clamp(elevation, -MaxElevation, MaxElevation);
}
