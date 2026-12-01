using System;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.KsaAbstractions;

namespace MeowSci.CameraControllerOverrideLib.Runtime;

/// <summary>
/// Playable form of a <see cref="CameraStep"/>. After <see cref="Begin"/> captures the pose the
/// step starts from, <see cref="Evaluate"/> is a pure function of time: no per-frame state, so the
/// timeline can sample ahead, bridge boundaries, pause and replay deterministically.
/// Contract: <c>Evaluate(0)</c> equals the pose handed to <see cref="Begin"/>, so every step
/// continues exactly from the previous one. Exceptions: the cutscene's opening step may define
/// an explicit start shot (a zoom with "From current camera" off), and a Snap is a deliberate,
/// zero-length cut to its own pose.
/// </summary>
public abstract class StepRuntime
{
    protected StepRuntime(CameraStep step)
    {
        Step = step;
        // A Snap is instantaneous (zero length); everything else has a positive duration.
        Duration = step.Kind == StepKind.Snap ? 0 : Math.Max(CutsceneValidator.MinDuration, step.EffectiveDuration);
    }

    public CameraStep Step { get; }
    public double Duration { get; }
    public CameraPose StartPose { get; private set; }

    /// <summary>True for the cutscene's first step (or a step inside a first-step group).</summary>
    protected bool IsOpening { get; private set; }

    /// <summary>Distance unit: 1 for metres, the target radius when the cutscene scales to target size.</summary>
    protected double Scale { get; private set; } = 1;

    /// <param name="start">Pose the step starts from (the previous step's end, or the live camera).</param>
    /// <param name="scale">Distance unit.</param>
    /// <param name="isOpening">Whether this is the cutscene's first step (may use an explicit start shot).</param>
    public void Begin(CameraPose start, double scale, bool isOpening = false)
    {
        StartPose = start;
        Scale = scale;
        IsOpening = isOpening;
        OnBegin(start);
    }

    /// <summary>Pose <paramref name="seconds"/> into the step (clamped to the step's span).</summary>
    public CameraPose Evaluate(double seconds)
    {
        if (Duration <= 0) return EvaluateAt(1.0, 1.0);
        double clamped = Math.Clamp(seconds, 0.0, Duration);
        double t = clamped / Duration;
        double eased = t >= 1.0 ? 1.0 : EasingHelper.ApplyEasing(t, Step.Easing, Step.PowerStart, Step.PowerEnd);
        return EvaluateAt(t, eased);
    }

    public CameraPose EndPose => Evaluate(Duration);

    protected virtual void OnBegin(CameraPose start) { }

    /// <param name="t">Linear progress 0..1.</param>
    /// <param name="eased">Eased progress 0..1.</param>
    protected abstract CameraPose EvaluateAt(double t, double eased);

    public static StepRuntime Create(CameraStep step) => step.Kind switch
    {
        StepKind.Zoom or StepKind.Spiral or StepKind.ZoomToOffset => new ZoomRuntime(step),
        StepKind.Orbit or StepKind.LoopyOrbit => new OrbitRuntime(step),
        StepKind.Pan => new PanRuntime(step),
        StepKind.Rotate or StepKind.Shake or StepKind.Hold => new LookRuntime(step),
        StepKind.Group => new GroupRuntime(step),
        StepKind.Move => new MoveRuntime(step),
        StepKind.Snap => new SnapRuntime(step),
        _ => throw new InvalidOperationException($"Unsupported camera step {step.Kind}."),
    };
}
