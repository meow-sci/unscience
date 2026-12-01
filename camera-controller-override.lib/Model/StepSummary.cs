using System.Globalization;
using System.Linq;
using MeowSci.KsaAbstractions;

namespace MeowSci.CameraControllerOverrideLib.Model;

/// <summary>Compact one-line descriptions of steps for the sequence list.</summary>
public static class StepSummary
{
    /// <summary>e.g. "Zoom 4.0s · 100 → 30 · az 0° → 90° · Ease In-Out".</summary>
    /// <param name="isOpening">First step of the cutscene (the only one whose explicit start applies).</param>
    public static string Describe(CameraStep step, bool scaled, bool isOpening = false)
    {
        string unit = scaled ? "R" : " m";
        string head = step.Kind == StepKind.Snap
            ? StepKinds.DisplayName(step.Kind)
            : $"{StepKinds.DisplayName(step.Kind)} {F1(step.EffectiveDuration)}s";
        string body = step.Kind switch
        {
            StepKind.Zoom or StepKind.Spiral or StepKind.ZoomToOffset => DescribeZoom(step, unit, isOpening),
            StepKind.Orbit => $"{F0(step.OrbitDegrees)}°",
            StepKind.LoopyOrbit => $"{F0(step.OrbitDegrees)}° · wave ±{F0(step.LoopAmplitudeDegrees)}° / {F0(step.LoopIntervalDegrees)}°",
            StepKind.Pan => $"R {F1(step.PanRight)} U {F1(step.PanUp)} F {F1(step.PanForward)}{unit}",
            StepKind.Rotate => $"yaw {F0(step.YawDegrees)}° pitch {F0(step.PitchDegrees)}°",
            StepKind.Shake => $"{step.ShakeCount}× ±{F1(step.ShakeAmplitudeDegrees)}°",
            StepKind.Hold => "",
            StepKind.Group => string.Join(" + ", step.Children.Select(c => StepKinds.DisplayName(c.Kind))),
            StepKind.Move => DescribeMove(step, unit),
            StepKind.Snap => DescribeSnap(step, unit),
            _ => "",
        };
        string easing = step.Kind is StepKind.Group or StepKind.Hold or StepKind.Snap ? "" : $" · {EasingName(step.Easing)}";
        return body.Length == 0 ? head + easing : $"{head} · {body}{easing}";
    }

    private static string DescribeZoom(CameraStep step, string unit, bool isOpening)
    {
        bool explicitStart = isOpening && !step.StartFromCurrent;
        string start = explicitStart ? F1(step.StartDistance) : "current";
        string text = $"{start} → {F1(step.EndDistance)}{unit}";
        if (step.SetAngles)
        {
            string startAngles = explicitStart ? $"{F0(step.StartAzimuth)}°/{F0(step.StartElevation)}°" : "current";
            text += $" · {startAngles} → {F0(step.EndAzimuth)}°/{F0(step.EndElevation)}°";
        }
        if (step.Kind == StepKind.Spiral) text += $" · roll {F0(step.RollDegrees)}°";
        if (step.Kind == StepKind.ZoomToOffset) text += $" · focus ({F1(step.FocusX)}, {F1(step.FocusY)}, {F1(step.FocusZ)})";
        return text;
    }

    private static string DescribeSnap(CameraStep step, string unit)
    {
        string text = $"{F1(step.SnapDistance)}{unit} · az {F0(step.SnapAzimuth)}° el {F0(step.SnapElevation)}° · roll {F0(step.SnapRoll)}°";
        if (step.SnapLookYaw != 0 || step.SnapLookPitch != 0) text += $" · look {F0(step.SnapLookYaw)}°/{F0(step.SnapLookPitch)}°";
        if (step.SnapFocusX != 0 || step.SnapFocusY != 0 || step.SnapFocusZ != 0)
            text += $" · focus ({F1(step.SnapFocusX)}, {F1(step.SnapFocusY)}, {F1(step.SnapFocusZ)})";
        return text;
    }

    private static string DescribeMove(CameraStep step, string unit)
    {
        var parts = new System.Collections.Generic.List<string>();
        void Add(string name, MoveMode mode, string value, string suffix)
        {
            if (mode == MoveMode.SetTo) parts.Add($"{name} → {value}{suffix}");
            else if (mode == MoveMode.ChangeBy) parts.Add($"{name} {(value.StartsWith('-') ? "" : "+")}{value}{suffix}");
        }
        Add("dist", step.MoveDistanceMode, F1(step.MoveDistance), unit);
        Add("az", step.MoveAzimuthMode, F0(step.MoveAzimuth), "°");
        Add("el", step.MoveElevationMode, F0(step.MoveElevation), "°");
        Add("roll", step.MoveRollMode, F0(step.MoveRoll), "°");
        if (step.MoveLookAtTarget) parts.Add("look at target");
        return parts.Count == 0 ? "no change" : string.Join(" · ", parts);
    }

    /// <summary>Display names indexed by <see cref="EasingType"/>.</summary>
    public static readonly string[] EasingNames = { "Linear", "Ease In", "Ease Out", "Ease In-Out" };

    public static string EasingName(EasingType easing)
        => (int)easing >= 0 && (int)easing < EasingNames.Length ? EasingNames[(int)easing] : easing.ToString();

    private static string F0(double v) => v.ToString("0", CultureInfo.InvariantCulture);
    private static string F1(double v) => v.ToString("0.#", CultureInfo.InvariantCulture);
}
