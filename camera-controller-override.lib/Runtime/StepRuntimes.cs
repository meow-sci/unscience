using System;
using System.Collections.Generic;
using System.Linq;
using Brutal.Numerics;
using MeowSci.CameraControllerOverrideLib.Model;

namespace MeowSci.CameraControllerOverrideLib.Runtime;

/// <summary>
/// Zoom, Spiral and ZoomToOffset: fixed end distance, optional end angles, roll and focus slide.
/// They continue from the previous step; only the cutscene's opening step may use an explicit
/// start distance/angles (a cut from the live camera at Play).
/// </summary>
internal sealed class ZoomRuntime : StepRuntime
{
    private CameraPose _from, _to;

    public ZoomRuntime(CameraStep step) : base(step) { }

    protected override void OnBegin(CameraPose start)
    {
        var s = Step;
        _from = start;
        bool explicitStart = IsOpening && !s.StartFromCurrent;
        if (explicitStart)
        {
            _from = _from with { Distance = s.StartDistance * Scale };
            if (s.SetAngles) _from = _from with { Azimuth = s.StartAzimuth, Elevation = s.StartElevation };
        }

        _to = _from with { Distance = s.EndDistance * Scale };
        if (s.SetAngles)
        {
            // Continuing: take the short way round; explicit opening start angles sweep exactly as typed.
            double endAzimuth = explicitStart
                ? s.EndAzimuth
                : _from.Azimuth + AngleMath.WrapDegrees(s.EndAzimuth - _from.Azimuth);
            _to = _to with { Azimuth = endAzimuth, Elevation = s.EndElevation };
        }
        if (s.Kind == StepKind.Spiral) _to = _to with { Roll = _from.Roll + s.RollDegrees };
        if (s.Kind == StepKind.ZoomToOffset) _to = _to with { Focus = new double3(s.FocusX, s.FocusY, s.FocusZ) * Scale };
    }

    protected override CameraPose EvaluateAt(double t, double eased) => CameraPose.Lerp(_from, _to, eased);
}

/// <summary>
/// Orbit / LoopyOrbit: the camera circles the focus around its own (rolled) up axis at the start
/// of the step, which is always perpendicular to the line of sight, so the camera always travels
/// a full circle around the target whatever the frame (a frame-axis azimuth sweep degenerates to
/// an on-the-spot spin when the camera sits near that axis). Positive degrees move the camera to
/// its right. Loopy adds a wave that tilts the camera above/below the orbit plane.
/// </summary>
internal sealed class OrbitRuntime : StepRuntime
{
    private double3 _axis, _offset, _forward, _up;
    private double _azimuthRate;
    private CameraPose _origin;

    public OrbitRuntime(CameraStep step) : base(step) { }

    protected override void OnBegin(CameraPose start)
    {
        var camera = PoseGeometry.ToVectors(start);
        double3 toFocus = PoseGeometry.ViewDirection(start.Azimuth, start.Elevation);
        _axis = AngleMath.Rotate(PoseGeometry.LevelUp(start.Azimuth, start.Elevation), toFocus, start.Roll);
        _offset = camera.Position - start.Focus;
        _forward = camera.Forward;
        _up = camera.Up;
        // Unwrap hint: when the orbit is roughly horizontal in the frame, azimuth advances with the sweep.
        double alignment = _axis.Z;
        _azimuthRate = Math.Abs(alignment) > 0.3 ? Math.Sign(alignment) : 0.0;
        _origin = Reconstruct(_offset, _forward, _up, 0);
    }

    protected override CameraPose EvaluateAt(double t, double eased)
    {
        double swept = Step.OrbitDegrees * eased;
        double3 offset = AngleMath.Rotate(_offset, _axis, swept);
        double3 forward = AngleMath.Rotate(_forward, _axis, swept);
        double3 up = AngleMath.Rotate(_up, _axis, swept);

        if (Step.Kind == StepKind.LoopyOrbit)
        {
            // The wave follows the swept angle and fades in/out so the step starts and ends on the orbit plane.
            double phase = swept / Step.LoopIntervalDegrees * 2.0 * Math.PI;
            double wave = Math.Sin(phase) * Step.LoopAmplitudeDegrees * Math.Sin(Math.PI * t);
            double3 tilt = AngleMath.NormalizeOr(double3.Cross(offset, _axis), double3.Cross(forward, up));
            offset = AngleMath.Rotate(offset, tilt, wave);
            forward = AngleMath.Rotate(forward, tilt, wave);
            up = AngleMath.Rotate(up, tilt, wave);
        }

        // Apply only the change since t=0, so the step starts exactly on StartPose even where
        // rebuilding a pose from vectors is not exact (near the frame's poles).
        return StartPose + (Reconstruct(offset, forward, up, swept) - _origin);
    }

    private CameraPose Reconstruct(double3 offset, double3 forward, double3 up, double swept)
        => PoseGeometry.FromCamera(StartPose.Focus + offset, forward, double3.Cross(forward, up), StartPose.Focus,
            StartPose.Azimuth + swept * _azimuthRate, StartPose.Roll);
}

/// <summary>Pan: slide the camera along its own start axes while it keeps looking at the focus.</summary>
internal sealed class PanRuntime : StepRuntime
{
    private double3 _startPosition, _offset;
    private CameraPose _origin;

    public PanRuntime(CameraStep step) : base(step) { }

    protected override void OnBegin(CameraPose start)
    {
        var axes = PoseGeometry.ToVectors(start);
        _startPosition = axes.Position;
        _offset = (axes.Right * Step.PanRight + axes.Up * Step.PanUp + axes.Forward * Step.PanForward) * Scale;
        _origin = PoseGeometry.LookingAt(_startPosition, StartPose.Focus, StartPose);
    }

    // Change since t=0 on top of StartPose: starts exactly where the previous step ended.
    protected override CameraPose EvaluateAt(double t, double eased)
        => StartPose + (PoseGeometry.LookingAt(_startPosition + _offset * eased, StartPose.Focus, StartPose) - _origin);
}

/// <summary>Rotate, Shake and Hold: camera stays put, only the look deviation changes.</summary>
internal sealed class LookRuntime : StepRuntime
{
    public LookRuntime(CameraStep step) : base(step) { }

    protected override CameraPose EvaluateAt(double t, double eased) => Step.Kind switch
    {
        StepKind.Rotate => StartPose with
        {
            LookYaw = StartPose.LookYaw + Step.YawDegrees * eased,
            LookPitch = Math.Clamp(StartPose.LookPitch + Step.PitchDegrees * eased, -89.0, 89.0),
        },
        // Envelope sin(πt) makes the shake start and settle exactly on the original view.
        StepKind.Shake => StartPose with
        {
            LookYaw = StartPose.LookYaw
                + Math.Sin(eased * Step.ShakeCount * 2.0 * Math.PI) * Step.ShakeAmplitudeDegrees * Math.Sin(Math.PI * t),
        },
        _ => StartPose,
    };
}

/// <summary>Group: every child starts from the same pose; their changes are summed.</summary>
internal sealed class GroupRuntime : StepRuntime
{
    private readonly List<StepRuntime> _children;

    public GroupRuntime(CameraStep step) : base(step)
        => _children = step.Children.Select(Create).ToList();

    protected override void OnBegin(CameraPose start)
    {
        foreach (var child in _children) child.Begin(start, Scale, IsOpening);
    }

    protected override CameraPose EvaluateAt(double t, double eased)
    {
        double seconds = t * Duration;
        var pose = StartPose;
        foreach (var child in _children) pose += child.Evaluate(seconds) - StartPose;
        return pose;
    }
}

/// <summary>
/// Move: always starts from the current camera, so it can smoothly take over after steps whose end
/// shot is hard to predict (orbits), then eases each value to a set target or by a set amount.
/// </summary>
internal sealed class MoveRuntime : StepRuntime
{
    private CameraPose _to;

    public MoveRuntime(CameraStep step) : base(step) { }

    protected override void OnBegin(CameraPose start)
    {
        var s = Step;
        _to = start with
        {
            Distance = Math.Max(PoseGeometry.MinDistance, Resolve(s.MoveDistanceMode, start.Distance, s.MoveDistance * Scale, wraps: false)),
            Azimuth = Resolve(s.MoveAzimuthMode, start.Azimuth, s.MoveAzimuth, wraps: true),
            Elevation = PoseGeometry.ClampElevation(Resolve(s.MoveElevationMode, start.Elevation, s.MoveElevation, wraps: false)),
            Roll = Resolve(s.MoveRollMode, start.Roll, s.MoveRoll, wraps: true),
        };
        if (s.MoveLookAtTarget)
            _to = _to with
            {
                LookYaw = start.LookYaw + AngleMath.WrapDegrees(-start.LookYaw),
                LookPitch = 0,
            };
    }

    /// <summary>Target for one value; "set to" angles go the short way round from the current value.</summary>
    private static double Resolve(MoveMode mode, double current, double value, bool wraps) => mode switch
    {
        MoveMode.SetTo => wraps ? current + AngleMath.WrapDegrees(value - current) : value,
        MoveMode.ChangeBy => current + value,
        _ => current,
    };

    protected override CameraPose EvaluateAt(double t, double eased) => CameraPose.Lerp(StartPose, _to, eased);
}

/// <summary>Snap: zero-length cut to a complete, explicit pose. The next step continues from it.</summary>
internal sealed class SnapRuntime : StepRuntime
{
    public SnapRuntime(CameraStep step) : base(step) { }

    protected override CameraPose EvaluateAt(double t, double eased)
    {
        var s = Step;
        return new CameraPose(new double3(s.SnapFocusX, s.SnapFocusY, s.SnapFocusZ) * Scale, s.SnapDistance * Scale,
            s.SnapAzimuth, PoseGeometry.ClampElevation(s.SnapElevation), s.SnapRoll, s.SnapLookYaw, s.SnapLookPitch);
    }
}
