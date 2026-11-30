using System;
using Brutal.Numerics;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.CameraControllerOverrideLib.Runtime;
using MeowSci.KsaAbstractions;

/// <summary>Each step kind evaluated from a known start pose.</summary>
internal static class StepChecks
{
    private static StepRuntime Begin(CameraStep step, CameraPose start, double scale = 1)
    {
        Check.That(CutsceneValidator.Check(step) == null, $"{step.Kind} defaults validate: {CutsceneValidator.Check(step)}");
        var runtime = StepRuntime.Create(step);
        runtime.Begin(start, scale);
        return runtime;
    }

    public static void Run()
    {
        var start = Check.Pose(80, 10, 5);

        // Fixed distances regardless of duration.
        foreach (double duration in new[] { 1.0, 17.0 })
        {
            var zoom = CameraStep.CreateDefault(StepKind.Zoom);
            zoom.Duration = duration;
            zoom.StartFromCurrent = false;
            zoom.StartDistance = 120;
            zoom.EndDistance = 25;
            var run = Begin(zoom, start);
            Check.Near(run.Evaluate(0).Distance, 120, 1e-9, $"zoom starts at start distance ({duration}s)");
            Check.Near(run.EndPose.Distance, 25, 1e-9, $"zoom ends at end distance ({duration}s)");
            Check.Near(run.EndPose.Azimuth, 10, 1e-9, "zoom without angles keeps direction");
        }

        var fromCurrent = CameraStep.CreateDefault(StepKind.Zoom);
        fromCurrent.EndDistance = 200;
        var current = Begin(fromCurrent, start);
        Check.SamePose(current.Evaluate(0), start, 1e-9, "start-from-current starts at the live pose");
        Check.Near(current.EndPose.Distance, 200, 1e-9, "zoom out to end distance");
        Check.Near(Begin(fromCurrent, start, scale: 4).EndPose.Distance, 800, 1e-9, "target-radius unit scales distance");

        var angles = CameraStep.CreateDefault(StepKind.Zoom);
        angles.StartFromCurrent = false;
        angles.SetAngles = true;
        (angles.StartAzimuth, angles.StartElevation, angles.EndAzimuth, angles.EndElevation) = (0, 10, 360, 40);
        var sweep = Begin(angles, start);
        Check.Near(sweep.Evaluate(0).Azimuth, 0, 1e-9, "explicit start azimuth");
        Check.Near(sweep.EndPose.Azimuth, 360, 1e-9, "explicit sweep goes the full typed turn");
        Check.Near(sweep.EndPose.Elevation, 40, 1e-9, "end elevation");

        angles.StartFromCurrent = true;
        angles.EndAzimuth = 350;
        Check.Near(Begin(angles, start).EndPose.Azimuth, -10, 1e-9, "from current takes the short way round");

        var spiral = CameraStep.CreateDefault(StepKind.Spiral);
        spiral.RollDegrees = 270;
        Check.Near(Begin(spiral, start).EndPose.Roll, 270, 1e-9, "spiral rolls");

        var offset = CameraStep.CreateDefault(StepKind.ZoomToOffset);
        (offset.FocusX, offset.FocusY, offset.FocusZ) = (1, 2, 3);
        Check.Near(Begin(offset, start, 2).EndPose.Focus, new double3(2, 4, 6), 1e-9, "focus offset scaled");

        var orbit = CameraStep.CreateDefault(StepKind.Orbit);
        orbit.OrbitDegrees = -90;
        var orbitRun = Begin(orbit, start);
        Check.Near(orbitRun.EndPose.Azimuth, -80, 1e-9, "orbit sweeps azimuth");
        Check.Near(orbitRun.Evaluate(orbit.Duration / 2).Distance, 80, 1e-9, "orbit keeps distance");

        var loopy = CameraStep.CreateDefault(StepKind.LoopyOrbit);
        var loopyRun = Begin(loopy, start);
        Check.Near(loopyRun.EndPose.Elevation, start.Elevation, 1e-9, "loopy ends level");
        bool waved = false;
        for (double t = 0; t < loopy.Duration; t += 0.1) waved |= Math.Abs(loopyRun.Evaluate(t).Elevation - start.Elevation) > 1;
        Check.That(waved, "loopy waves elevation");

        var pan = CameraStep.CreateDefault(StepKind.Pan);
        (pan.PanRight, pan.PanUp, pan.PanForward) = (10, 0, 0);
        var axes = PoseGeometry.ToVectors(start);
        var panned = PoseGeometry.ToVectors(Begin(pan, start).EndPose);
        Check.Near(panned.Position, axes.Position + axes.Right * 10, 1e-6, "pan moves along camera right");
        Check.Near(double3.Dot(panned.Forward, double3.Normalize(-panned.Position)), 1, 1e-9, "pan keeps looking at focus");

        var rotate = CameraStep.CreateDefault(StepKind.Rotate);
        (rotate.YawDegrees, rotate.PitchDegrees) = (30, -10);
        var rotated = Begin(rotate, start).EndPose;
        Check.That(rotated.LookYaw == 30 && rotated.LookPitch == -10 && rotated.Distance == 80, "rotate turns the view only");

        var shake = CameraStep.CreateDefault(StepKind.Shake);
        shake.Easing = EasingType.EaseInOut;
        var shakeRun = Begin(shake, start);
        Check.SamePose(shakeRun.EndPose, start, 1e-9, "shake settles on the original view");
        Check.That(Math.Abs(shakeRun.Evaluate(shake.Duration * 0.37).LookYaw) > 0.1, "shake moves mid-way");

        Check.SamePose(Begin(CameraStep.CreateDefault(StepKind.Hold), start).EndPose, start, 0, "hold holds");

        var group = new CameraStep { Kind = StepKind.Group };
        group.Children.Add(orbit.Clone());
        var groupZoom = CameraStep.CreateDefault(StepKind.Zoom);
        groupZoom.Duration = orbit.Duration * 2;
        groupZoom.EndDistance = 40;
        group.Children.Add(groupZoom);
        var groupRun = Begin(group, start);
        Check.Near(groupRun.Duration, groupZoom.Duration, 1e-9, "group lasts as long as its longest child");
        Check.Near(groupRun.EndPose.Azimuth, -80, 1e-9, "group keeps orbit change");
        Check.Near(groupRun.EndPose.Distance, 40, 1e-9, "group keeps zoom change");
    }
}
