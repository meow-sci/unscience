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
}

/// <summary>Display metadata for <see cref="StepKind"/>.</summary>
public static class StepKinds
{
    /// <summary>Kinds offered by the "add step" dropdown, in menu order (groups are built separately).</summary>
    public static readonly StepKind[] Addable =
    {
        StepKind.Zoom, StepKind.Spiral, StepKind.ZoomToOffset, StepKind.Orbit, StepKind.LoopyOrbit,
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
        _ => "",
    };

    /// <summary>True for steps whose start/end are distances from the focus.</summary>
    public static bool IsZoomFamily(StepKind kind)
        => kind is StepKind.Zoom or StepKind.Spiral or StepKind.ZoomToOffset;
}
