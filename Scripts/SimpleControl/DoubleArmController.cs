using Godot;

/// <summary>
/// 双臂镜像控制器：将上链关节旋转取反后应用到下链关节。
/// 继承 Node（非 Node2D），因为场景中 Joint5/Joint6 为 TextureRect 节点，
/// TextureRect 不继承 Node2D，Node2D 脚本无法直接挂载到 TextureRect 上。
/// </summary>
public partial class DoubleArmController : Node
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
