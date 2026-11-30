using System;
using Brutal.Numerics;

namespace MeowSci.CameraControllerOverrideLib.Runtime;

/// <summary>
/// The stock orbit camera can only look straight at its focus with its up vector level in its own
/// reference frame (no roll, no look-away). These helpers find the closest such shot to a cutscene
/// pose, so "leave camera at end" can ease into it before handing control back without a snap.
/// </summary>
public static class OrbitSettle
{
    /// <summary>
    /// Pose (in the cutscene frame) of a camera at the same position as <paramref name="pose"/>,
    /// looking at <paramref name="orbitFocus"/> the way KSA's orbit camera would.
    /// </summary>
    /// <param name="orbitX">Orbit reference frame X axis, expressed in the cutscene frame.</param>
    /// <param name="orbitY">Orbit reference frame Y axis, expressed in the cutscene frame.</param>
    /// <param name="orbitZ">Orbit reference frame Z (up) axis, expressed in the cutscene frame.</param>
    public static CameraPose NearestOrbitPose(CameraPose pose, double3 orbitFocus, double3 orbitX, double3 orbitY, double3 orbitZ)
    {
        double3 position = PoseGeometry.Position(pose);
        double3 forward = AngleMath.NormalizeOr(orbitFocus - position, PoseGeometry.ViewDirection(pose.Azimuth, pose.Elevation));

        // KSA orbit look = (cosE·cosA, cosE·sinA, sinE) in its frame; up = (-cosA·sinE, -sinA·sinE, cosE).
        double lx = double3.Dot(forward, orbitX), ly = double3.Dot(forward, orbitY), lz = double3.Dot(forward, orbitZ);
        double elevation = Math.Asin(Math.Clamp(lz, -1.0, 1.0));
        double azimuth = Math.Atan2(ly, lx);
        double3 up = orbitX * (-Math.Cos(azimuth) * Math.Sin(elevation))
            + orbitY * (-Math.Sin(azimuth) * Math.Sin(elevation))
            + orbitZ * Math.Cos(elevation);
        double3 right = AngleMath.NormalizeOr(double3.Cross(forward, up), double3.UnitY);

        var nearest = PoseGeometry.FromCamera(position, forward, right, orbitFocus, pose.Azimuth, pose.Roll);
        return CameraPose.NearestTurn(pose, nearest);
    }

    /// <summary>Settle pose at eased progress <paramref name="eased"/> (0 = cutscene end, 1 = orbit shot).</summary>
    public static CameraPose Blend(CameraPose end, CameraPose orbitShot, double eased) => CameraPose.Lerp(end, orbitShot, eased);
}
