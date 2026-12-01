using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.CameraControllerOverrideLib.Persistence;
using MeowSci.KsaAbstractions;
using MeowSci.KsaAbstractions.Persistence;

/// <summary>Versioned scene-save mapping and the global cutscene library. Other data versions are ignored, never migrated.</summary>
internal static class PersistenceChecks
{
    public static void Run()
    {
        var cutscene = SampleCutscene();
        var pending = new List<CameraStep> { CameraStep.CreateDefault(StepKind.Pan) };

        // Round trip through the real mapper and serializer.
        var element = SaveJson.ToElement(CameraSaveMapper.Capture(cutscene, pending));
        Check.That(CameraSaveMapper.ReadVersion(element) == Cutscene.CurrentVersion, "records carry the current data version");
        var restored = CameraSaveMapper.Restore(element)!;
        Check.That(restored != null && Json(restored.Cutscene) == Json(cutscene), "cutscene survives a save round trip");
        Check.That(restored!.PendingGroup is { Count: 1 } && restored.PendingGroup[0].Kind == StepKind.Pan, "open group survives");
        var noGroup = CameraSaveMapper.Restore(SaveJson.ToElement(CameraSaveMapper.Capture(cutscene, null)))!;
        Check.That(noGroup.PendingGroup == null, "no open group stays closed");

        // Captures are detached from the live editor.
        Zoom(cutscene).EndDistance = 1;
        Check.That(Zoom(restored.Cutscene).EndDistance != 1, "capture is a detached copy");

        IgnoresOtherVersions();
        RejectsInvalid();
        Library();
    }

    private static CameraStep Zoom(Cutscene cutscene) => cutscene.Steps.First(s => s.Kind == StepKind.Zoom);

    private static Cutscene SampleCutscene()
    {
        var cutscene = new Cutscene { Name = "Launch reveal" };
        cutscene.Settings.Frame = CutsceneFrame.Horizon;
        cutscene.Settings.HoldAtEnd = true;
        (cutscene.Settings.SettleDuration, cutscene.Settings.SettleEasing) = (2.5, EasingType.EaseOut);
        cutscene.Settings.BlendSeconds = 0.35;
        cutscene.Settings.ScaleToTargetSize = true;
        foreach (var kind in StepKinds.Addable) cutscene.Steps.Add(CameraStep.CreateDefault(kind));
        var snap = cutscene.Steps.First(s => s.Kind == StepKind.Snap);
        (snap.SnapDistance, snap.SnapAzimuth, snap.SnapRoll, snap.SnapLookPitch, snap.SnapFocusZ) = (12345.6, -33, 20, -5, 2);
        var zoom = Zoom(cutscene);
        (zoom.StartFromCurrent, zoom.SetAngles, zoom.StartAzimuth, zoom.EndAzimuth) = (false, true, -45, 135);
        var group = new CameraStep { Kind = StepKind.Group };
        group.Children.Add(CameraStep.CreateDefault(StepKind.Orbit));
        group.Children.Add(CameraStep.CreateDefault(StepKind.Spiral));
        cutscene.Steps.Add(group);
        return cutscene;
    }

    private static void IgnoresOtherVersions()
    {
        var old = CameraSaveMapper.Capture(SampleCutscene(), null);
        old.Version = Cutscene.CurrentVersion - 1;
        Check.That(CameraSaveMapper.Restore(SaveJson.ToElement(old)) == null, "an older data version is ignored");
        old.Version = Cutscene.CurrentVersion + 1;
        Check.That(CameraSaveMapper.Restore(SaveJson.ToElement(old)) == null, "a newer data version is ignored");

        // Shapes written before versioning (speed-based keyframes; the first cutscene record) are ignored, not parsed.
        foreach (string json in new[]
        {
            """{ "Keyframes": [ { "Kind": "zoom-in", "Duration": 5, "Parameters": [ 10 ] } ], "PendingGroup": [], "ReturnToStart": true }""",
            """{ "Keyframes": [], "Cutscene": { "Format": 1, "Name": "x", "Steps": "not even an array" } }""",
            """[ 1, 2, 3 ]""",
            """{ "Version": "2" }""",
        })
            Check.That(CameraSaveMapper.Restore(JsonDocument.Parse(json).RootElement) == null, $"pre-versioning data ignored: {json[..Math.Min(30, json.Length)]}");
    }

    private static void RejectsInvalid()
    {
        foreach (var corrupt in new Action<Cutscene>[]
        {
            c => Zoom(c).Duration = -1,
            c => Zoom(c).EndDistance = 0,
            c => Zoom(c).StartElevation = 95,
            c => c.Steps.First(s => s.Kind == StepKind.Snap).SnapDistance = 0,
            c => c.Settings.BlendSeconds = 5,
            c => c.Settings.SettleDuration = -1,
            c => c.Settings.SettlePowerEnd = 0,
            c => Zoom(c).Kind = (StepKind)99,
            c => Zoom(c).Children.Add(CameraStep.CreateDefault(StepKind.Hold)),
            c => c.Steps.Last().Children.Add(CameraStep.CreateDefault(StepKind.Snap)),
        })
        {
            var cutscene = SampleCutscene();
            corrupt(cutscene);
            bool rejected = false;
            try { CameraSaveMapper.Restore(SaveJson.ToElement(CameraSaveMapper.Capture(cutscene, null))); }
            catch (InvalidOperationException) { rejected = true; }
            Check.That(rejected, "invalid current-version data is rejected");
        }
    }

    private static void Library()
    {
        string root = Path.Combine(Path.GetTempPath(), "cco-library-" + Guid.NewGuid().ToString("N"));
        try
        {
            var library = new CutsceneLibrary(root);
            Check.That(library.List().Count == 0, "empty library");
            var cutscene = SampleCutscene();
            Check.That(library.Save(cutscene) == null, "save to library");
            Check.That(library.List().SequenceEqual(new[] { "Launch reveal" }), "library lists saved cutscene");
            var loaded = library.Load("Launch reveal", out var error);
            Check.That(error == null && loaded != null && Json(loaded) == Json(cutscene), "library round trip is exact");

            foreach (string bad in new[] { "", " padded ", "../escape", "a/b", ".hidden", new string('x', 65) })
                Check.That(library.Save(new Cutscene { Name = bad }) != null, $"rejects name '{bad}'");

            string Write(string name, string json) { File.WriteAllText(Path.Combine(library.DirectoryPath, name + ".json"), json); return name; }
            Write("old-format", """{ "Format": 1, "Name": "old", "Settings": {}, "Steps": [] }""");
            Write("old-version", $$"""{ "Version": {{Cutscene.CurrentVersion - 1}}, "Name": "old", "Settings": {}, "Steps": [] }""");
            Check.That(library.List().SequenceEqual(new[] { "Launch reveal" }), "other-version library files are not listed");
            Check.That(library.Load("old-format", out var oldError) == null && oldError!.Contains("ignored"), "pre-versioning library file ignored");
            Check.That(library.Load("old-version", out _) == null, "older-version library file ignored");

            Write("broken", $$"""{ "Version": {{Cutscene.CurrentVersion}}, "Steps": [ { "Kind": 1, "Duration": -3 } ] }""");
            Check.That(library.Load("broken", out var brokenError) == null && brokenError != null, "invalid library file is rejected");

            Check.That(library.Delete("Launch reveal") == null && !library.Exists("Launch reveal"), "delete from library");
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
        }
    }

    private static string Json(Cutscene cutscene) => JsonSerializer.Serialize(cutscene, SaveJson.Options);
}
