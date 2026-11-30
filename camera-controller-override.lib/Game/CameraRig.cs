using Brutal.Numerics;
using KSA;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.CameraControllerOverrideLib.Runtime;

namespace MeowSci.CameraControllerOverrideLib.Game;

/// <summary>Reads and writes the live KSA camera as cutscene poses relative to its follow target.</summary>
public static class CameraRig
{
    /// <summary>
    /// Current camera pose in <paramref name="frame"/>, focused on the target centre. Reads the
    /// follow-relative <c>Camera.PositionCce</c> directly (never subtracts absolute ECL positions,
    /// which lose metres of precision at interstellar distances).
    /// </summary>
    public static CameraPose Capture(Camera camera, TargetFrame frame, double azimuthHint = 0)
    {
        double3 position = frame.ToLocal(camera.PositionCce);
        double3 forward = frame.ToLocal((-double3.UnitZ).Transform(camera.LocalRotation));
        double3 right = frame.ToLocal(double3.UnitX.Transform(camera.LocalRotation));
        return PoseGeometry.FromCamera(position, forward, right, double3.Zero, azimuthHint);
    }

    /// <summary>Place and orient the camera at <paramref name="pose"/>.</summary>
    public static void Apply(Camera camera, TargetFrame frame, CameraPose pose)
    {
        var vectors = PoseGeometry.ToVectors(pose);
        camera.PositionCce = frame.ToEcl(vectors.Position);
        camera.LocalRotation = Camera.LookAtRotation(frame.ToEcl(vectors.Forward), frame.ToEcl(vectors.Up));
    }

    /// <summary>Distance unit for <paramref name="target"/>: its mean radius when scaling, else 1 m.</summary>
    public static double DistanceScale(IFollowable target, CutsceneSettings settings)
        => settings.ScaleToTargetSize && target.MeanRadius > 1e-6 ? target.MeanRadius : 1.0;
}
