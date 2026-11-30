using System;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.KsaAbstractions;

namespace MeowSci.CameraControllerOverrideLib.Runtime;

/// <summary>
/// Playable form of a <see cref="CameraStep"/>. After <see cref="Begin"/> captures the pose the
/// step starts from, <see cref="Evaluate"/> is a pure function of time: no per-frame state, so the
/// timeline can sample ahead, extrapolate across boundaries, pause and replay deterministically.
/// </summary>
public abstract class StepRuntime
{
    protected StepRuntime(CameraStep step)
    {
        Step = step;
        Duration = Math.Max(CutsceneValidator.MinDuration, step.EffectiveDuration);
    }

    public CameraStep Step { get; }
    public double Duration { get; }
    public CameraPose StartPose { get; private set; }

    /// <summary>Distance unit: 1 for metres, the target radius when the cutscene scales to target size.</summary>
    protected double Scale { get; private set; } = 1;

    public void Begin(CameraPose start, double scale)
    {
        StartPose = start;
        Scale = scale;
        OnBegin(start);
    }

    /// <summary>Pose <paramref name="seconds"/> into the step (clamped to the step's span).</summary>
    public CameraPose Evaluate(double seconds)
    {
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
        _ => throw new InvalidOperationException($"Unsupported camera step {step.Kind}."),
    };
}
