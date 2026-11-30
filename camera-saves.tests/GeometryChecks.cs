using System;
using Brutal.Numerics;
using MeowSci.CameraControllerOverrideLib.Runtime;

/// <summary>Pose ↔ camera vector conventions and round trips.</summary>
internal static class GeometryChecks
{
    public static void Run()
    {
        // Convention: azimuth 0 = behind (-X), 90 = right side (-Y, frame Y is left), + elevation = above.
        Check.Near(PoseGeometry.Position(Check.Pose(10)), new double3(-10, 0, 0), 1e-9, "az 0 sits behind");
        Check.Near(PoseGeometry.Position(Check.Pose(10, 90)), new double3(0, -10, 0), 1e-9, "az 90 sits on the right");
        Check.That(PoseGeometry.Position(Check.Pose(10, 0, 30)).Z > 0, "positive elevation is above");

        var level = PoseGeometry.ToVectors(Check.Pose(10, 0, 30));
        Check.Near(double3.Dot(level.Forward, double3.Normalize(-level.Position)), 1, 1e-9, "un-deviated camera looks at the focus");
        Check.That(level.Up.Z > 0, "level camera keeps frame up");

        var rng = new Random(1234);
        for (int i = 0; i < 200; i++)
        {
            var pose = new CameraPose(
                new double3(rng.NextDouble() * 4 - 2, rng.NextDouble() * 4 - 2, rng.NextDouble() * 4 - 2),
                1 + rng.NextDouble() * 500, rng.NextDouble() * 720 - 360, rng.NextDouble() * 170 - 85,
                rng.NextDouble() * 340 - 170, rng.NextDouble() * 160 - 80, rng.NextDouble() * 160 - 80);
            var v = PoseGeometry.ToVectors(pose);
            Check.Near(v.Forward.Length(), 1, 1e-9, "forward is unit");
            Check.Near(double3.Dot(v.Forward, v.Up), 0, 1e-9, "forward ⟂ up");
            var back = PoseGeometry.FromCamera(v.Position, v.Forward, v.Right, pose.Focus, pose.Azimuth, pose.Roll);
            Check.SamePose(back, pose, 1e-6, $"round trip {i}");
        }
    }
}
