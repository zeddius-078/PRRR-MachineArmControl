using Godot;
using System;
using System.Collections.Generic;

public partial class ProceduralTransferController : Node2D
{
    #region 01 导出参数：机器人节点、工位几何、运动时序和 UI 绑定

    // 这个控制器负责一个完整的“取片/放片”程序化演示：
    // 1. 根据UI参数或鼠标点击确定工位位置和工位进出方向。
    // 2. 将末端取片点路径拆成径向段、过渡段、直排段。
    // 3. 每帧采样路径，再通过PRR平面逆运动学求出三个转动关节角。
    // 4. 用状态机组织伸出、停留取放片、反向缩回的动画流程。
    [ExportGroup("Robot")]
    // 场景节点引用。Joint2/Joint3/Joint4是三个旋转关节，EndEffector是片叉根节点。
    // Wafer和StationVisual不参与运动学，只负责演示中的晶圆和工位视觉反馈。
    [Export] public Node2D BaseOrigin;
    [Export] public Node2D Joint2;
    [Export] public Node2D Joint3;
    [Export] public Node2D Joint4;
    [Export] public Node2D EndEffector;
    [Export] public Sprite2D Wafer;
    [Export] public Sprite2D StationVisual;

    [ExportGroup("Geometry")]
    // Link1/Link2是两段主臂长度；ToolLength仅作为EndEffector未绑定时的兜底长度。
    // HomeRadius表示缩回时末端取片点到基座中心的半径，可由UI动态调节。
    [Export] public float Link1Length = 168f;
    [Export] public float Link2Length = 168f;
    [Export] public float ToolLength = 220f;
    [Export] public float HomeRadius = 180f;
    [Export] public float RadialExtendDistance = 150f;
    [Export] public float CenterLineTolerance = 8f;
    [Export] public float StationMouthInset = 32f;
    [Export] public float StationVisualRotationOffsetDeg = 90f;
    // PickupLocalOffset定义“晶圆中心/承片点”相对EndEffector节点的局部偏移。
    // Arm1/2/3统一高度后，EndEffector重新落回局部X轴；X=69对齐当前片叉槽中心。
    // IK求解的目标是这个取片点，而不是片叉根节点，否则会出现片叉越过Wafer或阶段跳变。
    [Export] public Vector2 PickupLocalOffset = new(69f, 0f);

    [ExportGroup("Motion")]
    // 速度直接表示承片点沿完整几何路径的弧长速度，不再伪装成统一关节角速度上限。
    [Export] public float EndEffectorSpeedPxPerSecond = 500f;
    [Export] public float MotionRampDuration = 0.08f;
    [Export] public float DwellDuration = 0.35f;
    [Export] public float TransitionTrimDistance = 72f;
    [Export] public float MinimumInlineSafetyLength = 96f;
    [Export] public float BezierHandleRatio = 0.42f;
    [Export] public float WristSingularityMargin = 72f;

    [ExportGroup("Inline Planner")]
    // Legacy完整保留旧几何；TangentIntersectionOptimized只替换非对心工位的三段连接边界。
    [Export] public InlinePlannerMode InlinePlanner = InlinePlannerMode.TangentIntersectionOptimized;
    [Export] public bool FallbackToLegacyOnPlannerFailure = true;
    [Export] public bool DebugDrawInlinePlanner;
    // FollowPathTangent让片叉跟随过渡曲线一阶导数；LegacySmoothStep保留旧姿态插值。
    [Export] public TransitionOrientationMode OptimizedTransitionOrientation = TransitionOrientationMode.FollowPathTangent;
    // 角度单位为度；先粗搜，再围绕最优候选细化。
    [Export] public float PlannerAngleSearchRangeDeg = 20f;
    [Export] public float PlannerCoarseAngleStepDeg = 4f;
    [Export] public float PlannerFineAngleStepDeg = 0.5f;
    // 裁切距离单位为像素，上限仍受TransitionTrimDistance约束。
    [Export] public float PlannerMinimumTrimDistance = 24f;
    [Export] public float PlannerTrimStep = 12f;
    // 未钳制IK的可达环余量和相邻规划采样的关节变化上限。
    [Export] public float PlannerMinimumIkReachMargin = 4f;
    [Export] public float PlannerMaximumJointStepDeg = 6f;
    [Export] public float PlannerMaximumCurvature = 0.035f;
    // 以下权重均只用于通过硬约束后的候选排序。
    [Export] public float PlannerTotalLengthWeight = 1f;
    [Export] public float PlannerTransitionLengthWeight = 0.7f;
    [Export] public float PlannerCurvatureWeight = 5f;
    [Export] public float PlannerCurvatureVariationWeight = 2f;
    [Export] public float PlannerAngleDeviationWeight = 0.35f;
    [Export] public float PlannerJointTravelWeight = 0.12f;
    [Export] public float PlannerJointStepWeight = 0.35f;
    [Export] public float PlannerReachMarginWeight = 0.2f;
    [Export] public float PlannerInlineExcessWeight = 0.1f;

    [ExportGroup("UI")]
    // UI滑条全部只在Idle状态响应，避免用户在运动中改写路径导致关节瞬跳。
    [Export] public HSlider StationSideSlider;
    [Export] public HSlider AxisDistanceSlider;
    [Export] public HSlider LateralOffsetSlider;
    [Export] public HSlider InlineStrokeSlider;
    [Export] public HSlider RetractRadiusSlider;
    [Export] public HSlider MotionSpeedSlider;
    [Export] public Label StationSideLabel;
    [Export] public Label AxisDistanceLabel;
    [Export] public Label LateralOffsetLabel;
    [Export] public Label InlineStrokeLabel;
    [Export] public Label RetractRadiusLabel;
    [Export] public Label MotionSpeedLabel;
    [Export] public Label ModeLabel;
    [Export] public Label PhaseLabel;
    [Export] public Button RunButton;
    [Export] public Button CenterLineButton;
    [Export] public Button PresetButton;
    [Export] public CheckButton AutoLoopButton;
    [Export] public Button ResetButton;

    #endregion

    #region 02 类型定义：运行状态、路径段类型、工位侧向、路径段和预设数据

    private enum RunState
    {
        // 状态机只描述“时间流程”，不直接保存路径几何。
        // Extend按正向路径采样，Retract按同一条路径反向采样，因此缩回天然是伸出的逆过程。
        Idle,
        Extend,
        Dwell,
        Retract
    }

    private enum SegmentKind
    {
        // 这些类型用于区分路径段、绘制颜色和UI阶段文字。
        // Centered是对心工位的简化路径；另外三段组合出非对心工位的取放片动作。
        Centered,
        Radial,
        Transition,
        Inline
    }

    private enum SegmentCurveKind
    {
        Linear,
        QuinticBezier
    }

    public enum InlinePlannerMode
    {
        Legacy,
        TangentIntersectionOptimized
    }

    public enum TransitionOrientationMode
    {
        LegacySmoothStep,
        FollowPathTangent
    }

    private enum StationSide
    {
        // 工位被约束在基座坐标系的四个主方向附近，符合直排工位通常沿X/Y轴两侧布置的假设。
        Right = 0,
        Top = 1,
        Left = 2,
        Bottom = 3
    }

    private readonly struct PathSegment
    {
        // 一段末端取片点轨迹：A/B是全局坐标，AngleA/AngleB是片叉朝向。
        // Position和Angle分开插值，让过渡段可以同时完成位置移动和末端方向对齐。
        public readonly Vector2 A;
        public readonly Vector2 B;
        public readonly Vector2 Control1;
        public readonly Vector2 Control2;
        public readonly Vector2 Control3;
        public readonly Vector2 Control4;
        public readonly float AngleA;
        public readonly float AngleB;
        public readonly SegmentKind Kind;
        public readonly SegmentCurveKind CurveKind;
        public readonly bool HasJointPose;
        public readonly float J2A;
        public readonly float J3A;
        public readonly float J4A;
        public readonly float J2B;
        public readonly float J3B;
        public readonly float J4B;

        public PathSegment(Vector2 a, Vector2 b, float angleA, float angleB, SegmentKind kind)
        {
            A = a;
            B = b;
            Control1 = a;
            Control2 = a;
            Control3 = b;
            Control4 = b;
            AngleA = angleA;
            AngleB = angleB;
            Kind = kind;
            CurveKind = SegmentCurveKind.Linear;
            HasJointPose = false;
            J2A = 0f;
            J3A = 0f;
            J4A = 0f;
            J2B = 0f;
            J3B = 0f;
            J4B = 0f;
        }

        public PathSegment(
            Vector2 a,
            Vector2 b,
            float angleA,
            float angleB,
            SegmentKind kind,
            float j2A,
            float j3A,
            float j4A,
            float j2B,
            float j3B,
            float j4B)
        {
            A = a;
            B = b;
            Control1 = a;
            Control2 = a;
            Control3 = b;
            Control4 = b;
            AngleA = angleA;
            AngleB = angleB;
            Kind = kind;
            CurveKind = SegmentCurveKind.Linear;
            HasJointPose = true;
            J2A = j2A;
            J3A = j3A;
            J4A = j4A;
            J2B = j2B;
            J3B = j3B;
            J4B = j4B;
        }

        public PathSegment(
            Vector2 a,
            Vector2 control1,
            Vector2 control2,
            Vector2 control3,
            Vector2 control4,
            Vector2 b,
            float angleA,
            float angleB,
            SegmentKind kind)
        {
            A = a;
            B = b;
            Control1 = control1;
            Control2 = control2;
            Control3 = control3;
            Control4 = control4;
            AngleA = angleA;
            AngleB = angleB;
            Kind = kind;
            CurveKind = SegmentCurveKind.QuinticBezier;
            HasJointPose = false;
            J2A = 0f;
            J3A = 0f;
            J4A = 0f;
            J2B = 0f;
            J3B = 0f;
            J4B = 0f;
        }
    }

    private readonly struct PoseSample
    {
        // 状态机每帧只需要一个PoseSample：末端取片点位置、片叉朝向、当前属于哪类路径段。
        public readonly Vector2 Position;
        public readonly float Angle;
        public readonly SegmentKind Kind;
        public readonly bool HasJointPose;
        public readonly float J2;
        public readonly float J3;
        public readonly float J4;

        public PoseSample(Vector2 position, float angle, SegmentKind kind)
        {
            Position = position;
            Angle = angle;
            Kind = kind;
            HasJointPose = false;
            J2 = 0f;
            J3 = 0f;
            J4 = 0f;
        }

        public PoseSample(Vector2 position, float angle, SegmentKind kind, float j2, float j3, float j4)
        {
            Position = position;
            Angle = angle;
            Kind = kind;
            HasJointPose = true;
            J2 = j2;
            J3 = j3;
            J4 = j4;
        }
    }

    private readonly struct StationPreset
    {
        // 预设只保存UI层面的工位参数，不保存派生出的路径点。
        // 这样所有入口都会统一经过ClampStationParameters和BuildPath。
        public readonly StationSide Side;
        public readonly float AxisDistance;
        public readonly float LateralOffset;
        public readonly float InlineStroke;

        public StationPreset(StationSide side, float axisDistance, float lateralOffset, float inlineStroke)
        {
            Side = side;
            AxisDistance = axisDistance;
            LateralOffset = lateralOffset;
            InlineStroke = inlineStroke;
        }
    }

    private readonly struct G2TransitionMetrics
    {
        public readonly float Score;
        public readonly float Length;
        public readonly float MaximumCurvature;
        public readonly float CurvatureVariation;
        public readonly int InflectionCount;

        public G2TransitionMetrics(
            float score,
            float length,
            float maximumCurvature,
            float curvatureVariation,
            int inflectionCount)
        {
            Score = score;
            Length = length;
            MaximumCurvature = maximumCurvature;
            CurvatureVariation = curvatureVariation;
            InflectionCount = inflectionCount;
        }
    }

    private readonly struct JointPose
    {
        public readonly float J2;
        public readonly float J3;
        public readonly float J4;

        public JointPose(float j2, float j3, float j4)
        {
            J2 = j2;
            J3 = j3;
            J4 = j4;
        }
    }

    private sealed class InlineJunctionPlan
    {
        public Vector2 Home;
        public Vector2 RadialDirection;
        public Vector2 Intersection;
        public Vector2 RadialEnd;
        public Vector2 InlineStart;
        public Vector2 Control1;
        public Vector2 Control2;
        public Vector2 Control3;
        public Vector2 Control4;
        public JointPose HomeJoints;
        public JointPose RadialEndJoints;
        public float HomeToolAngle;
        public float InlineAngle;
        public int BendSign;
        public float Score;
        public float TotalLength;
        public float TransitionLength;
        public float MaximumCurvature;
        public float CurvatureVariation;
        public int InflectionCount;
        public float MinimumIkReachMargin;
        public float MaximumJointStep;
        public float JointTravel;
        public float InlineLength;
        public float RadialAngleDeviation;
        public float RadialTrim;
        public float InlineTrim;
        public bool UsesPathTangent;
        public string SelectionNote = string.Empty;
    }

    #endregion

    #region 03 运行状态字段：路径缓存、工位参数、关节角、状态机和诊断缓存

    private readonly List<PathSegment> _segments = new();
    private readonly List<float> _segmentLengths = new();
    private readonly List<float[]> _segmentArcLengthTables = new();
    // 预设覆盖对心和非对心工位，便于快速检查径向、过渡、直排三段是否连续。
    private readonly StationPreset[] _presets =
    {
        new(StationSide.Right, 500f, -160f, 145f),
        new(StationSide.Right, 500f, 0f, 180f),
        new(StationSide.Top, 480f, 150f, 145f),
        new(StationSide.Left, 480f, -150f, 145f),
        new(StationSide.Bottom, 500f, 140f, 145f),
    };

    private RunState _state = RunState.Idle;
    // UI原始参数：工位侧向、沿主轴距离、离主轴偏移量、进入工位的直排行程。
    private StationSide _stationSide = StationSide.Right;
    private float _axisDistance = 500f;
    private float _lateralOffset = -160f;
    private float _inlineStroke = 180f;
    // BuildPath派生出的几何量，全部使用Godot全局坐标，方便和场景节点直接对齐。
    private Vector2 _targetOffset;
    private Vector2 _targetGlobal;
    private Vector2 _inlineStartGlobal;
    private Vector2 _radialEndGlobal;
    // _motionDir是工位进出方向，_sideTangent是工位排布方向。
    // 例如Right工位沿+X进出，排布偏移则沿Y方向变化。
    private Vector2 _motionDir = Vector2.Right;
    private Vector2 _sideTangent = Vector2.Down;
    private float _totalDuration = 1f;
    private float _totalPathLength = 1f;
    private ArcLengthMotionProfile _motionProfile;
    private float _stateTime;
    // 最近一次IK求出的三个关节角。后续IK会优先选择离当前角度更近的解，保持动画连续。
    private float _j2;
    private float _j3;
    private float _j4;
    // 二连杆平面IK有“肘上/肘下”两个解；这里记录优先弯折方向，避免路径起点或段切换时换解跳变。
    private int _preferredBendSign = 1;
    private bool _isCentered;
    // _carryingWafer表示晶圆当前是否跟随片叉，_placing表示本轮动作是放片还是取片。
    private bool _carryingWafer;
    private bool _placing;
    private int _presetIndex;
    private float _autoLoopDelay;
    // 仅保存最终选中和次优方案，用于可关闭的调试绘制；候选搜索过程不写运行路径。
    private InlineJunctionPlan _selectedInlinePlan;
    private InlineJunctionPlan _runnerUpInlinePlan;
    private Vector2 _legacyRadialDirection = Vector2.Right;
    private bool _plannerUsedLegacyFallback;
    private string _plannerFallbackReason = string.Empty;
    private bool _transitionUsesPathTangent;

    #endregion

    #region 04 Godot 生命周期：初始化、逐帧状态推进、鼠标交互和绘制入口

    public override void _Ready()
    {
        if (BaseOrigin == null || Joint2 == null || Joint3 == null || Joint4 == null || EndEffector == null)
        {
            GD.PrintErr("ProceduralTransferController: robot node paths are not assigned.");
            return;
        }

        // 先缓存场景初始角度，后续IK候选解会以这些角度作为连续性参考。
        _j2 = Joint2.Rotation;
        _j3 = Joint3.Rotation;
        _j4 = Joint4.Rotation;

        ConfigureSliders();
        WireUi();
        ApplyPreset(0);
        // ApplyPreset已经构建路径；这里再显式应用Home，保证启动第一帧和路径起点一致。
        ApplyHomePose();
        RefreshWafer();
        RefreshUi();
        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;

        if (_state == RunState.Idle)
        {
            // 自动循环只在Idle触发，上一轮缩回完成后通过_autoLoopDelay留出短暂停顿。
            if (AutoLoopButton != null && AutoLoopButton.ButtonPressed)
            {
                _autoLoopDelay -= dt;
                if (_autoLoopDelay <= 0f)
                    StartCycle();
            }

            return;
        }

        _stateTime += dt;

        if (_state == RunState.Extend)
        {
            // 正向伸出：完整路径只使用一条全局弧长速度曲线，段界不单独减速。
            float t = Mathf.Clamp(_stateTime / _totalDuration, 0f, 1f);
            PoseSample pose = SamplePath(t);
            ApplyPose(pose);

            if (t >= 1f)
            {
                // 到达工位后切换晶圆归属：取片时晶圆上手，放片时晶圆留在工位。
                _state = RunState.Dwell;
                _stateTime = 0f;
                _carryingWafer = !_placing;
                RefreshWafer();
                RefreshUi();
            }
        }
        else if (_state == RunState.Dwell)
        {
            // 停留阶段锁定在路径终点，避免计时停留时因浮点误差产生轻微漂移。
            PoseSample pose = SamplePath(1f);
            ApplyPose(pose);
            RefreshWafer();

            if (_stateTime >= DwellDuration)
            {
                _state = RunState.Retract;
                _stateTime = 0f;
                RefreshUi();
            }
        }
        else if (_state == RunState.Retract)
        {
            // 缩回是伸出的完整逆过程：直接用1-t反采样同一条路径。
            float t = Mathf.Clamp(_stateTime / _totalDuration, 0f, 1f);
            float pathT = 1f - t;
            PoseSample pose = SamplePath(pathT);
            ApplyPose(pose);

            if (t >= 1f)
            {
                _state = RunState.Idle;
                _stateTime = 0f;
                _autoLoopDelay = 0.8f;
                // 回到Home时重置IK分支，确保下一轮动作起点没有历史角度残留。
                ApplyHomePose();
                RefreshWafer();
                RefreshUi();
            }
        }

        RefreshWafer();
        QueueRedraw();
    }

    public override void _Input(InputEvent e)
    {
        // 鼠标点击只在工作区生效，左侧UI面板区域被排除。
        if (e is not InputEventMouseButton mouse ||
            mouse.ButtonIndex != MouseButton.Left ||
            !mouse.Pressed ||
            _state != RunState.Idle)
        {
            return;
        }

        Vector2 click = GetViewport().GetMousePosition();
        if (click.X < 390f)
            return;

        SetStationFromOffset(click - BaseOrigin.GlobalPosition);
    }

    public override void _Draw()
    {
        if (BaseOrigin == null || _segments.Count == 0)
            return;

        // 绘制工作空间参考：X/Y轴、最大取片点可达范围和基座中心。
        Vector2 basePos = ToLocal(BaseOrigin.GlobalPosition);
        float maxReach = MaxEndReach();
        DrawLine(basePos + Vector2.Left * maxReach, basePos + Vector2.Right * maxReach, new Color(0.88f, 0.94f, 0.98f, 0.22f), 2f);
        DrawLine(basePos + Vector2.Up * maxReach, basePos + Vector2.Down * maxReach, new Color(0.88f, 0.94f, 0.98f, 0.22f), 2f);
        DrawArc(basePos, maxReach, 0f, Mathf.Tau, 128, new Color(0.23f, 0.7f, 0.55f, 0.18f), 2f);
        DrawCircle(basePos, 5f, new Color(0.95f, 0.95f, 1f, 0.95f));

        Vector2 target = ToLocal(_targetGlobal);
        Vector2 inlineStart = ToLocal(_inlineStartGlobal);
        Vector2 rowA = ToLocal(_targetGlobal - _sideTangent * 260f);
        Vector2 rowB = ToLocal(_targetGlobal + _sideTangent * 260f);
        Color modeColor = _isCentered
            ? new Color(0.25f, 0.85f, 1f, 0.95f)
            : new Color(1f, 0.68f, 0.18f, 0.95f);

        // 绘制直排工位参考线、直排段和最终取片目标。
        DrawLine(rowA, rowB, new Color(0.9f, 0.95f, 1f, 0.2f), 2f);
        DrawLine(inlineStart, target, new Color(0.3f, 0.7f, 1f, 0.95f), 7f);
        DrawLine(target - _motionDir * 32f, target + _motionDir * 72f, WithAlpha(modeColor, 0.5f), 3f);
        DrawCircle(target, 10f, modeColor);

        // 按段绘制预计末端取片点轨迹。这里画的是目标轨迹，不是关节轨迹。
        for (int i = 0; i < _segments.Count; i++)
        {
            PathSegment segment = _segments[i];
            Color color = SegmentColor(segment.Kind);
            Vector2 prev = ToLocal(SegmentPosition(segment, 0f));
            const int steps = 28;
            for (int step = 1; step <= steps; step++)
            {
                float t = step / (float)steps;
                Vector2 cur = ToLocal(SegmentPosition(segment, t));
                DrawLine(prev, cur, color, 4f);
                prev = cur;
            }
        }

        DrawCircle(ToLocal(_radialEndGlobal), 5f, new Color(0.22f, 0.9f, 0.55f, 0.95f));
        DrawCircle(inlineStart, 5f, new Color(1f, 0.8f, 0.25f, 0.95f));

        if (DebugDrawInlinePlanner && !_isCentered)
            DrawInlinePlannerDebug(basePos);
    }

    private void DrawInlinePlannerDebug(Vector2 baseLocal)
    {
        Color stationAxisColor = new(0.72f, 0.78f, 0.86f, 0.65f);
        Color legacyColor = new(0.95f, 0.32f, 0.32f, 0.65f);
        Color selectedColor = new(0.25f, 1f, 0.72f, 0.95f);
        Color runnerColor = new(0.72f, 0.56f, 1f, 0.38f);
        Vector2 stationAxisStart = ToLocal(
            _targetGlobal - _motionDir * (_inlineStroke + CurrentTransitionTrimDistance() + 80f));
        Vector2 stationAxisEnd = ToLocal(_targetGlobal + _motionDir * 50f);
        DrawLine(stationAxisStart, stationAxisEnd, stationAxisColor, 2f);
        DrawLine(
            baseLocal,
            baseLocal + _legacyRadialDirection * MaxEndReach(),
            legacyColor,
            2f);

        if (_runnerUpInlinePlan != null)
        {
            DrawLine(
                baseLocal,
                ToLocal(_runnerUpInlinePlan.Intersection),
                runnerColor,
                1.5f);
            DrawPlannerBezier(_runnerUpInlinePlan, runnerColor, 2f);
        }

        if (_selectedInlinePlan == null)
        {
            string fallbackText = _plannerUsedLegacyFallback
                ? $"Legacy fallback: {_plannerFallbackReason}"
                : "Optimized planner has no selected candidate";
            DrawString(
                ThemeDB.FallbackFont,
                baseLocal + new Vector2(20f, -120f),
                fallbackText,
                HorizontalAlignment.Left,
                560f,
                13,
                legacyColor);
            return;
        }

        InlineJunctionPlan plan = _selectedInlinePlan;
        Vector2 intersection = ToLocal(plan.Intersection);
        Vector2 radialEnd = ToLocal(plan.RadialEnd);
        Vector2 inlineStart = ToLocal(plan.InlineStart);
        DrawLine(baseLocal, intersection, selectedColor, 2f);
        DrawCircle(intersection, 7f, new Color(1f, 1f, 1f, 0.95f));
        DrawCircle(radialEnd, 7f, selectedColor);
        DrawCircle(inlineStart, 7f, new Color(0.3f, 0.72f, 1f, 0.95f));
        DrawPlannerBezier(plan, selectedColor, 3f);
        DrawPlannerArrow(radialEnd, plan.RadialDirection, selectedColor);
        DrawPlannerArrow(inlineStart, _motionDir, new Color(0.3f, 0.72f, 1f, 0.95f));
        DrawString(
            ThemeDB.FallbackFont,
            intersection + new Vector2(8f, -8f),
            "I",
            HorizontalAlignment.Left,
            24f,
            14,
            new Color(1f, 1f, 1f, 0.95f));
        DrawString(
            ThemeDB.FallbackFont,
            baseLocal + new Vector2(-520f, -320f),
            $"score={plan.Score:F3}  L={plan.TotalLength:F1}  " +
            $"Lt={plan.TransitionLength:F1}  kmax={plan.MaximumCurvature:F4}  " +
            $"inf={plan.InflectionCount}",
            HorizontalAlignment.Left,
            760f,
            13,
            new Color(0.93f, 0.98f, 1f, 0.95f));
    }

    private void DrawPlannerBezier(InlineJunctionPlan plan, Color color, float width)
    {
        const int steps = 40;
        Vector2 previous = ToLocal(plan.RadialEnd);
        for (int i = 1; i <= steps; i++)
        {
            float t = i / (float)steps;
            Vector2 current = ToLocal(QuinticBezier(
                plan.RadialEnd,
                plan.Control1,
                plan.Control2,
                plan.Control3,
                plan.Control4,
                plan.InlineStart,
                t));
            DrawLine(previous, current, color, width);
            previous = current;
        }
    }

    private void DrawPlannerArrow(Vector2 origin, Vector2 direction, Color color)
    {
        direction = SafeNormalize(direction, Vector2.Right);
        Vector2 tip = origin + direction * 42f;
        DrawLine(origin, tip, color, 3f);
        DrawLine(tip, tip + Rotate(-direction, 0.55f) * 10f, color, 3f);
        DrawLine(tip, tip + Rotate(-direction, -0.55f) * 10f, color, 3f);
    }

    #endregion

    #region 05 UI 与工位参数：滑条配置、按钮事件、预设、鼠标选点和参数约束

    private void ConfigureSliders()
    {
        // Slider范围在代码里统一配置，场景文件中的默认值只作为编辑器可见的初值。
        if (StationSideSlider != null)
        {
            StationSideSlider.MinValue = 0;
            StationSideSlider.MaxValue = 3;
            StationSideSlider.Step = 1;
            StationSideSlider.Rounded = true;
        }

        if (AxisDistanceSlider != null)
        {
            AxisDistanceSlider.MinValue = 350;
            AxisDistanceSlider.MaxValue = 520;
            AxisDistanceSlider.Step = 1;
        }

        if (LateralOffsetSlider != null)
        {
            LateralOffsetSlider.MinValue = -220;
            LateralOffsetSlider.MaxValue = 220;
            LateralOffsetSlider.Step = 1;
        }

        if (InlineStrokeSlider != null)
        {
            InlineStrokeSlider.MinValue = Mathf.Max(80f, MinimumInlineSafetyLength);
            InlineStrokeSlider.MaxValue = 230;
            InlineStrokeSlider.Step = 1;
        }

        if (RetractRadiusSlider != null)
        {
            RetractRadiusSlider.MinValue = 130;
            RetractRadiusSlider.MaxValue = MaxRetractRadius();
            RetractRadiusSlider.Step = 1;
        }

        if (MotionSpeedSlider != null)
        {
            MotionSpeedSlider.MinValue = 100;
            MotionSpeedSlider.MaxValue = 1200;
            MotionSpeedSlider.Step = 10;
            MotionSpeedSlider.Value = EndEffectorSpeedPxPerSecond;
        }
    }

    private void WireUi()
    {
        // 所有UI入口最终都调用OnStationControlsChanged或对应命令函数，避免路径刷新逻辑分散。
        if (StationSideSlider != null)
            StationSideSlider.ValueChanged += _ => OnStationControlsChanged();
        if (AxisDistanceSlider != null)
            AxisDistanceSlider.ValueChanged += _ => OnStationControlsChanged();
        if (LateralOffsetSlider != null)
            LateralOffsetSlider.ValueChanged += _ => OnStationControlsChanged();
        if (InlineStrokeSlider != null)
            InlineStrokeSlider.ValueChanged += _ => OnStationControlsChanged();
        if (RetractRadiusSlider != null)
            RetractRadiusSlider.ValueChanged += _ => OnStationControlsChanged();
        if (MotionSpeedSlider != null)
            MotionSpeedSlider.ValueChanged += _ => OnStationControlsChanged();
        if (RunButton != null)
            RunButton.Pressed += StartCycle;
        if (CenterLineButton != null)
            CenterLineButton.Pressed += MoveToCenterLine;
        if (PresetButton != null)
            PresetButton.Pressed += NextPreset;
        if (ResetButton != null)
            ResetButton.Pressed += ResetToHome;
    }

    private void OnStationControlsChanged()
    {
        if (_state != RunState.Idle)
            return;

        // 先读取UI，再统一做几何约束，然后同步回UI，保证Label/Slider显示的是实际可执行参数。
        _stationSide = (StationSide)Math.Clamp(
            Mathf.RoundToInt(StationSideSlider != null ? (float)StationSideSlider.Value : (float)_stationSide),
            0,
            3
        );
        _axisDistance = AxisDistanceSlider != null ? (float)AxisDistanceSlider.Value : _axisDistance;
        _lateralOffset = LateralOffsetSlider != null ? (float)LateralOffsetSlider.Value : _lateralOffset;
        _inlineStroke = InlineStrokeSlider != null ? (float)InlineStrokeSlider.Value : _inlineStroke;
        HomeRadius = RetractRadiusSlider != null ? (float)RetractRadiusSlider.Value : HomeRadius;
        EndEffectorSpeedPxPerSecond = MotionSpeedSlider != null
            ? (float)MotionSpeedSlider.Value
            : EndEffectorSpeedPxPerSecond;

        ClampStationParameters();
        SyncStationSliders();
        BuildPath();
        ApplyHomePose();
        RefreshWafer();
        RefreshUi();
        QueueRedraw();
    }

    private void StartCycle()
    {
        if (_state != RunState.Idle || _segments.Count == 0)
            return;

        // 动作开始前重建路径并落到Home，避免用户刚改完参数后首帧从旧路径残留角度开始。
        BuildPath();
        ApplyHomePose();
        RefreshWafer();
        // 若当前已经拿着晶圆，本轮就是放片；否则本轮就是取片。
        _placing = _carryingWafer;
        _state = RunState.Extend;
        _stateTime = 0f;
        _autoLoopDelay = 0f;
        RefreshUi();
    }

    private void ResetToHome()
    {
        _state = RunState.Idle;
        _stateTime = 0f;
        _carryingWafer = false;
        _placing = false;
        _autoLoopDelay = 0f;
        if (AutoLoopButton != null)
            AutoLoopButton.ButtonPressed = false;
        BuildPath();
        ApplyHomePose();
        RefreshWafer();
        RefreshUi();
        QueueRedraw();
    }

    private void MoveToCenterLine()
    {
        if (_state != RunState.Idle)
            return;

        // 对心工位是lateralOffset接近0的特殊情况，BuildPath会生成单段径向伸缩。
        _lateralOffset = 0f;
        ClampStationParameters();
        SyncStationSliders();
        BuildPath();
        ApplyHomePose();
        RefreshWafer();
        RefreshUi();
        QueueRedraw();
    }

    private void NextPreset()
    {
        if (_state != RunState.Idle)
            return;

        _presetIndex = (_presetIndex + 1) % _presets.Length;
        ApplyPreset(_presetIndex);
    }

    private void ApplyPreset(int index)
    {
        _presetIndex = Math.Clamp(index, 0, _presets.Length - 1);
        StationPreset preset = _presets[_presetIndex];
        _stationSide = preset.Side;
        _axisDistance = preset.AxisDistance;
        _lateralOffset = preset.LateralOffset;
        _inlineStroke = preset.InlineStroke;

        ClampStationParameters();
        SyncStationSliders();
        BuildPath();
        ApplyHomePose();
        RefreshWafer();
        RefreshUi();
        QueueRedraw();
    }

    private void SetStationFromOffset(Vector2 offset)
    {
        // 鼠标点击点会吸附到离它更近的X或Y主轴侧，避免生成斜向直排工位。
        if (Mathf.Abs(offset.X) >= Mathf.Abs(offset.Y))
        {
            _stationSide = offset.X >= 0f ? StationSide.Right : StationSide.Left;
            _axisDistance = Mathf.Abs(offset.X);
            _lateralOffset = offset.Y;
        }
        else
        {
            _stationSide = offset.Y >= 0f ? StationSide.Bottom : StationSide.Top;
            _axisDistance = Mathf.Abs(offset.Y);
            _lateralOffset = offset.X;
        }

        ClampStationParameters();
        SyncStationSliders();
        BuildPath();
        ApplyHomePose();
        RefreshWafer();
        RefreshUi();
        QueueRedraw();
    }

    private void ClampStationParameters()
    {
        // HomeRadius太大时会让腕点接近基座奇异位，因此上限按片叉取片点长度动态收窄。
        HomeRadius = Mathf.Clamp(HomeRadius, 130f, MaxRetractRadius());
        // 目标点必须在取片点最大可达范围内；侧向偏移也按当前轴向距离反算可达圆截面。
        _axisDistance = Mathf.Clamp(_axisDistance, 350f, MaxEndReach() - 12f);
        float maxOffsetByReach = Mathf.Sqrt(Mathf.Max(0f, MaxEndReach() * MaxEndReach() - _axisDistance * _axisDistance)) - 8f;
        float maxOffset = Mathf.Clamp(maxOffsetByReach, 0f, 220f);
        _lateralOffset = Mathf.Clamp(_lateralOffset, -maxOffset, maxOffset);

        // 直排行程不能超过目标点到Home之间的有效余量，否则过渡段会被压到不可控。
        float minInlineStroke = Mathf.Max(80f, MinimumInlineSafetyLength);
        float maxStroke = Mathf.Max(minInlineStroke, _axisDistance - HomeRadius - 45f);
        _inlineStroke = Mathf.Clamp(_inlineStroke, minInlineStroke, Mathf.Min(230f, maxStroke));
        TransitionTrimDistance = Mathf.Clamp(TransitionTrimDistance, 24f, 140f);
        MinimumInlineSafetyLength = Mathf.Clamp(MinimumInlineSafetyLength, 80f, 160f);
        BezierHandleRatio = Mathf.Clamp(BezierHandleRatio, 0.15f, 0.75f);
        WristSingularityMargin = Mathf.Clamp(WristSingularityMargin, 48f, 120f);
        EndEffectorSpeedPxPerSecond = Mathf.Clamp(EndEffectorSpeedPxPerSecond, 100f, 1200f);
        MotionRampDuration = Mathf.Clamp(MotionRampDuration, 0.02f, 0.25f);
    }

    private void SyncStationSliders()
    {
        // SetValueNoSignal避免程序写回Slider时再次触发ValueChanged递归刷新。
        if (StationSideSlider != null)
            StationSideSlider.SetValueNoSignal((float)_stationSide);
        if (AxisDistanceSlider != null)
            AxisDistanceSlider.SetValueNoSignal(_axisDistance);
        if (LateralOffsetSlider != null)
            LateralOffsetSlider.SetValueNoSignal(_lateralOffset);
        if (InlineStrokeSlider != null)
            InlineStrokeSlider.SetValueNoSignal(_inlineStroke);
        if (RetractRadiusSlider != null)
        {
            RetractRadiusSlider.MaxValue = MaxRetractRadius();
            RetractRadiusSlider.SetValueNoSignal(HomeRadius);
        }
        if (MotionSpeedSlider != null)
            MotionSpeedSlider.SetValueNoSignal(EndEffectorSpeedPxPerSecond);
    }

    #endregion

    #region 06 路径规划：根据工位偏移生成径向、过渡、直排或对心路径

    private void BuildPath()
    {
        _segments.Clear();
        _selectedInlinePlan = null;
        _runnerUpInlinePlan = null;
        _plannerUsedLegacyFallback = false;
        _plannerFallbackReason = string.Empty;
        _transitionUsesPathTangent = false;

        // 坐标约定：所有路径点都以BaseOrigin为中心构建，最终转换为Godot全局坐标。
        Vector2 basePos = BaseOrigin.GlobalPosition;
        _motionDir = SideDirection(_stationSide);
        _sideTangent = SideTangent(_stationSide);
        // 工位目标 = 主轴方向距离 + 主轴垂直方向偏移。
        _targetOffset = _motionDir * _axisDistance + _sideTangent * _lateralOffset;
        _targetGlobal = basePos + _targetOffset;
        // 直排段起点在工位入口方向反向退_inlineStroke处。
        _inlineStartGlobal = _targetGlobal - _motionDir * _inlineStroke;
        _isCentered = Mathf.Abs(_lateralOffset) <= CenterLineTolerance;
        _legacyRadialDirection = _isCentered
            ? _motionDir
            : SafeNormalize(_targetOffset, _motionDir);

        if (_isCentered)
        {
            UpdateBendPreference();
            Vector2 radialDir = _motionDir;
            Vector2 home = basePos + radialDir * HomeRadius;
            float inlineAngle = _motionDir.Angle();
            SelectBendPreferenceForHome(home, AngleToVector(inlineAngle));

            // 对心工位同样使用关节空间 1:−2:1 径向伸缩，避免腕点穿越基座奇点。
            SolveIk(home, AngleToVector(inlineAngle), true, out float homeJ2, out float homeJ3, out float homeJ4);
            float homeToolAngle = homeJ2 + homeJ3 + homeJ4;

            float targetRadius = (_targetGlobal - basePos).Length();
            float s = FindRadialExtensionParameter(homeJ2, homeJ3, homeJ4, radialDir, targetRadius, basePos);
            float radialEndJ2 = homeJ2 + s;
            float radialEndJ3 = homeJ3 - 2f * s;
            float radialEndJ4 = homeJ4 + s;
            _radialEndGlobal = ComputeEndEffectorPosition(radialEndJ2, radialEndJ3, radialEndJ4, basePos);

            _segments.Add(new PathSegment(
                home,
                _radialEndGlobal,
                homeToolAngle,
                homeToolAngle,
                SegmentKind.Centered,
                homeJ2,
                homeJ3,
                homeJ4,
                radialEndJ2,
                radialEndJ3,
                radialEndJ4));
        }
        else if (InlinePlanner == InlinePlannerMode.TangentIntersectionOptimized)
        {
            Vector2 rawInlineStartGlobal = _inlineStartGlobal;
            int preferredBendSign = PreferredBendSignForStation();
            if (TryPlanOptimizedInlineJunction(
                    basePos,
                    rawInlineStartGlobal,
                    _legacyRadialDirection,
                    preferredBendSign,
                    out InlineJunctionPlan selected,
                    out InlineJunctionPlan runnerUp,
                    out string failureReason))
            {
                _selectedInlinePlan = selected;
                _runnerUpInlinePlan = runnerUp;
                CommitOptimizedOffsetPath(selected);
                PrintSelectedPlannerDiagnostics(selected, runnerUp);
            }
            else
            {
                _plannerFallbackReason = failureReason;
                if (FallbackToLegacyOnPlannerFailure)
                {
                    _plannerUsedLegacyFallback = true;
                    GD.PushWarning(
                        $"[InlinePlannerFallback] side={SideName(_stationSide)}, " +
                        $"axis={_axisDistance:F1}, offset={_lateralOffset:F1}, inline={_inlineStroke:F1}, " +
                        $"reason={failureReason}");
                    BuildLegacyOffsetPath(basePos, rawInlineStartGlobal);
                }
                else
                {
                    GD.PrintErr(
                        $"[InlinePlanner] fail-closed because no optimized path was feasible and " +
                        $"FallbackToLegacyOnPlannerFailure=false. side={SideName(_stationSide)}, " +
                        $"reason={failureReason}");
                    BuildPlannerFailureHoldPath(basePos);
                }
            }
        }
        else
        {
            BuildLegacyOffsetPath(basePos, _inlineStartGlobal);
        }

        RebuildPathLengthCache();
        if (!ArcLengthMotionProfile.TryCreate(
                _totalPathLength,
                CurrentEndEffectorSpeed(),
                CurrentMotionRampDuration(),
                out _motionProfile,
                out string timingError))
        {
            GD.PrintErr(
                $"ProceduralTransferController: invalid arc-length timing: {timingError}");
            _totalDuration = 1f;
        }
        else
        {
            _totalDuration = _motionProfile.Duration;
        }

        UpdateStationVisual();
    }

    private void BuildLegacyOffsetPath(Vector2 basePos, Vector2 rawInlineStartGlobal)
    {
        UpdateBendPreference();
        Vector2 radialDir = _legacyRadialDirection;
        Vector2 home = basePos + radialDir * HomeRadius;
        float radialAngle = radialDir.Angle();
        float inlineAngle = _motionDir.Angle();
        SelectBendPreferenceForHome(home, AngleToVector(radialAngle));

        // Legacy分支逐句保留原算法：径向方向仍由base->target决定，裁切仍使用固定上限。
        SolveIk(home, AngleToVector(radialAngle), true, out float homeJ2, out float homeJ3, out float homeJ4);
        float homeToolAngle = homeJ2 + homeJ3 + homeJ4;
        Vector2 inlineStartOffset = rawInlineStartGlobal - basePos;
        float inlineStartRadius = inlineStartOffset.Length();
        float inlineStartProjection = inlineStartOffset.Dot(radialDir);
        float radialUpper = Mathf.Max(HomeRadius + 35f, inlineStartRadius - 8f);
        float targetRadialRadius = Mathf.Clamp(inlineStartProjection, HomeRadius + 35f, radialUpper);
        float radialTrim = Mathf.Min(CurrentTransitionTrimDistance(), Mathf.Max(0f, targetRadialRadius - (HomeRadius + 35f)));
        float trimmedRadialRadius = SmoothRadialTargetRadius(targetRadialRadius, targetRadialRadius - radialTrim);
        float inlineTrim = Mathf.Min(CurrentTransitionTrimDistance(), Mathf.Max(0f, _inlineStroke - MinInlineStraightDistance()));
        _inlineStartGlobal = rawInlineStartGlobal + _motionDir * inlineTrim;

        float s = FindRadialExtensionParameter(homeJ2, homeJ3, homeJ4, radialDir, trimmedRadialRadius, basePos);
        float radialEndJ2 = homeJ2 + s;
        float radialEndJ3 = homeJ3 - 2f * s;
        float radialEndJ4 = homeJ4 + s;
        _radialEndGlobal = ComputeEndEffectorPosition(radialEndJ2, radialEndJ3, radialEndJ4, basePos);

        _segments.Add(new PathSegment(
            home,
            _radialEndGlobal,
            homeToolAngle,
            homeToolAngle,
            SegmentKind.Radial,
            homeJ2,
            homeJ3,
            homeJ4,
            radialEndJ2,
            radialEndJ3,
            radialEndJ4));
        Vector2 radialTangent = SafeNormalize(_radialEndGlobal - home, radialDir);
        BuildG2BezierControls(
            _radialEndGlobal,
            _inlineStartGlobal,
            radialTangent,
            _motionDir,
            out Vector2 control1,
            out Vector2 control2,
            out Vector2 control3,
            out Vector2 control4);
        _segments.Add(new PathSegment(
            _radialEndGlobal,
            control1,
            control2,
            control3,
            control4,
            _inlineStartGlobal,
            homeToolAngle,
            inlineAngle,
            SegmentKind.Transition));
        _segments.Add(new PathSegment(
            _inlineStartGlobal,
            _targetGlobal,
            inlineAngle,
            inlineAngle,
            SegmentKind.Inline));
    }

    private void CommitOptimizedOffsetPath(InlineJunctionPlan plan)
    {
        _preferredBendSign = plan.BendSign;
        _radialEndGlobal = plan.RadialEnd;
        _inlineStartGlobal = plan.InlineStart;
        _transitionUsesPathTangent = plan.UsesPathTangent;

        _segments.Add(new PathSegment(
            plan.Home,
            plan.RadialEnd,
            plan.HomeToolAngle,
            plan.HomeToolAngle,
            SegmentKind.Radial,
            plan.HomeJoints.J2,
            plan.HomeJoints.J3,
            plan.HomeJoints.J4,
            plan.RadialEndJoints.J2,
            plan.RadialEndJoints.J3,
            plan.RadialEndJoints.J4));
        _segments.Add(new PathSegment(
            plan.RadialEnd,
            plan.Control1,
            plan.Control2,
            plan.Control3,
            plan.Control4,
            plan.InlineStart,
            plan.HomeToolAngle,
            plan.InlineAngle,
            SegmentKind.Transition));
        _segments.Add(new PathSegment(
            plan.InlineStart,
            _targetGlobal,
            plan.InlineAngle,
            plan.InlineAngle,
            SegmentKind.Inline));
    }

    private void BuildPlannerFailureHoldPath(Vector2 basePos)
    {
        UpdateBendPreference();
        Vector2 radialDir = _legacyRadialDirection;
        Vector2 home = basePos + radialDir * HomeRadius;
        SelectBendPreferenceForHome(home, radialDir);
        SolveIk(home, radialDir, true, out float j2, out float j3, out float j4);
        float toolAngle = j2 + j3 + j4;
        _radialEndGlobal = home;
        _inlineStartGlobal = _targetGlobal - _motionDir * _inlineStroke;
        _segments.Add(new PathSegment(
            home,
            home,
            toolAngle,
            toolAngle,
            SegmentKind.Radial,
            j2,
            j3,
            j4,
            j2,
            j3,
            j4));
    }

    private bool TryPlanOptimizedInlineJunction(
        Vector2 basePos,
        Vector2 rawInlineStartGlobal,
        Vector2 legacyRadialDirection,
        int preferredBendSign,
        out InlineJunctionPlan selected,
        out InlineJunctionPlan runnerUp,
        out string failureReason)
    {
        selected = null;
        runnerUp = null;
        failureReason = string.Empty;
        Dictionary<string, int> rejectionCounts = new();
        int evaluatedCount = 0;
        int acceptedCount = 0;

        Vector2 naturalDirection = SafeNormalize(rawInlineStartGlobal - basePos, legacyRadialDirection);
        float searchCenterAngle = naturalDirection.Angle();
        float range = Mathf.DegToRad(Mathf.Clamp(PlannerAngleSearchRangeDeg, 2f, 45f));
        float coarseStep = Mathf.DegToRad(Mathf.Clamp(PlannerCoarseAngleStepDeg, 1f, 10f));
        List<float> coarseAngles = BuildPlannerAngleCandidates(
            searchCenterAngle,
            range,
            coarseStep,
            legacyRadialDirection.Angle());

        // 第一轮只接受零反曲候选；先对称裁切，再允许两侧独立裁切。
        SearchInlinePlannerCandidates(
            basePos,
            naturalDirection,
            preferredBendSign,
            coarseAngles,
            false,
            0,
            null,
            "C-shaped symmetric trim",
            ref selected,
            ref runnerUp,
            rejectionCounts,
            ref evaluatedCount,
            ref acceptedCount);
        if (selected == null)
        {
            SearchInlinePlannerCandidates(
                basePos,
                naturalDirection,
                preferredBendSign,
                coarseAngles,
                true,
                0,
                null,
                "C-shaped asymmetric trim",
                ref selected,
                ref runnerUp,
                rejectionCounts,
                ref evaluatedCount,
                ref acceptedCount);
        }

        bool requiredInflection = selected == null;
        if (requiredInflection)
        {
            // 只有所有C形候选均失败时才允许一次平滑反曲，并将原因写入最终诊断。
            SearchInlinePlannerCandidates(
                basePos,
                naturalDirection,
                preferredBendSign,
                coarseAngles,
                true,
                1,
                null,
                "single inflection required after all C-shaped candidates failed",
                ref selected,
                ref runnerUp,
                rejectionCounts,
                ref evaluatedCount,
                ref acceptedCount);
        }

        if (selected == null)
        {
            failureReason =
                $"no feasible candidate after {evaluatedCount} evaluations; " +
                SummarizePlannerRejections(rejectionCounts);
            return false;
        }

        // 围绕粗搜最优角做0.25°~1°级细化，裁切仍由同一硬约束过滤。
        float fineStep = Mathf.DegToRad(Mathf.Clamp(PlannerFineAngleStepDeg, 0.25f, 1f));
        List<float> fineAngles = BuildPlannerAngleCandidates(
            selected.RadialDirection.Angle(),
            coarseStep * 0.375f,
            fineStep,
            selected.RadialDirection.Angle());
        InlineJunctionPlan fineSearchSeed = selected;
        SearchInlinePlannerCandidates(
            basePos,
            naturalDirection,
            preferredBendSign,
            fineAngles,
            true,
            requiredInflection ? 1 : 0,
            fineSearchSeed,
            requiredInflection
                ? "single inflection required after all C-shaped candidates failed"
                : "C-shaped fine search",
            ref selected,
            ref runnerUp,
            rejectionCounts,
            ref evaluatedCount,
            ref acceptedCount);

        if (selected.InflectionCount > 0)
        {
            selected.SelectionNote =
                "all zero-inflection candidates failed hard constraints; one smooth inflection was required";
            GD.PushWarning(
                $"[InlinePlanner] one inflection accepted only after C-shaped search failed. " +
                $"side={SideName(_stationSide)}, offset={_lateralOffset:F1}");
        }

        return true;
    }

    private void SearchInlinePlannerCandidates(
        Vector2 basePos,
        Vector2 naturalDirection,
        int preferredBendSign,
        List<float> angles,
        bool allowAsymmetricTrim,
        int maximumInflectionCount,
        InlineJunctionPlan trimSeed,
        string selectionNote,
        ref InlineJunctionPlan best,
        ref InlineJunctionPlan runnerUp,
        Dictionary<string, int> rejectionCounts,
        ref int evaluatedCount,
        ref int acceptedCount)
    {
        float minimumTrim = Mathf.Clamp(
            PlannerMinimumTrimDistance,
            8f,
            CurrentTransitionTrimDistance());
        float trimStep = Mathf.Clamp(PlannerTrimStep, 4f, 32f);
        float minimumInlineLength = MinInlineStraightDistance();
        const float minimumRadialStraightLength = 35f;

        foreach (float angle in angles)
        {
            Vector2 radialDirection = AngleToVector(angle);
            if (radialDirection.Dot(_motionDir) <= 0.05f)
            {
                IncrementPlannerRejection(rejectionCounts, "radial points away from station");
                continue;
            }

            if (!TryIntersectPlanningLines(
                    basePos,
                    radialDirection,
                    _targetGlobal,
                    _motionDir,
                    out Vector2 intersection,
                    out float radialDistance,
                    out float stationOutsideDistance,
                    out string intersectionFailure))
            {
                IncrementPlannerRejection(rejectionCounts, intersectionFailure);
                continue;
            }

            float maximumRadialTrim = Mathf.Min(
                CurrentTransitionTrimDistance(),
                radialDistance - HomeRadius - minimumRadialStraightLength);
            float maximumInlineTrim = Mathf.Min(
                CurrentTransitionTrimDistance(),
                stationOutsideDistance - minimumInlineLength);
            if (maximumRadialTrim < minimumTrim || maximumInlineTrim < -0.01f)
            {
                IncrementPlannerRejection(rejectionCounts, "insufficient trim reserve");
                continue;
            }

            float minimumInlineTrim = maximumInlineTrim >= minimumTrim
                ? minimumTrim
                : 0f;
            List<float> radialTrims = BuildPlannerTrimCandidates(minimumTrim, maximumRadialTrim, trimStep);
            List<float> inlineTrims = allowAsymmetricTrim
                ? BuildPlannerTrimCandidates(minimumInlineTrim, maximumInlineTrim, trimStep)
                : radialTrims;
            if (trimSeed != null)
            {
                radialTrims = BuildLocalPlannerTrimCandidates(
                    minimumTrim,
                    maximumRadialTrim,
                    trimSeed.RadialTrim,
                    trimStep);
                inlineTrims = BuildLocalPlannerTrimCandidates(
                    minimumInlineTrim,
                    maximumInlineTrim,
                    trimSeed.InlineTrim,
                    trimStep);
            }

            foreach (float radialTrim in radialTrims)
            {
                foreach (float inlineTrim in inlineTrims)
                {
                    if (!allowAsymmetricTrim && Mathf.Abs(radialTrim - inlineTrim) > 0.01f)
                        continue;
                    if (inlineTrim > maximumInlineTrim + 0.01f)
                        continue;

                    evaluatedCount++;
                    if (!TryEvaluateInlineJunctionCandidate(
                            basePos,
                            naturalDirection,
                            radialDirection,
                            intersection,
                            radialDistance,
                            stationOutsideDistance,
                            radialTrim,
                            inlineTrim,
                            preferredBendSign,
                            maximumInflectionCount,
                            selectionNote,
                            out InlineJunctionPlan candidate,
                            out string rejectionReason))
                    {
                        IncrementPlannerRejection(rejectionCounts, rejectionReason);
                        continue;
                    }

                    acceptedCount++;
                    ConsiderInlinePlannerCandidate(candidate, ref best, ref runnerUp);
                }
            }
        }
    }

    private bool TryEvaluateInlineJunctionCandidate(
        Vector2 basePos,
        Vector2 naturalDirection,
        Vector2 radialDirection,
        Vector2 intersection,
        float intersectionRadialDistance,
        float stationOutsideDistance,
        float radialTrim,
        float inlineTrim,
        int preferredBendSign,
        int maximumInflectionCount,
        string selectionNote,
        out InlineJunctionPlan plan,
        out string rejectionReason)
    {
        plan = null;
        rejectionReason = string.Empty;
        Vector2 home = basePos + radialDirection * HomeRadius;
        float radialAngle = radialDirection.Angle();
        float inlineAngle = _motionDir.Angle();

        if (!TrySelectHomeJointPose(
                home,
                radialAngle,
                preferredBendSign,
                out JointPose homeJoints,
                out int selectedBendSign,
                out rejectionReason))
        {
            return false;
        }

        float requestedRadialRadius = intersectionRadialDistance - radialTrim;
        if (requestedRadialRadius <= HomeRadius + 34.9f)
        {
            rejectionReason = "radial segment too short";
            return false;
        }

        float radialParameter = FindOptimizedRadialExtensionParameter(
            homeJoints.J2,
            homeJoints.J3,
            homeJoints.J4,
            radialDirection,
            requestedRadialRadius,
            basePos);
        JointPose radialEndJoints = new(
            homeJoints.J2 + radialParameter,
            homeJoints.J3 - 2f * radialParameter,
            homeJoints.J4 + radialParameter);
        Vector2 radialEnd = ComputeEndEffectorPosition(
            radialEndJoints.J2,
            radialEndJoints.J3,
            radialEndJoints.J4,
            basePos);
        float actualRadialRadius = (radialEnd - basePos).Dot(radialDirection);
        float radialLineError = Mathf.Abs(Cross(radialEnd - basePos, radialDirection));
        if (Mathf.Abs(actualRadialRadius - requestedRadialRadius) > 7f || radialLineError > 1f)
        {
            rejectionReason = "radial invariant endpoint error";
            return false;
        }
        Vector2 inlineStart = intersection + _motionDir * inlineTrim;
        float inlineLength = (_targetGlobal - inlineStart).Dot(_motionDir);
        float inlineLateralError = Mathf.Abs(Cross(_targetGlobal - inlineStart, _motionDir));
        if (inlineLength < MinInlineStraightDistance() - 0.01f || inlineLateralError > 0.1f)
        {
            rejectionReason = "inline safety length";
            return false;
        }

        Vector2 radialTangent = SafeNormalize(radialEnd - home, radialDirection);
        if (!TryBuildG2BezierControls(
                radialEnd,
                inlineStart,
                radialTangent,
                _motionDir,
                8,
                maximumInflectionCount,
                out Vector2 control1,
                out Vector2 control2,
                out Vector2 control3,
                out Vector2 control4,
                out G2TransitionMetrics curveMetrics))
        {
            rejectionReason = maximumInflectionCount == 0
                ? "no regular C-shaped G2 curve"
                : "no regular single-inflection G2 curve";
            return false;
        }

        if (curveMetrics.MaximumCurvature > Mathf.Max(0.005f, PlannerMaximumCurvature))
        {
            rejectionReason = "curvature limit";
            return false;
        }

        if (!ValidateTransitionMonotonicity(
                radialEnd,
                control1,
                control2,
                control3,
                control4,
                inlineStart,
                out rejectionReason))
        {
            return false;
        }

        float radialLength = EstimateRadialJointPathLength(homeJoints, radialEndJoints, basePos);
        InlineJunctionPlan candidate = new()
        {
            Home = home,
            RadialDirection = radialDirection,
            Intersection = intersection,
            RadialEnd = radialEnd,
            InlineStart = inlineStart,
            Control1 = control1,
            Control2 = control2,
            Control3 = control3,
            Control4 = control4,
            HomeJoints = homeJoints,
            RadialEndJoints = radialEndJoints,
            HomeToolAngle = homeJoints.J2 + homeJoints.J3 + homeJoints.J4,
            InlineAngle = inlineAngle,
            BendSign = selectedBendSign,
            TransitionLength = curveMetrics.Length,
            MaximumCurvature = curveMetrics.MaximumCurvature,
            CurvatureVariation = curveMetrics.CurvatureVariation,
            InflectionCount = curveMetrics.InflectionCount,
            InlineLength = inlineLength,
            RadialAngleDeviation = Mathf.Abs(AngleDelta(naturalDirection.Angle(), radialDirection.Angle())),
            RadialTrim = radialTrim,
            InlineTrim = inlineTrim,
            UsesPathTangent =
                OptimizedTransitionOrientation == TransitionOrientationMode.FollowPathTangent,
            SelectionNote = selectionNote
        };
        candidate.TotalLength = radialLength + curveMetrics.Length + inlineLength;

        if (!ValidateInlineJunctionKinematics(candidate, basePos, out rejectionReason))
            return false;

        candidate.Score = ScoreInlineJunctionCandidate(candidate);
        plan = candidate;
        return true;
    }

    private float FindOptimizedRadialExtensionParameter(
        float homeJ2,
        float homeJ3,
        float homeJ4,
        Vector2 radialDirection,
        float targetRadius,
        Vector2 basePos)
    {
        // Legacy保留0.05rad原搜索；优化模式只在该结果附近做局部细化，降低候选端点误差。
        float coarse = FindRadialExtensionParameter(
            homeJ2,
            homeJ3,
            homeJ4,
            radialDirection,
            targetRadius,
            basePos);
        const float refinementStep = 0.002f;
        const int refinementRadius = 30;
        float best = coarse;
        float bestError = float.PositiveInfinity;
        for (int i = -refinementRadius; i <= refinementRadius; i++)
        {
            float parameter = Mathf.Max(0f, coarse + i * refinementStep);
            Vector2 pickup = ComputeEndEffectorPosition(
                homeJ2 + parameter,
                homeJ3 - 2f * parameter,
                homeJ4 + parameter,
                basePos);
            float radius = (pickup - basePos).Dot(radialDirection);
            float error = Mathf.Abs(radius - targetRadius);
            if (error >= bestError)
                continue;
            bestError = error;
            best = parameter;
        }

        return best;
    }

    private bool TryIntersectPlanningLines(
        Vector2 basePos,
        Vector2 radialDirection,
        Vector2 target,
        Vector2 motionDirection,
        out Vector2 intersection,
        out float radialDistance,
        out float stationOutsideDistance,
        out string failureReason)
    {
        Vector2 stationOutsideDirection = -motionDirection;
        float denominator = Cross(radialDirection, stationOutsideDirection);
        float minimumStableCross = Mathf.Sin(Mathf.DegToRad(2f));
        if (Mathf.Abs(denominator) < minimumStableCross)
        {
            intersection = default;
            radialDistance = 0f;
            stationOutsideDistance = 0f;
            failureReason = "planning lines near parallel";
            return false;
        }

        Vector2 delta = target - basePos;
        radialDistance = Cross(delta, stationOutsideDirection) / denominator;
        stationOutsideDistance = Cross(delta, radialDirection) / denominator;
        intersection = basePos + radialDirection * radialDistance;

        if (radialDistance <= HomeRadius)
        {
            failureReason = "intersection behind radial home";
            return false;
        }

        if (stationOutsideDistance <= 0f)
        {
            failureReason = "intersection inside station";
            return false;
        }
        if (stationOutsideDistance > _inlineStroke + 0.5f)
        {
            failureReason = "intersection exceeds requested inline corridor";
            return false;
        }

        float maximumPlanningRadius = MaxEndReach() + CurrentTransitionTrimDistance();
        if (radialDistance > maximumPlanningRadius)
        {
            failureReason = "intersection outside planning workspace";
            return false;
        }

        failureReason = string.Empty;
        return true;
    }

    private bool ValidateTransitionMonotonicity(
        Vector2 p0,
        Vector2 p1,
        Vector2 p2,
        Vector2 p3,
        Vector2 p4,
        Vector2 p5,
        out string failureReason)
    {
        const int steps = 64;
        float finalAxisCoordinate = p5.Dot(_motionDir);
        float targetAxisCoordinate = _targetGlobal.Dot(_motionDir);
        float minimumInlineLength = MinInlineStraightDistance();
        float previousAxisCoordinate = p0.Dot(_motionDir);

        for (int i = 1; i <= steps; i++)
        {
            float t = i / (float)steps;
            Vector2 derivative = QuinticBezierDerivative(p0, p1, p2, p3, p4, p5, t);
            float speed = derivative.Length();
            if (speed <= 0.01f || derivative.Dot(_motionDir) < -speed * 0.01f)
            {
                failureReason = "transition reverses away from station";
                return false;
            }

            Vector2 point = QuinticBezier(p0, p1, p2, p3, p4, p5, t);
            float axisCoordinate = point.Dot(_motionDir);
            if (axisCoordinate + 0.05f < previousAxisCoordinate ||
                axisCoordinate > finalAxisCoordinate + 0.5f ||
                targetAxisCoordinate - axisCoordinate < minimumInlineLength - 0.5f)
            {
                failureReason = "transition enters station before inline";
                return false;
            }

            previousAxisCoordinate = axisCoordinate;
        }

        failureReason = string.Empty;
        return true;
    }

    private float ScoreInlineJunctionCandidate(InlineJunctionPlan plan)
    {
        float lengthScale = Mathf.Max(_axisDistance, 1f);
        float transitionScale = Mathf.Max(plan.TransitionLength, 1f);
        float angleScale = Mathf.Max(Mathf.DegToRad(PlannerAngleSearchRangeDeg), 0.01f);
        float jointStepLimit = Mathf.Max(Mathf.DegToRad(PlannerMaximumJointStepDeg), 0.01f);
        float inlineExcess = Mathf.Max(0f, plan.InlineLength - MinInlineStraightDistance());

        return
            PlannerTotalLengthWeight * (plan.TotalLength / lengthScale) +
            PlannerTransitionLengthWeight * (plan.TransitionLength / lengthScale) +
            PlannerCurvatureWeight * (plan.MaximumCurvature * transitionScale) +
            PlannerCurvatureVariationWeight * (plan.CurvatureVariation * transitionScale) +
            PlannerAngleDeviationWeight * (plan.RadialAngleDeviation / angleScale) +
            PlannerJointTravelWeight * (plan.JointTravel / Mathf.Tau) +
            PlannerJointStepWeight * (plan.MaximumJointStep / jointStepLimit) +
            PlannerReachMarginWeight / Mathf.Max(plan.MinimumIkReachMargin, 0.25f) +
            PlannerInlineExcessWeight * (inlineExcess / Mathf.Max(_inlineStroke, 1f)) +
            plan.InflectionCount * 2f;
    }

    private static void ConsiderInlinePlannerCandidate(
        InlineJunctionPlan candidate,
        ref InlineJunctionPlan best,
        ref InlineJunctionPlan runnerUp)
    {
        if (best == null || candidate.Score < best.Score)
        {
            runnerUp = best;
            best = candidate;
            return;
        }

        if (runnerUp == null || candidate.Score < runnerUp.Score)
            runnerUp = candidate;
    }

    private static List<float> BuildPlannerAngleCandidates(
        float centerAngle,
        float range,
        float step,
        float requiredAngle)
    {
        List<float> angles = new();
        step = Mathf.Max(step, Mathf.DegToRad(0.25f));
        int count = Mathf.CeilToInt(range / step);
        for (int i = -count; i <= count; i++)
            AddUniquePlannerAngle(angles, centerAngle + i * step);
        AddUniquePlannerAngle(angles, centerAngle);
        AddUniquePlannerAngle(angles, requiredAngle);
        return angles;
    }

    private static void AddUniquePlannerAngle(List<float> angles, float angle)
    {
        foreach (float existing in angles)
        {
            if (Mathf.Abs(AngleDelta(existing, angle)) < 0.0001f)
                return;
        }

        angles.Add(angle);
    }

    private static List<float> BuildPlannerTrimCandidates(float minimum, float maximum, float step)
    {
        List<float> trims = new();
        maximum = Mathf.Max(minimum, maximum);
        for (float value = minimum; value <= maximum + 0.01f; value += step)
            trims.Add(Mathf.Min(value, maximum));
        if (trims.Count == 0 || Mathf.Abs(trims[^1] - maximum) > 0.01f)
            trims.Add(maximum);
        return trims;
    }

    private static List<float> BuildLocalPlannerTrimCandidates(
        float minimum,
        float maximum,
        float center,
        float step)
    {
        List<float> trims = new();
        AddUniquePlannerTrim(trims, Mathf.Clamp(center - step, minimum, maximum));
        AddUniquePlannerTrim(trims, Mathf.Clamp(center, minimum, maximum));
        AddUniquePlannerTrim(trims, Mathf.Clamp(center + step, minimum, maximum));
        return trims;
    }

    private static void AddUniquePlannerTrim(List<float> trims, float value)
    {
        foreach (float existing in trims)
        {
            if (Mathf.Abs(existing - value) < 0.01f)
                return;
        }

        trims.Add(value);
    }

    private static void IncrementPlannerRejection(Dictionary<string, int> counts, string reason)
    {
        reason = string.IsNullOrWhiteSpace(reason) ? "unspecified" : reason;
        counts.TryGetValue(reason, out int count);
        counts[reason] = count + 1;
    }

    private static string SummarizePlannerRejections(Dictionary<string, int> counts)
    {
        if (counts.Count == 0)
            return "no candidate angles reached geometric evaluation";

        List<KeyValuePair<string, int>> ordered = new(counts);
        ordered.Sort((a, b) => b.Value.CompareTo(a.Value));
        int itemCount = Mathf.Min(8, ordered.Count);
        string summary = string.Empty;
        for (int i = 0; i < itemCount; i++)
        {
            if (i > 0)
                summary += ", ";
            summary += $"{ordered[i].Key}={ordered[i].Value}";
        }

        return summary;
    }

    private int PreferredBendSignForStation()
    {
        float sideOfApproach = Cross(_motionDir, SafeNormalize(_targetOffset, _motionDir));
        if (Mathf.Abs(sideOfApproach) > 0.001f)
            return sideOfApproach >= 0f ? 1 : -1;
        if (Mathf.Abs(_j3) > 0.001f)
            return _j3 >= 0f ? 1 : -1;
        return _preferredBendSign;
    }

    private bool TrySelectHomeJointPose(
        Vector2 home,
        float toolAngle,
        int fallbackBendSign,
        out JointPose pose,
        out int selectedBendSign,
        out string failureReason)
    {
        pose = default;
        selectedBendSign = fallbackBendSign;
        if (!TryEvaluateUnclampedReachability(
                home,
                toolAngle,
                Mathf.Max(0.5f, PlannerMinimumIkReachMargin),
                out Vector2 toWrist,
                out float bendAbs,
                out _,
                out failureReason))
        {
            failureReason = $"home {failureReason}";
            return false;
        }

        int currentFoldSign = Mathf.Abs(_j3) > 0.05f ? (_j3 >= 0f ? 1 : -1) : 0;
        JointPose positive = ComputeWrappedIkPose(bendAbs, toWrist, toolAngle);
        JointPose negative = ComputeWrappedIkPose(-bendAbs, toWrist, toolAngle);
        float positiveScore = ScoreHomeJointPose(positive, 1, currentFoldSign, fallbackBendSign);
        float negativeScore = ScoreHomeJointPose(negative, -1, currentFoldSign, fallbackBendSign);
        if (positiveScore <= negativeScore)
        {
            pose = positive;
            selectedBendSign = 1;
        }
        else
        {
            pose = negative;
            selectedBendSign = -1;
        }

        failureReason = string.Empty;
        return true;
    }

    private float ScoreHomeJointPose(
        JointPose pose,
        int sign,
        int currentFoldSign,
        int fallbackBendSign)
    {
        float score =
            Mathf.Abs(AngleDelta(_j2, pose.J2)) +
            Mathf.Abs(AngleDelta(_j3, pose.J3)) +
            Mathf.Abs(AngleDelta(_j4, pose.J4));
        if (currentFoldSign != 0 && sign != currentFoldSign)
            score += 1000f;
        else if (currentFoldSign == 0 && sign != fallbackBendSign)
            score += 25f;
        return score;
    }

    private JointPose ComputeWrappedIkPose(float bend, Vector2 toWrist, float toolAngle)
    {
        ComputeIkCandidate(bend, toWrist, toolAngle, out float j2, out float j3, out float j4);
        return new JointPose(j2, j3, j4);
    }

    private bool TryEvaluateUnclampedReachability(
        Vector2 pickupPosition,
        float toolAngle,
        float requiredMargin,
        out Vector2 toWrist,
        out float bendAbs,
        out float reachMargin,
        out string failureReason)
    {
        Vector2 wrist = pickupPosition - Rotate(ToolLocalOffset(), toolAngle);
        toWrist = wrist - Joint2.GlobalPosition;
        float distance = toWrist.Length();
        float minimumReach = Mathf.Abs(Link1Length - Link2Length);
        float maximumReach = Link1Length + Link2Length;
        reachMargin = Mathf.Min(distance - minimumReach, maximumReach - distance);

        const float numericalTolerance = 0.001f;
        if (distance < minimumReach - numericalTolerance || distance > maximumReach + numericalTolerance)
        {
            bendAbs = 0f;
            failureReason =
                $"unclamped wrist unreachable (distance={distance:F2}, ring={minimumReach:F2}..{maximumReach:F2})";
            return false;
        }

        if (reachMargin < requiredMargin)
        {
            bendAbs = 0f;
            failureReason =
                $"IK reach margin {reachMargin:F2}px below {requiredMargin:F2}px";
            return false;
        }

        float cosine = (distance * distance - Link1Length * Link1Length - Link2Length * Link2Length) /
                       (2f * Link1Length * Link2Length);
        if (cosine < -1f - numericalTolerance || cosine > 1f + numericalTolerance)
        {
            bendAbs = 0f;
            failureReason = "unclamped cosine outside IK domain";
            return false;
        }

        bendAbs = Mathf.Acos(Mathf.Clamp(cosine, -1f, 1f));
        failureReason = string.Empty;
        return true;
    }

    private bool TrySolveContinuousIkWithoutMutation(
        Vector2 pickupPosition,
        float toolAngle,
        JointPose previous,
        int preferredBendSign,
        out JointPose pose,
        out float reachMargin,
        out string failureReason)
    {
        pose = default;
        if (!TryEvaluateUnclampedReachability(
                pickupPosition,
                toolAngle,
                Mathf.Max(0.5f, PlannerMinimumIkReachMargin),
                out Vector2 toWrist,
                out float bendAbs,
                out reachMargin,
                out failureReason))
        {
            return false;
        }

        float bestScore = float.PositiveInfinity;
        float twoPi = Mathf.Tau;
        for (int sign = -1; sign <= 1; sign += 2)
        {
            for (int turn = -2; turn <= 2; turn++)
            {
                float bend = sign * bendAbs + turn * twoPi;
                ComputeIkCandidateRaw(
                    bend,
                    toWrist,
                    toolAngle,
                    out float j2,
                    out float j3,
                    out float j4);
                j2 = UnwrapNear(previous.J2, j2);
                j3 = UnwrapNear(previous.J3, j3);
                j4 = UnwrapNear(previous.J4, toolAngle - j2 - j3);
                float score =
                    Mathf.Abs(j2 - previous.J2) +
                    Mathf.Abs(j3 - previous.J3) +
                    Mathf.Abs(j4 - previous.J4);
                if (PhysicalBendSign(bend) != preferredBendSign)
                    score += 0.01f;
                if (score >= bestScore)
                    continue;

                bestScore = score;
                pose = new JointPose(j2, j3, j4);
            }
        }

        if (bestScore == float.PositiveInfinity)
        {
            failureReason = "no continuous IK candidate";
            return false;
        }

        failureReason = string.Empty;
        return true;
    }

    private bool ValidateInlineJunctionKinematics(
        InlineJunctionPlan plan,
        Vector2 basePos,
        out string failureReason)
    {
        const int radialSteps = 64;
        const int transitionSteps = 96;
        const int inlineSteps = 64;
        float maximumJointStep = 0f;
        float jointTravel = 0f;
        float minimumIkReachMargin = float.PositiveInfinity;
        float maximumAllowedStep = Mathf.DegToRad(
            Mathf.Clamp(PlannerMaximumJointStepDeg, 1f, 30f));
        JointPose previous = plan.HomeJoints;

        // 演示模式明确保留解析 1:-2:1 径向联动：它会定向穿越完整 2R 雅可比的折叠降秩点，
        // 但沿该耦合方向的速度增益保持有限。这里不调用会换支或钳制的通用 IK，只审计 FK
        // 和关节连续性。该选择保证动画连续，不代表真实设备已满足关节限速或奇异安全要求。
        for (int i = 1; i <= radialSteps; i++)
        {
            float t = i / (float)radialSteps;
            JointPose current = LerpJointPose(plan.HomeJoints, plan.RadialEndJoints, t);
            float toolAngle = current.J2 + current.J3 + current.J4;
            Vector2 pickup = ComputeEndEffectorPosition(current.J2, current.J3, current.J4, basePos);
            if (!TryEvaluateUnclampedReachability(
                    pickup,
                    toolAngle,
                    0f,
                    out _,
                    out _,
                    out _,
                    out failureReason))
            {
                failureReason = $"radial FK audit: {failureReason}";
                return false;
            }

            AccumulateJointMetrics(previous, current, ref maximumJointStep, ref jointTravel);
            previous = current;
        }

        int transitionBendSign = PhysicalBendSign(plan.RadialEndJoints.J3);
        for (int i = 1; i <= transitionSteps; i++)
        {
            float t = i / (float)transitionSteps;
            Vector2 pickup = QuinticBezier(
                plan.RadialEnd,
                plan.Control1,
                plan.Control2,
                plan.Control3,
                plan.Control4,
                plan.InlineStart,
                t);
            float toolAngle;
            if (plan.UsesPathTangent)
            {
                Vector2 derivative = QuinticBezierDerivative(
                    plan.RadialEnd,
                    plan.Control1,
                    plan.Control2,
                    plan.Control3,
                    plan.Control4,
                    plan.InlineStart,
                    t);
                toolAngle = derivative.Angle();
            }
            else
            {
                toolAngle = Mathf.LerpAngle(
                    plan.HomeToolAngle,
                    plan.InlineAngle,
                    QuinticSmoothStep(t));
            }

            if (!TrySolveContinuousIkWithoutMutation(
                    pickup,
                    toolAngle,
                    previous,
                    plan.BendSign,
                    out JointPose current,
                    out float reachMargin,
                    out failureReason))
            {
                failureReason = $"transition {failureReason}";
                return false;
            }

            if (PhysicalBendSign(current.J3) != transitionBendSign)
            {
                failureReason = "transition IK branch change";
                return false;
            }

            minimumIkReachMargin = Mathf.Min(minimumIkReachMargin, reachMargin);
            AccumulateJointMetrics(previous, current, ref maximumJointStep, ref jointTravel);
            previous = current;
        }

        for (int i = 1; i <= inlineSteps; i++)
        {
            float t = i / (float)inlineSteps;
            Vector2 pickup = plan.InlineStart.Lerp(_targetGlobal, t);
            if (!TrySolveContinuousIkWithoutMutation(
                    pickup,
                    plan.InlineAngle,
                    previous,
                    plan.BendSign,
                    out JointPose current,
                    out float reachMargin,
                    out failureReason))
            {
                failureReason = $"inline {failureReason}";
                return false;
            }

            if (PhysicalBendSign(current.J3) != transitionBendSign)
            {
                failureReason = "inline IK branch change";
                return false;
            }

            minimumIkReachMargin = Mathf.Min(minimumIkReachMargin, reachMargin);
            AccumulateJointMetrics(previous, current, ref maximumJointStep, ref jointTravel);
            previous = current;
        }

        if (maximumJointStep > maximumAllowedStep)
        {
            failureReason =
                $"joint sample step {ToDegrees(maximumJointStep):F2}deg exceeds " +
                $"{ToDegrees(maximumAllowedStep):F2}deg";
            return false;
        }

        plan.MinimumIkReachMargin = minimumIkReachMargin;
        plan.MaximumJointStep = maximumJointStep;
        plan.JointTravel = jointTravel;
        failureReason = string.Empty;
        return true;
    }

    private float EstimateRadialJointPathLength(
        JointPose start,
        JointPose end,
        Vector2 basePos)
    {
        const int steps = 96;
        float length = 0f;
        Vector2 previous = ComputeEndEffectorPosition(start.J2, start.J3, start.J4, basePos);
        for (int i = 1; i <= steps; i++)
        {
            JointPose pose = LerpJointPose(start, end, i / (float)steps);
            Vector2 current = ComputeEndEffectorPosition(pose.J2, pose.J3, pose.J4, basePos);
            length += previous.DistanceTo(current);
            previous = current;
        }

        return length;
    }

    private static JointPose LerpJointPose(JointPose a, JointPose b, float t)
    {
        return new JointPose(
            Mathf.Lerp(a.J2, b.J2, t),
            Mathf.Lerp(a.J3, b.J3, t),
            Mathf.Lerp(a.J4, b.J4, t));
    }

    private static void AccumulateJointMetrics(
        JointPose previous,
        JointPose current,
        ref float maximumStep,
        ref float jointTravel)
    {
        float d2 = Mathf.Abs(current.J2 - previous.J2);
        float d3 = Mathf.Abs(current.J3 - previous.J3);
        float d4 = Mathf.Abs(current.J4 - previous.J4);
        maximumStep = Mathf.Max(maximumStep, Mathf.Max(d2, Mathf.Max(d3, d4)));
        jointTravel += d2 + d3 + d4;
    }

    private void PrintSelectedPlannerDiagnostics(
        InlineJunctionPlan selected,
        InlineJunctionPlan runnerUp)
    {
        GD.Print(
            $"[InlinePlanner] mode={InlinePlanner}, side={SideName(_stationSide)}, " +
            $"axis={_axisDistance:F1}, offset={_lateralOffset:F1}, inline={_inlineStroke:F1}, " +
            $"orientation={OptimizedTransitionOrientation}, note={selected.SelectionNote}");
        GD.Print(
            $"[InlinePlannerCandidate] selected score={selected.Score:F5}, " +
            $"radialAngle={ToDegrees(selected.RadialDirection.Angle()):F2}deg, " +
            $"trim=({selected.RadialTrim:F1},{selected.InlineTrim:F1}), " +
            $"intersection={FormatVector(selected.Intersection)}, A={FormatVector(selected.RadialEnd)}, " +
            $"B={FormatVector(selected.InlineStart)}, total={selected.TotalLength:F2}px, " +
            $"transition={selected.TransitionLength:F2}px, inline={selected.InlineLength:F2}px, " +
            $"maxCurvature={selected.MaximumCurvature:F6}, " +
            $"curvatureVariation={selected.CurvatureVariation:F6}, " +
            $"inflections={selected.InflectionCount}, minIkMargin={selected.MinimumIkReachMargin:F2}px, " +
            $"maxJointStep={ToDegrees(selected.MaximumJointStep):F3}deg, " +
            $"jointTravel={ToDegrees(selected.JointTravel):F2}deg");
        if (runnerUp != null)
        {
            GD.Print(
                $"[InlinePlannerCandidate] runner-up score={runnerUp.Score:F5}, " +
                $"radialAngle={ToDegrees(runnerUp.RadialDirection.Angle()):F2}deg, " +
                $"trim=({runnerUp.RadialTrim:F1},{runnerUp.InlineTrim:F1}), " +
                $"transition={runnerUp.TransitionLength:F2}px, inflections={runnerUp.InflectionCount}");
        }
        GD.Print(
            $"[InlinePlanner] weights total={PlannerTotalLengthWeight:F2}, " +
            $"transition={PlannerTransitionLengthWeight:F2}, curvature={PlannerCurvatureWeight:F2}, " +
            $"curvatureVariation={PlannerCurvatureVariationWeight:F2}, " +
            $"angle={PlannerAngleDeviationWeight:F2}, jointTravel={PlannerJointTravelWeight:F2}, " +
            $"jointStep={PlannerJointStepWeight:F2}, reach={PlannerReachMarginWeight:F2}, " +
            $"inlineExcess={PlannerInlineExcessWeight:F2}");
    }

    private void BuildG2BezierControls(
        Vector2 a,
        Vector2 b,
        Vector2 tangentA,
        Vector2 tangentB,
        out Vector2 control1,
        out Vector2 control2,
        out Vector2 control3,
        out Vector2 control4)
    {
        if (!TryBuildG2BezierControls(
                a,
                b,
                tangentA,
                tangentB,
                18,
                1,
                out control1,
                out control2,
                out control3,
                out control4,
                out _))
        {
            GD.PushWarning(
                "[BezierPlannerWarning] no regular G2 quintic transition candidate was found; " +
                "using the deterministic G2 fallback. " +
                $"station={SideName(_stationSide)}, target={FormatVector(_targetGlobal)}, " +
                $"radialEnd={FormatVector(_radialEndGlobal)}, inlineStart={FormatVector(_inlineStartGlobal)}"
            );
        }
    }

    private bool TryBuildG2BezierControls(
        Vector2 a,
        Vector2 b,
        Vector2 tangentA,
        Vector2 tangentB,
        int handleGridDivisions,
        int maximumInflectionCount,
        out Vector2 control1,
        out Vector2 control2,
        out Vector2 control3,
        out Vector2 control4,
        out G2TransitionMetrics metrics)
    {
        Vector2 chordVector = b - a;
        float chord = chordVector.Length();
        tangentA = SafeNormalize(tangentA, chordVector);
        tangentB = SafeNormalize(tangentB, chordVector);
        float preferredHandle = Mathf.Clamp(
            chord * CurrentBezierHandleRatio(),
            chord * 0.12f,
            chord * 0.60f);
        control1 = a + tangentA * preferredHandle;
        control2 = a + tangentA * (preferredHandle * 2f);
        control4 = b - tangentB * preferredHandle;
        control3 = b - tangentB * (preferredHandle * 2f);
        metrics = default;

        if (chord <= 0.001f)
        {
            control1 = a;
            control2 = a;
            control3 = b;
            control4 = b;
            return false;
        }

        float minHandle = Mathf.Max(6f, chord * 0.08f);
        float maxHandle = chord * 0.75f;
        float bestScore = float.PositiveInfinity;
        G2TransitionMetrics bestMetrics = default;

        handleGridDivisions = Mathf.Clamp(handleGridDivisions, 4, 24);
        for (int startIndex = 0; startIndex <= handleGridDivisions; startIndex++)
        {
            float startHandle = Mathf.Lerp(
                minHandle,
                maxHandle,
                startIndex / (float)handleGridDivisions);
            for (int endIndex = 0; endIndex <= handleGridDivisions; endIndex++)
            {
                float endHandle = Mathf.Lerp(
                    minHandle,
                    maxHandle,
                    endIndex / (float)handleGridDivisions);
                Vector2 candidate1 = a + tangentA * startHandle;
                Vector2 candidate2 = a + tangentA * (startHandle * 2f);
                Vector2 candidate4 = b - tangentB * endHandle;
                Vector2 candidate3 = b - tangentB * (endHandle * 2f);

                if (!TryScoreG2Transition(
                        a,
                        candidate1,
                        candidate2,
                        candidate3,
                        candidate4,
                        b,
                        chordVector / chord,
                        chord,
                        maximumInflectionCount,
                        out G2TransitionMetrics candidateMetrics))
                {
                    continue;
                }

                float handlePenalty =
                    (Mathf.Abs(startHandle - preferredHandle) +
                     Mathf.Abs(endHandle - preferredHandle)) /
                    Mathf.Max(chord, 0.001f) * 0.08f;
                float score = candidateMetrics.Score + handlePenalty;
                if (score >= bestScore)
                    continue;

                bestScore = score;
                bestMetrics = new G2TransitionMetrics(
                    score,
                    candidateMetrics.Length,
                    candidateMetrics.MaximumCurvature,
                    candidateMetrics.CurvatureVariation,
                    candidateMetrics.InflectionCount);
                control1 = candidate1;
                control2 = candidate2;
                control3 = candidate3;
                control4 = candidate4;
            }
        }

        if (bestScore == float.PositiveInfinity)
            return false;

        metrics = bestMetrics;
        return true;
    }

    private static bool TryScoreG2Transition(
        Vector2 p0,
        Vector2 p1,
        Vector2 p2,
        Vector2 p3,
        Vector2 p4,
        Vector2 p5,
        Vector2 chordDirection,
        float chord,
        int maximumInflectionCount,
        out G2TransitionMetrics metrics)
    {
        const int steps = 64;
        const float speedEpsilon = 0.01f;
        Vector2[] points = new Vector2[steps + 1];
        points[0] = p0;
        float length = 0f;
        float maximumCurvature = 0f;
        float curvatureVariation = 0f;
        float previousCurvature = 0f;
        int previousSign = 0;
        int inflectionCount = 0;

        for (int i = 1; i <= steps; i++)
        {
            float t = i / (float)steps;
            Vector2 derivative = QuinticBezierDerivative(p0, p1, p2, p3, p4, p5, t);
            float speed = derivative.Length();
            if (speed <= speedEpsilon || derivative.Dot(chordDirection) < -speed * 0.05f)
            {
                metrics = default;
                return false;
            }

            Vector2 secondDerivative = QuinticBezierSecondDerivative(p0, p1, p2, p3, p4, p5, t);
            float curvature = Cross(derivative, secondDerivative) / (speed * speed * speed);
            maximumCurvature = Mathf.Max(maximumCurvature, Mathf.Abs(curvature));
            if (i > 1)
                curvatureVariation += Mathf.Abs(curvature - previousCurvature);
            previousCurvature = curvature;

            if (Mathf.Abs(curvature) > 0.00001f)
            {
                int sign = Math.Sign(curvature);
                if (previousSign != 0 && sign != previousSign)
                    inflectionCount++;
                previousSign = sign;
            }

            if (inflectionCount > maximumInflectionCount)
            {
                metrics = default;
                return false;
            }

            points[i] = QuinticBezier(p0, p1, p2, p3, p4, p5, t);
            length += points[i - 1].DistanceTo(points[i]);
        }

        if (PolylineSelfIntersects(points))
        {
            metrics = default;
            return false;
        }

        float score =
            maximumCurvature * chord * 4f +
            curvatureVariation * chord * 2f +
            Mathf.Abs(length - chord) / Mathf.Max(chord, 0.001f) * 0.4f +
            inflectionCount * 0.05f;
        metrics = new G2TransitionMetrics(
            score,
            length,
            maximumCurvature,
            curvatureVariation,
            inflectionCount);
        return true;
    }

    private static bool PolylineSelfIntersects(Vector2[] points)
    {
        for (int i = 0; i < points.Length - 1; i++)
        {
            for (int j = i + 2; j < points.Length - 1; j++)
            {
                if (SegmentsIntersectStrict(points[i], points[i + 1], points[j], points[j + 1]))
                    return true;
            }
        }

        return false;
    }

    private static bool SegmentsIntersectStrict(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
    {
        float abC = Cross(b - a, c - a);
        float abD = Cross(b - a, d - a);
        float cdA = Cross(d - c, a - c);
        float cdB = Cross(d - c, b - c);
        const float epsilon = 0.0001f;
        return abC * abD < -epsilon && cdA * cdB < -epsilon;
    }

    private void RebuildPathLengthCache()
    {
        _segmentLengths.Clear();
        _segmentArcLengthTables.Clear();
        _totalPathLength = 0f;

        foreach (PathSegment segment in _segments)
        {
            int steps = segment.CurveKind == SegmentCurveKind.QuinticBezier
                ? 128
                : segment.HasJointPose ? 96 : 1;
            float[] cumulativeLengths = new float[steps + 1];
            Vector2 previous = SegmentPosition(segment, 0f);

            for (int i = 1; i <= steps; i++)
            {
                Vector2 current = SegmentPosition(segment, i / (float)steps);
                cumulativeLengths[i] = cumulativeLengths[i - 1] + previous.DistanceTo(current);
                previous = current;
            }

            float length = Mathf.Max(cumulativeLengths[^1], 0.001f);
            _segmentArcLengthTables.Add(cumulativeLengths);
            _segmentLengths.Add(length);
            _totalPathLength += length;
        }

        _totalPathLength = Mathf.Max(_totalPathLength, 0.001f);
    }

    private float SegmentParameterAtDistance(int segmentIndex, float distance)
    {
        float[] table = _segmentArcLengthTables[segmentIndex];
        float segmentLength = Mathf.Max(_segmentLengths[segmentIndex], 0.001f);
        distance = Mathf.Clamp(distance, 0f, segmentLength);

        int low = 0;
        int high = table.Length - 1;
        while (low + 1 < high)
        {
            int middle = (low + high) / 2;
            if (table[middle] <= distance)
                low = middle;
            else
                high = middle;
        }

        float intervalLength = table[high] - table[low];
        float fraction = intervalLength <= 0.000001f
            ? 0f
            : (distance - table[low]) / intervalLength;
        return (low + fraction) / (table.Length - 1f);
    }

    private void UpdateBendPreference()
    {
        // 根据“工位进出方向”和“基座到目标方向”的叉积，选择更自然的机械臂折叠侧。
        // 这一步的目标是减少跨越路径时的IK换解，而不是改变末端轨迹。
        float sideOfApproach = Cross(_motionDir, SafeNormalize(_targetOffset, _motionDir));
        if (Mathf.Abs(sideOfApproach) > 0.001f)
        {
            _preferredBendSign = sideOfApproach >= 0f ? 1 : -1;
            return;
        }

        // 对心工位叉积接近0时，沿用当前关节3的符号，保持连续。
        if (Mathf.Abs(_j3) > 0.001f)
            _preferredBendSign = _j3 >= 0f ? 1 : -1;
    }

    private void SelectBendPreferenceForHome(Vector2 home, Vector2 toolDir)
    {
        int fallbackSign = _preferredBendSign;
        int currentFoldSign = Mathf.Abs(_j3) > 0.05f ? (_j3 >= 0f ? 1 : -1) : 0;
        float toolAngle = toolDir.Angle();
        Vector2 basePos = Joint2.GlobalPosition;
        Vector2 wrist = home - Rotate(ToolLocalOffset(), toolAngle);
        Vector2 toWrist = wrist - basePos;
        float dist = toWrist.Length();
        float maxReach = Link1Length + Link2Length - 0.5f;
        float minReach = Mathf.Abs(Link1Length - Link2Length) + 0.5f;

        if (dist > maxReach)
        {
            toWrist = toWrist.Normalized() * maxReach;
            dist = maxReach;
        }
        else if (dist < minReach)
        {
            toWrist = SafeNormalize(toWrist, toolDir) * minReach;
            dist = minReach;
        }

        float cosBend = (dist * dist - Link1Length * Link1Length - Link2Length * Link2Length) /
                        (2f * Link1Length * Link2Length);
        float bendAbs = Mathf.Acos(Mathf.Clamp(cosBend, -1f, 1f));

        float positiveScore = HomeBendScore(1, bendAbs, toWrist, toolAngle, currentFoldSign, fallbackSign);
        float negativeScore = HomeBendScore(-1, bendAbs, toWrist, toolAngle, currentFoldSign, fallbackSign);
        _preferredBendSign = positiveScore <= negativeScore ? 1 : -1;
    }

    private float HomeBendScore(int sign, float bendAbs, Vector2 toWrist, float toolAngle, int currentFoldSign, int fallbackSign)
    {
        ComputeIkCandidate(bendAbs * sign, toWrist, toolAngle, out float theta1, out float theta2, out float theta3);

        float score =
            Mathf.Abs(AngleDelta(_j2, theta1)) +
            Mathf.Abs(AngleDelta(_j3, theta2)) +
            Mathf.Abs(AngleDelta(_j4, theta3));

        if (currentFoldSign != 0 && sign != currentFoldSign)
            score += 1000f;
        else if (currentFoldSign == 0 && sign != fallbackSign)
            score += 25f;

        return score;
    }

    #endregion

    #region 07 路径采样与执行：按状态机时间采样末端轨迹并写回关节

    private PoseSample SamplePath(float normalizedT)
    {
        if (_segments.Count == 0)
            return new PoseSample(BaseOrigin.GlobalPosition + Vector2.Right * HomeRadius, 0f, SegmentKind.Centered);

        if (_segmentLengths.Count != _segments.Count ||
            _segmentArcLengthTables.Count != _segments.Count)
        {
            RebuildPathLengthCache();
        }

        float elapsed = Mathf.Clamp(normalizedT, 0f, 1f) * _totalDuration;
        float distance = PathDistanceAtElapsed(elapsed);
        for (int i = 0; i < _segments.Count; i++)
        {
            PathSegment segment = _segments[i];
            float segmentLength = Mathf.Max(_segmentLengths[i], 0.001f);
            if (distance <= segmentLength || i == _segments.Count - 1)
            {
                float localT = SegmentParameterAtDistance(i, distance);
                return SampleSegment(segment, localT);
            }

            distance -= segmentLength;
        }

        PathSegment last = _segments[^1];
        return new PoseSample(last.B, last.AngleB, last.Kind);
    }

    private PoseSample SampleSegment(PathSegment segment, float t)
    {
        Vector2 position = SegmentPosition(segment, t);
        float angle;
        if (_transitionUsesPathTangent &&
            segment.Kind == SegmentKind.Transition &&
            segment.CurveKind == SegmentCurveKind.QuinticBezier)
        {
            // 优化模式下片叉朝向取曲线一阶导数方向，入口/出口分别精确对齐径向和直排切线。
            Vector2 derivative = QuinticBezierDerivative(
                segment.A,
                segment.Control1,
                segment.Control2,
                segment.Control3,
                segment.Control4,
                segment.B,
                t);
            angle = derivative.LengthSquared() > 0.000001f
                ? derivative.Angle()
                : Mathf.LerpAngle(segment.AngleA, segment.AngleB, QuinticSmoothStep(t));
        }
        else
        {
            float angleProgress = segment.Kind == SegmentKind.Transition
                ? QuinticSmoothStep(t)
                : t;
            angle = Mathf.LerpAngle(segment.AngleA, segment.AngleB, angleProgress);
        }

        if (segment.HasJointPose)
        {
            return new PoseSample(
                position,
                angle,
                segment.Kind,
                Mathf.Lerp(segment.J2A, segment.J2B, t),
                Mathf.Lerp(segment.J3A, segment.J3B, t),
                Mathf.Lerp(segment.J4A, segment.J4B, t)
            );
        }

        return new PoseSample(position, angle, segment.Kind);
    }

    private float PathDistanceAtElapsed(float elapsed)
    {
        return _motionProfile.DistanceAtElapsed(elapsed);
    }

    private void ApplyHomePose()
    {
        if (_segments.Count == 0)
            return;

        // Home位是每轮动画的共同锚点，应用时强制使用首选IK分支，避免从旧姿态跳到另一组解。
        ApplyPose(SamplePath(0f), true);
    }

    private void ApplyPose(PoseSample pose, bool resetIkBranch = false)
    {
        if (pose.HasJointPose)
        {
            _j2 = pose.J2;
            _j3 = pose.J3;
            _j4 = pose.J4;
            Joint2.Rotation = _j2;
            Joint3.Rotation = _j3;
            Joint4.Rotation = _j4;
            RefreshUi(pose.Kind);
            return;
        }

        // 这里的pose.Position是“取片点/晶圆中心”目标，不是Joint4或EndEffector根节点目标。
        Vector2 dir = AngleToVector(pose.Angle);
        SolveIk(pose.Position, dir, resetIkBranch, out _j2, out _j3, out _j4);

        Joint2.Rotation = _j2;
        Joint3.Rotation = _j3;
        Joint4.Rotation = _j4;
        RefreshUi(pose.Kind);
    }

    #endregion

    #region 09 运动学求解：连续 IK、多解选择、折叠方向保持和候选解评分

    private void SolveIk(Vector2 targetGlobal, Vector2 toolDir, bool resetIkBranch, out float theta1, out float theta2, out float theta3)
    {
        Vector2 basePos = Joint2.GlobalPosition;
        float toolAngle = toolDir.Angle();
        // 先把“取片点目标”反推成Joint4腕点目标：target = wrist + Rotate(toolOffset, toolAngle)。
        // ToolLocalOffset包含Joint4到EndEffector根节点和EndEffector到承片点两段局部偏移。
        Vector2 wrist = targetGlobal - Rotate(ToolLocalOffset(), toolAngle);
        Vector2 toWrist = wrist - basePos;
        float dist = toWrist.Length();
        float maxReach = Link1Length + Link2Length - 0.5f;
        float minReach = Mathf.Abs(Link1Length - Link2Length) + 0.5f;

        // 腕点超出二连杆可达环时投影到可达边界，避免Acos参数越界。
        if (dist > maxReach)
        {
            toWrist = toWrist.Normalized() * maxReach;
            dist = maxReach;
        }
        else if (dist < minReach)
        {
            toWrist = SafeNormalize(toWrist, toolDir) * minReach;
            dist = minReach;
        }

        // 余弦定理解二连杆夹角。bendAbs对应两个候选弯折解的绝对值。
        float cosBend = (dist * dist - Link1Length * Link1Length - Link2Length * Link2Length) /
                        (2f * Link1Length * Link2Length);
        cosBend = Mathf.Clamp(cosBend, -1f, 1f);
        float bendAbs = Mathf.Acos(cosBend);

        if (resetIkBranch)
        {
            // Home姿态需要可重复，仍然按首选折叠侧取主值域解。
            ComputeIkCandidate(bendAbs * _preferredBendSign, toWrist, toolAngle, out theta1, out theta2, out theta3);
            return;
        }

        // 连续运动时不能只取主值域IK。径向段可能已经把Joint3展开到+-PI之外，
        // 因此过渡/直排段必须在多圈等价解中选择离上一帧最近的一组关节角。
        SolveContinuousIk(bendAbs, toWrist, toolAngle, out theta1, out theta2, out theta3);
    }

    private void SolveContinuousIk(float bendAbs, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3)
    {
        float bestScore = float.PositiveInfinity;
        float bestTheta1 = _j2;
        float bestTheta2 = _j3;
        float bestTheta3 = _j4;
        float twoPi = Mathf.Pi * 2f;

        for (int sign = -1; sign <= 1; sign += 2)
        {
            for (int turn = -2; turn <= 2; turn++)
            {
                float bend = sign * bendAbs + turn * twoPi;
                EvaluateContinuousIkCandidate(
                    bend,
                    toWrist,
                    toolAngle,
                    ref bestScore,
                    ref bestTheta1,
                    ref bestTheta2,
                    ref bestTheta3
                );
            }
        }

        theta1 = bestTheta1;
        theta2 = bestTheta2;
        theta3 = bestTheta3;
    }

    private void EvaluateContinuousIkCandidate(
        float bend,
        Vector2 toWrist,
        float toolAngle,
        ref float bestScore,
        ref float bestTheta1,
        ref float bestTheta2,
        ref float bestTheta3)
    {
        ComputeIkCandidateRaw(bend, toWrist, toolAngle, out float theta1, out float theta2, out float theta3);

        // 把候选解展开到上一帧附近。这里用原始差值评分，而不是AngleDelta，
        // 否则-204度和+156度会被视为“很近”，但视觉层级会跨到另一组等价解。
        theta1 = UnwrapNear(_j2, theta1);
        theta2 = UnwrapNear(_j3, theta2);
        theta3 = UnwrapNear(_j4, toolAngle - theta1 - theta2);

        // 连续性评分：三个关节角相对上一帧变化越小越好。
        float score =
            Mathf.Abs(theta1 - _j2) +
            Mathf.Abs(theta2 - _j3) +
            Mathf.Abs(theta3 - _j4);

        // 只把首选折叠侧作为极轻微的平局项，真正优先级交给关节连续性。
        if (PhysicalBendSign(bend) != _preferredBendSign)
            score += 0.01f;

        if (score < bestScore)
        {
            bestScore = score;
            bestTheta1 = theta1;
            bestTheta2 = theta2;
            bestTheta3 = theta3;
        }
    }

    private void ComputeIkCandidateRaw(float bend, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3)
    {
        float alpha = toWrist.Angle();
        float beta = Mathf.Atan2(Link2Length * Mathf.Sin(bend), Link1Length + Link2Length * Mathf.Cos(bend));
        theta1 = alpha - beta;
        theta2 = bend;
        theta3 = toolAngle - theta1 - theta2;
    }

    private void ComputeIkCandidate(float bend, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3)
    {
        // 标准平面二连杆逆解：
        // alpha是基座到腕点方向，beta是第一连杆相对腕点方向的夹角修正。
        // 第三关节补齐片叉朝向，使theta1 + theta2 + theta3 = toolAngle。
        float alpha = toWrist.Angle();
        float beta = Mathf.Atan2(Link2Length * Mathf.Sin(bend), Link1Length + Link2Length * Mathf.Cos(bend));
        theta1 = WrapAngle(alpha - beta);
        theta2 = WrapAngle(bend);
        theta3 = WrapAngle(toolAngle - theta1 - theta2);
    }

    #endregion

    #region 10 晶圆跟随、UI 文案与工位图像对齐

    private void RefreshWafer()
    {
        if (Wafer == null)
            return;

        // 晶圆未被夹取时固定在工位目标；被夹取后跟随片叉承片点。
        Wafer.GlobalPosition = _carryingWafer ? PickupGlobalPosition() : _targetGlobal;
        Wafer.Rotation = _carryingWafer && EndEffector != null ? EndEffector.GlobalRotation : 0f;
    }

    private void RefreshUi(SegmentKind? currentKind = null)
    {
        if (StationSideLabel != null)
            StationSideLabel.Text = $"Side: {SideName(_stationSide)}";
        if (AxisDistanceLabel != null)
            AxisDistanceLabel.Text = $"Axis distance: {_axisDistance:F0}";
        if (LateralOffsetLabel != null)
            LateralOffsetLabel.Text = $"Offset from axis: {_lateralOffset:F0}";
        if (InlineStrokeLabel != null)
            InlineStrokeLabel.Text = $"Inline stroke: {_inlineStroke:F0}";
        if (RetractRadiusLabel != null)
            RetractRadiusLabel.Text = $"Retract radius: {HomeRadius:F0}";
        if (MotionSpeedLabel != null)
            MotionSpeedLabel.Text = $"End-effector speed: {CurrentEndEffectorSpeed():F0} px/s";

        if (ModeLabel != null)
            ModeLabel.Text = _isCentered
                ? "Mode: centered station, radial only"
                : "Mode: side station, radial -> align -> inline";

        if (PhaseLabel != null)
        {
            string carry = _carryingWafer ? "wafer on hand" : "wafer at station";
            string phase = _state switch
            {
                RunState.Idle => "Idle",
                RunState.Extend => SegmentName(currentKind ?? SamplePath(Mathf.Clamp(_stateTime / _totalDuration, 0f, 1f)).Kind),
                RunState.Dwell => _placing ? "Place wafer" : "Pick wafer",
                RunState.Retract => "Retract reverse path",
                _ => "Idle"
            };
            PhaseLabel.Text = $"Phase: {phase} | {carry}";
        }

        if (RunButton != null)
            RunButton.Text = _carryingWafer ? "Run place" : "Run pick";
    }

    private void UpdateStationVisual()
    {
        if (StationVisual == null)
            return;

        // StationVisual被放在目标点外侧，目标点本身表示Wafer中心/取片终点。
        // 贴图旋转90度后，半深度取纹理Y方向，以保证工位口和直排路径对齐。
        float halfDepth = 70f;
        if (StationVisual.Texture != null)
        {
            Vector2 size = StationVisual.Texture.GetSize();
            float rotationOffset = Mathf.Abs(Mathf.PosMod(StationVisualRotationOffsetDeg, 180f));
            bool quarterTurn = Mathf.Abs(rotationOffset - 90f) < 0.01f;
            halfDepth = (quarterTurn ? size.Y * Mathf.Abs(StationVisual.Scale.Y) : size.X * Mathf.Abs(StationVisual.Scale.X)) * 0.5f;
        }

        StationVisual.GlobalPosition = _targetGlobal + _motionDir * Mathf.Max(0f, halfDepth - StationMouthInset);
        StationVisual.GlobalRotation = _motionDir.Angle() + Mathf.DegToRad(StationVisualRotationOffsetDeg);
        StationVisual.Modulate = _isCentered
            ? new Color(0.6f, 0.9f, 1f, 0.55f)
            : new Color(1f, 0.77f, 0.35f, 0.62f);
    }

    #endregion

    #region 11 几何与径向辅助：可达半径、工具偏移、末端位置和径向伸缩搜索

    private float CurrentEndEffectorSpeed()
    {
        return Mathf.Clamp(EndEffectorSpeedPxPerSecond, 100f, 1200f);
    }

    private float CurrentMotionRampDuration()
    {
        return Mathf.Clamp(MotionRampDuration, 0.02f, 0.25f);
    }

    private float CurrentTransitionTrimDistance()
    {
        return Mathf.Clamp(TransitionTrimDistance, 24f, 140f);
    }

    private float MinInlineStraightDistance()
    {
        float stationMouthClearance = StationMouthInset + 48f;
        float requestedSafety = Mathf.Max(stationMouthClearance, MinimumInlineSafetyLength);
        return Mathf.Clamp(requestedSafety, 64f, Mathf.Max(64f, _inlineStroke));
    }

    private float CurrentBezierHandleRatio()
    {
        return Mathf.Clamp(BezierHandleRatio, 0.15f, 0.75f);
    }

    private float MaxEndReach()
    {
        // 最大可达半径针对“取片点”计算，因此要包含ToolLocalOffset。
        return Link1Length + Link2Length + ToolLocalOffset().Length();
    }

    private float MaxRetractRadius()
    {
        // 回收半径上限略小于工具偏移，避免Home处腕点落到基座附近形成奇异姿态。
        return Mathf.Max(150f, Mathf.Min(220f, ToolLocalOffset().Length() - 34f));
    }

    private float SmoothRadialTargetRadius(float reachableRadius, float requestedRadius)
    {
        float minRadius = HomeRadius + 35f;
        float toolRadius = ToolLocalOffset().Length();
        float beforeSingularity = Mathf.Max(minRadius, toolRadius - WristSingularityMargin);
        float afterSingularity = toolRadius + WristSingularityMargin;
        float radius = Mathf.Clamp(requestedRadius, minRadius, reachableRadius);

        if (reachableRadius >= afterSingularity)
            return Mathf.Clamp(Mathf.Max(radius, afterSingularity), minRadius, reachableRadius);

        if (radius > beforeSingularity && radius < afterSingularity)
            return Mathf.Clamp(beforeSingularity, minRadius, reachableRadius);

        return radius;
    }

    private Vector2 ToolLocalOffset()
    {
        // Joint4 -> EndEffector根节点 -> 取片点，两段偏移相加才是真正的工具末端偏移。
        if (EndEffector != null && EndEffector.Position.LengthSquared() > 0.001f)
            return EndEffector.Position + PickupLocalOffset;

        return Vector2.Right * ToolLength;
    }

    private Vector2 PickupGlobalPosition()
    {
        if (EndEffector == null)
            return _targetGlobal;

        // EndEffector已经随Joint4旋转，承片点偏移还需要按当前片叉全局角度旋转。
        return EndEffector.GlobalPosition + Rotate(PickupLocalOffset, EndEffector.GlobalRotation);
    }

    private Vector2 ComputeEndEffectorPosition(float j2, float j3, float j4, Vector2 basePos)
    {
        float toolAngle = j2 + j3 + j4;
        Vector2 joint3Pos = basePos + AngleToVector(j2) * Link1Length;
        Vector2 joint4Pos = joint3Pos + AngleToVector(j2 + j3) * Link2Length;
        return joint4Pos + Rotate(ToolLocalOffset(), toolAngle);
    }

    private float FindRadialExtensionParameter(
        float homeJ2, float homeJ3, float homeJ4,
        Vector2 radialDir, float targetRadius, Vector2 basePos)
    {
        float bestS = 0f;
        float bestDiff = float.MaxValue;
        const float step = 0.05f;
        const int maxIter = 200;

        for (int i = 0; i < maxIter; i++)
        {
            float s = i * step;
            float j2 = homeJ2 + s;
            float j3 = homeJ3 - 2f * s;
            float j4 = homeJ4 + s;
            Vector2 eePos = ComputeEndEffectorPosition(j2, j3, j4, basePos);
            float radialDist = (eePos - basePos).Dot(radialDir);
            float diff = Mathf.Abs(radialDist - targetRadius);

            if (diff < bestDiff)
            {
                bestDiff = diff;
                bestS = s;
            }

            if (radialDist >= targetRadius)
                break;
        }

        return bestS;
    }

    #endregion

    #region 12 通用工具：工位方向、颜色、名称、向量、角度与插值函数

    private static Vector2 SideDirection(StationSide side)
    {
        // 工位进出方向：直排段沿这个方向伸入/退出工位。
        return side switch
        {
            StationSide.Right => Vector2.Right,
            StationSide.Top => Vector2.Up,
            StationSide.Left => Vector2.Left,
            StationSide.Bottom => Vector2.Down,
            _ => Vector2.Right
        };
    }

    private static Vector2 SideTangent(StationSide side)
    {
        // 工位排布方向：同一侧工位沿主轴垂直方向上下/左右分布。
        return side is StationSide.Right or StationSide.Left ? Vector2.Down : Vector2.Right;
    }

    private static string SideName(StationSide side)
    {
        return side switch
        {
            StationSide.Right => "Right +X",
            StationSide.Top => "Top -Y",
            StationSide.Left => "Left -X",
            StationSide.Bottom => "Bottom +Y",
            _ => "Right +X"
        };
    }

    private static Color SegmentColor(SegmentKind kind)
    {
        return kind switch
        {
            SegmentKind.Radial => new Color(0.22f, 0.9f, 0.55f, 0.86f),
            SegmentKind.Transition => new Color(1f, 0.78f, 0.18f, 0.9f),
            SegmentKind.Inline => new Color(0.3f, 0.7f, 1f, 0.9f),
            _ => new Color(0.25f, 0.85f, 1f, 0.9f)
        };
    }

    private static Color WithAlpha(Color color, float alpha)
    {
        return new Color(color.R, color.G, color.B, alpha);
    }

    private static string SegmentName(SegmentKind kind)
    {
        return kind switch
        {
            SegmentKind.Radial => "Radial extend",
            SegmentKind.Transition => "Align to inline start",
            SegmentKind.Inline => "Inline extend",
            _ => "Centered extend"
        };
    }

    private Vector2 SegmentPosition(PathSegment segment, float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        if (segment.HasJointPose)
        {
            return ComputeEndEffectorPosition(
                Mathf.Lerp(segment.J2A, segment.J2B, t),
                Mathf.Lerp(segment.J3A, segment.J3B, t),
                Mathf.Lerp(segment.J4A, segment.J4B, t),
                Joint2.GlobalPosition);
        }

        return segment.CurveKind == SegmentCurveKind.QuinticBezier
            ? QuinticBezier(
                segment.A,
                segment.Control1,
                segment.Control2,
                segment.Control3,
                segment.Control4,
                segment.B,
                t)
            : segment.A.Lerp(segment.B, t);
    }

    private static Vector2 QuinticBezier(
        Vector2 p0,
        Vector2 p1,
        Vector2 p2,
        Vector2 p3,
        Vector2 p4,
        Vector2 p5,
        float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        float u = 1f - t;
        float u2 = u * u;
        float t2 = t * t;
        return p0 * (u2 * u2 * u) +
               p1 * (5f * u2 * u2 * t) +
               p2 * (10f * u2 * u * t2) +
               p3 * (10f * u2 * t2 * t) +
               p4 * (5f * u * t2 * t2) +
               p5 * (t2 * t2 * t);
    }

    private static Vector2 QuinticBezierDerivative(
        Vector2 p0,
        Vector2 p1,
        Vector2 p2,
        Vector2 p3,
        Vector2 p4,
        Vector2 p5,
        float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        float u = 1f - t;
        float u2 = u * u;
        float t2 = t * t;
        return 5f * (
            (p1 - p0) * (u2 * u2) +
            (p2 - p1) * (4f * u2 * u * t) +
            (p3 - p2) * (6f * u2 * t2) +
            (p4 - p3) * (4f * u * t2 * t) +
            (p5 - p4) * (t2 * t2));
    }

    private static Vector2 QuinticBezierSecondDerivative(
        Vector2 p0,
        Vector2 p1,
        Vector2 p2,
        Vector2 p3,
        Vector2 p4,
        Vector2 p5,
        float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        float u = 1f - t;
        return 20f * (
            (p2 - p1 * 2f + p0) * (u * u * u) +
            (p3 - p2 * 2f + p1) * (3f * u * u * t) +
            (p4 - p3 * 2f + p2) * (3f * u * t * t) +
            (p5 - p4 * 2f + p3) * (t * t * t));
    }

    private static Vector2 AngleToVector(float angle)
    {
        return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
    }

    private static float ToDegrees(float radians)
    {
        return radians * 180f / Mathf.Pi;
    }

    private static string FormatVector(Vector2 v)
    {
        return $"({v.X:F1}, {v.Y:F1})";
    }

    private static Vector2 Rotate(Vector2 v, float angle)
    {
        // Godot的Vector2没有直接按弧度旋转静态工具时，这里用二维旋转矩阵显式处理。
        float cos = Mathf.Cos(angle);
        float sin = Mathf.Sin(angle);
        return new Vector2(v.X * cos - v.Y * sin, v.X * sin + v.Y * cos);
    }

    private static float Cross(Vector2 a, Vector2 b)
    {
        return a.X * b.Y - a.Y * b.X;
    }

    private static int PhysicalBendSign(float bend)
    {
        // 多圈角度下，+156度和-204度代表同一物理折叠侧；折叠侧应看sin(bend)而不是角度数值正负。
        float sine = Mathf.Sin(bend);
        if (Mathf.Abs(sine) > 0.0001f)
            return sine >= 0f ? 1 : -1;

        return bend >= 0f ? 1 : -1;
    }

    private static Vector2 SafeNormalize(Vector2 v, Vector2 fallback)
    {
        return v.LengthSquared() < 0.000001f ? fallback.Normalized() : v.Normalized();
    }

    private static float QuinticSmoothStep(float t)
    {
        // 仅用于过渡段的片叉朝向；一阶和二阶导数在两端均为0。
        t = Mathf.Clamp(t, 0f, 1f);
        return t * t * t * (10f + t * (-15f + 6f * t));
    }

    private static float WrapAngle(float angle)
    {
        // 所有关节角统一折回[-PI, PI]，方便比较两帧之间的最短角度差。
        while (angle <= -Mathf.Pi) angle += Mathf.Tau;
        while (angle > Mathf.Pi) angle -= Mathf.Tau;
        return angle;
    }

    private static float UnwrapNear(float reference, float angle)
    {
        return reference + AngleDelta(reference, angle);
    }

    private static float AngleDelta(float from, float to)
    {
        return WrapAngle(to - from);
    }

    #endregion
}
