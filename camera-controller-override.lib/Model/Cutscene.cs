using System.Collections.Generic;
using System.Linq;
using MeowSci.KsaAbstractions;

namespace MeowSci.CameraControllerOverrideLib.Model;

/// <summary>
/// Reference frame the cutscene's angles, offsets and pan axes are expressed in. Values are
/// persisted: append only.
/// </summary>
public enum CutsceneFrame
{
    /// <summary>The followed vehicle's control (helm) frame: X forward, Y left, Z up. Azimuth 0 = behind.</summary>
    Vehicle = 0,
    /// <summary>Local horizon at the target (east/north/up). Falls back to <see cref="Vehicle"/> when unavailable.</summary>
    Horizon = 1,
    /// <summary>Inertial ecliptic axes; ignores the target's orientation entirely.</summary>
    Stars = 2,
}

/// <summary>Global, per-cutscene playback settings. Travel with the cutscene in saves and the library.</summary>
public sealed class CutsceneSettings
{
    public CutsceneFrame Frame { get; set; } = CutsceneFrame.Vehicle;
    /// <summary>Sample the frame once when playback starts instead of following the target's rotation.</summary>
    public bool LockFrameAtStart { get; set; }
    /// <summary>Distances and offsets are multiples of the target's radius instead of metres.</summary>
    public bool ScaleToTargetSize { get; set; }

    /// <summary>Smooth speed/direction changes across step boundaries .</summary>
    public bool BlendSteps { get; set; } = true;
    public double BlendSeconds { get; set; } = 0.2;

    /// <summary>
    /// When finished, leave the camera where the last step ended and hand control back there. The
    /// orbit camera cannot hold roll, look-away or an off-centre focus, so those first settle into
    /// the nearest shot it can hold over <see cref="SettleDuration"/>.
    /// </summary>
    public bool HoldAtEnd { get; set; }
    public double SettleDuration { get; set; } = 1;
    public EasingType SettleEasing { get; set; } = EasingType.EaseInOut;
    public double SettlePowerStart { get; set; } = 3;
    public double SettlePowerEnd { get; set; } = 3;
    /// <summary>When finished (and not holding), animate back to the pose playback started from.</summary>
    public bool ReturnToStart { get; set; } = true;
    public double ReturnDuration { get; set; } = 3;
    public EasingType ReturnEasing { get; set; } = EasingType.EaseInOut;
    public double ReturnPowerStart { get; set; } = 3;
    public double ReturnPowerEnd { get; set; } = 3;

    public CutsceneSettings Clone() => (CutsceneSettings)MemberwiseClone();
}

/// <summary>
/// A self-contained, reusable cutscene: ordered steps plus their global settings. Nothing in it
/// references a specific vehicle, so it can be saved to the library and replayed on any target.
/// </summary>
public sealed class Cutscene
{
    /// <summary>
    /// Version of everything this submod saves (scene-save record and library files). Bump it on
    /// ANY change to the saved shape or meaning of cutscenes/steps/settings. Data written by another
    /// version is ignored on load — there is deliberately no migration or compatibility shim.
    /// History: 1 = first cutscene format; 2 = Move step, settle settings, explicit start only on the opening step.
    /// </summary>
    public const int CurrentVersion = 2;

    public int Version { get; set; } = CurrentVersion;
    public string Name { get; set; } = "Untitled";
    public CutsceneSettings Settings { get; set; } = new();
    public List<CameraStep> Steps { get; set; } = new();

    public Cutscene Clone() => new()
    {
        Version = Version,
        Name = Name,
        Settings = Settings.Clone(),
        Steps = Steps.Select(s => s.Clone()).ToList(),
    };

    /// <summary>Total authored duration excluding the return-to-start move.</summary>
    public double Duration => Steps.Sum(s => s.EffectiveDuration);
}
