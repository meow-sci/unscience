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
        runtime.Begin(start, scale, isOpening: true); // explicit zoom starts apply to the opening step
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
        var orbitStart = PoseGeometry.ToVectors(start);
        var orbitEnd = PoseGeometry.ToVectors(orbitRun.EndPose);
        Check.Near(orbitRun.Evaluate(orbit.Duration / 2).Distance, 80, 1e-6, "orbit keeps distance");
        Check.Near((orbitEnd.Position - orbitStart.Position).Length(), 80 * Math.Sqrt(2), 1e-6, "orbit -90° travels a quarter circle");
        Check.Near(double3.Dot(orbitEnd.Position, orbitStart.Right), -80, 1e-6, "negative orbit moves the camera to its left");
        Check.Near(double3.Dot(orbitEnd.Forward, double3.Normalize(-orbitEnd.Position)), 1, 1e-9, "orbit keeps looking at the target");
        Check.Near(orbitRun.EndPose.Azimuth, -80, 1e-6, "level orbit sweeps frame azimuth");

        // Regression: camera on the frame's up axis must still travel around the target, not spin in place.
        foreach (double elevation in new[] { 89.9, -89.9, 71 })
        {
            var overhead = Check.Pose(50, -70, elevation, roll: 30);
            var spin = CameraStep.CreateDefault(StepKind.Orbit);
            spin.OrbitDegrees = 180;
            var spinRun = Begin(spin, overhead);
            double3 from = PoseGeometry.Position(overhead), to = PoseGeometry.Position(spinRun.EndPose);
            Check.Near((to - from).Length(), 100, 1e-3, $"orbit at elevation {elevation} crosses to the far side");
            Check.Near(PoseGeometry.Position(spinRun.Evaluate(spin.Duration / 2)).Length(), 50, 1e-3, "orbit stays on its circle");
        }

        var loopy = CameraStep.CreateDefault(StepKind.LoopyOrbit);
        var loopyRun = Begin(loopy, start);
        var flat = CameraStep.CreateDefault(StepKind.Orbit);
        (flat.OrbitDegrees, flat.Duration, flat.Easing) = (loopy.OrbitDegrees, loopy.Duration, loopy.Easing);
        var flatRun = Begin(flat, start);
        Check.Near(PoseGeometry.Position(loopyRun.EndPose), PoseGeometry.Position(flatRun.EndPose), 1e-6, "loopy ends on the orbit plane");
        bool waved = false;
        double3 axis = PoseGeometry.LevelUp(start.Azimuth, start.Elevation);
        for (double t = 0; t < loopy.Duration; t += 0.1)
        {
            double3 lp = PoseGeometry.Position(loopyRun.Evaluate(t)), fp = PoseGeometry.Position(flatRun.Evaluate(t));
            Check.Near(lp.Length(), 80, 1e-6, "loopy keeps distance");
            waved |= Math.Abs(double3.Dot(lp - fp, axis)) > 1;
        }
        Check.That(waved, "loopy waves across the orbit plane");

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
        MoveChecks();

        var group = new CameraStep { Kind = StepKind.Group };
        group.Children.Add(orbit.Clone());
        var groupZoom = CameraStep.CreateDefault(StepKind.Zoom);
        groupZoom.Duration = orbit.Duration * 2;
        groupZoom.EndDistance = 40;
        group.Children.Add(groupZoom);
        var groupRun = Begin(group, start);
        Check.Near(groupRun.Duration, groupZoom.Duration, 1e-9, "group lasts as long as its longest child");
        Check.Near(groupRun.EndPose.Azimuth, orbitRun.EndPose.Azimuth, 1e-6, "group keeps orbit change");
        Check.Near(groupRun.EndPose.Distance, 40, 1e-9, "group keeps zoom change");
    }

    /// <summary>Move: takes over from any pose (e.g. an unpredictable orbit end) and sets/changes values.</summary>
    private static void MoveChecks()
    {
        // An "unpredictable" end shot: off-axis azimuth, rolled and looking away.
        var odd = new CameraPose(double3.Zero, 73.4, 517.3, 22.6, 38, 12, -4);
        var move = CameraStep.CreateDefault(StepKind.Move);
        (move.MoveDistanceMode, move.MoveAzimuthMode, move.MoveElevationMode, move.MoveRollMode) =
            (MoveMode.Keep, MoveMode.Keep, MoveMode.Keep, MoveMode.Keep);
        Check.SamePose(Begin(move, odd).EndPose, odd, 0, "move with everything kept holds the shot");
        Check.SamePose(Begin(move, odd).Evaluate(0), odd, 0, "move starts exactly at the current camera");

        (move.MoveDistanceMode, move.MoveDistance) = (MoveMode.SetTo, 200);
        (move.MoveAzimuthMode, move.MoveAzimuth) = (MoveMode.SetTo, 180);
        (move.MoveElevationMode, move.MoveElevation) = (MoveMode.SetTo, -10);
        (move.MoveRollMode, move.MoveRoll) = (MoveMode.SetTo, 0);
        move.MoveLookAtTarget = true;
        var set = Begin(move, odd).EndPose;
        Check.Near(set.Distance, 200, 1e-9, "set distance");
        Check.Near(AngleMath.WrapDegrees(set.Azimuth - 180), 0, 1e-9, "set azimuth");
        Check.Near(set.Azimuth, 540, 1e-9, "set azimuth goes the short way from 517°");
        Check.Near(set.Elevation, -10, 1e-9, "set elevation");
        Check.Near(set.Roll, 0, 1e-9, "set roll levels the horizon");
        Check.That(set.LookYaw == 0 && set.LookPitch == 0, "look at target removes look-away");
        Check.Near(Begin(move, odd, scale: 3).EndPose.Distance, 600, 1e-9, "set distance uses the distance unit");

        (move.MoveDistanceMode, move.MoveDistance) = (MoveMode.ChangeBy, -50);
        (move.MoveAzimuthMode, move.MoveAzimuth) = (MoveMode.ChangeBy, 720);
        (move.MoveElevationMode, move.MoveElevation) = (MoveMode.ChangeBy, 10);
        (move.MoveRollMode, move.MoveRoll) = (MoveMode.ChangeBy, -38);
        move.MoveLookAtTarget = false;
        var changed = Begin(move, odd).EndPose;
        Check.Near(changed.Distance, 23.4, 1e-9, "change distance by a fixed amount");
        Check.Near(changed.Azimuth, 517.3 + 720, 1e-9, "change azimuth sweeps the full amount");
        Check.Near(changed.Elevation, 32.6, 1e-9, "change elevation");
        Check.Near(changed.Roll, 0, 1e-9, "change roll");
        Check.That(changed.LookYaw == 12 && changed.LookPitch == -4, "look-away kept unless asked");

        move.MoveDistance = -500;
        Check.Near(Begin(move, odd).EndPose.Distance, PoseGeometry.MinDistance, 1e-12, "distance change never passes through the target");
        move.MoveElevationMode = (MoveMode)7;
        Check.That(CutsceneValidator.Check(move) != null, "unknown move mode rejected");
        (move.MoveElevationMode, move.MoveDistanceMode, move.MoveDistance) = (MoveMode.Keep, MoveMode.SetTo, 0);
        Check.That(CutsceneValidator.Check(move) != null, "set distance below the minimum rejected");
    }
}
