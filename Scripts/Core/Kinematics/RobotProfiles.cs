using Godot;

/// <summary>
/// 与当前 Godot Node2D 场景装配一致的几何配置。
/// 算法共用同一内核，尺寸由场景 profile 决定。
/// </summary>
public static class RobotProfiles
{
    public const float StandardLink1Length = 168f;
    public const float StandardLink2Length = 168f;
    public const float StandardToolRootLength = 193f;
    public const float StandardPickupOffset = 69f;

    public const float CompactLink1Length = 101f;
    public const float CompactLink2Length = 101f;
    public const float CompactToolRootLength = 116f;
    public const float CompactPickupOffset = 41f;

    public static PlanarArmGeometry StandardWaferGeometry(float reachEpsilon = 0.5f) =>
        new(
            StandardLink1Length,
            StandardLink2Length,
            new Vector2(StandardToolRootLength + StandardPickupOffset, 0f),
            reachEpsilon);

    public static PlanarArmGeometry CompactWaferGeometry(float reachEpsilon = 0.5f) =>
        new(
            CompactLink1Length,
            CompactLink2Length,
            new Vector2(CompactToolRootLength + CompactPickupOffset, 0f),
            reachEpsilon);
}
