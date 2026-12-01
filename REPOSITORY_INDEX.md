

## Runtime networking startup and regressions

`Shared/RuntimeBootstrap.cs` is compiled into the Unscience entry module, not ksa-abstractions or a shipped helper DLL. It is synchronized with gatOS/purr2d2 and performs early preload plus once-per-entry binding diagnostics. `tools/check_runtime_bootstrap.py` builds the game-free fixtures under `tests/runtime-bootstrap` and runs 19 isolated scenarios. See [shared policy](Shared/README.md).
# KSA Mod Experiments - Repository Index

This document serves as a comprehensive index of all mods and libraries in this KSA mod experiment project. It's designed to help AI agents and developers quickly discover existing functionality and understand the purpose of each mod.

> **Game integration scope:** for how each feature plugs into KSA (Harmony patches, reflection, game types, shaders, assets) and how to check what a game update breaks, start at [`scope/FULL_SCOPE.md`](scope/FULL_SCOPE.md) and its master index [`scope/game-integration-surface.md`](scope/game-integration-surface.md). Keeping `scope/` current is mandatory — see [`AGENTS.md`](AGENTS.md).

## KSA 5949 compatibility and discovery

Current baseline: **2026.11.25.5949**, previous **2026.11.16.5901**. Full evidence, old/new game
seams, managed checks and native acceptance: [upgrade review](plans/KSA_5949_UPGRADE.md).

| Projects | Upgrade responsibility |
|---|---|
| iron-man.lib / iron-man.tests | `FindSerialize` binds the 4-parameter internal `Part.GetReferenceWithChildren` (5939); the old exact lookup rolled back every Iron Man patch |
| ksa-abstractions.lib (Persistence) / saves.tests | `NativeSaveHooks` carries scene state across KSA star-system switches (`SaveSystemSwap.RequestLoad` / `Program.SwapSystem`) and accepts contained-system loads (`PlanLoad`) |
| pebbles.lib / pebbles.tests | Slot-based `ReleaseViewport`; retirement covers `GroundClutterGpuResources` + terrain curvature; detached arrays free per-planet VRAM; collider-less replacements refused where the 5903 planet mesh has no structure (Luna, Mars, Earth trees); disabled types keep stock collision |
| blinky.lib | `RocketFeedCheck`: diagnostics require every core of a gas-generator rocket to reach a tank |
| byo-music.lib | Vessel playback uses `SfxChannel` (pre-existing `"Sfx"` miss) |
| ksa-upgrade.tests / kitchen-sink.tests probe | `Ksa5949Checks` real-DLL seam pins; probe `ParameterTypes`/`ParameterNames`/`ReturnTypes` |
| camera-controller-override.lib / camera-saves.tests / ksa-upgrade.tests | Post-5949 rework into the target-relative cutscene designer; `CameraCutsceneChecks` pins the private `OrbitController.GetFrame2Ecl` + spring fields used by hold-at-end |

Sidecar IDs/versions are unchanged. All 23 managed suites and the 19-case startup harness pass;
native game acceptance is pending. Decision recorded: pre-5949 DOH kittens that boarded without a
roster entry are unseated by native 5946 seat validation on first load.

## KSA 5901 compatibility

Previous baseline: **2026.11.16.5901**, from **2026.11.10.5801**: [upgrade review](plans/KSA_5901_UPGRADE.md).

| Projects | Upgrade responsibility |
|---|---|
| blinky.lib | Diagnostics follow `EngineController.Rockets` → `Rocket.Cores` (replaced `Cores`) |
| pebbles.lib / pebbles.tests | Residency release skips viewports without a clutter slot (5875 compaction; Apply/replay had thrown) |
| iron-man.lib / iron-man.tests / iron-man-flight.tests | `IronManStaleConnectorGuard` keeps owned anchor connections through native `DropStaleConnectors`; RCS invalidation runs the pending recompute before the new Zero reset |
| you-didnt-see-anything.lib / tests | Crew Clock window hidden with the GameTime gauge |
| ksa-upgrade.tests | `Ksa5901Checks` real-DLL seam pins; free-fallin live shaders found via the build-time KSAFolder |
| wing-walker / wing-walker.native-tests | Native `<Control />` on both mounts (5823 per-zone crew control); three-argument animation surface with `loop = true` default |
| sphinx.lib | Comment/scope only: static pipeline now 9 sets |

Sidecar IDs/versions are unchanged. All 23 managed suites and the 19-case startup harness pass;
native game acceptance is pending. One decision is open: Iron Man Auto modes on an incapacitated
kitten.

## KSA 5801 compatibility

Previous baseline: **2026.11.10.5801**, from **2026.10.25.5707**: [upgrade review](plans/KSA_5801_UPGRADE.md).

| Projects | Upgrade responsibility |
|---|---|
| ksa-abstractions.lib | GameDataReference resolved graph construction/material unwrapping; no scene state |
| iron-man.lib / iron-man.tests | 11-argument Part seam; native anchor module envelope, isolated world/blueprint serializers and legacy Id migration; same v1 payload |
| humble-arteest.lib / ksa-upgrade.tests | Paint bits 13–30, 6:6:6, native highlight isolation; pure production shader source transform and real-DLL probes |
| war-paint.lib (extracted from DOH) | Follow resolved character/material/texture links instead of removed reflective Get |
| pebbles.lib / pebbles.tests | Native keys/lists, optional curvature and terrain-fade capture/replay, native stride-buffer and terrain-resource ownership |
| rocky-mcrock-face.lib / bloomin-onion.lib | Resolved material/mesh/texture/glTF graph links, normal-slot catalog, original-reference restoration |
| pyro.lib | Moved template registry, direct template instances, runtime SI pressure/density |
| free-fallin.lib | Resolved canopy material/texture links, unchanged saved appearance |
| kitchen-sink.lib / kitchen-sink.tests | Capsule window model keys, unchanged render/save ownership |
| zippo.lib | Private Disco templates copy native Key |
| thug-life.lib / graffiti.lib / pebbles preview | Explicit native pipeline input/stage disposal; live target color formats retained |
| byo-music legacy host | Strict Ref/array sound XML, same public asset IDs |

Sidecar IDs/versions are unchanged; Iron Man's native XML carrier changes with legacy migration.
All 19 managed suites and the 19-case startup harness pass; native game acceptance is pending.

## 5801 despawn / shutdown follow-up

- **doh.lib / doh / doh.tests**: **Smite / Smite All** use native `VehicleDestroyBuffer` inputs
  (Kill/Abandoned), before render-list refresh. Custom despawn/unload destruction and the standalone
  DOH physics hook are removed. Private War Paint slots release after native death; reusable presets
  remain. Default offset (1, 1, -2) m and saved payloads are unchanged. 76 managed checks plus real-DLL
  frame-order checks; [evidence and native acceptance](plans/DOH_NATIVE_KILL_5801.md).
- **unscience**: GameShutdownPatches prefixes native Program.Dispose to join workers/drain the device
  and call idempotent Unload before native resource destruction; compile-only Planet.Render.Core reference.
- **graffiti.lib / ksa-upgrade.tests**: ownership-aware GPU cleanup shared by Dispose and scene reset;
  production-Harmony ordering/late-unload and unused/textures-only cases, real native Dispose signature.

[Evidence and pending native acceptance](plans/DOH_DESPAWN_5801_FOLLOWUP.md). Scene-save IDs/versions unchanged.

## Distribution policy

### [You Didn't See Anything](you-didnt-see-anything.lib/README.md)

- `you-didnt-see-anything.lib`: optional F2 window retention, actual ImGui platform-viewport
  filtering and stock gauge exclusion; scene-saved configuration with disabled reset defaults.
  `Purr2D2UiPatches` optionally opens purr2d2's own submission gates, restricts HUD panels to
  detached hosts and guards custom input/gesture ownership without changing the F2 flag.
- `you-didnt-see-anything`: thin development StarMap host; only Unscience ships the feature.
- `you-didnt-see-anything.tests`: executable save-adapter, dispatch and window-policy checks plus
  real CURRENT KSA.dll UI-gate/callback-order probes; native graphics/input are outside its scope.
- `you-didnt-see-anything.patch-tests`: production Harmony installers/transpilers and the shared
  fallback hook against native-independent game fixtures; callback counts, mid-frame disable,
  fail-closed gate validation, rollback and preservation of foreign patches.
  Includes purr2d2's existing Harmony postfix, panel guards, custom input and gesture transitions.
- Game/ImGui hooks, native acceptance and validation: [implementation record](plans/YOU_DIDNT_SEE_ANYTHING.md)
  and [UI integration](scope/ui-customization.md#you-didnt-see-anything-5801).

`unscience` is the only shipped/publishable mod. Individual `.csproj` files remain code boundaries;
legacy standalone hosts compile into `bin/` but have no deployment target. Feature libraries are
bundled only through explicit project references. See the root README for installation migration.

## Scene persistence

Final feature coverage and validation limits: [save acceptance](plans/saves-acceptance.md).

All bundled features participate in scene saving, with explicit native/global/transient policies.
The existing Unscience host attaches `unscience.json` to native KSA saves; shared contracts, storage,
part references and lifecycle hooks live in `ksa-abstractions.lib/Persistence`. Feature-owned
`*.Saves.cs` / `*.Persistence.cs` files implement capture/reset/replay. Start at
[scene-save usage](unscience/README.md#scene-saves), [implementation plan](plans/SAVES.md),
[coverage matrix](plans/saves-state-inventory.md), and [save integration](scope/saves.md).

### [saves.tests](saves.tests)
Managed production Harmony-hook fixtures and storage/coordinator regression checks for native
load timing, failure isolation, reset ordering, JSON integrity, bounded files and retained state.
Includes KSA 5482 failed-write (`Write()` returns false → no sidecar, failure status) and
unreadable-save (reported once, scene unchanged) checks, and (5638) a legacy `parts-now` record
from the removed Parts Now submod that must load, be reported, and be carried forward unchanged.

### [camera-saves.tests](camera-saves.tests)
Managed checks over the linked production camera cutscene `Model/`, `Runtime/` and `Persistence/`
code: pose geometry round trips, every step kind (fixed distances, angle sweeps, scaling), blended
timeline position/velocity continuity, cuts, return/hold, editor grouping, scene-save round trip,
other-version data ignored (no migration), step-to-step continuity for every kind, Snap, and the cutscene library. References only `Brutal.Numerics.dll`.

### [world-saves.tests](world-saves.tests)
Managed world-recipe/DTO round-trips for rings, canopy, static transforms and stable target data.
Tests do not initialize KSA's native renderer.

## Core Libraries

### [ksa-abstractions.lib](ksa-abstractions.lib)
Shared library with common abstractions used across multiple mods. Provides utility classes and base functionality.
- `VehicleProvider` — get all vehicles or the controlled vehicle from `Universe.CurrentSystem`
- `GameSaveProvider` — `CanSaveNow` + `TryMakeSave(name)` around KSA's built-in save path (`SaveName.TryAccept` → `UncompressedSave.Make`), so mods write saves exactly like the GAME SAVES window; used by save-yourself
- `CelestialProvider` — get all celestial bodies (`Celestial`) or all orbiters (`IOrbiter`) from `Universe.CurrentSystem`
- `SimTimeProvider` — wrapper for `Universe.GetElapsedSimTime()`
- `ReflectionHelpers` — utility for safe field/property access via reflection
- `PartHelpers` — recursive part tree helpers
- `ISubmod` — generic submod interface used by unscience supermod: `Name`, `Initialize()`, `Update(dt)`, `RenderContent()`, `Dispose()`
- `HotkeyGuard` — mandatory Harmony prefix on `GameSettings.OnKeyAll` that swallows game hotkeys while an ImGui text input has focus (KSA 5482 mouse-button bindings bypass it)
- `PartRenderFilter` — shared, owner-registered part-mesh hiding for KSA 5482+: one prefix/postfix set on `PartTreeRenderData.Compose`/`ComposeDynamic`/`ComposeGlass` compacts hidden parts out of the per-frame instance and dent lists; fails open; raytraced IVA not filtered. Used by blinky, its-so-shiny and Kitchen Sink; model-scoped registrations hide only exact static models while sharing compaction
- `IvaForceRender` — Kitchen Sink's independent IVA-interior toggle plus owner requirements (`EffectiveEnabled`); restores non-shadow-proxy template flags when the last owner releases/unpatches. Flight and editor visibility follow those switches; only the constructor is patched. The unconditional editor `Compose` override is removed on 5801.
- `PhysicsFrameHook` — shared `Program.PrepareFrame` simulation handoff (queued mutations, `BeforePhysics`, deferred world changes); validates before existing foreign call-wrapper transpilers, diagnoses/cleans failed installations, and `JoinOrbitReaders()` waits for KSA 5482's nearest-orbit job before vessel moves
- `HiddenUiFrameHook` — Harmony prefix on `Program.OnDrawUiConsole` that replays a host's registered `BeforeGui`/`AfterGui` per-frame work while the game HUD is hidden (F2), because StarMap's `[StarMapBeforeGui]`/`[StarMapAfterGui]` targets are skipped by the game in that state; used by unscience
- `PngLibrary` / `PngFileBrowser` — shared `.unscience/pngs` catalog and reusable ImGui filesystem picker; every filesystem PNG import is copied into this one auto-uniquifying library, used by graffiti and free-fallin
- `EasingType` enum + `EasingHelper.ApplyEasing()` — shared easing utility (Linear/EaseIn/EaseOut/EaseInOut with power params); used by zippo.lib, garrys-torch.lib, camera-controller-override.lib
- `XkcdColorHelper` — cached reflection-based lookup of all ~950 `KSAColor.Xkcd` named colors; provides `GetAll()`, `FindByName()`, `GetNames()`; used by zippo.lib

---

## Vehicle Manipulation Mods

### [dent-wizard](dent-wizard) / [dent-wizard.lib](dent-wizard.lib)
Camera-origin vessel launcher bundled in Unscience. Filterable source dropdown shows live total mass in kg and includes EVA kittens
and debris. One-shot or toggleable **Automatic mode** mesh/EVA-sphere/terrain clicks fire at target-relative speed (default 5 m/s;
drag 0.1–100, manual finite values >=0.001 with no upper clamp). Inherits orbital and hit-point spin
velocity, uses the safe shared physics handoff, and rejects stale targets/native teleport failure.
Source orientation/spin are preserved; cross-parent launches use the target body. Native state saves
normally; form, automatic/armed gesture and pending shot reset on load. See the README for ballistic limitations.

### [dent-wizard.tests](dent-wizard.tests)
Managed production launch arithmetic and teleport-boundary checks: orbital perpendicular intercept,
shared velocity boost, spin, speed limits, handoff snapshot/timestamp, changed worlds/parents,
rejection handling, rotating terrain, one-shot dispatch, scene reset and unload. Also verifies
Kitchen Sink G-load protection survives launch without changing unrelated targets. No native renderer or collision simulation.

### [the-tick](the-tick) / [the-tick.lib](the-tick.lib)
Per-vessel indestructibility bundled in Unscience. Filterable vessel picker, **Make Indestructible** and
**Protect Controlled Vessel** buttons, and an active table with per-row Delete. For exact registered vehicle
instances, every part reports a `double.MaxValue` crash tolerance (Harmony prefix on `Part.CrashTolerancePascals`,
owner resolved through `Part.Tree.OwningVehicle`) so contact-pressure part failure never trips, and the
kitten hard-landing, G-load and 200 kPa dynamic-pressure destruction events from `PhysicsBubble.DetectStructuralFailure(VehicleUpdateState, SimStep)`
is discarded by a prefix/postfix pair while load telemetry stays native. Shared `PartTemplate` XML data is never
mutated, so other vessels built from the same parts remain destructible. Protected vessels no longer dent.
Saves protected IDs in a version-1 `the-tick` record and rebinds them after native reconstruction; vanilla/missing
records clear it, and missing or ambiguous targets produce diagnostics. Independent of Kitchen Sink's G-load protection.
- **the-tick.lib**: `TheTickSubmod`, `TickProtection` (public concurrent identity registry), `TheTickPatches`
  (guarded Apply/Remove installed by both hosts).

### [the-tick.tests](the-tick.tests)
Managed fixtures link the production registry, patches and adapter: per-part/sub-part tolerance override and
identity isolation, part-failure and fragment-guard suppression, G/pressure threshold matrix with preserved
telemetry, pre-existing event preservation, prune/unpatch, concurrency and real-adapter save round-trip,
rebind, legacy/vanilla and invalid-target cases. Native collision/ImGui acceptance remains in-game; see its
[README](the-tick.tests/README.md).

### [save-yourself](save-yourself) / [save-yourself.lib](save-yourself.lib)
Timed auto saves bundled in Unscience. Panel with a **Prefix** text box (alphanumeric, `_`, `-`; empty means
`autosave_`; max 48 chars), an **Enable auto save** checkbox (off by default), an **Interval (s)** drag (5–300,
default 30) and **Save Now**. Every N wall-clock seconds it writes a new KSA save named `<prefix>_YYYYMMDDTHHMMSS`
through the game's own path (`GameSaveProvider.TryMakeSave` → `SaveName.TryAccept` → `UncompressedSave.Make`), so
native hooks and the Unscience sidecar behave as for a manual save. A due save waits while no world is loaded or the
vehicle editor is open. Settings are a global preference in `.unscience/save-yourself.toml` (not game-save data);
countdown and history are transient.
- **save-yourself.lib**: `SaveYourselfSubmod`, `AutoSaveController` (injected game access), `AutoSaveSettings`,
  `AutoSaveNaming`, `AutoSaveSettingsStore`. No Harmony patches, no save participant.

### [save-yourself.tests](save-yourself.tests)
Managed checks for naming, prefix sanitising/validation, interval clamping, countdown/wait/failure behaviour and
settings-file round-trips (missing, partial, wrong-typed, out-of-range and malformed files). Native save
timing/UI acceptance remains in-game; see its [README](save-yourself.tests/README.md).

### [eternal-flame](eternal-flame) / [eternal-flame.lib](eternal-flame.lib)
Infinite fuel and electricity hack. Monitors selected vehicles and periodically refills fuel tanks and battery charge at a configurable interval.
- Filterable vehicle combo box for selection
- Add/remove vehicles to a monitored list
- Per-vehicle **Fuel** and **Elec** toggles
- Configurable refill interval (0–5000ms drag slider)
- Fuel and battery refills both run from the `Universe.ExecuteNextVehicleSolvers` prefix, before the vehicle worker snapshots module state, so burns no longer overwrite fuel refills (root cause of the refill-during-burn report; in-game confirmation pending)
- F11 window toggle

### [garrys-torch](garrys-torch) / [garrys-torch.lib](garrys-torch.lib)
Vehicle welding system. Attaches one vehicle to another with support for position offsets, rotation, and independent X/Y/Z scaling. Welds persist per-frame.
- Vehicle-to-vehicle welding anchored to a **specific part** on the target vehicle (CoM-drift-proof; tracks robotics-moved parts)
- Position and rotation offsets expressed relative to the target part's local frame
- Per-weld rotation offset (pitch/yaw/roll)
- Independent per-axis multipliers of captured full-part scales; preserves authored/animated SubPart scales through inheritance and restores originals on unweld/unload, including nondefault KittenEva avatar size
- Scale drag bounds are UI conveniences only; typed values, APIs, presets and animations can exceed 0.05–20 (also applies to Godzilla)
- Rotation lock toggle and auto-unweld on parent mismatch
- **Collisions** defaults off per weld, with create/edit controls, optional API arguments, and TOML preset persistence (legacy presets default off). Scoped Bepu shape suppression preserves module simulation; disabling/removing a weld restores collisions at the next snapshot.
- Weld updates run through `GarrysTorchPatches` via shared `PhysicsFrameHook` at the `Program.PrepareFrame` simulation handoff, after completed results are applied and before cloth/vehicle/orbit workers start. Source light actuation retains committed progress; teleports use `SimStep.PreviousTime`. The patch validates the call order and is independent of HUD visibility. On KSA 5482 each teleport first joins the nearest-orbit job (`JoinOrbitReaders`), a candidate cause of the weld error spam.
- Multiple simultaneous welds with topological sort for correct ordering
- Red **Delete All Welds** button beside **Create Weld** removes every weld through normal cleanup; disabled when no welds exist
- User-defined presets persisted to TOML (`~/.unscience/garrys-torch-presets.toml`)
- Save weld settings as named presets, load presets into create form
- ImGui control panel with filterable combos (vehicle → part → preset) and bordered weld sections
- **Animation system**: Smooth interpolation of weld position/rotation and each XYZ scale axis with configurable easing (Linear, EaseIn, EaseOut, EaseInOut) and per-power control. Queued animations per weld.
- **Public API**: `GarrysTorchSubmod.Instance` singleton, `CreateWeld`, `ModifyWeld`, `RemoveWeld`, `AnimateWeld`, `FindWeld`, and preset pass-throughs for reuse by other mods
- **Host integration**: install/remove `GarrysTorchPatches` through the host Harmony instance; UI callbacks do not advance welds. The old public `UpdateWelds(dt)` / `UpdateBeforeVehicleSolvers(dt)` entry points were removed to prevent unsafe scheduling.

### [garrys-torch.tests](garrys-torch.tests)
Managed executable linking the production weld-timing Harmony patch against a small game-loop
fixture. Reproduces discarded actuator results and checks result retention, timestamps, pause/warp,
patch removal, and rejection of missing/duplicate/reordered solver seams. Also runs the production
collision patches against game-version Bepu for contact suppression/restoration and checks TOML
preset migration/round-trip. Scale checks link production snapshots, scale APIs, animation queue and kitten Harmony correction to cover authored nested scales, identity unweld, restoration and topology changes. Does not run native KSA.
Startup checks compose real Harmony call wrappers in both installation orders, exercise repeated
apply/remove and failed-install cleanup, and verify the actual KSA DLL's frame signature and ordered
calls through metadata without executing the game. The managed frame retains span locals/branches.
See its [README](garrys-torch.tests/README.md) for usage.

### [Purr2D2.Interop](garrys-torch.tests/purr2d2-interop)
Optional managed cross-mod executable. Compiles the supplied Purr2D2 `GameHooks.cs` directly with
production `PhysicsFrameHook` and `NativeSaveHooks`, using native-independent host/runtime sinks.
Checks both frame patch orders, the exact historical dispatch-anchor failure, retained timing
wrappers, reapply/removal and direct/file load deferral, rejection and replay. Pass
`-p:Purr2D2SourceDir=/absolute/path/to/purr2d2`; the source checkout is not modified. This project
is outside the standard solution and does not execute native KSA.

### [kiwis-marbles](kiwis-marbles) / [kiwis-marbles.lib](kiwis-marbles.lib)
Celestial body welding mod. Repositions planets and moons by welding them to follow other celestial bodies or vehicles at user-defined offsets. Bypasses physics for the source body, rewriting its orbit once per sim step from a Harmony prefix on `Universe.ExecuteNextVehicleSolvers` (after the orbit/vehicle solver results are applied, before the next step is queued).
- Weld any planet or moon to any orbiter (celestial or vehicle)
- CCI-frame offset input with unit scale selector (m / km / Mm / Gm)
- Live offset editing per active weld
- Cross-parent welding: `Celestial.SetOrbit()` + explicit `IParentBody.Children` re-parenting
- Multiple welds with topological sort for correct weld chain ordering
- ImGui control panel (F9 toggle)
- **kiwis-marbles.lib**: `CelestialWeldEntry` (Source/Target/Offset/OriginalOrbit), `CelestialWeldEngine` (per-step repositioning, re-parenting, subtree refresh, Kahn's topological sort), `KiwisMarblesPatches` (solver-step Harmony hook shared by the standalone mod and unscience)

### [zippo](zippo) / [zippo.lib](zippo.lib)
Light control and animation system. Selects vehicles and light parts, controls their intensity and color using the full XKCD color palette, queues single-step transitions, and runs repeating Disco party-light recipes on one light or a whole vehicle.
- Vehicle and light part selection
- Light intensity control (0-1 slider)
- Light color: 950+ XKCD named colors via filterable combobox + custom color picker
- On/off toggle for lights
- **Animation system**: Queue-based single-step animations (max 25/part) interpolating color+intensity with Linear/EaseIn/EaseOut/EaseInOut easing + power control; manual controls locked during animation
- **Disco system**: independent repeating color, moving-assembly actuation, and spotlight beam-spread channels; ordered 1-32 color palettes or deterministic random rainbow hues; per-channel transition/hold/easing plus configurable per-light/channel phase jitter
- **Runtime ownership**: Disco clones per-instance light templates, assigns shared assembly actuators to one owner, and restores owned state on stop, target disappearance, or unload
- Recursive part tree search for light components
- Real-time light property updates
- **Public API** (`ZippoSubmod.Instance`): `GetLightPartInfos()`, `SetLightState()`, `QueueAnimation()`, `ClearAnimationQueue()` for reuse by other mods

### [i-feel-seen](i-feel-seen) / [i-feel-seen.lib](i-feel-seen.lib)
Vehicle render distance override. Allows tracking and toggling render visibility for specific vehicles independent of camera distance.
- Vehicle-selective render override
- Vehicle tracking system
- Per-vehicle visibility toggle
- Vehicle position and orientation patching
- Multi-vehicle management

---

## Camera & View Control Mods

### [hot-pursuit](hot-pursuit) / [hot-pursuit.lib](hot-pursuit.lib)
Part-mounted secondary cameras. Arm placement, click a rendered vehicle part, and Hot Pursuit leases
one of KSA's stock secondary viewports for a live feed welded to that exact surface.
- Mesh-precise placement via `Cursor.GetEgoRay(Program.MainViewport)` + `Part.RayCastEgo`; anchors the
  returned hit sub-part by stable vehicle id and `Part.InstanceId`
- Cameras follow vehicle, robotics, sub-part, floating-origin, and scaled-part motion every frame
- Per-camera part-local XYZ translation, mount-relative pitch/yaw/roll, 15-120 degree FOV, resolution,
  visibility, close/reopen, and removal controls
- Uses KSA's public `ViewportRegistry.TryClaimSecondaryViewport` ownership API and stock viewport
  rendering/window; no custom Vulkan path
- Synchronizes each mounted camera's public nearby-celestial, distance, terrain-height, and altitude
  state after writing its ECL pose, preventing KSA's distant-sphere pass from drawing the nearby body
  as a dark-grey plane/sphere
- KSA 5402's stock `Program.RenderViewport` omits particle, volumetric-exhaust, main
  planet/ocean/cloud, part-glass, and overall-bloom passes for secondary viewports, so these feeds
  are not complete copies of the main renderer; engine plumes and generic particles remain absent
- Shares the four preallocated secondary slots with stock Add Camera and docking cameras; KSA's
  eight-slot registry is sealed after startup, so four is the absolute extra-camera ceiling
- Missing/despawned targets become safely dormant; closed viewport windows release their lease
- `hot-pursuit.lib`: `HotPursuitSubmod`, camera/owner state, ray picker, part-relative pose math,
  `HotPursuitCelestialState`, and `HotPursuitPatches` (selective `FixedController.OnFrame` prefix)
- Session-only state; standalone F11 window and unscience `ISubmod` integration

### [camera-controller-override](camera-controller-override) / [camera-controller-override.lib](camera-controller-override.lib)
Camera cutscene designer ("Camera Animations"). Authors reusable, target-relative camera sequences and plays them on the main orbit/fly camera.
- Every step continues exactly from the previous one; only an opening zoom may set an explicit start, and Snap is the only (explicit) cut
- Step types: Snap (instant cut to a complete captured/typed shot), Zoom / Spiral Zoom / Zoom To Offset (from the previous end to a fixed end distance, optional end azimuth+elevation; opening step may set an explicit start; capture from live camera), Move (from the current camera: per-value keep / set to / change by for distance, azimuth, elevation, roll), Orbit, Loopy Orbit, Pan, Rotate, Shake, Hold, simultaneous Groups
- Add-step dropdown + per-type floating editor window (no screen dim; locks the rest of the UI; OK/Cancel, Save/Cancel for edits, live Preview); sequence list with play-from-here, Edit, -/+ reorder (groups move as one), remove; Start/Finish Group
- Global per-cutscene settings: reference frame (vehicle chase / local horizon / stars, optional lock at start), distances in metres or target radii, step blending (default on, 200 ms), session-only preview Speed (0.1×–10×, not saved), leave camera at end (fly: exact pose; orbit: eases roll/look-away out over a settle time/easing, then seeds the orbit camera) or return to start
- Cutscene library (`.unscience/camera-cutscenes/*.json`) for reuse on any vehicle; scene saves keep the edited cutscene; one data version (`Cutscene.CurrentVersion`) for scene records and library files, other versions ignored (no migration)
- **camera-controller-override.lib**: `Model/` (`Cutscene`, `CutsceneSettings`, `CameraStep`, `CutsceneValidator`, `CutsceneEditor`), `Runtime/` (`CameraPose`, `PoseGeometry`, step runtimes, `CutsceneTimeline` blending), `Persistence/` (`CameraSaveMapper`, legacy `SavedAnimation`, `CutsceneLibrary`), `Game/` (`TargetFrame`, `CameraRig`, `OrbitHandback`, `LiveCamera`), `UI/` (`StepEditorWindow`), `CutscenePlayer`, `CameraControllerOverridePatches` (OrbitController/FlyController `OnFrame` prefix), `CameraControllerOverrideSubmod`

### [glass](glass) / [glass.lib](glass.lib)
Camera FOV control. Provides 8 lens presets (from super telephoto at 15° to fisheye at 120°) and manual FOV adjustment.
- 8 camera lens presets (telephoto, wide-angle, fisheye, etc.)
- Manual FOV slider control
- Real-time FOV adjustment
- Camera.FieldOfView and Camera.UpdateProjection patching
- Game default preset (50°)
- **glass.lib**: `FovController` — programmatic camera FOV control; `SetFov()`, `DisableOverride()`, `ApplyFov()`, `GetCurrentFovDegrees()`.

---

## Information Display & Monitoring Mods

### [kitchen-sink](kitchen-sink) / [kitchen-sink.lib](kitchen-sink.lib)
Random collection of one-off hacks and fixes for KSA. F11 window toggle.
- **See Inside Capsule (Experimental)**: default-off, reversible experiment hides exact stock
  medium/Gemini WindowA/B exterior models through the shared static-model render filter, retains
  native IVA glass, and acquires global IVA visibility without changing the independent toggle.
  Separate v1 `kitchen-sink-capsule-glass` boolean record resets/replays ownership. No shaders/assets
  changed; native alignment/tint/exterior lighting acceptance remains pending.
- **Unlock IVA Camera**: main-view IVA toggle delegates free movement to native `FlyController`
  while preserving IVA mode/audio/ray tracing. Body-relative pose follows the vehicle; speed
  control and Return to Seat; detached occupant head visible. `IvaCameraUnlock` owns controller
  replacement/head patch, and a separate `kitchen-sink-iva-camera` record preserves exact seat,
  unlock, speed and pose through reset/rebind. Native input/rendering acceptance pending.
- **Fix Invisible Subparts**: button that calls `ReinitializeDerivedValues` on `Program.Editor.EditingSpace.Parts` to restore visibility of invisible subparts in the vehicle editor (workaround for a KSA bug)
- **Force IVA Rendering**: independent toggle plus capsule-glass requirement clear `Template.Internal` on non-shadow-proxy models; a constructor postfix catches newly created parts. The vehicle editor follows the same switches as flight, with no automatic reveal on editor entry. Both scene-save records remain compatible.
- **G-load Invincibility**: filtered per-vehicle picker, add button, and multi-vehicle active table with per-row Delete. Exact-instance protection bypasses only whole-vehicle G-load destruction; collisions, part crash tolerance and dynamic-pressure damage stay native. Saves stable vehicle IDs and rebinds protection after native reconstruction; legacy/vanilla loads clear it, and missing targets produce diagnostics.
- Removed the defunct Flexo Part/Subpart Test panels and their standalone solver hook.
- **KSA 5438**: G-load decision/identity contracts are unchanged; both version-1 save records remain compatible. Retains upstream's shared dent-aware IVA fix; see [reconciliation](plans/KSA_5438_RECONCILIATION.md).
- **KSA 5482**: G-load detector unchanged; historical editor IVA reveal moved to `PartTreeRenderData.Compose` (unconditional override removed on 5801); **Refresh Vehicle** takes effect a frame later (lazy derived data).
- **kitchen-sink.lib**: `KitchenSinkSubmod`, `GLoadProtection` (concurrent identity registry), `GLoadProtectionPatches` (guarded structural-failure transpiler installed by both hosts); shared `IvaForceRender` remains in ksa-abstractions.lib.

### [kitchen-sink.tests](kitchen-sink.tests)
Managed fixtures exercise the production G-load patch and registry: target isolation, thresholds,
contact/pressure causes, telemetry, pending events, cleanup, concurrent access, unpatching and real-adapter save round-trips/legacy/rebind failure cases.
Also covers production IVA controller ownership/head patch and actual camera adapter/identity
resolvers: focus cleanup, seat return, repeated/cross-scene replay, missing/invalid targets and
unload. Capsule glass adds real-adapter boolean round-trip/reset/replay, independent toggle, legacy/invalid/unavailable-patch retention checks. Free-flight input/rendering is substituted at the native boundary.
Native cart/ImGui acceptance remains in-game; see its [README](kitchen-sink.tests/README.md).
Its `KsaAssemblyProbe` (metadata-only real-KSA.dll reader) is shared with the-tick.tests and, with the
`KsaAssemblyProbe.Members.cs` overload/constructor-chain queries, ksa-upgrade.tests.

## Animation & Visual Effects Mods

### [blinky](blinky) / [blinky.lib](blinky.lib)
Dynamic LCD pixel grid builder. Builds NxM engine pixel grids at runtime by dynamically creating and attaching engine parts to existing vehicles. Supports **multiple named grids per vehicle** via compound `(vehicleId, gridName)` key.
- Runtime part creation via manual `TreeParent`/`TreeChildren` wiring — no pre-built vehicle needed
- **Multiple grids per vehicle** — each grid has a unique name, independently configured and controlled
- Grid names: alphanumeric + hyphens only (`[a-zA-Z0-9-]`); part ID format: `pixel_{gridName}_{row}_{col}_{a|b}`
- Layout modes: Flat (plane) or Cylinder (sides only, radius auto-calculated from width × spacing)
- Configurable grid size, spacing, position offset, engine scale, and engine template
- Batch creation with single `PartTree.CreateFromNewPartTree()` rebuild (N→1 recomputes)
- **BlinkyGridManager** — static singleton managing grids by `(vehicleId, gridName)` compound key
- **Global scan** — discovers blinky grids across all loaded vehicles (Debug menu)
- **Propellant feed** — each pixel engine is wired to a fuel-bearing part through its own **declared feed connector** (`RocketCore.FeedConnectors`); KSA rejects any other route, so this is what makes the pixels actually light. Fuel anchors (`FuelAnchorFinder`) must carry a tank that can hold the engine's propellant (`Tank.HoldableSubsetOf`), so 5638 magnetic traps never starve a pixel; feed checks test the 5487 `PlumbedCore` base
- **Repair Feed** — re-wires a grid's propellant feed in place (for grids found by scanning, or built before the feed-wiring fix) and rebuilds the resource managers
- **Ignition/throttle warning** — flags when the vehicle is shut down, in Auto burn mode, or at zero throttle, any of which keeps the grid dark
- **Diagnose** — logs per-controller ignition state, feed connector wiring, and `ResourceManager.ConsumptionOrder` tank counts
- **Static display** — paints a set of pixels with optional intelligent diff (reset mode)
- **Off** — turns off all pixels and stops any running scroll on a specific grid
- Pattern presets: All On, Checkerboard, Alt Rows, Alt Cols
- Render engine meshes toggle for performance boost (shared `PartRenderFilter` since KSA 5482; not applied in raytraced IVA)
- Build/Destroy individual grids at any time; vehicle combo selector with filter
- Per-grid collapsible UI sections with info table, pattern buttons, and destroy
- Menu bar with Debug menu for global grid scanning
- **blinky.lib**: `BlinkyGridManager` (compound-key scroll/static/off/pattern APIs, `ScanAllVehicles`), `ScrollAnimation`, `PixelGrid` (single-grid + `ScanAllFromVehicle` auto-discovery), `PixelPatterns`, `LcdGridConfig`, `LcdGridBuilder` (`BuildGrid`, `DestroyGrid`, `ScanExistingGrid`, `RepairFuelFeeds`), `FuelAnchorFinder`, `RocketFeedCheck` (KSA 5949: a rocket counts as fed only when every tank-fed core reaches a tank), `BlinkyPixelGrid`.

### [its-so-shiny](its-so-shiny) / [its-so-shiny.lib](its-so-shiny.lib)
Light-part pixel grid builder. Builds Blinky-style NxM grids using KSA's built-in `LightPart` instead of engine parts, avoiding engine ignition, thrust cancellation, and fuel/resource graph complexity.
- Runtime `LightPart` creation via manual `TreeParent`/`TreeChildren` wiring and a single part-tree rebuild
- One light part per pixel, named `shiny_{gridName}_{row}_{col}`
- Flat and cylindrical layouts with configurable grid size, spacing, offset, light scale, color, and intensity
- Connects created light parts to battery-bearing parts when available so stock `PowerConsumer` light switches can receive power
- Reuses freshly created parts for grid registration and deduplicates template-backed appearance writes to reduce large-grid build overhead
- Pattern controls: off, all on, alternating rows, alternating columns, checkerboard
- Pixel meshes render only while their light is on (shared `PartRenderFilter` since KSA 5482; not applied in raytraced IVA)
- Global scan discovers existing `shiny_*` grids across loaded vehicles
- Standalone F11 ImGui window plus direct unscience submod integration
- **its-so-shiny.lib**: `ItsSoShinySubmod` (ISubmod UI), `ShinyGridManager` (registration, patterns, static display, scroll APIs), `ShinyGridBuilder` (runtime creation/destruction), `ShinyPixelGrid`, `ShinyPixelCell`, `ShinyGridConfig`, `ShinyScrollAnimation`, `ShinyPixelPatterns`.

### [kitten-animations](kitten-animations) / [kitten-animations.lib](kitten-animations.lib)
Kitten avatar animation controller. Plays every animation the game has loaded for a selected live EVA kitten, triggers facial expressions, and exposes the blend weights and locomotion tuning that decide how hard each animation lands.
- Filterable target dropdown: follow the controlled kitten automatically or pin the panel to any live EVA kitten by stable vehicle id without changing game control
- Independent holds/settings per exact kitten vessel id: camera/control/selection changes preserve body clips, frozen poses, expressions and strength; scene saves restore all targets (legacy single-target records migrate)
- Full ground/EVA locomotion set: idle, walk, run, jump, jump land, tumble/flail, ladder, moon walk, moon run, swim, swim idle, seated idle + seated idle actions
- Full MMU set: idle default, idle actions, six directional loops, arm retract
- Live blend samplers (walk/moonwalk, run/moonrun, swim pair, MMU directional) and overlay poses (blink, ear/helmet mask)
- Harmony prefix on `AnimatedRenderable.UpdateAnimation` so a forced clip survives the game's per-frame clip selection; blend time, playback-rate multiplier, freeze and restart
- 5 facial expressions (angry, awe, happy, sad, scared) with variant selection, strength, ease-in/hold/ease-out or latch — driven through a `CatExpressionAnim` the mod owns, because the game rewrites its own expression weight every frame from vehicle acceleration
- Animation strength knobs: ear motion weight, eye look angle, eye pitch offset, personality mood-face weight, reactive-face cap
- Animation-facing slice of `KittenLocomotionTuning.Current` (blend time, playback-rate clamps, nominal clip speeds, moonwalk/swim ramps, jump-land timing) with a scoped reset
- Live readout: locomotion mode, control mode, ground speed, gravity, jump-chain stage, game playback rate, blend weights
- **kitten-animations.lib**: `KittenAnimationsSubmod` (ISubmod — per-kitten registry and all-target scene saves; selector chooses the editing target), `KittenAnimationCatalog` (discovers every loaded clip; ground set lives in private `KittenRenderable` fields), `KittenAnimProcessors` (typed handles on the game's four anim processors), `KittenExpressionController` (mod-owned `CatExpressionAnim` + envelope), `KittenAnimationDriver` (target ownership + override state applied from the pose prefix), `KittenAnimationPatches` (Harmony), `KittenAvatarAccessor` (live-kitten discovery/renderable/avatar access), `Ui/` (Target, Playback, AnimationLibrary, Expression, Strength, Tuning sections)

### [kitten-animations.tests](kitten-animations.tests)
Managed checks of production per-kitten ownership, background pose dispatch, expression holds,
real save-adapter multi-target round trips, repeated/reset/rebind behavior, legacy migration,
missing/ambiguous IDs and malformed payloads. Native render/catalog/UI seams are fixtures.

### [byo-music](byo-music) / [byo-music.lib](byo-music.lib)

Unscience's BYO Music panel imports copied OGG/WAV/MP3 files into `.unscience/sounds`, with filterable
sound/vessel pickers, independent 3D vessel playback, continuous repeat or real-time completion gaps,
and live volume/range/repeat controls. `VesselSound` owns nonblocking FMOD streams and follows KSA's
audio camera through `SpatialAudio`; stopped/lost targets release streams. The legacy `MusicPlayer`
playlist helper remains for API compatibility. No new Harmony target. See project READMEs.


### [thug-life](thug-life) / [thug-life.lib](thug-life.lib)
Apply the "thug life" pixel-art sunglasses meme as a 2D textured quad anchored to any vehicle's part or subpart in 3D space.
- Programmatic 15x4 R8G8B8A8UNorm texture (no PNG asset shipped) built from an ASCII pattern in `ThugLifeTexturePattern.cs`
- Quad drawn in the offscreen MSAA pass via a Harmony postfix on `SuperMeshRenderSystem.RenderMainPass` using KSA's stock `UnlitMeshVert`/`UnlitMeshFrag` shaders
- GPU pipeline/texture/buffers are created **lazily on the first entry** — `Program.OffscreenTarget` does not exist yet at `[StarMapAllModsLoaded]` time
- Per-frame MVP uses `Program.GetRenderCamera()` so the quad is correct in every rendered viewport, crew portraits included
- Per-entry vehicle / part / subpart pickers with filtered combos
- Per-entry position offset, rotation (pitch/yaw/roll), and width/height — all in the anchor part's local frame
- Multiple simultaneous sunglasses; visible toggle and remove per entry
- **animate thug**: one-click button shown when the selected target is an EVA kitten (`KittenEva`) — anchors a pre-tuned pose (rot `-90,0,90`, `0.975` x `0.2` m) and slides it from `0.251,0,-2` onto the face at `0.251,0,-0.761` over 1.2 s (ease-out); no part selection needed
- F12 toggle for the standalone window; **also bundled into the unscience supermod**
- **thug-life.lib**: `ThugLifeSubmod` (ISubmod UI), `ThugLifeRenderManager` (static `Active`/`Instance` for the render postfix, owns entry list + lazily-created GPU resources), `ThugLifeQuadRenderer` (pipeline + descriptor + VB/IB + per-frame ego-space MVP draw), `ThugLifeTextureFactory` (`SimpleVkTexture` + sampler upload), `ThugLifeRenderPatches` (shared `Apply`/`Remove` Harmony postfix used by both standalone Patcher and unscience Patcher), `ThugLifeEntry`, `ThugLifeSlide` (ease-out position animation), `KittenGlassesPreset` (the animate-thug pose + `IsKitten`), `ThugLifeTexturePattern`

---

### [pyro](pyro) / [pyro.lib](pyro.lib)
Standalone volumetric engine plumes — the game's exhaust effect with no engine part. Each plume is welded to a vehicle → part → sub-part anchor with position/rotation offsets and rendered through KSA's own `VolumetricExhaustRenderer`.
- Harmony **postfix** on `Vehicle.AddVolumetricExhaustInstances` submits pyro's plumes into the game's own per-frame exhaust batch (same camera, delta time, transient LUT)
- Per-plume `VolumetricExhaustInstance` — real startup/shutdown transients; **Enabled** checkbox + On/Off button, All On/All Off
- Per-plume template pick, throttle, position/rotation offsets (part-local; fires along the part's -X axis like stock nozzles)
- Per-plume **nozzle physics** (exit/throat radius, chamber pressure & temperature, gamma, gas constant) → `PlumeData` via an isentropic nozzle model mirroring `RocketNozzle.UpdatePlumeData`, so plumes under/over-expand with altitude
- Per-plume look overrides (absorption density ×, refraction) written into the private per-instance shader struct
- **Preset system** (same pattern as garrys-torch): save any plume's full settings (template, offsets, throttle, nozzle physics, look) as a named preset via modal with duplicate-name validation; filterable preset combo + delete-with-confirmation in the create form; persisted as TOML at `My Games/Kitten Space Agency/.unscience/pyro-presets.toml`
- **Template Editor**: the game's hidden exhaust debug editor controls (absorption, emission colours/brightness, Mach diamonds, noise, length weights, quality) for the shared templates — affects all users of the template
- Auto-removes plumes whose vehicle or anchor part disappears
- Reflection: `VolumetricExhaustTemplate.References` (template list; stock-id fallback) and `VolumetricExhaustInstance._shaderData`
- **Runtime cycles**: independent On/Off durations and restart; simulation-clock phase gating preserves exhaust transients, pauses with the game, and cancels on manual/bulk On/Off. Cycle state is excluded from presets.
- **Public API**: `PyroSubmod.Instance`, `CreatePlume`, `SetTemplate`, `FindPlume`, `RemovePlume`, `SetAllEnabled`, preset methods (`GetPresetNames`/`GetPreset`/`PresetExists`/`SavePreset`/`DeletePreset`/`ApplyPreset`, `PlumePreset`), `PlumeTemplates`, `PlumePhysics`

## UI & Customization Mods

### [skittles](skittles) / [skittles.lib](skittles.lib)
Global ImGui theme manager. Provides a theme picker and a full style editor that affect every window and control across the entire application, using `ImGui.GetStyle()` — no Harmony patching required.
- Theme picker with filterable combobox (F11 toggle)
- Built-in themes: Game Default, Dark, Light, Classic, Inanimate Carbon Rod
- Full theme editor wrapping `ImGui.ShowStyleEditor()` — 60 color slots + all style vars
- Save/load custom themes as TOML files to/from disk
- Persistent theme selection across game sessions; restores game default on unload
- **skittles.lib**: `ThemeDefinition` (60-color + style POCO), `ThemeSerializer` (Tomlyn TOML I/O), `ThemeManager` (load/save/apply/list), `BuiltInThemes` (Inanimate Carbon Rod preset)

## Kitten Spawning & Customization Mods

### [beverage-cooler](beverage-cooler) — bundled native assets

Asset-only Beverage Cooler part with Red/Stainless Steel cosmetic variants, custom GLB/PBR art,
native Actuate lid animation and a shared moving lid collider. A 30 L native Habitat locker holds
12 meals+2 CO₂ scrubber canisters; editor tags are Unscience Supplies, Life Support and Structural.
Native passage rules determine crew access. KSA owns the selected
variant, consumables, fractional consumption and lid current/goal in normal saves; no C# host,
ISubmod or sidecar. Unscience packages XML, mesh, animation and textures; editable Art stays in source.
[Integration](scope/beverage-cooler.md) · [save acceptance](plans/saves-acceptance.md#beverage-cooler).
Globally unique native PartModel keys prevent body/lid and Red/Stainless mesh/material aliasing;
the native cache regression covers model identity and exact render-template bindings.
Runtime art uses 710 visible triangles/1,360 exported vertices, 112 picking triangles/192 vertices
and nine 128px maps. The standard-library [`check-cooler-assets.py`](scripts/check-cooler-assets.py)
validates actual GLB index/vertex data, eight single-primitive meshes, identity nodes, visible
attributes, proxy bounds, twelve cache keys, PNG dimensions and native Core foil bindings. Its
surface helper checks actual front-facing ray coverage and the closed lid seam. Budgets:
1,000 visible triangles/2,000 vertices, 120 picking triangles/192 vertices and 128px texture edges;
`check-dist.py` runs it on packaged assets. Native frame-time effects still require profiling;
all durable identities and mechanics are unchanged.
Tub and lid-underside foil use two new mesh IDs/four stateless render keys while preserving every
existing identity. The 82,236-byte GLB fixes reversed/missing underside coverage without increasing
the visible triangle count; no Core textures are copied.

### [wing-walker](wing-walker) / [wing-walker.lib](wing-walker.lib)

Native surface-mounted External Seat and Standing Mount parts, native crew assignment and EVA
boarding, finite life support and scoped helmet/standing crew rendering (visual retest pending). Posture derives from the part template;
the standing model uses brown leather foot straps; the seated model is a dingy, heavily weathered rainbow beach chair
with a square native gold-foil frame and textured white armrests. Both have editable Blender art and bundled custom PBR textures, and appear in the Capsules filter.
KSA owns persistent part, crew and resource state, so no feature sidecar is added. The library owns
the patches; the thin standalone host is for development, while only Unscience ships.
`WingWalkerPatches.Editor.cs` unassigns exact affected external seats on editor selection/pickup/
gizmo start and before symmetry/copy capture, using native crew and history APIs. Descendant mounts
are included; stock seats, unrelated parts and non-editor trees are untouched. Native seat saves
remain authoritative. Brutal.Localization is compile-only for the history API's label parameter.
[Integration](scope/wing-walker.md) · [validation](plans/WING_WALKER.md).
Chair art has 1,028 visible triangles/1,456 vertices and 96 picking triangles/192 vertices, with
simplified woven strips, square frame beams, coarse picking panels/frame envelopes and three external
256px maps. [`check-chair-assets.py`](scripts/check-chair-assets.py) validates actual GLB triangle/
vertex budgets, three stable single-primitive meshes, identity nodes, native attributes, flat frame
normals, the Core foil UV patch/native-scale density, proxy bounds and no embedded materials/images. `check-dist.py` runs
it on packaged assets. IDs, native mechanics, crew behavior and save ownership remain unchanged.
The GLB is 84,160 bytes, down from 2,063,596; native frame-time comparison remains pending.

### [wing-walker.tests](wing-walker.tests)

Native-free fixtures exercise the production Harmony patches: standing animation/origin, viewport
and editor rendering, exact-seat boarding for repeated part IDs, exceptions and targeted unload.
Also includes 32 editor crew selection/copy ownership and history checks against production patches.

### [wing-walker.native-tests](wing-walker.native-tests)

Runs the supplied KSA XML prepass/deserializer and checks native crew/part save data without a
renderer. The documented ARM64 test option uses a temporary IL-only assembly header retarget;
original game binaries and distributed files remain unchanged.
Also validates Beverage Cooler native variant-family rules, inherited mechanics/stable animation
slots, supply capacities and native PartInstance module-state serialization for both variants.

### [doh](doh) / [doh.lib](doh.lib)
Programmatic kitten spawning, preferred single names or numbered batch prefixes, character selection,
body-frame offsets (default **1, 1, -2 m**) and native **Smite / Smite All** kill actions. DOH selects an optional
saved **War Paint** preset; all coloring is delegated to that central owner. The spawn API accepts
a detached recipe or preset name; legacy tint API inputs still forward to War Paint.
Occupied single names automatically gain/advance a number above the highest matching suffix;
batches also continue above native scene and roster names, including seated/retired/KIA crew.
Numbering is derived per prefix after loads, with no cached counter or save schema change.
The panel uses a striped Name/Model/action table with red Smite buttons, full-width Smite All,
equal-width **Spawn Kitten(s) / Spawn at...** actions and native KSA Info/Error logging. Character
choices load once during initialization. Click placement compares collider/static/terrain hits,
previews and validates the full capsule, then spawns at the synchronized physics handoff with collider/COM correction and
surface velocity. Input prefixes own click/release pairs; exact targets and cancellation generations
prevent old-world work. Native saves own the completed pose; gestures/previews are transient.
[Placement integration](scope/doh-placement.md).

`doh` v1 saves retain their ID/version and decode earlier tint/material/group payloads into independent
War Paint targets. New captures store spawn settings/preset snapshot and native kitten registrations;
active paints are captured once by War Paint. Legacy shared groups preserve effective colors while
becoming independently editable. The material-budget preflight reserves room for KSA's own avatars.

`KittenSpawner.Roster.cs` creates a native `KittenRosterEntryData`, starts its EVA mission and
marks the vehicle launched. Creation rollback removes only its provisional row. Replay/live
maintenance repair older tracked kittens, preserving existing native mission/dose/condition history.
KSA owns roster persistence in universe.xml, seated assignments and retained KIA records; the DOH
v1 sidecar continues storing only spawn settings and tracked native identities. Identity conflicts
are diagnosed without reviving/stealing crew. See [integration](plans/DOH_ROSTER_INTEGRATION.md).

### [doh.tests](doh.tests)
Links the actual DOH adapter, naming/registry/native kill-input code and central War Paint service
against a native backend fixture. Covers names, defaults, deduplicated kill input, stale-world object
identity, post-death private-slot release, reusable presets, legacy paint migration and scene capture.
Checks include collision recovery above sparse/restored suffixes, native-roster registration/repair,
preserved career history, boarding/KIA, creation rollback and real-adapter replay/retention, plus
production capsule/COM math, actual Bepu primitive/compound/mesh contacts, real-adapter placement
cancellation and production Harmony input fixtures. Native game rendering/physics acceptance remains open.
See its [README](doh.tests/README.md).

### [war-paint](war-paint) / [war-paint.lib](war-paint.lib)
Preset-based coloring for all live EVA kittens: full-width filterable combo, name/confirmation
modals, multi-kitten checkbox application, dirty-only Save Changes, non-collapsible Preset Colors
and Live War Paint sections, RGBA whole-material action, and compact material swatches. Both color
pickers expose alpha inputs/sliders and half-transparent previews. Width-aware
action tables wrap in narrow panels. Dialogs enforce 20 px outer padding; the kitten picker is
660 px wide and at least 400 px tall with a filling table; delete confirmation is 880 px wide.
The material viewport is at least 40% taller with a blank swatch header and no reset-button tooltip.
Partial catalogs retry every 500 ms (also while paused), merging late roles without replacing edits.
The combo has explicit None deselection. Name validation and preset filtering refresh the BRUTAL
input buffer on each edit while retaining Enter submission. Edits preview on all matching
assignments; switching or deselecting presets restores saved colors. Confirmed deletion unsets
matching kittens; red X removes one assignment.
DOH uses the same global library at `.unscience/war-paint-presets.json` and tracks preset names.
Kitten Visors, above Live War Paint, has a checked-by-default **Show visor glass (global setting)**
checkbox. War Paint owns the per-view draw patch; Unscience and its development host apply it.
Action feedback uses `Brutal.Logging.DefaultCategory.Log.Info/Error`, with no panel status label.
The unchanged `humble-arteest` v1 `HideVisor` field retains durable capture/reset/replay for old saves.

`PaintPresetEditor` owns detached draft/baseline and preview/save/discard/delete behavior.
`WarPaintService` owns private materials, named assignments and `war-paint` v1/order85 scene state.
Optional `PresetName` preserves payload compatibility; effective scene colors replay without
replacing existing global recipes. Missing library entries recover from scene snapshots; old
nameless recipes import named presets. UI state is transient and clears on scene replacement.
`NativeKittenPaintBackend` retains original bindings before cloning, restores before release, and
supports read-only material discovery. Source+slot recipes span compatible character textures;
legacy exact names remain readable. See [usage](war-paint.lib/README.md).

### [war-paint.tests](war-paint.tests)
107 native-independent checks link the production editor, service, library and scene adapter. Cover
required preset selection/deselection, delayed CatFur-only catalog completion, preserved draft and
baseline colors, dirty state, shared live preview, rollback, deletion isolation, failed
writes/retry, named/legacy/missing-library scene replay, exact target identity and native material
ownership/reuse fixtures. Native layout/Vulkan acceptance remains in-game; see its
[README](war-paint.tests/README.md) and [checklist](plans/WAR_PAINT_PRESET_EDITOR.md).

---

## Visual Customization Mods

### [humble-arteest](humble-arteest) / [humble-arteest.lib](humble-arteest.lib)
Vehicle part paint and engine emissive overrides. Visor UI/draw patching now belong to War Paint;
the existing v1 HideVisor save field stays here for compatibility.
Kitten coloring lives exclusively in War Paint; the old global material editor has been removed.
The existing `humble-arteest` v1 `MaterialColors` field remains readable and migrates through War Paint.

Vehicle Paint uses 6:6:6 sRGB in bits13–30 of native instance flags, preserving habitat highlight
bits11/12, and intercepts part fragment compilation with native variant options. Four Harmony seams
cover compilation, cached static/dynamic state writers and cache invalidation. Engine emissive uses
native temperature/TFI rendering. Visor controls and native draw gating belong to War Paint; the
unchanged Humble HideVisor save field retains scene compatibility.

**Open native issue:** whole vessels glow white immediately on Enable. Three audits and 64 offline
shader compilations found no confirmed exterior cause. Assembly/source/owner diagnostics and an
untouched-stock compiler-path mode support native A/B. Cached raytraced IVA fragment compilation
is a separate pre-existing limitation. [Evidence](plans/HUMBLE_ARTEEST_5801_PAINT_INVESTIGATION.md).

### [graffiti](graffiti) / [graffiti.lib](graffiti.lib)

KSA 5541: projected-decal global descriptors use `DescriptorSet(ShaderSlot)` with no dynamic
offsets; saved decal payloads are unchanged. Native visual acceptance pending.
Click-to-place **projected PNG decals** on vehicle hulls, deployed parachute canopies, and terrain. Pick a PNG from a decal library, press Place at Click..., click anywhere in the 3D world — the decal conforms to whatever surface is under the cursor and stays welded to it (part-local on vehicles, barycentric on live canopy cloth, geodetic lat/lon on terrain). A port of the gatOS sticker system with a point-and-click UX.
- **Shared PNG library** at `My Games/Kitten Space Agency/.unscience/pngs/`: uses `ksa-abstractions.lib`'s common ImGui browser; every import is copied in and auto-uniquified, the dropdown reads the shared catalog also used by free-fallin, and **Rescan PNGs** hot-swaps changed files without background polling
- **One-shot click placement**: filterable decal dropdown → Place at Click... → cursor-following hint → click places via a `Cursor.GetEgoRay(viewport)` raycast (live cloth-triangle pick for deployed parachutes, mesh-precise `Part.RayCastEgo` on vehicles, bounding-sphere pick for KittenEva kittens, accurate CPU terrain march + bisection behind); Esc cancels; a miss keeps placement armed
- **Unlimited decals** with a multi-select listbox (Ctrl/Cmd toggles, Shift range-selects), Delete Selected + Clear All; dormant (despawned-anchor) decals shown, never pruned
- Placement settings: width/height, depth (0 = auto: half the larger side, floored at 0.3 m hull / 2 m terrain — a too-shallow box crops wide decals on curved hulls; terrain boxes also auto-deepen 1%-of-distance to survive terrain LOD at zoom), roll, range, alpha, brightness, configurable max draw distance (default 50 km), debug-checker toggle
- **Render**: Harmony postfix on `RenderTarget.ResolveAttachments` (the GridPass post-resolve window, main viewport only, flight scene only) draws a unit cube per decal; the fragment shader reconstructs scene position from reverse-Z depth and projects the PNG onto it — decals wrap hull curvature and tessellated terrain. Textures via KSA's bindless table (`SimpleVkTexture`, 2048 cap, deferred destroy)
- **No string reflection** — all-public API surface; game updates break loudly at compile time
- **Public API**: `GraffitiSubmod.Instance`, `PlaceAtCursor`, `Arm`/`Disarm`, `RemoveDecals`, `ClearDecals`, `RefreshLibrary`, `Decals`; shared catalog API is `PngLibrary`
- **graffiti.lib**: `GraffitiSubmod` (+ `.Ui`, `.Placement` partials), `DecalEntry`, `DecalPicker` (cursor raycast), `DecalAnchors` (per-frame decal-space composition), `DecalRenderer` + `DecalShaders` (projected-decal pass), `DecalTextures` (PNG decode/upload/bindless slots + retire queue), `GraffitiPatches`, `GraffitiUi`; imports use shared `PngLibrary` / `PngFileBrowser`

### [free-fallin](free-fallin) / [free-fallin.lib](free-fallin.lib)
Global parachute-canopy appearance customization. Unlike Graffiti, it needs no raycast: one material
is substituted on every canopy as it draws, so the image follows KSA's animated cloth.
- Stock albedo tint and brightness while preserving the authored panel pattern and normal map
- Imported PNG as a repeating authored-UV panel texture, a cohesive bind-pose projection across the
  complete canopy, or alpha-composited in the center of the stock albedo
- Stock-map AO/roughness/metallic multipliers or uniform 0–1 PBR overrides
- Shared ImGui PNG browser and catalog with graffiti; imports persist under `.unscience/pngs`
- Applied settings are global to existing and future parachutes, support Restore Stock, and persist
  through the `free-fallin` scene-save record; unapplied controls and shader caches are transient
- Full Canopy derives descriptor sets from stock shaders with LF, Windows CRLF or mixed line endings;
  missing/conflicting definitions still disable projection before stock shaders are changed
- `free-fallin.lib`: `FreeFallinSubmod`, `CanopyMaterialController`, `CanopyProjectionShaders`,
  `FreeFallinPatches`, settings, image library/browser; `free-fallin`: standalone F11 StarMap host
  with mandatory HotkeyGuard

### [rocky-mcrock-face](rocky-mcrock-face) / [rocky-mcrock-face.lib](rocky-mcrock-face.lib)
Swap the **meshes and textures of KSA's planetary ring system** (Saturn's instanced rock field + 2D band) at runtime. Pick any built-in mesh — including every part/subpart mesh (~800 in a filterable dropdown) — per ring LOD, change the rock PBR material textures (diffuse/normal/AoRoughMetal), the ring band texture (which also drives the planet's ring shadow and, since KSA 5482, Saturn's atmospheric ring shadow via band alpha), and the rock field's size/density/draw-distance/thickness.
- **Data-level swap, no Harmony patches**: mutates the public `PlanetaryRingsReference` XML-backed tree (`RingLodReference.MeshFileReference.Mesh`, material texture references), then forces the game's own `Program.RebuildRenderer()` settings path so `PlanetaryRingsRenderData` rebuilds from the mutated references with correct GPU sync
- **Mesh conversion**: part/subpart meshes are atlas-interleaved (no `DeviceMesh`), so they are cloned into private `Simple` `MeshReference`s sharing the retained CPU-side `HostPrimitives` and uploaded as a per-attribute-stream `SimpleVkMesh` (the ring pipeline's format) on first use; clones cached for the mod's lifetime
- **Asset catalog** via reflection over `ModLibrary.AllMeshes`/`AllFiles` (internal static fields looked up by name — on the string-reflection watchlist); textures filtered to bound bindless handles, normal maps to `TexturePowerReference`
- Overrides are session-only (deliberately not persisted — a game restart is back to the stock ring); Restore Defaults reverts within a session
- F11 window toggle (standalone mode); unscience supermod integration via `ISubmod`
- **rocky-mcrock-face.lib**: `RockyMcRockFaceSubmod` (+ `.Ui` partial), `RingSwapController` (snapshot/apply/restore/rebuild), `RingAssetCatalog`, `RingMeshFactory` (interleaved→Simple clone cache), `RingSelection`, `RockyUi` (public form/grid/combo helpers, reused by bloomin-onion)

### [bloomin-onion](bloomin-onion) / [bloomin-onion.lib](bloomin-onion.lib)
Define **brand-new planetary rings at runtime** and apply them to **any celestial body** (a moon, Earth, a ringless gas giant). Every parameter KSA's ring XML exposes is editable in an ImGui panel: geometry (frame, inclination, ascending node, inner/outer radius with a *Fit to Body* helper, detail scale), the 2D ring band — either **painted** (base color + colored stripes/gaps with softness, ringlet noise, live preview strip) or any game texture plus a control strip — volumetric dust (thickness/render-distance/raymarch step ranges, fade-to-meshes), and the instanced rock field (size, thickness, draw distance, density with a per-chunk instance estimate, 1–5 LODs with per-LOD mesh from the whole game mesh catalog, PBR material).
- **Data-level, no Harmony patches**: builds a complete `PlanetaryRingsReference` tree (volume, step, ring objects, LODs, material, value wrappers with the game's angle normalization), assigns it to `Celestial.BodyTemplate.RingsReference` (original snapshotted for Remove), refreshes the transparencies renderer's body list (public `PopulatePlanets()` + private `_anyRings`), disposes the rings renderer and runs the game's own `Program.RebuildRenderer()`
- **Painted textures at runtime**: `RingBandPainter` rasterizes stripes/noise into a 2048×1 RGBA8 band + control strip (R = rocks allowed, G = dust thickness); `PaintedTextureReference` is a `TextureReference` subclass fed from a `GenericTexture` → `TextureAsset` and bound through the game's own `Bind` (bindless handle, CPU copy retained for the per-frame control-strip sampling); cached by content hash, freed once unreferenced after a rebuild
- Reuses rocky-mcrock-face's `RingAssetCatalog` / `RingMeshFactory` for meshes and textures; stock Saturn assets fill any empty slot (resolved from the system's existing ring, else by id)
- **Presets** persist to `.unscience/bloomin-onion-rings.toml` (Tomlyn); *Copy <body>'s Ring* imports an existing definition (e.g. Saturn's) as a starting point; body assignments are session-only by design
- Ring shadow on the planet and (KSA 5482) atmosphere ring shadows follow automatically (per-frame reads); the far-away distant-sphere shadow is synced best-effort through the private `DistantSphereRenderer._material` struct
- Vessels/kittens are **not** supported directly (the ring renderer is Celestial-bound at every level); weld a small ringed moon to a vessel with kiwis-marbles instead
- F11 window toggle (standalone mode); unscience supermod integration via `ISubmod`
- **bloomin-onion.lib**: `BloominOnionSubmod` (+ `.Ui`, `.UiSections` partials), `RingDefinition` (+ `RingStripe`, `RingLodDefinition`), `RingDefinitionController` (apply/remove/snapshots/prune), `RingReferenceBuilder` (definition → game tree, validation), `RingRendererRebuilder` (rebuild + distant-sphere sync), `RingBandPainter`, `PaintedTextureReference`, `RingTextureFactory`, `StockRingAssets`, `RingPresetStore`, `RingDefinitionSerializer`

---

## Unified Supermod

### [unscience](unscience)
Unified supermod that consolidates the standalone feature mods into a single ImGui window with collapsible headers and a gear icon (⚙) context menu for per-submod visibility toggles. All submod logic lives directly in the respective `.lib` projects — unscience instantiates these lib submods and orchestrates them via the `ISubmod` interface from `ksa-abstractions.lib`. A single Harmony instance consolidates their patches. Standalone mods continue to work independently.
- F11 window toggle with unified panel for all core submods
- Submods: Wing Walker, You Didn't See Anything, War Paint, Blinky, Bloomin' Onion, BYO Music, Camera Controller Override, Dent Wizard, Doh, Don't Stifle Me, Eternal Flame, Free Fallin, Garry's Torch, Glass, Godzilla, Graffiti, Hot Pursuit, Humble Arteest (Vehicle Paint, Kitten Color, Engine Emissive), I Feel Seen, Iron Man, Its So Shiny, Kitchen Sink, Kitten Animations, Kiwi's Marbles, Pebbles, Pyro, Rocky McRock Face, Save Yourself, Skittles, Sphinx, The Tick, Thug Life, Zippo (33 total; Parts Now was removed at KSA 5638)
- Uses `ISubmod` interface (from `ksa-abstractions.lib`): `Name`, `Initialize()`, `Update(dt)`, `RenderContent()`, `Dispose()`
- Each submod class lives in its `.lib` project (for example `BlinkySubmod` in `blinky.lib`)
- `unscience/Submods/` directory removed — no thin UI wrapper layer; submod classes own their own ImGui rendering
- `Update(dt)` runs every frame for all submods (even hidden) for frame-critical logic
- Consolidated Harmony patches include blinky/its-so-shiny render-skip (shared `PartRenderFilter`), camera-controller-override cutscene playback, free-fallin canopy material substitution + full-canopy shader projection, glass main-camera FOV override, hot-pursuit fixed-camera pose, humble-arteest vehicle paint + engine emissive, war-paint global kitten visor draw gate, i-feel-seen render distance, skittles hotkey blocking, pyro exhaust submission, and graffiti decal pass
- References all feature `.lib` projects, including `hot-pursuit.lib`, plus `ksa-abstractions.lib`
- Startup reports complete patch exceptions and per-run completed/failed group counts; helper
  completion does not claim every optional rendering path is active. These diagnostics are transient.

---

## Template/Placeholder Mods

### [fixme-mod-name](fixme-mod-name) / [fixme-mod-name.lib](fixme-mod-name.lib)
Placeholder/template mod with basic mod structure. Requires proper naming and implementation.
- Basic mod skeleton
- F11 window toggle
- Ready for feature development

---

## Part Editor Mods

### [dont-stifle-me](dont-stifle-me) / [dont-stifle-me.lib](dont-stifle-me.lib)
Vehicle editor un-limiter. Restores free part scaling and provides an extensible switch for widening authored editor-value ranges.
- Scale toggles: **Enabled** (clamp removal + per-axis scaling, default on) and **Snap scaling** (0.25 m diameter increments, default on = game behavior); flip live
- **jpl said no clamps** (default off) expands parachute diameter from its authored 20–50 m range to 2–1000 m; original per-instance bounds are restored when disabled or unloaded
- Postfix on `VehicleEditor.ScaleBoundsFor` widens bounds to `(1e-6, +inf)`; prefix on `UpdateSelectedScale` applies the drag to the dragged axis only; prefix on `QuantizeScale` bypasses snapping when off
- Prefixes on `VehicleEditor.DrawParachuteSection` and `Parachute.SetDiameter` widen both the displayed slider and the stock setter clamp, including symmetry counterparts
- Reuses the game's private `QuantizeScale` / `ForEachPartWithSymmetry` delegates so snapping (when on) and symmetry match stock
- Standalone: "Don't Stifle Me" top-level menu via `Program.DrawProgramMenusHook` postfix; bundled in unscience as a submod section
- Known limit: connectors/mass follow the largest axis (game's `ScaleFactors`), so non-uniform parts may have off-surface connectors

---

## Organization Notes

- **Top-level mods**: Folders without `.lib` suffix or standalone folders are runnable mods
- **.lib folders**: Contain headless/library functionality that can be used by the corresponding mod
- **ksa-abstractions.lib**: Shared utilities used across multiple mods

### [pebbles.lib](pebbles.lib) — Pebbles ground clutter

Bundled `ISubmod` for per-celestial ground clutter replacement. Select built-in meshes or import
self-contained GLB 2.0 scenes/materials, set uniform scale, and author fitted box/sphere/capsule/
cylinder colliders in a textured floating editor. Applies every variant/LOD of selected clutter
types while preserving native placement and untouched types. Session-owned controller queues
safe native apply/restore, retains per-body originals and manages private GPU/physics resources.
Applied-state and import-release controls live in the submod panel. On KSA 5707 its private materials
also feed the depth-normal (AO) pre-pass and keep the stock `UsesCustomNormals` foliage flag. Remembers removed/displaced
clutter per spacing across apply/restore; KSA 5482 native saves keep stock-spacing state and a
`pebbles.clutter-state` sidecar record keeps override spacings. Uses main's consolidated
Harmony instance; no standalone host or workspace/contracts dependency. KSA 5949: collider-less
replacements need colliders on bodies without stock snap-to-mesh clutter (Luna, Mars) or beyond its
reach (Earth trees) — Apply and save replay explain (`SnapToMeshPolicy`); detached originals free their
per-planet VRAM.
See [README](pebbles.lib/README.md) and [integration scope](scope/ground-clutter.md).

### [pebbles.tests](pebbles.tests)

Game-independent executable checks for Pebbles recipes, collider scaling, Workshop camera/gizmo
math and undo history, GLB geometry/material parsing, texture mapping and pixel conversion, hull
volume math, grid-memory carry-over and `pebbles.clutter-state` record checks, plus optional
material-flag inheritance (`KeepBackfaceNormals`, 5707 `UsesCustomNormals`).
Run `dotnet run --project pebbles.tests/pebbles.tests.csproj`; see its [README](pebbles.tests/README.md).

### [godzilla](godzilla) / [godzilla.lib](godzilla.lib)

Vessel/EVA scaling panel in Unscience: Smart uniform layout-preserving size, Basic raw XYZ size,
filterable targeting, per-vessel original snapshots and restore-all. Independent runtime **Scale physics**
and **Scale colliders** switches permit visual-only, visual+collider-only, physics with original
colliders, or full scaling. Collider overrides retain original nominal bubble bounds when physics
scaling is off; real contacts still exert forces and cross-bubble/terrain coverage can miss huge
shapes. Requires authored colliders for mixed modes. Uses shared physics handoff, Torch ownership
exclusion and native owned shapes. See the Godzilla READMEs and vehicle-physics scope.

### [godzilla.tests](godzilla.tests)

Managed executable linking production snapshots and visual/collider Harmony hooks against small
KSA fixtures with real Brutal numerics and Bepu shape structs. Covers all four channel combinations,
COM/XYZ math, animation, readonly-input isolation, nominal bounds preservation, broad-phase flags,
restoration/failure retry, topology, patch coexistence and reload. Native contact acceptance remains open.

### [byo-music.tests](byo-music.tests)

Managed executable checks production repeat/gap scheduling and `SharedFileLibrary` copied catalogs
with isolated filesystem data, including duplicate handling, PNG compatibility and path validation.

### [pyro.tests](pyro.tests)

Managed executable linking production on/off cycle and plume migration helpers; validates boundaries,
pause, warp, backward clocks, stop/restart, throttle pressure, refraction scaling and legacy template
aliases without loading native KSA.

**Shared GLB discovery:** `ksa-abstractions.lib/GlbLibrary` supplies the copied `.unscience/glbs`
catalog and lazy file choices. Pebbles' `ClutterAssets.ResolveSelection` freezes selected files to
path/hash mesh ids before recipes retain them; main and Workshop mesh pickers auto-discover files
without decoding the folder. `LibraryFileBrowser` is shared with PNG/sound imports. `pebbles.tests`
adds copied-source and version-identity checks; see the Pebbles library README for behavior.

### [sphinx](sphinx) / [sphinx.lib](sphinx.lib)
Body-fixed GLB statics with automatic box/mesh colliders with terrain click placement, beside-vessel placement, slope
alignment, live XYZ transforms, shared PNG overrides, live per-static UV scale/offset and reset,
visibility, duplicate and removal controls. UV edits replace only private vertex buffers and
preserve source UVs for repeatable edits; texture failures retain the previous texture.
Reuses Pebbles' bounded importer/material fallbacks and shared GLB/PNG catalogs. Private GPU
buffers use native StaticObjectRenderer pipelines through three scoped postfixes (color draws are skipped
when KSA 5707 could not build that pipeline, as stock does); no global mesh
allocation or shadow casters. Scoped Bepu hooks manage per-bubble colliders, ground-contact
filtering, origin snaps and pooled-simulation cleanup; Auto conservatively detects closed boxes
and otherwise preserves mesh openings, with explicit box/mesh/off overrides and triangle budgets. Session placements; files persist. See the project READMEs
and [integration scope](scope/statics.md). The standalone host is development-only.

### [sphinx.tests](sphinx.tests)
Managed grounding/centering/offset, XYZ transforms and UV mapping checks, including edit/reset
repeatability, source isolation and nonfinite/overflow rejection. Links production PlacementMath
and TextureMapping without loading the game runtime. CollisionGeometry checks cover conservative
box detection, openings, degenerates, triangle budgets and 200 collider/render alignment cases.

### [iron-man](iron-man) / [iron-man.lib](iron-man.lib)

Opt-in existing EVA kitten vehicle editing and rocket flight. Keeps the `KittenEva` identity and
avatar, adds private up/down or editable body nodes, preserves connector indices in saves/copies (KSA 5707: restored
at the private `Part` constructor every load path uses, and re-created on editor `PartCloner` copies),
uses ordinary vessel physics/input only after explicit per-kitten activation, and submits attached
equipment at the correct render phase. Full-width EVA/Iron Man mode buttons separate native kitten
behavior from rocket flight; editing remains available in both modes. Starts in EVA after save load. Body parts
are protected in the editor; activated kittens use native vessel flight-computer gauges and stock
action eligibility, upright whole-scene editor view, headward default rocket controls and geometric
backpack RCS mapping, with quick engine/RCS and per-axis actuator readouts in the mod panel.
Surface debug teleport placement is corrected only for active Iron Man kittens, including terrain
clearance for their equipment. Rigid body attachments,
not animated foot bones. Saves with connected custom nodes require the mod. Ships within Unscience;
the standalone host is development-only. See [usage](iron-man/README.md),
[library](iron-man.lib/README.md), [research](plans/iron-man/RESEARCH.md) and [scope](scope/iron-man.md).

### [iron-man.tests](iron-man.tests)

Managed production connector/codec/Harmony-construction checks with real Brutal numerics: private
node isolation, coordinate/scale validation, occupied-node guards, XML and connection-index round
trips, malformed metadata, transactional unload and rollback. The fixture models KSA 5707 constructor
chaining (load, 4-argument and copy constructors reach one private constructor) with load and copy checks.
No native KSA initialization.

### [iron-man-flight.tests](iron-man-flight.tests)

Managed production Harmony flight/render checks: default-off and per-instance routing, base input
dispatch, early equipment/late avatar rendering, visible disabled equipment, coexistence with another
render prefix installed in either order, native gauge context/button dispatch and control-settings
restoration, rocket/editor orientation, scoped backpack RCS mapping, surface-teleport bounds/frame/
rate conversion and request-time mode isolation, and unload/reapply.
Native flight-computer acceptance remains open.

### [iron-man-mode.tests](iron-man-mode.tests)

Managed checks linking the production submod and EVA/flight-settings snapshots against lifecycle
fixtures. Covers deferred mode changes, manual/disarmed entry, native settings/control restoration,
editor access in either mode, guards, repeated cycles, per-kitten isolation and disposal/pruning.
No native physics or GUI initialization; see [test details](iron-man-mode.tests/README.md).

## KSA 5438 upgrade

The previous integration baseline was KSA **2026.9.10.5438**, compared with **2026.9.7.5402**.
[Upgrade evidence and native acceptance](plans/KSA_5438_UPGRADE.md) covers the full suite.

- `ksa-abstractions.lib`: native hash assembly reference and exact IVA render submission/dent alignment.
- `blinky.lib`: selected native flow-order traversal counts actual reachable tank entries.
- `pyro.lib`: renderer-owned plume physics/submission, per-plume appearance and legacy template migration.
- `humble-arteest.lib`: explicit static/dynamic part submission targets preserve paint/emissive with dents.
- `free-fallin.lib`: current canopy baseline and per-renderable native material restoration.
- `graffiti.lib`: decals draw after final depth resolve; Vulkan index enum migration.
- `pebbles.lib`, `sphinx.lib`, `thug-life.lib`: current Vulkan index enum bindings.

## KSA 5707 upgrade

The current integration baseline is KSA **2026.10.25.5707**, compared with **2026.10.19.5638**.
[Upgrade evidence and native acceptance](plans/KSA_5707_UPGRADE.md) covers the full suite. Build and
all 19 managed suites pass (including new real-KSA.dll metadata checks); in-game acceptance is pending.

- `graffiti.lib`, `pebbles.lib`, `thug-life.lib`: `SimpleVkTexture.VkImageView` rename.
- `iron-man.lib`: `Part.Connectors` is an array; anchor save/restore now patches the private `Part`
  constructor every load path reaches (anchors were lost on load), and a copy-constructor postfix keeps
  anchors on editor `PartCloner` copies (Copy Tree crashed).
- `sphinx.lib`: skips static color draws when KSA's 10-set pipeline failed to build (low-end GPUs).
- `pebbles.lib`: redirects the new depth-normal pre-pass (`ClutterMaterialBindings`) and keeps the stock
  `UsesCustomNormals` foliage flag (optional recipe field).
- `doh.lib`: rostered kitten names remain reserved (radiation dose/KIA follow the name); current
  collision recovery advances the suffix automatically.
- Documented, no code: kitten radiation deaths outside The Tick, step-limited warp, collider-based spawns,
  Hot Pursuit clouds/VRAM, Pluto's tilt/lock, terrain height under statics and decals.

## KSA 5638 upgrade

Previous baseline: KSA **2026.10.19.5638**, compared with **2026.9.22.5482**.
[Upgrade evidence and native acceptance](plans/KSA_5638_UPGRADE.md) covers the full suite. Build and
all 18 managed suites pass; in-game acceptance is pending.

October 25 startup follow-up: the shared handoff validates before existing foreign call wrappers
and cleans failed installations; Free Fallin accepts Windows CRLF shader definitions; Unscience
logs complete patch exceptions and reports failed groups in its startup summary. A native baseline
comparison restores the shared hook and welding when only purr2d2 is disabled; updated-build
coexistence with purr2d2 remains unverified. Save payloads are unchanged.

The subsequent source audit identifies Purr2D2's `PrepareAndDispatchVehicles` replacement of
`ExecuteNextVehicleSolvers` as the exact shared anchor conflict. Its companion fix explicitly orders
after Unscience and preserves skipped direct-load setup until actual reconstruction. Iron Man now
owns rocket-mode keyboard input before EVA-action prefixes; Purr2D2 leaves non-character prepared
workers unchanged. Source-linked and feature regressions cover these policies; native acceptance
with both updated mods remains pending.

- All projects: Brutal's open-source assembly renames (`Brutal.Core`, `Brutal.Numerics`, `Brutal.Strings`, …).
- `iron-man.lib`: `Helm2Body` retarget, new `IronManNavballPatches` (thrust marker for enabled kittens), RCS cache gate.
- `the-tick.lib` / `kitchen-sink.lib`: `DetectStructuralFailure(…, SimStep)` lookup (both were inert); kitten hard-landing coverage.
- `free-fallin.lib`: Full Canopy descriptor sets derived from the live shader (`CanopyShaderSource`), fail closed.
- `ksa-abstractions.lib`: save preflight warns for natively skipped vehicles; `WaitAll()` reset join; `IvaForceRender` uses `RendersInterior()`.
- `kiwis-marbles.lib`: star-target welds restore. `doh.lib`: despawn via `Universe.DestroyVehicle`.
- `pebbles.lib`: per-viewport clutter residency release and nested mapped-memory retirement.
- `blinky.lib`: `FuelAnchorFinder` skips tanks that cannot hold the engine mix; `PlumbedCore` checks.
- `camera-controller-override.lib`: follow-relative (target-relative cutscene) playback; `hot-pursuit.lib`: clears its celestial mirror.
- **parts-now / parts-now.lib removed** (legacy save records retained).

## KSA 5482 upgrade

Previous baseline: KSA **2026.9.22.5482**, compared with **2026.9.10.5438**.
[Upgrade evidence and native acceptance](plans/KSA_5482_UPGRADE.md) covers the full suite.
Verification is limited to the build and managed suites. The supplied KSA.dll is Windows x64, so no
native session was run. In-game acceptance is pending.

- `ksa-abstractions.lib`: new shared `PartRenderFilter` (replaces removed `*Module.UpdateRenderData`
  targets); `IvaForceRender` editor reveal via `PartTreeRenderData.Compose`; `PhysicsFrameHook.JoinOrbitReaders`;
  `NativeSaveHooks` reports failed writes/unreadable saves and joins the renamed `NearestOrbitAndPerformanceWorker`.
- `unscience`: new save status messages for failed native writes (no sidecar written) and unreadable saves.
- `blinky.lib` / `its-so-shiny.lib`: render toggles use `PartRenderFilter` (raytraced IVA not filtered);
  blinky builds resource groups before its feed check (fixes a false "0/N reached a tank" warning).
- `humble-arteest.lib`: Vehicle Paint writes into cached per-tree state flags (4 seams).
- `war-paint.lib`: global visor gate uses `Draw(ViewHandle)`; action feedback uses KSA logging.
- `godzilla.lib`: visual cull redirected at `Vehicle.IsLargeEnoughToRender` (visual patches had rolled back).
- `eternal-flame.lib`: fuel refill moved to the vehicle-solver prefix (refill during burns).
- `garrys-torch.lib` / `dent-wizard.lib`: join the nearest-orbit job before teleports/launches.
- `bloomin-onion.lib`: distant-sphere ring-shadow sync targets `DistantSphereRenderer._material`.
- `doh.lib`: backpack part creates its own tree (`Part.CreateOwnTree`).
- `iron-man.lib`, `dont-stifle-me.lib`: nullable `Part.Tree` handling.

### [ksa-upgrade.tests](ksa-upgrade.tests)

Managed executable linking production Blinky feed diagnostics, Free Fallin material restoration,
the camera cutscene orbit hand-back reflection watchlist (`CameraCutsceneChecks`),
and (5482) the shared `PartRenderFilter` and Vehicle Paint patches. Covers empty/selected drain
views, per-canopy originals and re-enable behavior, external material changes; shared render-filter compaction, owners, dent
alignment and fail-open cases; paint in cached static/dynamic state flags and single invalidation. Also links production capsule-glass filtering and shared IVA ownership for exact window isolation, late models, independent toggle orders, shadow-proxy preservation and unpatch cleanup.
The production War Paint visor patch is tested through real Harmony for per-view glass-only
gating, new kittens, default visible state and targeted removal/reset.
Managed Harmony fixtures avoid native game and GPU initialization; see [README](ksa-upgrade.tests/README.md).
Additional startup regressions exercise the production patch-group report and LF/CRLF/mixed shader
parsing, including malformed definitions and real game shader transforms. KSA 5707 adds metadata-only
checks on the real KSA.dll (`Ksa5707Checks`, via the shared `KsaAssemblyProbe`): every `Part`
constructor reaches the private seam Iron Man patches, Pebbles' material-binding list equals every stock
binding method, and the static color pass skips null pipelines.
The 5801 metadata checks also verify kitten animation phase fields and that the pose hook follows
native locomotion/condition selection, alongside the per-kitten ownership/save regression suite.
