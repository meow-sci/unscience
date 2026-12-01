using System;
using Brutal.Numerics;
using MeowSci.CameraControllerOverrideLib.Runtime;

/// <summary>
/// Managed checks for the camera cutscene system: pose geometry, every step kind, blended
/// timelines, sequence editing, scene-save mapping (incl. legacy migration) and the library.
/// Exercises linked production code; native camera playback still needs the in-game pass.
/// </summary>
internal static class CameraSaveChecks
{
    public static int Passed;

    public static void Main()
    {
        GeometryChecks.Run();
        StepChecks.Run();
        TimelineChecks.Run();
        ContinuityChecks.Run();
        SpeedChecks.Run();
        SettleChecks.Run();
        EditorChecks.Run();
        PersistenceChecks.Run();
        Console.WriteLine($"Camera cutscene checks: {Passed} checks passed.");
    }
}

internal static class Check
{
    public static void That(bool condition, string message)
    {
        if (!condition) throw new Exception("FAILED: " + message);
        CameraSaveChecks.Passed++;
    }

    public static void Near(double actual, double expected, double tolerance, string message)
        => That(Math.Abs(actual - expected) <= tolerance, $"{message} (expected {expected}, got {actual})");

    public static void Near(double3 actual, double3 expected, double tolerance, string message)
        => That((actual - expected).Length() <= tolerance, $"{message} (expected {expected}, got {actual})");

    public static void SamePose(CameraPose actual, CameraPose expected, double tolerance, string message)
    {
        Near(actual.Focus, expected.Focus, tolerance, message + ": focus");
        Near(actual.Distance, expected.Distance, tolerance, message + ": distance");
        Near(actual.Azimuth, expected.Azimuth, tolerance, message + ": azimuth");
        Near(actual.Elevation, expected.Elevation, tolerance, message + ": elevation");
        Near(actual.Roll, expected.Roll, tolerance, message + ": roll");
        Near(actual.LookYaw, expected.LookYaw, tolerance, message + ": yaw");
        Near(actual.LookPitch, expected.LookPitch, tolerance, message + ": pitch");
    }

    public static CameraPose Pose(double distance, double azimuth = 0, double elevation = 0, double roll = 0,
        double yaw = 0, double pitch = 0)
        => new(double3.Zero, distance, azimuth, elevation, roll, yaw, pitch);
}
