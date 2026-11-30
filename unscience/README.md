# Unscience — Unified Supermod

War Paint centralizes per-kitten colors, saved presets, live material editing and Unset. DOH selects
a saved preset for spawning; Humble retains part paint and emissive controls. War Paint also owns
the global Show visor glass checkbox and draw gate, with action feedback in the game logger.
Existing saved kitten colors migrate. [Controls](../war-paint.lib/README.md) · [validation](../plans/WAR_PAINT_CONSOLIDATION.md).

## 5801 despawn / shutdown follow-up

`GameShutdownPatches` calls the existing Unload at the start of native Program.Dispose, after joining
workers and draining the live device. All feature resources and UI settings are handled while KSA's
renderer/ImGui still exist. Unload is idempotent, so StarMap's subsequent callback cannot use freed
Vulkan handles. DOH surface spawns use the physics handoff; Smite uses the native kill buffer.
Its default relative offset is (1, 1, -2) m.

See [evidence and native acceptance](../plans/DOH_DESPAWN_5801_FOLLOWUP.md).

The Unscience entry module uses the [shared runtime bootstrap](../Shared/README.md) for early default-context networking preload and one assembly/path/context report before submod construction. Networking incompatibility is reported without disabling unrelated submods. No scene-save IDs, payloads, ownership APIs or hooks change.

Run `python3 tools/check_runtime_bootstrap.py --entry-assembly unscience/bin/Release/net10.0/MeowSci.Unscience.dll` after the solution build. The helper has no separate runtime DLL or cross-mod dependency.

Unscience is the only distributed mod. `dotnet build` deploys one `unscience/` folder;
feature libraries remain separate projects with explicit references. Former standalone hosts are
retained for development and are not deployed or published. See [distribution](../README.md#distribution).

The release also loads [Beverage Cooler](../beverage-cooler/README.md), asset-only native content:
Red/Stainless Steel variants, an Actuate lid and a 30 L supplies locker. KSA owns its saved state;
it adds no toolbox submod or feature assembly. XML, meshes, animation and textures ship together.
The lid/finish rendering fix needs a KSA restart to clear cached models; existing cooler saves
retain their template IDs, supplies and actuation state. In-game retesting remains pending.
The cooler now uses 710 visible triangles, 112 coarse picking triangles and nine 128px maps.
`scripts/check-cooler-assets.py` enforces exported budgets and proxy bounds during distribution
validation. Saved state and native mechanics are unchanged; frame-time effects still need profiling.
The tub and lid underside use native Core foil, with corrected one-sided winding and a closed
shell/foil seam. All twelve model bindings are cache-tested; existing craft/state remain compatible.

A unified supermod that consolidates KSA feature libraries into a single ImGui window with collapsible headers. Each submod's content appears under its own header, and a gear icon context menu lets you toggle individual submod visibility.

## Included Submods

| Submod | Description |
|--------|-------------|
| Blinky — Dynamic LCD Grid | Builds and controls pixel grids on vehicle light parts |
| Bloomin' Onion | Creates and edits planetary ring systems at runtime |
| BYO Music | Imported vessel-attached 3D sounds, repeat/gaps and live volume/range |
| Camera Controller Override | Camera cutscene designer: target-relative zoom/spiral/orbit/pan/rotate/shake steps, groups, blending, modal step editor and a reusable cutscene library |
| Dent Wizard | Fires vessels/EVA kittens from the camera at target-relative speed; click a vessel or terrain |
| Doh | Spawns EVA kittens and customizes their materials |
| Don't Stifle Me | Extends vehicle-editor scale and configurable-value limits |
| Eternal Flame — Infinite Fuel | Monitors vehicles and periodically refills all fuel tanks |
| Garry's Torch | Welds vehicles together with position/rotation offsets and independent X/Y/Z scale |
| Godzilla | Smart vessel sizing, Basic XYZ scales, independent physics/collider scaling and restoration |
| Glass — Camera Lens | Overrides camera FOV with presets or manual control |
| Graffiti — PNG Decals | Click-to-place projected PNG decals on vehicle hulls, deployed parachute cloth, and terrain |
| Free Fallin — Parachute Customizer | Applies a global stock tint, panel-tiled or cohesive full-canopy PNG, centered decal, and canopy PBR controls |
| Hot Pursuit | Mounts live secondary cameras on vehicle parts |
| Humble Arteest | Engine emissive controls and experimental vehicle part paint |
| I Feel Seen | Forces vehicle render data updates at any distance |
| Iron Man | EVA/Iron Man flight-mode buttons, upright editing, configurable nodes, rocket controls and upright surface teleports in Iron Man mode |
| Its So Shiny | Builds and controls Blinky-style pixel grids from built-in light parts |
| Kitchen Sink | Editor fixes, IVA visibility, experimental see-through capsule windows, unlocked IVA camera and G-load protection |
| Kitten Animations | Edits any EVA kitten; independent body/expression holds survive camera/control switches and scene saves |
| Kiwi's Marbles | Welds celestial bodies to other orbiters with CCI offsets |
| Rocky McRock Face | Swaps planetary ring meshes/textures (Saturn's rock field) with any built-in mesh |
| Pebbles — Ground Clutter | Replaces selected planet clutter types with built-in meshes or GLBs, with scale, collider editing and per-planet restore |
| Pyro | Customizes volumetric engine exhaust plumes |
| Save Yourself | Timed auto saves through KSA's own save path, named `<prefix>_YYYYMMDDTHHMMSS` |
| Skittles — Theme Manager | Applies and saves ImGui themes with a built-in style editor |
| Sphinx | Places imported textured GLB statics with terrain alignment, XYZ transforms and shared PNG overrides |
| Wing Walker | Surface-mounted External Seat and Standing Mount for native crew, with finite supplies |
| The Tick | Makes chosen vessels indestructible by forces: unbreakable parts plus suppressed G-load / aero-pressure destruction |
| Thug Life | Renders a custom textured quad through KSA's main render pass |
| War Paint | Preset material coloring, active assignments, game-log feedback and a global Show visor glass checkbox |
| You Didn't See Anything | Keeps ImGui windows visible during F2 hide UI, optionally only detached OS windows and excluding stock gauges |
| Zippo — Light Control | Controls light appearance and queued transitions, plus repeating Disco color, actuation, and spotlight-spread cycles |

## Usage

- **F11** — Toggle the unscience window
- **Gear icon (⚙)** — Opens a popup to show/hide individual submods
- Each submod has a **collapsible header** that can be expanded or collapsed
- **DOH** — edit **Vehicle name** / **Name prefix** before either spawn button. The field defaults
  to `Kitten_doh_`; single spawns use the exact text, batches append numbers, and blank input uses
  automatic naming. **Spawn at...** is immediately right of **Spawn Kitten(s)**: click a ground/part
  surface to place one kitten with a green/red capsule clearance preview; Esc/right-click cancels.
  Count/offset apply to the relative spawn action. Completed kittens save natively, and scene reset
  cancels unexecuted placement input. [Details](../doh/README.md#usage).
- The **Skittles Theme Editor** opens in a separate window via the "Open Theme Editor" button

**You Didn't See Anything** starts disabled. Open its header and enable **Keep ImGui windows
visible when UI is hidden** before pressing F2. **Detached OS windows only** selects independent
platform windows; **Hide stock gauges** excludes KSA's built-in flight/EVA/editor gauge canvases.
The switches are scene-saved. ImGui window layout retains its existing ownership. Native rendering,
focus, docking and popup behavior still require in-game acceptance.
Menus/dialogs owned by excluded windows are dismissed; overlays drawn outside ordinary windows
remain hidden with F2.
[Feature details](../you-didnt-see-anything.lib/README.md).

Kitchen Sink → **See Inside Capsule (Experimental)** tries the stock medium/Gemini capsule
with its opaque exterior windows hidden and native IVA glass retained. It is off by default,
reversible, and saved in its own scene record. Interiors are revealed globally while enabled;
**Always Render IVA Interiors** keeps its independent preference. Native glass alignment, tint
and exterior lighting remain to be checked in game. [Controls and limits](../kitchen-sink/README.md#capsule-glass-experiment).

In flight and the vehicle editor, forced interiors require one of those two switches. Opening
the editor never forces interiors. Both switches off restores native visibility, including normal
IVA and crew portrait rendering; existing scene-save records retain their ownership and format.

**Wing Walker:** place an External Seat or Standing Mount from the editor’s External Crew category.
Selection, pickup and gizmo moves unassign affected external crew; symmetry/copying also clears
assignments before cloning. Set placement and symmetry first, then assign each kitten.
Assign crew in the part controls or board near its entry point; the portrait offers EVA. A helmet
and standing-pose fix awaits in-game visual retest. Supplies are
finite, there is no shielding, and a surface mount does not create a habitat passage. KSA saves the
part, crew and life support; no new sidecar is used. [Details](../wing-walker.lib/README.md) ·
[pending acceptance](../plans/WING_WALKER.md).
External Seat now has dingier, heavily weathered rainbow cloth, a square gold-foil frame, 1,028 visible triangles and 96 coarse
picking proxies. Its three 256px maps stay external to the geometry-only GLB. Distribution checks
enforce chair budgets and native foil UV bounds; crew, supplies, physics and save identities are unchanged.

## Architecture

- **`ISubmod`** interface (from `ksa-abstractions.lib`) defines the submod contract: `Name`, `Initialize()`, `Update(dt)`, `RenderContent()`, `Dispose()`
- **`Mod.cs`** orchestrates all submods — instantiates lib submod classes directly, calls `Update()` every frame for all (even hidden), renders only visible ones
- **Hidden-HUD (F2) resilience**: `HiddenUiFrameHook.BeforeGui` replays `UpdateSubmods(dt)` while KSA skips StarMap UI callbacks. You Didn't See Anything optionally resumes normal GUI dispatch and suppresses that fallback update to avoid duplication. Welds run independently through `GarrysTorchPatches` in `Program.PrepareFrame`. With the feature disabled, mod windows and F11 follow normal F2 behavior.
- **`Patcher.cs`** consolidates Harmony patches from blinky and its-so-shiny (render-skip through the shared `PartRenderFilter`), camera-controller-override (cutscene playback via `CameraControllerOverridePatches`), free-fallin (canopy material substitution and material-gated full-canopy shader projection via `FreeFallinPatches`), garrys-torch (KittenEva XYZ render-scale correction via `KittenScalePatches`), glass (FOV override), graffiti (projected-decal render pass via `GraffitiPatches`), i-feel-seen (render distance), pyro (exhaust submission via `PyroPatches`), skittles (hotkey blocking), and dont-stifle-me (editor scale and configurable-value limits via `EditorScalePatches` / `EditorValueLimitPatches`), delegating to patch helpers in each lib
- **Patch startup diagnostics**: a failed patch group logs its complete exception, including inner errors and stacks, while subsequent groups still run. The final log reports completed/attempted and failed group counts and names every failed group. “Completed without throwing” describes the installer call: optional helpers can still disable unsupported paths or have no controller. Each startup gets a fresh report; this transient diagnostic state is excluded from scene saves. Removal failures also log complete exceptions.
- **Garry's Torch update timing**: the shared `GarrysTorchPatches` frame transpiler runs weld animation and teleports after completed orbit/vehicle/cloth results are applied and before any next-step physics snapshots. Teleports use `SimStep.PreviousTime`, preserving source actuator state and body/origin time alignment. Ordinary submod and UI updates do not advance welds. On KSA 5482, teleports, launches, queued mutations and deferred loads first join the game's nearest-orbit job (`PhysicsFrameHook.JoinOrbitReaders`), which reads orbit points that a teleport disposes.
- **Eternal Flame refill timing**: fuel and battery refills both run in the `Universe.ExecuteNextVehicleSolvers` prefix, before the vehicle worker snapshots module state, so burning engines no longer overwrite fuel refills.
- Submod implementations live in their respective **`.lib` projects** (for example `BlinkySubmod` + `BlinkyPatchState` in `blinky.lib`, `CameraControllerOverrideSubmod` in `camera-controller-override.lib`, and `KittenAnimationsSubmod` in `kitten-animations.lib`)
- **`unscience/Submods/`** directory has been removed — no intermediate wrapper layer
- Each lib submod owns its own ImGui `RenderContent()` — unscience just calls it

## Dependencies

The supermod references each included feature's `.lib` project plus `ksa-abstractions.lib`; see `unscience.csproj` for the authoritative dependency list.

## Pebbles integration

Pebbles uses the existing collapsible submod panel and feature-owned session state. Author a
mesh/GLB and colliders, select a planet and clutter types, then Apply. Applied clutter and import
counts appear below the form, alongside restore-type, restore-planet and release-all controls.
The floating collider editor/browser continue rendering when the main panel is collapsed.
`Patcher.cs` wires its controller into the shared Harmony instance; cleanup removes only
Pebbles methods. The host's existing HotkeyGuard and hidden-HUD update hook cover Pebbles.
No newux shell, workspace persistence or Live State framework is included.
See [Pebbles README](../pebbles.lib/README.md) for usage and limitations.

Godzilla adds session-based Smart vessel resizing, raw XYZ Basic scaling, independent **Scale physics** and **Scale colliders** runtime toggles, and restore controls.
See [Godzilla](../godzilla/README.md).

Sphinx is registered as a regular submod; `Patcher.cs` applies/removes its native static-object
render postfixes. [Sphinx usage](../sphinx/README.md) covers placements and model limits.

Iron Man is registered with `IronManPatches` on the shared Harmony instance. Per-kitten activation
is off by default; authored connector persistence and equipment rendering remain passive while
flight mode is disabled. See [usage and save requirements](../iron-man/README.md).

## Scene saves

Use KSA's ordinary **Save**, **Overwrite** and **Load**. Unscience adds `unscience.json` beside
`universe.xml` in each save directory, and automatically reconstructs scene setups when that save
is loaded. This is separate from **State → Auto save window layout**. Scene state is saved when
KSA saves the game; the window-layout timer does not save the game.

The toolbox displays the most recent save/load result and expandable diagnostics. KSA 5482 no
longer throws for a failed native save or an unreadable save, so the host detects and reports them:

- **Failed save** (for example, the old save folder is locked or outside the saves root):
  `KSA could not write save '<name>'; Unscience state was not written.` No `unscience.json` is
  written, so an old folder that survives keeps its original sidecar.
- **Unreadable `universe.xml`**:
  `Load failed: KSA could not read save '<name>'; the current scene was left unchanged.`
  KSA logs the error and does not replace the world.

Saves capture feature-owned configuration, targets and original values needed by Restore/Unweld controls.
Created grid parts, spawned kittens and other native state are rebound after KSA reconstructs them;
they are not spawned twice. Runtime part IDs are remapped using durable tree addresses.
Loads execute at the next simulation boundary before new physics and UI work.

Loading a native save without Unscience data clears old scene setups. Missing targets/assets,
incompatible feature versions and partial restores are listed. Failed/partial feature records
remain in subsequent saves so missing entries are not silently lost. While a feature record is
retained, its current edits do not replace that record; **Use current setup for future saves**
discards retained records understood by this build so the current setup can be saved instead.
Unknown feature versions stay retained. Original save files are unchanged until overwritten.
Saves written while the retired Parts Now submod was installed carry a `parts-now` record. This
build has no owner for it, so a load lists it as an unsupported feature and carries it forward
unchanged; the native save and every other feature still load normally. Mod folders that Parts Now
installed are ordinary KSA content mods (enabled in `manifest.toml`) and keep loading at boot.

Imported **PNG, GLB and sound libraries** must remain installed. When moving a save to another
computer, copy these dependencies too. Part templates (including content-mod parts) must be
installed before loading; known missing part/character dependencies reject the load before the
current scene is destroyed. Optional missing media leaves a retained feature record.
PNG/audio references use catalog filenames; GLB identities additionally verify content hashes.
Named preset libraries remain global. Skittles also stores the applied style in scene saves.

Camera sequences restore stopped; audio entries restore paused with **Resume** starting from the
beginning. Iron Man modes restore with engines disarmed. Weld/light animation queues continue from captured progress; raw GPU/audio/physics execution
state and transient expression blends are not simulation checkpoints. See each
feature's README and the [implemented coverage and acceptance checklist](../plans/saves-acceptance.md) for details.

A sidecar copied beside a different `universe.xml`, malformed data, or a future document schema is
reported and not applied. Native saves remain usable without the sidecar where their required
part mods are installed. Atomic sidecar writing does not make KSA's native overwrite atomic. Since
KSA 5482, `Write` deletes and recreates the save folder after state capture and before writing native
files. A failed deletion can leave the old save intact or partly deleted. Keep normal backup copies
for valuable scenes.

Architecture: `UnscienceSaves` discovers library participants and wires shared `NativeSaveHooks`;
`SceneSaveCoordinator` orders/reset/replays them and retains failed records. See the
[implementation plan](../plans/SAVES.md) and [integration map](../scope/saves.md).

## Dent Wizard integration

[Dent Wizard](../dent-wizard/README.md) is a regular submod with a filterable source picker and
Graffiti-style one-shot or toggleable Automatic mode gesture; automatic mode re-fires the same
source on each new world click. The host explicitly ensures the existing `PhysicsFrameHook`;
Dent Wizard executes pending launches through `BeforePhysics` with `SimStep.PreviousTime`.
Its transient save participant clears selection, speed and pending/armed launches before world
replacement. Native KSA saves retain the resulting vessel position and velocity.

## Kitchen Sink G-load protection

Kitchen Sink also provides **Unlock IVA Camera**. Enter IVA and enable the toggle to fly
around using free cam controls while retaining IVA rendering/audio and configured ray tracing.
The camera follows the vehicle's body frame. **Return to Seat** or switching the toggle off
restores the seat. Unlock, speed, exact seat and detached pose are saved in the sidecar.
See [controls and limitations](../kitchen-sink/README.md#unlock-iva-camera).

Kitchen Sink's **G-load Invincibility** panel protects multiple selected vehicles from whole-vehicle
G-load destruction while retaining collisions and other damage checks. Its active list is
saved in the Unscience sidecar and rebound after native vehicle reconstruction. See [Kitchen Sink](../kitchen-sink/README.md).
Reconciled with KSA 5438: no G-load/save migration is needed, and the consolidated host retains
upstream's shared dent-aware IVA patch. [Build and test evidence](../plans/KSA_5438_RECONCILIATION.md).
On KSA 5482 the G-load detector is unchanged. The shared IVA helper now reveals editor interiors
through `PartTreeRenderData.Compose`.

## The Tick indestructibility

[The Tick](../the-tick/README.md) protects exact registered vessels from every force-based
destruction path: parts owned by the vessel report an unbreakable crash tolerance (per-vessel,
without touching shared part templates), and the whole-vehicle G-load / dynamic-pressure destruction
event is discarded while telemetry stays native. Its active list is saved in the Unscience sidecar as
the version-1 `the-tick` record and rebound after reconstruction. Protected vessels do not dent.
It is independent of Kitchen Sink's G-load-only protection; both patches may be installed together.

## Save Yourself auto saves

[Save Yourself](../save-yourself/README.md) writes a new KSA save every N real seconds (5–300,
default 30, off by default) named `<prefix>_YYYYMMDDTHHMMSS` through the same path as the GAME SAVES
window, so the Unscience sidecar is written with each one. The prefix, toggle and interval are a
global preference in `.unscience/save-yourself.toml`, alongside the window layout, and are never
part of a game save; loading a game does not change them. Saves wait while no world is loaded or
the vehicle editor is open.

## KSA compatibility

The current checkout targets **KSA 2026.11.25.5949**, diffed from 5901.
The build, 23 managed suites, metadata/source checks and bootstrap harness pass; native acceptance
is pending. See [5949 upgrade report](../plans/KSA_5949_UPGRADE.md).

- **Iron Man** works again on 5949: a game change had stopped all of its patches from installing,
  which would also have let a world load drop equipment from custom anchors.
- **Saves** survive KSA's new in-game star-system switching: loading a save from another system keeps
  every Unscience feature's saved state, and saves from a system contained in the running one (for
  example a Solar System save in Solar System + Interstellar) load in place instead of being refused.
- **Pebbles** clutter types without colliders snap to the planet mesh, which KSA 5949 builds only on
  bodies whose stock clutter does so (and only out to that clutter's range). On Luna, Mars and for
  Earth's trees such replacements are refused with an explanation; add colliders to use them there.
  Disabling a clutter type works everywhere.
- **Blinky** diagnostics treat an engine's gas-generator core as required, as KSA now does.
- **BYO Music** vessel playback starts correctly (it had always failed with an error).

Earlier (5901) changes:

- **Iron Man** equipment stays on its custom anchors when a world or blueprint loads (5901's new
  load-time connector cleanup would otherwise detach it and show a yellow alert), and RCS keeps
  working right after switching between EVA and rocket mode. Anchor links already lost by loading
  and re-saving on 5901 without this fix cannot be recovered.
- **Pebbles** Apply, Restore and save-load replay work again on 5901.
- **You Didn't See Anything** hides the new Crew Clock along with the stock gauges.
- **Wing Walker** seats and standing mounts are command points: an able rider can fly the vessel
  (5901 only counts crew in a control part's own compartment), with "Control from here" in the part menu.
- An incapacitated Iron Man kitten keeps any Auto attitude/burn running and cannot cancel it.

Earlier (5801) changes:

- Existing Iron Man anchor payloads migrate from legacy native Id attributes; new world/blueprint
  saves use an anchor module record. Native connected-anchor and undo/redo acceptance remains open.
- Vehicle Paint keeps native habitat highlights intact, using slightly lower transient GPU color
  precision; saved RGB colors are unchanged. DOH follows the new resolved material/texture links.
- Pebbles retains native curvature and terrain blending; legacy recipes inherit stock defaults.
- Rings, Disco and capsule filtering use native keys/resolved links. Pyro uses the new SI atmosphere.
- Life support, suit supplies, crew conditions and game rules remain owned by KSA saves. The Tick
  and Kitchen Sink protect against forces, not life-support/radiation deaths.

Earlier (5707) changes:

- **Iron Man** kittens with custom nodes load correctly again (on 5707 they lost their nodes, kept a
  garbled name, or failed to load when a node was connected), and editor *Copy Tree* keeps the nodes.
- **Sphinx** statics are skipped, like KSA's own statics, on GPUs that cannot build KSA's static-object
  pipeline, instead of risking a crash.
- **Pebbles** clutter feeds KSA's new ambient-occlusion pre-pass correctly and keeps the stock trees'
  new foliage-lighting flag; older saved recipes inherit it.
- **DOH** refuses a spawn name that belongs to a kitten in the roster, because KSA now gives an EVA
  kitten that roster entry's radiation dose and can mark it killed.
- KSA's new radiation can kill kittens that The Tick or Kitchen Sink protect: they guard against
  impacts and G-loads only. Hot Pursuit feeds now show clouds and use noticeably more video memory.

Earlier (5638) user-visible changes:

- **Parts Now was removed.** Saves that contain its record still load; the record is kept and
  reported as an unsupported feature.
- Loading a save whose vessel uses a missing part mod or character no longer refuses the whole
  load: KSA skips that vessel with its own alert and Unscience shows a warning.
- The Tick and Kitchen Sink G-load protection work again (they were silently disabled on 5638), and
  protected EVA kittens also survive KSA's new hard-landing death.
- Free Fallin's Full Canopy shader uses the new descriptor sets; it disables itself with a log line
  if the game's shader layout can't be read.
- Kiwi's Marbles welds that target a star now survive save/load; DOH despawn uses KSA's own vehicle
  teardown; Iron Man's navball thrust marker points along the rocket nose; Hot Pursuit, camera
  sequences far from the origin and Blinky's fuel pairing (magnetic-trap tanks) were adjusted.

Earlier (5482) user-visible changes:

- Meshes hidden by Blinky/It's So Shiny still render in raytraced IVA views (known gap).
- Eternal Flame refills fuel during burns; this needs in-game confirmation.
- Blinky no longer logs a false *0/N pixel parts reached at least one tank* warning after every build.
- New save status messages for failed saves and unreadable saves (see [Scene saves](#scene-saves)).
- Godzilla's visual-only and collider-only modes, Vehicle Paint, the kitten visor toggle, DOH
  spawning and editor IVA interiors required 5482 fixes, and each still needs an in-game check.
- Pebbles keeps knocked-loose (displaced) and removed clutter across apply/restore; KSA's new native
  clutter saves stay on the stock spacing, and override spacings are kept in a `pebbles.clutter-state`
  save record. Pebbles recipes that include Earth trees captured on 5438 report "changed since capture".
