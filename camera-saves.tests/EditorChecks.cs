using System;
using MeowSci.CameraControllerOverrideLib.Model;

/// <summary>Sequence editing rules: ordering, grouping, removal.</summary>
internal static class EditorChecks
{
    public static void Run()
    {
        var editor = new CutsceneEditor();
        editor.Add(CameraStep.CreateDefault(StepKind.Zoom));
        editor.StartGroup();
        editor.Add(CameraStep.CreateDefault(StepKind.Orbit));
        Check.That(!editor.CanFinishGroup, "a group needs two steps");
        editor.Add(CameraStep.CreateDefault(StepKind.Shake));
        editor.FinishGroup();
        editor.Add(CameraStep.CreateDefault(StepKind.Hold));
        var steps = editor.Cutscene.Steps;
        Check.That(steps.Count == 3 && steps[1].Kind == StepKind.Group && steps[1].Children.Count == 2, "group became one entry");

        Check.That(editor.Move(1, -1) == 0 && steps[0].Kind == StepKind.Group && steps[0].Children.Count == 2,
            "moving a group moves all its steps");
        Check.That(editor.Move(0, -1) == 0, "cannot move above the top");
        Check.That(editor.Move(2, 1) == 2, "cannot move below the bottom");
        editor.Move(0, 2);
        Check.That(steps[2].Kind == StepKind.Group, "group moved to the end");

        editor.RemoveChild(2, 0);
        Check.That(steps[2].Kind == StepKind.Shake, "a group left with one step collapses to it");

        editor.StartGroup();
        editor.Add(CameraStep.CreateDefault(StepKind.Pan));
        editor.CancelGroup();
        Check.That(!editor.IsBuildingGroup && steps.Count == 3, "cancel discards the open group");

        bool threw = false;
        try { editor.FinishGroup(); } catch (InvalidOperationException) { threw = true; }
        Check.That(threw, "finishing without an open group is rejected");
    }
}
