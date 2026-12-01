# Camera Controller Override — Camera Cutscene Designer

> Distribution: only the `unscience` mod is shipped. This project is retained as a development
> boundary; build artifacts stay in `bin/`. See [distribution](../README.md#distribution).

Design repeatable camera cutscenes around the followed vehicle: zooms, spirals, orbits, pans,
look-arounds and shakes, chained into a sequence (with simultaneous groups), smoothly blended,
and saved to a library so the same shot plays on any vehicle.

Shown in Unscience as **Camera Animations** (standalone dev host: F11 window).

## Concepts

- **Cutscene** — a name, an ordered list of steps, and its global settings. Self-contained: it holds
  no vehicle reference, so it can be saved to the library and replayed on any target.
- **Target-relative** — every step is expressed relative to the camera's follow target in a
  chosen reference frame. Playback starts from the live camera, reads its offset from the target
  (`Camera.PositionCce`) and writes the camera back the same way.
- **Pose model** — internally a shot is `(focus, distance, azimuth, elevation, roll, look yaw,
  look pitch)`. Steps interpolate those numbers; the camera position/orientation is derived from
  them each frame. Because poses are plain numbers, steps chain, blend and group without
  quaternion or wrap-around artefacts.

### Angles and frames

- **Azimuth** = camera position around the target: `0` behind, `90` right side, `180` in front,
  `-90` left (counter-clockwise seen from above).
- **Elevation** = camera height angle: positive is above the target, looking down (±90).
- **Reference frame** (cutscene setting):
  - *Vehicle (chase)* — the vehicle's control (helm) frame, same construction as KSA's Chase
    camera: X forward, Y left, Z up. Default.
  - *Local horizon* — east/north/up at the target (KSA's Surface frame); falls back to Vehicle.
  - *Stars (inertial)* — ecliptic axes; ignores target orientation.
  - *Lock at start* samples the frame once at Play instead of turning with the target.
- **Distance unit** — metres, or *target radii* (`IFollowable.MeanRadius`) so one cutscene fits a
  small capsule and a large rocket.

## Step types

| Step | What it does | Key settings |
|------|--------------|--------------|
| Snap | Instant cut (no duration) to a complete, exact shot; the next step continues from it. Not allowed in groups | Distance, azimuth, elevation, roll, look yaw/pitch, focus X/Y/Z; *Capture from camera* fills all of them |
| Zoom | Move from where the previous step ended to an **end distance** (fixed, independent of duration) | End distance; optional end azimuth+elevation. Opening step only: optional explicit start distance/angles |
| Spiral Zoom | Zoom + roll around the line of sight | Zoom settings + roll degrees |
| Zoom To Offset | Zoom while the focus slides from the target centre to a target-relative point | Zoom settings + focus X/Y/Z (frame axes) |
| Move | Starts from wherever the camera is (ideal after orbits, whose end shot is hard to predict) and eases distance, azimuth, elevation and roll | Per value: Keep / Set to (absolute; angles take the short way) / Change by (fixed difference); optional Look at target (removes look-away); *Capture as targets* |
| Orbit | Circle the target around the camera's own up axis at constant distance — always travels around the target, from any viewpoint in any frame | Degrees (positive = camera moves to its right) |
| Loopy Orbit | Orbit with a wave above/below the orbit plane that starts and ends on the plane | Degrees, wave interval, wave height (°) |
| Pan | Slide along the camera's own right/up/forward axes while it keeps watching the focus | Right/Up/Forward distance |
| Rotate | Turn the view (yaw/pitch) without moving | Yaw (+ right), pitch (+ up) |
| Shake | Head-shake that settles back on the original view | Count, amplitude |
| Hold | Keep the shot | Duration |
| Group | Run steps simultaneously; their changes are summed | Built with Start/Finish Group |

Every step except Snap has duration, easing (Linear, Ease In = accelerate, Ease Out = decelerate,
Ease In-Out) and easing powers.

**Continuity.** Every step starts exactly where the previous step ended (verified for every kind
from random start poses, including near the frame's poles). There are no accidental cuts:
- a **Snap** is the only way to cut mid-cutscene, and it is explicit;
- only the **opening step** (first in the cutscene, or a group that is first) may give a zoom an
  explicit start distance/angles — a cut from the live camera at Play. On any later zoom those
  fields are hidden and ignored ("Continues from the previous step"); moving the step back to the
  top re-enables them. For a reproducible opening shot, start the cutscene with a **Snap**.
- **▶ play from this step** starts from the live camera and ignores the step's explicit start.

*Capture end* (zooms), *Capture as targets* (Move) and *Capture from camera* (Snap) copy the live
camera relative to the target, in the cutscene frame, so you can frame a shot with the mouse and
record it. Continuing zooms reach their end azimuth the short way round; an opening zoom with
explicit start angles sweeps exactly as typed (0 → 360 is a full turn).

## UI

1. **Cutscene** — name, library dropdown, *Save to Library* (overwrites a same-named entry),
   *Load*, *Delete* (confirmed), *New*, rescan.
2. **Playback** — status, progress, Play / Pause / Resume / Stop. Pause freezes the shot.
   **Speed** (0.1×–10×, presets 0.25× / 0.5× / 1× / 2× / 4×) is a preview aid: it scales cutscene
   time uniformly (steps, easing, blends, settle, return-to-start) without changing any authored
   duration, also applies to step previews, and is shown in the status ("Playing step 3 @ 4×").
   Session-only: not saved with the cutscene, the library or scene saves.
3. **Add Step** — a dropdown of step types and **Add**, which opens that type's floating editor window
   (OK / Cancel). **Start Group** routes subsequent adds into a pending group (edit/remove its
   steps); **Finish Group** (2+ steps) adds it as one sequence entry; **Cancel Group** discards it.
4. **Sequence** — one row per step with a summary and buttons: **▶** play from this step,
   **Edit** (same editor window, pre-filled, Save / Cancel), **-** / **+** move earlier/later (a group moves
   as a unit), **✕** remove. Group members are listed under their group with Edit / ✕.
5. **Cutscene Settings** — frame, lock, distance unit, blending, end behaviour.

The editor is a normal floating window, not a dimming modal: while it is open the rest of the
cutscene UI is locked and the editor stays in front of it, but the game view stays fully visible and
the camera can still be dragged to frame a shot for *Capture*. Its action row is Preview / OK (Save)
/ Cancel (red), equal width. **▶ Preview** plays just the draft step from the live camera and glides
back.

## Global settings

| Setting | Default | Meaning |
|---------|---------|---------|
| Blend steps | on, 200 ms (0–2000) | Bridge each step boundary so speed/direction turn smoothly instead of snapping (a Snap is never blended). |
| Leave camera at end | off | Stop where the last step ended and hand the camera back there (see below). |
| Settle time / easing | 1 s, Ease In-Out | Leave-camera-at-end only: how the orbit camera's unsupported parts (roll, look-away, off-centre focus) ease out before hand-back. 0 = instant. |
| Return to start | on | When not leaving the camera, glide back to the pose playback started from (duration/easing). Off = the stock camera snaps back to its own view. |
| Reference frame / Lock at start / Target radii | Vehicle / off / off | See above. |

**Blending.** The blend window (centred on the boundary) is replaced by a smooth bridge curve: a
per-value cubic Hermite from the outgoing step's pose and velocity at the window start to the
incoming step's pose and velocity at the window end. Position and velocity stay continuous even
when the steps meet at very different speeds (e.g. an Ease In zoom ending at 900 km/s into an Ease
Out zoom starting at 100 km/s: the zoom decelerates smoothly through the window). The curve is
Fritsch–Carlson limited, so a value moving one way (distance during a zoom-in) never overshoots,
backs off or passes through the target; a value that reverses (+15° then −15° roll) turns round
smoothly, and a longer blend rounds off more of that peak. Blending cannot invent speed where both
sides ease to zero (Ease Out → Ease In still slows at the boundary). Verified numerically in
`camera-saves.tests`.

**Leave camera at end.** The camera stays where the last step put it; nothing is reset.
- *Fly camera*: it integrates from the live transform, so the exact end pose (roll included) is kept.
- *Orbit camera*: KSA's orbit camera can only look straight at its focus, level in its own reference
  frame (no roll, no look-away), and rebuilds its pose every frame from `OrbitView`
  azimuth/elevation/distance-power plus spring-smoothed copies. So after the last step a **settle**
  phase eases (settle time + easing) from the end pose into the nearest shot it can hold: same camera
  position, looking at the orbit focus, level in the orbit camera's reference frame — for a spiral
  that means the roll eases back to level. Then every orbit value (including the private spring
  targets/velocities) is seeded to reproduce that shot, so the stock camera continues with no snap.
  The only remaining limit is the orbit camera's minimum distance (0.5 × target radius).
  The settle shows in Playback as "Settling into the orbit camera".

## Architecture (`camera-controller-override.lib`)

| Folder | Contents | KSA dependency |
|--------|----------|----------------|
| `Model/` | `Cutscene`, `CutsceneSettings`, `CameraStep` (serializable recipe), `StepKind`, `CutsceneValidator`, `CutsceneEditor` (add/move/group rules), `StepSummary` | none |
| `Runtime/` | `CameraPose`, `PoseGeometry`, `AngleMath`, `StepRuntime` + per-kind runtimes, `CutsceneTimeline` (chaining, blending, return) | `Brutal.Numerics` only |
| `Persistence/` | `CameraSaveData` + `CameraSaveMapper` (versioned scene save), `CutsceneLibrary` | none |
| `Game/` | `TargetFrame` (frame resolution), `CameraRig` (read/write camera), `OrbitHandback`, `LiveCamera` | KSA |
| `UI/` | `StepEditorWindow`, `StepFields`, `Fields` | ImGui |
| root | `CameraControllerOverrideSubmod` (+ `.Sequence/.Playback/.Library/.Saves` partials), `CutscenePlayer`, `CameraControllerOverridePatches` | KSA |

- **`CutscenePlayer`** — Play/Preview/Pause/Resume/Stop; on the first frame builds a
  `CutsceneTimeline` from the live camera pose. Evaluation is stateless (pure function of time),
  so pause, play-from-step and preview are trivial. Drives only the main camera
  (`ViewportRegistry.IsMainCamera`); one controller per frame (rebinds after a camera-mode switch).
- **`CameraControllerOverridePatches`** — prefix on `OrbitController.OnFrame` and
  `FlyController.OnFrame`; skips the stock update while the player is active and remembers the main
  camera for *Capture*.
- **Public API** — `CameraControllerOverrideSubmod.Instance`: `Cutscene` (live edited cutscene),
  `SetCutscene(...)`, `Play(firstStep)`, `Player`.

## Library

`<KSA user dir>/.unscience/camera-cutscenes/<name>.json` — one validated JSON cutscene per file
(steps + settings + `Version`). Names must be valid file names (no separators, no leading dot,
≤ 64 chars). Writes go through a temp file. Library files are global: not part of any scene save.
Files of another data version are not listed or loaded (they are left on disk untouched).

## Scene saves

Saves the edited cutscene (name, steps, groups, all settings) and any group being built, under the
`camera-controller-override` record, as `{ Version, Cutscene, PendingGroupSteps }`. Restores
stopped, ready to Play from the loaded native camera pose. Playback progress, the start pose, the
frame snapshot, the remembered main camera, the preview speed and the library are not part of the scene.

**Versioning — no backwards compatibility.** `Cutscene.CurrentVersion` versions everything this
submod saves (scene record and library files). Bump it on any change to the saved shape or meaning.
On load, data with any other version (including everything written before versioning, e.g. the old
speed-based keyframe records) is **ignored**: reported as info, the scene starts with an empty
cutscene, and the next save writes the current version. There are deliberately no migrations or
compatibility shims (owner decision; this overrides the general save-compatibility rule for this
submod). The coordinator's envelope version stays 1 so an ignored record never blocks saving.

Scene persistence is registered by the Unscience host through `ISaveParticipantSource`. See
[save behavior](../unscience/README.md#scene-saves) and [saves acceptance](../plans/saves-acceptance.md).

## Tests

`dotnet run --project camera-saves.tests` — geometry round trips, every step kind (fixed distances
independent of duration, angle sweeps, scaling), timeline chaining, blend position/velocity
continuity, step-to-step continuity for every kind, Snap, opening-only explicit starts,
return/hold, editor ordering/grouping, save round trip, other-version data ignored, invalid-data
rejection and the library. `ksa-upgrade.tests` pins the `OrbitController` reflection
targets used by *Leave camera at end*. Native in-game playback still needs a manual pass.

## Dependencies

HarmonyLib (controller prefixes, reflection lookups), KSA (`Camera`, `OrbitController`,
`FlyController`, `Vehicle` frames), `ksa-abstractions.lib` (easing, ISubmod, persistence).
