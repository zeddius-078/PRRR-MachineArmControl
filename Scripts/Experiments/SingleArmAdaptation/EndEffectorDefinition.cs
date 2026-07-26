using Godot;

/// <summary>
/// 单末端执行器的逻辑 Socket 定义。视觉原点、Sprite 偏移和旋转修正属于 Visual Kit，不放在这里。
/// </summary>
[GlobalClass]
public partial class EndEffectorDefinition : Resource
{
    // 两个向量均以 ToolMount 为原点，并使用末端执行器的局部坐标。
    [ExportGroup("Logical sockets")]
    [Export] public Vector2 MountToTcp { get; set; } = new(69f, 0f);
    [Export] public Vector2 MountToWaferSocket { get; set; } = new(69f, 0f);

    /// <summary>保证 TCP 可形成有效工具向量，同时允许 WaferSocket 与 TCP 分离配置。</summary>
    public bool TryValidate(out string error)
    {
        if (!IsFinite(MountToTcp) || MountToTcp.LengthSquared() <= 0.000001f)
        {
            error = "MountToTcp must be a finite, non-zero vector.";
            return false;
        }

        if (!IsFinite(MountToWaferSocket))
        {
            error = "MountToWaferSocket must be finite.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private static bool IsFinite(Vector2 value) => float.IsFinite(value.X) && float.IsFinite(value.Y);
}
