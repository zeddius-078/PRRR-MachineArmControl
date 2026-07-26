using Godot;

[GlobalClass]
public partial class TransferRouteStep : Resource
{
    [Export] public TransferStationId Station { get; set; }
    [Export] public TransferArmId ArrivalArm { get; set; }
    [Export] public TransferStepMarker PhaseMarker { get; set; }
}
