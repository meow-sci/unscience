# camera-controller-override.lib

Camera cutscene designer used by Unscience (**Camera Animations**) and the development host. See
[feature documentation](../camera-controller-override/README.md) for controls, step types,
settings and architecture.

- `Model/` — serializable cutscene recipes, validation and editing rules (no KSA dependency)
- `Runtime/` — pose math, step runtimes and the blended timeline (`Brutal.Numerics` only)
- `Persistence/` — scene-save mapper (incl. legacy keyframe migration) and the global library
- `Game/` — target frames, camera read/write, orbit-camera hand-back
- `UI/` — floating step editor window and form helpers

## Scene saves

Saves the edited cutscene (name, steps, groups, settings) and any open group in the
`camera-controller-override` record, stamped with `Cutscene.CurrentVersion`. Data of any other
version (scene records and library files) is ignored — no migration or compatibility shims. Bump
the version on every saved-shape/meaning change. Restores stopped. Playback progress, captured
start pose and the library are not part of the scene.

Scene persistence is registered by the Unscience host through `ISaveParticipantSource`; standalone development hosts retain their existing lifecycle. Use ordinary KSA Save/Load. See [save behavior](../unscience/README.md#scene-saves) and the [design plan](../plans/SAVES.md).
