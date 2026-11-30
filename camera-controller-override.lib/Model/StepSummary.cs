using System.Globalization;
using System.Linq;
using MeowSci.KsaAbstractions;

namespace MeowSci.CameraControllerOverrideLib.Model;

/// <summary>Compact one-line descriptions of steps for the sequence list.</summary>
public static class StepSummary
{
    /// <summary>e.g. "Zoom 4.0s · 100 → 30 · az 0° → 90° · Ease In-Out".</summary>
    public static string Describe(CameraStep step, bool scaled)
    {
        string unit = scaled ? "R" : " m";
        string head = $"{StepKinds.DisplayName(step.Kind)} {F1(step.EffectiveDuration)}s";
        string body = step.Kind switch
        {
            StepKind.Zoom or StepKind.Spiral or StepKind.ZoomToOffset => DescribeZoom(step, unit),
            StepKind.Orbit => $"{F0(step.OrbitDegrees)}°",
            StepKind.LoopyOrbit => $"{F0(step.OrbitDegrees)}° · wave ±{F0(step.LoopAmplitudeDegrees)}° / {F0(step.LoopIntervalDegrees)}°",
            StepKind.Pan => $"R {F1(step.PanRight)} U {F1(step.PanUp)} F {F1(step.PanForward)}{unit}",
            StepKind.Rotate => $"yaw {F0(step.YawDegrees)}° pitch {F0(step.PitchDegrees)}°",
            StepKind.Shake => $"{step.ShakeCount}× ±{F1(step.ShakeAmplitudeDegrees)}°",
            StepKind.Hold => "",
            StepKind.Group => string.Join(" + ", step.Children.Select(c => StepKinds.DisplayName(c.Kind))),
            _ => "",
        };
        string easing = step.Kind is StepKind.Group or StepKind.Hold ? "" : $" · {EasingName(step.Easing)}";
        return body.Length == 0 ? head + easing : $"{head} · {body}{easing}";
    }

    private static string DescribeZoom(CameraStep step, string unit)
    {
        string start = step.StartFromCurrent ? "current" : F1(step.StartDistance);
        string text = $"{start} → {F1(step.EndDistance)}{unit}";
        if (step.SetAngles)
        {
            string startAngles = step.StartFromCurrent ? "current" : $"{F0(step.StartAzimuth)}°/{F0(step.StartElevation)}°";
            text += $" · {startAngles} → {F0(step.EndAzimuth)}°/{F0(step.EndElevation)}°";
        }
        if (step.Kind == StepKind.Spiral) text += $" · roll {F0(step.RollDegrees)}°";
        if (step.Kind == StepKind.ZoomToOffset) text += $" · focus ({F1(step.FocusX)}, {F1(step.FocusY)}, {F1(step.FocusZ)})";
        return text;
    }

    /// <summary>Display names indexed by <see cref="EasingType"/>.</summary>
    public static readonly string[] EasingNames = { "Linear", "Ease In", "Ease Out", "Ease In-Out" };

    public static string EasingName(EasingType easing)
        => (int)easing >= 0 && (int)easing < EasingNames.Length ? EasingNames[(int)easing] : easing.ToString();

    private static string F0(double v) => v.ToString("0", CultureInfo.InvariantCulture);
    private static string F1(double v) => v.ToString("0.#", CultureInfo.InvariantCulture);
}
