using System;
using System.Reflection;
using Brutal.Numerics;
using HarmonyLib;
using KSA;
using MeowSci.CameraControllerOverrideLib.Runtime;

namespace MeowSci.CameraControllerOverrideLib.Game;

/// <summary>
/// "Hold at end": re-seeds KSA's orbit camera so it continues from where the cutscene stopped
/// instead of springing back to its pre-cutscene view. The orbit camera rebuilds its pose every
/// frame from <c>OrbitView</c> azimuth/elevation/distance-power plus smoothed copies on the
/// controller, so all of them (including the private spring targets and velocities) are set to
/// the values that reproduce the current camera position.
/// </summary>
/// <remarks>
/// The orbit camera always looks straight at its focus without roll, so any roll or look
/// deviation left by the last step is dropped at hand-back. The fly camera integrates from the
/// live transform and needs no hand-back.
/// </remarks>
internal static class OrbitHandback
{
    private const double MinDistancePower = 0.5; // OrbitController.MIN_DISTANCE_POWER

    private static readonly MethodInfo? GetFrame2Ecl = AccessTools.Method(typeof(OrbitController), "GetFrame2Ecl",
        new[] { typeof(IFollowable), typeof(CameraReferenceFrame) });
    private static readonly FieldInfo? PrevAzimuth = AccessTools.Field(typeof(OrbitController), "_prevViewAzimuth");
    private static readonly FieldInfo? PrevElevation = AccessTools.Field(typeof(OrbitController), "_prevViewElevation");
    private static readonly FieldInfo? PrevDistancePower = AccessTools.Field(typeof(OrbitController), "_prevViewDistancePower");
    private static readonly FieldInfo? AzimuthVelocity = AccessTools.Field(typeof(OrbitController), "_azimuthVel");
    private static readonly FieldInfo? ElevationVelocity = AccessTools.Field(typeof(OrbitController), "_elevationVel");
    private static readonly FieldInfo? DistancePowerVelocity = AccessTools.Field(typeof(OrbitController), "_distancePowerVel");

    /// <summary>Seed <paramref name="orbit"/> from its camera's current pose. Returns an error message on failure.</summary>
    public static string? TrySync(OrbitController orbit)
    {
        try
        {
            if (GetFrame2Ecl == null || PrevAzimuth == null || PrevElevation == null || PrevDistancePower == null
                || AzimuthVelocity == null || ElevationVelocity == null || DistancePowerVelocity == null)
                return "orbit camera internals changed (reflection lookup failed)";
            var camera = orbit.Camera;
            var target = camera.Following;
            var view = orbit.View;
            if (target == null || view == null) return "camera has no follow target";
            if (Program.Editor != null) return "not supported in the vehicle editor";

            var frame = TargetFrame.FromRotation((doubleQuat)GetFrame2Ecl.Invoke(orbit, new object[] { target, view.ReferenceFrame })!);
            double3 offset = camera.PositionCce - OrbitFocusCce(target, view);
            double distance = offset.Length();
            if (distance < 1e-6 || target.MeanRadius <= 0) return "camera is at the focus point";

            // KSA orbit: look direction = (cosE·cosA, cosE·sinA, sinE) in the reference frame.
            double3 look = frame.ToLocal(-offset / distance);
            double elevation = Math.Asin(Math.Clamp(look.Z, -1.0, 1.0));
            double azimuth = Math.Atan2(look.Y, look.X);
            azimuth = view.Azimuth + AngleMath.WrapDegrees((azimuth - view.Azimuth) * AngleMath.RadToDeg) * AngleMath.DegToRad;
            double distancePower = Math.Max(MinDistancePower, distance / target.MeanRadius);

            view.Azimuth = orbit.Azimuth = azimuth;
            view.Elevation = orbit.Elevation = elevation;
            view.DistancePower = orbit.DistancePower = distancePower;
            PrevAzimuth.SetValue(orbit, azimuth);
            PrevElevation.SetValue(orbit, elevation);
            PrevDistancePower.SetValue(orbit, distancePower);
            AzimuthVelocity.SetValue(orbit, 0.0);
            ElevationVelocity.SetValue(orbit, 0.0);
            DistancePowerVelocity.SetValue(orbit, 0.0);
            return null;
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    /// <summary>The orbit camera's look-at point relative to the target (non-editor branch of <c>OrbitController.OnFrame</c>).</summary>
    private static double3 OrbitFocusCce(IFollowable target, OrbitView view)
    {
        var offsetPart = view.OffsetPart;
        if (target is Vehicle vehicle)
        {
            double3 centerOfMass = vehicle.CenterOfMassAsmb;
            double3 focus = offsetPart?.PositionVehicleAsmb ?? centerOfMass;
            return (focus - centerOfMass).Transform(target.GetBodyFixed2Ecl());
        }
        return offsetPart != null ? offsetPart.PositionVehicleAsmb.Transform(target.GetBodyFixed2Ecl()) : double3.Zero;
    }
}
