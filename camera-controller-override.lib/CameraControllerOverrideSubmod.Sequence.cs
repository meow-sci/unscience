using System;
using Brutal.ImGuiApi;
using Brutal.Numerics;
using MeowSci.CameraControllerOverrideLib.Model;

namespace MeowSci.CameraControllerOverrideLib;

/// <summary>"Add step" bar, group building and the editable sequence list.</summary>
public partial class CameraControllerOverrideSubmod
{
    private static readonly string[] AddableNames = Array.ConvertAll(StepKinds.Addable, StepKinds.DisplayName);
    private int _addKindIndex;

    private void RenderAddStep()
    {
        ImGui.SeparatorText("Add Step");
        float addWidth = ImGui.CalcTextSize(" Add ").X + ImGui.GetStyle().FramePadding.X * 2;
        ImGui.SetNextItemWidth(Math.Max(120f, ImGui.GetContentRegionAvail().X - addWidth - 8f));
        UI.Fields.Combo("##cco_addkind", ref _addKindIndex, AddableNames);
        ImGui.SetItemTooltip(StepKinds.Description(StepKinds.Addable[_addKindIndex]));
        ImGui.SameLine(0, 8);
        bool snapIntoGroup = _editor.IsBuildingGroup && StepKinds.Addable[_addKindIndex] == StepKind.Snap;
        if (UI.Fields.Button(" Add ##cco_add", !snapIntoGroup, snapIntoGroup ? "A Snap is instant and cannot be part of a group." : null))
        {
            string context = _editor.IsBuildingGroup ? "Will be added to the group being built." : "Will be appended to the sequence.";
            _stepEditor.OpenAdd(StepKinds.Addable[_addKindIndex], context, IsNextStepOpening, AddStep);
        }

        ImGui.Spacing();
        RenderGroupBuilder();
    }

    /// <summary>A step added now (directly or via the open group) becomes the cutscene's first step.</summary>
    private bool IsNextStepOpening => _editor.Cutscene.Steps.Count == 0;

    private void AddStep(CameraStep step)
    {
        try { _editor.Add(step); }
        catch (InvalidOperationException ex) { _sequenceMessage = ex.Message; }
    }

    private void RenderGroupBuilder()
    {
        var pending = _editor.PendingGroup;
        if (pending == null)
        {
            if (ImGui.Button(" Start Group ##cco_grp")) _editor.StartGroup();
            ImGui.SameLine(0, 12);
            ImGui.AlignTextToFramePadding();
            ImGui.TextDisabled("Steps in a group play at the same time.");
            return;
        }

        ImGui.TextColored(new float4(1f, 0.9f, 0.3f, 1f), $"Building group: added steps go here ({pending.Count})");
        for (int i = 0; i < pending.Count; i++)
        {
            int child = i;
            ImGui.PushID($"pg{i}");
            ImGui.BulletText(StepSummary.Describe(pending[i], Settings.ScaleToTargetSize, IsNextStepOpening));
            ImGui.SameLine(0, 12);
            AlignButtonGroupRight(ChildRowButtons);
            if (ImGui.SmallButton(" Edit "))
                _stepEditor.OpenEdit(pending[child], "Step in the group being built.", IsNextStepOpening, s => pending[child] = s);
            ImGui.SameLine(0, RowButtonSpacing);
            if (ImGui.SmallButton(" ✕ ")) pending.RemoveAt(i--);
            ImGui.PopID();
        }
        ImGui.Spacing();
        if (UI.Fields.Button(" Finish Group ##cco_grp_fin", _editor.CanFinishGroup, "Needs at least two steps."))
            _editor.FinishGroup();
        ImGui.SameLine(0, 8);
        if (UI.Fields.CancelButton(" Cancel Group ##cco_grp_cancel")) _editor.CancelGroup();
    }

    private void RenderSequence()
    {
        var steps = _editor.Cutscene.Steps;
        ImGui.SeparatorText($"Sequence ({steps.Count} steps, {_editor.Cutscene.Duration:0.0}s)");
        if (steps.Count == 0)
        {
            ImGui.TextDisabled("No steps yet. Pick a type above and press Add.");
            return;
        }

        int playing = _player.State != PlaybackState.Stopped ? _player.CurrentStepIndex : -1;
        ImGui.PushStyleVar(ImGuiStyleVar.CellPadding, new float2(6f, 4f));
        var flags = ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.NoPadOuterX | ImGuiTableFlags.RowBg;
        // Explicit outer width + a fixed button column sized to the widest button group keeps every
        // row's buttons pinned to the right edge; long descriptions clip inside their own column.
        if (ImGui.BeginTable("##cco_seq", 2, flags, new float2(ImGui.GetContentRegionAvail().X, 0f)))
        {
            ImGui.TableSetupColumn("##desc", ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableSetupColumn("##btns", ImGuiTableColumnFlags.WidthFixed, ButtonGroupWidth(StepRowButtons));
            for (int i = 0; i < steps.Count; i++)
            {
                ImGui.PushID($"s{i}");
                if (RenderStepRow(i, i == playing)) { ImGui.PopID(); break; }
                if (steps[i].Kind == StepKind.Group && RenderGroupChildren(i)) { ImGui.PopID(); break; }
                ImGui.PopID();
            }
            ImGui.EndTable();
        }
        ImGui.PopStyleVar();
        UI.Fields.Message(_sequenceMessage, isError: true);
    }

    /// <summary>One top-level entry. Returns true when the list changed (stop iterating this frame).</summary>
    private bool RenderStepRow(int index, bool isPlaying)
    {
        var steps = _editor.Cutscene.Steps;
        var step = steps[index];
        ImGui.TableNextRow();
        ImGui.TableNextColumn();
        ImGui.AlignTextToFramePadding();
        string text = $"{(isPlaying ? "►" : " ")} {index + 1}. {StepSummary.Describe(step, Settings.ScaleToTargetSize, index == 0)}";
        if (isPlaying) ImGui.TextColored(UI.Fields.ActiveColor, text);
        else ImGui.Text(text);

        ImGui.TableNextColumn();
        AlignButtonGroupRight(step.Kind == StepKind.Group ? GroupRowButtons : StepRowButtons);
        if (ImGui.SmallButton(" ▶ ")) _player.Play(_editor.Cutscene, index);
        ImGui.SetItemTooltip("Play from this step (starting at the live camera).");
        ImGui.SameLine(0, RowButtonSpacing);
        if (step.Kind != StepKind.Group)
        {
            if (ImGui.SmallButton(" Edit "))
                _stepEditor.OpenEdit(step, $"Step {index + 1} of the sequence.", index == 0, s => _editor.Replace(index, s));
            ImGui.SameLine(0, RowButtonSpacing);
        }
        if (UI.Fields.SmallButton(" - ", index > 0, "Move earlier"))
        {
            _editor.Move(index, -1);
            return true;
        }
        ImGui.SameLine(0, RowButtonSpacing);
        if (UI.Fields.SmallButton(" + ", index < steps.Count - 1, "Move later"))
        {
            _editor.Move(index, 1);
            return true;
        }
        ImGui.SameLine(0, RowButtonSpacing);
        if (ImGui.SmallButton(" ✕ "))
        {
            _editor.Remove(index);
            return true;
        }
        ImGui.SetItemTooltip(step.Kind == StepKind.Group ? "Remove the whole group" : "Remove");
        return false;
    }

    private bool RenderGroupChildren(int index)
    {
        var group = _editor.Cutscene.Steps[index];
        for (int c = 0; c < group.Children.Count; c++)
        {
            int child = c;
            var step = group.Children[c];
            ImGui.PushID($"c{c}");
            ImGui.TableNextRow();
            ImGui.TableNextColumn();
            ImGui.Indent(28f);
            ImGui.AlignTextToFramePadding();
            ImGui.TextDisabled($"- {StepSummary.Describe(step, Settings.ScaleToTargetSize, index == 0)}");
            ImGui.Unindent(28f);
            ImGui.TableNextColumn();
            AlignButtonGroupRight(step.Kind == StepKind.Group ? RemoveOnlyButtons : ChildRowButtons);
            if (step.Kind != StepKind.Group)
            {
                if (ImGui.SmallButton(" Edit "))
                    _stepEditor.OpenEdit(step, $"Part of group {index + 1}.", index == 0, s => _editor.ReplaceChild(index, child, s));
                ImGui.SameLine(0, RowButtonSpacing);
            }
            bool removed = ImGui.SmallButton(" ✕ ");
            ImGui.SetItemTooltip("Remove from the group");
            ImGui.PopID();
            if (removed)
            {
                _editor.RemoveChild(index, c);
                return true;
            }
        }
        return false;
    }

    private const float RowButtonSpacing = 6f;
    private static readonly string[] StepRowButtons = { " ▶ ", " Edit ", " - ", " + ", " ✕ " };
    private static readonly string[] GroupRowButtons = { " ▶ ", " - ", " + ", " ✕ " };
    private static readonly string[] ChildRowButtons = { " Edit ", " ✕ " };
    private static readonly string[] RemoveOnlyButtons = { " ✕ " };

    /// <summary>Width of a row of small buttons with the given labels.</summary>
    private static float ButtonGroupWidth(string[] labels)
    {
        float padding = ImGui.GetStyle().FramePadding.X * 2f, width = 0f;
        foreach (string label in labels) width += ImGui.CalcTextSize(label).X + padding;
        return width + RowButtonSpacing * (labels.Length - 1);
    }

    /// <summary>Move the cursor so a button group of <paramref name="labels"/> ends at the cell's right edge.</summary>
    private static void AlignButtonGroupRight(string[] labels)
    {
        float slack = ImGui.GetContentRegionAvail().X - ButtonGroupWidth(labels);
        if (slack > 0f) ImGui.SetCursorPosX(ImGui.GetCursorPosX() + slack);
    }
}
