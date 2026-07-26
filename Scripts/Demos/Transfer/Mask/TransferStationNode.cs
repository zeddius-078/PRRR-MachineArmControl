using Godot;

[GlobalClass]
public partial class TransferStationNode : Node2D
{
    [Export] public TransferStationId StationId { get; set; }
    [Export(PropertyHint.Flags, "Arm1,Arm2")]
    public TransferArmCapability AccessibleArms { get; set; }
    [Export] public Sprite2D Visual { get; set; }
    [Export] public Node2D PlacementOrientation { get; set; }
    [Export] public Label NameLabel { get; set; }
    [Export] public Marker2D Arm1BaseAnchor { get; set; }
    [Export] public Marker2D Arm1HomeTcp { get; set; }
    [Export] public Marker2D Arm1InlineStart { get; set; }
    [Export(PropertyHint.Range, "-1,1,2")]
    public int Arm1BendSign { get; set; } = 1;

    public override void _Ready()
    {
        if (NameLabel != null)
            NameLabel.Text = StationId.ToString();
    }

    public bool Supports(TransferArmId arm)
    {
        return TransferArmCapabilityRules.Supports(AccessibleArms, arm);
    }

    public float PlacementGlobalRotation =>
        PlacementOrientation?.GlobalRotation ??
        Visual?.GlobalRotation ??
        GlobalRotation;
}
