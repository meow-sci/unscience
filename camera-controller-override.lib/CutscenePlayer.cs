using System;
using System.Diagnostics;
using KSA;
using MeowSci.CameraControllerOverrideLib.Game;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.CameraControllerOverrideLib.Runtime;
using MeowSci.KsaAbstractions;

namespace MeowSci.CameraControllerOverrideLib;

public enum PlaybackState
{
    Stopped,
    Playing,
    Paused,
}

/// <summary>
/// Plays a <see cref="Cutscene"/> on the main camera. Driven once per frame from the
/// <c>OrbitController</c>/<c>FlyController.OnFrame</c> prefix; while it returns true the stock
/// controller update is skipped.
/// </summary>
/// <remarks>
/// Play snapshots the cutscene, so edits during playback apply to the next run. The timeline is
/// built on the first frame from the live camera pose relative to its follow target.
/// </remarks>
public sealed class CutscenePlayer
{
    private const double ControllerRebindSeconds = 0.25;

    private Cutscene? _cutscene;
    private int _firstStep;
    private CutsceneTimeline? _timeline;
    private IFollowable? _target;
    private TargetFrame _lockedFrame;
    private double _scale = 1;
    private Controller? _controller;
    private readonly Stopwatch _sinceControllerUpdate = new();

    private double _speed = 1.0;

    public PlaybackState State { get; private set; } = PlaybackState.Stopped;

    /// <summary>
    /// Preview speed multiplier (0.1×–10×) applied to cutscene time, for previewing long cutscenes
    /// quickly or checking a moment slowly. Session-only: deliberately not part of the cutscene,
    /// the library or scene saves, and kept across Play/Stop. Also applies to step previews.
    /// </summary>
    public double Speed
    {
        get => _speed;
        set => _speed = PlaybackClock.ClampSpeed(value);
    }
    public double Elapsed { get; private set; }
    /// <summary>Total play time including return-to-start or the orbit settle (estimated until the first frame builds the timeline).</summary>
    public double Duration => _timeline == null ? EstimatedDuration() : _timeline.Duration + SettleTime;
    public int CurrentStepIndex => _timeline?.StepIndexAt(Math.Min(Elapsed, _timeline.Duration)) ?? _firstStep;
    public bool IsReturning => _timeline?.IsReturning(Elapsed) ?? false;
    /// <summary>Easing out roll/look-away into a shot the orbit camera can hold ("leave camera at end").</summary>
    public bool IsSettling => _timeline != null && Settles && Elapsed > _timeline.Duration;

    /// <summary>"Leave camera at end" on the orbit camera: settle before handing back. The fly camera keeps the exact end pose.</summary>
    private bool Settles => _cutscene?.Settings.HoldAtEnd == true && _controller is OrbitController;
    private double SettleTime => Settles ? _cutscene!.Settings.SettleDuration : 0;
    /// <summary>Last notable playback event (errors, hand-back failures) for the UI.</summary>
    public string? StatusMessage { get; private set; }

    /// <summary>Play <paramref name="cutscene"/> from <paramref name="firstStep"/> starting at the live camera.</summary>
    public void Play(Cutscene cutscene, int firstStep = 0)
    {
        _cutscene = cutscene.Clone();
        _firstStep = Math.Clamp(firstStep, 0, Math.Max(0, _cutscene.Steps.Count - 1));
        _timeline = null;
        _target = null;
        _controller = null;
        Elapsed = 0;
        StatusMessage = null;
        State = _cutscene.Steps.Count > 0 ? PlaybackState.Playing : PlaybackState.Stopped;
    }

    /// <summary>Preview one step from the live camera, then glide back so it can be previewed again.</summary>
    public void Preview(CameraStep step, CutsceneSettings settings)
    {
        var preview = new Cutscene { Name = "Preview", Settings = settings.Clone() };
        preview.Settings.HoldAtEnd = false;
        preview.Settings.ReturnToStart = true;
        preview.Settings.ReturnDuration = Math.Min(preview.Settings.ReturnDuration, 1.5);
        preview.Steps.Add(step.Clone());
        Play(preview);
    }

    public void Pause()
    {
        if (State == PlaybackState.Playing) State = PlaybackState.Paused;
    }

    public void Resume()
    {
        if (State == PlaybackState.Paused) State = PlaybackState.Playing;
    }

    /// <summary>Stop immediately; the stock camera takes over from its own (pre-cutscene) state.</summary>
    public void Stop()
    {
        State = PlaybackState.Stopped;
        _timeline = null;
        _target = null;
        _controller = null;
        _cutscene = null;
        Elapsed = 0;
    }

    /// <summary>Advance and apply one frame. Returns true to skip the stock controller update.</summary>
    public bool Update(Controller controller, Camera camera, double deltaTime)
    {
        if (State == PlaybackState.Stopped || !ViewportRegistry.IsMainCamera(camera)) return false;
        if (!ClaimController(controller)) return true;

        try
        {
            if (_timeline == null && !BuildTimeline(camera)) return false;
            if (camera.Following != _target)
            {
                Fail("Follow target changed; playback stopped.");
                return false;
            }

            double total = Duration;
            if (State == PlaybackState.Playing) Elapsed = PlaybackClock.Advance(Elapsed, deltaTime, _speed, total);
            var frame = _cutscene!.Settings.LockFrameAtStart ? _lockedFrame : TargetFrame.Resolve(_target!, _cutscene.Settings.Frame);
            CameraRig.Apply(camera, frame, PoseAt(frame));

            if (State == PlaybackState.Playing && Elapsed >= total) Finish(controller);
            return true;
        }
        catch (Exception ex)
        {
            Fail($"Playback error: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Only one controller drives playback per frame. A different controller (camera mode switch)
    /// takes over once the previous one has stopped updating.
    /// </summary>
    private bool ClaimController(Controller controller)
    {
        if (_controller != null && controller != _controller && _sinceControllerUpdate.Elapsed.TotalSeconds < ControllerRebindSeconds)
            return false;
        _controller = controller;
        _sinceControllerUpdate.Restart();
        return true;
    }

    private bool BuildTimeline(Camera camera)
    {
        _target = camera.Following;
        if (_target == null)
        {
            Fail("The camera has no follow target; cutscenes play relative to a target.");
            return false;
        }
        var settings = _cutscene!.Settings;
        _lockedFrame = TargetFrame.Resolve(_target, settings.Frame);
        _scale = CameraRig.DistanceScale(_target, settings);
        var start = CameraRig.Capture(camera, _lockedFrame);
        _timeline = new CutsceneTimeline(_cutscene.Steps, _firstStep, start, _scale, settings);
        Console.WriteLine($"[CutscenePlayer] '{_cutscene.Name}' from step {_firstStep + 1}: {_timeline.Duration:F2}s, start {start}");
        return true;
    }

    /// <summary>Timeline pose, or during the settle phase the blend into the nearest orbit-camera shot.</summary>
    private CameraPose PoseAt(TargetFrame frame)
    {
        var timeline = _timeline!;
        if (!IsSettling || _controller is not OrbitController orbit) return timeline.Evaluate(Math.Min(Elapsed, timeline.Duration));

        var end = timeline.EndPose;
        if (OrbitHandback.TryGetOrbitGeometry(orbit, out var orbitFrame, out var focusCce) != null) return end;
        var shot = OrbitSettle.NearestOrbitPose(end, frame.ToLocal(focusCce),
            frame.ToLocal(orbitFrame.X), frame.ToLocal(orbitFrame.Y), frame.ToLocal(orbitFrame.Z));
        var s = _cutscene!.Settings;
        double t = s.SettleDuration > 0 ? (Elapsed - timeline.Duration) / s.SettleDuration : 1.0;
        return OrbitSettle.Blend(end, shot, EasingHelper.ApplyEasing(t, s.SettleEasing, s.SettlePowerStart, s.SettlePowerEnd));
    }

    private void Finish(Controller controller)
    {
        string? message = null;
        if (_cutscene!.Settings.HoldAtEnd && controller is OrbitController orbit)
        {
            string? error = OrbitHandback.TrySync(orbit);
            if (error != null) message = $"Could not hand the camera back at the end pose: {error}.";
        }
        Stop();
        StatusMessage = message;
        if (message != null) Console.WriteLine($"[CutscenePlayer] {message}");
    }

    private void Fail(string message)
    {
        Stop();
        StatusMessage = message;
        Console.WriteLine($"[CutscenePlayer] {message}");
    }

    private double EstimatedDuration()
    {
        if (_cutscene == null) return 0;
        double total = 0;
        for (int i = _firstStep; i < _cutscene.Steps.Count; i++) total += _cutscene.Steps[i].EffectiveDuration;
        var s = _cutscene.Settings;
        return total + (s.HoldAtEnd ? s.SettleDuration : s.ReturnToStart ? s.ReturnDuration : 0);
    }
}
