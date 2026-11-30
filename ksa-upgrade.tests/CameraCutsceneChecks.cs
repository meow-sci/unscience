using System;
using System.Linq;

/// <summary>
/// Real KSA.dll metadata for the camera cutscene "hold at end" hand-back
/// (<c>camera-controller-override.lib/Game/OrbitHandback.cs</c>). These members are reached by
/// string reflection, so a rename fails silently at runtime unless pinned here.
/// </summary>
internal static class CameraCutsceneChecks
{
    internal static void Run()
    {
        using var probe = KsaAssemblyProbe.TryOpen("camera cutscene orbit hand-back checks");
        if (probe == null) return;

        var orbitFields = probe.Fields("KSA.OrbitController").ToDictionary(f => f.Name, f => f.Type);
        foreach (string name in new[] { "_prevViewAzimuth", "_prevViewElevation", "_prevViewDistancePower",
                     "_azimuthVel", "_elevationVel", "_distancePowerVel", "Azimuth", "Elevation", "DistancePower" })
            Require(orbitFields.TryGetValue(name, out var type) && type == "System.Double", $"OrbitController.{name} is a double");

        Require(probe.ParameterTypes("KSA.OrbitController", "GetFrame2Ecl")
                .Any(p => p.SequenceEqual(new[] { "KSA.IFollowable", "KSA.CameraReferenceFrame" })),
            "OrbitController.GetFrame2Ecl(IFollowable, CameraReferenceFrame) resolves");
        Require(probe.ReturnTypes("KSA.OrbitController", "GetFrame2Ecl").SequenceEqual(new[] { "Brutal.Numerics.doubleQuat" }),
            "GetFrame2Ecl returns the frame rotation");

        // The hand-back assumes OnFrame rebuilds the pose from these spring-smoothed values.
        var onFrame = probe.CallsOf("KSA.OrbitController", "OnFrame").Single();
        Require(onFrame.Count(c => c == "KSA.MathEx::SpringInterpDriven") == 3,
            "OrbitController.OnFrame drives azimuth/elevation/distance-power springs");
        Require(onFrame.Contains("KSA.OrbitController::GetFrame2Ecl"), "OrbitController.OnFrame orients through GetFrame2Ecl");

        var viewFields = probe.Fields("KSA.OrbitView").Select(f => f.Name).ToHashSet();
        Require(new[] { "Azimuth", "Elevation", "DistancePower", "OffsetPart", "ReferenceFrame" }.All(viewFields.Contains),
            "OrbitView exposes the orbit pose fields");
        Console.WriteLine("PASS: camera cutscene orbit hand-back reflection watchlist");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException("FAIL: " + message);
    }
}
