using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.CameraControllerOverrideLib.Runtime;

namespace MeowSci.CameraControllerOverrideLib.Game;

/// <summary>The main camera's current shot, expressed in a cutscene's frame and distance unit.</summary>
public readonly record struct LiveShot(double Distance, double Azimuth, double Elevation, double Roll, double LookYaw, double LookPitch);

/// <summary>Reads the live main camera for "capture current camera" in the step editor.</summary>
public static class LiveCamera
{
    /// <summary>Current shot relative to the follow target, or null with <paramref name="error"/> set.</summary>
    public static LiveShot? TryCapture(CutsceneSettings settings, out string? error)
    {
        error = null;
        var camera = CameraControllerOverridePatches.MainCamera;
        var target = camera?.Following;
        if (camera == null || target == null)
        {
            error = "No followed target in the main camera.";
            return null;
        }
        var frame = TargetFrame.Resolve(target, settings.Frame);
        CameraPose pose = CameraRig.Capture(camera, frame);
        double scale = CameraRig.DistanceScale(target, settings);
        return new LiveShot(pose.Distance / scale, AngleMath.WrapDegrees(pose.Azimuth), pose.Elevation,
            AngleMath.WrapDegrees(pose.Roll), pose.LookYaw, pose.LookPitch);
    }
}
