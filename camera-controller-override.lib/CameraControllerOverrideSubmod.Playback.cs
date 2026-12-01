using System;
using Brutal.ImGuiApi;
using Brutal.Numerics;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.CameraControllerOverrideLib.Runtime;

namespace MeowSci.CameraControllerOverrideLib;

/// <summary>Playback transport and the cutscene's global settings.</summary>
public partial class CameraControllerOverrideSubmod
{
    private static readonly string[] FrameNames = { "Vehicle (chase)", "Local horizon", "Stars (inertial)" };

    private void RenderPlayback()
    {
        ImGui.SeparatorText("Playback");
        var state = _player.State;
        string status = state switch
        {
            PlaybackState.Playing when _player.IsReturning => "Returning to start",
            PlaybackState.Playing when _player.IsSettling => "Settling into the orbit camera",
            PlaybackState.Playing => $"Playing step {_player.CurrentStepIndex + 1}",
            PlaybackState.Paused => $"Paused at step {_player.CurrentStepIndex + 1}",
            _ => "Stopped",
        };
        if (state != PlaybackState.Stopped && Math.Abs(_player.Speed - 1.0) > 1e-9) status += $" @ {_player.Speed:0.##}×";
        float4 color = state switch
        {
            PlaybackState.Playing => UI.Fields.ActiveColor,
            PlaybackState.Paused => new float4(1f, 1f, 0.3f, 1f),
            _ => new float4(0.7f, 0.7f, 0.7f, 1f),
        };
        ImGui.TextColored(color, status);
        double duration = _player.Duration;
        float progress = duration > 0 ? (float)Math.Clamp(_player.Elapsed / duration, 0, 1) : 0f;
        ImGui.ProgressBar(progress, new float2(-1, 0), $"{_player.Elapsed:0.0}s / {duration:0.0}s");

        bool hasSteps = _editor.Cutscene.Steps.Count > 0;
        if (UI.Fields.Button(" ▶ Play ##cco_play", hasSteps && state == PlaybackState.Stopped)) _player.Play(_editor.Cutscene);
        ImGui.SameLine(0, 8);
        if (state == PlaybackState.Paused)
        {
            if (ImGui.Button(" ▶ Resume ##cco_resume")) _player.Resume();
        }
        else if (UI.Fields.Button(" ■ Pause ##cco_pause", state == PlaybackState.Playing)) _player.Pause();
        ImGui.SameLine(0, 8);
        if (UI.Fields.Button(" ■ Stop ##cco_stop", state != PlaybackState.Stopped)) _player.Stop();
        RenderSpeed();
        UI.Fields.Message(_player.StatusMessage, isError: true);
    }

    private static readonly (string Label, double Speed)[] SpeedPresets =
        { (" 0.25× ", 0.25), (" 0.5× ", 0.5), (" 1× ", 1.0), (" 2× ", 2.0), (" 4× ", 4.0) };

    /// <summary>Session-only preview speed (not saved): presets plus a fine control.</summary>
    private void RenderSpeed()
    {
        ImGui.AlignTextToFramePadding();
        ImGui.Text("Speed");
        ImGui.SetItemTooltip("Preview speed for playback and step previews. Scales all timing (steps, blends, settle, return) without changing the authored durations. Not saved.");
        foreach (var (label, speed) in SpeedPresets)
        {
            ImGui.SameLine(0, 6);
            bool active = Math.Abs(_player.Speed - speed) < 1e-9;
            if (active) ImGui.PushStyleColor(ImGuiCol.Button, ImGui.GetColorU32(ImGuiCol.ButtonActive));
            if (ImGui.Button($"{label}##cco_spd{speed}")) _player.Speed = speed;
            if (active) ImGui.PopStyleColor();
        }
        ImGui.SameLine(0, 12);
        ImGui.SetNextItemWidth(-1);
        double value = _player.Speed;
        if (UI.Fields.DragDouble("##cco_speed", ref value, 0.01f, PlaybackClock.MinSpeed, PlaybackClock.MaxSpeed, "%.2f×"))
            _player.Speed = value;
    }

    private void RenderSettings()
    {
        if (!ImGui.CollapsingHeader("Cutscene Settings (?)", ImGuiTreeNodeFlags.DefaultOpen)) return;
        ImGui.SetItemTooltip("Saved with the cutscene (scene saves and the library).");
        var s = Settings;
        if (!UI.Fields.BeginForm("##cco_settings")) return;

        UI.Fields.Row("Reference frame", "What azimuth/elevation, focus offsets and pan axes are relative to.");
        int frame = (int)s.Frame;
        if (UI.Fields.Combo("##cco_frame", ref frame, FrameNames)) s.Frame = (CutsceneFrame)frame;

        UI.Fields.Row("Frame motion", "Off: the camera turns with the target. On: the frame is sampled once at Play.");
        bool locked = s.LockFrameAtStart;
        if (ImGui.Checkbox("Lock at start##cco_lock", ref locked)) s.LockFrameAtStart = locked;

        UI.Fields.Row("Distance unit", "Express distances and offsets as multiples of the target's radius so one cutscene fits small and large vehicles.");
        bool scaled = s.ScaleToTargetSize;
        if (ImGui.Checkbox("Target radii##cco_scale", ref scaled)) s.ScaleToTargetSize = scaled;

        UI.Fields.Row("Blend steps", "Bridge each step boundary with a smooth curve so speed and direction change continuously, even when steps meet at very different speeds. Longer = gentler. Never overshoots or backs off.");
        bool blend = s.BlendSteps;
        if (ImGui.Checkbox("##cco_blend", ref blend)) s.BlendSteps = blend;
        if (s.BlendSteps)
        {
            ImGui.SameLine(0, 12);
            ImGui.SetNextItemWidth(-1);
            double ms = s.BlendSeconds * 1000.0;
            if (UI.Fields.DragDouble("##cco_blendms", ref ms, 5f, 0, CutsceneValidator.MaxBlendSeconds * 1000, "%.0f ms"))
                s.BlendSeconds = ms / 1000.0;
        }

        UI.Fields.Row("When finished", "Leave the camera where the last step ended and hand it back there. The orbit camera can't hold roll or look-away, so those ease out first (settle); the fly camera keeps the exact end pose.");
        bool hold = s.HoldAtEnd;
        if (ImGui.Checkbox("Leave camera at end##cco_hold", ref hold)) s.HoldAtEnd = hold;
        if (s.HoldAtEnd)
        {
            UI.Fields.Row("Settle time (s)", "How long roll/look-away take to ease into the nearest shot the orbit camera can hold. 0 = instant.");
            double settle = s.SettleDuration;
            if (UI.Fields.DragDouble("##cco_settle", ref settle, 0.05f, 0, 600, "%.2f")) s.SettleDuration = settle;
            var settleEasing = s.SettleEasing;
            double sps = s.SettlePowerStart, spe = s.SettlePowerEnd;
            UI.Fields.EasingRows("settle", ref settleEasing, ref sps, ref spe);
            (s.SettleEasing, s.SettlePowerStart, s.SettlePowerEnd) = (settleEasing, sps, spe);
        }

        if (!s.HoldAtEnd)
        {
            UI.Fields.Row("Return to start", "Off: the stock camera snaps back to its own view immediately.");
            bool ret = s.ReturnToStart;
            if (ImGui.Checkbox("##cco_ret", ref ret)) s.ReturnToStart = ret;
            if (s.ReturnToStart)
            {
                UI.Fields.Row("Return time (s)");
                double returnDuration = s.ReturnDuration;
                if (UI.Fields.DragDouble("##cco_retdur", ref returnDuration, 0.05f, CutsceneValidator.MinDuration, 600, "%.2f"))
                    s.ReturnDuration = returnDuration;
                var easing = s.ReturnEasing;
                double ps = s.ReturnPowerStart, pe = s.ReturnPowerEnd;
                UI.Fields.EasingRows("ret", ref easing, ref ps, ref pe);
                (s.ReturnEasing, s.ReturnPowerStart, s.ReturnPowerEnd) = (easing, ps, pe);
            }
        }
        UI.Fields.EndForm();
    }
}
