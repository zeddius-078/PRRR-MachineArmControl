using Godot;

[GlobalClass]
public partial class TransferStationSizeOverride : Resource
{
    [Export] public StringName StationName { get; set; }
    [Export(PropertyHint.Range, "80,120,1")]
    public float RequestedSize { get; set; } = 96f;
}
