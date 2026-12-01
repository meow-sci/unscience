using System;
using System.Collections.Generic;
using System.Text.Json;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.CameraControllerOverrideLib.Persistence;
using MeowSci.CameraControllerOverrideLib.Runtime;
using MeowSci.KsaAbstractions;
using MeowSci.KsaAbstractions.Persistence;

/// <summary>Session-only preview speed: scales cutscene time uniformly and is never saved.</summary>
internal static class SpeedChecks
{
    public static void Run()
    {
        Check.Near(PlaybackClock.ClampSpeed(0.01), PlaybackClock.MinSpeed, 0, "speed clamps to the minimum");
        Check.Near(PlaybackClock.ClampSpeed(100), PlaybackClock.MaxSpeed, 0, "speed clamps to the maximum");
        Check.Near(PlaybackClock.ClampSpeed(double.NaN), 1, 0, "non-finite speed falls back to 1x");
        Check.Near(PlaybackClock.Advance(1, 0.5, 4, 100), 3, 1e-12, "4x advances four times the frame time");
        Check.Near(PlaybackClock.Advance(1, 0.5, 0.25, 100), 1.125, 1e-12, "0.25x advances a quarter");
        Check.Near(PlaybackClock.Advance(9, 1, 4, 10), 10, 0, "advance never passes the end");
        Check.Near(PlaybackClock.Advance(5, -1, 2, 10), 5, 0, "negative frame time never rewinds");

        // The same cutscene path at any speed: N× visits identical poses in 1/N of the frames.
        var zoom = CameraStep.CreateDefault(StepKind.Zoom);
        var orbit = CameraStep.CreateDefault(StepKind.Orbit);
        var tl = new CutsceneTimeline(new List<CameraStep> { zoom, orbit }, 0, Check.Pose(200, 10, 5), 1,
            new CutsceneSettings { ReturnToStart = true, ReturnDuration = 2 });
        foreach (double speed in new[] { 0.5, 2.0, 4.0 })
        {
            const double frame = 1.0 / 60;
            double normal = 0, scaled = 0;
            int frames = 0;
            while (scaled < tl.Duration)
            {
                scaled = PlaybackClock.Advance(scaled, frame, speed, tl.Duration);
                frames++;
                normal = Math.Min(frames * frame * speed, tl.Duration);
                Check.SamePose(tl.Evaluate(scaled), tl.Evaluate(normal), 1e-9, $"{speed}x follows the authored path");
            }
            Check.Near(frames * frame, tl.Duration / speed, frame + 1e-9, $"{speed}x takes 1/{speed} of the real time");
        }

        // Not part of any saved data: the cutscene, scene record and library carry no speed.
        string saved = JsonSerializer.Serialize(CameraSaveMapper.Capture(new Cutscene(), null), SaveJson.Options);
        Check.That(!saved.Contains("Speed", StringComparison.OrdinalIgnoreCase), "preview speed is never saved");
    }
}
