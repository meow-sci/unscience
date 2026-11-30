using System;
using System.Reflection;
using HarmonyLib;
using KSA;

namespace MeowSci.CameraControllerOverrideLib;

public static class CameraControllerOverridePatches
{
    /// <summary>Player driven by the prefix. Set by the host before <see cref="Apply"/>.</summary>
    public static CutscenePlayer? Player { get; set; }

    /// <summary>
    /// The main view's camera as last seen by a patched controller, for "capture current camera"
    /// in the step editor. Cleared on <see cref="Remove"/>.
    /// </summary>
    public static Camera? MainCamera { get; private set; }

    public static void Apply(Harmony harmony)
    {
        var prefix = new HarmonyMethod(typeof(CameraControllerOverridePatches)
            .GetMethod(nameof(OnFramePrefix), BindingFlags.Static | BindingFlags.NonPublic));

        var orbitOnFrame = AccessTools.Method(typeof(OrbitController), "OnFrame");
        var flyOnFrame = AccessTools.Method(typeof(FlyController), "OnFrame");

        if (orbitOnFrame != null)
            harmony.Patch(orbitOnFrame, prefix: prefix);
        if (flyOnFrame != null)
            harmony.Patch(flyOnFrame, prefix: prefix);

        Console.WriteLine("camera-controller-override.lib: patches applied");
    }

    public static void Remove(Harmony harmony)
    {
        harmony.UnpatchAll(harmony.Id);
        MainCamera = null;
        Console.WriteLine("camera-controller-override.lib: patches removed");
    }

    private static bool OnFramePrefix(Controller __instance, double inDeltaTime)
    {
        try
        {
            // The camera transform IS the controller's public `Camera` field (KSA.Camera :
            // Transform3D); mutating it moves the live view.
            var camera = __instance.Camera;
            if (camera != null && ViewportRegistry.IsMainCamera(camera)) MainCamera = camera;
            if (Player == null || Player.State == PlaybackState.Stopped || camera == null) return true;
            return !Player.Update(__instance, camera, inDeltaTime);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"camera-controller-override: Error in prefix: {ex.Message}");
            return true;
        }
    }
}
