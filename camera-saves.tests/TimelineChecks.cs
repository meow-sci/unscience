using System;
using System.Collections.Generic;
using Brutal.Numerics;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.CameraControllerOverrideLib.Runtime;
using MeowSci.KsaAbstractions;

/// <summary>Chaining, continuity, blending and end-of-cutscene behaviour.</summary>
internal static class TimelineChecks
{
    public static void Run()
    {
        var start = Check.Pose(100, 0, 10);
        var zoomIn = CameraStep.CreateDefault(StepKind.Zoom);
        (zoomIn.EndDistance, zoomIn.Duration, zoomIn.Easing) = (50, 3, EasingType.EaseIn);
        var orbit = CameraStep.CreateDefault(StepKind.Orbit);
        (orbit.OrbitDegrees, orbit.Duration, orbit.Easing) = (120, 4, EasingType.EaseOut);
        var steps = new List<CameraStep> { zoomIn, orbit };

        var hard = new CutsceneTimeline(steps, 0, start, 1, new CutsceneSettings { BlendSteps = false, ReturnToStart = false });
        Check.Near(hard.Duration, 7, 1e-9, "duration is the sum of steps");
        Check.SamePose(hard.Evaluate(3), hard.Evaluate(3 - 1e-9), 1e-6, "steps chain end-to-start");
        Check.Near(hard.EndPose.Distance, 50, 1e-9, "orbit continues at the zoom's end distance");
        double3 zoomEnd = PoseGeometry.Position(hard.Evaluate(3)), orbitEnd = PoseGeometry.Position(hard.EndPose);
        Check.Near(Math.Acos(double3.Dot(zoomEnd, orbitEnd) / (zoomEnd.Length() * orbitEnd.Length())) * 180 / Math.PI, 120, 1e-6,
            "orbit sweeps 120° around the target from the zoom's end");

        var blended = new CutsceneTimeline(steps, 0, start, 1, new CutsceneSettings { BlendSteps = true, BlendSeconds = 0.2, ReturnToStart = false });
        Check.SamePose(blended.EndPose, hard.EndPose, 1e-9, "blending does not change the end shot");
        Check.SamePose(blended.Evaluate(2.5), hard.Evaluate(2.5), 1e-12, "outside the blend window nothing changes");
        double hardKink = VelocityJump(hard, 3), smoothKink = VelocityJump(blended, 3);
        Check.That(hardKink > 1, $"unblended boundary kinks velocity ({hardKink:0.##})");
        Check.That(smoothKink < hardKink * 0.05, $"blended boundary is smooth ({smoothKink:0.###} vs {hardKink:0.##})");
        foreach (double edge in new[] { 2.9, 3.1 })
            Check.That(VelocityJump(blended, edge) < hardKink * 0.05, $"blend window edge {edge} is smooth");
        Check.That(MaxStep(blended, 2.8, 3.2) < 0.15, "blended position is continuous (≤ ~100 m/s, no jump)");

        SpeedMismatchRegression();

        // A later zoom's explicit start is ignored: it continues from the previous step (no mid-cutscene cut).
        var later = CameraStep.CreateDefault(StepKind.Zoom);
        (later.StartFromCurrent, later.StartDistance, later.EndDistance, later.Duration) = (false, 300, 280, 2);
        var continued = new CutsceneTimeline(new List<CameraStep> { zoomIn, later }, 0, start, 1,
            new CutsceneSettings { BlendSteps = false, ReturnToStart = false });
        Check.Near(continued.Evaluate(3.0).Distance, zoomIn.EndDistance, 1e-9, "a later zoom continues from the previous end");
        Check.Near(continued.EndPose.Distance, 280, 1e-9, "and still reaches its end distance");

        // The opening step may set its own start shot (a cut from the live camera at Play)...
        var opening = new CutsceneTimeline(new List<CameraStep> { later, zoomIn }, 0, start, 1,
            new CutsceneSettings { ReturnToStart = false });
        Check.Near(opening.Evaluate(0).Distance, 300, 1e-9, "opening zoom starts at its explicit start");
        // ...but "play from this step" starts from the live camera, ignoring it.
        var fromHere = new CutsceneTimeline(new List<CameraStep> { zoomIn, later }, 1, start, 1,
            new CutsceneSettings { ReturnToStart = false });
        Check.Near(fromHere.Evaluate(0).Distance, start.Distance, 1e-9, "play-from-step continues from the live camera");

        var returning = new CutsceneTimeline(steps, 0, start, 1, new CutsceneSettings { ReturnToStart = true, ReturnDuration = 2 });
        Check.Near(returning.Duration, 9, 1e-9, "return adds its duration");
        Check.That(returning.IsReturning(8) && returning.StepIndexAt(8) == -1, "return phase reported");
        Check.SamePose(returning.Evaluate(9), start with { Azimuth = 0 }, 1e-9, "return lands on the start pose");

        var holding = new CutsceneTimeline(steps, 0, start, 1, new CutsceneSettings { ReturnToStart = true, HoldAtEnd = true });
        Check.Near(holding.Duration, 7, 1e-9, "hold at end skips the return");
        Check.SamePose(holding.Evaluate(100), holding.EndPose, 0, "hold stays on the end pose");

        var fromSecond = new CutsceneTimeline(steps, 1, start, 1, new CutsceneSettings { ReturnToStart = false });
        Check.That(fromSecond.StepIndexAt(0) == 1 && Math.Abs(fromSecond.Duration - 4) < 1e-9, "play from a later step");
    }

    /// <summary>
    /// Regression: spiral 1,000,000 → 100,000 m (Ease In, +15° roll) then 100,000 → 200 m (Ease Out,
    /// −15° roll). The steps meet at ~900 km/s vs ~100 km/s; blending must never pull the camera
    /// back, through the target, or below the final distance, and must stay velocity-continuous.
    /// </summary>
    private static void SpeedMismatchRegression()
    {
        var a = CameraStep.CreateDefault(StepKind.Spiral);
        (a.StartFromCurrent, a.StartDistance, a.EndDistance, a.Duration, a.Easing, a.RollDegrees) = (false, 1_000_000, 100_000, 3, EasingType.EaseIn, 15);
        var b = CameraStep.CreateDefault(StepKind.Spiral);
        (b.StartFromCurrent, b.EndDistance, b.Duration, b.Easing, b.RollDegrees) = (true, 200, 3, EasingType.EaseOut, -15);
        var steps = new List<CameraStep> { a, b };
        foreach (double blendSeconds in new[] { 0.2, 1.0, CutsceneValidator.MaxBlendSeconds })
        {
            var tl = new CutsceneTimeline(steps, 0, Check.Pose(500, 0, 10), 1,
                new CutsceneSettings { BlendSteps = true, BlendSeconds = blendSeconds, ReturnToStart = false });
            double previous = double.MaxValue, maxRoll = double.MinValue;
            for (double t = 0; t <= tl.Duration + 1e-9; t += 1.0 / 240)
            {
                var pose = tl.Evaluate(t);
                Check.That(pose.Distance <= previous + 1e-6, $"blend {blendSeconds}s: zoom never backs off (t={t:F3}, {previous:F0} → {pose.Distance:F0})");
                Check.That(pose.Distance >= 200 - 1e-6, $"blend {blendSeconds}s: never closer than the end distance (t={t:F3})");
                previous = pose.Distance;
                maxRoll = Math.Max(maxRoll, pose.Roll);
            }
            Check.Near(tl.EndPose.Distance, 200, 1e-9, "settles at 200 m");
            Check.Near(tl.EndPose.Roll, 0, 1e-9, "roll comes back level");
            // A longer blend rounds off more of the roll peak; it must still tilt and never exceed it.
            double minPeak = blendSeconds <= 0.2 ? 14 : 5;
            Check.That(maxRoll > minPeak && maxRoll <= 15 + 1e-9, $"blend {blendSeconds}s: roll tilts then untilts ({maxRoll:F2}°)");
            double h = Math.Min(blendSeconds, 3) / 2;
            foreach (double edge in new[] { 3 - h, 3.0, 3 + h })
            {
                double before = DistanceRate(tl, edge - 2e-4), after = DistanceRate(tl, edge + 2e-4);
                Check.That(Math.Abs(after - before) < 0.02 * Math.Max(Math.Abs(before), Math.Abs(after)) + 1,
                    $"blend {blendSeconds}s: zoom speed continuous at {edge:F2}s ({before:F0} vs {after:F0} m/s)");
            }
        }
    }

    private static double DistanceRate(CutsceneTimeline timeline, double time)
        => (timeline.Evaluate(time + 1e-5).Distance - timeline.Evaluate(time - 1e-5).Distance) / 2e-5;

    /// <summary>Change in camera velocity across <paramref name="time"/> (m/s), from finite differences.</summary>
    private static double VelocityJump(CutsceneTimeline timeline, double time)
    {
        const double h = 1e-4;
        double3 p0 = Position(timeline, time - 2 * h), p1 = Position(timeline, time - h);
        double3 p2 = Position(timeline, time + h), p3 = Position(timeline, time + 2 * h);
        return ((p3 - p2) / h - (p1 - p0) / h).Length();
    }

    private static double MaxStep(CutsceneTimeline timeline, double from, double to)
    {
        double max = 0;
        for (double t = from; t < to; t += 0.001) max = Math.Max(max, (Position(timeline, t + 0.001) - Position(timeline, t)).Length());
        return max;
    }

    private static double3 Position(CutsceneTimeline timeline, double time) => PoseGeometry.Position(timeline.Evaluate(time));
}
