using System;
using System.Collections.Generic;

namespace MeowSci.CameraControllerOverrideLib.Model;

/// <summary>
/// Editing operations on the cutscene being authored, including the "group being built". UI-free
/// so ordering/grouping rules are unit-tested. Steps handed in are owned by the editor afterwards.
/// </summary>
public sealed class CutsceneEditor
{
    public Cutscene Cutscene { get; private set; } = new();

    /// <summary>Steps collected for a group being built, or null when no group is open.</summary>
    public List<CameraStep>? PendingGroup { get; private set; }

    public bool IsBuildingGroup => PendingGroup != null;
    public bool CanFinishGroup => PendingGroup is { Count: >= 2 };

    /// <summary>Replace everything (load, new, scene restore).</summary>
    public void Reset(Cutscene cutscene, List<CameraStep>? pendingGroup = null)
    {
        Cutscene = cutscene;
        PendingGroup = pendingGroup;
    }

    /// <summary>Append to the open group if one is being built, else to the sequence.</summary>
    public void Add(CameraStep step)
    {
        if (PendingGroup != null)
        {
            if (step.Kind == StepKind.Snap) throw new InvalidOperationException("A Snap cannot be part of a group.");
            if (PendingGroup.Count >= CutsceneValidator.MaxGroupChildren) throw new InvalidOperationException("The group is full.");
            PendingGroup.Add(step);
        }
        else
        {
            if (Cutscene.Steps.Count >= CutsceneValidator.MaxSteps) throw new InvalidOperationException("The cutscene is full.");
            Cutscene.Steps.Add(step);
        }
    }

    public void Replace(int index, CameraStep step) => Cutscene.Steps[index] = step;

    public void ReplaceChild(int index, int childIndex, CameraStep step) => Cutscene.Steps[index].Children[childIndex] = step;

    /// <summary>Move a whole sequence entry (a group moves with all its children). Returns the new index.</summary>
    public int Move(int index, int delta)
    {
        int target = Math.Clamp(index + delta, 0, Cutscene.Steps.Count - 1);
        if (target == index) return index;
        var step = Cutscene.Steps[index];
        Cutscene.Steps.RemoveAt(index);
        Cutscene.Steps.Insert(target, step);
        return target;
    }

    public void Remove(int index) => Cutscene.Steps.RemoveAt(index);

    /// <summary>Remove one step from a group; a group left with a single step becomes that step.</summary>
    public void RemoveChild(int index, int childIndex)
    {
        var group = Cutscene.Steps[index];
        group.Children.RemoveAt(childIndex);
        if (group.Children.Count == 1) Cutscene.Steps[index] = group.Children[0];
        else if (group.Children.Count == 0) Cutscene.Steps.RemoveAt(index);
    }

    public void StartGroup() => PendingGroup ??= new List<CameraStep>();

    public void CancelGroup() => PendingGroup = null;

    /// <summary>Close the open group into a single sequence entry.</summary>
    public void FinishGroup()
    {
        if (!CanFinishGroup) throw new InvalidOperationException("A group needs at least two steps.");
        var group = new CameraStep { Kind = StepKind.Group, Children = PendingGroup! };
        PendingGroup = null;
        Add(group);
    }
}
