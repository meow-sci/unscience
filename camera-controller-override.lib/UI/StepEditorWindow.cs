using System;
using Brutal.ImGuiApi;
using Brutal.Numerics;
using MeowSci.CameraControllerOverrideLib.Model;

namespace MeowSci.CameraControllerOverrideLib.UI;

/// <summary>
/// Floating editor window for one step. Behaves like a modal for the cutscene UI (the host
/// disables its own content and keeps this window in front while it is open) but draws no
/// screen-dimming overlay and does not capture input outside itself, so the game view stays
/// visible for previews and the camera can still be framed with the mouse for Capture.
/// Works on a detached draft: OK/Save hands the draft to the caller, Cancel discards it, so the
/// cutscene never sees half-edited values.
/// </summary>
internal sealed class StepEditorWindow
{
    private const string WindowId = "###cco_step_editor";
    private const ImGuiWindowFlags Flags = ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoCollapse
        | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoDocking;
    /// <summary>Preferred form width: wide enough that every label fits on one line.</summary>
    private const float PreferredFormWidth = 1380f;
    /// <summary>Margin kept free around the window on small screens.</summary>
    private const float ScreenMargin = 80f;

    private CameraStep? _draft;
    private Action<CameraStep>? _onConfirm;
    private bool _isEdit;
    private string _context = "";
    private string? _error;
    private string? _captureError;
    private bool _openRequested;
    private bool _isOpening;

    public bool IsOpen => _draft != null;

    /// <summary>Open for a new step of <paramref name="kind"/>; <paramref name="context"/> says where it will go.</summary>
    /// <param name="isOpening">The step will be the cutscene's first step (may define an explicit start shot).</param>
    public void OpenAdd(StepKind kind, string context, bool isOpening, Action<CameraStep> onConfirm)
        => Open(CameraStep.CreateDefault(kind), isEdit: false, context, isOpening, onConfirm);

    /// <summary>Open pre-filled with a copy of <paramref name="existing"/>.</summary>
    public void OpenEdit(CameraStep existing, string context, bool isOpening, Action<CameraStep> onConfirm)
        => Open(existing.Clone(), isEdit: true, context, isOpening, onConfirm);

    private void Open(CameraStep draft, bool isEdit, string context, bool isOpening, Action<CameraStep> onConfirm)
    {
        _draft = draft;
        _isEdit = isEdit;
        _isOpening = isOpening;
        _context = context;
        _onConfirm = onConfirm;
        _error = null;
        _captureError = null;
        _openRequested = true;
    }

    /// <summary>
    /// Render every frame while open. Call outside any disabled scope.
    /// </summary>
    /// <param name="hostFocused">The host window was clicked/focused this frame: bring the editor back in front of it.</param>
    public void Render(CutsceneSettings settings, CutscenePlayer player, bool hostFocused)
    {
        if (_draft == null) return;
        if (_openRequested)
        {
            var viewport = ImGui.GetMainViewport();
            ImGui.SetNextWindowPos(viewport.Pos + viewport.Size * 0.5f, ImGuiCond.Always, new float2(0.5f, 0.5f));
            ImGui.SetNextWindowFocus();
            _openRequested = false;
        }
        else if (hostFocused)
        {
            ImGui.SetNextWindowFocus();
        }

        string title = $"{(_isEdit ? "Edit" : "Add")} {StepKinds.DisplayName(_draft.Kind)}{WindowId}";
        bool open = true;
        if (ImGui.Begin(title, ref open, Flags)) RenderBody(settings, player);
        ImGui.End();
        if (!open) Close();
    }

    private void RenderBody(CutsceneSettings settings, CutscenePlayer player)
    {
        var draft = _draft!;
        float formWidth = FormWidth();
        ImGui.PushTextWrapPos(formWidth);
        ImGui.TextDisabled(StepKinds.Description(draft.Kind));
        if (_context.Length > 0) ImGui.TextDisabled(_context);
        ImGui.PopTextWrapPos();
        ImGui.Spacing();

        if (Fields.BeginForm("##cco_step_form", formWidth))
        {
            StepFields.Render(draft, settings, _isOpening, ref _captureError);
            StepFields.RenderTiming(draft);
            Fields.EndForm();
        }

        Fields.Message(_captureError, isError: true);
        Fields.Message(_error, isError: true);
        ImGui.Spacing();
        ImGui.Separator();
        ImGui.Spacing();
        RenderButtons(settings, player);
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
            Close();
            return;
        }
        Fields.NextInRow();
        if (Fields.CancelButton(" Cancel ##cco_cancel", width))
            Close();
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
