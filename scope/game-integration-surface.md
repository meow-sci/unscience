## IVA visibility follows explicit switches (5801, 2026-11-11)

`IvaForceRender` now patches only `PartModel..ctor(PartModelModule.Template)`
(`ksa-abstractions.lib/IvaForceRender.cs:58-60,97-104`). Kitchen Sink's independent toggle and
capsule-glass requirement control `Template.Internal` in both editor and flight. The unconditional
`PartTreeRenderData.Compose` prefix/finalizer, editor cache and viewport/editor reads are retired.
Both-off views keep native IVA/inside-vehicle gates. Save IDs, payloads and ownership are unchanged.
Thirty production render/ownership checks, Kitchen Sink save checks and the full build pass;
native appearance/load acceptance remains pending. [Current integration](00-architecture-and-abstractions.md#ivaforcerendercs)
· [evidence](../plans/IVA_VISIBILITY_SWITCHES.md).

## Beverage Cooler native assets (5801)

`unscience/mod.toml` loads `BeverageCooler.xml`. `PartTemplate.VariantRefs` and native
`VariantFamilyCheck` constrain Red/Stainless Steel to cosmetic SubPart differences; all root
mechanics are inherited. Stable `Body`, `Lid`, `LidCollider` slots use custom MeshAtlas/PartModel/
MeshView/PbrMaterial content, with a shared identical mechanical lid Ref. `KeyframeAnimationModule`
binds the first animation clip through an animated Hinge ancestor to unanimated Lid/LidCollider
nodes; ShowDeployRetract=false exposes Actuate. Root `HabitatTemplate` stores 30 L (12 meals+2
scrubbers), with native passage/access rules. KSA's PartInstance, HabitatData and
KeyframeAnimationData own durable state. Native CPU checks cover parser/family/capacity/serialization;
rendering, contacts and full-world acceptance remain pending. `PartModel.Get` globally caches by
component Key alone, so all twelve render keys are namespaced and unique, including both finishes and foil.
The former Shell/Trim collisions caused duplicate-body lids and red-only variants; native cache
regression checks exact returned templates. No patch, runtime reflection or sidecar.
Low-poly geometry retains the earlier six mesh IDs/eight keys and adds two foil mesh IDs/four
stateless model keys, with all XML mechanics/save slots unchanged. `check-cooler-assets.py` enforces exported triangle/vertex budgets,
one primitive per mesh, identity nodes, visible attributes, proxy coverage of visible bounds and
nine <=128px PNGs before packaging. Core foil lines the tub/lid underside; geometric winding/ray
coverage and a closed shell/foil seam protect against backface-culling holes. Native texture allocation retains source dimensions;
`BucketType` groups statistics rather than upscaling maps. The reported FPS cause remains unprofiled.
[Complete asset/type contracts](beverage-cooler.md).

## Wing Walker (5801)

Editor crew duplication is guarded by `VehicleEditor.OnMouseButton(GlfwWindow, GlfwMouseButton,
GlfwButtonAction, GlfwModifier)` prefix/postfix and private static `PartCloner.Gather(Part,uint)`
prefix. Selection/pickup/gizmo start unassign affected external seats; pre-copy capture also covers
crew reassigned after selection. `Vehicle.SetSeatCrew` with zero hash plus native history APIs
preserve roster/save ownership. Exact active-tree/subtree references exclude stock, unrelated,
stale and disposed targets. Thirty-two production checks, actual 5801 signatures/empty-seat save
behavior and the full build pass; native symmetry/undo/redo/load acceptance remains pending.
[Evidence](../plans/WING_WALKER.md#editor-crew-duplication-follow-up).

`SuperMeshRenderSystem.ClearBuckets(IViewport)` postfix submits noncontrolled and editor external
seats; native controlled/portrait paths remain in charge. Exact Harmony targets also include
`IVASeat.UpdateSeatedRenderable(IViewport, int, double, ref readonly double4x4)`, public
`KittenRenderable.UpdateRenderData(IViewport, int, double, float4x4, double3, double3, in LocomotionState, in KittenAnimInputs)` and
`IVASeat.GetSeatedModelPointAsmb(in float3, double)`, `KittenEva.BoardVehicle(Vehicle, EVADoor)`
and `Vehicle.AddCrew(KeyHash, string, string)`. Boarding scopes the exact aligned seat and uses
native `Vehicle.SetSeatCrew` after duplicate, stale and occupied checks, avoiding ambiguity from
repeated part runtime IDs; suit return and the remaining boarding path stay native. The public render
patch scopes helmet and ear pose for both external parts and an immediate ground idle for standing;
five private appearance fields are name/type-checked and temporary changes restored. Native head
masking, War Paint visor gating and seat-owned MMU remain intact. Native part IDs, custom beach chair/strap atlases, native gold foil material, Capsules tags, habitat, tanks,
`CrewSeat` and `EVADoor` are inventoried in [Wing Walker](wing-walker.md). Earlier solution, fixture, XML and distribution checks passed. The appearance fix passes the focused
and full solution builds, distribution check and 5801 native signature/CPU animation probe; the
updated production fixture passes, while in-game visual acceptance remains pending.
The chair art uses four-sided foil-frame beams, dingier heavily weathered webbing and a separate coarse
MeshView proxy: 1,028 visible/96 picking triangles, with an 84,160-byte geometry-only GLB.
`check-chair-assets.py` enforces geometry/vertex/texture budgets, three stable mesh
IDs, one primitive each, identity nodes, native streams, planar frame normals, native-scale UVs inside the Core
foil patch and proxy bounds. Three 256px maps remain external; no images/materials are embedded in
the chair GLB. Native XML, crew/life support, collider and save identities are unchanged.

## You Didn't See Anything — F2 window retention (5801)

| Surface | Owner | Contract |
|---|---|---|
| `Program.OnFrame(double,double)` / `OnDrawUiThreadSafe(double)` UI-only `DrawUI` gates | you-didnt-see-anything.lib / HiddenUiVisibilityPatches | Guarded Harmony transpilers resume window submission while `Program.DrawUI` remains false; exact call counts checked |
| `Program.PrepareImGui(double)` | you-didnt-see-anything.lib | Prefix installs native ImGui context hooks before `NewFrame`; readiness failure keeps ordinary F2 behavior |
| `Program.DrawMenuBar`, `Universe.OnDrawUi`, `GaugeCanvas.OnDrawUi/OnDrawUiFinal` | you-didnt-see-anything.lib | Keep native menu/world overlays hidden; optionally exclude the 15 stock canvas IDs |
| `GaugeCanvas.AllCanvases`, `Id`, `DebugTitle` and `###` window identity | you-didnt-see-anything.lib | Resolve built-in gauges by stable canvas IDs rather than allocation-dependent ImGui window numbers |
| ImGui context hooks / window flags, hierarchy, viewport IDs, draw lists and draw data | you-didnt-see-anything.lib | Native input/visibility filtering for detached-only selection; depends on game-shipped ImGui ABI; no managed Begin interception |
| `HiddenUiFrameHook` fallback dispatch | ksa-abstractions.lib / Unscience | Avoid duplicate feature updates when normal StarMap callbacks run during hidden UI |
| Optional `Purr2D2.Runtime.GameHooks` / `SaberRuntime`; `Program.GetWindow()` / `Brutal.GlfwApi.GlfwWindow` | you-didnt-see-anything.lib / Purr2D2UiPatches | Open the mod's two UI gates; retain detached panels, guard custom main-window input, release gestures on transitions/unload; exact reflection surface in UI map |
| `ISubmod` / `ISaveParticipantSource` | you-didnt-see-anything.lib / YouDidntSeeAnythingSubmod | Scene record `you-didnt-see-anything` v1, disabled default and legacy/vanilla reset; no pointer persistence |

Reflection/IL watchlist additions: exact private `Program.OnDrawUiThreadSafe`, protected
`Program.OnFrame`, `Program.DrawMenuBar`, and `GaugeCanvas.OnDrawUiFinal` signatures plus expected
`get_DrawUI` gate counts. Native ImGui layout/context hooks require re-verification after a Brutal
update. No shaders or game assets are modified; `Content/Core/Gauges.xml` supplies denylist knowledge.
Optional purr2d2 reflection watchlist: `GameHooks.Overlay`/`Runtime`, `SaberRuntime.OverlayVisible`,
`BFL9KUiVisible`/`ForceUiVisible`/`KittenListVisible`, `IsHudDetached(HudPanel)` and enum names,
`Frame`, `OverlayFocusLost`, `OverlayCapturesPointer`, and seven custom input methods. Changed
gate counts or missing targets roll back only this compatibility patch group.
Native rendering/input acceptance is pending. [Full UI map](ui-customization.md#you-didnt-see-anything-5801) ·
[implementation record](../plans/YOU_DIDNT_SEE_ANYTHING.md).

## Kitchen Sink capsule glass experiment (5541)

## DOH click-to-spawn (5801)

| Surface | Owner | Contract |
|---|---|---|
| `Program.OnMouseButton` / `Program.OnKey` prefixes; main/hovered viewport, mouse latch, HUD/editor/map/console gates | doh / PlacementInputPatches | One-shot input ownership, complete press/release pairs and Escape cancellation; both hosts use targeted unpatch |
| `Cursor.GetPosition`, `Camera.ScreenToEgoRay/GetPositionEgo/EgoToScreen` | doh / picker and preview | Viewport-correct pixel capture, EGO queries and surface-relative capsule outline |
| `ColliderModule.RayCastEgo/Handle/PositionVehicleAsmb/Collider2VehicleAsmb`; native fallback `VehicleProperties.BoundingBoxAsmb` | doh / SurfaceScene | Physical parts/debris/kittens; actual scaled collider clearance |
| `Vehicle.TryGetClutterStatics`, `ConstraintSim.ReadOnlyShapes/Simulation`, `BubbleOrigin.GetBub2Cce`, Bepu `Simulation.RayCast/BroadPhase.GetOverlaps/CollisionBatcher` | doh / SurfaceScene and CapsuleCollisionQuery | Current native static contacts and detached volume queries at the safe physics handoff; no shared-shape mutations |
| `Celestial.GetTerrainHeightFromDirCcf(accurate:true)` / CCF transforms | doh / terrain picker and contact mesh | Nearest terrain/part/static comparison, slope normal and local 10 cm full-footprint mesh |
| `CapsuleColliderTemplate`, `KittenEva` collider modules and `Vehicle.CenterOfMassAsmb` | doh / surface spawn transaction | Real support point/COM correction, −Z up, fixed 2 cm gap; verify teleport pose/velocity/epoch |
| `ReadOnlyPhysicsStates.GetStatesCci/GetBodyRates/Time`, `CcfStatesToCci`, `IParentBody.GetAngularVelocityCci` | doh / SurfaceSpawnTarget | Coherent state and surface rotational velocity |
| `PhysicsFrameHook.Enqueue/BeforePhysics`, `SavedPartReference`, existing `doh` v1 reset | doh / placement lifecycle | One generation per gesture, exact target ownership, no old-world work or duplicate replay |

[Detailed integration, ownership and native acceptance](doh-placement.md).

## DOH native roster integration (5801)

Naming scans `CelestialSystem.All.UnsafeAsList()` / `Astronomical.Id` and
`Universe.KittenRoster.Kittens` / `KittenRosterEntryData.Name` for the highest matching numeric suffix.
Occupied single names and numbered batches advance automatically; native `All.TryGet` / roster
`Find` remain the final guards. Matching is case-insensitive; seated/retired/KIA names stay reserved.
No cached counter, Harmony hook or sidecar change. See [current naming contract](character-and-materials.md#doh-native-roster-integration-5801).

| Surface | Owner | Contract |
|---|---|---|
| Universe.KittenRoster.Kittens/Find; KittenRosterEntryData(name, character), NameHash/Character/Kia/Retired/AssignedVehicleId | doh / KittenSpawner.Roster | New/legacy tracked EVA registration; current unique targets only; no crew overwrite or resurrection |
| KittenRosterEntryData.StartMission(EvaAssignmentId); Vehicle.MarkLaunched | doh / spawn transaction, save replay, live maintenance | Same launch/EVA bookkeeping as native starting crew; existing missions/history remain untouched |
| UniverseData.KittenRoster + native boarding/recovery/KillCrew | KSA | Native roster/history persistence and lifecycle; no new DOH sidecar field or Harmony patch |
| CrewDisposition.Boarded in failed-construction cleanup | doh / KittenSpawner.Construction | Do not end unrelated missions; remove only a transaction-owned provisional roster row |

[Evidence, 102 managed checks and native acceptance](../plans/DOH_ROSTER_INTEGRATION.md).

## War Paint current integration ownership (5801)

War Paint is the central kitten color owner. DOH material sources move to
`war-paint.lib/Materials/`; avatar binding extraction moves to `NativeKittenPaintBackend.cs`.
Humble's KittenColor global buffer writer/editor is removed; its old MaterialColors payload migrates
through War Paint. Visor UI/draw gating moves to War Paint; the Humble v1 HideVisor field keeps
its compatibility capture/reset/replay. DOH selects saved presets and forwards coloring.

| Surface | Current owner / source | Status |
|---|---|---|
| KittenEva._renderable → _characterAvatar; five renderable MaterialIndices paths | war-paint / NativeKittenPaintBackend | Extracted DOH path, original binding capture and guarded restore |
| Program material/texture roots, AssetMap, native handles, BigBuffer/DeviceCtx, MaterialData stride80/AlbedoColor offset16 | war-paint / Materials | Existing cloning/upload path; exact native asset identity before reuse/release |
| KittenEva.Character.Id, Vehicle identity/disposal, VehicleProvider | war-paint / WarPaintService | Exact current target; no ambiguous fallback |
| ImGui.BeginPopupModal, WindowPadding, ImInputString.EvaluateLength | war-paint / WarPaintSubmod.Dialogs, WarPaintSubmod.Presets | Padding captured at Begin; enlarged dialogs/table; cached input length refreshed per frame despite EnterReturnsTrue; None deselection |
| KittenRenderable.UpdateRenderData → Helmet.VisorMesh.Draw(ViewHandle) | war-paint / KittenVisorPatches | Existing single-call gate relocated from Humble; global Show visor glass checkbox, default visible; legacy Humble save field retained |
| Brutal.Logging.DefaultCategory.Log.Info/Error | war-paint / WarPaintSubmod, KittenVisorPatches; doh / DohSubmod | Native action/error logging replaces panel status text; DOH also removes its redundant count label |
| ISubmod / ISaveParticipantSource | war-paint / WarPaintSubmod | `war-paint` v1/order85 adds optional PresetName; exact effective scene recipe replay and transient editor reset; no new Harmony target |
| Persistent global recipes / preset editor | war-paint / PaintPresetLibrary, PaintPresetEditor, WarPaintService.Presets | `.unscience/war-paint-presets.json`; atomic writes, live previews by named assignment, confirmed delete/unset; read-only partial catalogs retry against existing original-binding paths every 500 ms, preserving edits/baselines |

Legacy group/color migration, missing target retention and static/native verification boundaries:
[implementation](../plans/WAR_PAINT_CONSOLIDATION.md), [save contracts](saves.md).

## Humble Arteest native paint report (5801)

Immediate white vessels on Enable remain unresolved. Three agents found no confirmed exterior
cause; 64 stock/painted GLSL binaries compiled with unchanged SPIR-V interfaces. Runtime-only
activation/owner/source diagnostics and an opt-in untouched-stock compiler comparison add no game
hook or save field. Pre-existing raytraced IVA fragment caching is a separate limitation.
[Investigation](../plans/HUMBLE_ARTEEST_5801_PAINT_INVESTIGATION.md).

## Runtime framework startup

The entry-module bootstrap and first `Mod.OnFullyLoaded` diagnostic depend on .NET/StarMap load contexts, not a new KSA member or Harmony target. See [architecture](00-architecture-and-abstractions.md#runtime-networking-bootstrap). Existing game integration points and scene-save payloads are unchanged.

[Authoritative feature/asset map](ui-customization.md#kitchen-sink-capsule-glass-experiment-5541).
Default-off **See Inside Capsule (Experimental)** uses the existing shared
`PartTreeRenderData.Compose` batch compaction; static-model predicates OR with Blinky/Shiny's
full-part filters. New direct dependency: `PartModel.Template.Id` (`TemplateDataBase.Id`), matching
only `CoreCommandA_Subpart_MediumCapsuleWindowA_Model` / `...WindowB_Model` in
`Content/Core/CoreCommandAAssets.xml` (ordinary static models, default `RayTracing.Disabled`).
The native `CoreIVASpaceA_Subpart_MediumCapsuleAWindowGlass_Model` (`CoreIVASpaceAAssets.xml`)
and main-view `PartModelGlass` path remain untouched. Existing `IvaForceRender` internal-template
mutation gains independent owner requirements, excludes `ShadowProxy`, and restores on unpatch.
No new Harmony target, private reflection lookup or shader edit. Both hosts register/remove the
feature; `kitchen-sink-capsule-glass` boolean v1/order 20 resets/replays through scene saves.
Managed validation covers rendering ownership and persistence; actual main-view transparency,
window alignment/depth/tint and exterior lighting remain native acceptance. Secondary feeds
lack KSA's glass pass; seated crew submission limits remain native.

## Kitchen Sink IVA camera unlock (5541)

The same current-assembly build required Graffiti's
[`GlobalShaderBindings` descriptor migration](decals.md#ksa-5541-descriptor-migration):
per-view/current-frame `DescriptorSet(int)` with zero dynamic offsets; no saved payload change.

Authoritative new member map: [camera — unlocked IVA](camera.md#kitchen-sink-unlocked-iva-camera).
Reflection watchlist: protected `GameViewport.IvaController` setter and private
`IVASeat.IsCameraInThisSeat(IViewport)` (bool Harmony postfix). Controller inheritance/virtual
dispatch (`IVAController` with a private `FlyController`) must remain available. Direct members:
camera local pose/follow target and seat-return fields; vehicle Body2Cce/Asmb2Cce and held-input
reset; part/seat pose and module collections; main/input viewport, editor/modal/console and
ImGui capture flags. Both Kitchen Sink hosts own install/remove. Stock IVA mode, ray tracing
pipeline and audio selection remain native. New record `kitchen-sink-iva-camera` v1/order 190
uses shared stable vehicle/part resolution; no legacy record changes. Native acceptance pending.

## Dent Wizard integration (5438)

New `dent-wizard` / `dent-wizard.lib` source launcher is bundled in Unscience; `dent-wizard.tests`
links its production math and launch boundary code. Full member contracts and native acceptance:
[vehicle physics — Dent Wizard](vehicle-physics.md#dent-wizard).

| Surface | Owner / behavior |
|---|---|
| `VehicleProvider` / `Universe.CurrentSystem.All`; `Vehicle`, `KittenEva`, `IsDisposed/IsEditedVehicle/IsDebris/Id` | Any live vessel source, including EVA and debris; exact object validation at execution. |
| `Vehicle.TotalMass` | Live mass in kg beside every source and in the selected combo preview; read-only native telemetry. |
| `Cursor.GetEgoRay(Program.MainViewport)`, `Program.GetMainCamera/EditorFlag/HoveredViewport.IsMain`, `Camera.GetPositionEgo/NearbyCelestial` | Main-camera world clicks and camera-relative snapshots; one-shot or toggleable automatic re-fire. |
| `Vehicle.GetMatrixAsmb2Ego`, `Part.RayCastEgo`, root `PositionEgo/ScaleTotal`, `BoundingSphereRadiusBody`, `Ray.Raycast(BoundingSphere3D)` | Part triangles or EVA sphere, source excluded; 10 km range. |
| `Celestial.GetTerrainHeightFromDirCcf(accurate:true)`, `MeanRadius`, `GetCce2Ccf`; `IParentBody.GetCce2Cci/GetCcf2Cci(time)/GetAngularVelocityCci` | Terrain picking and CCI/CCF frame/rotation compensation. |
| `Vehicle.GetPositionCci/GetVelocityCci/GetBody2Cci/BodyRates/Parent`; `Orbit.CreateFromStateCci/OrbitLineColor` | Target orbital + hit-point spin velocity plus requested relative shot. |
| `Vehicle.Teleport`, `FlightPlan`, `UpdatePerFrameData`; shared `PhysicsFrameHook.BeforePhysics/IsApplied`, `SimStep.PreviousTime` | Safe one-shot native teleport and explicit failure detection; no new Harmony target. |
| `ISubmod`, StarMap lifecycle, `ISaveParticipant` v1 `dent-wizard`, shared `HotkeyGuard` | Transient gesture/config reset; native result saved by KSA. |

Solution build and managed launch checks pass. Native picking/EVA/collision acceptance remains
pending. No new string reflection, shader, asset or byte-layout dependency.

# Game Integration Surface — master index (unscience KSA mod suite)

## Current Iron Man integration (2026-09-07, 5402)

Default-off `IronManSubmod` is bundled in Unscience; the standalone StarMap host remains a
development project. Complete signatures, direct APIs, save format and native acceptance are in
[iron-man.md](iron-man.md).

| Game surface | Owner / behavior | Validation / risk |
|---|---|---|
| `IronManSubmod.IsConfigured/IsEnabled`; `KittenEva.ControlMode/SetControlMode`; `Vehicle.SetControlPart` | Full EVA/Iron Man mode switching; editor support independent of flight, valid EVA control-selection restoration | Actual production submod lifecycle fixture; queued transitions and native mode restrictions. See [flight modes](../plans/iron-man/FLIGHT_MODES.md). |
| `Vehicle.TeleportToLocation`; static `GetInitialKinematicStateForLocation`; `Vehicle.InitialKinematicState` | One guarded call-site adapter: active Iron Man kittens receive head-up surface placement with transformed full bounds, preserving native terrain/launchpad/orbit/event logic | Exact signatures and one-call IL guard; managed bounds/frame/rates/queue/isolation checks. General teleport and other helper callers untouched. See [surface teleport](../plans/iron-man/SURFACE_TELEPORT.md). |
| `Vehicle.Helm2Body` (was `Ctrl2Body` before 5638); private `Vehicle.UpdateNavBallMarkers` + field `_navBallMarkerData`; private `OrbitController.GetFrame2Ecl/EditorOnScroll`; `ThrusterController.RecomputeDynamicData/ManualControlMap`; `ThrusterControllerGlobalState` | Enabled Iron Man rocket helm (flight computer derives Tnm/Ctrl from it @5638), navball thrust marker in the live helm for enabled kittens, upright editor view/pan, geometric root-backpack RCS maps | Getter/camera/navball postfixes and guarded pan/map transpilers; explicit control choices preserved. Authority cache reset to all-zero `default` at joined membership changes (5638 frame-change gate). Navball hook logs and skips if missing. See [orientation](../plans/iron-man/ORIENTATION.md). |
| `GaugeCanvas.IsContextVisible`; `GaugeButtonFlightComputer.IsDisabled/PackData`; closed base `Vehicle.IsFlightComputerDisabled<Enum>` | Three guarded transpilers select vessel gauges + native policy for enabled kittens, preserve remaining context/target/burn/engine gates | Actual Harmony fixture checks; no generic-method patch or saved UI changes. See [flight-computer research](../plans/iron-man/FLIGHT_COMPUTER.md). |
| `FlightComputer.AttitudeFrame/AttitudeTrackTarget/CustomAttitudeTarget/RollMode/AngleDeadband/RateLimit`; `ActiveControlSystem.X/Y/Z` | Expanded disable/unload settings restoration and native actuator readout | Typed, managed snapshot checks; burn progress/telemetry untouched. |
| `VehicleUpdateState.PrepareFromVehicle`; `ReadOnlyVehicle`, `IsKitten` | Per-instance ordinary-vessel worker routing | Managed gating passes; character servos, collision/failure branches and flight require native acceptance. |
| `KittenEva.OnKey/ProcessInput`; original `Vehicle.OnKey/ProcessInput` | Conditional prefixes + reverse base dispatch; enabled Iron Man keyboard prefix at `Priority.First` before EVA action prefixes | Actual Harmony dispatch/coexistence checks; inactive kittens pass through. Purr2D2's companion worker guard respects `VehicleUpdateState.IsKitten == false`. |
| `Vehicle.UpdateRenderData`; `PartModelRenderer.UpdateRenderData`; `Program.VehiclesInFrame` | Early equipment upload / suppress late duplicate base; live nonvirtual base call preserves other mods | Actual Harmony render-order/coexistence checks; native multi-viewport acceptance pending. |
| `SuperMeshRenderSystem.ClearBuckets(IViewport)` (per-view since 5482); `KittenEva.Renderable`; editor assembly matrix | Existing character inserted into editor render phase | Bucket-clear/prepass ordering is load-bearing; no shader or allocation changes. |
| `VehicleEditor.OnFrame/OnMouseButton/OnKey/UpdateSelected/DeletePart/SetFocusedTree`; private `DuplicateHighlightedPart/RequestNewVehicle/FinalizeNewVehicle` | Protect EVA root while preserving accessory editing | String-method watchlist, entry/exit behavior and UI native checks. |
| `VehicleSaveData.Create(string,PartTree)`; `Character` | Preserve authored live kitten blueprint metadata | Empty-editor spawning still creates plain Vehicle. |
| `Part.GetReferenceWithChildren(ref uint,PartInstance,bool,EditorSnapshot.PreviousTransforms)` (4-param since 5939; nested type via `AccessTools.Inner`); `Part(string,PartTemplate,PartInstance,Part)` | Versioned instance-Id metadata and pre-index node reconstruction | Managed real Harmony + XML/index roundtrip; marked saves require mod. **5949:** the old 3-type lookup returned null and rolled back all Iron Man patches; `FindSerialize` + real-DLL `Ksa5949Checks`. |
| `Part.Connector.TemplateBase`, `TransformReference`, `Connectors`, `Connection`; `ScaleFactors`; `PartTree` dirty/recompute | Private up/down/custom nodes, bulk fuel links, transactional surface-link unload | Math/occupancy/unload/rollback checks; native snapping and resource flow pending. |
| `KittenBackPackPart`; `Content/Core/PartGameData.xml` feet origin / -Z-up | Supported asset identity and coordinate convention | Shared stock template unchanged. |
| `PhysicsFrameHook.Enqueue`; `VehicleProvider`; flight-computer/engine APIs; StarMap/ISubmod | Safe queued mutation, explicit session activation and restoration | Shared handoff from architecture scope; no saved activation. |


## Current Zippo Disco integration (backported 2026-09-06)

| Game surface | Owner / behavior | Status against 5402 |
|---|---|---|
| `Part.Modules.Get<LightModule>()`; writable `LightModule.Template`; all `TemplateData` fields | `zippo.lib/DiscoLight.cs` installs complete module-local template copies. Color and spotlight cone references are isolated per instance; restoration is conditional on retaining ownership. | Typed and compile-checked; field-completeness and native isolation need a live pass. |
| `ColorRgbReference(float3)`, `R/G/B/IndexedColor`, `OnDataLoad`; `FloatReference(float).Value` | Repeating color and spotlight inner/outer half-angle updates. Point lights skip spread. | Typed and compile-checked; rendering needs a live pass. |
| `Part.FullPart.Modules.Get<KeyframeAnimationModule>()`; `Shared.Duration`, `Shared.PartLookup`, `TimeGoal` | Matching moving-light assemblies alternate normalized goals. One Disco light owns a shared driver; release restores only an unchanged last write. | Typed and compile-checked; mirrored fan-out and mechanism behavior need a live pass. |
| `Part.LightSwitch` / `FullPart.LightSwitch`; `PowerConsumer.LightIsActive`; `Part.InstanceId` | Active-effect switch control/restoration and unambiguous UI identity. Exact runtime `Part` references are retired when absent from the live vehicle/debris scan. | Typed and compile-checked; destruction/unload restoration needs a live pass. |
| `[StarMapBeforeGui]` → `Program.OnDrawUiFrame(double)` | Standalone Zippo and the Unscience host both drive `ZippoSubmod.Update(dt)` so queued and Disco animations advance. | Existing lifecycle target; Unscience's existing hidden-HUD fallback covers the hosted feature. |

No new Harmony patch, render pass, shader ABI, byte offset, or asset path is introduced. Full rationale and
the acceptance checklist live in [celestial-and-lights.md](celestial-and-lights.md#zippo-disco-extension-backported-2026-09-06).

Single consolidated lookup of every game-side touchpoint (KSA.* types + risk-bearing game-shipped
Brutal.*/RenderCore.* members) across all unscience mods, aggregated from the per-area `scope/`
files. Use it on every KSA update to find which mods a changed game member puts at risk.

**Verification baseline:** KSA **2026.11.25.5949**, compared with **2026.11.16.5901**
(the supplied PREVIOUS tree and prior recorded baseline). Revisions 5902–5948 are logged; 5949 is not.
Current evidence and acceptance: [KSA_5949_UPGRADE](../plans/KSA_5949_UPGRADE.md); [IVA switch follow-up](../plans/IVA_VISIBILITY_SWITCHES.md) removes the unconditional editor render hook.
Prior spans: [KSA_5901_UPGRADE](../plans/KSA_5901_UPGRADE.md), [KSA_5801_UPGRADE](../plans/KSA_5801_UPGRADE.md), [KSA_5707_UPGRADE](../plans/KSA_5707_UPGRADE.md).
Native game acceptance remains pending. Dated historical rows retain their original line citations;
the current summary and owning area updates below supersede their compatibility status.
The [October 25 startup follow-up](../plans/KSA_5638_UPGRADE.md#startup-follow-up-2026-10-25)
records the reported Windows welding failure, managed call-wrapper ordering reproduction, CRLF
shader parser fix and complete startup diagnostics. A native original-build comparison restores
the shared hook and welding when only purr2d2 is disabled. The supplied Purr2D2 source identifies
its vehicle-dispatch timing wrapper; source-linked tests exercise both actual transformations.
Native updated-build coexistence with purr2d2 remains unverified.

---

## How to use on a game update

- **Re-grep each row's Decomp path in the new build.** If a member moved only (line shift), it's fine;
  if it was renamed / removed / re-signatured / moved namespace, every mod in that row's **Used by**
  column is at risk — open the cited area scope file and the **Mod code ref** to assess.
- **Prioritize the string-reflection watchlist (section 4) first.** Those lookups are NOT compile-checked,
  so a game rename breaks them **silently at runtime** (no build error). They are the highest-value checks.
- **Then rebuild the solution (`dotnet build`) to catch typed breaks.** Any row marked *direct API /
  typed* that changed signature surfaces as a compile error; the build is the safety net for everything
  in section 3 that is not string-based.
- **Check the shaders & assets subtable (section 5) by reading the shipped files**, not just the C#:
  several mods edit GLSL by anchor-string and depend on asset ids — a shader refactor breaks them with
  no C# change (humble-arteest Vehicle Paint was rebuilt for 5018 and
  now fails loudly instead of silently if its anchor moves).
- **Re-verify the 🔶 standing invariants.** These are facts about the game that no symbol lookup and
  no compile can check, and each one fails silently:
  - `PerInstanceData.StateBitFlag` bits **13..30** must remain unused by KSA (humble-arteest Vehicle
    Paint) — see `KSA.PartModel` below and [`character-and-materials.md`](character-and-materials.md).
  - ~~**`[StarMapAllModsLoaded]` still fires before `ModLibrary.Bind()`**~~ — retired @5638 with
    parts-now, which reserved shared mesh-buffer headroom between the two (U1–U7). See the parts-now
    stub in [`part-editor-and-robotics.md`](part-editor-and-robotics.md).
- **Watch the Harmony keystones** that fan out to many mods: `Universe.ExecuteNextVehicleSolvers`,
  `GameSettings.OnKeyAll` (HotkeyGuard), the shared `PartTreeRenderData.Compose*` render filter
  (`PartRenderFilter`; replaced the removed `*Module.UpdateRenderData` prefixes @5482), the private
  `PartTreeRenderData.WriteState/WriteDynamicState` paint seams, `PartModelRenderer.UpdateRenderData`, and the `VehicleProvider` enumeration
  chain — one change here breaks several mods at once.

Status legend: **OK** unchanged 4750→5018 · **CHANGED** signature/shape changed · **BROKEN** non-functional
against 5018 (compile or silent runtime) · **ADDITIVE** new in 5018, not yet consumed.

---

## Pebbles — ground clutter backport (@5402)

Owner: `pebbles.lib`, hosted by main's `ISubmod` lifecycle and consolidated Harmony instance.
Full inventories: [ground clutter](ground-clutter.md), [GLB materials](ground-clutter-glb-materials.md).
Compiled and managed-checked; native acceptance of the main integration remains pending.

| Surface | Integration / source in Pebbles | Update dependency |
|---|---|---|
| `Universe.ExecuteNextClothSolvers` | `Runtime/ClutterHooks.cs` prefix | Safe queued apply/restore phase after CPU solvers |
| `GroundClutterRenderer.SerializeSave(List<ClutterEcotypeSaveData>)` (5482) | `Runtime/ClutterHooks.cs` postfix → `ClutterController.Grids.WriteNativeSave` | Native entries are keyed only by CelestialId/EcotypeId; override types at a non-stock spacing (or disabled) are rewritten with remembered stock-grid state, or cleared if that fails |
| `GroundClutterRenderer.RebuildFrameResources`, `Dispose` | postfix / prefix | Retained-original pipelines and renderer recreation |
| `ClutterEcotypeRenderData.RebuildFrameResources` | prefix/finalizer | Exact owned material binding context |
| `ClutterEcotypeRenderData.SortMaterialIds`, `CreateColorRenderer`, `CreateDepthPrePassRenderer`, `CreateDepthNormalPrePassRenderer` (5707), `CreateShadowDepthRenderer` | transpilers (`Runtime/ClutterMaterialBindings.cs`) | Exactly one `GroundClutterRenderer.MaterialBuffer` getter or `GetMaterialIndex` call per method; ksa-upgrade.tests requires this list to equal every binding method in KSA.dll |
| `ShaderReference.CompileVariantWithCustomOptions` | prefix | Private source-color `ClutterSolidFrag` adaptation only |
| Public constructors of `GroundClutterPlacementData`, `ClutterEcotypeRenderData`, `ClutterEcotypePhysicalData`, `ClutterCubeCellGrid`, `GroundClutterGpuResources` (5919), `ClutterViewResources`, `SimpleVkMeshAtlas` | prefixes | Reachable partial-construction ownership capture |
| `CelestialTemplate.GroundClutterReference`, ecotype/object/LOD/material references; renderer `PlanetPlacementData`, `PlanetEcotypeRenderData`, `PlanetPhysicalData` | `Runtime/ClutterCapture.cs`, `ClutterGraph.cs`, `ClutterController.cs` | Private per-body graphs; original arrays retained; five LODs, 51 object slots, 256 candidates/cell, 16 physics scale buckets |
| `PhysicsBubble`, `ConstraintSim`, `GroundClutterStatics`, Bepu shapes and primitive templates | `Runtime/ClutterController.cs`, `ClutterColliders.cs`, `ClutterRetirement.cs` | Solver completion, static invalidation, exclusion preservation and shape retirement; 5482: `ClutterRemoval`/`ClutterExclusionType`, public `GroundClutterPlacementData.SerializeSave/GetExclusionData/ExcludeCell/Add|Remove|DeserializeDisplacedObject`, `ColliderTemplate.VolumeCubicMetres` (overridden by the private hull), `ClutterObjectTemplate.AngularDamping`, `GroundClutterMaterialReference.KeepBackfaceNormals` |
| `TextureLoader.LoadFromMemory/Unload`, `ForceRgba8`, `ITexture.Extent/Data` | `Assets/GlbMaterials.cs` | PNG/JPEG native decoding with bounded RGBA8 copy |
| `SimpleVkTexture`, `BindlessTextures.AddTexture/FreeTexture` | `Assets/GlbTextures.cs`, `GlbMaterials.cs` | Private image upload, mipmaps, original-device lifetime and borrowed consumer ordering |
| `Program.GetRenderer`, allocator/device/graphics, `ShaderModuleUtils.FromString`, ImGui texture registration | `Preview/*.cs` | Independent Vulkan dynamic rendering; 32-byte vertex, 112-byte push constants, 5 combined samplers; see preview inventory |

**String/reflection watchlist additions:**

- `Celestial.<BodyTemplate>k__BackingField`, `Astronomical.bodyTemplate`, `object.MemberwiseClone`.
- `GroundClutterRenderer._renderPassInfo`, `_planetClutterMaxBoundingRadius`;
  `PlanetRenderer._groundClutterRendererCreated`.
- `Universe._vehicleUpdateTask`, `VehicleUpdateTask.SyncWindowBubbles`;
  bubble clutter exclusion/static clearing APIs.
- ~~`GroundClutterPlacementData._exclusionCache`~~ (retired @5482): eight uint exclusion words per cell (`ExclusionData` InlineArray(8)) now go through public placement APIs; no private placement fields.
- `GroundClutterLodReference.BuildMaterialIndirection`; private setters on
  `MeshReference.HostPrimitives` and `PrimitiveMaterialIds`.
- `ModLibrary.AllMeshes`, `AllFiles`, `AllGltfs`, `SerializedCollection<T>.GetList`;
  glTF named mesh/model indexes and CPU-only `MeshReference.Load`.
- `StagingPool._submitted`, `_commandBufferIndex`;
  `ClutterEcotypePhysicalData._compoundShapes`, `_primitiveShapes`.
- `TextureReference.Texture`, `ImageView` protected setters and `BindlessHandle` private setter.
- Direct public/nonpublic resource fields of the six constructor-captured native ownership
  classes: re-audit the [partial retirement rules](ground-clutter.md#reflection-and-binary-dependencies)
  whenever their fields change.

**Shader/asset additions:** `ClutterSolidFrag` / `GroundClutter/Solid.frag` exact terrain-color
modulation marker; native `GroundClutterGpuMaterial` layout and private flags bits 31/30,
`diffuseTextureId`, `globalTextures`, `textureSampler`, `inUv`. Native `SolidDepth.frag` and
`SolidShadow.frag` opacity uses red-channel coverage. Embedded Workshop GLSL and private
vertex/push/descriptor layouts must agree. Registry meshes/textures are selected by exact IDs;
external GLBs use absolute paths plus SHA-256 content identities and are not globally registered.

---

## 5801 native playtest follow-up: despawn / shutdown

| Target / integration | Owner | Current contract |
|---|---|---|
| `Program.Dispose():void` instance prefix | `unscience/GameShutdownPatches.cs` | Priority.First; join workers, drain live device, consume callback once, call idempotent Mod.Unload before native resource destruction; targeted remove |
| `InputEvents.VehicleDestroyBuffer.Get/Add`; `VehicleDestroyData.Vehicle/Recovered` | `doh.lib/Spawning/KittenSpawner.Lifetime.cs:11`; Smite / Smite All | Native kill input before render-list refresh; exact live kitten object and deduplication; Kill/Abandoned, no reason string. Custom despawn/handoff/unload destruction removed |
| `Program.GetRenderer().GraphicsAndCompute.WaitIdle` ownership guard | `GraffitiSubmod.Lifetime.cs`; ResetDecals | Only when pipeline/live/retired images exist; unused/repeated cleanup never touches Vulkan; native-save replay unchanged |
| Default offset / existing DOH save Offset | `SpawnRequest.DefaultOffsetBodyFrame`; DohSubmod persistence | (1, 1, -2) m default; explicit saved values unchanged; pending removals transient, no record version change |

The complete two-kitten log identifies an earlier `SkeletalAnimClip.Sample` exception. The former
DOH handoff ran after `RefreshVehiclesInFrame`, leaving a disposed avatar in the render list; native
input runs before refresh. Post-death pruning releases private War Paint slots while retaining global
presets. Constructor rollback remains isolated; no live custom teardown remains.
[Native kill evidence/checks/acceptance](../plans/DOH_NATIVE_KILL_5801.md).
[Earlier shutdown fix](../plans/DOH_DESPAWN_5801_FOLLOWUP.md).

## 5949 verification summary

| Current surface | Consumers / owner | Status (5901 → 5949) |
|---|---|---|
| `ClutterEcotypeRenderData.ReleaseViewport(int slot)` (5919, was `IViewport`); lazily allocated per-planet resources `AllocatePlanetResources`/`DisposePlanetResources`/`HasPlanetResources` | Pebbles `ClutterResidency` | Compile break fixed (slot resolved behind `HasViewportSlot`, like native); detached originals now free their per-planet VRAM (user decision) |
| `GroundClutterGpuResources` (5919; buffers/maps/pools moved off `ClutterCubeCellGrid`); `GroundClutterTerrainData.CurvatureBuffer` freed by `DisposePlanetResources` only | Pebbles `ClutterRetirement`/`ClutterHooks` | Interrupted builds leaked them; retirement and the constructor tracker now cover the new type and the curvature buffer |
| Planet-mesh BVH/TLAS only for stock snap-to-mesh clutter, sized to its reach (5903: `PlanetMeshLibrary.GenerateInUse`, `CubeMesh.Generate`, `GroundClutterGpuResources` throws without it) | Pebbles collider-less (snap-to-mesh) replacements; disabled ecotypes | Apply threw on Luna/Mars and Earth trees were cut to ≈80 m; **refused with a clear message** before allocation (user decision); disabled types keep stock collision |
| internal `Part.GetReferenceWithChildren(ref uint, PartInstance, bool, EditorSnapshot.PreviousTransforms)` (5939) | Iron Man anchor serializer | Exact 3-type lookup returned null and **rolled back every Iron Man patch**; `FindSerialize` resolves the 4-param overload |
| `UncompressedSave.Load → SaveSystemSwap.RequestLoad(Id, SystemId, ApplyLoaded)`; `SaveSystemSwap.OnFrame → Program.SwapSystem → ApplyLoaded`; `RequestJoin` (5916) | `NativeSaveHooks`, `NativeSavePreflight`, `SceneSaveCoordinator` | `LoadIntoRunning` was refused; queued switches reported "could not read", dropped the sidecar, reset after teardown and deferred deserialization past `OnGameLoaded`. Now (user decision): preflight mirrors `PlanLoad`, transaction stays open across the switch, reset in the `SwapSystem` prefix, immediate continuation, one restore, NotInstalled named; join switches reset first |
| `GasGeneratorRocket` (5925/5936): both cores must have propellant | Blinky feed diagnostics | `RocketFeedCheck` mirrors the rule; logs/README no longer call a starved gas generator harmless |
| `ModLibrary.Get<ChannelGroupReference>("SfxChannel")` (pre-existing `"Sfx"` miss) | BYO Music vessel playback | Fixed (user decision); not a 5949 change |
| `Universe.ClearInvalidSeats` on load (5946) | DOH legacy boarded crew, Wing Walker | No code change; pre-5949 DOH kittens never added to the roster can be unseated on first load (recorded decision); Wing Walker riders unaffected |

Real-DLL `Ksa5949Checks` pin each seam (the 5901 DLL fails them). Shader anchors, paint bits 13–30,
`MaterialData`/`PerInstanceData` layouts and the rest of the §4 watchlist are unchanged; the pre-pass
`MultiRenderTarget` split (5915/5923/5937), set-0 binding 2 (5948) and the `CloudLighting.glsl` move (5940)
reach no mod. Native acceptance remains open. [Evidence](../plans/KSA_5949_UPGRADE.md).

## 5901 verification summary

| Current surface | Consumers / owner | Status (5801 → 5901) |
|---|---|---|
| `EngineController.Rockets : Rocket[]` (was `Cores`); `Rocket.Core`/`Rocket.Cores` | Blinky diagnostics | Compile break fixed; feed/ignition `SubtreeModules.Get<RocketCore>()` unchanged |
| `ClutterEcotypeRenderData.ReleaseViewport` → `GroundClutterRenderer.ResolveViewportSlot`/`HasViewportSlot` (5875, 5 Main/Secondary slots) | Pebbles `ClutterResidency` | Every Apply/replay threw on thumbnail/portrait viewports; release now guarded like native `OnViewportUnregistered` |
| `PartInstance.DropStaleConnectors()` on world (`CelestialSystem.DeserializeSave`) and blueprint (`UncompressedVehicleSave.Load`) load (5866) | Iron Man `IronManStaleConnectorGuard` (new Harmony prefix/postfix) | Owned anchor connection indices were dropped; the validated owned range is now kept |
| `PartTree.RecomputeRocketControls` resets `ThrusterControllerGlobalState` to `Zero`; `EnsureDerived`/`FlushDirtyDerived` (5807) | Iron Man `IronManRcsOrientationPatches.InvalidateCache` | Pending flush overwrote the invalidation; it now runs `EnsureDerived(RocketControls)` first |
| `CrewClock` window `##crewClock` from `Program.OnDrawUiFrame`, anchored by the GameTime gauge (5863) | You Didn't See Anything | Hidden with GameTime under Hide Gauges |
| `AnimatedRenderable`/`BoneAnimRuntime.PlayAnimation/SetAnimation(..., bool loop = true)` (5810) | Kitten Animations, Wing Walker, Free Fallin | Typed calls bind `loop: true`; native harness assertion updated |
| `StaticObjectRenderer.PipelineLayout` 10 → 9 sets (cloud shadows removed) | Sphinx | Binds only sets 2/3; comment/scope corrected |
| Per-zone `Vehicle` control (`ScanControls` → `HabitatZone.FindZone`, 5823); `Control` module | Wing Walker mounts | Native `<Control />` added so an able rider controls the vessel |
| `KittenEva.IsControllable => !_incapacitated` (5804); Auto release (5823) | Iron Man Auto modes | **Decision pending** — see [5901 report](../plans/KSA_5901_UPGRADE.md#decisions-recorded-not-changed) |

Real-DLL `Ksa5901Checks` pin each seam (the 5801 DLL fails them). Shader anchors, paint bits 13–30
vs native highlight bits 0/10/11/12, MaterialData/PerInstanceData layouts and the §4 watchlist are
unchanged. Native acceptance remains open.

## 5801 verification summary

| Current surface | Consumers / owner | Status (5707 → 5801) |
|---|---|---|
| `DataReference<T>.{Ref,Value}` | shared `GameDataReference`, DOH, Pebbles, Rocky/Bloomin | Migrated typed graphs and silent reflective Get dereferences; unresolved links remain null |
| Keyed module/template identity | Iron Man connectors, capsule window filter, Disco, clutter/biomes/colliders | Id/Name/Alias → Key while recipe field names stay compatible |
| Private 11-argument `Part` ctor; `PartInstance.Components`; `GameSaves.UniverseSerializer`/`VehicleSaves.VehicleSerializer` getters | IronManConnectorPatches, IronManAnchorModule, IronManAnchorSerializers | New native XML envelope for existing v1 anchors; legacy Id migration; restore before native index reconnection |
| `PartTreeRenderData.StateBit` native flags 0–12; live paint shader transform | Humble Arteest | Paint relocated from bits 11–31 to 13–30 (6:6:6); persistent float colors unchanged |
| `GroundClutterLodReference.BuildMaterialIndirection(string)`; terrain curvature/fade and `GroundClutterTerrainData` ownership | Pebbles | New argument, resolved lists, additive optional recipe fields, interrupted-build terrain/LUT retirement |
| `ModLibrary.AllExhaustTemplates`, `VolumetricExhaustInstance(template)`, runtime `PhysicalAtmosphere`/`Camera.ComputeAtmosphericPressure` | Pyro | Moved registry, removed wrapper/Get, SI pressure/density migration |
| Main `Program.ColorFormat` R11G11B10; `VertexInput`/`ShaderStages.Dispose` | Thug Life, Graffiti, Pebbles preview | Format already derived from native targets; temporary native pipeline data explicitly disposed |
| Strict sound asset Ref/array XML | legacy BYO Music host | Migrated; same public sound/playlist IDs |

Real-DLL metadata and production managed checks pass. Render correctness, native save/blueprint
migration and native patch installation remain open. Dated historical tables below retain their
original citations; this summary and the current area sections supersede their old status.

## 5707 verification summary

Verified 2026-10-29 against **2026.10.25.5707** (revs 5639–5703, all logged), diffed from 5638. Full
evidence and native acceptance: [KSA_5707_UPGRADE](../plans/KSA_5707_UPGRADE.md). This table supersedes
older row statuses.

| Game surface | Consumers | Change in 5638 → 5707 and resolution |
|---|---|---|
| `RenderCore.SimpleVkTexture.Image/ImageView` → `VkImage/VkImageView` (rev 5652); RenderCore descriptor/image interfaces → `Brutal.VulkanApi.Abstractions` | graffiti, pebbles, thug-life | Compile break; one-line renames. No repo use of the removed `Utils.BindDescriptorSet` or `DescriptorDynamicOffset`. |
| `Part.Connectors` `List` → `Connector[]`; `Connections`/`SubtreeModules` lazy getters (shared empty list) (rev 5643) | iron-man (compile); blinky, its-so-shiny, doh, dont-stifle-me (read-only, clear) | Iron Man grows/removes anchors by array replacement. No mod mutates `Connections`. |
| Every `Part` constructor (save load `Part(PartInstance, Part)`, public 4-arg, template sub-parts, new copy `Part(Part, Part)`) chains to a private 10-arg constructor (`Part.cs:1566`) | iron-man | **Silent break**: the 4-arg patch never saw loads (marker leaked into `Id`, anchors lost, connected anchors threw). Patch moved to the private seam; copy-constructor postfix re-adds anchors for `PartCloner`. Real-KSA.dll probe proves every constructor reaches the seam. |
| `StaticObjectRenderer` skips null pipelines (10 descriptor sets; rev 5640) | sphinx | **Silent break** on low-end GPUs: the color postfix drew with no pipeline bound. Now returns when the pipeline is null. |
| `ClutterEcotypeRenderData.CreateDepthNormalPrePassRenderer` (rev 5677/5678) | pebbles | **Missed caller**: stock material buffer used for owned ids (AO/silhouettes). Added to the dependency-free `ClutterMaterialBindings` list; probe compares it with every binding method in KSA.dll. |
| `GroundClutterMaterialReference.UsesCustomNormals` (`PipelineFlags` 0x200, rev 5689) | pebbles | Dropped flag; optional recipe field inherits stock by `SourceId` (additive payload). |
| Kitten radiation (rev 5669/5688): roster dose/sickness/death by name, `KillLethallyDosedCrew` in `ApplyVehicleSolvers`, `GetJobSimStep` step limit, `UpdatePerFrameData` dose credit | doh (fixed: rostered names refused); the-tick, kitchen-sink, PhysicsFrameHook, torch/dent-wizard/godzilla (documented) | New non-force kill path; existing disposed-vehicle guards cover it; clamp passed through. Live checks. |
| Editor ghost previews via `PartTree.ComposeRenderData`; `PartCloner` symmetry copies (rev 5643) | PartRenderFilter, IvaForceRender, dont-stifle-me, godzilla | Filter/reveal apply to ghosts consistently; copies keep 3-axis scale; godzilla does not scale ghosts (cosmetic). |
| Collider-based spawn bounds; StrutA/B/C colliders (rev 5646) | godzilla, garrys-torch | No code change; live check. |
| Clouds in secondary viewports, per-slot cloud targets (rev 5663) | hot-pursuit, ring rebuild | No code change; ~140 MB VRAM per 2048² feed; live check. |
| Shared astronomicals library (Io, Ganymede, Triton, Pluto; ids unchanged), Pluto `LockedTo` + 113° tilt (5644–5649) | kiwis-marbles, bloomin-onion | Ids resolve; Charon-relative 5638 offsets point differently in world space (cosmetic). |
| Gas tanks with rated pressure (5701/5703) | eternal-flame, blinky | Refill to rated-pressure mass (same as stock); `CanHold` gas rule — Hydrolox presets unaffected. |
| HDR present pass (5645); terrain/clutter depth-normal pre-pass, compute tessellation, erosion (5654–5682) | thug-life, graffiti, sphinx | Scene format unchanged; decals and static grounding need visual checks. StarMap's restart popup may render black with HDR (upstream). |

Unchanged and re-verified: StarMap targets; HotkeyGuard `OnKeyAll`; HiddenUiFrameHook; MenuBarPatch;
PhysicsFrameHook's seven seams; native save types and skip rules; PartRenderFilter/Vehicle Paint/
IvaForceRender bodies and fields; `PerInstanceData` and `MaterialData` layouts; paint bits 11–31; all mesh
shaders; avatar reflection chain and kitten-animation fields; visor IL anchor; doh render bridge; pyro;
free-fallin sets; glass; camera controllers; zippo; ring reflection; G-load/The Tick anchors; dont-stifle-me
targets; eternal-flame refill path; every hard-coded asset id. Static/managed verification only.

## 5638 verification summary

Verified 2026-10-22 against **2026.10.19.5638**, diffed from 5482. Full evidence and native acceptance:
[KSA_5638_UPGRADE](../plans/KSA_5638_UPGRADE.md). This table supersedes older row statuses.

| Game surface | Consumers | Change in 5482 → 5638 and resolution |
|---|---|---|
| Brutal assemblies renamed (rev 5618, open source): `Brutal.Core.Common`→`Brutal.Core`, `Brutal.Core.{Numerics,Strings,Memory,Collections}`→`Brutal.{…}` | every project | Toolchain compile break: `Exists()`-guarded HintPaths silently dropped (CS0246 flood). All csproj references renamed; namespaces unchanged; no assembly-qualified strings in code. StarMap loader needs its 5638 rebuild. |
| `Vehicle.Ctrl2Body` → `Helm2Body`; `FlightComputer.Helm2Asmb/Tnm2Asmb/Ctrl2Asmb`, `ActiveControlFrame` (unlogged) | iron-man | Compile break; retarget sufficient (Tnm/Ctrl derive from helm). New: navball `ThrustDirHelm` postfix for enabled kittens (stock `CopyFrom` never copies `Helm2Asmb`); RCS cache reset writes `default` so the new `IsCtrl2BodyCurrent` gate recomputes. |
| `PhysicsBubble.DetectStructuralFailure(VehicleUpdateState, SimStep)` + kitten-only `DetectKittenImpact` (unlogged) | the-tick, kitchen-sink G-load | Silent reflection miss — both inert. Lookups fixed; Kitchen Sink masks the kitten-impact result for protected kittens; The Tick's postfix covers it. Fixtures now mirror 5638; `KsaAssemblyProbe` checks real KSA.dll metadata. |
| Mesh descriptor sets renumbered (rev 5530): `SET_TEXTURE` 1→5, `SET_MATERIAL` 2→1, CSM 2, lighting 3, global 4 | free-fallin | Silent shader break in the shared skinned vertex shader (material SSBO bound at the CSM UBO slot). Defines now parsed from live `ModelPbr.frag` (cross-checked with ModelNormal/ModelTranslucent); fails closed. spirv-cross proof recorded. |
| Windows CRLF shader text (October 25 startup) | free-fallin | Define regex now consumes the carriage return before the multiline end anchor. LF/CRLF/mixed, unterminated and malformed define checks plus real shader transforms cover the fix. Descriptor indices/anchors and save payload remain unchanged. |
| `Program.PrepareFrame(double,double)` combined Harmony transpilers (October 25 startup) | scene saves, garrys-torch, dent-wizard, godzilla, iron-man | Purr2D2's `PrepareAndDispatchVehicles` wrapper replaces the direct dispatch anchor. Unscience validates first; companion Purr2D2 explicitly orders after its owner. Actual-source tests cover both orders, wrappers and real save hooks; native updated-build coexistence remains pending. |
| `CelestialSystem.DeserializeSave(…, ISet<string>)` skips missing-part/character vehicles (5632/5633); `Universe.DeserializeSave` → `JobSystems.WaitAll()` | native save preflight | Preflight now warns (via `NativeSaveHooks.LoadWarning`) instead of refusing; structural checks KSA still cannot survive remain. Reset join is `WaitAll()`; `PlumeTrailLodBuilder` removed (5505). |
| `OrbitingStar : StellarBody, IOrbiter` (5512/5515) | kiwis-marbles | Star-target welds restore by exact id among offered orbiters (were dropped). Payload unchanged. |
| `Universe.DestroyVehicle` gains `ReleasePortraitCamera`/`HandOffEmitters`; boarding uses it (5486/5607) | doh | Despawn/orphan removal use `DestroyVehicle(kitten, CrewDisposition.Boarded)` (no roster change). |
| `ClutterEcotypeRenderData` per-viewport residency (5629); `ClutterCubeCellGrid` `MappedMemory[][]` | pebbles | Swapped-out arrays release every registered viewport; retirement unmaps nested mapped memory first. 8-viewport buffer sizing noted (VRAM). |
| `RendersInterior()` replaces `Mode == IVA` in `PartTreeRenderData.Compose*`/`PartModel.AddInstance` (crew portraits draw interiors) | PartRenderFilter, IvaForceRender, capsule glass, blinky/shiny | Range/dent alignment holds; IvaForceRender gate aligned with stock; fixtures model `RendersInterior()`. |
| `Camera.GetEffectiveNearbyCelestial()`; secondary viewports render terrain + atmosphere (5530/5534) | hot-pursuit | Mirror kept (same body rule) and now cleared on release (stale value could override another owner). |
| Follow-relative stock cameras (5485/5486/5518); interstellar distances (5499) | camera-controller-override | Cutscene playback reads/writes `Camera.PositionCce` only; since the 2026-11-30 cutscene rework a follow target is required (no absolute fallback). |
| `PlumbedCore` base (5487); `MagneticTrap` tanks (5523) | blinky | Feed anchors only tanks that can hold the pixel engine's mix (`Tank.HoldableSubsetOf`); diagnostics test `PlumbedCore`. |
| KSA.dll built with optimizations (5630) | all Harmony targets | Patch-at-load is protected by MonoMod's inlining disable; **live check** mid-session reapply (small targets: `DrawProgramMenusHook`, `OnKeyAll`, `IsCameraInThisSeat`, `get_Helm2Body`). |
| parts-now | — | **Removed @5638** (user decision). Legacy `parts-now` sidecar records are retained and reported by the coordinator. |

Unchanged and re-verified: StarMap targets; HotkeyGuard `OnKeyAll`; PhysicsFrameHook's seven seams;
`ExecuteNextVehicleSolvers` (profiler call only); avatar/KittenEva reflection chain; `MaterialData`/
`PerInstanceData` layouts and paint bits 11–31; visor IL anchor; humble-arteest paint anchors and seams;
Engine Emissive (LUT moved to bindless `TEMPERATURE_LUT_SAMPLER`); thug-life; graffiti (`SET_TEXTURE 2`
satisfies the new `TextureSet.glsl` `#error`); pyro; zippo; glass; IVA camera unlock; bloomin/rocky rings;
byo-music; skittles; every hard-coded asset id (924 literals diffed against Content). Static/managed
verification only; native acceptance pending.

## 5482 verification summary

Verified 2026-09-25 against **2026.9.22.5482** (revs 5439–5481), diffed from 5438. Full evidence,
approvals and native acceptance: [KSA_5482_UPGRADE](../plans/KSA_5482_UPGRADE.md).

| Game surface | Consumers | Change in 5438 → 5482 and resolution |
|---|---|---|
| `JobSystems.ConcurrentWorkers` → `NearestOrbitAndPerformanceWorker` | saves reset join; `PhysicsFrameHook` | Rename (compile break, root). New once-per-frame `JoinOrbitReaders()` also closes a teleport/orbit-point race for Torch/Dent Wizard. |
| `*Module.UpdateRenderData` removed → cached `PartTreeRenderData` | blinky, its-so-shiny, humble-arteest paint, IvaForceRender | New shared `PartRenderFilter` (Compose* range compaction); paint via private `WriteState/WriteDynamicState` + `EnsureBuilt` invalidation; IVA editor reveal via `Compose` prefix/finalizer. Static `AddInstance` no longer sees raster parts. |
| `StaticMeshRenderable.Draw(ViewHandle)`, `ClearBuckets(IViewport)`, `RenderMainPass(IViewport, CommandBuffer)`, `ChuteRenderable.Draw(ViewHandle, …)` (rev 5474 per-view buckets) | humble-arteest visor (fixed); iron-man, thug-life, free-fallin (compatible) | Per-view bucket capacity is now 1024 instances / 256 draws per (view, pass); overflow throws — live check with mass kitten spawns. |
| `Part.Tree` nullable; ctor no longer builds a tree | doh (real NRE, fixed with `CreateOwnTree`), iron-man, dont-stifle-me | Lazy derived data (`EnsureDerived`, flush before `ExecuteNextVehicleSolvers`); blinky forces resource groups for its feed check. |
| `Vehicle.IsLargeEnoughToRender(Camera)` | godzilla visual scale | Cull moved out of `UpdateRenderData`; transpiler retargeted (old one threw and rolled back all visual-scale patches). |
| `UncompressedSave.Write() : bool`; caught universe read in `Load()`; `SaveDirectory` | native save hooks | Sidecar only on successful write (`WriteFailed` otherwise); unread saves reported as load failures. |
| `DistantSphereMaterialData` / `_material`; atmosphere ring shadows (5470) | bloomin-onion (fixed), rocky-mcrock-face | Distant-sphere ring shadow sync rewritten; ring data now also drives atmosphere shadows (no rebuild needed). |
| Clutter displacement / native clutter save (5447/5459/5473) | pebbles, sphinx | Drain mirrors `SyncGroundClutter`; hull volume + `AngularDamping` + `KeepBackfaceNormals` parity; displaced records carried per grid; `SerializeSave` postfix keeps native saves stock-grid; override grids in new `pebbles.clutter-state` record — see [ground clutter](ground-clutter.md). |
| Input bindings (5449), `OnKeyAll` | HotkeyGuard (all mods), iron-man | Keyboard path intact; user mouse-button bindings bypass the guard (optional hardening, not done). |
| Worker refills (pre-existing) | eternal-flame | Fuel refill moved into the `ExecuteNextVehicleSolvers` prefix; rev 5478 tank flag relights dry engines. |

Unchanged and re-verified: StarMap hooks, PhysicsFrameHook's seven PrepareFrame seams, Kitchen Sink
G-load detector, kitten animation fields, DOH material bridge and `MaterialData`/`PerInstanceData`
layouts (paint bits 11–31 still free), graffiti resolve order, pyro, byo-music, hot-pursuit viewports,
kiwis-marbles weld window, zippo, glass. Static/managed verification only; native acceptance pending.

## 5438 verification summary

| Game surface | Current consumers/status | Change in 5402 → 5438 |
|---|---|---|
| `KeyHash` assembly ownership | ksa-abstractions save preflight/hooks; direct dependent libraries | Explicit compile-only Planet.Render.Core reference; namespace remains KSA. |
| `ResourceManager.ConsumptionOrder : FlowOrder<Tank>` | Blinky feed verification/diagnose | Iterate LevelCount/indexed spans; count actual tanks rather than nonempty distance-level arrays. |
| `VkIndexType.UInt16/UInt32` | Graffiti, Thug Life, Pebbles preview, Sphinx | Shipped Vulkan enum spellings changed; numeric index types are unchanged. |
| `PartModel` / `PartModelDynamic.AddInstance` | Humble Arteest paint/emissive; shared IVA force render | Exact common submission overloads replace ambiguous name-only lookups; dent-aware stock callers are covered. |
| `RenderTarget.ResolveAttachments(CommandBuffer,bool)` | Graffiti | Skip color-only resolve; draw once after the final depth resolve before GridPass. |
| `Parachute.CanopyMaterial`, canopy material IDs | Free Fallin | Old default ID removed; use current authored baseline for custom material, restore each renderable's own original handle. |
| Plume UpdateState/PlumeData/renderer submission | Pyro | Native gas/transient lifecycle and final submitted appearance overrides; old `_shaderData` writes alone would be overwritten. |
| `EngineAVernier` / `EngineATurbine` | Pyro presets and scene data | Merged into EngineAAuxiliary; legacy IDs migrate through central resolution. |
| `Program.PrepareFrame`, HotkeyGuard, native save hooks | Whole suite | Ordered solver seams and hotkey body retained; input polling moved earlier without moving ownership boundary. |
| `PhysicsBubble.DetectStructuralFailure`, `StructuralLoad.GLoadFraction` | Kitchen Sink local G-load protection | Detector and FullPhysicsEndFrame caller are source-identical. No patch or saved-record migration; retired Flexo solver/reflection consumers stay removed. See [reconciliation](../plans/KSA_5438_RECONCILIATION.md). |
| MaterialData, static/dynamic PerInstanceData, paint flag bits | DOH, Humble Arteest, Free Fallin | Layouts unchanged; paint bits 11–31 remain free. New dents use separate buffers. |
| Native clutter/statics/rings/character contracts | Pebbles, Sphinx, ring mods, DOH, kitten animations, Iron Man | Source-compatible; full reflection and shader details in the upgrade report. |

All current string-watchlist entries were checked in both supplied trees, including the supplemental
Iron Man, Godzilla, Pebbles, Sphinx and save-adapter entries. Overloaded AddInstance and Pyro's
semantically ineffective private shader write are the new silent patch/reflection failures.
Retired Controller.Transform and LightModule.Color lookups remain retired. The old blinky graph-field
row is historical: diagnostics now use the typed FlowOrder API. Shader anchors and asset checks
are recorded separately from native visual acceptance.

## 3. Master table — by game type

> "Used by" lists every consuming mod (merged). Members reached through `ksa-abstractions.lib` helpers
> (`VehicleProvider`/`CelestialProvider`/`SimTimeProvider`/`PartHelpers`/`HotkeyGuard`/`IvaForceRender`)
> note the helper. Nested types are rows under their owner's subheader.

### KSA.AnimatedRenderable
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `SetAnimation(IAnimation, float blend=0.2f, bool loop=true)` (loop added @5810) | direct API | `KSA/AnimatedRenderable.cs:128` | kitten-animations, wing-walker | `kitten-animations.lib/KittenAnimationDriver.cs`; `WingWalkerPatches.Appearance.cs` | OK @5901 | forced-clip playback binds `loop: true`; no-op when the clip is already current (`BoneAnimRuntime.SetAnimation:107`), which also keeps the current clip's looping flag |
| `PlayAnimation(IAnimation, float blend=0.2f, bool loop=true)` (loop added @5810) | direct API | `KSA/AnimatedRenderable.cs:133` | kitten-animations, wing-walker | `KittenAnimationDriver.cs`; `WingWalkerPatches.Appearance.cs` | OK @5901 | restart-from-frame-0 for the forced clip; non-looping clips hold their last frame |
| `UpdateAnimation(double dt)` | **Harmony prefix** `(AnimatedRenderable __instance, ref double dt)` | `KSA/AnimatedRenderable.cs:123` | kitten-animations | `KittenAnimationPatches.cs` | OK | ⚠️ hot path — reference-keyed driver registry covers all held kittens independently of control/selection; the only point in the frame where an animation override survives `KittenRenderable.UpdateRenderData`. Also scales `dt` for the playback-rate control |
| `FreezeAnimation : bool` | direct API | `KSA/AnimatedRenderable.cs:53` | kitten-animations | `KittenAnimationDriver.cs` | OK | freeze/pause the forced clip; released back to the game on override off |
| `AnimProcessors : List<IAnimProcessor>` | direct API | `KSA/AnimatedRenderable.cs:47` | kitten-animations | `KittenExpressionController.cs` | OK | mod **appends** its own `CatExpressionAnim` here (and removes it on unbind) |
| `MaterialIndices : protected int[]` | reflection-field | `KSA/AnimatedRenderable.cs:34` | doh, free-fallin | `doh.lib/Spawning/KittenSpawner.Materials.cs:39-59,186-199`; `free-fallin.lib/FreeFallinPatches.cs` | OK @5402 | in-place handle swap; free-fallin writes canopy material slot zero immediately before each chute draw and restores observed renderables on disable/unload |

### KSA.AssetManager<T>
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `AssetMap : protected ConcurrentDictionary<AssetName,T>` | reflection-field (hierarchy) | `KSA/AssetManager.cs:11` | war-paint | `war-paint.lib/Materials/MaterialSystemAccessor.cs:68`; `war-paint.lib/Materials/MaterialSystemAccessor.cs` | OK | walks base types; doh also removes its own `doh_*` entries on release (`MaterialSystemAccessor.Pool.cs:98`) and counts distinct live handles for the free-slot estimate |
| `GetOrLoad(AssetName) : T` | reflection-method | `KSA/AssetManager.cs:49` | doh | `MaterialSystemAccessor.cs:82,168` | OK | returns `GpuObjectAssetRef` |

### KSA.Asteroid / KSA.Comet
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|

### KSA.Astronomical
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Id : virtual string { get; protected set; }` (via `IObjectId`) | direct API | `KSA/Astronomical.cs:85` | VehicleProvider (→ most mods), eternal-flame, garrys-torch, i-feel-seen, kitchen-sink, kitten-animations | `ksa-abstractions.lib/VehicleProvider.cs:22`; `kitten-animations.lib/KittenAvatarAccessor.cs`; `Ui/TargetSection.cs`; `eternal-flame.lib/EternalFlameLib.cs:74` | OK | `Vehicle.Id` resolves here (not declared on `Vehicle`); kitten-animations keys every target and saved hold by this exact current-system id; shared lookup rejects ambiguity |

### KSA.AtmosphereReference / KSA.PhysicalAtmosphereReference
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `PhysicalAtmosphereReference.GetAtmosphericPressure(Camera) : static double` | direct API | `KSA/PhysicalAtmosphereReference.cs:50` | pyro | `pyro.lib/PlumePhysics.cs:113` | OK @5348 | returns **atm**; pyro converts to Pa for `PlumeData` |

### KSA.Battery
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Battery` (type, `Get<Battery>()`) | direct API | `KSA/Battery.cs:7` | its-so-shiny | `its-so-shiny.lib/ShinyGridBuilder.cs:205,211` | OK | battery anchors for power partitioning |
| `Refill(ref BatteryState state) : void` | direct API | `KSA/Battery.cs:59` | eternal-flame | `eternal-flame.lib/EternalFlameLib.cs:137` | OK | insulates mod from rev-4681 electrical refactor (body unchanged) |
| `MaximumCapacity : required Joules` | direct API (indirect) | `KSA/Battery.cs:21` | eternal-flame | via `Refill` | OK | read only inside `Refill`; mod never names `Joules` |

### KSA.Camera
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `_fovRadians : private float` | reflection-field (PRIVATE) | `KSA/Camera.cs:53` | glass | `glass.lib/GlassPatches.cs` | OK @5402 | **single highest-risk glass check — string private field; rename = silent FOV break.** Injection is now gated to `ViewportRegistry.IsMainCamera`, preserving independent secondary-camera FOV. |
| `ChangeFieldOfView(float change) : void` | Harmony pre + reflection-method (string) | `KSA/Camera.cs:450` | glass | `GlassPatches.cs:25,50` | OK @5402 | prefix returns false only for main-camera instances while override is active |
| `UpdateProjection() : void` | Harmony pre + reflection-method (string) | `KSA/Camera.cs:466` | glass | `GlassPatches.cs` | OK @5402 | injects `_fovRadians` for main Base/Map cameras only, then original rebuilds projection |
| `GetPositionEgo(IPosition) : double3` | direct API | `KSA/Camera.cs:164` | pyro, graffiti, hot-pursuit | `pyro.lib/PlumeEmitter.cs`; `graffiti.lib/DecalPicker.cs`, `DecalAnchors.cs`; `hot-pursuit.lib/HotPursuitPicker.cs` | OK @5402 | emitter/decal/picker positions are camera-ego |
| `NearbyCelestial : Celestial? { get; set; }` | direct API | `KSA/Camera.cs:71` | graffiti, hot-pursuit | `graffiti.lib/DecalPicker.cs`; `hot-pursuit.lib/HotPursuitCelestialState.cs` | OK @5402 | KSA's `OnFrameCelestials` only populates the main/frame camera; Hot Pursuit synchronizes this state for each mounted secondary camera so the local body is excluded from distant-sphere rendering. |
| `DistanceToNearbyCelestialKm` / `DistanceToNearbyCelestialSurfaceMeanKm` / `CurrentAltitudeKm` / `NearbyCelestialTerrainHeight` (public fields) | direct API (write) | `KSA/Camera.cs:31-37` | hot-pursuit | `hot-pursuit.lib/HotPursuitCelestialState.cs` | OK @5402 | mirrors the values assigned by KSA's main-camera `OnFrameCelestials`, including terrain-relative altitude, for secondary atmosphere/celestial consumers. |
| `GetFieldOfView() : float` (RADIANS) | direct API | `KSA/Camera.cs:785` | glass | `glass.lib/FovController.cs:42` | OK @5402 | getter returns radians; setter takes degrees (asymmetry) |
| `SetFieldOfView(float fovDegrees) : void` | direct API | `KSA/Camera.cs:412` | glass, hot-pursuit | `glass.lib/FovController.cs`; `hot-pursuit.lib/HotPursuitSubmod.cs`, `HotPursuitPose.cs` | OK @5402 | setter takes degrees; Hot Pursuit clamps UI to KSA's 15–120 range |
| `GetPositionEgo(IPosition) : double3` | direct API | `KSA/Camera.cs:213` | i-feel-seen | `i-feel-seen.lib/IFeelSeenPatches.cs:57` | OK | |
| `Following : IFollowable? { get; }` · `SetFollow(IFollowable,bool,bool,bool)` | direct API | `KSA/Camera.cs:82,597` | camera-controller-override, hot-pursuit | `camera-controller-override.lib/Game/CameraRig.cs`, `CutscenePlayer.cs`, `Game/LiveCamera.cs`; `hot-pursuit.lib/HotPursuitSubmod.cs`, `HotPursuitPose.cs` | OK @5949 | Hot Pursuit must pass `changeControl:false`; otherwise camera setup changes `Program.ControlledVehicle`. |
| `LookAtRotation(double3 fwdEcl, double3 upEcl) : doubleQuat` (static) | direct API | `KSA/Camera.cs:198` | camera-controller-override, hot-pursuit | `camera-controller-override.lib/Game/CameraRig.cs`; `hot-pursuit.lib/HotPursuitPose.cs` | OK @5949 | Hot Pursuit writes the result to `WorldRotation`. |
| `PositionEcl` / `WorldRotation` overrides · `EgoToEcl(double3)` | direct API (write/read) | `KSA/Camera.cs:110,134,145` | hot-pursuit | `hot-pursuit.lib/HotPursuitPose.cs` | OK @5402 | Same-frame mounted pose. `Camera.OnFrame` subsequently terrain-clamps to 0.5 m AGL and bakes view/frustum state. |
| `MVP.viewProjection` | direct (render) | `KSA/Camera.cs` (used `Program.cs:2394`) | thug-life | `thug-life.lib/ThugLifeQuadRenderer.cs:256` | OK | per-frame quad MVP, from the **rendered** viewport's camera |
| `GetFieldOfView() : float` (RADIANS) · `NearPlane : float => 0.1f` | direct API (indirect) | `KSA/Camera.cs:765,65` (the row above cites `:702` from the 4750 baseline; `GetFieldOfView` is at **:765** in 5018) | glass | `glass.lib/FovController.cs:42` | OK | glass reads the main camera's FOV (the parts-now `ThumbnailCreator.MoveRootPart` path was retired @5638) |

### KSA.CameraMode
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `CameraMode.IVA` (enum) | Retired helper read | `KSA/CameraMode.cs:14` | — (was IvaForceRender) | Removed | RETIRED @5801 | Helper no longer checks camera mode; stock interior visibility is preserved. |

### KSA.CatExpressionAnim
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `CatExpressionAnim : CatPostAnim` (type) | direct API — **constructed by the mod** | `KSA/CatExpressionAnim.cs:8` | kitten-animations | `KittenExpressionController.cs` | OK | file byte-identical 4680↔5348. Mod builds its own instance and appends it to `AnimProcessors` |
| `CatPostAnim.CharacterAvatar` (`required` field) / `Priority : float` | direct API | `KSA/CatPostAnim.cs:10,12` | kitten-animations | `KittenExpressionController.cs` | OK | `required` — must be set in the object initialiser or it is a compile break |
| `ExpressionAnim : AnimationAssetRef?` | direct API | `KSA/CatExpressionAnim.cs:14` | kitten-animations | `KittenExpressionController.cs` | OK | |
| `ExpressionWeight : float` | direct API | `KSA/CatExpressionAnim.cs:12` | kitten-animations | `KittenExpressionController.cs`; `KittenAnimationDriver.cs` | OK | mod's own processor: eased per frame. Game's **reactive** processor: only *capped* — `KittenRenderable.UpdateRenderData` damps it from acceleration every frame |
| `_expressionPose : TransformTRS[]? (private)` | reflection-field (cached FieldInfo) | `KSA/CatExpressionAnim.cs:16` | kitten-animations | `KittenExpressionController.cs` | OK | set null to bust the sampled-pose cache when `ExpressionAnim` changes |

### KSA.CatFurRenderable
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `MaterialIndices : protected int[]` | reflection-field | `KSA/CatFurRenderable.cs:22` | doh | `KittenSpawner.Materials.cs:39-59,186-199` | OK | fur material handle swap |

### KSA.ChuteRenderable
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 5402 | Notes |
|---|---|---|---|---|---|---|
| `Draw(ViewHandle view, float3[], float[]?, floatQuat[]?, ref readonly double4x4, float diameterM, double dt)` | **Harmony prefix** | NEW `KSA/ChuteRenderable.cs:34` | free-fallin | `free-fallin.lib/FreeFallinPatches.cs` | CHANGED @5482 (compatible) | substitutes the nested animated renderable's material handle before its draw; single overload |
| `_renderable : private readonly AnimatedRenderable` | reflection-field (string) | `KSA/ChuteRenderable.cs:13` | free-fallin | `FreeFallinPatches.cs` | OK (new @5402) | load-bearing private field; exact-name reflection watchlist entry |
| ctor binds `ParachuteCanopyGlb` + material slot 0 `ParachuteCanopy_Material` and two-sided skinned techniques | behavior + asset invariant | `KSA/ChuteRenderable.cs:17-29` | free-fallin | `CanopyMaterialController.cs`; `FreeFallinPatches.cs` | OK (new @5402) | slot zero and two-sided main/prepass/shadow sharing are required for one material swap to cover the complete canopy |

### KSA.Celestial
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Celestial : Astronomical, IOrbiter,…` (type) | direct API | `KSA/Celestial.cs:19` | CelestialProvider (→ kiwis-marbles) | `ksa-abstractions.lib/CelestialProvider.cs:12` | OK | `OfType<Celestial>()` |
| `SetOrbit(Orbit newOrbit)` | direct API | `KSA/Celestial.cs:153` | kiwis-marbles | `kiwis-marbles…/CelestialWeldEngine.cs` (`ApplyOrbit`) | OK | bare `Orbit = newOrbit`; no `Children` re-parent (engine does it) |
| `Parent : IParentBody` (`=> Orbit.Parent`) | direct API | `KSA/Celestial.cs:73` | kiwis-marbles | `CelestialWeldEngine.cs` (`ApplyOrbit`) | OK | old-parent lookup before swap |
| `IParentBody.UpdatePerFrameDataTree() : void` (default interface method) | direct API | `KSA/IParentBody.cs:110` | kiwis-marbles | `CelestialWeldEngine.cs` (`ApplyOrbit`) | OK | subtree refresh after SetOrbit (replaced bare `UpdatePerFrameData()`) |
| `IParentBody.Children : List<IOrbiter>` | direct API | `KSA/IParentBody.cs:27` | kiwis-marbles | `CelestialWeldEngine.cs` (`Reparent`) | OK | Remove/Add across parents on cross-parent weld |
| `OrbitColor : byte4 { get; protected set; }` (via IOrbiter) | direct API | `KSA/Celestial.cs:63`; `KSA/IOrbiter.cs:24` | kiwis-marbles | `CelestialWeldEngine.cs:36` | OK | orbit line color |
| `Orbit : Orbit { get; set; }` | direct API | `KSA/Celestial.cs:57` | kiwis-marbles | `KiwisMarblesSubmod.cs:422` | OK | saved for restore |
| `MeanRadius : double` (override) | direct API | `KSA/Celestial.cs:77` | kiwis-marbles, graffiti | `KiwisMarblesSubmod.cs:146,321,334`; `graffiti.lib/DecalPicker.cs`, `DecalAnchors.cs` | OK | surface placement / terrain radius |
| `{GetCce2Ccf, GetCcf2Cce, GetCci2Cce} : doubleQuat` · `GetTerrainHeightFromDirCcf(double3, bool accurate) : double` · `GetDirCcfFromLatLon(double, double) : double3` · `static {GetLatitudeFromCcf, GetLongitudeFromCcf}(double3) : double` | direct API | `KSA/Celestial.cs:540,534,522,792,670,708,743` | graffiti | `graffiti.lib/DecalPicker.cs`, `DecalAnchors.cs` | OK @5348 | CPU terrain march + geodetic decal anchors. Height is metres above `MeanRadius` (0 with no heightmap); lat/lon statics return DEGREES. ⚠ **`accurate: true` is load-bearing**: since the 5319–5325 terrain precision rework, only accurate mode evaluates the procedural terrain modifiers (`Celestial.cs:877-880`) the rendered surface includes — an inaccurate radius parks the decal metres off the visible terrain. See `scope/decals.md` #10 |

### KSA.CelestialSystem
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `All : LookupCollection<Astronomical>` | direct API | `KSA/CelestialSystem.cs:57` | VehicleProvider/CelestialProvider (→ ~all feature mods) | `VehicleProvider.cs:15`; `CelestialProvider.cs:11-12` | OK | shared enumerator root |
| `Deregister(Astronomical)` | direct API | CURRENT `KSA/CelestialSystem.cs` | doh | `KittenSpawner.Construction.cs:28` | OK @5801 | Failed-constructor fallback only; no live-kitten despawn |
| `JobSystems.VehicleSolver.Wait()` | direct API | `KSA/JobSystems.cs`; `Brutal.Concurrency.Jobs/JobScheduler.cs` | doh | `KittenSpawner.Construction.cs:35` | OK @5801 | Construction/rollback shapes-registry guard only; native input owns live kill timing |
| `All.TryGet(string, out Astronomical)` (LookupCollection) | direct API | `KSA/CelestialSystem.cs`; `KSA/LookupCollection.cs` | doh | `KittenSpawner.Naming.cs`; `KittenSpawner.Construction.cs:14` | OK @5801 | Native naming collisions and failed-constructor lookup; live kill targets retain the exact registered object |
| `LookupCollection.Deregister` swap-remove (last element moves into the freed slot) | behavior | `KSA/LookupCollection.cs:148-161` | doh | `DohSubmod.cs:30,234` | OK | Why doh holds its spawn target as a `Vehicle` object: the list-index selection moved onto another vehicle (often a spawned kitten) whenever a vehicle or debris was removed. Any mod that stores indices into `VehicleProvider.GetAllVehicles()` has the same hazard. |
| `Get(string) : Astronomical?` | direct API | `KSA/CelestialSystem.cs` | graffiti | `graffiti.lib/GraffitiSubmod.cs` (`ResolveAnchor`) | OK @5348 | per-frame decal anchor re-resolution by vehicle/body id; null (dormant decal) on despawn |

### KSA.CharacterAvatar (+ nested CharacterCore)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Core : CharacterCore` (public **struct** field) | direct API (garrys-torch), reflection-field (others) | `KSA/CharacterAvatar.cs:209` | garrys-torch, doh, kitten-animations | `garrys-torch.lib/WeldScaleSnapshot.cs`; `KittenSpawner.Materials.cs:39-59`; `KittenAnimationsSubmod.cs` | OK | garrys captures and writes Core.Scale through typed CharacterAvatar access; other callers retain reflection |
| `CharacterCore.Scale : float = 0.01f` (field) | direct typed API | `KSA/CharacterAvatar.cs:33` | garrys-torch | `WeldScaleSnapshot.cs` | OK | captured avatar scalar times weld X, restored exactly on unweld; Y/Z are supplied by the `ModelToBodyMatrix` postfix below |
| `Core.CharacterModel : AnimatedRenderable` | direct API | `KSA/CharacterAvatar.cs:32` | doh, kitten-animations | `KittenSpawner.Materials.cs:39-59`; `KittenAnimationsSubmod.cs` | OK | `.MaterialIndices` (doh); kitten uses this reference as the driver-registry key for all held targets |
| `Personality : CharacterPersonality` (field + enum) | direct API | `KSA/CharacterAvatar.cs:21-28,219` | kitten-animations | `Ui/PlaybackSection.cs`, `Ui/StrengthSection.cs` | OK | display only; decides whether a personality processor exists at all (Neutral = none) |
| `Core.Fur.CatFurRenderable` / `Core.Attachments.{Helmet,Mmu}` (field path) | reflection-field path | `KSA/CharacterAvatar.cs` | doh | `KittenSpawner.Materials.cs:39-59,186-199` | OK | helmet/visor/mmu mesh `MaterialIndices` |
| `Expressions.{Angry,Awe,Happy,Sad,Scared} : List<AnimationAssetRef>?` | direct API | `KSA/CharacterAvatar.cs:192-200` | kitten-animations | `KittenExpressionController.cs` | OK | per-variant selection or random pick |
| `Animations.MmuAnimations.{MmuIdleDefaultAnim, MmuIdleActionsAnim, MmuMove L/R/Fwd/Back/Up/Down LoopAnim, MmuArmRetractAnim}` | direct API | `KSA/CharacterAvatar.cs:158-177` | kitten-animations | `KittenAnimationCatalog.cs` | OK | idle-actions list + arm-retract added 5348 pass |
| `Animations.{BlinkAnim, HelmetMaskAnim} : AnimationAssetRef?` | direct API | `KSA/CharacterAvatar.cs:149,151` | kitten-animations | `KittenAnimationCatalog.cs` | OK | overlay pose sources |
| `Animations.WalkingAnimations.{RunningAnim, WalkingAnim}` | **superseded — no longer used** | `KSA/CharacterAvatar.cs:179-184` | — | — | n/a | ⚠️ `InitalizeFromCharacterRef` only assigns `WalkingAnim` and **never assigns `RunningAnim`**. Ground walk/run now come from `CharacterGroundAnimations` via `KittenRenderable` |

### KSA.CharacterReference / KSA.CharacterTexturesReference
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `CharacterReference.CharacterTextures : DataReference<CharacterTexturesReference>` | direct API | `KSA/CharacterReference.cs:32` | doh | `war-paint.lib/Materials/MaterialFactory.cs:384,392` | Migrated @5801 | Follow Value via GameDataReference.Resolve; no reflective Get remains |
| `CharacterTexturesReference.{CharacterBodyMaterial, CharacterHeadMaterial, CharacterEyeMaterial} : DataReference<PbrMaterialReference>` | reflection-field | `KSA/CharacterTexturesReference.cs:9,12,15` | doh | `MaterialFactory.cs:408-410` | Migrated @5801 | Follow Value via GameDataReference.Resolve; no reflective Get remains |

### KSA.CharacterRenderSystem / KSA.CharacterRenderResources
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Program.CharacterRenderSystem` → `_resources : CharacterRenderResources` → `.FurTexture/.CatFurMaskTexture` (`.BindlessHandle`), `.FurSampler` (`.BindlessIndex`) | reflection-field | `KSA/CharacterRenderSystem.cs:7`; `KSA/CharacterRenderResources.cs:24-30` | doh | `MaterialFactory.cs:495-528` | OK | fur `ExtraData` handles; file diff is internal shader wiring only (rev 4745) |

### KSA.ColorRgbReference
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `R / G / B : float` | reflection-field (string) | `KSA/ColorRgbReference.cs:10,13,16` | zippo | `LightController.cs:61-63,82-86` | OK | color read/write |
| `OnDataLoad(Mod) : void` | reflection-method (string) | `KSA/ColorRgbReference.cs:35` | zippo | `LightController.cs:82-86` | OK | 1-arg (`new object?[]{null}`); recomputes `Value` |

### KSA.Connection (nested in Part)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Connection.Connect(IConnector, IConnector)` | direct API | `KSA/Part.cs:285` | blinky, its-so-shiny | `blinky.lib/LcdGridBuilder.cs:352`; `its-so-shiny.lib/ShinyGridBuilder.cs:221` | OK | takes `IConnector` (Part implements), not `(Part,Part)` |
| `Connection.Disconnect()` | direct API | `KSA/Part.cs:301` | blinky, its-so-shiny | `LcdGridBuilder.cs:216`; `ShinyGridBuilder.cs:131` | OK | |
| `Connection.OtherPart(Part)` | direct API | `KSA/Part.cs:264` | blinky (debug) | `BlinkySubmod.cs:645` | OK | |

### KSA.Controller (+ OrbitController / FlyController)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `OrbitController.OnFrame(Viewport, double inDeltaTime) : override void` | Harmony pre + reflection-method (string "OnFrame") | `KSA/OrbitController.cs:375` | camera-controller-override | `camera-controller-override.lib/CameraControllerOverridePatches.cs:25,29` | OK | bound to `KSA.OrbitController` via `using KSA;` (NOT RenderCore family) |
| `FlyController.OnFrame(Viewport, double inDeltaTime) : override void` | Harmony pre + reflection-method (string) | `KSA/FlyController.cs:417` | camera-controller-override | `CameraControllerOverridePatches.cs:26,31` | OK | |
| `Controller` (base, `__instance`) | direct API | `KSA/Controller.cs:8` | camera-controller-override | `CameraControllerOverridePatches.cs:42` | OK | |
| `OrbitController.GetFrame2Ecl(IFollowable, CameraReferenceFrame) : doubleQuat` (**private**) | reflection-method (string) | `KSA/OrbitController.cs:229` | camera-controller-override (also iron-man) | `camera-controller-override.lib/Game/OrbitHandback.cs` | OK @5949 | "Leave camera at end" hand-back; pinned by `ksa-upgrade.tests/CameraCutsceneChecks.cs` |
| `OrbitController._prevViewAzimuth/_prevViewElevation/_prevViewDistancePower/_azimuthVel/_elevationVel/_distancePowerVel : double` (**private**) | reflection-field (string, write) | `KSA/OrbitController.cs:76-86` | camera-controller-override | `Game/OrbitHandback.cs` | OK @5949 | spring targets/velocities re-seeded with public `Azimuth/Elevation/DistancePower` + `OrbitView` so the orbit camera continues from the cutscene end pose; rename = silent snap-back (status message), pinned by `CameraCutsceneChecks` |
| `ViewportRegistry.IsMainCamera(Camera) : bool` (static) | direct API | `KSA/ViewportRegistry.cs:101` | camera-controller-override | `CameraControllerOverridePatches.cs`, `CutscenePlayer.cs` | OK @5949 | playback/capture limited to the main view |
| `Vehicle.GetHelm2Cce()`, `Vehicle.GetEnu2Cce()`, `IOrientation.GetBodyFixed2Ecl()` | direct API | `KSA/Vehicle.cs:4330,4368`, `KSA/IOrientation.cs` | camera-controller-override | `Game/TargetFrame.cs` | OK @5949 | cutscene reference frames mirror KSA Chase/Surface (`OrbitController.GetFrame2Ecl`) |
| `Controller.Camera : Camera` (field) | direct API (read chain) | `KSA/Controller.cs:12` | camera-controller-override | `CameraControllerOverridePatches.OnFramePrefix` | OK | the real camera field (NOT `Transform`) |
| ~~field `Transform` (`___Transform` injector)~~ | Harmony field-injection (by name) | `KSA/Controller.cs` (NO such field) | camera-controller-override | `CameraControllerOverridePatches.cs:42,48` | **RETIRED** (prefix reads `__instance.Camera`, `CameraControllerOverridePatches.cs:54`) | no `Transform` field on KSA controllers in 4680 OR 4750 → `Apply` throws (swallowed) → animation prefix never attaches. Pre-existing, not a 4750 regression. Fix: inject `Camera ___Camera` |

### KSA.Cursor
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `GetEgoRay(IViewport) : static Ray` (= `viewport.GetCamera().ScreenToEgoRay(GetPosition(viewport))`) · `GetPosition(IViewport) : float2` · `DesktopPosition : float2` | direct API | `KSA/Cursor.cs:27,22,11` | graffiti, hot-pursuit | `graffiti.lib/DecalPicker.cs`; `hot-pursuit.lib/HotPursuitPicker.cs` | **CHANGED @5402** (fixed) | **replaced `InputRay`/`UpdateInputRay`/`ScreenPosition` @5402** — both pass `Program.MainViewport` and get the same-frame camera/cursor ray. |

### KSA.DistanceReference
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `PartTemplate.Diameter : DistanceReference` (rev 4721) | direct API | `KSA/PartTemplate.cs:76-77` | not written) | — | ADDITIVE | mod never writes `<Diameter>`; mod-built parts miss size-filtered lists |

### KSA.EVADoor
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `CreateKittenEva(Vehicle)` (pattern mirrored, not called) | direct API (pattern) | `KSA/EVADoor.cs:84` | doh | `doh.lib/Spawning/KittenSpawner.cs:11-20` | OK | doh replicates this spawn shape |

### KSA.EditorTag
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|

### KSA.EngineController
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `SetIsActive(Vehicle?, bool)` | direct API | `KSA/EngineController.cs:46` | blinky | `blinky.lib/BlinkyGridManager.cs:224,252,266` | OK | pixel on/off (called with `null` vehicle) |
| `IsActive : bool { get; }` | direct API | `KSA/EngineController.cs:24` | blinky | `blinky.lib/NonLcdEngineCache.cs:36` | OK | |
| `MinimumThrottle : float (settable)` | direct API | `KSA/EngineController.cs` | blinky | `LcdGridBuilder.cs:472` | OK | |
| `Rockets : Rocket[]` (replaced `Cores : RocketCore[]` @5889) → `Rocket.Cores : ReadOnlySpan<RocketCore>` | direct API (debug) | `KSA/EngineController.cs:36`; `KSA/Rocket.cs:11,21` | blinky | `BlinkySubmod.cs` (`ControllerCores`) | Migrated @5901 | diagnose button only |

### KSA.FlightComputer (+ nested VehicleConfigInfo)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Vehicle.FlightComputer : FlightComputer { get; private set; }` | direct API | `KSA/Vehicle.cs:415` | blinky (debug) | `BlinkySubmod.cs:612-618` | OK | |

### KSA.FloatReference
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Value : float` | reflection-field (string) | `KSA/FloatReference.cs:9` | zippo | `zippo.lib/LightController.cs:50,71` | OK | light `Intensity.Value` read/write — works |

### KSA.FlowRule
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `FlowRule` (enum) + `ResourceManager.FlowRule` | direct API (debug) | `KSA/FlowRule.cs` | blinky | `BlinkySubmod.cs:612-618` | OK | diagnose button only |

### KSA.GameSettings
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `OnKeyAll(GlfwKeyEvent) : static bool` | Harmony pre (HotkeyGuard) + reflection-method (`nameof`) | `KSA/GameSettings.cs:3407` (5482) | **ALL top-level mods via HotkeyGuard** | `ksa-abstractions.lib/HotkeyGuard.cs:21,23` | OK | suite-wide chokepoint; prefix `ref bool __result` swallows key while typing 5482: all keyboard input still passes through it (`Program.OnKey` → private `DispatchKeyEvent`); new user mouse-button bindings (rev 5449) dispatch via `Program.OnMouseButton` → `DispatchKeyEvent` and bypass it (only user-bound mouse buttons; all 101 default bindings are keys). |

### KSA.GaugeCanvas
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|

### KSA.GenericGizmo
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `GenericGizmo(MeshReference, IGizmoRenderData, int)` ctor; `.GetSegmentDataByViewport(IViewport) : PerSegmentData[]` (keyed by `ViewportId` @5402); `Static.GenericGizmoRenderData`; `PerSegmentData{Active,PositionEgo,Body2Cce,Scale,Color}` | render-pass | `KSA/GenericGizmo.cs:208,277,15,170` | dont-stifle-me | `dont-stifle-me.lib/PerAxisScaleDrag.cs:43` | OK @5402 (`Viewport`→`IViewport`) | per-axis scale-gizmo drag (reads `VehicleEditor.ScaleGizmo` segment data). Was flexo's editor gizmos until flexo was removed @5348 |

### KSA.GlobalShaderBindings
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `DescriptorSetLayout : static` · `DescriptorSet(int viewportIndex) : static VkDescriptorSet` | direct API (render) | `KSA/GlobalShaderBindings.cs:47,51` | graffiti | `graffiti.lib/DecalRenderer.cs` | Migrated @5541 | set 0 selects the viewport/current-frame uniform buffers with zero dynamic offsets. Removed DynamicOffset/shared DescriptorSet property. Set order (0 global / 1 depth / 2 bindless) is baked into GLSL. |

### KSA.GltfPbrSystem
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `SuperMeshRenderSystem.GltfSystem`; `GltfPbrSystem.BlankMaterialTexture.BindlessHandle` | reflection-field | `KSA/GltfPbrSystem.cs:31` | doh | `MaterialFactory.cs:537-579,594-595` | OK | default-texture fallback |

### KSA.GpuObjectAssetRef
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `.Handle : int` | reflection-field | `KSA/GpuObjectAssetRef.cs` | doh | `MaterialSystemAccessor.cs:171,200,266`; `MaterialSystemAccessor.Pool.cs:64,101` | OK | map name→buffer index; typed read also counts used pool slots |
| `LoadedAssetRef.Dispose()` → `Destroy()`; `IsValid` | direct API | `KSA/LoadedAssetRef.cs:21-26`; `KSA/GpuObjectAssetRef.cs:18-22` | doh | `MaterialSystemAccessor.Pool.cs:64,102` | ADDED @5482 | release after unmapping the name from `AssetMap`; only doh-owned `doh_NNNN_*` assets |

### KSA.GpuObjectSystem<T>
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `BigBufferAllocator : FreeListIndexPool` (protected readonly) → `FreeListIndexPool.Capacity` | reflection-field (hierarchy) + reflected property | `KSA/GpuObjectSystem.cs:14,24`; `Brutal.Collections/FreeListIndexPool.cs:17` | doh | `MaterialSystemAccessor.cs:85`; `MaterialSystemAccessor.Pool.cs:34-47` | ADDED @5482 | Material pool size (512, `Program.cs:999`, `allowResize: false`); falls back to 512 if missing. A full pool makes `SendToBuffer` (`:57-64`) throw, including the native fur material in every `KittenEva` ctor. doh keeps 64 slots free and preflights tinted spawns. |
| `Free(int)` (via `GpuObjectAssetRef.Destroy`) | direct API (indirect) | `KSA/GpuObjectSystem.cs:77-81` | doh | `MaterialSystemAccessor.Pool.cs:102` | ADDED @5482 | reached by disposing doh's own `GpuObjectAssetRef`; frees clone slots on despawn/prune/unload/stale restore |
| `BigBuffer : BufferEx` (public get/protected set) | reflection-field | `KSA/GpuObjectSystem.cs:18` | war-paint | `MaterialSystemAccessor.cs:72`; `war-paint.lib/Materials/MaterialSystemAccessor.cs` | OK | GPU material buffer |
| `DeviceCtx : IVulkanContext` (protected) | reflection-field (hierarchy) | `KSA/GpuObjectSystem.cs:16` | war-paint | `MaterialSystemAccessor.cs:76`; `war-paint.lib/Materials/MaterialSystemAccessor.cs` | OK | |
| `CreateObject(AssetName, T) : bool` | reflection-method (doh) / direct API (free-fallin) | `KSA/GpuObjectSystem.cs:45` | doh, free-fallin | `MaterialSystemAccessor.cs:79,138`; `free-fallin.lib/CanopyMaterialController.cs` | OK @5402 | allocates immutable runtime materials; free-fallin creates one per Apply |

### KSA.GpuTextureSystem
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `GetOrLoad`; `{SamplerRepeatHandle, DefaultWhiteTexture, DefaultBlackTexture}` | reflection-field/method | `KSA/GpuTextureSystem.cs:26,32,34` | doh | `MaterialSystemAccessor.cs:88-94`; `MaterialFactory.cs:537-579` | OK | texture bindless lookup; file byte-identical |
| `TryAddTexture(AssetName, TextureAsset, bool)` + `GetOrLoad` | direct API | `KSA/GpuTextureSystem.cs:85-100` | free-fallin | `free-fallin.lib/CanopyMaterialController.cs` | OK @5402 | uploads replacement/composited albedo and optional 1x1 PBR textures into KSA's bindless system |

### KSA.IFollowable
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|

### KSA.IOrbiter
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `IOrbiter` (type) | direct API | `KSA/IOrbiter.cs:10` | CelestialProvider (→ kiwis-marbles) | `CelestialProvider.cs:16` | OK | celestials + vehicles |
| `Parent : IParentBody { get; }` | direct API | `KSA/IOrbiter.cs:18` | kiwis-marbles | `CelestialWeldEngine.cs:21,26` | OK | null-checked |
| `Orbit : Orbit { get; }` | direct API | `KSA/IOrbiter.cs:16` | kiwis-marbles | `CelestialWeldEngine.cs:21` | OK | |
| `GetPositionCci() : double3` | direct API | `KSA/IOrbiter.cs:52` | kiwis-marbles | `CelestialWeldEngine.cs:24` | OK | (concrete `Vehicle.GetPositionCci` is a separate row) |
| `GetVelocityCci() : double3` | direct API | `KSA/IOrbiter.cs:66` | kiwis-marbles | `CelestialWeldEngine.cs:25` | OK | |

### KSA.IParentBody
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `GetCci2Cce() : doubleQuat` | direct API | `KSA/IParentBody.cs:47` | garrys-torch | `garrys-torch.lib/WeldEngine.cs:75` | OK | called on `Vehicle.Parent` |
| `Children` (add/enumerate) | direct API | `KSA/IParentBody.cs` | doh | `KittenSpawner.cs:224` | OK | spawn parent |

### KSA.IPosition
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| ~~`GetPositionEcl() : double3` (base of IFollowable)~~ | direct API | `KSA/IPosition.cs:7` | ~~camera-controller-override~~ | — | **RETIRED 2026-11-30** | cutscene rework is purely follow-relative (`Camera.PositionCce`); no absolute target position is read |

### KSA.JobSystems
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `VehicleSolver` / `OrbitSolvers` / `ClothSolvers` → `Wait()` | behavioral prerequisite | `KSA/Program.cs:2103-2105` | garrys-torch | `PhysicsFrameHook.cs` | OK @5402 | Game waits before applying results and reaching the weld handoff; no direct scheduler wait remains in garrys-torch. |
| `NearestOrbitAndPerformanceWorker.Wait()` (renamed from `ConcurrentWorkers` @5480) | direct API | NEW `KSA/JobSystems.cs:12`; queued at `Program.cs:2188-2192`, before the `GetJobSimStep` handoff `:2207` | ksa-abstractions (saves reset join, `PhysicsFrameHook.JoinOrbitReaders`), garrys-torch, dent-wizard | `NativeSaveHooks.cs:190`; `PhysicsFrameHook.cs:29`; `WeldEngine.cs:120`; `DentWizardSubmod.cs:48` | **CHANGED @5482** (rename, fixed) | The nearest-orbit job reads flight plans/cached orbit points concurrently; `Teleport` disposes them. Joined once per frame only when the handoff mutates (world change, queued edits, weld/launch teleports). |

### KSA.KSAColor
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Xkcd` (nested static class, reflected `GetProperties`) → `Color.Preset` | reflection-type | `KSA/KSAColor.cs:23` | XkcdColorHelper (→ zippo, doh palettes) | `ksa-abstractions.lib/XkcdColorHelper.cs:22,29` | OK | breaks only if `Xkcd` removed or `Color.Preset→float4` conversion dropped |
| `Xkcd.Scarlet`, `Xkcd.PaleGrey : Color.Preset` | direct API | `KSA/KSAColor.cs:1561,837` | garrys-torch, skittles | `GarrysTorchSubmod.cs:333-334`; `skittles…SkittlesSubmod.cs:108-109` | OK | button accents (cosmetic) |

### KSA.KeyframeAnimationModule
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `TimeGoal : float` (field) | direct API | `KSA/KeyframeAnimationModule.cs:76` | zippo | `zippo.lib/DiscoLight.cs` | OK | Disco actuator goal |
| `Shared : KeyframeAnimationData` (field) → `.Duration` | direct API | `KSA/KeyframeAnimationModule.cs:74` | zippo | `zippo.lib/DiscoLight.cs` | OK | Disco timing and target lookup |


### KSA.KittenEva
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `KittenEva` (type; `is KittenEva`) | direct typed API | `KSA/KittenEva.cs:13` | garrys-torch, doh, kitten-animations, thug-life, graffiti | `WeldEngine.cs`; `KittenSpawner.cs`; `KittenAvatarAccessor.cs`; `Ui/TargetSection.cs`; `KittenGlassesPreset.cs:38`; `graffiti.lib/DecalPicker.cs` | OK | kitten-animations lists all live instances from `VehicleProvider.GetAllVehicles()` and can bind one without changing `Program.ControlledVehicle`; garrys now uses the compile-checked type; the former type-name string comparison is retired |
| Kitten sphere pick: `new BoundingSphere3D(double3, double)` · `Ray.Raycast(BoundingSphere3D, out double, out bool)` · `Double3Ex.GetAbsoluteLargestElement(double3)` · `Part.{PositionEgo(ref readonly double4x4), ScaleTotal}` · `PartTree.Root` | direct API | `KSA/BoundingSphere3D.cs`; `KSA/Ray.cs:38`; `KSA/Double3Ex.cs:165`; `KSA/Part.cs:264,794`; `KSA/PartTree.cs:97` | graffiti | `graffiti.lib/DecalPicker.cs` (`TryPickKitten`) | OK @5348 | a KittenEva has no raycastable part view mesh — this mirrors the game's own `KittenEva.UpdateHighlight` (`KittenEva.cs:1097-1124`) bounding-sphere hover pick, anchoring the decal to the root part |
| `_renderable : private KittenRenderable` | reflection-field (string) | `KSA/KittenEva.cs:15` | doh | `KittenSpawner.Materials.cs:169` | OK | garrys-torch and kitten-animations now use the public property |
| `Renderable : KittenRenderable` (public property) | direct API | `KSA/KittenEva.cs:59` | garrys-torch, kitten-animations | `WeldScaleSnapshot.cs`; `KittenAvatarAccessor.cs` | OK | typed replacement for the former `_renderable` reflection |
| `LocomotionState : LocomotionState` (public property) | direct API | `KSA/KittenEva.cs:51` | kitten-animations | `Ui/PlaybackSection.cs`, `Ui/TuningSection.cs` | OK | mode / ground speed / gravity readout |
| `ControlMode : KittenControlMode` (public property) | direct API | `KSA/KittenEva.cs:67` | kitten-animations | `Ui/PlaybackSection.cs` | OK | View vs Direct |
| `AnimPlaybackRate / AnimJumpChainStage / AnimJumpChainCountdown` (public properties) | direct API | `KSA/KittenEva.cs:53,55,57` | kitten-animations | `Ui/PlaybackSection.cs` | OK | forwarded from `KittenRenderable` |
| `new KittenEva(CelestialSystem, string, doubleQuat, double3, IParentBody, string, Part, Orbit)` | direct API (ctor) | `KSA/KittenEva.cs:27` | doh | `KittenSpawner.cs:200` | OK | 8-arg ctor; the base ctor registers the kitten in `system.All` before `_renderable` exists, so a throw leaves an orphan that doh removes (`KittenSpawner.cs:298-311`) |
| `Teleport(Orbit?, doubleQuat?, double3?)` (inherited Vehicle) | direct API | `KSA/Vehicle.cs:1594` | doh | `KittenSpawner.cs:221` | OK | (shared with `Vehicle.Teleport`) |
| `IsControllable => true` (override) | enum/behavioral | `KSA/KittenEva.cs:15` | (informational) | — | ADDITIVE | new rev 4699; spawned/controlled kittens now controllable |

### KSA.KittenRenderable
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `UpdateRenderData(...)` → `CharacterAvatar.Helmet.VisorMesh.Draw(view)` | **Harmony transpiler** + typed field/call anchor | NEW `KSA/KittenRenderable.cs:356,370` (`ViewForViewport(viewport)` then `ldfld VisorMesh; ldloc view; call Draw(ViewHandle)`) | war-paint | `war-paint.lib/KittenVisorPatches.cs:57-84` | **CHANGED @5482** (fixed) | exactly one match required; replacement `DrawVisor(StaticMeshRenderable, ViewHandle)`; old `Draw()` lookup would have returned null (toggle disabled) |
| `_characterAvatar : private CharacterAvatar` | reflection-field (string) | `KSA/KittenRenderable.cs:12` | garrys-torch, doh, kitten-animations | `WeldScaleSnapshot.cs`; `KittenSpawner.Materials.cs:176`; `KittenAvatarAccessor.cs` | OK | garrys uses it to retain X in the scalar `CharacterCore.Scale` field |
| `ModelToBodyMatrix() : private float4x4` | **Harmony postfix** + reflection-method (string) | `KSA/KittenRenderable.cs:106-109` | garrys-torch | `KittenScalePatches.cs` | OK @5402 | applies `(1,Y/X,Z/X)` before the stock scalar-scale + fixed-rotation matrix, enabling true XYZ KittenEva visuals; missing target fails loudly during patch application |
| `_groundIdleAnim, _groundWalkAnim, _groundRunAnim, _ladderAnim, _jumpIntroAnim, _flailAnim, _jumpLandAnim, _moonWalkAnim, _moonRunAnim, _swimAnim, _swimIdleAnim, _seatedIdleAnim : private AnimationAssetRef?` | reflection-field (string, cached FieldInfo) | `KSA/KittenRenderable.cs:42-66` | kitten-animations | `KittenAnimationCatalog.cs` | OK | ⚠️ **the only route to the ground locomotion set** — it is not exposed on `CharacterAvatar`. Misses are collected in `UnresolvedFields`, logged, and shown as a red UI warning |
| `_seatedIdleActionAnims : private List<AnimationAssetRef>?` | reflection-field (string, cached FieldInfo) | `KSA/KittenRenderable.cs:58` | kitten-animations | `KittenAnimationCatalog.cs` | OK | seated idle action clips |
| `_walkPairSampler, _runPairSampler, _swimPairSampler : private AnimationPairBlendSampler?` | reflection-field (string, cached FieldInfo) | `KSA/KittenRenderable.cs:68-72` | kitten-animations | `KittenAnimationCatalog.cs` | OK | playable + `.Weight` readout |
| `_blendSampler : private AnimationDirectionalBlendSampler` | reflection-field (string, cached FieldInfo) | `KSA/KittenRenderable.cs:38` | kitten-animations | `KittenAnimationCatalog.cs` | OK | MMU directional blend |
| `_catPersonalityExpressionAnim, _catExpressionAnim : private CatExpressionAnim` | reflection-field (string) | `KSA/KittenRenderable.cs:32,34` | kitten-animations | `KittenAnimProcessors.cs` | OK | resolved **by name** — `OfType<CatExpressionAnim>()` cannot tell the permanent mood face from the acceleration-reactive one |
| `_catEyeAnim : private CatEyeAnim` / `_catEarAnim : private CatEarAnim` | reflection-field (string) | `KSA/KittenRenderable.cs:36,30` | kitten-animations | `KittenAnimProcessors.cs` | OK | eye look/blink + ear mask weight |
| `UpdateRenderData(...)` per-frame `SetAnimation` + reactive-expression damping | behavioral | `KSA/KittenRenderable.cs:281-345,419-514` | kitten-animations | (motivates `KittenAnimationPatches`) | OK | ⚠️ **semantic dependency, invisible to the compiler**: the game re-picks the clip and rewrites the reactive expression weight every frame. If this stops happening the Harmony prefix becomes unnecessary but harmless; if it changes shape the override may need a different hook |

### KSA.CatEarAnim / KSA.CatEyeAnim
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `CatEarAnim.ExpressionWeight : float` | direct API | `KSA/CatEarAnim.cs:13` | kitten-animations | `KittenAnimationDriver.cs` | OK | game writes it once at construction, so a mod value holds |
| `CatEyeAnim.MaxLookAtAngle : float` | direct API | `KSA/CatEyeAnim.cs:22` | kitten-animations | `KittenAnimationDriver.cs` | OK | game default 30 deg |
| `CatEyeAnim.LookPitchOffsetDeg : float` | direct API | `KSA/CatEyeAnim.cs:24` | kitten-animations | `KittenAnimationDriver.cs` | OK | ⚠️ game rewrites it every frame in `UpdateLocomotionAnimationState`, so it is re-applied from the pose prefix |

### KSA.KittenLocomotionTuning / KSA.KittenLocomotion
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `KittenLocomotionTuning.Current : static KittenLocomotionTuning` (field) + `.Default` | direct API — **mutated** | `KSA/KittenLocomotionTuning.cs:147,149` | kitten-animations | `Ui/TuningSection.cs` | OK | ⚠️ **global**: edits affect every kitten. The game ships the full editor at menu bar -> Debug -> Kitten Tuning (`KSA/Program.cs:3589`) |
| `AnimBlendTime, IdleSpeedThreshold, PlaybackRateMin/Max, Walk/Run/Ladder/TumbleClipNominalSpeed, Moonwalk{Walk,Run}NominalSpeed, Moonwalk{Start,Full}Gravity, MoonwalkPlaybackScale, NominalSwimAnimSpeed, SwimBlendFullSpeed, SwimBlendHalfLife, SwimEyePitchFactor, JumpLandDuration, JumpLandBounceIgnoreTime, LadderEyePitchDeg : float` | direct API (`ref` to static struct fields) | `KSA/KittenLocomotionTuning.cs:7-145` | kitten-animations | `Ui/TuningSection.cs` | OK | animation-facing subset only; the scoped reset restores just these |
| `KittenLocomotion.ComputeMoonwalkWeight(float, in KittenLocomotionTuning)` | direct API | `KSA/KittenLocomotion.cs:24` | kitten-animations | `Ui/TuningSection.cs` | OK | derived readout |
| `KittenLocomotion.ResolveSwimBlend(float, in KittenLocomotionTuning)` | direct API | `KSA/KittenLocomotion.cs:476` | kitten-animations | `Ui/TuningSection.cs` | OK | derived readout |
| `LocomotionState.{Mode, GroundSpeed, GravityMagnitude}`; `LocomotionMode`, `JumpChainStage` (enums) | direct API | `KSA/LocomotionState.cs:7,13,35`; `LocomotionMode.cs`; `JumpChainStage.cs` | kitten-animations | `Ui/PlaybackSection.cs` | OK | status display |

### KSA.LightModule (+ nested TemplateData)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `"KSA.LightModule+TemplateData"` (nested type by full name) | reflection-type (string) | `KSA/LightModule.cs:12` | zippo | `zippo.lib/LightController.cs:39` | OK | hard-coded full name; rename → zero light parts |
| `LightModule` (type, `Get<LightModule>()`) | direct API | `KSA/LightModule.cs` | zippo, its-so-shiny (via ZippoLib) | `zippo.lib/DiscoLight.cs`; `its-so-shiny.lib` | OK | |
| `LightModule.Template : TemplateData` (public field, assigned) | direct API | `KSA/LightModule.cs:59` | zippo | `zippo.lib/DiscoLight.cs` | OK | Disco swaps a per-instance TemplateData clone; must stay writable |
| `TemplateData.Intensity : FloatReference` (field) | reflection-field (string) | `KSA/LightModule.cs:30` | zippo | `LightController.cs:50,71` | OK | works |
| `TemplateData.ColorRgb : ColorRgbReference` (field) | reflection-field / direct API | `KSA/LightModule.cs:33` | zippo | `LightController.cs`; `DiscoLight.cs` | OK | ordinary controls reflect it; Disco clones it directly |

### KSA.LookupCollection<T>
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `UnsafeAsList() : List<T>` | direct API | `KSA/LookupCollection.cs:210` | VehicleProvider/CelestialProvider (→ ~all feature mods) | `VehicleProvider.cs:15` | OK | then LINQ `OfType<Vehicle>/<Celestial>/<IOrbiter>` |

### KSA.MaterialData
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `MaterialData` (`[StructLayout(Sequential,Pack=1)]`; `AlbedoColor` @offset **16**) | direct API + GPU write | `KSA/MaterialData.cs:6-23` | war-paint (DOH/Humble migrate), free-fallin | `MaterialFactory.cs:249-259`; `war-paint.lib/Materials/MaterialSystemAccessor.cs`; `free-fallin.lib/CanopyMaterialController.cs` | OK @5402 | **byte-identical**; free-fallin supplies albedo/normal/PBR/emissive handles, tint and `RoughnessMetalScale`; Full Canopy additionally owns `ExtraData=(projection scale, cos rotation, sin rotation, 31415 marker)`; shader channel ABI is R=AO, G=roughness, B=metallic |

### KSA.MeshReference
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|

### KSA.MeshViewModule
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|

### KSA.ModLibrary
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Get<T>(string id) : T where T:IKeyed` | direct API | `KSA/ModLibrary.cs:968` | blinky, its-so-shiny, thug-life, doh, humble-arteest, byo-music, graffiti | `LcdGridBuilder.cs:51`; `ShinyGridBuilder.cs:27`; `ThugLifeQuadRenderer.cs:114,115`; `MaterialFactory.cs:219`; `VehiclePaintShaders.cs`; `MusicPlayer.cs:8`; `graffiti.lib/DecalRenderer.cs` (`ShaderIncludeDirectory`) | OK | string-keyed; throws if id missing. Per-`T` asset ids in section 5 |
| `AllParts : internal static SerializedCollection<PartTemplate>` | reflection-field (string "AllParts") | `KSA/ModLibrary.cs:86` | doh | `KittenSpawner.Catalog.cs:65` | OK | `.Find(KeyHash)` (doh) |
| `AllCharacters : internal static SerializedCollection<CharacterReference>` | reflection-field (string) | `KSA/ModLibrary.cs:90` | doh | `KittenSpawner.Catalog.cs:90,97` | OK | character enumeration |

### KSA.ConstraintSim — Garry's Torch source collisions

| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | Status | Notes |
|---|---|---|---|---|---|---|
| `DetectCollisions(double)` / `Simulate(double, in SimStep)` | Harmony prefix + finalizer | `KSA/ConstraintSim.cs:834,851` | garrys-torch | `WeldCollisionPatches.cs` | Compiled; real Bepu fixture passes | Scope shape suppression around both collision dispatch paths; restore even on exceptions. Must run before Bepu workers start and restore only after they finish. |
| `HandleToState : Dictionary<BodyHandle, VehicleUpdateState>`; `VehicleUpdateState.ReadOnlyVehicle` | direct API | `KSA/ConstraintSim.cs:54`; `KSA/VehicleUpdateState.cs:14` | garrys-torch | `WeldCollisionPatches.cs` | OK | Compare against source-identity snapshot published at PrepareFrame handoff; never inspect mutable weld/UI lists on workers. |
| `Simulation`; `Simulation.Bodies[BodyHandle]`; `BodyReference.Collidable.Shape`; `BodyReference.SetShape(TypedIndex)` | direct API + Bepu behavior | `KSA/ConstraintSim.cs:52`; `BepuPhysics/BodyReference.cs:195`; `BepuPhysics/Bodies.cs:350-378` | garrys-torch | `WeldCollisionPatches.cs` | Real Bepu fixture passes | Empty shape removes broad-phase participation while retaining body and allocated collider geometry. Finalizer restores captured shape. Re-check shapeless bodies and contact cleanup on upgrades. |

### KSA.Module
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Module.Parent : required Part` | direct API | `KSA/Module.cs:268` | blinky, its-so-shiny | `BlinkyPatches.cs:63`; `ShinyPatches.cs:57-63` | OK | `FullPart => PartParent ?? this` |

### KSA.ModuleList
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Get<T>() : Span<T>` | direct API | `KSA/ModuleList.cs:112` | blinky, its-so-shiny, doh, humble-arteest, zippo | `LcdGridBuilder.cs:327`; `ShinyGridBuilder.cs:205`; `KittenSpawner.Catalog.cs:25`; `EngineEmissive.cs:123`; `DiscoLight.cs` | OK | generic module accessor |

### KSA.ModuleStateful (StateList + ModuleAndAllMutableStatesRef)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `StateList.NumModules : int` | direct API | `KSA/ModuleStateful.cs:251` | eternal-flame | `EternalFlameLib.cs:129` | OK | early-out when 0 |
| `StateList.Modules : Span<TModule>` | direct API | `KSA/ModuleStateful.cs:243` | eternal-flame | `EternalFlameLib.cs:132` | OK | iterates `Battery[]` |
| `StateList.GetModuleAndAllMutableStatesForInitialization(TModule) : ModuleAndAllMutableStatesRef` | direct API | `KSA/ModuleStateful.cs:508` | eternal-flame | `EternalFlameLib.cs:136` | OK | ref struct with `.Module`+`.State` |
| `ModuleAndAllMutableStatesRef.Module / .State` | direct API | `KSA/ModuleStateful.cs:516` | eternal-flame | `EternalFlameLib.cs:137` | OK | `.Module.Refill(ref .State)` |

### KSA.MusicPlayList
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `MusicPlayList : SoundReference` (type) | direct API | `KSA/MusicPlayList.cs:6` | byo-music | `byo-music.lib/MusicPlayer.cs:8` | OK | |
| `PlayMusic(out ChannelWrapper?, ulong delaySamples=0)` | direct API | `KSA/MusicPlayList.cs:21` | byo-music | `MusicPlayer.cs:10` | OK | routes through `GameAudio.System` (FMOD) |


### KSA.Orbit
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `CreateFromStateCci(IParentBody, SimTime, double3, double3, byte4) : static Orbit` | direct API | `KSA/Orbit.cs:1396` | garrys-torch, kiwis-marbles, doh | `WeldEngine.cs:121`; `CelestialWeldEngine.cs:31`; `KittenSpawner.cs:219`; `KittenSpawner.Positioning.cs:62` | OK | 5-arg state-vector factory; arg order/types must hold |
| `OrbitLineColor : byte4` (field) | direct API | `KSA/Orbit.cs:1062` | garrys-torch, doh | `WeldEngine.cs:126`; `KittenSpawner.cs` | OK | |
| `StateVectors.{PositionCci, VelocityCci, StateTime}` | direct API | `KSA/Orbit.cs` | doh | `KittenSpawner.Positioning.cs:31-42` | OK | spawn positioning; the orbit epoch is the same state's `StateTime`, as `EVADoor.CreateKittenEva` does |

### KSA.Part (+ nested Connector)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Part` (type) | direct API | `KSA/Part.cs` | PartHelpers (→ many), blinky | `PartHelpers.cs:11` | OK | |
| `new Part(string inName, PartTemplate, PartInstance?=null, Part?=null)` (ctor) | direct API | `KSA/Part.cs:765` | blinky, its-so-shiny, doh | `LcdGridBuilder.cs:268`; `ShinyGridBuilder.cs:157`; `KittenSpawner.Catalog.cs:17` | OK | |
| `Id : string { get; init; }` | direct API | `KSA/Part.cs:411` | garrys-torch, zippo, blinky, its-so-shiny, thug-life | `GarrysTorchSubmod.cs:188`; `ZippoSubmod.cs`; `ThugLifeSubmod.cs:128` | OK | combo labels / pixel-id parsing |
| `DisplayName : string { get; init; }` | direct API | `KSA/Part.cs:413` | zippo | `ZippoSubmod.cs` | OK | |
| `Template : PartTemplate` (field) | direct API | `KSA/Part.cs:323` | garrys-torch, zippo, blinky, its-so-shiny, thug-life, doh | `GarrysTorchSubmod.cs:188`; `LightController.cs:92`; `ThugLifeSubmod.cs:122` | OK | feeds reflection/labels; `Template.Id` (SerializedId) |
| `InstanceId : uint` | direct API | `KSA/Part.cs:321` | graffiti, hot-pursuit, zippo | `graffiti.lib/GraffitiSubmod.cs`; `hot-pursuit.lib/HotPursuitSubmod.cs`; `zippo.lib/DiscoLight.cs` | OK @5402 | stable sub-part addressing across per-frame target re-resolution |
| `RayCastEgo(ref readonly double4x4, Ray, out double ×2, out double3 ×4, out Part? closestSubPart, out Part?) : bool` | direct API | `KSA/Part.cs:2398` | graffiti, hot-pursuit | `graffiti.lib/DecalPicker.cs`; `hot-pursuit.lib/HotPursuitPicker.cs` | OK @5402 | KSA's watertight art-mesh raycast. Position/normal come back in the **returned hit sub-part's** local frame. |
| `Parachute.{ClothPositionsFront, AttachLocationPartAsmb, Parent, CanopyIndex}` · `ChuteClothSystem.Topology` · `ChuteClothTopology.{Rings,Spokes,ApexIndex,CanopyNodeCount,NodeIndex}` · `Ray.RaycastWatertight(v0,v1,v2,out t)` | direct API (cloth pick) | `KSA/Parachute.cs`; `KSA/ChuteClothSystem.cs:84-98`; `KSA/ChuteClothTopology.cs`; `KSA/Ray.cs:141` | graffiti | `graffiti.lib/DecalPicker.Parachute.cs`, `DecalAnchors.cs` | OK @5402 (added) | Deployed canopies are outside part view meshes. Graffiti raycasts an apex fan + ring quads over the published front cloth nodes, then retains node indices/barycentric weights; module `InstanceId` with parent-part id + canopy-index fallback re-resolves the canopy so the decal follows it. Live-check against the bone-skinned GLB surface. |
| `MatrixAsmb2Ego(in double4x4) : double4x4` | direct API | `KSA/Part.cs:1165` | graffiti, hot-pursuit | `graffiti.lib/DecalAnchors.cs`; `hot-pursuit.lib/HotPursuitPose.cs` | OK @5402 | includes `Part.Scale` and the whole articulated sub-part parent chain |
| `Parts` (via `Vehicle.Parts.Parts`) / `Part.SubParts : ReadOnlySpan<Part>` | direct API | `KSA/Part.cs:655` | PartHelpers (→ zippo, its-so-shiny, humble-arteest, doh), garrys-torch, thug-life | `PartHelpers.cs:32`; `WeldScaleSnapshot.cs`; `WeldEngine.Scaling.cs``; `ThugLifeSubmod.cs:308` | OK | recursion key |
| `Scale : double3`; `ResetCachedPosMatrixValues()` | direct API (read/write) | `KSA/Part.cs:815,1183` | garrys-torch, godzilla | `garrys-torch.lib/WeldScaleSnapshot.cs`; `godzilla.lib/VesselScaleSnapshot.cs` | OK @5402 | Torch multiplies captured full-part scales, leaves child local scales intact and invalidates descendant caches; restore recovers changed surviving originals. |
| `FullPart : Part { get; }` | direct API | `KSA/Part.cs:659` | zippo, blinky, its-so-shiny | `ZippoSubmod.cs:152`; `BlinkyPatches.cs:63`; `ShinyPatches.cs:57-63` | OK | `=> PartParent ?? this` |
| `IsSubPart : bool` | direct API | `KSA/Part.cs:657` | blinky | `LcdGridBuilder.cs:326` | OK | |
| `Modules : ModuleList` (field) | direct API | `KSA/Part.cs:401` | humble-arteest, zippo | `EngineEmissive.cs:123`; `DiscoLight.cs` | OK | `.Get<T>()` / `.Add(...)` |
| `SubtreeModules : ModuleList` (field) | direct API | `KSA/Part.cs:409` | blinky, doh | `LcdGridBuilder.cs:327`; `KittenSpawner.Catalog.cs:25` | OK | anim/tank discovery |
| `LightSwitch : PowerConsumer?` (field) | direct API | `KSA/Part.cs:407` | zippo, its-so-shiny | `ZippoSubmod.cs:152`; `ShinyPixelCell.cs:24` | OK | light on/off path |
| `Connection : (nested type)` → see KSA.Connection | — | `KSA/Part.cs` | blinky, its-so-shiny | — | OK | (Connect/Disconnect/OtherPart rows under KSA.Connection) |
| `Connections : List<Connection>` (field) | direct API | `KSA/Part.cs:391` | blinky, its-so-shiny | `LcdGridBuilder.cs:214`; `ShinyGridBuilder.cs:133` | OK | |
| `Scale : double3 { get; set; }` | direct API (write) | `KSA/Part.cs:499` | garrys-torch, blinky, its-so-shiny | `WeldEngine.cs`; `LcdGridBuilder.cs:305`; `ShinyGridBuilder.cs:186` | OK | setter resets cached pos matrix; garrys writes independent X/Y/Z factors |
| `PositionParentAsmb : double3 { get; set; }` | direct API (write) | `KSA/Part.cs:449` | blinky, its-so-shiny | `LcdGridBuilder.cs:299`` | OK | part position property |
| `Asmb2ParentAsmb : doubleQuat { get; set; }` | direct API (write) | `KSA/Part.cs:463` | blinky, its-so-shiny | `LcdGridBuilder.cs:302`` | OK | part rotation write |
| `PositionVehicleAsmb : double3` (computed) | direct API | `KSA/Part.cs:415` | garrys-torch | `WeldEngine.cs:58` | OK | part-anchor position |
| `Asmb2VehicleAsmb : doubleQuat` (computed) | direct API | `KSA/Part.cs:431` | garrys-torch | `WeldEngine.cs:61` | OK | part-anchor orientation |
| `PositionEgo(ref readonly double4x4) : double3` | direct (render) | `KSA/Part.cs:677` | thug-life | `ThugLifeQuadRenderer.cs:282` | OK | per-frame model-ego |
| `Asmb2Ego(doubleQuat) : doubleQuat` | direct (render) | `KSA/Part.cs:682` | thug-life | `ThugLifeQuadRenderer.cs:283` | OK | |
| `TreeParent : Part?` | direct API | `KSA/Part.cs:385` | blinky, its-so-shiny | `LcdGridBuilder.cs:103-104`; `ShinyGridBuilder.cs:76-77` | OK | manual tree wiring |
| `TreeChildren : List<Part>` (field) | direct API | `KSA/Part.cs:387` | blinky, its-so-shiny | `LcdGridBuilder.cs:228-230`` | OK | sub-tree collection |
| `SetStage(int)` / `Stage` (get) | direct API | `KSA/Part.cs:731,517` | blinky, its-so-shiny | `LcdGridBuilder.cs:124,127`; `ShinyGridBuilder.cs:87` | OK | |
| ~~`_matrixAsmb` / `_matrixAsmb2Parent` : private double4x4~~ | reflection-field (string) | `KSA/Part.cs:536,552` | *(none)* | — | ⚠️ **sentinel changed @5117 (rev 5112)** | uncached sentinel went `double4x4.Identity` → all-NaN `UncachedMatrix` |
| `Tree : PartTree?` → `.ReinitializeDerivedValues/.RefillConsumables`; `CreateOwnTree()` | direct API | NEW `KSA/Part.cs:662,1456` | doh, iron-man, dont-stifle-me | `KittenSpawner.Catalog.cs:12-32`; `IronManConnectorUnload.cs:51,65`; `IronManRcsOrientationPatches.cs:53`; `PerAxisScaleDrag.cs:75` | **CHANGED @5482** | nullable; the ctor no longer creates a tree (rev 5456/5464). doh now calls `CreateOwnTree()` (mirrors `EVADoor.GetBackPackPart`); others null-guard |

### KSA.PartCloner (Wing Walker editor guard, 5801)

| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 5801 | Notes |
|---|---|---|---|---|---|---|
| `Gather(Part source, uint firstLocalId): private static void` | Harmony prefix (exact name/types) | `KSA/PartCloner.cs:134-139` | wing-walker | `WingWalkerPatches.cs:51-52`; `WingWalkerPatches.Editor.cs:27-32` | NEW consumer | Clear affected external crew before GatherSaveData captures assignments for symmetry/Alt-copy/Copy Tree. Only active editor trees qualify. |

### KSA.PartModel (+ nested PerInstanceData, ViewportData)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `AddInstance(PerInstanceData, PerInstanceDent, IViewport, int) : private void` | ~~Harmony pre + post~~ | `KSA/PartModel.cs:470` | — (was humble-arteest VehiclePaint, IvaForceRender) | — | **RETIRED @5482** | Static raster parts no longer reach this sink: `PartTreeRenderData.Compose` bulk-appends (NEW `PartTreeRenderData.cs:1300-1319`); only raytraced IVA and thumbnails call it. Paint moved to `WriteState`, IVA reveal to a `Compose` prefix/finalizer. |
| `..ctor(PartModelModule.Template) : protected` | Harmony post (ctor, `AccessTools.Constructor`) | `KSA/PartModel.cs:438` @5801 | IvaForceRender (kitchen-sink, capsule glass) | `IvaForceRender.cs:58-60,97-104` | OK @5801 | Explicit parameter types; new models reveal only while EffectiveEnabled. |
| `PerInstanceData` (struct: `ModelMatrix`@0 · `StateBitFlag`@64 · `EmissiveColor`@68 · `packing1`@72 · `Wetness`@76; 80 B) | direct API | `KSA/PartModel.cs:299-310` | humble-arteest (VehiclePaint) | `VehiclePaintPatches.cs` (`AddInstancePrefix`) | OK | 5801: humble writes **only `StateBitFlag` bits 13..30** (no struct reinterpret and no game field clobbering) |
| `PerInstanceData.StateBitFlag` **bits 13..30** (5801) | free-bit reuse (per-instance mod payload) | writers NEW `KSA/PartTreeRenderData.cs` `WriteState` :1210 / `WriteDynamicState` :1088 / `WriteGlassState` :877 (+ shared 0x10/0x20 in `Compose*`); stock bits `StateBit` :196-219; readers `MeshIndirect.frag:308-353` | humble-arteest (VehiclePaint) | `VehiclePaint.cs` (`EncodeBits`, `PaintBitShift`) | OK | 🔶 **audit every game update.** Game uses bits 0..10 only; 21 free bits carry a 7:7:7 sRGB paint color. `RayTraceInstance.StateFlags` is `int`, so the bits survive the RT path |
| `ViewportData.Get(PartModel, IViewport)` → `InstanceList` + `DentInstanceList` | direct API (read/compact) | `KSA/PartModel.cs:356-379` | PartRenderFilter (blinky, its-so-shiny) | `ksa-abstractions.lib/PartRenderFilter.Batches.cs` | **CHANGED @5482** | IvaForceRender no longer appends. The filter compacts only the range a `Compose` call appended, both lists together; lists are now cleared in `PartModelRenderer.ClearFrameData` and re-read by shadow culling — never mutate between `WriteInstancesToGpu` and `ClearFrameData`. |
| `Instances : static List<PartModel>` | direct API | `KSA/PartModel.cs:409` @5801 | IvaForceRender (kitchen-sink, capsule glass) | `IvaForceRender.cs:110` | OK @5801 | Enumerated on effective visibility enable. |
| `Template : PartModelModule.Template` (field) | direct API | `KSA/PartModel.cs:415` @5801 | IvaForceRender (kitchen-sink, capsule glass) | `IvaForceRender.cs:100-104,112-115` | OK @5801 | Only explicit switches change visibility. |

### KSA.PartModelDynamic (+ nested PerInstanceData)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `AddInstance(PerInstanceData, PerInstanceDent, IViewport, int) : private void` | Harmony pre | `KSA/PartModelDynamic.cs:474` | humble-arteest (EngineEmissive) | `EngineEmissivePatches.cs:75` | OK @5482 | Exact common sink; dynamic argument `inInstanceData`; preserves dent payload. Still called per slot per frame by `ComposeDynamic` (5482); VehiclePaint no longer patches it. |
| `PerInstanceData` (struct: `ModelMatrix`@0 · `StateBitFlag`@64 · `Temperature`@68 · `TfiThickness`@72 · `Wetness`@76; 80 B) | direct API (struct reinterpret for EngineEmissive) | `KSA/PartModelDynamic.cs:309-320` | humble-arteest (EngineEmissive, VehiclePaint) | `EngineEmissivePatches.cs:29-36`; `VehiclePaintPatches.cs` (`AddInstanceDynamicPrefix`) | OK | mirror struct matches exactly (`Temperature`@68, `TfiThickness`@72). VehiclePaint touches only `StateBitFlag` bits 13..30 (since 5801), so the two features compose |

### KSA.PartModelDynamicModule
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| ~~`UpdateRenderData(in double4x4, bool, Viewport, int)`~~ | ~~Harmony pre~~ | OLD `KSA/PartModelDynamicModule.cs` | — (was blinky, its-so-shiny, humble-arteest VehiclePaint) | — | **REMOVED @5482** | Render data moved into cached `KSA.PartTreeRenderData` (rev 5456). Replaced by `PartRenderFilter` (`Compose*`) and paint `WriteState`/`WriteDynamicState` seams — see `KSA.PartTreeRenderData`. |
| `PartModelDynamicModule.PartModelDynamic : required` | direct API | `KSA/PartModelDynamicModule.cs:32` | humble-arteest (EngineEmissive) | `EngineEmissive.cs:123,129,159` | OK | file identical |

### KSA.PartModelGlassModule
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| ~~`UpdateRenderData(in double4x4, bool, Viewport, int)`~~ | ~~Harmony pre~~ | OLD `KSA/PartModelGlassModule.cs` | — (was blinky, its-so-shiny) | — | **REMOVED @5482** | Render data moved into cached `KSA.PartTreeRenderData` (rev 5456). Replaced by `PartRenderFilter` (`Compose*`) and paint `WriteState`/`WriteDynamicState` seams — see `KSA.PartTreeRenderData`. |

### KSA.PartModelModule (+ nested Template, RaytracingMode)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| ~~`UpdateRenderData(in double4x4, bool, Viewport, int)`~~ | ~~Harmony pre~~ | OLD `KSA/PartModelModule.cs` | — (was blinky, its-so-shiny, humble-arteest VehiclePaint) | — | **REMOVED @5482** | Render data moved into cached `KSA.PartTreeRenderData` (rev 5456). Replaced by `PartRenderFilter` (`Compose*`) and paint `WriteState`/`WriteDynamicState` seams — see `KSA.PartTreeRenderData`. |
| `Template.Internal : bool` (field) | direct API (write) | `KSA/PartModelModule.cs:39`; native readers `PartTreeRenderData.cs:1386`, `PartModel.cs:490` @5801 | IvaForceRender (kitchen-sink, capsule glass) | `IvaForceRender.cs:100-104,112-115,123-124` | CHANGED @5801 | Cleared only while the independent toggle or an owner requires interiors; restored on final release. Editor entry never reveals. |
| `Template.RayTracing : RaytracingMode` (field) | direct API | `KSA/PartModelModule.cs:31` @5801 | IvaForceRender | `IvaForceRender.cs:101,112` | OK @5801 | Excludes shadow proxies. |
| `RaytracingMode.ShadowProxy` (enum) | enum | `KSA/PartModelModule.cs:14` | IvaForceRender | `IvaForceRender.cs:101,112` | OK @5801 | Never revealed by either switch. |

### KSA.PartModelRenderer (+ nested ColorData)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `ColorData.BuildPipelineModel` / `BuildPipelineDynamic` (→ `ShaderReference.CompileVariantWithCustomOptions`) | behavior dependency (no patch) | `KSA/PartModelRenderer.cs:104,193` | humble-arteest (VehiclePaint) | — | OK | Part color pipelines recompile MeshIndirect **from disk per `ENABLE_*` variant** and destroy the module right after, which is why swapping `ShaderReference.Shader` cannot work and interception happens at `ShaderModuleUtils.FromFile` |

### KSA.PartTemplate (+ component template types)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Get<PartTemplate>(id)` / `Components : List<ModuleBase.TemplateDataBase>` (field) | reflection-field (string "Components") | `KSA/PartTemplate.cs:91` | zippo | `zippo.lib/LightController.cs:33` | OK | walked to find light TemplateData |

### KSA.PartTreeRenderData (new @5482, rev 5456)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 5482 | Notes |
|---|---|---|---|---|---|---|
| `Compose` / `ComposeDynamic` / `ComposeGlass(ref readonly double4x4, bool, IViewport inViewport, int)` | Harmony prefix + postfix (shared) | NEW `KSA/PartTreeRenderData.cs:1258,1152,899` | blinky, its-so-shiny via `PartRenderFilter` | `ksa-abstractions.lib/PartRenderFilter.cs:65-105`; `PartRenderFilter.Batches.cs` | NEW | Replaces the removed per-module render-skip prefixes. Static raster path appends one contiguous slot-ordered range per model without `AddInstance`; dynamic/glass call `AddInstance` per slot. The postfix compacts hidden slots only when exactly `Count` entries were appended (fails open otherwise). One shared patch set for all owners. Raytraced IVA not filtered. |
| `Compose(...)` | Retired Harmony prefix + finalizer | `KSA/PartTreeRenderData.cs:1386` @5801 (native gate) | — (was IvaForceRender) | Removed | RETIRED @5801 | Removed unconditional editor reveal; explicit switches already mutate templates before native composition. PartRenderFilter retains its separate patches. |
| `EnsureBuilt(PartTree, ulong)`; `InvalidateStates()` | Harmony prefix; direct API | NEW `KSA/PartTreeRenderData.cs:444,323` | humble-arteest (VehiclePaint) | `VehiclePaintPatches.cs:57-59,197-210` | NEW | Cached states rewrite only when dirty; paint changes bump `VehiclePaint.RenderStateVersion` and the prefix invalidates each tree once. |
| private `WriteState(Batch, int, Part)` / `WriteDynamicState(DynamicBatch, int, PartModelDynamicModule)` | **Harmony postfix (string names, private nested param types bound as `object`)** | NEW `KSA/PartTreeRenderData.cs:1210,1088` | humble-arteest (VehiclePaint) | `VehiclePaintPatches.cs:52-56,114-124,179-189` | NEW | Only writers of cached static/dynamic `StateBitFlags`; 5801 postfix ORs paint bits 13..30. Covers raster and raytraced IVA. Glass is not painted (as before). |
| private `_batches` / `_dynamicBatches` / `_glassBatches`; nested private `Batch`/`DynamicBatch`/`GlassBatch` `.Model/.Parts/.Count/.StateBitFlags` | **reflection (string, FieldRefAccess)** | NEW `KSA/PartTreeRenderData.cs:23-190,237-243` | PartRenderFilter; VehiclePaint (`StateBitFlags`) | `PartRenderFilter.Batches.cs:35-52`; `VehiclePaintPatches.cs:114-124` | NEW | Resolved once at install and fail loudly; see §4. |
| Instance-list lifetime: cleared in `PartModelRenderer.ClearFrameData`, re-read by shadow culling after `WriteInstancesToGpu` | behavioral invariant | NEW `KSA/PartModelRenderer.cs:844-857`; `PartModel.cs:533-544` | PartRenderFilter, iron-man | — | 🔶 NEW | Never mutate part instance lists between upload and `ClearFrameData`. |

### KSA.PartTree
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Parts : ReadOnlySpan<Part>` | direct API | `KSA/PartTree.cs:67` | PartHelpers (→ many), garrys-torch, zippo, blinky, its-so-shiny, thug-life | `PartHelpers.cs:13`; `ZippoSubmod.cs:406` | OK | top-level parts |
| `Root` | direct API | `KSA/PartTree.cs` | blinky, its-so-shiny | `LcdGridBuilder.cs:135`; `ShinyGridBuilder.cs:146` | OK | |
| `Batteries : ModuleStateful<…>.StateList` (field) | direct API | `KSA/PartTree.cs:37` | eternal-flame | `EternalFlameLib.cs:128` | OK | battery state list |
| `Modules.Get<Battery>()` (ModuleList) | direct API | `KSA/PartTree.cs` | its-so-shiny | `ShinyGridBuilder.cs:205` | OK | |
| `CreateFromNewPartTree(Part rootPart)` | direct API | NEW `KSA/PartTree.cs:291` | blinky, its-so-shiny | `LcdGridBuilder.cs:148,242`; `ShinyGridBuilder.cs:94,147` | OK | core build path; **5482: derived data (resource groups/managers) is lazy** — blinky calls `EnsureDerived(DerivedData.ResourceGroups)` before its feed check (`LcdGridBuilder.cs:170`) |
| `UpdateRenderData(ref readonly double4x4, bool isEditedVehicle, Viewport, int)` | direct API | `KSA/PartTree.cs:435` | i-feel-seen | `IFeelSeenPatches.cs:70` | OK | mod passes `in` → `ref readonly` |
| `RenderData : PartTreeRenderData` (field) → `EnsureBuilt` + `Compose`/`ComposeDynamic`/`ComposeGlass` | behavior (render order) | NEW `KSA/PartTree.cs:30,1158-1193` | PartRenderFilter, VehiclePaint, godzilla (prefix/finalizer on `UpdateRenderData`) | see `KSA.PartTreeRenderData` | **NEW @5482** | `UpdateRenderData` signature unchanged; ego matrix still applied per frame inside `Compose*` |
| `EnsureDerived(DerivedData)`; `RecomputeAllDerivedData()` (now only marks dirty); static `FlushDirtyDerived/FlushDirtyResourceManagers` | direct API / behavior | NEW `KSA/PartTree.cs:475,499,521,816`; flushed at `Program.cs:2209-2210` just before `ExecuteNextVehicleSolvers` | blinky, iron-man, godzilla, kitchen-sink | `LcdGridBuilder.cs:170`; see area files | **CHANGED @5482** (rev 5464) | edits made at the physics handoff flush the same frame; edits made inside an `ExecuteNextVehicleSolvers` prefix flush lazily (possibly on the worker) |
| `States : ModuleStateList` (field) | direct API | `KSA/PartTree.cs:25` | kitchen-sink | `KitchenSinkLib.cs (editor refresh)` | OK | passed as `oldStates` |
| `ReinitializeDerivedValues(ModuleStateList oldStates) : void` | direct API | `KSA/PartTree.cs:189` | kitchen-sink, doh | `KitchenSinkLib.cs (editor refresh)`; `KittenSpawner.Catalog.cs:20` | OK | also a 0-arg overload |
| `Controls : (control modules)` (rev 4699, backs `Vehicle.IsControllable`) | direct API | `KSA/PartTree.cs:49` | (informational) | — | ADDITIVE | new in 4750; not consumed |

### KSA.PbrMaterialReference

Wing Walker declares GLB atlases and diffuse/normal/ORM `Texture` rows for both mounts in
`WingWalker.xml`. The beach chair has separate webbing/plastic and native `CoreSurfacesB_Material`
foil-frame meshes with a coarse picking proxy; the frame uses a wrinkled UV region from
`CoreStructuralA_Prefab_StrutOcto2HB`. Both hosts package custom GLB/PNG art; Core foil is referenced
without shipping its textures. Vertices bake KSA part space. Legacy subpart IDs/keys/order remain
stable, and both templates include the native `Capsules` editor tag. [Asset contracts and risks](wing-walker.md).
The optimized chair uses square frame sections and worn cloth maps at 256px; geometry-only export
keeps the native foil material/UV island and custom material references authoritative in XML.
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `{DiffuseReference, NormalReference, PBRMap, EmissiveMap} : DataReference<TextureReference>`; `Id` on the direct material | resolved-data/reflection | CURRENT `KSA/PbrMaterialReference.cs:12-21` | doh, free-fallin, rings, pebbles | `GameDataReference.cs`; feature material controllers | Migrated @5801 | Get() removed; follow Value, keeping unresolved links null. TexturePowerReference retired |

### KSA.PowerConsumer
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `LightIsActive : bool` (field) | direct API | `KSA/PowerConsumer.cs:28` | zippo, its-so-shiny | `ZippoSubmod.cs:161`; `ShinyPixelCell.cs:24,27` | OK | on/off toggle; rev-4681 electrical refactor didn't touch it |

### KSA.Program
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `OnDrawUiFrame(double)` | Harmony PREFIX (StarMap `[StarMapBeforeGui]`) | `KSA/Program.cs:2639` | shell + all submods (every mod) | `unscience/Mod.cs:122` | OK | StarMap-owned string hook; drives per-frame `Update`/drain |
| `OnDrawUiViewports(double)` | Harmony POSTFIX (StarMap `[StarMapAfterGui]`) | `KSA/Program.cs:2666` | shell + all submods | `unscience/Mod.cs:135` | OK | StarMap-owned string hook |
| `OnFrame(double,double)` | Harmony POSTFIX (StarMap `[StarMapAfterOnFrame]`) | `KSA/Program.cs:1986` | (available; **not** used by supermod shell) | — | OK | StarMap dispatch only |
| `OnDrawUiConsole(double)` (`private void`) | Harmony PREFIX (**string** `"OnDrawUiConsole"`) | `KSA/Program.cs:2880` @5348; called unconditionally `:2103` | unscience shell via `HiddenUiFrameHook` | `ksa-abstractions.lib/HiddenUiFrameHook.cs:28,44,47`; `unscience/Mod.cs:116-117`; `unscience/Patcher.cs:49,99` | OK @5348 | **Hidden-HUD fallback.** The two StarMap GUI targets above live inside `if (DrawUI)` in `OnFrame` (`:2093-2101`), so on F2 they are skipped and no StarMap GUI hook fires. This prefix replays `Mod.UpdateSubmods` at the same frame phase only while `Program.DrawUI` is false. Welds use the independent PrepareFrame handoff regardless of HUD visibility. Phase contract: every frame, after the UI block, before `ImGui.Render()`. Fallback anchor if renamed: `DrawFps()` (`:3008`) |
| `DrawUI : static bool` (prop) | direct API | `KSA/Program.cs:504` | HiddenUiFrameHook | `HiddenUiFrameHook.cs:40,64` | OK @5348 | gate for the fallback; flipped by `InputAction.ToggleUi` = F2 (`KSA/Input.cs:297`, handled `Program.cs:1694`) |
| `DrawProgramMenusHook() : void` (empty modding hook) | Harmony post | `KSA/Program.cs:3736` (cited `:3391` earlier) | unscience (MenuBarPatch), dont-stifle-me standalone (MenuBarPatch) | `unscience/MenuBarPatch.cs:8`; `dont-stifle-me/MenuBarPatch.cs:15` | OK | game ships as deliberate no-op; dont-stifle-me draws a `BeginMenu("Don't Stifle Me")` here |
| `ControlledVehicle : static Vehicle?` (field) | direct API | `KSA/Program.cs:254` | VehicleProvider (→ many), kitten-animations | `VehicleProvider.cs:11`; `kitten-animations.lib/KittenAvatarAccessor.cs` | OK | kitten-animations uses it only for the default automatic target mode; an explicit kitten id ignores later control changes |
| `ConsoleWindow : static ConsoleWindow` (field) | direct API | `KSA/Program.cs:246` | HotkeyGuard (→ all mods) | `HotkeyGuard.cs:38` | OK | `.IsOpen` guard (Brutal type — see section 3 Brutal) |
| `Editor : static VehicleEditor?` (field) | direct API | `KSA/Program.cs:202` | kitchen-sink, humble-arteest (VehiclePaint) | `KitchenSinkLib.cs (editor refresh)`; `PaintTargets.cs` | OK | editor-only branch; humble uses it to pick flight vs editor paint targets. Disposed+nulled in `Program.PrepareFrame` |
| `BindlessTextures : BindlessTextureLibrary` (public field) | direct API | `KSA/Program.cs:88,850` | graffiti | `graffiti.lib/DecalRenderer.cs`, `DecalTextures.cs` | OK | graffiti allocates/frees decal slots and binds the table as set 2. Constructed with `maxTextures = 1024` |
| `{EditorFlag : static bool, OffscreenTarget : static RenderTarget, RenderedViewport : static IViewport / MainViewport : static IGameViewport (`.ShaderSlot` selects `GlobalShaderBindings.DescriptorSet(int)` @5541), SetViewport(CommandBuffer) : static, PointClampedSampler : static VkSampler, Instance.ResourceFrameIndex : int, Instance.ColorFormat : readonly VkFormat}` | direct API (render seam gates + pass state) | `KSA/Program.cs:224,457,491,485,4293,469,218,222` | graffiti | `graffiti.lib/GraffitiPatches.cs`, `DecalRenderer.cs` | OK @5348 | the decal pass's editor/main-viewport identity checks + GridPass-style pass state (viewport, depth sampler, frame-ring slot, colour format). See `scope/decals.md` #2 |
| `RendererRebuildNeeded : static bool` (field) | direct API | `KSA/Program.cs:431` (consumed `PrepareFrame` :2096) | humble-arteest (VehiclePaint), free-fallin (Full Canopy) | `VehiclePaintShaders.cs`; `CanopyProjectionShaders.cs` | OK | game's **deferred** full-renderer rebuild flag — the safe way for a mod to force shader/pipeline recompilation (same path a graphics-setting change takes) |
| `MainViewport : static IGameViewport { get; }` (= `ViewportRegistry.MainViewport`) | direct API | `KSA/Program.cs:485` | kitchen-sink, graffiti, hot-pursuit | `DecalPicker.cs`; `DecalRenderer.cs`; `hot-pursuit.lib/HotPursuitPicker.cs`, `HotPursuitPose.cs` | OK @5402 | Hot Pursuit uses it only as the reference ego frame/picking viewport, never as the output target. |
| `FindNearbyCelestial(Camera) : static Celestial?` | direct API | `KSA/Program.cs:5037` | hot-pursuit | `hot-pursuit.lib/HotPursuitCelestialState.cs` | OK @5402 | equivalent nearby-body lookup used after the mounted secondary camera writes `PositionEcl`; KSA's private `OnFrameCelestials` does not run for this camera. |
| `RenderViewport(CommandBuffer,IViewport,int) : private` | render-pass behavior | `KSA/Program.cs:4313` | hot-pursuit | stock secondary viewport path | **LIMITATION @5402** | Secondary rendering runs stars, distant spheres, vehicle/part passes, and the stock translucent path, but omits `ParticleSystem`, `VolumetricExhaustRenderer`, the main planet/ocean/cloud pipeline, part-glass, and overall-bloom passes. Engine plumes and generic particles cannot be enabled by Hot Pursuit; those game-owned passes bind main-camera targets/resources. |
| `GetMainCamera() : static Camera` | direct API | `KSA/Program.cs:632` | glass | `glass.lib/FovController.cs` | OK @5402 | Glass is explicitly main-camera scoped so it does not overwrite Hot Pursuit's independent FOVs. |
| `GetRenderCamera() : Camera` (= `RenderedViewport.GetCamera()`) | direct (render) | `KSA/Program.cs:642`, `RenderedViewport` `:491` | thug-life | `ThugLifeQuadRenderer.cs:252` | OK | **replaced `GetMainCamera()` (`:584`)** — `RenderMainPass` runs per visible viewport (main + both crew-portrait viewports), and ego space is camera-relative, so the main camera mis-transformed the portrait passes |
| `GetRenderer() : Renderer` (→ `.Device`/`.Allocator`/`.Graphics`) | direct (render) | `KSA/Program.cs:486` (cited `:450` at the 4750 baseline) | thug-life | `ThugLifeRenderManager.cs:81` | OK | Vulkan device. humble-arteest no longer needs it — the patched `FromFile` receives the device as an argument |
| `OffscreenTarget : RenderTarget` (→ `.SetupGraphicsPipeline(ref VkGraphicsPipelineCreateInfo)`) | direct (render-pass) | `KSA/Program.cs:457` | thug-life | `ThugLifeQuadRenderer.cs:152` | OK | replaced `OffScreenPass`/`RenderPassState` @5261 (dynamic rendering). ⚠ **null until `BuildRenderTargets()` (`Program.cs:970` @5402), which runs after `ModLibrary.LoadAll()` (`:942`) — i.e. after `[StarMapAllModsLoaded]`; the mod's pipeline build is lazy for exactly this reason** |
| `SetViewport(CommandBuffer)` | direct (render) | `KSA/Program.cs:4293` | thug-life | `ThugLifeQuadRenderer.cs:264` | OK | sizes to `RenderedViewport` |
| `PrepareFrame(double currentPlayerTime, double dtPlayer)` (private instance method) | **Harmony transpiler** | `KSA/Program.cs:2275` @5638 | scene saves, garrys-torch, dent-wizard, godzilla, iron-man | `PhysicsFrameHook.cs:50` (installation), `:132` (validation) | Ordering corrected in October 25 follow-up; native retest pending | Wraps one GetJobSimStep call after ApplyOrbit/Vehicle/ClothSolvers and before ExecuteNextCloth/Vehicle/OrbitSolvers; unique ordered calls required. Validates before preexisting foreign call wrappers; failed installation removes only our transpiler. Preserves labels/exception blocks and returned step. |
| `Instance : static (singleton)` | reflection (private) | `KSA/Program.cs:371` | war-paint (DOH/Humble migrate) | `MaterialSystemAccessor.cs:54,57`; `war-paint.lib/Materials/MaterialSystemAccessor.cs` | OK | render-systems root |
| `MaterialSystem : GpuMaterialSystem` (field) | reflection-field | `KSA/Program.cs:94` | war-paint | `MaterialSystemAccessor.cs:64`; `war-paint.lib/Materials/MaterialSystemAccessor.cs` | OK | |
| `SuperMeshRenderSystem` (field) → `.TextureSystem : GpuTextureSystem` | reflection-field | `KSA/Program.cs:96`; `KSA/SuperMeshRenderSystem.cs:39` | doh | `MaterialSystemAccessor.cs:88,91,94` | OK | |
| `CharacterRenderSystem` (field) | reflection-field | `KSA/Program.cs` (`KSA/CharacterRenderSystem.cs:7`) | doh | `MaterialFactory.cs:495-528` | OK | |
| `SwapSystem(SystemTemplate) : SystemSwapResult` (5916) | Harmony PREFIX+POSTFIX+FINALIZER | `KSA/Program.cs:1905` | scene saves (all participants) | `ksa-abstractions.lib/Persistence/NativeSaveHooks.SystemSwap.cs` (`ResetBeforeSwap`/`AfterSwap`/`FinishedSwap`) | OK @5949 | Only caller `SaveSystemSwap.OnFrame` (after `ImGui.Render`). Prefix resets at a `JobSystems.WaitAll` boundary before `DestroyAllVehicles`/`DestroyAllPhysicsBubbles`/renderer disposal; `WontFit` (restart into the save's system) drops the continuation |

### KSA.SaveSystemSwap
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `RequestLoad(string saveName, string savedSystemId, Action apply) : static SystemSwapRequest` (5916) | Harmony PREFIX (`ref Action apply`) + POSTFIX (`savedSystemId`, `__result`) | `KSA/SaveSystemSwap.cs:13` | scene saves | `NativeSaveHooks.SystemSwap.cs` (`WrapApply`/`RecordRequest`) | OK @5949 | **Parameter names are Harmony bindings** (§4). Only caller `UncompressedSave.Load` (`:88`); a queued switch keeps the Unscience load transaction open until the wrapped `ApplyLoaded` returns |
| `PlanLoad(string) : static SaveLoadPlan` | direct API | `KSA/SaveSystemSwap.cs:100` | native save preflight | `ksa-abstractions.lib/Persistence/NativeSavePreflight.cs` (`ValidateGlobals`) | OK @5949 | Preflight accepts exactly `Load`/`LoadIntoRunning`, as native deserializes in place |

### KSA.RocketCore
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `PlumbedCore.{ResourceManager, DesiredMix, FeedConnectors}` (`core is PlumbedCore`) | direct API | `KSA/PlumbedCore.cs:19,44` @5638 | blinky | `BlinkySubmod.cs`; `LcdGridBuilder.cs`; `FuelAnchorFinder.cs:48`; `RocketFeedCheck.cs` | CHANGED | rev 5487 moved tank-fed draw from `Combustor` to the new `PlumbedCore` base (also `ThermalCore`, `AntimatterRamCore`; `GasGeneratorCore` since 5925); feed check, diagnose and fuel-anchor mix |
| `EngineController.Rockets` → abstract `Rocket.Cores : ReadOnlySpan<RocketCore>` (5936; `Rocket.Core` field removed); `GasGeneratorRocket.UpdatePropellantAvailability` | direct API / behaviour | `KSA/Rocket.cs:18`; `KSA/GasGeneratorRocket.cs:30-44,174-179` | blinky diagnostics | `blinky.lib/RocketFeedCheck.cs`; `BlinkySubmod.cs` (`ControllerCores`) | OK @5949 | A gas-generator rocket needs both cores fed; `RocketFeedCheck` counts a controller/pixel as fed only when one rocket has every tank-fed core reaching a tank |

### KSA.SerializedCollection<T>
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `GetList() : List<T>` | reflection-method (string "GetList") | `KSA/SerializedCollection.cs:42` | doh | `KittenSpawner.Catalog.cs:97` | OK | on `ModLibrary.AllParts`/`AllCharacters` |
| `Find(KeyHash) : T` | reflection-method | `KSA/SerializedCollection.cs:37` | doh | `KittenSpawner.Catalog.cs:72` | OK | `"KittenBackPackPart"` |

### KSA.SerializedId
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Id : string { get; set; }` (base of PartTemplate, GaugeCanvas) | direct API | `KSA/SerializedId.cs:13` |  | `LayoutManager.cs:119`; `GarrysTorchSubmod.cs:188` | OK | layout key / template id |

### KSA.SimStep
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Universe.GetJobSimStep(double) : SimStep` → `SimStep.PreviousTime : UniverseTime` | direct API + call-site replacement | `KSA/Universe.cs:2322`; `KSA/SimStep.cs:5` | garrys-torch | `PhysicsFrameHook.cs` → `WeldEngine.cs` | OK @5402 | Step start is the committed state time; do not stamp NextTime at the pre-solver handoff. |
| `SimStep` (param of `ExecuteNextVehicleSolvers`) | Harmony arg type | `KSA/Universe.cs:1775` | eternal-flame, kiwis-marbles | (solver prefixes) | OK | prefixes ignore it (parameterless / by-name `dtPlayer` only) |




### KSA.StaticMeshRenderable
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Draw(ViewHandle view)` | direct API + IL call anchor | NEW `KSA/StaticMeshRenderable.cs:56` | war-paint (visor) | `KittenVisorPatches.DrawVisor` | **CHANGED @5482** | rev 5474 per-view mesh buckets (`RenderCore.Systems.ViewHandle`); normal draw when shown, all passes for that view omitted when hidden |
| `MaterialIndices : protected int[]` | reflection-field | `KSA/StaticMeshRenderable.cs:31` | doh | `KittenSpawner.Materials.cs:39-59,186-199` | OK | helmet/visor/mmu mesh handle swap |

### KSA.SubstanceLibrary
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `TryGetCombustionProcess(KeyHash)` + `KeyHash.Make` | direct API | `KSA/SubstanceLibrary.cs:122` | doh | `KittenSpawner.cs:281` | OK | `"MMH_NTO_1.6"` |
| `AllReactions() : static ReadOnlySpan<Reaction>` · `TryGetReaction(KeyHash) : static Reaction?` | direct API (read-only) | `KSA/SubstanceLibrary.cs:62,218` | doh | `doh.lib/Spawning/KittenSpawner.Catalog.cs:44` (`TryGetReaction`) | OK | doh resolves its backpack propellant reaction (`AllReactions` was parts-now-only, retired @5638) |
| `KeyHash.Make(ReadOnlySpan<char>) : static KeyHash` | direct API | `KSA/KeyHash.cs:15` | doh | `doh.lib/Spawning/KittenSpawner.Catalog.cs:44,75` | OK | **lowercases its input** |

### KSA.SuperMeshRenderSystem
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `RenderMainPass(IViewport viewport, CommandBuffer commandBuffer)` | Harmony post (render-pass) | NEW `KSA/SuperMeshRenderSystem.cs:364` | thug-life | `thug-life.lib/ThugLifeRenderPatches.cs:19-21,44` | CHANGED @5482 (compatible) | records quad draws into offscreen MSAA pass; called 3× from Program |

### KSA.Tank
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Tank` (type, `Get<Tank>()`) · `HoldableSubsetOf(ReactantMix) : ReactantMix?` | direct API | `KSA/Tank.cs:790` @5638 | blinky | `FuelAnchorFinder.cs:62,79` | NEW @5638 | fuel anchors must hold a reactant of the pixel engine mix; magnetic traps (`IsMagneticTrap`, antimatter only) are skipped |
| `ConfigureFor(IReactantMix)` | direct API | `KSA/Tank.cs:382` | doh | `KittenSpawner.Catalog.cs:27` | OK | backpack propellant |

### KSA.Transform3D
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| ~~`PositionEcl : double3 { get; set; }` (virtual)~~ | direct API (write) | `KSA/Transform3D.cs:15` | ~~camera-controller-override~~ | — | **RETIRED 2026-11-30** | camera moved only via `Camera.PositionCce` now |
| `LocalRotation : doubleQuat` (field) | direct API (read/write) | `KSA/Transform3D.cs:13` | camera-controller-override | `Game/CameraRig.cs` (`Capture`/`Apply`) | OK @5949 | camera orientation read at Play/capture, written every playback frame |

### KSA.InputEvents (DOH native kill, 5801)
| Member | Kind | Decomp path | Used by | Mod code | Status | Contract |
|---|---|---|---|---|---|---|
| `VehicleDestroyBuffer.Get/Add`; `VehicleDestroyData.Vehicle/Recovered` | direct API | CURRENT `KSA/InputEvents.cs:634-700,1078,1197` | doh | `KittenSpawner.Lifetime.cs:11-24` | Verified @5801 | Recovered=false requests native Kill/Abandoned; dispatch after applied results, before RefreshVehiclesInFrame; no mod physics hook, death-cause patch or persisted custom enum |

### KSA.Universe
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `ExecuteNextVehicleSolvers(double dtPlayer, SimStep simStep) : static void` | Harmony pre (Priority.First) | `KSA/Universe.cs:1775` | eternal-flame, kiwis-marbles | `unscience/Patcher.cs` (`EternalFlamePatches`, `KiwisMarblesPatches`); `kiwis-marbles.lib/KiwisMarblesPatches.cs` | OK | single overload → by-name `nameof`/`dtPlayer` resolution safe; kiwis-marbles depends on `PrepareFrame` ordering (Apply*Solvers before, ExecuteNextOrbitSolvers after) |
| `CurrentSystem : static CelestialSystem? { get; private set; }` | direct API | `KSA/Universe.cs:92` | VehicleProvider/CelestialProvider (→ ~all feature mods) | `VehicleProvider.cs:15`; `CelestialProvider.cs:11` | OK | enumeration root |
| `GetJobSimStep(double) : SimStep` | direct API / transpiler seam | `KSA/Universe.cs:2322` | garrys-torch | `PhysicsFrameHook.cs` | OK @5402 | Original call is wrapped once in PrepareFrame; returns unchanged step after welding. |

### KSA.Vehicle
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `SetSeatCrew(IVASeat,KeyHash,string,bool): static CrewSeatResult` | direct API | `KSA/Vehicle.cs:879-913` @5801 | wing-walker | `WingWalkerPatches.Editor.cs:49-50`; `WingWalkerPatches.Boarding.cs` | OK @5801 | Editor guard clears with zero hash through native roster/mission release; boarding retains exact-seat assignment. |
| `Vehicle` (type) | direct API | `KSA/Vehicle.cs:28` | VehicleProvider (→ ~all) | `VehicleProvider.cs:11` | OK | `OfType<Vehicle>()` |
| `Parts : PartTree` (field) | direct API | `KSA/Vehicle.cs:264` | PartHelpers (→ many), eternal-flame, blinky, its-so-shiny | `PartHelpers.cs:13`; `EternalFlameLib.cs:128`; `LcdGridBuilder.cs:37` | OK | get+set (blinky swaps tree) |
| `Id` (inherited Astronomical.Id) | direct API | `KSA/Astronomical.cs:85` | (see KSA.Astronomical) | — | OK | |
| `RefillConsumables() : void` | direct API | `KSA/Vehicle.cs:2300` | eternal-flame | `EternalFlameLib.cs:80` | OK | fuel/resource refill |
| `AddVolumetricExhaustInstances(Camera, VolumetricExhaustRenderer, double frameDeltaTime) : void` | **Harmony postfix** `(Vehicle __instance, Camera camera, VolumetricExhaustRenderer renderer, double frameDeltaTime)` | `KSA/Vehicle.cs:5518` | pyro | `pyro.lib/PyroPatches.cs` | Migrated @5438 | Exact three-parameter binding. Pyro directly submits standalone plumes while native engine plumes retain their pending hierarchy grouping. |
| `PosAsmbToBody(double3) : double3` · `Body2Cce : doubleQuat` | direct API | `KSA/Vehicle.cs:1218,374` | pyro | `pyro.lib/PlumeEmitter.cs:73-74` | OK @5348 | same chain as `RocketNozzleState.AddExhaustInstance` |
| `GetMatrixAsmb2Ego(Camera) : double4x4` · `BoundingSphereRadiusBody : double` · `static ComputeEnu2Cce(double3, doubleQuat) : doubleQuat?` | direct API | `KSA/Vehicle.cs` | graffiti, hot-pursuit | `graffiti.lib/DecalPicker.cs`, `DecalAnchors.cs`; `hot-pursuit.lib/HotPursuitPicker.cs`, `HotPursuitPose.cs` | OK @5402 | raycast broad-phase + sub-part transform root; ENU helper is graffiti-only |
| `Teleport(Orbit?, doubleQuat?, double3?) : void` | direct API | `KSA/Vehicle.cs:2209` | garrys-torch, doh (KittenEva) | `WeldEngine.cs`; `KittenSpawner.cs` | OK @5402 | Removes source from physics bubble; garrys-torch must run after completed module-state results commit and before next-step snapshots. |
| `UpdatePerFrameData() : override void` | direct API | `KSA/Vehicle.cs:1972` | garrys-torch, doh | `WeldEngine.cs:130`; `KittenSpawner.cs:225` | OK | refresh caches post-teleport |
| `UpdateVehicleConfiguration() : void` | direct API | `KSA/Vehicle.cs:1263` | blinky, its-so-shiny | `LcdGridBuilder.cs:149`; `ShinyGridBuilder.cs:98` | OK | |
| `UpdateAfterPartTreeModification() : void` | direct API | `KSA/Vehicle.cs:1881` | godzilla | `godzilla.lib/VesselScaleSnapshot.cs:146` | OK | Recompute mass/aero/CoM when restoring nominal physics scale; former Kitchen Sink Flexo consumer removed. |
| `Parent : IParentBody => Orbit.Parent` | direct API | `KSA/Vehicle.cs:332` | garrys-torch, doh | `WeldEngine.cs:19`; `KittenSpawner.Positioning.cs:45` | OK | |
| `Orbit : Orbit => Patch.Orbit` | direct API | `KSA/Vehicle.cs:330` | garrys-torch | `WeldEngine.cs:126` | OK | |
| `GetPositionCci() : double3` | direct API | `KSA/Vehicle.cs:1949` | garrys-torch | `WeldEngine.cs:28` | OK | (concrete; cf. `IOrbiter.GetPositionCci`) |
| `GetVelocityCci() : double3` | direct API | `KSA/Vehicle.cs:1897` | garrys-torch | `WeldEngine.cs:29` | OK | |
| `GetBody2Cci() : doubleQuat` | direct API | `KSA/Vehicle.cs:2242` | garrys-torch | `WeldEngine.cs:30,90` | OK | |
| `GetAsmb2Cci() : doubleQuat` | direct API | `KSA/Vehicle.cs:2247` | doh | `KittenSpawner.Positioning.cs:32` | OK | spawn positioning |
| `CenterOfMassAsmb : double3` (field) | direct API | `KSA/Vehicle.cs:510` | garrys-torch | `WeldEngine.cs:58` | OK | part-anchor offset base |
| `BodyRates : double3` (field) | direct API | `KSA/Vehicle.cs:458` | garrys-torch, doh | `WeldEngine.cs:85`; `KittenSpawner.Positioning.cs:44` | OK | NaN-guarded by mod |
| `Body2Cce : doubleQuat` (field) | direct API | `KSA/Vehicle.cs:423` | i-feel-seen, doh | `IFeelSeenPatches.cs:59`; `KittenSpawner.Positioning.cs:43` | OK | |
| `Asmb2Ego : doubleQuat` | direct (render) | `KSA/Vehicle.cs` | thug-life | `ThugLifeQuadRenderer.cs:283` | OK | |
| `GetMatrixAsmb2Ego(Camera) : double4x4` | direct API | `KSA/Vehicle.cs:833` | i-feel-seen, thug-life | `IFeelSeenPatches.cs:69`; `ThugLifeQuadRenderer.cs:281` | OK | |
| `GetWorldMatrix(Camera) : float4x4?` | Harmony pre + reflection-method (string) | `KSA/Vehicle.cs:2772` | i-feel-seen | `IFeelSeenPatches.cs:27,30` | OK | string-resolved; non-virtual |
| `UpdateRenderData(Viewport, int) : virtual void` | Harmony pre + reflection-method (string) | `KSA/Vehicle.cs:2785` | i-feel-seen | `IFeelSeenPatches.cs:28,31` | OK | string-resolved; `KittenEva` overrides (`KittenEva.cs:62`) |
| `IsEditedVehicle : bool` | direct API | `KSA/Vehicle.cs:356` | i-feel-seen | `IFeelSeenPatches.cs:70` | OK | |
| `FlightComputer` (see KSA.FlightComputer) | direct API | `KSA/Vehicle.cs:415` | blinky (debug) | — | OK | |
| `GetManualThrottle()` | direct API (debug) | `KSA/Vehicle.cs:822` | blinky | `BlinkySubmod.cs:586-587` | OK | diagnose button only |
| `SetEnum(Enum?) : void` | direct API | `KSA/Vehicle.cs:4838` | blinky | `BlinkyGridManager.cs:258` | OK | `VehicleEngine` branch → private `SetAction` (`Vehicle.cs:4912`) |
| `Dispose(bool endMission)` | indirect native lifecycle | CURRENT `KSA/Vehicle.cs:4459` | doh | `KittenSpawner.Lifetime.cs:20` (native input) | Native-owned @5801 | KSA calls disposal before refreshing the frame list; DOH no longer disposes live kittens or deletes them on unload |
| `IsControllable : virtual bool` (rev 4699) | direct API | `KSA/Vehicle.cs:526` | (informational — not consumed) | — | ADDITIVE | new; gates control on a Control Module |

### KSA.VehicleEditingSpace
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Parts : PartTree?` (field) | direct API | `KSA/VehicleEditingSpace.cs:16` (cited `:14` at the 4750 baseline) | kitchen-sink | `KitchenSinkLib.cs (editor refresh)` | OK | null-guarded |

### KSA.VehicleEditor
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `OnMouseButton(GlfwWindow,GlfwMouseButton,GlfwButtonAction,GlfwModifier): bool` | Harmony prefix/postfix | `KSA/VehicleEditor.cs:3981` @5801 | wing-walker | `WingWalkerPatches.cs:48-50`; `WingWalkerPatches.Editor.cs:8-25` | NEW consumer @5801 | Compare actual selection/grab/gizmo transitions; hovered/ignored events keep crew. No retained selection state. |
| `Selected`, `Highlighted`, `GizmoGrabbed`, `ExistingVehicle`, `EditingSpace`, `UnattachedPartTrees` | direct fields | `KSA/VehicleEditor.cs:654-662,692,806` @5801 | wing-walker (also existing editor consumers below) | `WingWalkerPatches.Editor.cs:10-24,38-50` | NEW consumer @5801 | Resolve exact subtree/tree ownership and existing vehicle ID/launch status; never use controlled vehicle fallback. |
| `SyncHistoryBeforeEditFor(PartTree)` / `MarkHistoryStepFor(PartTree,EditorHistoryAction,LString?)` | direct static APIs | `KSA/VehicleEditor.cs:8001-8031` @5801 | wing-walker | `WingWalkerPatches.Editor.cs:48,53` | NEW consumer @5801 | Capture baseline before unassignment and mark PartSettings afterward. Native commits defer while grabbed. Compile-only Brutal.Localization label dependency. |
| `EditingSpace : VehicleEditingSpace` (field) | direct API | `KSA/VehicleEditor.cs:407` (cited `:334` at the 4750 baseline) | kitchen-sink | `KitchenSinkLib.cs (editor refresh)` | OK | |
| `ScaleBoundsFor(Part) : private static (double Min, double Max)` | Harmony postfix (by-name) | `KSA/VehicleEditor.cs:3877` | dont-stifle-me | `EditorScalePatches.cs:56,89` | OK (**new @5348**) | rewrites `__result` to `(1e-6, +inf)` when clamp removal is on; the only place the 0.5x–2x clamp is expressed |
| `UpdateSelectedScale(ref readonly double4x4, Viewport) : private void` | Harmony prefix (by-name) | `KSA/VehicleEditor.cs:3841` | dont-stifle-me | `EditorScalePatches.cs:58,124` | OK (**new @5348**) | skipped (returns false) when per-axis scaling is on; prefix binds `matrixVehicleAsmb2Ego` by name |
| `UpdateScaleGizmo(ref readonly double4x4, doubleQuat, Viewport, double) : public void` | Harmony postfix (by-name) | `KSA/VehicleEditor.cs:3614` | dont-stifle-me | `EditorScalePatches.cs:60,113` | OK | per-frame drag-session reset on `!GizmoGrabbed` |
| `QuantizeScale(Part, double rawScale) : private static double` | Harmony prefix (by-name) + `AccessTools.MethodDelegate` | `KSA/VehicleEditor.cs:3907` | dont-stifle-me | `EditorScalePatches.cs:48,52,62,103` | OK (**new @5348**) | prefix bypasses 0.25 m snapping when `Snap` is off (`rawScale` bound by name); delegate is what the per-axis drag calls |
| `ForEachPartWithSymmetry(Part, Action<Part>) : private static void` | reflection → `AccessTools.MethodDelegate` | `KSA/VehicleEditor.cs:3881` | dont-stifle-me | `EditorScalePatches.cs:50,54` | OK (**new @5348**) | reused so per-axis drags propagate to symmetry siblings like stock |
| `Selected`, `HighlightedGizmoSegmentIndex`, `ScaleGizmo`, `CursorPositionScreen{,LastFrame}`, `GizmoGrabbed` (public fields) | direct API | `KSA/VehicleEditor.cs:551,579,573,681,683,581` | dont-stifle-me | `PerAxisScaleDrag.cs:32-43` | OK | 🔶 segment index→axis `0/1/2 = X/Y/Z` invariant of `ScaleGizmo`'s 3-segment ctor (`:1179`) |
| `DrawParachuteSection(Part, ReadOnlySpan<Parachute>) : private void` | Harmony prefix (by-name) | `KSA/VehicleEditor.cs:1932` | dont-stifle-me | `EditorValueLimitPatches.cs:29-35,73-83` | OK (**new consumer @5402**) | expands the selected subtree's runtime chute diameter bounds to 2–1000 m immediately before the stock slider reads them; patch binds only `part`, not the byref-like span |

### KSA.Parachute / ChuteTuning
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Parachute.SetDiameter(float) : void` | Harmony prefix (typed signature) | `KSA/Parachute.cs:369` | dont-stifle-me | `EditorValueLimitPatches.cs:31-37,85-92` | OK (**new consumer @5402**) | expands every chute on the part before stock `ChuteTuning.ClampDiameter`, keeping multi-canopy and editor-symmetry counterparts consistent |
| `Parachute.Tuning`; `ChuteTuning.{DiameterM, MinDiameterM, MaxDiameterM, ClampDiameter(float)}` | direct API | `KSA/Parachute.cs:140`; `KSA/ChuteTuning.cs:5,33-35,61` | dont-stifle-me | `EditorValueLimitPatches.cs:63-70,94-106` | OK (**new consumer @5402**) | original per-instance bounds are saved, changed to 2 / 1000 while enabled, and restored on toggle-off or unload; chosen diameter is preserved |

### KSA.VehicleEngine
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `VehicleEngine : enum byte { MainIgnite, MainShutdown }` | enum | `KSA/VehicleEngine.cs:3-6` | blinky | `BlinkyGridManager.cs:258` | OK | both members present |

### KSA.IViewport / KSA.IGameViewport (replaced `KSA.Viewport` @5402)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 5402 | Notes |
|---|---|---|---|---|---|---|
| `Mode : CameraMode { get; }` (property) | Retired helper read | `KSA/IViewport.cs:29` | — (was IvaForceRender) | Removed | RETIRED @5801 | The helper no longer has an editor/viewport branch. |
| `GetCamera() : Camera` | direct API | `KSA/IViewport.cs:51` | i-feel-seen, dont-stifle-me, hot-pursuit | `IFeelSeenPatches.cs`; `PerAxisScaleDrag.cs`; `hot-pursuit.lib/HotPursuitPose.cs` | OK @5402 | Hot Pursuit uses main as its reference camera. |
| `Size : int2 { get; }` · `ShaderSlot : int { get; }` (was `Viewport.Index`) | direct API | `KSA/IViewport.cs:41,13` | graffiti | `DecalRenderer.cs:402` | OK (retyped) | slots come from `ViewportRegistry`'s pool (max 8); the per-viewport UBOs are now sized for 8 slots (rev 5401 stride fix, `GlobalShaderBindings.cs:94,217`) |
| `IViewport` (param of `UpdateRenderData`/`AddInstance`/`OnFrame`/`UpdateSelectedScale`/render prefixes) | Harmony arg type | `KSA/IViewport.cs:9` | blinky, its-so-shiny, i-feel-seen, humble-arteest, dont-stifle-me, camera-controller-override, pyro | (render/editor prefixes) | **CHANGED @5402** (fixed) | every game method that took `Viewport` now takes `IViewport`; all remain single overloads, so by-name `AccessTools.Method` still resolves. Prefixes that name the param declare `IViewport` |
| `ViewportOptionFlags.RenderPartModels` / `UseRaytracing` gates | new gating | `KSA/ViewportOptionFlags.cs`; `PartModel.cs:410-415` | humble-arteest | `VehiclePaintPatches.cs` | ADDITIVE | `AddInstance` early-returns for viewports without `RenderPartModels`; every game-created viewport has it (`ViewportPresets.cs`), so dormant |

### KSA.ViewportRegistry / KSA.IGameViewport / KSA.IViewportOwner
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 5402 | Notes |
|---|---|---|---|---|---|---|
| `MAX_VIEWPORTS = 8`; allocation sealed after boot; four `ViewportType.Secondary` instances | direct API + standing capacity invariant | `KSA/ViewportRegistry.cs:18,72-94`; `KSA/Program.cs:948-962` | hot-pursuit | `hot-pursuit.lib/HotPursuitSubmod.cs` | OK @5402 | Main + thumbnail + 4 secondary + 2 portraits fill all slots. New allocation is impossible after `SealAllocation`; leases are the supported surface. |
| `AvailableSecondaryCount`; `TryClaimSecondaryViewport(IViewportOwner,out IGameViewport)`; `TryGetOwned`; `ReleaseSecondaryViewport(IViewportOwner)` | direct API | `KSA/ViewportRegistry.cs:54,181,213,246` | hot-pursuit | `HotPursuitSubmod.cs` | OK @5402 | Shared with Add Camera and docking cameras. Claim/release resets viewport defaults; closing stock `DrawImGui` releases the lease. |
| `IGameViewport.{BaseCamera,SetName,SetCameraMode,DrawImGui}` + inherited visibility/resize APIs | direct API | `KSA/IGameViewport.cs`; `KSA/IViewport.cs`; `KSA/GameViewport.cs:193` | hot-pursuit | `HotPursuitSubmod.cs`, `.Ui.cs` | OK @5402 | Uses KSA-owned targets, texture, window and renderer; no custom GPU resources. |
| `IViewportOwner` empty marker | direct API | `KSA/IViewportOwner.cs` | hot-pursuit | `HotPursuitCamera.cs` | OK @5402 | One stable owner object per camera entry keys the registry ownership map by reference identity. |

### KSA.FixedController
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 5402 | Notes |
|---|---|---|---|---|---|---|
| `OnFrame(IViewport,double)` | Harmony selective prefix | `KSA/FixedController.cs:22` | hot-pursuit | `hot-pursuit.lib/HotPursuitPatches.cs` | OK @5402 | Keystone same-frame seam: returns false only for a currently owned viewport after applying/retaining its mounted pose; caller `GameViewport.OnFrame` then immediately runs `Camera.OnFrame`. |

### KSA.VolumetricExhaustTemplate
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `Get(string id) : static VolumetricExhaustTemplate?` | direct API (read-only) | `KSA/VolumetricExhaustTemplate.cs:50` | pyro | `pyro.lib/PlumeTemplates.cs:38,51` | OK | plume template lookup |
| `References : internal static SerializedCollection<VolumetricExhaustTemplate>` → `.GetList()` | **reflection-field (INTERNAL, string)** | `KSA/VolumetricExhaustTemplate.cs:38` | pyro | `pyro.lib/PlumeTemplates.cs:46` | OK @5348 | lists template ids for the combos; **falls back to the current stock ids** if missing |
| `Absorption` / `Emission` / `Noise` / `LengthWeights` / `Quality` (fields) + their `DoubleReference.Value`, `BoolReference.Value`, `ColorGradient.Color0..3 : ColorRgbReference`, `Flow.MachDiamonds.*`, `Quality.VolumetricVesselShadows` | direct API (read **and write**) | `KSA/VolumetricExhaustTemplate.cs:12-27`; `KSA/Absorption.cs`, `Emission.cs`, `Noise.cs`, `LengthWeights.cs`, `Quality.cs`, `MachDiamonds.cs`, `ColorGradient.cs` | pyro | `pyro.lib/PyroSubmod.TemplateUi.cs`; `PlumeEmitter.cs:85`; `PlumePhysics.cs:102-105` | OK @5348 | shared-template editor (same writes as the game's `VolumetricExhaustRenderer.OnDrawUi`); GPU `ExhaustTemplateData` buffer is rebuilt from these **every frame** in `Render()` (`VolumetricExhaustRenderer.cs:1236-1243`) |

### KSA.VolumetricExhaustRenderer
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `VolumetricExhaustRenderer` (type; Harmony arg) | Harmony arg type | `KSA/VolumetricExhaustRenderer.cs:20` | pyro | `PyroPatches.cs:36` | OK @5348 | lib references `Brutal.Vulkan*` + `BepuUtilities` so the type resolves |
| `AddInstance(VolumetricExhaustInstance, in ExhaustBendTarget, in ExhaustAxialFade, in ExhaustDiamondFade) : ExhaustSubmission` | direct API | `KSA/VolumetricExhaustRenderer.cs:806` | pyro | `PlumeEmitter.cs` | Migrated @5438 | Native final geometry/fade initialization; independent direct submission preserves stock grouping. |
| `AddInstance(ExhaustInstance, int) : int` | scoped Harmony prefix | `KSA/VolumetricExhaustRenderer.cs:759` | pyro | `PyroPatches.cs` | Added @5438 | Final appearance adjustment only within Pyro submission scope; no shared-template writes. |
| `Disabled : bool` | direct API | `KSA/VolumetricExhaustRenderer.cs:352` | pyro | `pyro.lib/PyroSubmod.cs:75` | OK @5348 | `_maxInstanceCount == 0` (exhausts off in settings) |

### KSA.VolumetricExhaustInstance / KSA.VolumetricExhaustReference / KSA.ExhaustInstance
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `VolumetricExhaustReference { Id }` + `Load() : void` + `Template` | direct API | `KSA/VolumetricExhaustReference.cs` | pyro | `pyro.lib/PlumeTemplates.cs:55-59` | OK @5348 | `Load()` resolves `_template` via `VolumetricExhaustTemplate.Get(Id)` — no reflection needed |
| `new VolumetricExhaustInstance(VolumetricExhaustReference)` · `Template` · `LastPlumeData` (public field) | direct API | `KSA/VolumetricExhaustInstance.cs:75` | pyro | `PlumeTemplates.cs:59`; `PlumeEmitter.cs:43` | OK @5348 | one per plume — owns the 4-slot startup/shutdown pulse tracker |
| `UpdateState(double,bool,double,in GasProperties,in GasConditions,float,float3,float3,float3,float3,float,float3,float) : void`; `IsLive` | direct API | `KSA/VolumetricExhaustInstance.cs:111` | pyro | `PlumeEmitter.cs` | Migrated @5438 | Complete gas/emitter/rest/air inputs; retain LastPlumeData while inactive for shutdown tails. |
| `OnSettingsChanged() : void` | direct API | `KSA/VolumetricExhaustInstance.cs` | pyro | `pyro.lib/TemplateRefresher.cs:20,42` | OK @5348 | re-reads template into `_shaderData` after a Template Editor edit |
| `_shaderData : private ExhaustInstance` | retired reflection | `KSA/VolumetricExhaustInstance.cs` | none (formerly pyro) | `PlumeEmitter.cs` | Retired @5438 | Field survives but native AddInstanceCore overwrites appearance; use scoped final-submission seam. |
| `ExhaustInstance.absorptionDensity` / `.refractionIntensity` (fields) | direct API (struct layout) | `KSA/ExhaustInstance.cs` | pyro | `PlumeEmitter.cs:86-87` | OK @5348 | ⚠ **layout drift** @5348: colours/noise/brightness moved OUT of this struct into `ExhaustTemplateData` (per-template buffer indexed by `templateIndex`) — that is why per-plume colour is not offered |
| `PlumeData.Compute(in GasProperties,in GasConditions,float,float,float,float,float,float,float,float,float)` | direct API | `KSA/PlumeData.cs:80` | pyro | `PlumePhysics.cs` | Migrated @5438 | Native computation fills StagnationPressure/CoreVelocity/MassFlow; removed InletTemperature no longer initialized. |

### KSA.GasProperties / KSA.GasConditions / KSA.RocketDesign (plume maths)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `GasProperties { Gamma, SpecificGasConstant }` · `ComputeSpeedOfSound(float)` · `ComputeSupersonicExpansionPressureAngle(float,float)` · `ComputeSupersonicExpansionPressureMach(float,float)` · `ComputePrandtlMeyer(float)` | direct API | `KSA/GasProperties.cs` | pyro | `pyro.lib/PlumePhysics.cs:30-83` | OK @5348 | mirrors `RocketNozzle.UpdatePlumeData` (`KSA/RocketNozzle.cs`) |
| `GasConditions { Pressure, Temperature }` · `ComputeDensity(GasProperties)` | direct API | `KSA/GasConditions.cs` | pyro | `PlumePhysics.cs:37-42,89` | OK @5348 | pressures in **Pa** (game-internal unit) |
| `RocketDesign.SolveMachNumberFromAreaRatio(GasProperties, double) : static float` · `ComputeAreaRatioFromMachNumber(double, double) : static double` | direct API | `KSA/RocketDesign.cs:168,187` | pyro | `PlumePhysics.cs:33,61` | OK @5348 | exit Mach from (exit/throat)² ; Mach-disk area ratio |
| `Universe.GetElapsedSeconds()` · `Universe.GetSimulationSpeed()` | direct API | `KSA/Universe.cs:2054,1334` | pyro | `pyro.lib/PyroSubmod.cs:77-78` | OK @5348 | same time source as `RocketNozzleState.AddExhaustInstance` / `Vehicle.AddVolumetricExhaustInstances` |
| `PartTree.RocketNozzles.ModulesAndAllStates` (enumerator: `.FxState.VolumetricExhaust`, `.Module.RecomputeGasVisibilityDensity(in …)`) | direct API | `KSA/Vehicle.cs:5310` (game's own use); `KSA/RocketNozzle.cs:182` | pyro | `pyro.lib/TemplateRefresher.cs:36-43` | OK @5348 | pushes Template Editor edits to real engine nozzles (mirrors the debug editor's `changed` path); wrapped in try/catch |
| `ColorRgbReference(float3)` + `OnDataLoad(new Mod())` · `Value.AsFloat3` | direct API | `KSA/ColorRgbReference.cs:22,28,35` | pyro | `pyro.lib/PyroSubmod.TemplateUi.cs:123-127` | OK @5348 | identical to the game's editor colour write (`VolumetricExhaustRenderer.cs:2306-2311`) |

### KSA.Rendering (RenderTarget resolve seam — graffiti)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `RenderTarget.ResolveAttachments(CommandBuffer inCmdBuffer, bool inResolveDepth) : void` | **Harmony postfix** `(RenderTarget __instance, CommandBuffer inCmdBuffer, bool inResolveDepth)` | `KSA.Rendering/RenderTarget.cs` | graffiti | `graffiti.lib/GraffitiPatches.cs` | Migrated @5438 | Exact two-parameter binding. Skip the early color-only resolve; draw after final depth resolve before GridPass, retaining flight/main-viewport gates. Both argument names are Harmony-bound. |
| `RenderTarget.{DepthImage, ColorImage : RenderImage?, Extent}` | direct API (render) | `KSA.Rendering/RenderTarget.cs:36,38,48` | graffiti | `graffiti.lib/DecalRenderer.cs` (`RecordPass`) | OK @5348 | resolved single-sample scene depth (reverse-Z, sampled per fragment) + the colour attachment the pass draws into |
| `BarrierBatch` (span ctor, `Add`, `SubmitAndFlush`) · `ImageBarrierInfo.Presets.{DepthSampledReadF, ColorAttachmentReadWrite}` | direct API (render) | `KSA.Rendering/BarrierBatch.cs`; `KSA.Rendering/ImageBarrierInfo.cs` | graffiti | `graffiti.lib/DecalRenderer.cs` | OK @5348 | depth is moved to sampled-read and LEFT there, exactly as `GridPass` leaves it — the engine's tracked-state barriers tolerate that |
| `RenderingPresets.{ReverseZDepthStencil.NoDepthTest, BlendState.BlendColorAlphaOver}` | direct API (render) | `KSA/RenderingPresets.cs` | graffiti | `graffiti.lib/DecalRenderer.cs` | OK @5348 | no depth attachment at all — occlusion is per-fragment from the sampled depth; alpha-over composite |

### RenderCore.* (game-side render layer)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `RenderTechnique.CreateShaderStages(Device, Span<ShaderReference>, Span<VkSpecializationInfo>=default)` | direct (render) | `RenderCore/RenderTechnique.cs:37` | thug-life | `ThugLifeQuadRenderer.cs:117` | OK | |
| `ShaderModuleUtils.FromFile(Device, string filePath, out VkShaderStageFlags shaderStage, CompileOptions? options)` | **Harmony pre** (humble-arteest, free-fallin) | `RenderCore/ShaderModuleUtils.cs:115` | humble-arteest (VehiclePaint), free-fallin (Full Canopy) | `VehiclePaintPatches.cs` / `CanopyProjectionShaders.cs` (`FromFilePrefix`) | OK | Shared in-memory shader seam. Humble targets two part fragments; free-fallin targets `Model.vert`, `Model_Skinned.vert`, and `ModelPbr.frag`; both pass through all other paths and fall back to stock on error. Param names `device`/`filePath`/`shaderStage`/`options` are load-bearing for Harmony binding. |
| `KSA.Rendering.Utils.SetShaderFromMod(SimpleShaderStages, Device, string modId, bool useCustomOptions)` | **Harmony prefix** | `KSA.Rendering/Utils.cs:589` | free-fallin (Full Canopy) | `CanopyProjectionShaders.cs` (`SetShaderFromModPrefix`) | OK @5402 | Ordinary model rebuilds reuse cached `ShaderReference` modules and otherwise bypass `FromFile`. For the three projection shader ids only, the prefix sets `useCustomOptions=true`, routing compilation through `CompileVariantWithCustomOptions` → the `FromFile` transform. |
| `ShaderModuleUtils.FromString(Device, ReadOnlySpan<byte> shaderCode, VkShaderStageFlags, CompileOptions?, ReadOnlySpan<byte> debugName)` | direct (render) | `RenderCore/ShaderModuleUtils.cs:79` (was :77) | humble-arteest (VehiclePaint), free-fallin (Full Canopy), graffiti | `VehiclePaintPatches.cs` / `CanopyProjectionShaders.cs` (`FromFilePrefix`); `graffiti.lib/DecalRenderer.cs` (`Compile`) | OK | `debugName` becomes shaderc's input-file name → relative `#include` resolution. Shader patchers pass a NUL-terminated real path; graffiti passes a fake filename next to shipped `GridFrag` so `Common/*.glsl` resolves. |
| `BindlessTextureLibrary.{DescriptorSetLayout, DescriptorSet, AddTexture(VkImageView) : int, FreeTexture(int)}` | direct API (render) | `RenderCore.Systems/BindlessTextureLibrary.cs:38,155,198` | graffiti | `graffiti.lib/DecalRenderer.cs`, `DecalTextures.cs` | OK @5348 | decal-texture slots + set 2 of the decal pipeline. UpdateAfterBind\|PartiallyBound layout makes live slot writes legal; `FreeTexture` rewrites the slot to the empty texture, so only the image needs deferred destroy. |
| `TextureLoader.LoadFromMemory(bytes, FormatType.Png, LoadOptions)` · `TextureAsset(.LoadOptions(R8G8B8A8UNorm, KtxTranscodeFmt.Rgba32))` · `new SimpleVkTexture(Allocator, StagingPool, TextureAsset, CreateOptions)` · `Stb/Ktx/GliTexture.Destroy()` | direct API (texture upload) | `Brutal.TextureApi/TextureLoader.cs:130`; `RenderCore/TextureAsset.cs:35`; `RenderCore/SimpleVkTexture.cs:245` | graffiti | `graffiti.lib/DecalTextures.cs` (`Upload`) | OK @5348 | the exact decode/upload pair `TextureReference.DoLoad` uses. `ITexture` is not IDisposable — `Destroy()` must be called or the native decode buffer leaks. Max edge 2048, downsampled, full mip chain |
| `ShaderModuleUtils.ShaderStageFromFileExtension(string) : VkShaderStageFlags` | direct (render) | `RenderCore/ShaderModuleUtils.cs:198` | humble-arteest (VehiclePaint), free-fallin (Full Canopy) | `VehiclePaintPatches.cs`; `CanopyProjectionShaders.cs` (`FromFilePrefix`) | OK | fills the skipped original's `out` param |
| `Brutal.ShaderCApi.CompileOptions` (readonly struct) | Harmony arg type (cross-asm) | `Brutal.ShaderCApi/CompileOptions.cs:10` (Brutal.ShaderC.dll) | humble-arteest (VehiclePaint), free-fallin (Full Canopy) | both `.lib.csproj` references | OK | needed to declare the `FromFile` prefix signature; options pass through untouched |
| `Presets.{InputAssembly.TriangleList, Rasterization.Fill.CullNone, BlendState.BlendColorAlpha}` | direct (render) | `RenderCore.Pipelines/SimplePipelineCreator.cs:15` | thug-life | `ThugLifeQuadRenderer.cs:140,141,143` | OK | pipeline presets |
| `RenderingPresets.ReverseZDepthStencil.DepthTestWrite` | direct (render) | `RenderCore` (e.g. `OceanRenderer.cs:292`) | thug-life | `ThugLifeQuadRenderer.cs:142` | OK | reverse-Z; 4730/4733 depth-prepass didn't alter it |
| `Renderer.{Device, Allocator, Graphics, DynamicStateInfo, ViewportState}` | direct (render) | `KSA`/`RenderCore` (via `Program.GetRenderer`) | thug-life | `ThugLifeQuadRenderer.cs:137,138` | OK | compile-verified |

### KSA.ShaderReference (asset-reference type)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `ShaderReference : FileReference, IKeyed` (type) | direct API | `KSA/ShaderReference.cs:20` | thug-life, humble-arteest | `ThugLifeQuadRenderer.cs:114`; `VehiclePaintShaders.cs` (`TryResolveShaderPath`) | OK | via `ModLibrary.Get<ShaderReference>` |
| `ModPath` (on `FileReference` base, public property) | direct API | `KSA/FileReference.cs:23` | humble-arteest | `VehiclePaintShaders.cs` (`TryResolveShaderPath`) | OK | resolve on-disk shader path for pre-flight anchor checks |

### Brutal.* (game-shipped; risk-bearing only)
| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 4750 | Notes |
|---|---|---|---|---|---|---|
| `ConsoleWindow.IsOpen : bool => _show` | direct API | `Brutal.ImGuiApi.Abstractions/ConsoleWindow.cs:292` | HotkeyGuard (→ all mods) | `ksa-abstractions.lib/HotkeyGuard.cs:38` | OK | guard bypassed while dev console open |
| `ImGui.GetIO().WantTextInput` | direct API | `Brutal.ImGuiApi/*` | HotkeyGuard (→ all mods) | `HotkeyGuard.cs:38` | OK | detects ImGui text-input focus; watch on Brutal bumps |
| `ImGuiStyle.Colors : float4_60` / `ImGuiStylePtr` (60-color array + 72 style members) | direct API | `Brutal.ImGuiApi/ImGuiStyle.cs:188`; `ImGuiStylePtr.cs` | skittles | `skittles.lib/ThemeDefinition.cs:89-90` | OK | hard-codes 60 colors + fixed style-var list; a Brutal slot/member add is silently dropped — watch every Brutal bump |
| `ImGuiCol` (enum, 60 slots `Text`…`ModalWindowDimBg` + `COUNT`) | enum | `Brutal.ImGuiApi/ImGuiCol.cs:5-65` | skittles | `skittles.lib/ThemeSerializer.cs:12-31` | OK | hard-coded `60` count must match |
| `VkUtils.StageAndUploadToBuffer` / `BufferEx.VkBuffer` / `IVulkanContext.Device.CreateStagingPool` / `ByteSize.Of<T>()` | GPU write (Brutal.VulkanApi) | `Brutal.VulkanApi(.Abstractions)` | war-paint (DOH/Humble migrate) | `MaterialSystemAccessor.cs:282-295`; `war-paint.lib/Materials/MaterialSystemAccessor.cs` | OK | GPU material-buffer write; rev-4729 Brutal bump is the churn surface (build passes). The `Span<float4>`→bytes conversion now uses the BCL `MemoryMarshal.AsBytes`; the `CommunityToolkit.HighPerformance` game-DLL reference it used to need is **retired** — that DLL is not in `ksa-game-assemblies/current/dll/` (`copy-ksa.ts` does not copy it), so the reference broke any build pointed at that tree |
| `SimpleVkTexture` / `VkUtils.UploadBufferToImage` + pipeline/descriptor primitives (`DescriptorSetLayoutEx`, `DescriptorPoolEx`, `VertexInput`, `ShaderStages`, `CommandBuffer`) | GPU (Brutal.VulkanApi/RenderCore) | `Brutal.VulkanApi`, `RenderCore`, `Core` | thug-life | `ThugLifeTextureFactory.cs:33,64`; `ThugLifeQuadRenderer.cs` | OK | custom Vulkan pipeline; highest churn surface (rev 4729); 4750 build passes |

### KSA planetary rings data + renderer (rocky-mcrock-face)
> Full detail in [`rings.md`](rings.md). No Harmony patches — a public-data swap + the game's own renderer rebuild. Rows marked *invariant* are relied upon, not called.

| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 5348 | Notes |
|---|---|---|---|---|---|---|
| `AstronomicalTemplate.RingsReference : PlanetaryRingsReference?` (public field; via `Celestial.BodyTemplate`) | direct API | `KSA/AstronomicalTemplate.cs:66`; `KSA/Celestial.cs:83` | rocky-mcrock-face | `RingSwapController.cs` (`RefreshBodies`) | OK | how a ringed body is found |
| `PlanetaryRingsReference.{Texture, ControlTexture, RingObjects}` · `RingObjectsReference.{Lods, MaterialReference, Size, Thickness, RenderDistance, Density, NumLods}` · `RingLodReference.{MinScreenSizePixels, MeshFileReference}` · `PbrMaterialReference.{DiffuseReference, NormalReference, PBRMap}` (all public fields) | direct API | `KSA/PlanetaryRingsReference.cs:23-35`; `KSA/RingObjectsReference.cs`; `KSA/RingLodReference.cs:8,11`; `KSA/PbrMaterialReference.cs:10-17` | rocky-mcrock-face | `RingSwapController.cs` (`Apply`/`Restore`/`TakeSnapshot`) | Migrated @5801 | Resolved DataReference wrappers and original-reference restore; ControlTexture is snapshotted but deliberately never swapped (CPU-sampled as RGBA8 — see `rings.md` #5) |
| `MeshFileReference.{Get(), Mesh : MeshReference?}` — **the mesh swap slot** | direct API | `KSA/MeshFileReference.cs:15,28` | rocky-mcrock-face | `RingSwapController.cs` | OK | renderer reads `Lods[i].MeshFileReference.Get().Mesh` at data build |
| `MeshReference` public surface: `Id/Simple/Interleaved/PrimitiveCount/BoundingSphereRadius` fields, `HostPrimitives/DevicePrimitives` get-only props, `DeviceMesh => DevicePrimitives[0]`, `Bind(Renderer, StagingPool)`, `Dispose()` | direct API | `KSA/MeshReference.cs:17-58,120,145` | rocky-mcrock-face | `RingMeshFactory.cs`, `RingAssetCatalog.cs` | OK | clone-and-convert path for interleaved subpart meshes; multi-primitive shape is new @5348 |
| `TextureReference.{Id, BindlessHandle}` · `TexturePowerReference` (type filter for normal maps) | direct API | `KSA/TextureReference.cs:70`; `KSA/TexturePowerReference.cs` | rocky-mcrock-face | `RingAssetCatalog.cs` | OK | `BindlessHandle == 0` ⇒ excluded from the pickers |
| `Program.{Instance, GetRenderer(), RebuildRenderer(bool = false)}` · `GameSettings.{ShowRings(), ShowRingMeshes()}` · `Universe.CurrentSystem.All.OfType<Celestial>()` | direct API | `KSA/Program.cs:434,535,4742`; `KSA/GameSettings.cs:3122,3133`; `KSA/Universe.cs:94` | rocky-mcrock-face | `RingSwapController.cs`, `RockyMcRockFaceSubmod.Ui.cs` | OK | `RebuildRenderer` is the apply mechanism — the same path the game's graphics settings use |
| `PlanetaryRingsRenderData` ctor bakes the reference tree (`LodProperties[i].Y = DeviceMesh.IndexCount`, `MeshCullingRadius`, bindless material ids) · `PlanetaryRingsRenderer.{PopulatePlanets, RenderMeshes}` draw `MeshLods[i].DeviceMesh` only (primitive 0) | **invariant** | `KSA.Rendering.Rings.Rendering/PlanetaryRingsRenderData.cs:180-326`; `PlanetaryRingsRenderer.cs:324,571-603` | rocky-mcrock-face | design keystone (`rings.md` #1-#3) | OK | if ring data stops being rebuilt from the reference tree, Apply silently stops working |

### KSA planetary rings — runtime definition (bloomin-onion)
> Full detail in [`rings.md`](rings.md) (bloomin-onion section, rows B1-B10). No Harmony patches — constructs a `PlanetaryRingsReference` tree, assigns it to the body template, refreshes the transparencies body list and runs the game's own renderer rebuild. Reuses rocky-mcrock-face's catalog/mesh rows above.

| Member (signature) | Kind | Decomp path | Used by | Mod code ref(s) | 5348 | Notes |
|---|---|---|---|---|---|---|
| `PlanetaryRingsReference` / `PlanetaryRingsVolumeReference` / `RingRaymarchingStepReference` / `RingObjectsReference` / `RingLodReference` / `MeshFileReference.Mesh` / `PbrMaterialReference` — **all public fields, constructed from scratch** (`IsValid()` deliberately not used: `DistanceReference.IsValid` demands > 100 km) | direct API | `KSA/PlanetaryRingsReference.cs`; `KSA/PlanetaryRingsVolumeReference.cs`; `KSA/RingRaymarchingStepReference.cs`; `KSA/RingObjectsReference.cs`; `KSA/RingLodReference.cs`; `KSA/MeshFileReference.cs:15`; `KSA/PbrMaterialReference.cs:10-17` | bloomin-onion | `RingReferenceBuilder.cs` (`Build`), `RingDefinitionSerializer.cs` (`FromReference`) | Migrated @5801 | DataReference.To builds resolved private links; native RingObjects.Name removed, DTO ObjectsName retained. A new required field silently defaults — see `rings.md` B-narrative #1 |
| `DistanceReference(double, DistanceUnit)` · `RadianReference(double)` + `ToDegrees()` · `DoubleReference.FromValue` · `BoolReference(bool)` · `MathEx.{ToDeviationAngle, ToCompassAngle}(double)` · `OrbitDefinitionFrame` | direct API | `KSA/DistanceReference.cs:105-140`; `KSA/RadianReference.cs:23,66`; `KSA/DoubleReference.cs:44`; `KSA/BoolReference.cs:14`; `KSA/MathEx.cs:178,189` | bloomin-onion | `RingReferenceBuilder.cs` | OK | value wrappers the XML loader would create; angle normalization mirrors `PlanetaryRingsReference.OnDataLoad` |
| `AstronomicalTemplate.RingsReference` (public field, **written**) · `Celestial.{BodyTemplate, MeanRadius, Parent}` | direct API | `KSA/AstronomicalTemplate.cs:66`; `KSA/Celestial.cs:73,83,91` | bloomin-onion | `RingDefinitionController.cs` | OK | original reference snapshotted per template for Remove |
| `PlanetTransparenciesRenderer.PopulatePlanets() : bool` (public) | direct API | `KSA/PlanetTransparenciesRenderer.cs:169` | bloomin-onion | `RingRendererRebuilder.cs` | OK | re-derives which bodies have rings; its result must be written to `_anyRings` (watchlist) |
| `TextureReference` (subclassed): `Category, Width, Height, BindlessHandle, Bind(Renderer, StagingPool)` (virtual), `Dispose(Device)`, `SetHash()` · `RenderCore.TextureAsset(ITexture, string)` · `GenericTexture.Defaults.RGBA8UNorm(int2)` + `.Data` · `TextureFormat.Descriptor().{IsBlockCompressed, BlockSizeInBytes}` | direct API | `KSA/TextureReference.cs:36-77,133-166`; `RenderCore/TextureAsset.cs:21`; `Brutal.TextureApi.Abstractions/GenericTexture.cs:80,122` | bloomin-onion | `PaintedTextureReference.cs`, `RingReferenceBuilder.cs` (`IsCpuSampleable`) | OK | painted band/control strips are real `TextureReference`s bound through the game's own path |
| `PlanetTransparenciesRenderer.RebuildFrameResources` gating (`!_ringRendererCreated && _anyRings` → `CreateRingsRenderer`) · `PlanetaryRingsRenderer.PopulatePlanets` ctor-only · `PlanetRenderer` per-frame `RingsReference` read (ring shadow) · `AtmosphereRenderer.AssignPlanetSlots` keyed on `AtmosphericBody` only | **invariant** | `KSA/PlanetTransparenciesRenderer.cs:325-343`; `PlanetaryRingsRenderer.cs:324-346`; `KSA/PlanetRenderer.cs:1985-1993`; `KSA/AtmosphereRenderer.cs:305-317` | bloomin-onion | design keystone (`rings.md` B-narrative #1, #6, #10) | OK | a ring-only body joining the transparencies list must stay harmless to the atmosphere renderer |

---

## 4. String-based reflection watchlist (highest silent-break risk)

**5949 additions:** Iron Man's anchor serializer is an **explicit overload array** on an internal
method; 5939 appended an optional internal parameter, which made the lookup return null and rolled
back every Iron Man patch while the build stayed green. It now resolves
`Part.GetReferenceWithChildren(ref uint, PartInstance, bool, EditorSnapshot.PreviousTransforms)` with
the nested type from `AccessTools.Inner` — recheck the full parameter list on every update (optional
tails break exact lookups). Pebbles retirement walks seven native types by reflection, now including
`GroundClutterGpuResources` (5919 moved the clutter buffers/maps there; its borrowed `Bvh` is not
walked), and cleans `GroundClutterTerrainData.CurvatureBuffer` (no longer freed by `Dispose`).
Pebbles' `SnapToMeshPolicy` mirrors native behaviour rather than a name — the 5903 planet-mesh
structure gate (`GroundClutterGpuResources.BuildFrameResources`/`CreateRayQueriesGenerateWrites`) and
patch formula (`PlanetMeshLibrary.GetEcotypeRangeMeters`, `CubeMesh.Generate`); recheck it whenever
those change. `Ksa5949Checks` verifies these seams.

**5901 additions:** Iron Man patches `PartInstance.DropStaleConnectors()` (exact empty-parameter
lookup; it must keep running before construction on both load paths and keep deleting by
`Index >= template.Connectors.Count`). You Didn't See Anything finds the Crew Clock by the ImGui
window name `"##crewClock"` (`CrewClock.cs:154`; its `##crewClockEvents` child and tooltips follow that owner); a rename leaves it visible during F2 with gauges
hidden. Pebbles' residency release depends on `GroundClutterRenderer.HasViewportSlot` matching the
slot set `ResolveViewportSlot` accepts. `Ksa5901Checks` verifies the call sites.

Scene saves bind `SaveSystemSwap.RequestLoad`'s parameters **by name** (`ref Action apply`,
`string savedSystemId`); a rename makes Harmony refuse the patch and the save hooks fail to install
loudly. `Ksa5949Checks` pins the names, the `Load → RequestLoad`/`ApplyLoaded` order and
`SwapSystem`'s single caller.

Wing Walker adds the private exact-signature `PartCloner.Gather(Part,uint)` lookup. Native DLL
signature checks pass; recheck that it still precedes module save-data capture on upgrades.

IVA follow-up: the helper retains only the explicitly typed PartModel constructor lookup; the
Compose lookup and editor/viewport reads are removed.

**5482 additions (render data, rev 5456/5457):** `PartTreeRenderData` private fields `_batches`,
`_dynamicBatches`, `_glassBatches`; private nested types `Batch`, `DynamicBatch`, `GlassBatch` and their
`Model`, `Parts`, `Count` (PartRenderFilter) and `StateBitFlags` (VehiclePaint) fields; private methods
`WriteState(Batch,int,Part)` and `WriteDynamicState(DynamicBatch,int,PartModelDynamicModule)` (VehiclePaint
postfixes); `DistantSphereRenderer._material` (bloomin-onion, typed field-ref). All resolve once and fail
loudly (PartRenderFilter/Paint patch counts, Bloomin log line). IL anchors re-pinned @5482: the visor
transpiler now matches `ldfld VisorMesh; ldloc; call Draw(ViewHandle)`, and Godzilla's `UpdateRenderData`
transpiler matches one `Vehicle.IsLargeEnoughToRender(Camera)` call. **Retired @5482:** the three
`*Module.UpdateRenderData` prefixes, VehiclePaint's `PartModel/PartModelDynamic.AddInstance` prefixes and
IvaForceRender's `PartModel.AddInstance` postfix; `DistantSphereRenderer._data` ring fields.

**Kitchen Sink addition:** `PhysicsBubble.DetectStructuralFailure(VehicleUpdateState, SimStep)` (5638) must
remain static void with exactly one `StructuralLoad.GLoadFraction` getter and one `DetectKittenImpact` call. The guarded transpiler
gates only that comparison input. Flexo's `PartTree.RecomputeStaticMass` reflection and Kitchen
Sink's `Universe.ExecuteNextVehicleSolvers` patch were removed. See [current surface](#kitchen-sink-g-load-protection-2026-09-13-5402).

**Iron Man additions:** recheck every exact target/signature in [its Harmony table](iron-man.md#harmony-and-reflection-watchlist),
including the 5901 `PartInstance.DropStaleConnectors()` guard and the `RecomputeRocketControls` Zero reset that
`InvalidateCache` pre-empts with `EnsureDerived(DerivedData.RocketControls)`,
especially private `VehicleEditor.DuplicateHighlightedPart`, `RequestNewVehicle`, `FinalizeNewVehicle`,
the internal three-argument Part serializer, the **private 11-argument Part constructor** (`Part.cs:1601`
@5801; every constructor, including save load, chains to it — the former four-argument target missed
loads) and the `Part(Part, Part)` copy-constructor postfix used by `PartCloner`. The flight-computer
follow-up also requires exactly two EVA type checks in `GaugeCanvas.IsContextVisible` and one closed
`IsFlightComputerDisabled<Enum>` call each in gauge-button `IsDisabled`/`PackData`. Preserve constructor
restoration before connection-index regeneration and Program render upload/bucket ordering.
The orientation follow-up adds the `Vehicle.Ctrl2Body` getter, private orbit-camera frame/scroll
methods, exactly two editor pan axes/bounds and one `ThrusterController.ManualControlMap` read;
preserve common control-frame use by navball/navigation/module updates and native authority invalidation.
The surface-teleport follow-up requires exactly one eight-argument static placement helper call inside
`Vehicle.TeleportToLocation(Celestial,double,double)`. Preserve mass-centered bounds, +X-up placement,
mutable initial state fields and native queued application; eligibility is active Iron Man at request time.

NOT compile-checked — a game rename breaks these at runtime with no build error. Re-verify each name
on every game update FIRST.

| Type.Member (string) | Mod(s) | Why string-based | Historical status (see 5438 summary above) |
|---|---|---|---|
| `PhysicsBubble.DetectStructuralFailure(VehicleUpdateState, SimStep)` | kitchen-sink | Exact-signature private static method lookup; transpiler requires one GLoadFraction getter and one `DetectKittenImpact(VehicleUpdateState, SimStep):bool` call | **Changed @5638** (:1080; the 1-arg lookup threw `MissingMethodException`, feature inert). Fixed; protected kittens also survive the new hard-landing branch. `KsaAssemblyProbe` verifies the real signature/anchors; native acceptance pending. |
| `PhysicsBubble.DetectStructuralFailure(VehicleUpdateState, SimStep)` | the-tick | Same exact-signature private static lookup; prefix/postfix pair (no IL matching) discards the event created for registered vehicles | **Changed @5638** (:1080; was inert). Fixed; covers kitten-impact, G-load and dynamic-pressure causes. Native acceptance pending. See [The Tick surface](#the-tick-per-vessel-indestructibility-2026-09-28-5482). |
| `KSA.NarrowPhaseCallbacks.AllowContactGeneration(int,CollidableReference,CollidableReference,ref float)` / `Sim` | sphinx | Internal callback type/method + field lookup; transpiler requires exactly one `BepuHandles.IsGroundSurface` call. [Physics contract](statics.md#physics--collider-contract) | Added @5402; source inspected, native acceptance open |
| `Camera.OnFrame` (`OrbitController`/`FlyController.OnFrame`) | camera-controller-override | `AccessTools.Method(…, "OnFrame")` | OK |
| ~~`Controller.___Transform`~~ (field injector) | ~~camera-controller-override~~ | ~~Harmony field-injection by name~~ | **RETIRED @5261** — the prefix now reads the public `__instance.Camera` (`CameraControllerOverridePatches.cs:42-54`), so the injector is gone and this can no longer fail at `Apply` time. ((no `Transform` member exists on `KSA.Controller` in either tree), but `Camera` is the field that actually carries the view.) |
| `Camera._fovRadians` | glass | `AccessTools.Field` private field by name | OK (single most-important glass check) |
| `Camera.ChangeFieldOfView` / `Camera.UpdateProjection` | glass | `AccessTools.Method` by name | OK |
| `Vehicle.GetWorldMatrix` / `Vehicle.UpdateRenderData` | i-feel-seen | `AccessTools.Method(typeof(Vehicle), "…")` | OK |
| `ModLibrary.AllExhaustTemplates` (internal static field; moved @5801) | pyro | `AccessTools.Field(typeof(ModLibrary), "AllExhaustTemplates")` → `GetList()` | Migrated @5801; fallback uses public `ModLibrary.TryGet<VolumetricExhaustTemplate>` |
| ~~`VolumetricExhaustInstance._shaderData`~~ | pyro | retired private field write | **RETIRED @5438** — field exists but native renderer overwrites appearance; scoped final AddInstance prefix replaces this lookup. |
| `Vehicle.UpdateCollisionGeometry()` | godzilla | private method; open delegate and prefix/finalizer preserve nominal bounds during independent collider rebuilds | Added @5402; managed checks, native contacts pending |
| `KittenRenderable.ModelToBodyMatrix` / `KittenRenderable._characterAvatar` → `CharacterAvatar.Core` → `CharacterCore.Scale` | garrys-torch, doh, kitten-animations | private method Harmony target + private avatar field; garrys uses typed `KittenEva.Renderable` and `CharacterAvatar.Core.Scale` | OK @5402 |
| `ChuteRenderable._renderable` → `AnimatedRenderable.MaterialIndices` | free-fallin | private/protected field chain used immediately before `ChuteRenderable.Draw`; writes material slot zero and weakly tracks the renderable for restore | OK @5402 — new game surface and new consumer; both exact names are load-bearing |
| `CharacterAvatar.Core.{CharacterModel,Fur,Attachments}…MaterialIndices` (AnimatedRenderable/CatFurRenderable/StaticMeshRenderable) | doh | private field-path + `protected int[]` | OK |
| `CatExpressionAnim._expressionPose` | kitten-animations | private field by name (cache bust) | OK |
| `KittenRenderable.UpdateRenderData(IViewport, int, double, float4x4, double3, double3, in LocomotionState, in KittenAnimInputs)` / `_seatedIdleAnim`, `_groundIdleAnim`, `_characterAvatar`, `_catEarAnim`, `_catConditionAnim` | wing-walker | Exact public render target and five private fields validated by name/type at install; scoped helmet/ear appearance and standing clip; finalizer restores temporary fields and visibility | 5801 public signature, five fields and helmet surfaces pass native probe; production fixture passes; native visual acceptance pending. Missing ground idle logs and keeps native seated animation. |
| `KittenRenderable._ground{Idle,Walk,Run}Anim`, `_ladderAnim`, `_jumpIntroAnim`, `_flailAnim`, `_jumpLandAnim`, `_moon{Walk,Run}Anim`, `_swimAnim`, `_swimIdleAnim`, `_seatedIdleAnim`, `_seatedIdleActionAnims`, `_walk/_run/_swimPairSampler`, `_blendSampler` | kitten-animations | 17 private fields by name — the only route to the ground animation set | OK — degrades per field into a UI warning, never a crash |
| `KittenRenderable._catPersonalityExpressionAnim / _catExpressionAnim / _catEyeAnim / _catEarAnim` | kitten-animations | private fields by name; distinguishes the two same-typed expression processors | OK |
| `AnimatedRenderable.UpdateAnimation` | kitten-animations | `AccessTools.Method` by name (Harmony prefix) | OK — loud `MissingMethodException` at `Apply` if renamed |
| `LightModule.TemplateData` (`"KSA.LightModule+TemplateData"`) + `PartTemplate.Components` + `TemplateData.Intensity`/`FloatReference.Value` + `ColorRgbReference.{R,G,B,OnDataLoad}` | zippo, its-so-shiny (via ZippoLib) | hard-coded type/field/method names | OK |
| ~~`LightModule.TemplateData."Color"`~~ | ~~zippo~~ | ~~`GetField("Color")` — wrong name~~ | **RETIRED @5348** — the bug is gone: the code reads `"ColorRgb"` (`zippo.lib/LightController.cs:59,80`), which is the real field. Fixed by commit `07787ea`; earlier scope text calling this BROKEN was **stale**. There is no `GetField("Color")` anywhere in the repo. |
| `Program.Instance`/`MaterialSystem`/`SuperMeshRenderSystem`/`CharacterRenderSystem` + `GpuObjectSystem.{BigBuffer,DeviceCtx,CreateObject}` + `AssetManager.{AssetMap,GetOrLoad}` + `GpuObjectAssetRef.Handle` + `GpuTextureSystem.*` + `Pbr/Character*Reference.*` | war-paint (DOH/Humble migrate) | deep render-system reflection bridge | OK |
| `GpuObjectSystem.BigBufferAllocator` (protected field, by name) → `FreeListIndexPool.Capacity` (property, by name) | doh | pool size for the material budget; a miss falls back to the stock 512 instead of disabling the guard, so a renamed field is silent. Re-check the `new GpuMaterialSystem(..., 512, ...)` capacity in `Program.cs` each update | ADDED @5482 |
| `ModLibrary.AllParts`/`AllCharacters` + `SerializedCollection.{GetList,Find}` | doh | internal static fields/methods by name | OK |
| `ModLibrary.AllMeshes` | rocky-mcrock-face, pebbles | `GetField("AllMeshes")` — `rocky-mcrock-face.lib/RingAssetCatalog.cs` (`Collection<T>`); `pebbles.lib/Assets/ClutterAssets.cs:51` | OK |
| `ModLibrary.AllFiles` | rocky-mcrock-face, pebbles | `GetField("AllFiles")` — `rocky-mcrock-face.lib/RingAssetCatalog.cs` (`Collection<T>`); `pebbles.lib/Assets/ClutterAssets.cs:53` | OK |
| `ModLibrary.AllGltfs` | rocky-mcrock-face | `GetField("AllGltfs")` — `RingAssetCatalog.cs` (`Collection<T>`); source of character/MMU/helmet meshes for the ring picker. Degrades to those entries missing from the list | OK |
| `MeshReference.<HostPrimitives>k__BackingField` (auto-prop backing field) | rocky-mcrock-face (bloomin-onion via `RingMeshFactory`) | `GetField` by name in `RingMeshFactory.cs` — shares CPU geometry into a converted clone. Null-checked: a miss fails Apply with a UI error, never crashes | OK |
| `Program._planetTransparenciesRenderer` → `PlanetTransparenciesRenderer.{_ringsRenderer, _ringRendererCreated}` | rocky-mcrock-face, bloomin-onion | private-field access in `RingSwapController` — **load-bearing for Apply**: the existing rings renderer is disposed (public `Dispose()` after `Device.WaitIdle`) and `_ringRendererCreated` cleared so `RebuildFrameResources` takes its `CreateRingsRenderer` branch and re-reads the ring data (`PopulatePlanets` is ctor-only). A rename degrades to a frame-resources-only rebuild: Apply hitches but changes nothing (immediately user-visible, not a crash) | OK |
| `PlanetTransparenciesRenderer._anyRings` (private bool) | bloomin-onion | `ReflectionHelpers.SetFieldValue` in `RingRendererRebuilder.Rebuild` after the public `PopulatePlanets()` — **load-bearing for adding rings to a system that has none**: `RebuildFrameResources` only creates the rings renderer when `_anyRings`. A rename is a silent no-op: Apply reports success but nothing renders in ringless systems (Saturn systems unaffected). Immediately user-visible, never a crash | OK |
| `TextureReference.<TextureAsset>k__BackingField` (private-set auto-prop) | bloomin-onion | `GetField` by name in `PaintedTextureReference` — seeds the in-memory asset the game's own `Bind` reads. Null-checked: a miss disables Painted band mode (`IsSupported == false`, UI falls back to Texture mode with a message) | OK |
| `StaticCelestial._distantRenderer` → `DistantSphereRenderer._material : DistantSphereMaterialData` (typed field-ref; struct fields `UseRingShadows, RingInnerRadius, RingOuterRadius, RingTextureId`) | bloomin-onion | base-type field walk + `AccessTools.FieldRefAccess<DistantSphereRenderer, DistantSphereMaterialData>("_material")` (`RingRendererRebuilder.cs:83-110`) | **FIXED @5482** — rev 5457 moved ring fields out of `_data` (`DistantSphereData` = WorldMatrix/EmissiveStrength only); the old `GetField(...)?.SetValue` silently no-op'd. Re-uploaded each frame (NEW `DistantSphereRenderer.cs:162`) |
| `VehicleEditor.ScaleBoundsFor` / `UpdateSelectedScale` / `UpdateScaleGizmo` / `QuantizeScale` / `ForEachPartWithSymmetry` | dont-stifle-me | `AccessTools.Method(typeof(VehicleEditor), "…")` — `EditorScalePatches.cs:16-20,38-49`; the first three are Harmony targets, the last two become delegates. Any miss throws at `Apply()` (logged, mod shows a red notice; stock behavior remains). Four of the five **first appeared in 5348** | OK |
| `VehicleEditor.DrawParachuteSection` | dont-stifle-me | `AccessTools.Method(typeof(VehicleEditor), "DrawParachuteSection")` — `EditorValueLimitPatches.cs:15,29`; a miss throws at `Apply()` and disables only the configurable editor-limit patch group in unscience | OK @5402 |
| ~~`Part._matrixAsmb` / `Part._matrixAsmb2Parent`~~ |  | ~~private fields by name (cache safety)~~ | **RETIRED @5117** — replaced by the public `Part.ResetCachedPosMatrixValues()`. Rev 5112 changed the uncached sentinel from identity to NaN, which turned the old identity-write from a no-op into a transform-corrupting write. **Removing a watchlist entry is the best outcome available here** — this row can no longer break silently |
| ~~`ResourceManagerBase.NearestToFurtherestNode(SameStage)`~~ | blinky | retired diagnostics reflection | Typed `ConsumptionOrder : FlowOrder<Tank>` is current; 5438 removed array traversal assumptions. |
| `GameSettings.OnKeyAll` | all mods (HotkeyGuard) | `AccessTools.Method(…, nameof(OnKeyAll))` | OK |
| `Program.OnDrawUiConsole` (private) | unscience (HiddenUiFrameHook) | `AccessTools.Method(typeof(Program), "OnDrawUiConsole")` — `HiddenUiFrameHook.cs:44`. Miss throws at `Patch()` → logged/skipped; symptom is mods freezing on F2 again. Must remain an every-frame call *after* the `if (DrawUI)` block and *before* `ImGui.Render()` (`Program.cs:2103` @5348) | OK |
| `Program.PrepareFrame(double,double)` → seven ordered Universe call seams | scene saves, garrys-torch, dent-wizard, godzilla, iron-man | private method + transpiler call matching | Seven seams retained @5638; October 25 installer orders validation before preexisting foreign wrappers and rejects missing/duplicate/reordered calls. Full failure/owner diagnostics; native combined-mod retest pending. See vehicle-physics standing timing invariant |
| `Universe.ExecuteNextVehicleSolvers` | eternal-flame, kiwis-marbles | `AccessTools.Method` by name (no param array) | OK (single overload) |

---

## 5. Shaders & game assets subtable

Beverage Cooler adds `BeverageCooler.xml`, `Meshes/BeverageCooler.glb`,
`Animations/BeverageCooler_Lid.glb` and nine `BeverageCooler_{Red,Steel,Common}_{Diffuse,Normal,ORM}.png`
maps. Its native schema/binding and fixed mesh/material IDs are inventoried in
[beverage-cooler.md](beverage-cooler.md). No stock shader, material bytes or Core payload is modified.
The maps are 128px; six visible meshes have 710 triangles and independent MeshView proxies have 112.
`scripts/check-cooler-assets.py` enforces their budgets and bounds; proxies approximate hardware/bevels.

IVA switch follow-up changes no shaders, material bytes or capsule asset keys; only the
unconditional editor reveal hook is removed. Existing native glass and shadow-proxy behavior stays intact.

| Asset / shader | Kind | Referenced as | Content path (NEW) | Consumer | 5348 |
|---|---|---|---|---|---|
| `CoreSurfacesB_Material` and its diffuse/normal/PBR texture atlas | native gold foil | beach chair frame in `WingWalker.xml`; cooler tub/lid underside in `BeverageCooler.xml`; GLB UV U=0.495–0.605/V=0.39–0.49 samples the wrinkled `TrussFFoilA` island | `Content/Core/CoreSurfacesBAssets.xml`; `CoreStructuralA_Prefab_StrutOcto2HB` | wing-walker, beverage-cooler | Only custom GLB/PNG payloads ship; Core foil is referenced. Cooler winding/ray/seam checks protect underside coverage; chair cloth is more dingy. Gameplay/save identities remain stable. Native visual acceptance pending. |
| `UnlitMesh.vert` / `UnlitMesh.frag` | shader | `ModLibrary.Get<ShaderReference>("UnlitMeshVert"/"UnlitMeshFrag")` | `Core/DefaultAssets.xml:66,67` → `Core/Shaders/Mesh/UnlitMesh.*` | thug-life | OK (**byte-identical 4750→5018**; also untouched by 4693/4745) |
| `GridFrag` (path anchor only) + `Common/Camera.glsl` / `Common/TextureSet.glsl` (headers, `#include`d) | shader include root + headers | `ModLibrary.Get<ShaderReference>("GridFrag").ModPath` → its **directory** is the `#include` root for graffiti's two runtime-compiled decal shaders | `Content/Core/DefaultAssets.xml:373` → `Core/Shaders/Grid.frag`; `Core/Shaders/Common/*.glsl` | graffiti | OK @5348 — a `global.camera`/`global.lighting` struct or `SAMPLE_TEXTURE`/`SET_TEXTURE` macro change fails at shaderc compile (loud console line; decals self-disable) |
| `MeshIndirect.frag` + `MeshIndirectRaytraced.frag` (paint injection) | shader text-edit (in memory, via the `FromFile` prefix) | matched by **file name**; anchor = first `vec3 sampledColor …;` line; requires `inStateFlags` varying and `gammaToLinear` (`Common/Shared.glsl:203`) | `Content/Core/Shaders/Mesh/MeshIndirect.frag:114`; `MeshIndirectRaytraced.frag:156` | humble-arteest (VehiclePaint) | OK (rebuilt for 5018) — if the anchor moves, `Enable` fails with a UI message and rendering stays stock |
| `MeshIndirect.frag` (Temperature LUT, `#ifdef ENABLE_TEMPERATURE`) | shader (read-only, no edit) | — | `Content/Core/Shaders/Mesh/MeshIndirect.frag:214-219` | humble-arteest (EngineEmissive) | OK (MOVED from `DynamicMeshIndirect.frag` rev 4693; feature still works) |
| `Model.vert` + `Model_Skinned.vert` + `ModelPbr.frag` → `TextureSet.glsl` / `MaterialSet.glsl` | shader text-edit (in memory, via the `FromFile` prefix) | exact declaration/assignment/call anchors; added location-3 `vec2`; Full Canopy marker in `Material.extraData.w` | `Content/Core/Shaders/Mesh/Model{,_Skinned}.vert`; `Mesh/ModelPbr.frag`; `Common/{TextureSet,MaterialSet}.glsl` | free-fallin; existing read-only albedo effect also used by war-paint | OK @5402 — transformed shaders compile to valid SPIR-V; static vertex supplies pass-through varying, skinned vertex derives bind-pose X/Z projection, fragment substitutes only marked albedo sampling |
| `ParachuteCanopyGlb` + `ParachuteCanopy_Material_CheckerLongOrange` | skinned GLTF + baseline PBR assets | verified native orange-checker source | `Core/ParachuteAssets.xml`; `Core/CoreUtilityAGameData.xml` | free-fallin | Migrated @5438: old ParachuteCanopy_Material removed; restore each canopy's own selected native handle. |
| `ModelTranslucent.frag` + `CharacterRenderResources.GlassRenderer` | shader/pipeline research (no edits) | `ModelTranslucentFrag` + `ModelVert` in stock glass pipeline | `Content/Core/Shaders/Mesh/ModelTranslucent.frag:81,182`; `KSA/CharacterRenderResources.cs:77,189` | war-paint (visor visibility) | @5402 — fixed opacity 0.75 plus Fresnel ignores material alpha; transparent pass with depth writes. The visor draw gate avoids both this color pass and its prepass. |
| `DynamicMeshIndirect.vert/.frag`, `ModelEye.frag`, `ModelGlass.frag` | shader (removed) | (design assumption only) | — | humble-arteest (narrative), blinky/its-so-shiny GlassModule (C# only) | n/a (removed 4693/4745; `ModelTranslucent.frag` new 4747 — not referenced by id) |
| Exhaust templates `EngineALarge`, `EngineAMed`, `EngineACompact`, `EngineAAuxiliary`, `RCS`, `MmuRcsVac` | template IDs | live catalog + fallback; exact legacy Vernier/Turbine aliases | `Core/ExhaustAssets.xml`; `Core/CorePropulsionAGameData.xml` | pyro | Migrated @5438: two old templates merged into Auxiliary; preserve explicit legacy IDs if another content mod provides them. |
| Engine part templates `CorePropulsionA_Prefab_EngineA2..A6` | part template | `ModLibrary.Get<PartTemplate>(id)` (default A3 everywhere) | `Core/CorePropulsionAAssets.xml`; `Core/CorePropulsionAGameData.xml:118,182,246,291,373` | blinky | OK — **`EngineA1` is gone from Content entirely** and has been removed from blinky's presets and config default (2026-08-23) |
| Engine feed connector `_connector3` (`<Capabilities>BulkFluid</Capabilities>`) + `<ConsumerFeedWiring>/<FeedsFrom>` on A2–A6 | part-template wiring | reached via `RocketCore.FeedConnectors`, not by id | `Core/CorePropulsionAGameData.xml:189-193` (A3; A2/A4/A5/A6 alike) | blinky | OK — **load-bearing**: the pixel engines only receive propellant because blinky connects *this* connector to a tank part. If the game drops `BulkFluid` or the `FeedsFrom` wiring, every grid goes dark again |
| `LightPart` template (`<PowerConsumer LightSwitch="true">`) | part template | `ModLibrary.Get<PartTemplate>("LightPart")` | `Core/PartAssets.xml:19`; `Core/CoreElectricalAGameData.xml:221` | its-so-shiny | OK |
| `"KittenBackPackPart"` | part template | `ModLibrary.AllParts.Find(KeyHash)` | `Core/*` | doh | OK |
| Characters (e.g. `"Calico"`) | character | `ModLibrary.AllCharacters.GetList()` | `Core/*` | doh | OK (no hard-coded id) |
| Reaction `"MMH_NTO"` (was combustion process `"MMH_NTO_1.6"`) | substance | `SubstanceLibrary.TryGetReaction(KeyHash)` → `MixtureReaction.AtMixtureRatio(DefaultMixtureRatio).ReactantMix` | `Core/Reactions.xml` (`<MixtureReaction Id="MMH_NTO">`, `DefaultMixtureRatio` 1.65) | doh | **CHANGED** (5018 — mixture ratio is no longer part of the id; old id resolves to nothing) |
| Fur texture `"FurNoise"` | texture (indirect) | `CharacterRenderResources.FurTexture.BindlessHandle` | `Core/*` | doh | OK |

---

## 6. Confirmed-broken / changed summary

**5949 upgrade:** Pebbles `ReleaseViewport(int)` compile break; Iron Man's whole patch set failed to
install (5939 serializer parameter); Unscience scene saves lost on 5916 cross-system loads and
contained-system loads refused; Pebbles collider-less replacements unsupported where the 5903 planet
mesh has no structure (now refused with a message) and retirement missing the 5919 GPU resources;
Blinky feed diagnostics wrong for gas-generator rockets. All fixed with managed/real-DLL regressions.
Pre-existing BYO Music `"Sfx"` channel id fixed. [Evidence](../plans/KSA_5949_UPGRADE.md).

**5901 upgrade:** Blinky `EngineController.Cores` compile break; Pebbles residency release threw for
non-clutter viewports; Iron Man anchors lost on load (`DropStaleConnectors`) and RCS invalidation
overwritten by the new Zero reset; You Didn't See Anything retained the new Crew Clock. All fixed with
managed/real-DLL regressions. Wing Walker mounts gained a native Control module (5823 per-zone
control). Iron Man incapacitated Auto modes await a decision. [Evidence](../plans/KSA_5901_UPGRADE.md).

**5801 Wing Walker editor crew:** occupied external seats were cloned with the same kitten name.
Selection/move and pre-copy guards now unassign affected seats through native crew/history APIs.
Managed/native-DLL/build checks pass; real symmetry/roster/undo/load acceptance remains pending.
[Evidence](../plans/WING_WALKER.md#editor-crew-duplication-follow-up).

**5801 IVA follow-up:** removed unconditional editor reveal. Both editor and flight now require
Kitchen Sink's independent IVA switch or capsule-glass experiment for forced interiors. Managed
render/ownership and adapter checks plus the full build pass; native acceptance remains pending.
[Evidence](../plans/IVA_VISIBILITY_SWITCHES.md).

Current 5482 → 5638 findings and completed migrations are in the [5638 summary](#5638-verification-summary)
and [upgrade report](../plans/KSA_5638_UPGRADE.md). Earlier: [5482](#5482-verification-summary),
[5438](#5438-verification-summary). The following subsection is historical.

### 5348 → 5402 (historical span — 54 revisions, 5349–5402; only rev 5401 logged)

Reconstructed from the source diff: a **viewport registry rework** (`Viewport` class → `IViewport`/
`IGameViewport`/`ViewportRegistry`, `Index` → `ShaderSlot`, per-viewport GPU arrays fixed at 8 slots —
rev 5401's "thumbnail stride" fix), **parachutes** with a Bepu cloth solver (`JobSystems.ClothSolvers`,
runs before the vehicle solvers), **part structural failure / debris** (`PartFailure`,
`Part.CrashTolerancePascals`, `Vehicle.IsDebris`), an **exhaust plume deformation** rework
(`ExhaustPlumeDeformation`, `PlumeBend.glsl`, `ExhaustInstance` 224 → 272 B), and a **light-switch
consolidation** (`Part.IsLightSwitchedOff()`). Full review:
[`../plans/KSA_5402_UPGRADE.md`](../plans/KSA_5402_UPGRADE.md).

**CHANGED (compile breaks against 5402 — all fixed this pass)**
- `KSA.Viewport` **removed** → `IViewport`/`IGameViewport`; `Viewport.Index` → `IViewport.ShaderSlot`.
  Six one-line retypes: `ksa-abstractions.lib/IvaForceRender.cs:98`, `dont-stifle-me.lib/EditorScalePatches.cs:124`,
  `dont-stifle-me.lib/PerAxisScaleDrag.cs:28`, `i-feel-seen.lib/IFeelSeenPatches.cs:64`,
  `parts-now.lib/Runtime/PartThumbnailGenerator.cs:61,176,338,512` (parts-now removed @5638), `graffiti.lib/DecalRenderer.cs:402`.
- `Cursor.InputRay` **removed** → `Cursor.GetEgoRay(IViewport)` (`KSA/Cursor.cs:27`); ray is now
  same-frame. `graffiti.lib/DecalPicker.cs:56`.
- `VolumetricExhaustRenderer.AddInstance` **re-signatured** (+`float3 airVelocity, float airDensity`,
  returns `float`) (`:710`). `pyro.lib/PlumeEmitter.cs:76-98` mirrors `Vehicle.AddVolumetricExhaustInstances`.

**BEHAVIORAL (compile-clean, no symbol moved — needs a live pass)**
- ⚠️ **pyro / game — exhaust refraction dead.** `_hasRefractionInstances` is never set true in 5402
  (OLD `VolumetricExhaustRenderer.cs:960`); pyro's Refraction slider is inert. Game-side. `scope/exhaust-plumes.md`
- **garrys-torch actuator result retention (2026-09-06).** Welds now execute after completed results commit and before next physics snapshots through a guarded PrepareFrame transpiler. Orbit stamps use `SimStep.PreviousTime`. Managed Harmony regression passes; native light actuation, chains, F2 and pause/warp remain live checks. See `scope/vehicle-physics.md`.
- ⚠️ **garrys-torch vs part failure.** `PartFailure.Detect` (`PhysicsBubble.cs:1459`) can now shed
  debris / destroy overlapping welded vehicles. Disposed welds are now removed before animation
  updates and scale restoration skips disposed sources. Per-weld **Collisions** now defaults false;
  scoped Bepu shape suppression preserves simulation/actuation. Native collision/animation acceptance
  remains open; opt-in contacts and non-contact damage still use stock behavior.
  See `scope/vehicle-physics.md`.
- ⚠️ **graffiti terrain decals.** `Celestial.GetTerrainHeightFromDirCcf` accurate path now uses
  `MeanRadius` (`Celestial.cs:825-857`). Live placement check. `scope/decals.md`
- ✅ **IvaForceRender vs the `RenderPartModels` gate** — the postfix now mirrors both of the
  original's viewport gates (`ksa-abstractions.lib/IvaForceRender.cs:107-108`); it was dormant either
  way. `scope/00-architecture-and-abstractions.md`
- ⚠️ **thug-life** — `RenderMainPass` (`:347`) now also runs per secondary viewport; still unverified live.
- Debris fragments (`Vehicle.IsDebris`) are now filtered out of `VehicleProvider.GetAllVehicles()`
  by default (`bool includeDebris = false`); `FindVehicle` and
  graffiti's decal pick opt back in (parts-now's unload gate did too, until its removal @5638). `kiwis-marbles`: cloth solvers snapshot before the weld prefix (one-frame
  lag for a chute near a welded body). `glass`: `UpdateProjection` prefix now also hits thumbnail cameras.
  `zippo`/`its-so-shiny`: light state now resolved via `Part.IsLightSwitchedOff()`, which
  still reads `LightIsActive` first — no change. `Part.DisplayName` now prefers the template name (labels).

**VERIFIED CLEAN this span**
- **Entire string-reflection watchlist (§4) resolves**, with the same member kinds and types.
- **Every Harmony patch-target signature unchanged** apart from `Viewport → IViewport`, all single
  overloads; `GameSettings.cs` byte-identical; `ExecuteNextVehicleSolvers` body identical.
- **GPU byte layouts identical** — `PerInstanceData` (both), `MaterialData`; `StateBitFlag` bits 11..31 unused.
- **Shaders** — `MeshIndirect.*`, `UnlitMesh.*`, `MaterialSet.glsl`, ring shaders byte-identical; anchors intact.
- **Frames** — `IParentBody`, `CelestialFrameMath`, `Camera` FOV members, `KinematicMeasurements`,
  `NavBallData`, `Situation` unchanged. No `Brutal*` decomp changes.

**Known-broken reconciliation:** `___Transform` and zippo `"Color"` are closed (stale rows corrected);
humble-arteest Vehicle Paint remains dead by design (4693); the "supermod never wires
`IvaForceRender.Patch`" note was stale (wired at `unscience/Patcher.cs:74`).

## Godzilla and shared physics handoff

See [vehicle physics — Godzilla](vehicle-physics.md#godzilla-godzilla--godzillalib) for the integration
map. New consumers: `Vehicle.Parts`, `CenterOfMassAsmb`, `IsDisposed`, `UpdateAfterPartTreeModification`;
`Part.SubParts`, `Scale`, `PositionParentAsmb`, `ResetCachedPosMatrixValues`, `RefreshScale`, `UpdateBounds`;
`PartTree.RecomputeAllDerivedData`; `JobSystems` solver waits; `KittenEva.Renderable` and
`CharacterAvatar.Core.Scale`. String reflection: existing `KittenRenderable._characterAvatar` is now
also used by Godzilla. Visual-only rendering adds guarded transpilers on
`Vehicle.UpdateRenderData(IViewport,int)` (5482: redirects its single `IsLargeEnoughToRender(Camera)` cull call) / `GetWorldMatrix(Camera)` (its `MeanRadius` cull
read), a `GetWorldMatrix` postfix, and a `PartTree.UpdateRenderData` matrix prefix/finalizer keyed
through `PartTree.OwningVehicle`. See the area map for exact signatures, COM math and limitations.
Independent colliders add `ColliderModule.SetScale(in ScaleFactors)` prefix/finalizer,
`ColliderModule.PositionVehicleAsmb` postfix, and private `Vehicle.UpdateCollisionGeometry()`
via an open delegate and bounds-preserving prefix/finalizer. Typed seams include `Part.PartParent`,
`ScaleTotal`, orientations/positions, `ColliderModule.NeedsColliderUpdate`, `ScaleFactors` and mutable
`VehicleProperties` nominal bounds. See the collider subsection for worker flags and coverage limits.
No new private field, shader or asset dependency. The `Program.PrepareFrame`
transpiler moved from Garry's Torch to `ksa-abstractions.lib/PhysicsFrameHook`; Garry's Torch registers
its weld callback, and Godzilla queues edits before it. `ScaleFactors` max-axis behavior limits Basic
XYZ collision fidelity. New StarMap/ISubmod consumers: `godzilla` development host and Unscience.

## BYO Music spatial playback

[Audio scope](audio.md) maps the new `ISubmod`/StarMap surface and all typed FMOD calls:
`GameAudio.System`, `FmodSystem.TryCreateStream/TryPlaySound`, `Sound.TryGetOpenState/TryRelease`,
`Channel.TryIsPlaying/TryStop/TrySetPaused/TrySetMode/TrySetLoopCount/TrySetVolume`, 3D
attributes/min-max distance/spread/Doppler setters, `SpatialAudio.PositionView/VelocityView`,
`ChannelGroupReference.ChannelGroup` and stock **SfxChannel** asset id (fixed @5949: the mod asked for
`"Sfx"`, the FMOD group name, which `ModLibrary` never held — pre-existing, see [audio](audio.md)). Existing vessel identity/disposal
APIs handle source loss. No new Harmony patch or reflection. The old SabotageMusic placeholder is
no longer referenced by the host UI; the legacy MusicPlayer library helper remains.

**Pyro runtime cycles:** existing `Universe.GetElapsedSeconds` and `VolumetricExhaustInstance.UpdateState`
now drive independent absolute-time On/Off phases via `PlumeEntry.EffectiveEnabled`. No new game
member or patch. See [exhaust scope](exhaust-plumes.md#runtime-onoff-cycling).

**Pebbles shared GLBs:** the existing game importer now receives managed `.unscience/glbs` paths.
Lazy file choices from shared `GlbLibrary` are frozen by `ClutterAssets.ResolveSelection` before
main/Workshop recipe assignment. Discovery changes no live GPU assets; no new game member or patch.
See [ground clutter](ground-clutter.md#shared-glb-importdiscovery) for copy/version/retirement invariants.

## Sphinx static placement integration (5402)

| Surface | Kind | Source / details | Consumer / status |
|---|---|---|---|
| `StaticObjectRenderer.UpdateRenderData(IViewport,int)` and `WriteCommandsPrePass(CommandBuffer,IViewport,int)` | Harmony postfix | `KSA/StaticObjectRenderer.cs:275,367` | sphinx; typed overloads, prepare matrices / opaque prepass |
| **Private** `StaticObjectRenderer.WriteCommandsColor(CommandBuffer,IViewport,int,VkPipeline,StaticObjectModel.DrawBucket)` | **String reflection watchlist**, Harmony postfix | `KSA/StaticObjectRenderer.cs:306`; full pipeline/global state must be bound at postfix | sphinx; Opaque/Blended only, exact parameter names matter |
| `StaticObjectRenderer` layouts; `StaticObjectModel.PerDrawData`; `Renderer` frame counters/limits; `ViewportRegistry.MAX_VIEWPORTS` | Render/GPU | Native static shader bindings, six-int24-byte material, 32-byte vertex, 64-byte instance | sphinx; private allocation, offsets asserted; see [statics.md](statics.md#gpu--shader-contract) |
| `StaticObject{.vert,.frag}`, `StaticObjectNormalIndirect.frag` | Shader assets / ABI | `Content/Core/Shaders/Mesh/`; direct draw ID0, set2 material/sampler, set3 matrix; native stock lighting sets retained | sphinx; alpha skips normal prepass; no new shaders or shadow casters |
| `Celestial` terrain/frame APIs; `Camera.GetPositionEgo/NearbyCelestial`; `Cursor.GetEgoRay`; `Vehicle.Parent`; providers | Direct game APIs | Body-fixed anchors, accurate terrain march and slope sampling | sphinx; see [complete typed surface](statics.md#harmony-and-typed-game-surface) |
| MeshReference host streams, TextureReference bindless handles; BufferEx/MappedMemory/descriptor/sampler/Vulkan draw APIs | Typed render APIs | Pebbles conversion + private uploads, per-frame/view aligned slices and device retirement | sphinx + shared `AssetUploadSubmission` / `ImportedPngTexture` in pebbles.lib |
| `SphinxSubmod : ISubmod`, host `SphinxPatches.Apply/Remove`, HotkeyGuard | Lifecycle | Unscience is distributed; Sphinx host is development-only | Registered; session cleanup and hidden-HUD updates |
| Live transform/PNG/UV controls; `StaticVertex.Uv` at byte 24; `AssetUploadSubmission`, transfer/vertex-input barrier and owning-device `WaitIdle` | Render/GPU update | UV scale then offset from original per-entry vertices; replace only private vertex buffers after completed upload and retirement wait | All maps share remapped UVs and Repeat sampling; failed texture changes retain previous resources; no new shader or patch target. See [statics.md](statics.md#gpu--shader-contract). |

Full scope and native acceptance: [statics.md](statics.md). Managed checks and compilation pass;
terrain interaction and Vulkan rendering/lifetime have not been exercised in-game here.

### Sphinx automatic collider surface (5402)

| Surface | Integration | Ownership / update check |
|---|---|---|
| `ConstraintSim.BeginStaticObjectPass`, `UpdateSimForSnappedOrigin` | Postfixes | Per-bubble poses from CCF origin/body and vehicle positions; no global shape mutation on solver threads. |
| `ConstraintSim.TryResetForPool`, `Dispose` | Prefixes | Detach owned handles before pool reuse/disposal. |
| `ConstraintSim.IsGroundSurfaceFor` | Postfix | Scoped ground-contact/EVA recognition by simulation + handle. |
| **Internal `KSA.NarrowPhaseCallbacks.AllowContactGeneration(int,CollidableReference,CollidableReference,ref float)`; `Sim` field** | **String-reflection / IL watchlist**, transpiler | Must contain exactly one `BepuHandles.IsGroundSurface` call; add Sphinx-owned handles while preserving all stock/Pebbles branches. |
| `ConstraintSim.UnlockShapes`, `ShapesUnlock`, Bepu `Box/Mesh/Triangle`, `Shapes.Add/RemoveAndDispose`, `BufferPool` | Typed shape allocation | Entry-owned shapes; two-sided triangle mesh or fitted box, bounded source triangle counts. |
| `ConstraintSim.Simulation/HandleToState`, `VehicleUpdateState.Origin/GetReadOnlyStates`, `BubbleOrigin.Parent/BubFrame/PositionBub`, `Simulation.Statics`, `StaticDescription/RigidPose` | Typed physics | Shared CCF surface basis; radius-aware proximity; update poses after origin snap and remove stale statics. |
| `JobSystems.VehicleSolver.Wait`, `ClothSolvers.Wait` | Synchronization | Main-thread mutations/unload wait before detaching handles and disposing shapes. |

See [Sphinx physics contract](statics.md#physics--collider-contract) for bounds, fallback behavior,
threading and outstanding native acceptance. Managed collider detection/transform tests do not
establish runtime contact filtering or physics correctness.

### Garry's Torch authored scale preservation

Garry's Torch and Godzilla share scale validation; the 0.05–20 widget drag range does not restrict
typed values, API edits, presets or animations. This changes accepted inputs without new game seams.

The red **Delete All Welds** control beside **Create Weld** reuses per-weld cleanup for every
entry (including disabled welds), restoring scales and releasing ownership; it is disabled for an
empty list. Collision restoration keeps the existing next-snapshot behavior; no new game seam.

`WeldEngine.Scaling` / `WeldScaleSnapshot` capture and restore per-source full-part scales,
preserve authored/animated SubPart local transforms, and multiply original XYZ only at full parts.
Dependencies: `PartTree.Parts` (full parts), `Part.Scale`, `Part.SubParts`, inherited
`Part.MatrixAsmb2VehicleAsmb` / `ScaleTotal` (`KSA/Part.cs:736,802`), and recursive
`Part.ResetCachedPosMatrixValues()` after parent writes. `KittenRenderable._characterAvatar`
remains reflected; `CharacterAvatar.Core.Scale` is now typed and captured instead of resetting
to 0.01. Unweld/unload restore changed surviving originals; managed baseline/inheritance,
animated local state, topology, repeatability and kitten correction checks cover these contracts.
Native acceptance remains in [vehicle physics](vehicle-physics.md).

## Scene save/load extension

See [saves.md](saves.md) for the authoritative lifecycle and cross-feature persistence map.
`NativeSaveHooks` patches `GameSave.Populate`, `UncompressedSave.Write/Load`,
`Universe.DeserializeSave(UniverseData)`, `Universe.LoadSystem(string)` and (@5949)
`SaveSystemSwap.RequestLoad(string,string,Action)` and `Program.SwapSystem(SystemTemplate)`, using the shared
`PhysicsFrameHook` for deferred world replacement. Save-local part addresses traverse
`Vehicle.Parts.Root`, `Part.TreeChildren`, `Part.SubParts` and verify `Part.Template.Id`.
Reset waits `JobSystems.OrbitSolvers/VehicleSolver/ClothSolvers/NearestOrbitAndPerformanceWorker` (renamed from `ConcurrentWorkers` @5480) and clears queued old-world edits. Since 5482 `UncompressedSave.Write()` returns `bool`: the sidecar is written only on `true` (`WriteFailed` otherwise), and a file load that never reaches `Universe.DeserializeSave` (KSA now catches unreadable universe files) is reported as a load failure.
The existing single Unscience Harmony owner installs/removes these hooks. Native constructor
metadata reconstruction (Iron Man) remains active before late feature replay. No new shader or
asset ID is introduced by the persistence foundation.


### Save adapter reflection watchlist additions

- Free Fallin `CanopyGpuAssets` reflects protected `KSA.AssetManager<T>.AssetMap` as
  `ConcurrentDictionary<Core.AssetName,T>` to remove only exact-owned generated material/texture
  slots before disposal. Shared/stock slots must never be removed. See [parachutes](parachutes.md).
- Kitten Animations `KittenPlaybackPhase` reflects protected `AnimatedRenderable.RuntimeAnim` and
  `BoneAnimRuntime.TimeSinceTransition` / `CurrentAnimation` for forced/frozen clip continuation;
  `SampleCurrentAnimation()` prepares the restored pose. Revalidate field shape, clip identity and
  clock units on game updates. See [characters](character-and-materials.md).
- Native dependency preflight reads `UniverseData.CelestialSystems`, vehicle parent/character/root,
  `PartInstance.InstanceOf/Children/SubPartInstances`, and resolves `ModLibrary.Get<PartTemplate>` /
  `Get<CharacterReference>` before reset. Full lifecycle/identity rules: [saves](saves.md).

## The Tick per-vessel indestructibility (2026-09-28, 5482)

Opt-in, scene-saved registry of exact vehicle instances that cannot be destroyed by forces.
Full area detail and update risks: [vehicle physics](vehicle-physics.md#the-tick-per-vessel-indestructibility).

| Game surface | Kind / consumer | Source @5482 | Contract |
|---|---|---|---|
| `Part.CrashTolerancePascals` getter | Harmony prefix; `the-tick.lib/TheTickPatches.cs`; both hosts | `KSA/Part.cs:858` | Typed `PropertyGetter`; return-type/instance validation. Registered owner (`Part.Tree?.OwningVehicle ?? FullPart.Tree?.OwningVehicle`) → `double.MaxValue`, skip original. Never writes `PartTemplate.CrashTolerance`. |
| `PhysicsBubble.DetectStructuralFailure(VehicleUpdateState, SimStep)` private static void (2-arg @5638) | Harmony prefix + postfix (string lookup, exact signature) | `KSA/PhysicsBubble.cs:1080` @5638 (`:958` @5482) | Null the `DestructionEvent` created during this call for registered `ReadOnlyVehicle`; pre-existing events and all telemetry preserved. Covers G-load and dynamic-pressure causes. Coexists with Kitchen Sink's transpiler. |
| `Part.Tree`, `Part.FullPart`, `PartTree.OwningVehicle`, `PartTree.Count` | direct API | `Part.cs:662,1171`; `PartTree.cs:46,134` | Worker-side owner lookup; part count label. |
| `VehicleUpdateState.DestructionEvent` / `.ReadOnlyVehicle` | direct write / identity | `VehicleUpdateState.cs:78,14` | Only written by the postfix above. |
| `Vehicle.IsDisposed`, `Vehicle.Id`, `Vehicle.Parts`; `VehicleProvider`, `ISubmod`, `ISaveParticipantSource` | liveness/labels; shared abstractions | `Vehicle.cs:618,605`; `ksa-abstractions.lib` | Prune per frame; version-1 `the-tick` saved ID array, order 20. |

**String-reflection watchlist addition:** `PhysicsBubble.DetectStructuralFailure` now has a second
consumer (the-tick). Installation validates static/void; a rename fails at `Apply` and is logged.
Semantic drift (destruction decided elsewhere, cached part tolerances) needs a manual recheck.

## Save Yourself timed auto saves (2026-09-28, 5482)

Opt-in timer (global `.unscience/save-yourself.toml` preference, not scene data) that writes native saves through KSA's own entry point. No Harmony patches.
Lifecycle detail: [saves](saves.md#save-yourself-auto-saves).

| Game surface | Kind / consumer | Source @5482 | Contract |
|---|---|---|---|
| `SaveName.TryAccept(string?, out string)` / `SaveName.MAX_LENGTH` | direct API; `ksa-abstractions.lib/GameSaveProvider.cs` | `KSA/SaveName.cs:60,8` | Native sanitising (letters/digits/space/`-`/`_`, 64 chars, reserved device names); refusal logs + alerts natively. Prefix cap 48 = 64 − 16-char suffix. |
| `UncompressedSave.Make(string) : GameSave?` static | direct API; `GameSaveProvider.TryMakeSave` | `KSA/UncompressedSave.cs:141` | Same call `GameSaves.MakeUncompressedSave` (`GameSaves.cs:274`, terminal `save`) makes: `Populate` → `Write`; null when the write fails. Existing hooks on `Populate`/`Write` fire unchanged. |
| `Program.IsEditorOpen`, `Universe.CurrentSystem` | direct API; `GameSaveProvider.CanSaveNow` | `Program.cs:476`; `Universe.cs:104` | Mirrors `GameSaves.RefusedInEditor` (`GameSaves.cs:198`) without its alert so a waiting timer never spams; no world → no save. |
| `ISubmod`, `KsaPaths.ModDataDir` | shared abstractions | `ksa-abstractions.lib` | Settings file under `.unscience`; no save participant. |

**Update risks:** `Make` becoming void or `TryAccept` changing shape fails at compile time.
Semantic drift to watch: `Make` no longer refreshing the save list, KSA adding its own overwrite
confirmation inside `Make`, or `RefusedInEditor` gaining new refusal conditions that
`CanSaveNow` does not mirror (the timer would then hit KSA's alert every interval).

## Kitchen Sink G-load protection (2026-09-13, 5402)

Reverified against **5438** during local/upstream reconciliation. The detector and end-frame caller
are source-identical, and no saved-record migration is needed. Current citations follow.

The Flexo Part/Subpart Test classes and KitchenSinkSolverPatch are removed, including Kitchen
Sink's part-transform/bounds/recompute reflection and Universe.ExecuteNextVehicleSolvers hook.
The retained editor/IVA surfaces and new protection feature are detailed in
[UI/customization](ui-customization.md#kitchen-sink).

| Game surface | Kind / consumer | Source @5438 | Contract |
|---|---|---|---|
| `PhysicsBubble.DetectStructuralFailure(VehicleUpdateState, SimStep)` private static void (2-arg @5638) | Harmony transpiler; `kitchen-sink.lib/GLoadProtectionPatches.cs`; installed by both hosts | `KSA/PhysicsBubble.cs:1080` @5638 (`:873` @5438) | Unchanged from 5402:782. Exact-signature string lookup; static/void and single GLoadFraction getter validation. |
| `StructuralLoad.GLoadFraction` getter | Typed IL match and filter insertion | `KSA/StructuralLoad.cs:15`; `PhysicsBubble.cs:890` | Unchanged from 5402:799. Filter only the G-destruction comparison input for selected targets. Do not change the stored load or pressure branch. |
| `VehicleUpdateState.ReadOnlyVehicle` | Typed identity lookup on physics worker | `KSA/VehicleUpdateState.cs:14` | Concurrent reference-identity registry; no name-based matching. |
| `Vehicle.IsDisposed`, inherited `Vehicle.Id` | Liveness and labels | `KSA/Vehicle.cs:617`; `KSA/Astronomical.cs:104` | Disabled protection on disposed targets; prune removed targets and keep replacements isolated. |
| `VehicleProvider.GetAllVehicles/FindVehicle`, `ISubmod.Update/Dispose`, `ISaveParticipantSource` | Shared abstraction/runtime reset/replay | `ksa-abstractions.lib` | Live identity registry plus separate kitchen-sink-g-load saved ID array; legacy IVA boolean preserved; reset/reconstruct/rebind lifecycle. |

**String-reflection watchlist addition:** `PhysicsBubble.DetectStructuralFailure` is resolved by
name with exactly `(VehicleUpdateState)`. A missing or ambiguous GLoadFraction read rejects
installation. Recheck decision semantics even if the lookup and build still pass.

**Removed watchlist consumer:** Kitchen Sink no longer invokes `PartTree.RecomputeStaticMass`
or patches `Universe.ExecuteNextVehicleSolvers`. Those retained elsewhere belong to their own
listed consumers.

Managed production patch checks pass in `kitchen-sink.tests`; native cart collisions, UI and
HUD-hidden acceptance remain open. No shader, asset, collision-shape or solver-setting changes.
