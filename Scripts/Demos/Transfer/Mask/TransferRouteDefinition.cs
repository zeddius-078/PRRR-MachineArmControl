using Godot;
using System.Collections.Generic;

[GlobalClass]
public partial class TransferRouteDefinition : Resource
{
    [Export] public string DisplayName { get; set; } = string.Empty;
    [Export] public TransferRouteKind RouteKind { get; set; }
    [Export] public Godot.Collections.Array<TransferRouteStep> Steps { get; set; } = new();

    public bool TryValidate(out string error)
    {
        if (Steps == null || Steps.Count < 2)
        {
            error = $"Route '{DisplayName}' must contain at least two steps.";
            return false;
        }

        List<TransferRouteStepValue> values = new(Steps.Count);
        for (int i = 0; i < Steps.Count; i++)
        {
            TransferRouteStep step = Steps[i];
            if (step == null)
            {
                error = $"Route '{DisplayName}' contains a null step at index {i}.";
                return false;
            }
            values.Add(new TransferRouteStepValue(
                step.Station,
                step.ArrivalArm,
                step.PhaseMarker));
        }

        return TransferMaskRouteRules.TryValidate(
            DisplayName,
            RouteKind,
            values,
            out error);
    }

    public int FindTurnaroundStepIndex()
    {
        return TransferMaskRouteRules.FindTurnaroundStepIndex(ToValues());
    }

    public TransferPathPhase PhaseForTargetStep(int targetStepIndex)
    {
        return TransferMaskRouteRules.PhaseForTargetStep(
            RouteKind,
            ToValues(),
            targetStepIndex);
    }

    private List<TransferRouteStepValue> ToValues()
    {
        List<TransferRouteStepValue> values = new(Steps?.Count ?? 0);
        if (Steps == null)
            return values;

        foreach (TransferRouteStep step in Steps)
        {
            if (step == null)
                continue;
            values.Add(new TransferRouteStepValue(
                step.Station,
                step.ArrivalArm,
                step.PhaseMarker));
        }
        return values;
    }
}
