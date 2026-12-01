using System.Collections.Generic;
using System.Linq;
using MeowSci.KsaAbstractions;

namespace MeowSci.CameraControllerOverrideLib.Model;

/// <summary>
/// One authored cutscene step. A plain, serializable recipe: every field is in the target's
/// reference frame (see <see cref="CutsceneFrame"/>) and contains no live game objects, so a
/// cutscene replays the same way on any vehicle. Only the fields relevant to <see cref="Kind"/>
/// are read; the rest keep their defaults.
/// </summary>
/// <remarks>
/// Angles are degrees. Azimuth is the camera's position around the target (0 = behind,
/// 90 = right side, 180 = in front); elevation is the camera's height angle (positive = above,
/// looking down). Distances are metres, or target radii when
/// <see cref="CutsceneSettings.ScaleToTargetSize"/> is set.
/// </remarks>
public sealed class CameraStep
{
    // ---- common ----
    public StepKind Kind { get; set; }
    public double Duration { get; set; } = 4;
    public EasingType Easing { get; set; } = EasingType.EaseInOut;
    public double PowerStart { get; set; } = 3;
    public double PowerEnd { get; set; } = 3;

    // ---- zoom family (Zoom, Spiral, ZoomToOffset) ----
    /// <summary>Start from wherever the camera is when the step begins (ignores StartDistance and start angles).</summary>
    public bool StartFromCurrent { get; set; } = true;
    public double StartDistance { get; set; } = 100;
    public double EndDistance { get; set; } = 30;
    /// <summary>Animate the viewing angle; when false the camera keeps its current direction.</summary>
    public bool SetAngles { get; set; }
    public double StartAzimuth { get; set; }
    public double StartElevation { get; set; } = 15;
    public double EndAzimuth { get; set; }
    public double EndElevation { get; set; } = 15;
    /// <summary>Spiral: roll around the line of sight over the step.</summary>
    public double RollDegrees { get; set; } = 360;
    /// <summary>ZoomToOffset: focus point on the target (frame axes X = forward, Y = left, Z = up).</summary>
    public double FocusX { get; set; }
    public double FocusY { get; set; }
    public double FocusZ { get; set; } = 1;

    // ---- orbit family ----
    public double OrbitDegrees { get; set; } = 360;
    /// <summary>LoopyOrbit: degrees of orbit per full elevation wave.</summary>
    public double LoopIntervalDegrees { get; set; } = 90;
    /// <summary>LoopyOrbit: wave amplitude above/below the orbit plane.</summary>
    public double LoopAmplitudeDegrees { get; set; } = 15;

    // ---- pan (camera axes at step start) ----
    public double PanRight { get; set; } = 10;
    public double PanUp { get; set; }
    public double PanForward { get; set; }

    // ---- rotate ----
    /// <summary>Positive = look right.</summary>
    public double YawDegrees { get; set; } = 30;
    /// <summary>Positive = look up.</summary>
    public double PitchDegrees { get; set; }

    // ---- shake ----
    public int ShakeCount { get; set; } = 4;
    public double ShakeAmplitudeDegrees { get; set; } = 5;

    // ---- move (always starts from the current camera) ----
    public MoveMode MoveDistanceMode { get; set; }
    public double MoveDistance { get; set; } = 100;
    public MoveMode MoveAzimuthMode { get; set; } = MoveMode.ChangeBy;
    public double MoveAzimuth { get; set; } = 90;
    public MoveMode MoveElevationMode { get; set; }
    public double MoveElevation { get; set; } = 15;
    public MoveMode MoveRollMode { get; set; }
    public double MoveRoll { get; set; }
    /// <summary>Also ease any look-away (Rotate yaw/pitch) back to looking at the focus.</summary>
    public bool MoveLookAtTarget { get; set; }

    // ---- snap (instant, complete pose) ----
    public double SnapDistance { get; set; } = 100;
    public double SnapAzimuth { get; set; }
    public double SnapElevation { get; set; } = 15;
    public double SnapRoll { get; set; }
    /// <summary>Look-away from the focus, positive = right.</summary>
    public double SnapLookYaw { get; set; }
    /// <summary>Look-away from the focus, positive = up.</summary>
    public double SnapLookPitch { get; set; }
    /// <summary>Look-at point on the target (frame axes), usually the centre.</summary>
    public double SnapFocusX { get; set; }
    public double SnapFocusY { get; set; }
    public double SnapFocusZ { get; set; }

    // ---- group ----
    public List<CameraStep> Children { get; set; } = new();

    /// <summary>A step of <paramref name="kind"/> with sensible cutscene defaults.</summary>
    public static CameraStep CreateDefault(StepKind kind)
    {
        var step = new CameraStep { Kind = kind };
        switch (kind)
        {
            case StepKind.Spiral: step.Duration = 6; break;
            case StepKind.ZoomToOffset: step.EndDistance = 10; break;
            case StepKind.Orbit: step.Duration = 8; step.Easing = EasingType.Linear; break;
            case StepKind.LoopyOrbit: step.Duration = 10; step.OrbitDegrees = 720; step.Easing = EasingType.Linear; break;
            case StepKind.Rotate: step.Duration = 3; break;
            case StepKind.Shake: step.Duration = 1.5; step.Easing = EasingType.Linear; break;
            case StepKind.Hold: step.Duration = 2; step.Easing = EasingType.Linear; break;
            case StepKind.Move: step.Duration = 3; break;
        }
        return step;
    }

    /// <summary>Deep copy (children included).</summary>
    public CameraStep Clone()
    {
        var copy = (CameraStep)MemberwiseClone();
        copy.Children = Children.Select(c => c.Clone()).ToList();
        return copy;
    }

    /// <summary>Duration of the step as played (a group lasts as long as its longest child).</summary>
    public double EffectiveDuration => Kind switch
    {
        StepKind.Group => Children.Count == 0 ? 0 : Children.Max(c => c.EffectiveDuration),
        StepKind.Snap => 0,
        _ => Duration,
    };
}
