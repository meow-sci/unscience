using System;
using Brutal.ImGuiApi;
using MeowSci.CameraControllerOverrideLib.Game;
using MeowSci.CameraControllerOverrideLib.Model;

namespace MeowSci.CameraControllerOverrideLib.UI;

/// <summary>Kind-specific editor rows for a draft <see cref="CameraStep"/> (rendered inside a form table).</summary>
internal static class StepFields
{
    /// <summary>Largest distance/offset the editor accepts (the validator allows more for saved data).</summary>
    private const double MaxDistance = 1e8;

    public static void Render(CameraStep step, CutsceneSettings settings, ref string? captureError)
    {
        string unit = settings.ScaleToTargetSize ? "R" : "m";
        switch (step.Kind)
        {
            case StepKind.Zoom:
            case StepKind.Spiral:
            case StepKind.ZoomToOffset:
                RenderZoom(step, settings, unit, ref captureError);
                break;
            case StepKind.Orbit:
                Fields.Row("Orbit (°)", "Degrees around the target. Positive moves the camera to its right, negative to its left.");
                Double("##orbit", step, s => s.OrbitDegrees, (s, v) => s.OrbitDegrees = v, 1f, -36000, 36000, "%.0f");
                break;
            case StepKind.LoopyOrbit:
                Fields.Row("Orbit (°)", "Degrees around the target. Positive moves the camera to its right, negative to its left.");
                Double("##orbit", step, s => s.OrbitDegrees, (s, v) => s.OrbitDegrees = v, 1f, -36000, 36000, "%.0f");
                Fields.Row("Wave every (°)", "Degrees of orbit per full up-and-down wave.");
                Double("##loopint", step, s => s.LoopIntervalDegrees, (s, v) => s.LoopIntervalDegrees = v, 1f, 1, 3600, "%.0f");
                Fields.Row("Wave height (°)", "How far the camera swings above/below the orbit plane.");
                Double("##loopamp", step, s => s.LoopAmplitudeDegrees, (s, v) => s.LoopAmplitudeDegrees = v, 0.5f, 0, 89, "%.1f");
                break;
            case StepKind.Pan:
                Fields.Row($"Right ({unit})", "Along the camera's right axis at the start of the step.");
                Double("##panr", step, s => s.PanRight, (s, v) => s.PanRight = v, 0.5f, -MaxDistance, MaxDistance, "%.1f");
                Fields.Row($"Up ({unit})", "Along the camera's up axis.");
                Double("##panu", step, s => s.PanUp, (s, v) => s.PanUp = v, 0.5f, -MaxDistance, MaxDistance, "%.1f");
                Fields.Row($"Forward ({unit})", "Along the camera's view direction.");
                Double("##panf", step, s => s.PanForward, (s, v) => s.PanForward = v, 0.5f, -MaxDistance, MaxDistance, "%.1f");
                break;
            case StepKind.Rotate:
                Fields.Row("Yaw (°)", "Positive looks right.");
                Double("##yaw", step, s => s.YawDegrees, (s, v) => s.YawDegrees = v, 0.5f, -3600, 3600, "%.1f");
                Fields.Row("Pitch (°)", "Positive looks up.");
                Double("##pitch", step, s => s.PitchDegrees, (s, v) => s.PitchDegrees = v, 0.5f, -89, 89, "%.1f");
                break;
            case StepKind.Shake:
                Fields.Row("Shakes");
                int count = step.ShakeCount;
                if (ImGui.DragInt("##shakes", ref count, 0.1f, 1, 1000)) step.ShakeCount = Math.Clamp(count, 1, 1000);
                Fields.Row("Amplitude (°)");
                Double("##shakeamp", step, s => s.ShakeAmplitudeDegrees, (s, v) => s.ShakeAmplitudeDegrees = v, 0.1f, 0, 45, "%.1f");
                break;
        }
    }

    private static void RenderZoom(CameraStep step, CutsceneSettings settings, string unit, ref string? captureError)
    {
        Fields.Row("Start", "Off: the camera first jumps to the start distance/angles (a cut, unless the previous step ended there).");
        bool fromCurrent = step.StartFromCurrent;
        if (ImGui.Checkbox("From current camera##zfc", ref fromCurrent)) step.StartFromCurrent = fromCurrent;

        if (!step.StartFromCurrent)
        {
            Fields.Row($"Start distance ({unit})");
            Double("##zsd", step, s => s.StartDistance, (s, v) => s.StartDistance = v, 0.5f, CutsceneValidator.MinDistance, MaxDistance, "%.1f");
        }
        Fields.Row($"End distance ({unit})", "Fixed distance from the focus at the end of the step, regardless of duration.");
        Double("##zed", step, s => s.EndDistance, (s, v) => s.EndDistance = v, 0.5f, CutsceneValidator.MinDistance, MaxDistance, "%.1f");

        Fields.Row("Camera angles", "Sweep the viewing angle. Azimuth: 0 behind, 90 right, 180 front. Elevation: + above.");
        bool setAngles = step.SetAngles;
        if (ImGui.Checkbox("Set start/end angles##zsa", ref setAngles)) step.SetAngles = setAngles;
        if (step.SetAngles)
        {
            if (!step.StartFromCurrent)
            {
                Fields.Row("Start azimuth (°)");
                Double("##zsaz", step, s => s.StartAzimuth, (s, v) => s.StartAzimuth = v, 1f, -36000, 36000, "%.0f");
                Fields.Row("Start elevation (°)");
                Double("##zsel", step, s => s.StartElevation, (s, v) => s.StartElevation = v, 0.5f, -90, 90, "%.0f");
            }
            Fields.Row("End azimuth (°)", step.StartFromCurrent ? "Reached the short way round from the current camera." : "Swept exactly as typed (e.g. 0 → 360 is a full turn).");
            Double("##zeaz", step, s => s.EndAzimuth, (s, v) => s.EndAzimuth = v, 1f, -36000, 36000, "%.0f");
            Fields.Row("End elevation (°)");
            Double("##zeel", step, s => s.EndElevation, (s, v) => s.EndElevation = v, 0.5f, -90, 90, "%.0f");
        }

        Fields.Row("Use camera", "Copy the live camera's distance and angles (relative to the target) into the step.");
        if (Fields.Button(" Capture start ##zcs"))
            Capture(step, settings, isStart: true, ref captureError);
        ImGui.SameLine(0, 8);
        if (Fields.Button(" Capture end ##zce"))
            Capture(step, settings, isStart: false, ref captureError);

        if (step.Kind == StepKind.Spiral)
        {
            Fields.Row("Roll (°)", "Rotation around the line of sight over the step.");
            Double("##roll", step, s => s.RollDegrees, (s, v) => s.RollDegrees = v, 1f, -36000, 36000, "%.0f");
        }
        if (step.Kind == StepKind.ZoomToOffset)
        {
            var (x, y, z) = AxisLabels(settings.Frame);
            Fields.Row($"Focus {x} ({unit})", "Point on the target to end up looking at.");
            Double("##fx", step, s => s.FocusX, (s, v) => s.FocusX = v, 0.1f, -MaxDistance, MaxDistance, "%.2f");
            Fields.Row($"Focus {y} ({unit})");
            Double("##fy", step, s => s.FocusY, (s, v) => s.FocusY = v, 0.1f, -MaxDistance, MaxDistance, "%.2f");
            Fields.Row($"Focus {z} ({unit})");
            Double("##fz", step, s => s.FocusZ, (s, v) => s.FocusZ = v, 0.1f, -MaxDistance, MaxDistance, "%.2f");
        }
    }

    private static void Capture(CameraStep step, CutsceneSettings settings, bool isStart, ref string? captureError)
    {
        var shot = LiveCamera.TryCapture(settings, out captureError);
        if (shot is not { } s) return;
        step.SetAngles = true;
        if (isStart)
        {
            step.StartFromCurrent = false;
            step.StartDistance = Math.Max(CutsceneValidator.MinDistance, Math.Round(s.Distance, 2));
            step.StartAzimuth = Math.Round(s.Azimuth, 1);
            step.StartElevation = Math.Round(s.Elevation, 1);
        }
        else
        {
            step.EndDistance = Math.Max(CutsceneValidator.MinDistance, Math.Round(s.Distance, 2));
            step.EndAzimuth = Math.Round(s.Azimuth, 1);
            step.EndElevation = Math.Round(s.Elevation, 1);
        }
    }

    /// <summary>Names of the frame's X/Y/Z axes as shown to the user.</summary>
    public static (string X, string Y, string Z) AxisLabels(CutsceneFrame frame) => frame switch
    {
        CutsceneFrame.Horizon => ("east", "north", "up"),
        CutsceneFrame.Stars => ("X", "Y", "Z"),
        _ => ("forward", "left", "up"),
    };

    private static void Double(string id, CameraStep step, Func<CameraStep, double> get, Action<CameraStep, double> set,
        float speed, double min, double max, string format)
    {
        double value = get(step);
        if (Fields.DragDouble(id, ref value, speed, min, max, format)) set(step, value);
    }

    /// <summary>Timing rows shared by every non-group step.</summary>
    public static void RenderTiming(CameraStep step)
    {
        Fields.Row("Duration (s)");
        Double("##dur", step, s => s.Duration, (s, v) => s.Duration = v, 0.05f, CutsceneValidator.MinDuration, 600, "%.2f");
        if (step.Kind == StepKind.Hold) return;
        var easing = step.Easing;
        double powerStart = step.PowerStart, powerEnd = step.PowerEnd;
        Fields.EasingRows("step", ref easing, ref powerStart, ref powerEnd);
        step.Easing = easing;
        step.PowerStart = powerStart;
        step.PowerEnd = powerEnd;
    }
}
