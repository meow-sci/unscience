# Camera cutscene checks

`dotnet run --project camera-saves.tests` links the production `Model/`, `Runtime/` and
`Persistence/` sources of `camera-controller-override.lib` (plus the shared easing and save
serializer) and checks:

- pose geometry conventions and 200 random pose ↔ camera-vector round trips
- every step kind: fixed start/end distances independent of duration, angle sweeps (explicit vs
  shortest-way), target-radius scaling, roll, focus offset, orbit/loopy, pan axes, rotate, shake
  settling, hold, group composition, Move (keep / set to the short way / change by, look at target,
  distance never through the target)
- timelines: chaining, blend position and velocity continuity, cuts left unblended,
  return-to-start, hold-at-end, play-from-step; a large speed-mismatch spiral sequence (1,000,000 →
  100,000 → 200 m) never backs off, passes the target or loses speed continuity at 0.2–2 s blends
- leave-camera-at-end settle: nearest orbit-camera shot keeps position, removes roll/look-away,
  is level in a rotated orbit frame, refocuses an off-centre focus, takes the short way round
- editor rules: groups move as one entry, collapse, cancel
- scene saves through the real mapper and serializer: round trip, detached capture, invalid data,
  other data versions (older, newer, pre-versioning keyframe/cutscene shapes) ignored, not parsed
- preview speed: clamping, uniform time scaling (same path at 0.5×/2×/4× in 1/N the real time), never saved
- the cutscene library: save/list/load/delete, name rules, corrupt files

References `Brutal.Numerics.dll` from `$(KSAFolder)` (managed math only); no KSA.dll or native
game runs. Native camera playback and the orbit hand-back still need the in-game acceptance pass.
