using System;
using Brutal.ImGuiApi;
using Brutal.Numerics;
using KSA;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.KsaAbstractions;

namespace MeowSci.CameraControllerOverrideLib.UI;

/// <summary>Label/widget form rows and typed widgets shared by the cutscene UI.</summary>
internal static class Fields
{
    public static readonly float4 ErrorColor = new(1f, 0.3f, 0.3f, 1f);
    public static readonly float4 SuccessColor = new(0.4f, 1f, 0.4f, 1f);
    public static readonly float4 ActiveColor = new(0.3f, 1f, 0.3f, 1f);

    /// <summary>Begin a 2-column (¼ label, ¾ widget) form table. <paramref name="width"/> 0 = fill.</summary>
    public static bool BeginForm(string id, float width = 0f)
    {
        ImGui.PushStyleVar(ImGuiStyleVar.CellPadding, new float2(6f, 6f));
        var flags = ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.NoPadOuterX;
        bool open = ImGui.BeginTable(id, 2, flags, new float2(width, 0f));
        if (!open)
        {
            ImGui.PopStyleVar();
            return false;
        }
        ImGui.TableSetupColumn("##lbl", ImGuiTableColumnFlags.WidthStretch, 1f);
        ImGui.TableSetupColumn("##widget", ImGuiTableColumnFlags.WidthStretch, 2.4f);
        return true;
    }

    public static void EndForm()
    {
        ImGui.EndTable();
        ImGui.PopStyleVar();
    }

    /// <summary>Start a form row: label in column 1, cursor in column 2 with a full-width next item.</summary>
    public static void Row(string label, string? tooltip = null)
    {
        ImGui.TableNextRow();
        ImGui.TableNextColumn();
        ImGui.AlignTextToFramePadding();
        ImGui.Text(label);
        if (tooltip != null) ImGui.SetItemTooltip(tooltip);
        ImGui.TableNextColumn();
        ImGui.SetNextItemWidth(-1);
    }

    /// <summary>DragFloat over a double; typed values are clamped to [min, max].</summary>
    public static bool DragDouble(string id, ref double value, float speed, double min, double max, string format = "%.2f")
    {
        float v = (float)value;
        if (!ImGui.DragFloat(id, ref v, speed, (float)min, (float)max, format, ImGuiSliderFlags.AlwaysClamp)) return false;
        value = Math.Clamp(v, min, max);
        return true;
    }

    public static bool Combo(string id, ref int index, string[] names)
    {
        bool changed = false;
        string preview = index >= 0 && index < names.Length ? names[index] : "";
        if (ImGui.BeginCombo(id, preview))
        {
            for (int i = 0; i < names.Length; i++)
            {
                bool selected = i == index;
                if (ImGui.Selectable(names[i], selected))
                {
                    index = i;
                    changed = true;
                }
                if (selected) ImGui.SetItemDefaultFocus();
            }
            ImGui.EndCombo();
        }
        return changed;
    }

    /// <summary>Easing type + the power rows that type uses.</summary>
    public static void EasingRows(string id, ref EasingType easing, ref double powerStart, ref double powerEnd)
    {
        Row("Easing", "Ease In accelerates, Ease Out decelerates, Ease In-Out does both.");
        int index = (int)easing;
        if (Combo($"##eas{id}", ref index, StepSummary.EasingNames)) easing = (EasingType)index;
        if (easing is EasingType.EaseIn or EasingType.EaseInOut)
        {
            Row("Power (start)", "Higher = stronger acceleration.");
            DragDouble($"##ps{id}", ref powerStart, 0.05f, 0.1, 20, "%.1f");
        }
        if (easing is EasingType.EaseOut or EasingType.EaseInOut)
        {
            Row("Power (end)", "Higher = stronger deceleration.");
            DragDouble($"##pe{id}", ref powerEnd, 0.05f, 0.1, 20, "%.1f");
        }
    }

    /// <summary>Button with optional disabled state; <paramref name="width"/> 0 = fit the label.</summary>
    public static bool Button(string label, bool enabled = true, string? tooltip = null, float width = 0f)
    {
        if (!enabled) ImGui.BeginDisabled();
        bool pressed = ImGui.Button(label, new float2(width, 0f));
        if (!enabled) ImGui.EndDisabled();
        if (tooltip != null) ImGui.SetItemTooltip(tooltip);
        return pressed && enabled;
    }

    /// <summary>Width for <paramref name="count"/> equal buttons spanning the available row.</summary>
    public static float EqualButtonWidth(int count)
    {
        float spacing = ImGui.GetStyle().ItemSpacing.X;
        return Math.Max(1f, (ImGui.GetContentRegionAvail().X - spacing * (count - 1)) / count);
    }

    /// <summary>Place the next button of an equal-width row on the same line.</summary>
    public static void NextInRow() => ImGui.SameLine(0, ImGui.GetStyle().ItemSpacing.X);

    /// <summary>Cancel/discard button with a red background.</summary>
    public static bool CancelButton(string label, float width = 0f)
    {
        ImGui.PushStyleColor(ImGuiCol.Button, ImGui.GetColorU32(KSAColor.Xkcd.Scarlet));
        ImGui.PushStyleColor(ImGuiCol.Text, ImGui.GetColorU32(KSAColor.Xkcd.PaleGrey));
        bool pressed = ImGui.Button(label, new float2(width, 0f));
        ImGui.PopStyleColor();
        ImGui.PopStyleColor();
        return pressed;
    }

    /// <summary>Small button with optional disabled state.</summary>
    public static bool SmallButton(string label, bool enabled = true, string? tooltip = null)
    {
        if (!enabled) ImGui.BeginDisabled();
        bool pressed = ImGui.SmallButton(label);
        if (!enabled) ImGui.EndDisabled();
        if (tooltip != null) ImGui.SetItemTooltip(tooltip);
        return pressed && enabled;
    }

    public static void Message(string? message, bool isError)
    {
        if (string.IsNullOrEmpty(message)) return;
        ImGui.Spacing();
        if (isError) ImGui.TextColored(ErrorColor, message);
        else ImGui.TextColored(SuccessColor, message);
    }
}
