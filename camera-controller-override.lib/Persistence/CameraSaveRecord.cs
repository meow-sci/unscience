using System;
using System.Collections.Generic;
using System.Linq;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.KsaAbstractions;

namespace MeowSci.CameraControllerOverrideLib.Persistence;

/// <summary>
/// Scene-save payload for save id <c>camera-controller-override</c>, version 1.
/// </summary>
/// <remarks>
/// The legacy keyframe fields are the original v1 contract and stay readable. This build adds
/// <see cref="Cutscene"/>/<see cref="PendingGroupSteps"/> additively and writes the legacy
/// keyframe arrays empty (the new steps cannot be expressed in them), so an older build loading a
/// newer save sees an empty sequence instead of rejecting the record.
/// </remarks>
public sealed class SavedCameraSequence
{
    // ---- legacy v1 fields ----
    public SavedAnimation[] Keyframes { get; set; } = Array.Empty<SavedAnimation>();
    public SavedAnimation[] PendingGroup { get; set; } = Array.Empty<SavedAnimation>();
    public bool ReturnToStart { get; set; }
    public double ReturnDuration { get; set; } = 3;
    public EasingType ReturnEasing { get; set; } = EasingType.EaseInOut;
    public double PowerStart { get; set; } = 3;
    public double PowerEnd { get; set; } = 3;

    // ---- cutscene fields (added additively) ----
    public Cutscene? Cutscene { get; set; }
    /// <summary>Steps of a group being built; null when no group is open.</summary>
    public CameraStep[]? PendingGroupSteps { get; set; }
}

/// <summary>Detached state restored from a save: the edited cutscene plus an open group, if any.</summary>
public sealed record CameraSceneState(Cutscene Cutscene, List<CameraStep>? PendingGroup, IReadOnlyList<string> Warnings);

/// <summary>Maps live editor state to/from <see cref="SavedCameraSequence"/>. Pure; covered by camera-saves.tests.</summary>
public static class CameraSaveMapper
{
    public static SavedCameraSequence Capture(Cutscene cutscene, IReadOnlyList<CameraStep>? pendingGroup)
    {
        var s = cutscene.Settings;
        return new SavedCameraSequence
        {
            Cutscene = cutscene.Clone(),
            PendingGroupSteps = pendingGroup?.Select(c => c.Clone()).ToArray(),
            // Mirror the shared end-of-sequence settings within the legacy validator's ranges.
            ReturnToStart = s.ReturnToStart && !s.HoldAtEnd,
            ReturnDuration = Math.Clamp(s.ReturnDuration, 1, 10),
            ReturnEasing = s.ReturnEasing,
            PowerStart = s.ReturnPowerStart,
            PowerEnd = s.ReturnPowerEnd,
        };
    }

    /// <summary>Validate and convert a record. Throws <see cref="InvalidOperationException"/> on invalid data.</summary>
    public static CameraSceneState Restore(SavedCameraSequence record)
    {
        if (record == null) throw new InvalidOperationException("Missing camera sequence.");
        return record.Cutscene != null ? RestoreCutscene(record) : MigrateLegacy(record);
    }

    private static CameraSceneState RestoreCutscene(SavedCameraSequence record)
    {
        var cutscene = record.Cutscene!.Clone();
        CutsceneValidator.Require(cutscene);
        List<CameraStep>? pending = null;
        if (record.PendingGroupSteps != null)
        {
            if (record.PendingGroupSteps.Length > CutsceneValidator.MaxGroupChildren) throw new InvalidOperationException("Pending group is too large.");
            pending = record.PendingGroupSteps.Select(c => c?.Clone()!).ToList();
            CutsceneValidator.RequireSteps(pending);
        }
        return new CameraSceneState(cutscene, pending, Array.Empty<string>());
    }

    private static CameraSceneState MigrateLegacy(SavedCameraSequence record)
    {
        if (record.Keyframes == null || record.PendingGroup == null || record.Keyframes.Length > CutsceneValidator.MaxSteps
            || record.PendingGroup.Length > CutsceneValidator.MaxGroupChildren
            || !double.IsFinite(record.ReturnDuration) || record.ReturnDuration < 1 || record.ReturnDuration > 10
            || !Enum.IsDefined(record.ReturnEasing) || !double.IsFinite(record.PowerStart) || record.PowerStart <= 0
            || !double.IsFinite(record.PowerEnd) || record.PowerEnd <= 0)
            throw new InvalidOperationException("Invalid camera sequence settings.");

        var warnings = new List<string>();
        var cutscene = new Cutscene
        {
            Name = "Migrated sequence",
            Settings = new CutsceneSettings
            {
                // Legacy playback never blended and was relative to the live camera.
                BlendSteps = false,
                ReturnToStart = record.ReturnToStart,
                ReturnDuration = record.ReturnDuration,
                ReturnEasing = record.ReturnEasing,
                ReturnPowerStart = Math.Clamp(record.PowerStart, 0.1, 20),
                ReturnPowerEnd = Math.Clamp(record.PowerEnd, 0.1, 20),
            },
            Steps = record.Keyframes.Select(k => (k ?? throw new InvalidOperationException("Missing keyframe.")).ToStep(warnings)).ToList(),
        };
        CutsceneValidator.Require(cutscene);

        List<CameraStep>? pending = null;
        if (record.PendingGroup.Length > 0)
        {
            pending = record.PendingGroup.Select(k => (k ?? throw new InvalidOperationException("Missing keyframe.")).ToStep(warnings)).ToList();
            CutsceneValidator.RequireSteps(pending);
        }
        return new CameraSceneState(cutscene, pending, warnings);
    }
}
