using System;
using System.Collections.Generic;
using System.Linq;
using Brutal.ImGuiApi;
using MeowSci.CameraControllerOverrideLib.Model;

namespace MeowSci.CameraControllerOverrideLib;

/// <summary>Cutscene name and the global library (save / load / delete / new).</summary>
public partial class CameraControllerOverrideSubmod
{
    private const string DeletePopupId = "Delete cutscene?###cco_lib_delete";

    private readonly ImInputString _nameInput = new(CutsceneValidator.MaxNameLength + 1);
    private IReadOnlyList<string> _libraryNames = Array.Empty<string>();
    private int _librarySelection = -1;
    private bool _libraryScanned;
    private string? _libraryMessage;
    private bool _libraryMessageIsError;
    private string? _pendingDelete;

    private void RenderLibrary()
    {
        ImGui.SeparatorText("Cutscene");
        if (!_libraryScanned) RefreshLibrary();

        if (UI.Fields.BeginForm("##cco_lib"))
        {
            UI.Fields.Row("Name", "File name in the cutscene library.");
            if (ImGui.InputText("##cco_name", _nameInput)) _editor.Cutscene.Name = _nameInput.ToString().Trim();

            UI.Fields.Row("Library", "Cutscenes saved here are available on every vehicle and in every save.");
            string[] names = _libraryNames.ToArray();
            UI.Fields.Combo("##cco_libsel", ref _librarySelection, names);
            UI.Fields.EndForm();
        }

        string name = _editor.Cutscene.Name;
        bool exists = _libraryNames.Contains(name);
        if (ImGui.Button(exists ? " Save (overwrite) ##cco_libsave" : " Save to Library ##cco_libsave")) SaveToLibrary();
        ImGui.SameLine(0, 8);
        string? selected = _librarySelection >= 0 && _librarySelection < _libraryNames.Count ? _libraryNames[_librarySelection] : null;
        if (UI.Fields.Button(" Load ##cco_libload", selected != null, "Replaces the cutscene being edited.")) LoadFromLibrary(selected!);
        ImGui.SameLine(0, 8);
        if (UI.Fields.Button(" Delete ##cco_libdel", selected != null))
        {
            _pendingDelete = selected;
            ImGui.OpenPopup(DeletePopupId);
        }
        ImGui.SameLine(0, 8);
        if (ImGui.Button(" New ##cco_new")) NewCutscene();
        ImGui.SameLine(0, 8);
        if (ImGui.Button(" Refresh ##cco_librefresh")) RefreshLibrary();
        ImGui.SetItemTooltip("Rescan the library folder.");

        UI.Fields.Message(_libraryMessage, _libraryMessageIsError);
        RenderDeleteConfirm();
    }

    private void SaveToLibrary()
    {
        var copy = _editor.Cutscene.Clone();
        string? error = _library.Save(copy);
        SetLibraryMessage(error ?? $"Saved '{copy.Name}'.", error != null);
        RefreshLibrary();
        _librarySelection = _libraryNames.ToList().FindIndex(n => n == copy.Name);
    }

    private void LoadFromLibrary(string name)
    {
        var cutscene = _library.Load(name, out var error);
        if (cutscene == null)
        {
            SetLibraryMessage(error ?? "Load failed.", true);
            return;
        }
        _player.Stop();
        SetCutscene(cutscene, null);
        SetLibraryMessage($"Loaded '{name}'.", false);
    }

    private void NewCutscene()
    {
        _player.Stop();
        SetCutscene(new Cutscene(), null);
        _librarySelection = -1;
        SetLibraryMessage(null, false);
    }

    private void RenderDeleteConfirm()
    {
        bool open = true;
        if (!ImGui.BeginPopupModal(DeletePopupId, ref open, ImGuiWindowFlags.AlwaysAutoResize)) return;
        ImGui.Text($"Delete '{_pendingDelete ?? ""}' from the library?");
        ImGui.Spacing();
        float width = UI.Fields.EqualButtonWidth(2);
        if (UI.Fields.Button(" Delete ##cco_delyes", width: width) && _pendingDelete != null)
        {
            string? error = _library.Delete(_pendingDelete);
            SetLibraryMessage(error ?? $"Deleted '{_pendingDelete}'.", error != null);
            _pendingDelete = null;
            _librarySelection = -1;
            RefreshLibrary();
            ImGui.CloseCurrentPopup();
        }
        UI.Fields.NextInRow();
        if (UI.Fields.CancelButton(" Cancel ##cco_delno", width))
        {
            _pendingDelete = null;
            ImGui.CloseCurrentPopup();
        }
        ImGui.EndPopup();
    }

    private void RefreshLibrary()
    {
        string? selected = _librarySelection >= 0 && _librarySelection < _libraryNames.Count ? _libraryNames[_librarySelection] : null;
        _libraryNames = _library.List();
        _librarySelection = selected == null ? -1 : _libraryNames.ToList().FindIndex(n => n == selected);
        _libraryScanned = true;
    }

    private void SetLibraryMessage(string? message, bool isError)
    {
        _libraryMessage = message;
        _libraryMessageIsError = isError;
    }
}
