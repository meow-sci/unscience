namespace MeowSci.CameraControllerOverrideLib.Model;

/// <summary>
/// Every kind of cutscene step. Values are persisted (scene saves and library files): append only,
/// never renumber.
/// </summary>
public enum StepKind
{
    /// <summary>Dolly between a start and end distance, optionally sweeping the viewing angle.</summary>
    Zoom = 0,
    /// <summary>Zoom that also rolls the camera around its line of sight.</summary>
    Spiral = 1,
    /// <summary>Zoom whose focus point moves from the target centre to a target-relative offset.</summary>
    ZoomToOffset = 2,
    /// <summary>Circle the target around the camera's own up axis at constant distance.</summary>
    Orbit = 3,
    /// <summary>Orbit with a wave above/below the orbit plane.</summary>
    LoopyOrbit = 4,
    /// <summary>Truck/pedestal the camera along its own axes while it keeps looking at the focus.</summary>
    Pan = 5,
    /// <summary>Turn the view away from (or back toward) the focus without moving the camera.</summary>
    Rotate = 6,
    /// <summary>Head-shake yaw oscillation that settles back on the original view.</summary>
    Shake = 7,
    /// <summary>Hold the current shot.</summary>
    Hold = 8,
    /// <summary>Run its child steps simultaneously.</summary>
    Group = 9,
    /// <summary>From wherever the camera is, move distance/azimuth/elevation/roll to set values or by set amounts.</summary>
    Move = 10,
    /// <summary>Instant cut: set the complete camera pose (no duration, never blended).</summary>
    Snap = 11,
}

/// <summary>How a <see cref="StepKind.Move"/> step treats one value. Persisted: append only.</summary>
public enum MoveMode
{
    /// <summary>Leave the value as it is.</summary>
    Keep = 0,
    /// <summary>Go to an absolute value (angles take the short way round).</summary>
    SetTo = 1,
    /// <summary>Change the current value by a fixed amount.</summary>
    ChangeBy = 2,
}

/// <summary>Display metadata for <see cref="StepKind"/>.</summary>
public static class StepKinds
{
    /// <summary>Kinds offered by the "add step" dropdown, in menu order (groups are built separately).</summary>
    public static readonly StepKind[] Addable =
    {
        StepKind.Snap, StepKind.Zoom, StepKind.Spiral, StepKind.ZoomToOffset, StepKind.Move, StepKind.Orbit, StepKind.LoopyOrbit,
        StepKind.Pan, StepKind.Rotate, StepKind.Shake, StepKind.Hold,
    };

    /// <summary>Human readable name.</summary>
    public static string DisplayName(StepKind kind) => kind switch
    {
        StepKind.Zoom => "Zoom",
        StepKind.Spiral => "Spiral Zoom",
        StepKind.ZoomToOffset => "Zoom To Offset",
        StepKind.Orbit => "Orbit",
        StepKind.LoopyOrbit => "Loopy Orbit",
        StepKind.Pan => "Pan",
        StepKind.Rotate => "Rotate",
        StepKind.Shake => "Shake",
        StepKind.Hold => "Hold",
        StepKind.Group => "Group",
        StepKind.Move => "Move",
        StepKind.Snap => "Snap",
        _ => kind.ToString(),
    };

    /// <summary>One-line explanation shown in the add dropdown and step editor.</summary>
    public static string Description(StepKind kind) => kind switch
    {
        StepKind.Zoom => "Move between a start and end distance from the target, optionally sweeping the viewing angle.",
        StepKind.Spiral => "Zoom while rolling the camera around its line of sight.",
        StepKind.ZoomToOffset => "Zoom while the focus point slides from the target centre to an offset on the target.",
        StepKind.Orbit => "Circle around the target (sideways from the camera's point of view) at constant distance.",
        StepKind.LoopyOrbit => "Circle around the target while the camera waves above and below the orbit.",
        StepKind.Pan => "Slide the camera along its own right/up/forward axes while it keeps watching the focus.",
        StepKind.Rotate => "Turn the view (yaw/pitch) without moving the camera.",
        StepKind.Shake => "Head-shake that settles back on the original view.",
        StepKind.Hold => "Keep the current shot for a while.",
        StepKind.Group => "Run several steps at the same time.",
        StepKind.Snap => "Instantly put the camera at an exact distance, angle, roll and look direction. Use it to make a cutscene start (or cut to) a reproducible shot.",
        StepKind.Move => "Start wherever the camera is and move its distance, azimuth, elevation and roll to set values or by set amounts.",
        _ => "",
    };

    /// <summary>True for steps whose start/end are distances from the focus.</summary>
    public static bool IsZoomFamily(StepKind kind)
        => kind is StepKind.Zoom or StepKind.Spiral or StepKind.ZoomToOffset;
}
