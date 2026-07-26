using Godot;

/// <summary>
/// 双臂镜像控制器：将上链关节旋转取反后应用到下链关节。
/// 继承 TextureRect，因为该脚本直接挂载在 Samples_robot.tscn 的 Joint5 TextureRect 上，
/// 同时该节点会被其它控制器以 TextureRect 导出字段引用。
/// </summary>
public partial class DoubleArmController : TextureRect
{
	[Export] public TextureRect Joint2;
	[Export] public TextureRect Joint3;
	[Export] public TextureRect Joint5;
	[Export] public TextureRect Joint6;

	public override void _Process(double delta)
	{
		// Rotation 取反——使下链关节与上链关节镜像对称
		if (Joint2 != null && Joint5 != null)
			Joint5.Rotation = -Joint2.Rotation;

		if (Joint3 != null && Joint6 != null)
			Joint6.Rotation = -Joint3.Rotation;
	}
}
