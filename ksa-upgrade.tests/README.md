# KSA 5438/5482/5638/5707/5801/5901/5949 managed upgrade checks

## KSA 5949 compatibility

`Ksa5949Checks` reads CURRENT KSA.dll metadata for the 5949 seams the fixes depend on: the internal
`Part.GetReferenceWithChildren(ref uint, PartInstance, bool, EditorSnapshot.PreviousTransforms)`
overload Iron Man's anchor serializer resolves (and that the public wrapper, child recursion and
`PartTree.Serialize` reach it), the gas-generator rocket's two-core propellant rule Blinky's
`RocketFeedCheck` mirrors, slot-based clutter `ReleaseViewport`, and the move of clutter GPU buffers/maps
to `GroundClutterGpuResources` (with the curvature buffer leaving `TerrainData.Dispose`) that Pebbles
retirement walks. Running with `KSA_DLL_DIR` pointed at the 5901 DLL fails its first check.
`Ksa5901Checks` now pins CURRENT shapes for its two seams 5949 moved: Blinky binds `Rocket.Cores`
(5936 removed the `Rocket.Core` field) and the clutter slot is resolved by the caller (5919). The shared
probe gained `ParameterTypes`/`ReturnTypes` queries. See
[upgrade evidence and native acceptance](../plans/KSA_5949_UPGRADE.md).

## Camera cutscene orbit hand-back

`CameraCutsceneChecks` pins the private `OrbitController` members camera-controller-override's
"Leave camera at end" reaches by string reflection (`GetFrame2Ecl(IFollowable, CameraReferenceFrame)`
and the six `_prevView*`/`_*Vel` spring doubles), the public `Azimuth/Elevation/DistancePower` and
`OrbitView` pose fields, and that `OnFrame` still drives three `SpringInterpDriven` springs through
`GetFrame2Ecl`. A rename would otherwise fail silently at runtime (camera snaps back).

## KSA 5901 compatibility

`Ksa5901Checks` reads CURRENT KSA.dll metadata for every 5901 seam a fix depends on: `EngineController.Rockets`/`Rocket.Core`, `PartInstance.DropStaleConnectors` and its world/blueprint load callers, the `RecomputeRocketControls` Zero reset reached through `EnsureDerived`/`FlushDirtyDerived`, clutter slot resolution and the native `HasViewportSlot` guard, and the Crew Clock draw/anchor calls. Running with `KSA_DLL_DIR` pointed at the 5801 DLL fails it. The free-fallin live shader check now finds Content through the same build-time `KSAFolder` fallback as the probes instead of skipping on a plain run.

See [upgrade evidence and native acceptance](../plans/KSA_5901_UPGRADE.md).

The kitten animation hold port also checks CURRENT KSA.dll for the protected animation-clock fields
used by phase capture/replay, and verifies the pose hook follows native locomotion/condition selection.
Independent target ownership and save-adapter behavior are exercised by
[`kitten-animations.tests`](../kitten-animations.tests/README.md); native rendering remains pending.

## Immediate white part-paint investigation

`PaintCompilationChecks` exercises the production Harmony compiler prefix with non-null source:
exact bytes/options/path, stage/result, successful count, disabled native path and original-file
fallback after a compile exception. `Ksa5801Checks` requires untouched stock diagnostic source.
These fixtures run no native shader compiler. Separately, the investigation compiled 64 real
stock/painted GLSL binaries and compared their SPIR-V interfaces; native white glow is unresolved.
See [evidence and diagnostic A/B](../plans/HUMBLE_ARTEEST_5801_PAINT_INVESTIGATION.md).

## 5801 despawn / shutdown follow-up

`Ksa5801Checks` reads CURRENT KSA.dll metadata to verify native kill input dispatch occurs after
solver-result application and before render-list refresh; the former DOH physics handoff is later.
It checks the native destroy-input fields and the shared teardown used by normal EVA crew deaths.
Managed native input/paint/save regression cases live in `doh.tests`.
[Native kill follow-up](../plans/DOH_NATIVE_KILL_5801.md).

`ShutdownChecks` links production GameShutdownPatches and GraffitiSubmod.Lifetime. Actual Harmony
patches a native-independent Program.Dispose mirror, checked against CURRENT KSA.dll metadata. It
checks worker/device waits, feature release before native disposal, self-removal, callback failures,
late cleanup, unused Graffiti and image ownership without a pipeline. Vulkan itself is not executed.

See [evidence and native acceptance](../plans/DOH_DESPAWN_5801_FOLLOWUP.md).

## KSA 5801 compatibility

Ksa5707Checks now verifies the CURRENT 11-argument constructor chain. Ksa5801Checks checks the real DLL reflection watchlist, native yellow/purple flags, material field layout and production paint transforms against both CURRENT shaders (all blend modes, LF/CRLF). DataReferenceChecks links the actual graph/resolver helper; paint checks preserve every native low flag. These checks do not run native KSA, shaderc or Vulkan.

See [upgrade evidence and native acceptance](../plans/KSA_5801_UPGRADE.md).

Run from the repository root:

```sh
dotnet run --project ksa-upgrade.tests/ksa-upgrade.tests.csproj
```

The executable is a small managed regression suite for the KSA 5438, 5482, 5638 and 5707 integration fixes.
For 5438 it links the production `PropellantFeedDiagnostics` helper and the Free Fallin patch. For
5482 it links `PartRenderFilter` and the Vehicle Paint patches (sections below). The feed fixture
(`PropellantFeedFixture.cs`) supplies the managed `ResourceManager.ConsumptionOrder` surface and
exercises the production loop across null, zero-level, empty-level, later-level, reversed selected views and
same-stage selected spans. Those arrays represent the view already selected by KSA; native flow
graph construction and the filtering/reversal decisions are outside this executable's boundary.
The supplied KSA DLL is Windows x64 and cannot be loaded by the macOS ARM64 test runner, so the
fixture intentionally models only this managed order surface; it does not copy decompiled game
sources or construct a native-backed resource graph.

The parts-now bundle-validator (V8) checks were removed together with the parts-now mod at 5638.

The Free Fallin checks link the production Harmony patch and run it against a no-op `Draw` method.
They cover distinct original handles, repeated override changes, a late-spawn canopy, external
material changes that must survive restoration, re-enable capture of a new original, repeated
restore, and unpatch cleanup. The render fixture has no GPU or native behavior; it exists only to
exercise the production capture/replacement/restore ownership logic.

`FreeFallinShaderChecks` links production `free-fallin.lib/CanopyShaderSource.cs` (no game types). It
parses `SET_TEXTURE`/`SET_MATERIAL` from the verbatim 5638 `ModelPbr.frag` header (5, 1) and the 5482
ordering (1, 2), using LF, Windows CRLF and mixed line endings. It also checks a final define without
a line terminator. Every format requires fail-closed errors for missing, commented-out, conflicting,
non-numeric, shared or set-0 defines and a disagreeing partner fragment. Separate patch checks reject
a skinned vertex shader that already declares sets or uses varying location 3, and missing anchors.
When `KSAFolder` points beside a KSA `Content` tree it also derives the sets from, and patches, the
live `Model.vert`, `Model_Skinned.vert` and
`ModelPbr.frag`, cross-checking both partner fragments. It repeats the live-source checks after
converting all five shader inputs to CRLF and mixed endings; otherwise it prints a SKIP line. The
line-ending regressions call the production parser, not a test copy. They reproduced the Windows
`no longer defines SET_TEXTURE` error before the parser fix. No GPU shader compiler runs here.

## KSA 5482 render-data checks

`RenderDataFixture.cs` models only the 5482 part render-data members (with the 5638 gates) that the
linked production code reflects, patches or calls: `PartTreeRenderData` with private nested `Batch`/`DynamicBatch`/`GlassBatch`
(`Model`, `Parts`, `Count`, `StateBitFlags`), the public `Compose`/`ComposeDynamic`/`ComposeGlass`
with the stock signature, `EnsureBuilt`, `InvalidateStates`, and the private
`WriteState`/`WriteDynamicState`. It also models `PartModel`, `PartModelDynamic` and `PartModelGlass`
per-viewport instance and dent lists, `Part.FullPart`, `IViewport` (`State`, `OptionFlags`, `Mode`),
`ViewportOptionFlags`, `ViewportStateFlags` and the 5638 `ViewportEx.RendersInterior()` interior gate
(IVA mode or `InsideVehicle`), which `Compose` applies to internal models.
Instance lists hold part tags and dent lists hold tag + 1000, so compaction order and alignment are
observable. Brutal numerics are minimal stand-ins; no decompiled game source is copied.

`RenderFilterChecks` links production `PartRenderFilter` and applies its real Harmony patches. It
covers:

- no owner leaves every instance rendering;
- two owners (blinky-style and shiny-style predicates) share one compaction in slot order;
- instances already queued for the same model by another vehicle are left untouched;
- sub-parts are judged by their full part;
- static and dynamic dent lists stay aligned;
- ranges with no hidden parts are unchanged, and glass compacts;
- non-raster submissions, misaligned dent lists and viewports without `RenderPartModels` are left
  unchanged (fail open);
- unregistering one owner keeps the other, and the last owner uninstalls the patches;
- internal models stay hidden outside interior views, and inside-vehicle (crew portrait) and IVA views
  compose and compact them with aligned dents;
- a throwing predicate disables filtering instead of breaking composition.

`VehiclePaintChecks` links production `VehiclePaint` and `VehiclePaintPatches`. `VehiclePaintFixture.cs`
provides compile-only shader stubs: `ShaderModuleUtils`, `CompileOptions`, `Device` and a
`VehiclePaintShaders` stand-in. State checks return no source; compilation-prefix checks provide
byte arrays and inspect forwarding/fallback. No native shader is compiled. The
checks cover:

- all four seams attach, including the private nested-batch writers bound as `object`;
- unpainted parts keep stock bits;
- per-part paint reaches static slots, and template paint reaches dynamic slots;
- an unchanged paint state never invalidates, and each change invalidates exactly once;
- clearing paint and uninstalling the shaders rewrite stock bits;
- a newly seen tree is built once;
- removal detaches every seam.

These fixtures exercise managed ordering, compaction and cache-invalidation logic only. They do not
run `PartTreeRenderData`'s real batching, GPU upload, shadow culling, raytraced IVA submission or
the patched GLSL. Hiding and painting in the main, portrait, shadow and IVA views still need an
in-game pass on 5482.

## Capsule glass experiment checks (5541)

`CapsuleGlassChecks` links production `CapsuleGlassExperiment`, `IvaForceRender` and
`PartRenderFilter`. Thirty checks apply actual Harmony constructor/compose patches against
managed fixtures: exact model IDs despite renamed part instances, both windows on multiple
capsules, sibling hull/similar ID isolation, native glass retained, instance/dent alignment,
independent IVA owner orders and preference changes, late-model capture, shadow-proxy isolation,
coexistence with full-part filter owners and actual unpatch restoration. Current checks also cover
editor visibility with both switches off, newly constructed editor models, all four switch
combinations, restoration while still editing, and native IVA/inside-vehicle views with both off.
The off-in-editor assertion reproduces the removed unconditional editor hook's failure. A
crew-portrait (`InsideVehicle`) view still matches the IVA result with the experiment on and
renders its native cabin with it off. The fixture models native interior raster gates but has no Vulkan or ray tracing
renderer. Native window
alignment, depth, tint, exterior lighting and live save/load acceptance remain pending.

## Consolidated patch startup diagnostics (5638)

`PatchApplicationChecks` links production `unscience/PatchApplicationReport.cs` without game types.
Ten checks execute successful actions, a real reflection-wrapped failure with two inner errors,
a subsequent successful action and an independent second failure. They verify action ordering,
failure isolation, complete retained/logged exceptions and stacks, all failed names and measured
summary counts. A fresh report also exercises an absent optional controller and has no failures
from the earlier run. These are runtime startup diagnostics; no saved configuration is added.
They do not prove that native Harmony targets install or that optional self-disabled features run.

## Boundary

The test does not prove native resource graph construction or renderer behavior. The upgrade
workflow should pair it with a metadata-only check of the supplied current KSA DLL's `ResourceManager`/`FlowOrder<Tank>` members and the live-game
acceptance checks documented in `scope/`.

## KSA 5707 metadata checks

`Ksa5707Checks.cs` links the shared metadata-only `KsaAssemblyProbe` (from `kitchen-sink.tests`, plus its
`KsaAssemblyProbe.Members.cs` constructor/overload queries) and the dependency-free
`pebbles.lib/Runtime/ClutterMaterialBindings.cs`. Against the real `KSA.dll` (never loaded or run) it proves:

- `Part` has the private 11-argument constructor Iron Man patches, the save-load, public 4-argument and
  `PartCloner` copy constructors exist, and **every** other constructor chains to the private one — the
  invariant that lets one patch restore anchors on every path (rev 5643);
- the `ClutterEcotypeRenderData` methods calling `GroundClutterRenderer.get_MaterialBuffer` or
  `GetMaterialIndex` are exactly Pebbles' redirect list (so a future stock pipeline cannot be missed),
  each with one overload and one binding (rev 5677 added the depth-normal pre-pass);
- `StaticObjectRenderer.WriteCommandsColor` still skips a null pipeline, which Sphinx's postfix mirrors (rev 5640).

The current constructor-chain checks pass on 5801 and reject the prior 5707/5638 seams. Without a resolvable `KSA.dll` they print a WARN and skip.

## War Paint visor ownership

`KittenVisorChecks.cs` links the production relocated `KittenVisorPatches` with the real Harmony
package and native-independent draw fixtures. It installs the transpiler and verifies default shown
state, glass-only gating in multiple views, global behavior for new kittens, re-enabling, and
reset/native drawing after targeted removal. No GPU rendering is exercised. The visor save field
remains unchanged in the Humble v1 adapter; native save/visual acceptance is documented in
[the War Paint checklist](../plans/WAR_PAINT_PRESET_EDITOR.md).
