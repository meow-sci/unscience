using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using MeowSci.CameraControllerOverrideLib.Model;
using MeowSci.CameraControllerOverrideLib.Persistence;
using MeowSci.KsaAbstractions;
using MeowSci.KsaAbstractions.Persistence;

/// <summary>Scene-save mapping (current + legacy records) and the global cutscene library.</summary>
internal static class PersistenceChecks
{
    public static void Run()
    {
        var cutscene = SampleCutscene();
        var pending = new List<CameraStep> { CameraStep.CreateDefault(StepKind.Pan) };

        // Round trip through the real adapter and serializer.
        var element = SaveJson.ToElement(CameraSaveMapper.Capture(cutscene, pending));
        var restored = CameraSaveMapper.Restore(SaveJson.FromElement<SavedCameraSequence>(element));
        Check.That(Json(restored.Cutscene) == Json(cutscene), "cutscene survives a save round trip");
        Check.That(restored.PendingGroup is { Count: 1 } && restored.PendingGroup[0].Kind == StepKind.Pan, "open group survives");
        Check.That(restored.Warnings.Count == 0, "current records restore without warnings");
        var noGroup = CameraSaveMapper.Restore(SaveJson.FromElement<SavedCameraSequence>(SaveJson.ToElement(CameraSaveMapper.Capture(cutscene, null))));
        Check.That(noGroup.PendingGroup == null, "no open group stays closed");

        // Older builds read the legacy fields: empty keyframes and in-range return settings.
        var legacyView = SaveJson.FromElement<SavedCameraSequence>(element);
        Check.That(legacyView.Keyframes.Length == 0 && legacyView.ReturnDuration >= 1 && legacyView.ReturnDuration <= 10,
            "legacy fields stay valid for older builds");

        // Captures are detached from the live editor.
        cutscene.Steps[0].EndDistance = 1;
        Check.That(restored.Cutscene.Steps[0].EndDistance != 1, "capture is a detached copy");

        RejectsInvalid();
        MigratesLegacy();
        Library();
    }

    private static Cutscene SampleCutscene()
    {
        var cutscene = new Cutscene { Name = "Launch reveal" };
        cutscene.Settings.Frame = CutsceneFrame.Horizon;
        cutscene.Settings.HoldAtEnd = true;
        (cutscene.Settings.SettleDuration, cutscene.Settings.SettleEasing) = (2.5, EasingType.EaseOut);
        cutscene.Settings.BlendSeconds = 0.35;
        cutscene.Settings.ScaleToTargetSize = true;
        foreach (var kind in StepKinds.Addable) cutscene.Steps.Add(CameraStep.CreateDefault(kind));
        var zoom = cutscene.Steps[0];
        (zoom.StartFromCurrent, zoom.SetAngles, zoom.StartAzimuth, zoom.EndAzimuth) = (false, true, -45, 135);
        var group = new CameraStep { Kind = StepKind.Group };
        group.Children.Add(CameraStep.CreateDefault(StepKind.Orbit));
        group.Children.Add(CameraStep.CreateDefault(StepKind.Spiral));
        cutscene.Steps.Add(group);
        return cutscene;
    }

    private static void RejectsInvalid()
    {
        foreach (var corrupt in new Action<Cutscene>[]
        {
            c => c.Steps[0].Duration = -1,
            c => c.Steps[0].EndDistance = 0,
            c => c.Steps[1].StartElevation = 95,
            c => c.Settings.BlendSeconds = 5,
            c => c.Settings.SettleDuration = -1,
            c => c.Settings.SettlePowerEnd = 0,
            c => c.Steps[0].Kind = (StepKind)99,
            c => c.Steps[0].Children.Add(CameraStep.CreateDefault(StepKind.Hold)),
            c => c.Format = 2,
        })
        {
            var cutscene = SampleCutscene();
            cutscene.Steps[1].SetAngles = true;
            cutscene.Steps[1].StartFromCurrent = false;
            corrupt(cutscene);
            bool rejected = false;
            try { CameraSaveMapper.Restore(new SavedCameraSequence { Cutscene = cutscene }); }
            catch (InvalidOperationException) { rejected = true; }
            Check.That(rejected, "invalid cutscene data is rejected");
        }
    }

    private static void MigratesLegacy()
    {
        SavedAnimation A(string kind, params double[] p) => new() { Kind = kind, Duration = 5, Easing = EasingType.EaseOut, Parameters = p };
        var legacy = new SavedCameraSequence
        {
            Keyframes = new[]
            {
                A("zoom-in", 10), A("zoom-out", 4), A("zoom-offset", 2, 1, 2, 3), A("spiral-in", 3, 270), A("spiral-out", 3, 90),
                A("orbit", 120), A("loopy", 180, 30, 5), A("shake", 6, 8, 1), A("pan", 1, 2, 3), A("rotate", 25, -15),
                new SavedAnimation { Kind = "group", Children = new[] { A("orbit", 90), A("rotate", 10, 0) } },
            },
            PendingGroup = new[] { A("orbit", 45) },
            ReturnToStart = true,
            ReturnDuration = 4,
        };
        var json = SaveJson.ToElement(legacy);
        Check.That(!json.TryGetProperty("Cutscene", out var c) || c.ValueKind == JsonValueKind.Null, "fixture is a legacy record");
        var state = CameraSaveMapper.Restore(SaveJson.FromElement<SavedCameraSequence>(json));
        var kinds = state.Cutscene.Steps.Select(s => s.Kind).ToArray();
        Check.That(kinds.SequenceEqual(new[]
        {
            StepKind.Zoom, StepKind.Zoom, StepKind.ZoomToOffset, StepKind.Spiral, StepKind.Spiral, StepKind.Orbit,
            StepKind.LoopyOrbit, StepKind.Shake, StepKind.Pan, StepKind.Rotate, StepKind.Group,
        }), "every legacy kind migrates");
        Check.Near(state.Cutscene.Steps[0].EndDistance, SavedAnimation.AssumedLegacyStartDistance - 50, 1e-9, "zoom-in speed becomes a fixed distance");
        Check.Near(state.Cutscene.Steps[1].EndDistance, SavedAnimation.AssumedLegacyStartDistance + 20, 1e-9, "zoom-out speed becomes a fixed distance");
        Check.That(state.Cutscene.Steps[0].StartFromCurrent, "legacy zooms start from the live camera");
        Check.Near(state.Cutscene.Steps[3].RollDegrees, 270, 1e-9, "spiral degrees kept");
        Check.That(state.Cutscene.Steps[10].Children.Count == 2, "legacy group kept");
        Check.That(state.PendingGroup is { Count: 1 }, "legacy pending group kept");
        Check.That(state.Cutscene.Settings.ReturnToStart && state.Cutscene.Settings.ReturnDuration == 4, "legacy return settings kept");
        Check.That(!state.Cutscene.Settings.BlendSteps, "legacy sequences keep unblended playback");
        Check.That(state.Warnings.Count >= 5, "lossy legacy conversions are reported");

        bool rejected = false;
        try { CameraSaveMapper.Restore(new SavedCameraSequence { Keyframes = new[] { A("arbitrary", 1) } }); }
        catch (InvalidOperationException) { rejected = true; }
        Check.That(rejected, "unknown legacy kind rejected");

        var empty = CameraSaveMapper.Restore(new SavedCameraSequence());
        Check.That(empty.Cutscene.Steps.Count == 0 && empty.PendingGroup == null, "empty legacy record restores an empty cutscene");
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

            File.WriteAllText(Path.Combine(library.DirectoryPath, "broken.json"), "{ \"Steps\": [ { \"Kind\": 0, \"Duration\": -3 } ] }");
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
