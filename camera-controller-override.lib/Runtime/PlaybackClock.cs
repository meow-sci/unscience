using System;

namespace MeowSci.CameraControllerOverrideLib.Runtime;

/// <summary>
/// Advances cutscene time by real frame time × a preview speed. The timeline is a pure function of
/// cutscene time, so scaling the clock scales everything uniformly (steps, easing, blends, settle,
/// return-to-start) without touching any authored duration.
/// </summary>
public static class PlaybackClock
{
    public const double MinSpeed = 0.1;
    public const double MaxSpeed = 10.0;

    /// <summary>Speed clamped to the supported range; non-finite values fall back to 1×.</summary>
    public static double ClampSpeed(double speed) => double.IsFinite(speed) ? Math.Clamp(speed, MinSpeed, MaxSpeed) : 1.0;

    /// <summary>Cutscene time after one frame of <paramref name="deltaTime"/> real seconds, capped at <paramref name="total"/>.</summary>
    public static double Advance(double elapsed, double deltaTime, double speed, double total)
        => Math.Min(elapsed + Math.Max(0.0, deltaTime) * ClampSpeed(speed), total);
}
