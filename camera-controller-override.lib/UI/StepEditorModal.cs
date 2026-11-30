using System;
using Brutal.ImGuiApi;
using Brutal.Numerics;
using MeowSci.CameraControllerOverrideLib.Model;

namespace MeowSci.CameraControllerOverrideLib.UI;

/// <summary>
/// Modal editor for one step. Works on a detached draft: OK/Save hands the draft to the caller,
/// Cancel discards it, so the cutscene never sees half-edited values.
/// </summary>
internal sealed class StepEditorModal
{
    private const string PopupId = "###cco_step_editor";
    /// <summary>Preferred form width: wide enough that every label fits on one line.</summary>
    private const float PreferredFormWidth = 1380f;
    /// <summary>Margin kept free around the modal on small screens.</summary>
    private const float ScreenMargin = 80f;

    private CameraStep? _draft;
    private Action<CameraStep>? _onConfirm;
    private bool _isEdit;
    private string _context = "";
    private string? _error;
    private string? _captureError;
    private bool _openRequested;

    public bool IsOpen => _draft != null;

    /// <summary>Open for a new step of <paramref name="kind"/>; <paramref name="context"/> says where it will go.</summary>
    public void OpenAdd(StepKind kind, string context, Action<CameraStep> onConfirm)
        => Open(CameraStep.CreateDefault(kind), isEdit: false, context, onConfirm);

    /// <summary>Open pre-filled with a copy of <paramref name="existing"/>.</summary>
    public void OpenEdit(CameraStep existing, string context, Action<CameraStep> onConfirm)
        => Open(existing.Clone(), isEdit: true, context, onConfirm);

    private void Open(CameraStep draft, bool isEdit, string context, Action<CameraStep> onConfirm)
    {
        _draft = draft;
        _isEdit = isEdit;
        _context = context;
        _onConfirm = onConfirm;
        _error = null;
        _captureError = null;
        _openRequested = true;
    }

    /// <summary>Render every frame from the same ImGui ID scope the modal was opened in.</summary>
    public void Render(CutsceneSettings settings, CutscenePlayer player)
    {
        if (_draft == null) return;
        if (_openRequested)
        {
            ImGui.OpenPopup(PopupId);
            _openRequested = false;
        }

        string title = $"{(_isEdit ? "Edit" : "Add")} {StepKinds.DisplayName(_draft.Kind)}{PopupId}";
        bool open = true;
        if (!ImGui.BeginPopupModal(title, ref open, ImGuiWindowFlags.AlwaysAutoResize))
        {
            if (!open) Close();
            return;
        }

        float formWidth = FormWidth();
        ImGui.PushTextWrapPos(formWidth);
        ImGui.TextDisabled(StepKinds.Description(_draft.Kind));
        if (_context.Length > 0) ImGui.TextDisabled(_context);
        ImGui.PopTextWrapPos();
        ImGui.Spacing();

        if (Fields.BeginForm("##cco_step_form", formWidth))
        {
            StepFields.Render(_draft, settings, ref _captureError);
            StepFields.RenderTiming(_draft);
            Fields.EndForm();
        }

        Fields.Message(_captureError, isError: true);
        Fields.Message(_error, isError: true);
        ImGui.Spacing();
        ImGui.Separator();
        ImGui.Spacing();
        RenderButtons(settings, player);
        ImGui.EndPopup();
    }

    private void RenderButtons(CutsceneSettings settings, CutscenePlayer player)
    {
        float width = Fields.EqualButtonWidth(3);
        bool playing = player.State != PlaybackState.Stopped;
        if (Fields.Button(playing ? " Stop preview ##cco_prev" : " ▶ Preview ##cco_prev", tooltip:
                "Play just this step from the live camera, then glide back.", width: width))
        {
            if (playing) player.Stop();
            else if (Validate()) player.Preview(_draft!, settings);
        }

        Fields.NextInRow();
        if (Fields.Button(_isEdit ? " Save ##cco_ok" : " OK ##cco_ok", width: width) && Validate())
        {
            _onConfirm?.Invoke(_draft!);
            ImGui.CloseCurrentPopup();
            Close();
            return;
        }
        Fields.NextInRow();
        if (Fields.CancelButton(" Cancel ##cco_cancel", width))
        {
            ImGui.CloseCurrentPopup();
            Close();
        }
    }

    /// <summary>Preferred width, shrunk to fit the game window.</summary>
    private static float FormWidth()
        => Math.Max(300f, Math.Min(PreferredFormWidth, ImGui.GetMainViewport().Size.X - ScreenMargin));

    private bool Validate()
    {
        _error = CutsceneValidator.Check(_draft);
        return _error == null;
    }

    private void Close()
    {
        _draft = null;
        _onConfirm = null;
        _error = null;
        _captureError = null;
    }
}
