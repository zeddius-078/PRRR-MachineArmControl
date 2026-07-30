using Godot;
using System;
using System.Collections.Generic;

public enum TransferArmId
{
    None,
    Arm1,
    Arm2
}

[Flags]
public enum TransferArmCapability
{
    None = 0,
    Arm1 = 1 << 0,
    Arm2 = 1 << 1
}

public enum TransferStationId
{
    F01,
    F02,
    EA,
    EB,
    S03,
    S04,
    S05,
    S06,
    S07,
    S08,
    S09
}

public enum TransferRouteKind
{
    Shuttle,
    InboundReturnCycle
}

public enum TransferPathPhase
{
    None,
    Inbound,
    Return
}

public enum TransferStepMarker
{
    None,
    Turnaround
}

public enum StationProgressState
{
    NotReached,
    InProgress,
    Completed,
    Dwelling
}

public enum TransferExecutionPhase
{
    Idle,
    ExtendToPick,
    PickDwell,
    RetractFromPick,
    HomeTransfer,
    ExtendToPlace,
    PlaceDwell,
    RetractFromPlace,
    ReturnToGlobalDefault
}

public enum Arm1HomeTransferMode
{
    LegacyJointLerp,
    ConstrainedActionZero
}

public enum TransferActionZeroWristSide
{
    Rear = -1,
    Front = 1
}

public readonly record struct TransferWristSideSnapshot(
    TransferArmId Arm,
    bool IsValid,
    TransferWristTopologyRegion Region,
    int SideSign,
    float WristDistance,
    float SignedWristDistance);

public readonly record struct TransferRouteStepValue(
    TransferStationId Station,
    TransferArmId ArrivalArm,
    TransferStepMarker PhaseMarker);

public static class TransferMaskRouteRules
{
    public static bool TryValidate(
        string displayName,
        TransferRouteKind routeKind,
        IReadOnlyList<TransferRouteStepValue> steps,
        out string error)
    {
        if (steps == null || steps.Count < 2)
        {
            error = $"Route '{displayName}' must contain at least two steps.";
            return false;
        }

        for (int i = 0; i < steps.Count; i++)
        {
            TransferRouteStepValue step = steps[i];
            if (i == 0 && step.ArrivalArm != TransferArmId.None)
            {
                error = $"Route '{displayName}' first step must use ArrivalArm.None.";
                return false;
            }

            if (i > 0 && step.ArrivalArm == TransferArmId.None)
            {
                error = $"Route '{displayName}' step {i} must declare its executing arm.";
                return false;
            }
        }

        int turnaroundCount = 0;
        int turnaroundIndex = -1;
        for (int i = 0; i < steps.Count; i++)
        {
            if (steps[i].PhaseMarker != TransferStepMarker.Turnaround)
                continue;

            turnaroundCount++;
            turnaroundIndex = i;
        }

        if (routeKind == TransferRouteKind.Shuttle)
        {
            if (turnaroundCount != 0)
            {
                error = $"Shuttle route '{displayName}' must not declare an inbound/return turnaround.";
                return false;
            }

            error = string.Empty;
            return true;
        }

        if (steps[0].Station != TransferStationId.F01)
        {
            error = $"Inbound/return route '{displayName}' must start at F01.";
            return false;
        }

        if (steps[steps.Count - 1].Station != TransferStationId.F01)
        {
            error = $"Inbound/return route '{displayName}' must return to F01.";
            return false;
        }

        if (turnaroundCount != 1)
        {
            error = $"Inbound/return route '{displayName}' must declare exactly one Turnaround occurrence; found {turnaroundCount}.";
            return false;
        }

        if (steps[turnaroundIndex].Station != TransferStationId.S07)
        {
            error = $"Route '{displayName}' Turnaround occurrence must be S07, not {steps[turnaroundIndex].Station}.";
            return false;
        }

        if (turnaroundIndex <= 0 || turnaroundIndex >= steps.Count - 1)
        {
            error = $"Route '{displayName}' Turnaround must have both an inbound leg and a return leg.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    public static int FindTurnaroundStepIndex(IReadOnlyList<TransferRouteStepValue> steps)
    {
        if (steps == null)
            return -1;

        for (int i = 0; i < steps.Count; i++)
        {
            if (steps[i].PhaseMarker == TransferStepMarker.Turnaround)
                return i;
        }

        return -1;
    }

    public static TransferPathPhase PhaseForTargetStep(
        TransferRouteKind routeKind,
        IReadOnlyList<TransferRouteStepValue> steps,
        int targetStepIndex)
    {
        if (routeKind != TransferRouteKind.InboundReturnCycle)
            return TransferPathPhase.None;

        int turnaroundIndex = FindTurnaroundStepIndex(steps);
        if (turnaroundIndex < 0)
            return TransferPathPhase.None;

        return targetStepIndex <= turnaroundIndex
            ? TransferPathPhase.Inbound
            : TransferPathPhase.Return;
    }
}

public static class TransferArmCapabilityRules
{
    public static bool Supports(
        TransferArmCapability capabilities,
        TransferArmId arm)
    {
        TransferArmCapability capability = arm switch
        {
            TransferArmId.Arm1 => TransferArmCapability.Arm1,
            TransferArmId.Arm2 => TransferArmCapability.Arm2,
            _ => TransferArmCapability.None
        };
        return capability != TransferArmCapability.None &&
               (capabilities & capability) == capability;
    }
}

public static class TransferPathEdgeRules
{
    public static bool TryMatch(
        TransferStationId configuredFrom,
        TransferStationId configuredTo,
        TransferArmId configuredArm,
        bool bidirectional,
        TransferStationId requestedFrom,
        TransferStationId requestedTo,
        TransferArmId requestedArm,
        out bool reverse)
    {
        reverse = false;
        if (configuredArm != requestedArm)
            return false;

        if (configuredFrom == requestedFrom && configuredTo == requestedTo)
            return true;

        if (bidirectional &&
            configuredFrom == requestedTo &&
            configuredTo == requestedFrom)
        {
            reverse = true;
            return true;
        }

        return false;
    }
}

public sealed class TransferProgressSnapshot
{
    public TransferRouteDefinition Route { get; }
    public IReadOnlyList<StationProgressState> StepStates { get; }
    public int CurrentSourceStepIndex { get; }
    public TransferExecutionPhase ExecutionPhase { get; }
    public TransferPathPhase PathPhase { get; }
    public TransferArmId ActiveArm { get; }
    public float ArrivalProgress { get; }
    public bool IsRunning { get; }
    public bool IsPaused { get; }
    public bool CanRun { get; }
    public bool ContinuousEnabled { get; }
    public TransferWristSideSnapshot Arm1WristSide { get; }
    public TransferWristSideSnapshot Arm2WristSide { get; }
    public string Diagnostic { get; }

    public TransferProgressSnapshot(
        TransferRouteDefinition route,
        IReadOnlyList<StationProgressState> stepStates,
        int currentSourceStepIndex,
        TransferExecutionPhase executionPhase,
        TransferPathPhase pathPhase,
        TransferArmId activeArm,
        float arrivalProgress,
        bool isRunning,
        bool isPaused,
        bool canRun,
        bool continuousEnabled,
        TransferWristSideSnapshot arm1WristSide,
        TransferWristSideSnapshot arm2WristSide,
        string diagnostic)
    {
        Route = route;
        StepStates = stepStates;
        CurrentSourceStepIndex = currentSourceStepIndex;
        ExecutionPhase = executionPhase;
        PathPhase = pathPhase;
        ActiveArm = activeArm;
        ArrivalProgress = Mathf.Clamp(arrivalProgress, 0f, 1f);
        IsRunning = isRunning;
        IsPaused = isPaused;
        CanRun = canRun;
        ContinuousEnabled = continuousEnabled;
        Arm1WristSide = arm1WristSide;
        Arm2WristSide = arm2WristSide;
        Diagnostic = diagnostic ?? string.Empty;
    }
}
