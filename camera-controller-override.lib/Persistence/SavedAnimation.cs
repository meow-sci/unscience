using System;
using System.Collections.Generic;
using System.Linq;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.KsaAbstractions;

namespace MeowSci.CameraControllerOverrideLib.Persistence;

/// <summary>
/// Pre-cutscene (speed-based keyframe) recipe as stored in older scene saves. Read-only: kept
/// so existing saves migrate into <see cref="CameraStep"/>s. Property names are the saved JSON
/// contract and must not change.
/// </summary>
public sealed class SavedAnimation
{
    /// <summary>Old zoom recipes moved "speed × duration" metres from wherever the camera was. Migration assumes this start distance.</summary>
    public const double AssumedLegacyStartDistance = 100;

    public string Kind { get; set; } = "";
    public double Duration { get; set; }
    public EasingType Easing { get; set; }
    public double PowerStart { get; set; } = 3;
    public double PowerEnd { get; set; } = 3;
    public double[] Parameters { get; set; } = Array.Empty<double>();
    public SavedAnimation[] Children { get; set; } = Array.Empty<SavedAnimation>();

    /// <summary>
    /// Convert to a cutscene step. Lossy conversions (speed-based zooms, metre loop amplitudes,
    /// fractional shake cycles) add a line to <paramref name="warnings"/>.
    /// </summary>
    public CameraStep ToStep(List<string> warnings, int depth = 0)
    {
        if (depth > CutsceneValidator.MaxGroupDepth || Parameters == null || Children == null
            || Children.Length > CutsceneValidator.MaxGroupChildren || Parameters.Any(p => !double.IsFinite(p))
            || !double.IsFinite(Duration) || Duration < 0 || !Enum.IsDefined(Easing)
            || !double.IsFinite(PowerStart) || !double.IsFinite(PowerEnd) || PowerStart <= 0 || PowerEnd <= 0)
            throw new InvalidOperationException("Invalid camera animation recipe.");

        if (Kind == "group")
        {
            var group = new CameraStep { Kind = StepKind.Group };
            group.Children.AddRange(Children.Select(c => c.ToStep(warnings, depth + 1)));
            return group;
        }

        var p = Parameters;
        var step = new CameraStep
        {
            Duration = Math.Max(CutsceneValidator.MinDuration, Duration),
            Easing = Easing,
            PowerStart = Math.Clamp(PowerStart, 0.1, 20),
            PowerEnd = Math.Clamp(PowerEnd, 0.1, 20),
        };
        switch (Kind, p.Length)
        {
            case ("zoom-in", 1): Zoom(step, StepKind.Zoom, -p[0], warnings); break;
            case ("zoom-out", 1): Zoom(step, StepKind.Zoom, p[0], warnings); break;
            case ("zoom-offset", 4):
                Zoom(step, StepKind.ZoomToOffset, -p[0], warnings);
                // Old offsets were raw ECL metres; the closest target-relative reading is frame axes.
                (step.FocusX, step.FocusY, step.FocusZ) = (p[1], p[2], p[3]);
                break;
            case ("spiral-in", 2): Zoom(step, StepKind.Spiral, -p[0], warnings); step.RollDegrees = p[1]; break;
            case ("spiral-out", 2): Zoom(step, StepKind.Spiral, p[0], warnings); step.RollDegrees = p[1]; break;
            case ("orbit", 1): step.Kind = StepKind.Orbit; step.OrbitDegrees = p[0]; break;
            case ("loopy", 3) when p[1] != 0:
                step.Kind = StepKind.LoopyOrbit;
                step.OrbitDegrees = p[0];
                step.LoopIntervalDegrees = Math.Abs(p[1]) < 1 ? Math.CopySign(1, p[1]) : p[1];
                // Old amplitude was metres; convert as seen from the assumed distance.
                step.LoopAmplitudeDegrees = Math.Clamp(Math.Atan2(Math.Abs(p[2]), AssumedLegacyStartDistance) * 180 / Math.PI, 0, 89);
                warnings.Add($"Loopy orbit amplitude {p[2]:0.#} m converted to {step.LoopAmplitudeDegrees:0.#}° (as seen from {AssumedLegacyStartDistance} m).");
                break;
            case ("shake", 3) when p[0] >= 1 && p[0] <= 100000 && p[0] == Math.Truncate(p[0]):
                step.Kind = StepKind.Shake;
                double cycles = p[0] * p[2];
                step.ShakeCount = (int)Math.Clamp(Math.Round(cycles), 1, 1000);
                step.ShakeAmplitudeDegrees = Math.Clamp(p[1], 0, 45);
                if (Math.Abs(cycles - step.ShakeCount) > 1e-9) warnings.Add($"Shake of {cycles:0.##} cycles rounded to {step.ShakeCount}.");
                break;
            case ("pan", 3):
                step.Kind = StepKind.Pan;
                (step.PanRight, step.PanUp, step.PanForward) = (p[0], p[1], p[2]);
                break;
            case ("rotate", 2):
                step.Kind = StepKind.Rotate;
                step.YawDegrees = p[0];
                step.PitchDegrees = Math.Clamp(p[1], -89, 89);
                break;
            default:
                throw new InvalidOperationException($"Invalid or unsupported camera recipe '{Kind}'.");
        }
        return step;
    }

    /// <summary>Old zooms were "speed m/s × duration"; new ones are fixed distances.</summary>
    private void Zoom(CameraStep step, StepKind kind, double signedSpeed, List<string> warnings)
    {
        double delta = signedSpeed * Duration;
        step.Kind = kind;
        step.StartFromCurrent = true;
        step.SetAngles = false;
        step.EndDistance = Math.Max(1, AssumedLegacyStartDistance + delta);
        warnings.Add($"{StepKinds.DisplayName(kind)} '{Kind}' ({Math.Abs(signedSpeed):0.#} m/s) converted to a fixed end distance of "
            + $"{step.EndDistance:0.#} m assuming a {AssumedLegacyStartDistance} m start; review it.");
    }
}
