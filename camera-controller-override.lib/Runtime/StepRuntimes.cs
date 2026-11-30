using System;
using System.Collections.Generic;
using System.Linq;
using Brutal.Numerics;
using MeowSci.CameraControllerOverrideLib.Model;

namespace MeowSci.CameraControllerOverrideLib.Runtime;

/// <summary>Zoom, Spiral and ZoomToOffset: fixed start/end distances, optional angle sweep, roll and focus slide.</summary>
internal sealed class ZoomRuntime : StepRuntime
{
    private CameraPose _from, _to;

    public ZoomRuntime(CameraStep step) : base(step) { }

    protected override void OnBegin(CameraPose start)
    {
        var s = Step;
        _from = start;
        if (!s.StartFromCurrent)
        {
            _from = _from with { Distance = s.StartDistance * Scale };
            if (s.SetAngles) _from = _from with { Azimuth = s.StartAzimuth, Elevation = s.StartElevation };
        }

        _to = _from with { Distance = s.EndDistance * Scale };
        if (s.SetAngles)
        {
            // From the live camera take the short way round; explicit start angles sweep exactly as typed.
            double endAzimuth = s.StartFromCurrent
                ? _from.Azimuth + AngleMath.WrapDegrees(s.EndAzimuth - _from.Azimuth)
                : s.EndAzimuth;
            _to = _to with { Azimuth = endAzimuth, Elevation = s.EndElevation };
        }
        if (s.Kind == StepKind.Spiral) _to = _to with { Roll = _from.Roll + s.RollDegrees };
        if (s.Kind == StepKind.ZoomToOffset) _to = _to with { Focus = new double3(s.FocusX, s.FocusY, s.FocusZ) * Scale };
    }

    protected override CameraPose EvaluateAt(double t, double eased) => CameraPose.Lerp(_from, _to, eased);
}

/// <summary>Orbit / LoopyOrbit: azimuth sweep around the frame's up axis, optional elevation wave.</summary>
internal sealed class OrbitRuntime : StepRuntime
{
    public OrbitRuntime(CameraStep step) : base(step) { }

    protected override CameraPose EvaluateAt(double t, double eased)
    {
        double swept = Step.OrbitDegrees * eased;
        var pose = StartPose with { Azimuth = StartPose.Azimuth + swept };
        if (Step.Kind != StepKind.LoopyOrbit) return pose;

        // The wave follows the swept angle and fades in/out so the step starts and ends level.
        double phase = swept / Step.LoopIntervalDegrees * 2.0 * Math.PI;
        double wave = Math.Sin(phase) * Step.LoopAmplitudeDegrees * Math.Sin(Math.PI * t);
        return pose with { Elevation = PoseGeometry.ClampElevation(StartPose.Elevation + wave) };
    }
}

/// <summary>Pan: slide the camera along its own start axes while it keeps looking at the focus.</summary>
internal sealed class PanRuntime : StepRuntime
{
    private double3 _startPosition, _offset;

    public PanRuntime(CameraStep step) : base(step) { }

    protected override void OnBegin(CameraPose start)
    {
        var axes = PoseGeometry.ToVectors(start);
        _startPosition = axes.Position;
        _offset = (axes.Right * Step.PanRight + axes.Up * Step.PanUp + axes.Forward * Step.PanForward) * Scale;
    }

    protected override CameraPose EvaluateAt(double t, double eased)
        => PoseGeometry.LookingAt(_startPosition + _offset * eased, StartPose.Focus, StartPose);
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
        foreach (var child in _children) child.Begin(start, Scale);
    }

    protected override CameraPose EvaluateAt(double t, double eased)
    {
        double seconds = t * Duration;
        var pose = StartPose;
        foreach (var child in _children) pose += child.Evaluate(seconds) - StartPose;
        return pose;
    }
}
