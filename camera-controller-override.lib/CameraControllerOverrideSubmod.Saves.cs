using System;
using System.Collections.Generic;
using System.Text.Json;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.CameraControllerOverrideLib.Persistence;
using MeowSci.KsaAbstractions.Persistence;

namespace MeowSci.CameraControllerOverrideLib;

/// <summary>
/// Scene save: the edited cutscene (steps + settings + name) and any group being built, as a
/// <see cref="CameraSaveData"/> carrying <see cref="Cutscene.CurrentVersion"/>. A record from
/// another version (or an invalid one) is ignored and reported; nothing is migrated, and the
/// scene starts with an empty cutscene. Playback state is transient: restores stopped. The
/// library is global and not part of scene saves.
/// </summary>
public partial class CameraControllerOverrideSubmod : ISaveParticipantSource
{
    public const string SaveId = "camera-controller-override";

    public IEnumerable<ISaveParticipant> SaveParticipants => new ISaveParticipant[] { new CameraSaveParticipant(this) };

    private sealed class CameraSaveParticipant : ISaveParticipant
    {
        private readonly CameraControllerOverrideSubmod _owner;

        public CameraSaveParticipant(CameraControllerOverrideSubmod owner) => _owner = owner;

        public string SaveId => CameraControllerOverrideSubmod.SaveId;

        // The coordinator's envelope version stays fixed: a mismatch there would retain the old
        // record and block saving current edits. Data versioning lives inside the payload.
        public int SaveVersion => 1;
        public int RestoreOrder => 210;

        public JsonElement CaptureState()
            => SaveJson.ToElement(CameraSaveMapper.Capture(_owner._editor.Cutscene, _owner._editor.PendingGroup));

        public void ResetState()
        {
            _owner._player.Stop();
            _owner.SetCutscene(new Cutscene(), null);
        }

        public Action PrepareRestore(JsonElement state, SaveRestoreContext context)
        {
            CameraSceneState? restored;
            try
            {
                restored = CameraSaveMapper.Restore(state);
            }
            catch (Exception ex)
            {
                return () => context.Info($"Invalid camera cutscene data ignored: {ex.Message}");
            }
            if (restored == null)
            {
                int? version = CameraSaveMapper.ReadVersion(state);
                return () => context.Info($"Camera cutscene data version {version?.ToString() ?? "unknown"} ignored (current {Cutscene.CurrentVersion}).");
            }
            return () => _owner.SetCutscene(restored.Cutscene, restored.PendingGroup);
        }
    }
}
