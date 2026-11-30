using System;
using Brutal.Numerics;
using MeowSci.CameraControllerOverrideLib.Runtime;

/// <summary>"Leave camera at end": the nearest shot KSA's orbit camera can hold.</summary>
internal static class SettleChecks
{
    public static void Run()
    {
        // Orbit frame == cutscene frame, focus at the target: only roll and look-away change.
        var end = Check.Pose(30, 20, 15, roll: 45, yaw: 10, pitch: -5);
        var shot = OrbitSettle.NearestOrbitPose(end, double3.Zero, double3.UnitX, double3.UnitY, double3.UnitZ);
        Check.Near(PoseGeometry.Position(shot), PoseGeometry.Position(end), 1e-6, "settle keeps the camera position");
        Check.SamePose(shot, end with { Roll = 0, LookYaw = 0, LookPitch = 0 }, 1e-6, "settle removes roll and look-away only");
        Check.SamePose(OrbitSettle.Blend(end, shot, 0), end, 0, "settle starts at the cutscene end pose");
        Check.Near(OrbitSettle.Blend(end, shot, 0.5).Roll, 22.5, 1e-9, "roll eases back toward level");

        // A roll beyond a half turn settles the short way round.
        var spun = OrbitSettle.NearestOrbitPose(end with { Roll = 350 }, double3.Zero, double3.UnitX, double3.UnitY, double3.UnitZ);
        Check.Near(spun.Roll, 360, 1e-6, "settle takes the shortest roll");

        // Orbit reference frame rotated against the cutscene frame: the result is level in the orbit frame.
        double3 ox = double3.Normalize(new double3(0, 1, 1)), oz = double3.Normalize(new double3(0, -1, 1)), oy = double3.Cross(oz, ox);
        var tilted = OrbitSettle.NearestOrbitPose(end, double3.Zero, ox, oy, oz);
        var v = PoseGeometry.ToVectors(tilted);
        Check.Near(v.Position, PoseGeometry.Position(end), 1e-6, "tilted settle keeps the position");
        Check.Near(double3.Dot(v.Forward, double3.Normalize(-v.Position)), 1, 1e-9, "settled camera looks at the orbit focus");
        Check.Near(double3.Dot(v.Right, oz), 0, 1e-9, "settled camera is level in the orbit frame");
        Check.That(double3.Dot(v.Up, oz) > 0, "settled camera is upright in the orbit frame");

        // Off-centre cutscene focus settles onto the orbit focus without moving the camera.
        var offset = end with { Focus = new double3(0, 0, 3) };
        var refocused = OrbitSettle.NearestOrbitPose(offset, double3.Zero, double3.UnitX, double3.UnitY, double3.UnitZ);
        Check.Near(PoseGeometry.Position(refocused), PoseGeometry.Position(offset), 1e-6, "refocus keeps the camera position");
        Check.Near(refocused.Focus, double3.Zero, 1e-12, "refocus targets the orbit focus");
    }
}
