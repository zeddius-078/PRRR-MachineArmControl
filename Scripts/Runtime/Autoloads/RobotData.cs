using Godot;
using Godot.Collections;
using System;

/// <summary>
/// PRRR 机器人配置与运行状态 Autoload。
/// P 轴保留为独立升降自由度；XY 平面运动学统一使用 2R 腕点 + 第三 R 工具姿态模型。
/// </summary>
public partial class RobotData : Node
{
    public static RobotData Instance { get; private set; }

    public override void _Ready()
    {
        Instance = this;
        InitializeDefaults();
    }

    #region 机器人几何

    public float BaseHeight { get; private set; } = 5f;
    public float Joint1Offset => _pJointDisplacement;
    public float Joint2Offset { get; private set; } = 40f;
    public float Joint3Offset { get; private set; } = 40f;
    public float Joint4Offset { get; private set; } = 40f;

    /// <summary>Joint2 -> Joint3 的主臂长度。</summary>
    public float ShoulderLinkLength { get; private set; } = RobotProfiles.StandardLink1Length;

    /// <summary>Joint3 -> Joint4 的主臂长度。</summary>
    public float ForearmLinkLength { get; private set; } = RobotProfiles.StandardLink2Length;

    /// <summary>Joint4 -> EndEffector 根节点的局部偏置。</summary>
    public Vector2 ToolRootLocalOffset { get; private set; } = new(RobotProfiles.StandardToolRootLength, 0f);

    /// <summary>EndEffector 根节点 -> 实际取片点的局部偏置。</summary>
    public Vector2 PickupLocalOffset { get; private set; } = new(RobotProfiles.StandardPickupOffset, 0f);

    public Vector2 EffectiveToolOffset => ToolRootLocalOffset + PickupLocalOffset;
    public float ReachEpsilon { get; private set; } = 0.5f;
    public PlanarArmGeometry PlanarGeometry =>
        new(ShoulderLinkLength, ForearmLinkLength, EffectiveToolOffset, ReachEpsilon);

    // 旧命名兼容。新代码应使用上面的明确语义。
    public float Link2Length => ShoulderLinkLength;

    public float Link3Length => ForearmLinkLength;

    public float Link4Length => ToolRootLocalOffset.Length();

    public float EndEffectorXOffset => PickupLocalOffset.X;

    public void ConfigurePlanarGeometry(
        float shoulderLinkLength,
        float forearmLinkLength,
        Vector2 toolRootLocalOffset,
        Vector2 pickupLocalOffset,
        float reachEpsilon = 0.5f)
    {
        PlanarArmGeometry candidate = new(
            shoulderLinkLength,
            forearmLinkLength,
            toolRootLocalOffset + pickupLocalOffset,
            reachEpsilon);
        if (!candidate.IsValid)
            throw new ArgumentOutOfRangeException(nameof(shoulderLinkLength), "Planar robot geometry is invalid.");

        ShoulderLinkLength = shoulderLinkLength;
        ForearmLinkLength = forearmLinkLength;
        ToolRootLocalOffset = toolRootLocalOffset;
        PickupLocalOffset = pickupLocalOffset;
        ReachEpsilon = reachEpsilon;
        RebuildDhCompatibilityTable();
    }

    #endregion

    #region 关节状态与限位

    private float _pJointDisplacement;
    private const float PMin = 0f;
    private const float PMax = 45f;
    private const float ThetaMinDeg = -170f;
    private const float ThetaMaxDeg = 170f;

    public float D1Offset => _pJointDisplacement;
    public float Theta2 { get; private set; }
    public float Theta3 { get; private set; }
    public float Theta4 { get; private set; }
    public float ThetaMin => Mathf.DegToRad(ThetaMinDeg);
    public float ThetaMax => Mathf.DegToRad(ThetaMaxDeg);
    public PlanarJointPose PlanarPose => new(Theta2, Theta3, Theta4);
    public PlanarJointLimits RotationLimits => new(
        ThetaMin, ThetaMax,
        ThetaMin, ThetaMax,
        ThetaMin, ThetaMax);

    public Array<float> GetJointState() =>
        new() { 0f, D1Offset, Theta2, Theta3, Theta4 };

    public Array<Vector2> GetJointLimits() =>
        new()
        {
            Vector2.Zero,
            new Vector2(PMin, PMax),
            new Vector2(ThetaMin, ThetaMax),
            new Vector2(ThetaMin, ThetaMax),
            new Vector2(ThetaMin, ThetaMax),
            Vector2.Zero,
        };

    public void UpdateJointAngles(float theta2, float theta3, float theta4)
    {
        Theta2 = theta2;
        Theta3 = theta3;
        Theta4 = theta4;
        RebuildDhCompatibilityTable();
    }

    public void UpdatePJointDisplacement(float displacement)
    {
        _pJointDisplacement = Mathf.Clamp(displacement, PMin, PMax);
        RebuildDhCompatibilityTable();
    }

    #endregion

    #region DH 兼容视图

    private Array<float> _j0Dh;
    private Array<float> _j1Dh;
    private Array<float> _j2Dh;
    private Array<float> _j3Dh;
    private Array<float> _j4Dh;
    private Array<float> _endDh;

    /// <summary>
    /// 旧版 DH 风格数据视图。XY 运动学的事实源是 PlanarGeometry；该方法仅为兼容保留。
    /// </summary>
    public Array<Array<float>> GetDHParameters() =>
        new()
        {
            Duplicate(_j0Dh),
            Duplicate(_j1Dh),
            Duplicate(_j2Dh),
            Duplicate(_j3Dh),
            Duplicate(_j4Dh),
            Duplicate(_endDh)
        };

    private void InitializeDefaults()
    {
        Theta2 = Mathf.DegToRad(80f);
        Theta3 = Mathf.DegToRad(-160f);
        Theta4 = Mathf.DegToRad(80f);
        _pJointDisplacement = 0f;
        RebuildDhCompatibilityTable();
    }

    private void RebuildDhCompatibilityTable()
    {
        _j0Dh = new Array<float> { 0f, BaseHeight, 0f, 0f, 0f, 0f };
        _j1Dh = new Array<float> { 0f, _pJointDisplacement, 0f, 0f, 1f, 0f };
        _j2Dh = new Array<float> { Theta2, Joint2Offset, 0f, 0f, 0f, 0f };
        _j3Dh = new Array<float> { Theta3, Joint3Offset, ShoulderLinkLength, 0f, 0f, 0f };
        _j4Dh = new Array<float> { Theta4, Joint4Offset, ForearmLinkLength, 0f, 0f, 0f };
        _endDh = new Array<float> { 0f, 0f, EffectiveToolOffset.X, 0f, 0f, 0f };
    }

    private static Array<float> Duplicate(Array<float> source)
    {
        Array<float> copy = new();
        foreach (float value in source)
            copy.Add(value);
        return copy;
    }

    #endregion
}
