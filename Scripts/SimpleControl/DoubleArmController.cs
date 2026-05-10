using Godot;
using System;

public partial class DoubleArmController : TextureRect
{
    [Export] public TextureRect Joint2;
    [Export] public TextureRect Joint3;
    [Export] public TextureRect Joint5;
    [Export] public TextureRect Joint6;
    public override void _Process(double delta)
    {
        // Rotation 取反（以弧度为单位）
        if (Joint2 != null && Joint5 != null)
            Joint5.Rotation = -Joint2.Rotation;

        if (Joint3 != null && Joint6 != null)
            Joint6.Rotation = -Joint3.Rotation;
    }

}
