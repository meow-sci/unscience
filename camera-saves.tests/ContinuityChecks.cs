using System;
using System.Collections.Generic;
using Brutal.Numerics;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.CameraControllerOverrideLib.Runtime;
using MeowSci.KsaAbstractions;

/// <summary>Every step continues exactly from the previous one; Snap is the only (deliberate) cut.</summary>
internal static class ContinuityChecks
{
    public static void Run()
    {
        var rng = new Random(4321);
        foreach (var kind in StepKinds.Addable)
        {
            if (kind == StepKind.Snap) continue;
            for (int i = 0; i < 100; i++)
            {
                // Random start poses, including near the frame's poles and with roll/look-away.
                var start = new CameraPose(new double3(rng.NextDouble() - 0.5, rng.NextDouble() - 0.5, rng.NextDouble() - 0.5),
                    1 + rng.NextDouble() * 1e5, rng.NextDouble() * 1440 - 720, i % 10 == 0 ? Math.CopySign(89.9, rng.NextDouble() - 0.5) : rng.NextDouble() * 178 - 89,
                    rng.NextDouble() * 720 - 360, rng.NextDouble() * 120 - 60, rng.NextDouble() * 120 - 60);
                var step = CameraStep.CreateDefault(kind);
                step.StartFromCurrent = false; // must be ignored when not the opening step
                var runtime = StepRuntime.Create(step);
                runtime.Begin(start, 1, isOpening: false);
                Check.SamePose(runtime.Evaluate(0), start, 1e-6, $"{kind} starts exactly where the previous step ended ({i})");
            }
        }

        // A group of every timed kind also starts exactly on the previous end.
        var group = new CameraStep { Kind = StepKind.Group };
        foreach (var kind in StepKinds.Addable) if (kind != StepKind.Snap) group.Children.Add(CameraStep.CreateDefault(kind));
        var any = Check.Pose(250, 33, 89.9, roll: 12, yaw: 4, pitch: -3);
        var groupRun = StepRuntime.Create(group);
        groupRun.Begin(any, 1);
        Check.SamePose(groupRun.Evaluate(0), any, 1e-6, "group starts exactly where the previous step ended");

        SnapChecks();
    }

    private static void SnapChecks()
    {
        var snap = CameraStep.CreateDefault(StepKind.Snap);
        (snap.SnapDistance, snap.SnapAzimuth, snap.SnapElevation, snap.SnapRoll, snap.SnapLookYaw, snap.SnapLookPitch) = (40, 120, -20, 30, 5, -2);
        (snap.SnapFocusX, snap.SnapFocusY, snap.SnapFocusZ) = (1, 0, 2);
        Check.That(CutsceneValidator.Check(snap) == null && snap.EffectiveDuration == 0, "snap is valid and instantaneous");
        var expected = new CameraPose(new double3(1, 0, 2), 40, 120, -20, 30, 5, -2);

        var orbit = CameraStep.CreateDefault(StepKind.Orbit);
        var hold = CameraStep.CreateDefault(StepKind.Hold);
        var start = Check.Pose(500, 0, 10);
        foreach (bool blend in new[] { false, true })
        {
            var tl = new CutsceneTimeline(new List<CameraStep> { hold, snap, orbit }, 0, start, 1,
                new CutsceneSettings { BlendSteps = blend, BlendSeconds = 1, ReturnToStart = false });
            Check.Near(tl.Duration, hold.Duration + orbit.Duration, 1e-9, "snap adds no time");
            Check.SamePose(tl.Evaluate(hold.Duration - 1e-6), start, 1e-9, $"before the snap the previous shot holds (blend {blend})");
            Check.SamePose(tl.Evaluate(hold.Duration), expected, 1e-6, $"the snap lands exactly (blend {blend})");
            Check.Near(PoseGeometry.Position(tl.Evaluate(hold.Duration + 0.5)).Length(), (PoseGeometry.Position(expected) - expected.Focus).Length() + 0, 50,
                "the next step continues from the snapped shot");
        }

        // Snap as the opening step: playback starts on an exact, reproducible shot.
        var opening = new CutsceneTimeline(new List<CameraStep> { snap, orbit }, 0, start, 1, new CutsceneSettings { ReturnToStart = false });
        Check.SamePose(opening.Evaluate(0), expected, 1e-6, "opening snap sets the starting shot");
        Check.Near(new CutsceneTimeline(new List<CameraStep> { snap, orbit }, 0, start, 3, new CutsceneSettings()).Evaluate(0).Distance, 120, 1e-9,
            "snap distance uses the distance unit");

        var editor = new CutsceneEditor();
        editor.StartGroup();
        bool rejected = false;
        try { editor.Add(snap.Clone()); } catch (InvalidOperationException) { rejected = true; }
        Check.That(rejected, "a snap cannot join a group");
    }
}
