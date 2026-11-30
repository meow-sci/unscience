using System;
using System.Collections.Generic;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.KsaAbstractions;

namespace MeowSci.CameraControllerOverrideLib.Runtime;

/// <summary>
/// A cutscene laid out on a time axis from a known start pose. Steps chain end-to-start, step
/// boundaries can be blended, and the optional return-to-start move is appended at the end.
/// Sampling is stateless: <see cref="Evaluate"/> may be called for any time in any order.
/// </summary>
/// <remarks>
/// Blending: around each continuous boundary a window of <see cref="CutsceneSettings.BlendSeconds"/>
/// is replaced by a <see cref="PoseBridge"/> (monotone-limited cubic Hermite) from the outgoing
/// step's pose/velocity at the window start to the incoming step's pose/velocity at the window
/// end. Position and velocity stay continuous even when the steps meet at very different speeds,
/// and a value moving one way (e.g. distance) never overshoots or reverses. A boundary that is a
/// deliberate cut (the next step starts somewhere else) is never blended.
/// </remarks>
public sealed class CutsceneTimeline
{
    private readonly struct Segment
    {
        public Segment(StepRuntime runtime, double start, int stepIndex)
        {
            Runtime = runtime;
            Start = start;
            StepIndex = stepIndex;
        }

        public StepRuntime Runtime { get; }
        public double Start { get; }
        public int StepIndex { get; }
        public double End => Start + Runtime.Duration;
    }

    /// <summary>A blended step boundary: <see cref="Bridge"/> spans boundary ± <see cref="HalfWindow"/>.</summary>
    private readonly struct Junction
    {
        public double HalfWindow { get; init; }
        public PoseBridge? Bridge { get; init; }
    }

    private readonly List<Segment> _segments = new();
    private readonly List<Junction> _junctions = new();
    private readonly CutsceneSettings _settings;
    private readonly CameraPose _returnTarget;

    /// <param name="steps">The cutscene's steps.</param>
    /// <param name="firstStep">Index of the first step to play ("play from here").</param>
    /// <param name="start">Pose playback starts from (normally the live camera).</param>
    /// <param name="scale">Distance unit (1 = metres, else the target radius).</param>
    public CutsceneTimeline(IReadOnlyList<CameraStep> steps, int firstStep, CameraPose start, double scale,
        CutsceneSettings settings)
    {
        _settings = settings;
        StartPose = start;
        double time = 0;
        var pose = start;
        for (int i = Math.Max(0, firstStep); i < steps.Count; i++)
        {
            var runtime = StepRuntime.Create(steps[i]);
            runtime.Begin(pose, scale);
            _segments.Add(new Segment(runtime, time, i));
            time += runtime.Duration;
            pose = runtime.EndPose;
        }
        StepsDuration = time;
        EndPose = pose;
        for (int i = 0; i + 1 < _segments.Count; i++) _junctions.Add(BuildJunction(_segments[i], _segments[i + 1]));

        ReturnsToStart = settings.ReturnToStart && !settings.HoldAtEnd && _segments.Count > 0;
        _returnTarget = CameraPose.NearestTurn(EndPose, StartPose);
        Duration = StepsDuration + (ReturnsToStart ? settings.ReturnDuration : 0);
    }

    public CameraPose StartPose { get; }
    public CameraPose EndPose { get; }
    public double StepsDuration { get; }
    /// <summary>Steps plus the return-to-start move, when enabled.</summary>
    public double Duration { get; }
    public bool ReturnsToStart { get; }
    public bool IsEmpty => _segments.Count == 0;

    public bool IsReturning(double time) => ReturnsToStart && time >= StepsDuration;

    /// <summary>Index (in the authored step list) of the step playing at <paramref name="time"/>, or -1 while returning.</summary>
    public int StepIndexAt(double time)
    {
        if (_segments.Count == 0 || IsReturning(time)) return -1;
        return _segments[SegmentAt(time)].StepIndex;
    }

    public CameraPose Evaluate(double time)
    {
        if (_segments.Count == 0) return StartPose;
        if (time >= StepsDuration)
        {
            if (!ReturnsToStart) return EndPose;
            double t = Math.Clamp((time - StepsDuration) / _settings.ReturnDuration, 0.0, 1.0);
            double eased = EasingHelper.ApplyEasing(t, _settings.ReturnEasing, _settings.ReturnPowerStart, _settings.ReturnPowerEnd);
            return CameraPose.Lerp(EndPose, _returnTarget, eased);
        }

        int index = SegmentAt(time);
        var segment = _segments[index];
        if (index + 1 < _segments.Count && time > segment.End - _junctions[index].HalfWindow)
            return Blend(index, time);
        if (index > 0 && time < segment.Start + _junctions[index - 1].HalfWindow)
            return Blend(index - 1, time);
        return segment.Runtime.Evaluate(time - segment.Start);
    }

    private int SegmentAt(double time)
    {
        for (int i = _segments.Count - 1; i > 0; i--)
            if (time >= _segments[i].Start) return i;
        return 0;
    }

    private CameraPose Blend(int junctionIndex, double time)
    {
        var junction = _junctions[junctionIndex];
        double windowStart = _segments[junctionIndex + 1].Start - junction.HalfWindow;
        return junction.Bridge!.Evaluate((time - windowStart) / (2.0 * junction.HalfWindow));
    }

    private Junction BuildJunction(Segment outgoing, Segment incoming)
    {
        var outRuntime = outgoing.Runtime;
        var inRuntime = incoming.Runtime;
        var outEnd = outRuntime.EndPose;
        var inStart = inRuntime.Evaluate(0);
        var aligned = CameraPose.NearestTurn(outEnd, inStart);

        double halfWindow = _settings.BlendSteps && outEnd.IsContinuousWith(aligned)
            ? Math.Min(_settings.BlendSeconds, Math.Min(outRuntime.Duration, inRuntime.Duration)) / 2.0
            : 0.0;
        if (halfWindow < 1e-4) return new Junction { HalfWindow = 0 };

        // Bridge from the outgoing step at (end - h) to the incoming one at (start + h), matching
        // both poses and velocities; the incoming side is shifted by whole turns to line up.
        var turnShift = aligned - inStart;
        double outAt = outRuntime.Duration - halfWindow;
        var bridge = new PoseBridge(
            outRuntime.Evaluate(outAt), Velocity(outRuntime, outAt),
            inRuntime.Evaluate(halfWindow) + turnShift, Velocity(inRuntime, halfWindow),
            2.0 * halfWindow);
        return new Junction { HalfWindow = halfWindow, Bridge = bridge };
    }

    /// <summary>Central-difference velocity of a step at <paramref name="seconds"/> (strictly inside the step).</summary>
    private static CameraPose Velocity(StepRuntime runtime, double seconds)
    {
        double eps = Math.Min(1e-3, Math.Min(seconds, runtime.Duration - seconds) / 2.0);
        return (runtime.Evaluate(seconds + eps) - runtime.Evaluate(seconds - eps)) * (1.0 / (2.0 * eps));
    }
}
