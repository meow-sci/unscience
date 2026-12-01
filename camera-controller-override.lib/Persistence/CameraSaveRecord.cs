using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.KsaAbstractions.Persistence;

namespace MeowSci.CameraControllerOverrideLib.Persistence;

/// <summary>
/// Scene-save payload for save id <c>camera-controller-override</c>. <see cref="Version"/> is
/// <see cref="Cutscene.CurrentVersion"/>; a record with any other version is ignored on load.
/// </summary>
public sealed class CameraSaveData
{
    public int Version { get; set; } = Cutscene.CurrentVersion;
    public Cutscene Cutscene { get; set; } = new();
    /// <summary>Steps of a group being built; null when no group is open.</summary>
    public CameraStep[]? PendingGroupSteps { get; set; }
}

/// <summary>Detached state restored from a save: the edited cutscene plus an open group, if any.</summary>
public sealed record CameraSceneState(Cutscene Cutscene, List<CameraStep>? PendingGroup);

/// <summary>Maps live editor state to/from <see cref="CameraSaveData"/>. Pure; covered by camera-saves.tests.</summary>
public static class CameraSaveMapper
{
    public static CameraSaveData Capture(Cutscene cutscene, IReadOnlyList<CameraStep>? pendingGroup) => new()
    {
        Cutscene = cutscene.Clone(),
        PendingGroupSteps = pendingGroup?.Select(c => c.Clone()).ToArray(),
    };

    /// <summary>The <c>Version</c> property of a saved payload, or null when absent/not a number.</summary>
    public static int? ReadVersion(JsonElement state)
        => state.ValueKind == JsonValueKind.Object && state.TryGetProperty(nameof(CameraSaveData.Version), out var v)
           && v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out int version) ? version : null;

    /// <summary>
    /// Restore a saved record. Returns null (ignore it) when it was written by another data
    /// version. Throws <see cref="InvalidOperationException"/> when a current-version record is invalid.
    /// </summary>
    public static CameraSceneState? Restore(JsonElement state)
    {
        if (ReadVersion(state) != Cutscene.CurrentVersion) return null;
        var data = SaveJson.FromElement<CameraSaveData>(state);
        var cutscene = (data.Cutscene ?? throw new InvalidOperationException("Missing cutscene.")).Clone();
        CutsceneValidator.Require(cutscene);
        List<CameraStep>? pending = null;
        if (data.PendingGroupSteps != null)
        {
            if (data.PendingGroupSteps.Length > CutsceneValidator.MaxGroupChildren) throw new InvalidOperationException("Pending group is too large.");
            pending = data.PendingGroupSteps.Select(c => c?.Clone()!).ToList();
            CutsceneValidator.RequireSteps(pending);
        }
        return new CameraSceneState(cutscene, pending);
    }
}
