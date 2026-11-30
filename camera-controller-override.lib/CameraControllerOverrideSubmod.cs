using System;
using System.Collections.Generic;
using Brutal.ImGuiApi;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.CameraControllerOverrideLib.Persistence;
using MeowSci.CameraControllerOverrideLib.UI;
using MeowSci.KsaAbstractions;

namespace MeowSci.CameraControllerOverrideLib;

/// <summary>
/// Camera cutscene designer: author a sequence of target-relative camera steps in floating
/// editors, play it on the main camera, and keep it in the scene save and/or the global library.
/// </summary>
public partial class CameraControllerOverrideSubmod : ISubmod
{
    public string Name => "Camera Animations";
    public string Tooltip => "Design reusable camera cutscenes: zooms, orbits, spirals, pans and shakes relative to the followed vehicle.";

    private readonly CutscenePlayer _player = new();
    private readonly CutsceneEditor _editor = new();
    private readonly CutsceneLibrary _library = new();
    private readonly StepEditorWindow _stepEditor = new();
    private string? _sequenceMessage;

    public CameraControllerOverrideSubmod() => SetCutscene(new Cutscene(), null);

    /// <summary>Static accessor for RPC/other mods. Set when the submod initializes, cleared on dispose.</summary>
    public static CameraControllerOverrideSubmod? Instance { get; private set; }

    /// <summary>The player the Harmony prefix drives; hosts wire it into <see cref="CameraControllerOverridePatches.Player"/>.</summary>
    public CutscenePlayer Player => _player;

    /// <summary>The cutscene being edited (live object; clone before keeping it).</summary>
    public Cutscene Cutscene => _editor.Cutscene;

    private CutsceneSettings Settings => _editor.Cutscene.Settings;

    public void Initialize()
    {
        Instance = this;
        Console.WriteLine("camera-controller-override.lib: CameraControllerOverrideSubmod initialized");
    }

    public void Update(double dt) { }

    public void Dispose()
    {
        _player.Stop();
        Instance = null;
        Console.WriteLine("camera-controller-override.lib: CameraControllerOverrideSubmod disposed");
    }

    /// <summary>Replace the edited cutscene (validated by the caller). Stops nothing by itself.</summary>
    public void SetCutscene(Cutscene cutscene, List<CameraStep>? pendingGroup)
    {
        _editor.Reset(cutscene, pendingGroup);
        _nameInput.SetValue(cutscene.Name);
        _sequenceMessage = null;
    }

    /// <summary>Play the edited cutscene from <paramref name="firstStep"/> (public entry point for other mods).</summary>
    public void Play(int firstStep = 0) => _player.Play(_editor.Cutscene, firstStep);

    public void RenderContent()
    {
        SubmodUI.BeginContentArea("##cco_content");
        // While a step editor is open the rest of the UI is locked, like a modal, but without a
        // screen overlay so the game view stays visible and interactive for previews/capture.
        bool editing = _stepEditor.IsOpen;
        bool hostFocused = ImGui.IsWindowFocused(ImGuiFocusedFlags.RootAndChildWindows);
        ImGui.BeginDisabled(editing);
        RenderLibrary();
        ImGui.Spacing();
        RenderPlayback();
        ImGui.Spacing();
        RenderAddStep();
        ImGui.Spacing();
        RenderSequence();
        ImGui.Spacing();
        RenderSettings();
        ImGui.EndDisabled();
        _stepEditor.Render(Settings, _player, editing && hostFocused);
        SubmodUI.EndContentArea();
    }
}
