using System.Collections.Generic;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.CameraControllerOverrideLib.Persistence;
using MeowSci.KsaAbstractions.Persistence;

namespace MeowSci.CameraControllerOverrideLib;

/// <summary>
/// Scene save: the edited cutscene (steps + settings + name) and any group being built, under the
/// existing <c>camera-controller-override</c> v1 record. Legacy keyframe records migrate on load.
/// Playback state is transient: the cutscene restores stopped, ready to Play from the loaded
/// native camera pose. The library is global and not part of scene saves.
/// </summary>
public partial class CameraControllerOverrideSubmod : ISaveParticipantSource
{
    public const string SaveId = "camera-controller-override";

    public IEnumerable<ISaveParticipant> SaveParticipants => new[]
    {
        new SaveParticipant<SavedCameraSequence>(SaveId,
            capture: () => CameraSaveMapper.Capture(_editor.Cutscene, _editor.PendingGroup),
            reset: () =>
            {
                _player.Stop();
                SetCutscene(new Cutscene(), null);
            },
            restore: (record, context) =>
            {
                var state = CameraSaveMapper.Restore(record);
                foreach (string warning in state.Warnings) context.Warn(warning);
                SetCutscene(state.Cutscene, state.PendingGroup);
            },
            order: 210,
            validate: record => _ = CameraSaveMapper.Restore(record)),
    };
}
