using System;

namespace MeowSci.CameraControllerOverrideLib.Model;

/// <summary>
/// Range checks shared by the step editor, scene-save restore and library loading. Every number
/// that reaches playback has passed through here.
/// </summary>
public static class CutsceneValidator
{
    public const int MaxSteps = 1024;
    public const int MaxGroupChildren = 128;
    public const int MaxGroupDepth = 8;
    public const int MaxNameLength = 64;
    public const double MinDuration = 0.05, MaxDuration = 3600;
    public const double MinDistance = 0.1, MaxDistance = 1e9;
    public const double MaxBlendSeconds = 2;

    /// <summary>First problem with <paramref name="step"/>, or null when it is playable.</summary>
    public static string? Check(CameraStep? step, int depth = 0)
    {
        if (step == null) return "Missing step.";
        if (!Enum.IsDefined(step.Kind)) return $"Unknown step kind {(int)step.Kind}.";
        if (!Enum.IsDefined(step.Easing)) return "Unknown easing.";
        if (!InRange(step.PowerStart, 0.1, 20) || !InRange(step.PowerEnd, 0.1, 20)) return "Easing power must be 0.1-20.";
        if (step.Children == null) return "Missing group children.";

        if (step.Kind == StepKind.Group)
        {
            if (depth >= MaxGroupDepth) return "Groups are nested too deeply.";
            if (step.Children.Count == 0 || step.Children.Count > MaxGroupChildren) return $"A group needs 1-{MaxGroupChildren} steps.";
            foreach (var child in step.Children)
            {
                if (child?.Kind == StepKind.Snap) return "Group: a Snap cannot be part of a group.";
                if (Check(child, depth + 1) is { } childError) return $"Group: {childError}";
            }
            return null;
        }

        if (step.Children.Count != 0) return "Only groups may contain steps.";
        if (step.Kind == StepKind.Snap) return CheckSnap(step);
        if (!InRange(step.Duration, MinDuration, MaxDuration)) return $"Duration must be {MinDuration}-{MaxDuration} s.";

        return step.Kind switch
        {
            StepKind.Zoom or StepKind.Spiral or StepKind.ZoomToOffset => CheckZoom(step),
            StepKind.Orbit => Finite(step.OrbitDegrees, 360000) ? null : "Orbit degrees out of range.",
            StepKind.LoopyOrbit => !Finite(step.OrbitDegrees, 360000) ? "Orbit degrees out of range."
                : !InRange(Math.Abs(step.LoopIntervalDegrees), 1, 360000) ? "Loop interval must be at least 1°."
                : !InRange(step.LoopAmplitudeDegrees, 0, 89) ? "Loop amplitude must be 0-89°." : null,
            StepKind.Pan => Finite(step.PanRight, MaxDistance) && Finite(step.PanUp, MaxDistance) && Finite(step.PanForward, MaxDistance)
                ? null : "Pan offset out of range.",
            StepKind.Rotate => Finite(step.YawDegrees, 3600) && InRange(step.PitchDegrees, -89, 89)
                ? null : "Yaw must be within ±3600° and pitch within ±89°.",
            StepKind.Shake => step.ShakeCount is < 1 or > 1000 ? "Shake count must be 1-1000."
                : !InRange(step.ShakeAmplitudeDegrees, 0, 45) ? "Shake amplitude must be 0-45°." : null,
            StepKind.Hold => null,
            StepKind.Move => CheckMove(step),
            _ => "Unsupported step.",
        };
    }

    private static string? CheckZoom(CameraStep step)
    {
        if (!step.StartFromCurrent && !InRange(step.StartDistance, MinDistance, MaxDistance))
            return $"Start distance must be {MinDistance}-{MaxDistance:G3}.";
        if (!InRange(step.EndDistance, MinDistance, MaxDistance))
            return $"End distance must be {MinDistance}-{MaxDistance:G3}.";
        if (!Finite(step.StartAzimuth, 36000) || !Finite(step.EndAzimuth, 36000)
            || !InRange(step.StartElevation, -90, 90) || !InRange(step.EndElevation, -90, 90))
            return "Azimuth must be within ±36000° and elevation within ±90°.";
        if (!Finite(step.RollDegrees, 360000)) return "Roll degrees out of range.";
        if (!Finite(step.FocusX, MaxDistance) || !Finite(step.FocusY, MaxDistance) || !Finite(step.FocusZ, MaxDistance))
            return "Focus offset out of range.";
        return null;
    }

    private static string? CheckSnap(CameraStep step)
    {
        if (!InRange(step.SnapDistance, MinDistance, MaxDistance)) return $"Distance must be {MinDistance}-{MaxDistance:G3}.";
        if (!Finite(step.SnapAzimuth, 36000) || !InRange(step.SnapElevation, -90, 90)) return "Azimuth must be within ±36000° and elevation within ±90°.";
        if (!Finite(step.SnapRoll, 36000)) return "Roll must be within ±36000°.";
        if (!Finite(step.SnapLookYaw, 3600) || !InRange(step.SnapLookPitch, -89, 89)) return "Look yaw must be within ±3600° and look pitch within ±89°.";
        if (!Finite(step.SnapFocusX, MaxDistance) || !Finite(step.SnapFocusY, MaxDistance) || !Finite(step.SnapFocusZ, MaxDistance))
            return "Focus offset out of range.";
        return null;
    }

    private static string? CheckMove(CameraStep step)
    {
        if (!Enum.IsDefined(step.MoveDistanceMode) || !Enum.IsDefined(step.MoveAzimuthMode)
            || !Enum.IsDefined(step.MoveElevationMode) || !Enum.IsDefined(step.MoveRollMode))
            return "Unknown move mode.";
        if (step.MoveDistanceMode == MoveMode.SetTo ? !InRange(step.MoveDistance, MinDistance, MaxDistance) : !Finite(step.MoveDistance, MaxDistance))
            return $"Distance must be {MinDistance}-{MaxDistance:G3} (or a change within ±{MaxDistance:G3}).";
        if (!Finite(step.MoveAzimuth, 36000)) return "Azimuth must be within ±36000°.";
        if (step.MoveElevationMode == MoveMode.SetTo ? !InRange(step.MoveElevation, -90, 90) : !Finite(step.MoveElevation, 180))
            return "Elevation must be within ±90° (or a change within ±180°).";
        if (!Finite(step.MoveRoll, 36000)) return "Roll must be within ±36000°.";
        return null;
    }

    /// <summary>First problem with <paramref name="settings"/>, or null.</summary>
    public static string? Check(CutsceneSettings? settings)
    {
        if (settings == null) return "Missing settings.";
        if (!Enum.IsDefined(settings.Frame)) return "Unknown reference frame.";
        if (!InRange(settings.BlendSeconds, 0, MaxBlendSeconds)) return $"Blend time must be 0-{MaxBlendSeconds * 1000:0} ms.";
        if (!InRange(settings.ReturnDuration, MinDuration, 600)) return "Return duration must be 0.05-600 s.";
        if (!Enum.IsDefined(settings.ReturnEasing)) return "Unknown return easing.";
        if (!InRange(settings.SettleDuration, 0, 600)) return "Settle duration must be 0-600 s.";
        if (!Enum.IsDefined(settings.SettleEasing)) return "Unknown settle easing.";
        if (!InRange(settings.SettlePowerStart, 0.1, 20) || !InRange(settings.SettlePowerEnd, 0.1, 20))
            return "Settle easing power must be 0.1-20.";
        if (!InRange(settings.ReturnPowerStart, 0.1, 20) || !InRange(settings.ReturnPowerEnd, 0.1, 20))
            return "Return easing power must be 0.1-20.";
        return null;
    }

    /// <summary>Throws <see cref="InvalidOperationException"/> unless <paramref name="cutscene"/> is fully playable.</summary>
    public static void Require(Cutscene? cutscene)
    {
        if (cutscene == null) throw new InvalidOperationException("Missing cutscene.");
        if (cutscene.Version != Cutscene.CurrentVersion) throw new InvalidOperationException($"Cutscene data version {cutscene.Version} is not {Cutscene.CurrentVersion}.");
        if (cutscene.Name == null || cutscene.Name.Length > MaxNameLength) throw new InvalidOperationException("Invalid cutscene name.");
        if (Check(cutscene.Settings) is { } settingsError) throw new InvalidOperationException(settingsError);
        if (cutscene.Steps == null || cutscene.Steps.Count > MaxSteps) throw new InvalidOperationException("Invalid step list.");
        RequireSteps(cutscene.Steps);
    }

    /// <summary>Throws unless every step is playable.</summary>
    public static void RequireSteps(System.Collections.Generic.IEnumerable<CameraStep> steps)
    {
        int index = 0;
        foreach (var step in steps)
        {
            index++;
            if (Check(step) is { } error) throw new InvalidOperationException($"Step {index}: {error}");
        }
    }

    private static bool InRange(double value, double min, double max) => double.IsFinite(value) && value >= min && value <= max;
    private static bool Finite(double value, double maxAbs) => double.IsFinite(value) && Math.Abs(value) <= maxAbs;
}
