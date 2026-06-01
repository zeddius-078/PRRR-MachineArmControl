using Godot;
using System;
using System.Collections.Generic;

public partial class BezierTransitionController : Node2D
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
    // 各段动画时长只影响路径采样速度，不改变几何路径本身。
    [Export] public float RadialDuration = 0.85f;
    [Export] public float TransitionDuration = 0.72f;
    [Export] public float InlineDuration = 1.15f;
    [Export] public float CenteredDuration = 1.65f;
    [Export] public float DwellDuration = 0.35f;
    [Export] public bool PlannerDiagnosticsEnabled = true;
    [Export] public bool JointVelocityWarningsEnabled = true;
    [Export] public float JointVelocityLimitDegPerSecond = 60f;
    [Export] public float MotionSpeedDegPerSecond = 90f;
    [Export] public float TransitionSpeedDegPerSecond = 120f;
    [Export] public float WristSingularityMargin = 72f;
    [Export] public float BezierTrimDistance = 72f;
    [Export] public float BezierHandleRatio = 0.42f;

    [ExportGroup("UI")]
    // UI滑条全部只在Idle状态响应，避免用户在运动中改写路径导致关节瞬跳。
    [Export] public HSlider StationSideSlider;
    [Export] public HSlider AxisDistanceSlider;
    [Export] public HSlider LateralOffsetSlider;
    [Export] public HSlider InlineStrokeSlider;
    [Export] public HSlider RetractRadiusSlider;
    [Export] public HSlider MotionSpeedSlider;
    [Export] public HSlider TransitionSpeedSlider;
    [Export] public HSlider BezierTrimSlider;
    [Export] public HSlider BezierHandleSlider;
    [Export] public Label StationSideLabel;
    [Export] public Label AxisDistanceLabel;
    [Export] public Label LateralOffsetLabel;
    [Export] public Label InlineStrokeLabel;
    [Export] public Label RetractRadiusLabel;
    [Export] public Label MotionSpeedLabel;
    [Export] public Label TransitionSpeedLabel;
    [Export] public Label BezierTrimLabel;
    [Export] public Label BezierHandleLabel;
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
        public readonly float AngleA;
        public readonly float AngleB;
        public readonly float Duration;
        public readonly SegmentKind Kind;
        public readonly bool UseBezier;
        public readonly Vector2 ControlA;
        public readonly Vector2 ControlB;
        public readonly bool HasJointPose;
        public readonly float J2A;
        public readonly float J3A;
        public readonly float J4A;
        public readonly float J2B;
        public readonly float J3B;
        public readonly float J4B;

        public PathSegment(Vector2 a, Vector2 b, float angleA, float angleB, float duration, SegmentKind kind)
        {
            A = a;
            B = b;
            AngleA = angleA;
            AngleB = angleB;
            Duration = Mathf.Max(duration, 0.001f);
            Kind = kind;
            UseBezier = false;
            ControlA = a;
            ControlB = b;
            HasJointPose = false;
            J2A = 0f;
            J3A = 0f;
            J4A = 0f;
            J2B = 0f;
            J3B = 0f;
            J4B = 0f;
        }

        public PathSegment(Vector2 a, Vector2 controlA, Vector2 controlB, Vector2 b, float angleA, float angleB, float duration, SegmentKind kind)
        {
            A = a;
            B = b;
            AngleA = angleA;
            AngleB = angleB;
            Duration = Mathf.Max(duration, 0.001f);
            Kind = kind;
            UseBezier = true;
            ControlA = controlA;
            ControlB = controlB;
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
            float duration,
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
            AngleA = angleA;
            AngleB = angleB;
            Duration = Mathf.Max(duration, 0.001f);
            Kind = kind;
            UseBezier = false;
            ControlA = a;
            ControlB = b;
            HasJointPose = true;
            J2A = j2A;
            J3A = j3A;
            J4A = j4A;
            J2B = j2B;
            J3B = j3B;
            J4B = j4B;
        }

        public PathSegment WithDuration(float duration)
        {
            if (HasJointPose)
            {
                return new PathSegment(A, B, AngleA, AngleB, duration, Kind, J2A, J3A, J4A, J2B, J3B, J4B);
            }

            if (UseBezier)
            {
                return new PathSegment(A, ControlA, ControlB, B, AngleA, AngleB, duration, Kind);
            }

            return new PathSegment(A, B, AngleA, AngleB, duration, Kind);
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

    #endregion

    #region 03 运行状态字段：路径缓存、工位参数、关节角、状态机和诊断缓存

    private readonly List<PathSegment> _segments = new();
    // 预设覆盖对心和非对心工位，便于快速检查径向、过渡、直排三段是否连续。
    private readonly StationPreset[] _presets =
    {
        new(StationSide.Right, 500f, -160f, 180f),
        new(StationSide.Right, 500f, 0f, 180f),
        new(StationSide.Top, 480f, 150f, 170f),
        new(StationSide.Left, 480f, -150f, 170f),
        new(StationSide.Bottom, 500f, 140f, 180f),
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
    private bool _jointVelocityMonitorReady;
    private float _lastMonitorJ2;
    private float _lastMonitorJ3;
    private float _lastMonitorJ4;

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
            // 正向伸出：normalizedT从0到1，SamplePath内部会按各段Duration映射到具体段。
            float t = Mathf.Clamp(_stateTime / _totalDuration, 0f, 1f);
            PoseSample pose = SamplePath(t);
            ApplyPose(pose);
            // CheckJointVelocity(dt, pose, t);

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
            // CheckJointVelocity(dt, pose, 1f);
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
            // CheckJointVelocity(dt, pose, pathT);

            if (t >= 1f)
            {
                _state = RunState.Idle;
                _stateTime = 0f;
                _autoLoopDelay = 0.8f;
                // 回到Home时重置IK分支，确保下一轮动作起点没有历史角度残留。
                ApplyHomePose();
                ResetJointVelocityMonitor();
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
            Vector2 prev = ToLocal(segment.A);
            const int steps = 18;
            for (int step = 1; step <= steps; step++)
            {
                float t = step / (float)steps;
                Vector2 cur = ToLocal(SampleSegmentPosition(segment, Ease(t)));
                DrawLine(prev, cur, color, 4f);
                prev = cur;
            }
        }

        DrawCircle(ToLocal(_radialEndGlobal), 5f, new Color(0.22f, 0.9f, 0.55f, 0.95f));
        DrawCircle(inlineStart, 5f, new Color(1f, 0.8f, 0.25f, 0.95f));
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
            InlineStrokeSlider.MinValue = 80;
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
            MotionSpeedSlider.MinValue = 15;
            MotionSpeedSlider.MaxValue = 90;
            MotionSpeedSlider.Step = 1;
            MotionSpeedSlider.Value = MotionSpeedDegPerSecond;
        }

        if (TransitionSpeedSlider != null)
        {
            TransitionSpeedSlider.MinValue = 15;
            TransitionSpeedSlider.MaxValue = 300;
            TransitionSpeedSlider.Step = 1;
            TransitionSpeedSlider.Value = TransitionSpeedDegPerSecond;
        }

        if (BezierTrimSlider != null)
        {
            BezierTrimSlider.MinValue = 24;
            BezierTrimSlider.MaxValue = 140;
            BezierTrimSlider.Step = 1;
            BezierTrimSlider.Value = BezierTrimDistance;
        }

        if (BezierHandleSlider != null)
        {
            BezierHandleSlider.MinValue = 0.15;
            BezierHandleSlider.MaxValue = 0.75;
            BezierHandleSlider.Step = 0.01;
            BezierHandleSlider.Value = BezierHandleRatio;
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
        if (TransitionSpeedSlider != null)
            TransitionSpeedSlider.ValueChanged += _ => OnStationControlsChanged();
        if (BezierTrimSlider != null)
            BezierTrimSlider.ValueChanged += _ => OnStationControlsChanged();
        if (BezierHandleSlider != null)
            BezierHandleSlider.ValueChanged += _ => OnStationControlsChanged();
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
        MotionSpeedDegPerSecond = MotionSpeedSlider != null ? (float)MotionSpeedSlider.Value : MotionSpeedDegPerSecond;
        TransitionSpeedDegPerSecond = TransitionSpeedSlider != null ? (float)TransitionSpeedSlider.Value : TransitionSpeedDegPerSecond;
        BezierTrimDistance = BezierTrimSlider != null ? (float)BezierTrimSlider.Value : BezierTrimDistance;
        BezierHandleRatio = BezierHandleSlider != null ? (float)BezierHandleSlider.Value : BezierHandleRatio;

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
        SeedJointVelocityMonitor();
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
        ResetJointVelocityMonitor();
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
        float maxStroke = Mathf.Max(80f, _axisDistance - HomeRadius - 45f);
        _inlineStroke = Mathf.Clamp(_inlineStroke, 80f, Mathf.Min(230f, maxStroke));
        MotionSpeedDegPerSecond = Mathf.Clamp(MotionSpeedDegPerSecond, 15f, 90f);
        TransitionSpeedDegPerSecond = Mathf.Clamp(TransitionSpeedDegPerSecond, 15f, 300f);
        WristSingularityMargin = Mathf.Clamp(WristSingularityMargin, 48f, 120f);
        BezierTrimDistance = Mathf.Clamp(BezierTrimDistance, 24f, 140f);
        BezierHandleRatio = Mathf.Clamp(BezierHandleRatio, 0.15f, 0.75f);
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
            MotionSpeedSlider.SetValueNoSignal(MotionSpeedDegPerSecond);
        if (TransitionSpeedSlider != null)
            TransitionSpeedSlider.SetValueNoSignal(TransitionSpeedDegPerSecond);
        if (BezierTrimSlider != null)
            BezierTrimSlider.SetValueNoSignal(BezierTrimDistance);
        if (BezierHandleSlider != null)
            BezierHandleSlider.SetValueNoSignal(BezierHandleRatio);
    }

    #endregion

    #region 06 路径规划：根据工位偏移生成径向、过渡、直排或对心路径

    private void BuildPath()
    {
        _segments.Clear();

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
        UpdateBendPreference();

        // 非对心工位先沿基座指向目标的径向方向伸出，再过渡到直排方向。
        Vector2 radialDir = _isCentered ? _motionDir : SafeNormalize(_targetOffset, _motionDir);
        // Non-centered stations retarget the radial line to the inline entry so the following Bezier does not need an S-bend.
        radialDir = _isCentered ? _motionDir : SafeNormalize(_inlineStartGlobal - basePos, _motionDir);
        Vector2 home = basePos + radialDir * HomeRadius;
        float radialAngle = radialDir.Angle();
        float inlineAngle = _motionDir.Angle();
        SelectBendPreferenceForHome(home, AngleToVector(_isCentered ? inlineAngle : radialAngle));

        if (_isCentered)
        {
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
                ScaledDuration(CenteredDuration),
                SegmentKind.Centered,
                homeJ2,
                homeJ3,
                homeJ4,
                radialEndJ2,
                radialEndJ3,
                radialEndJ4));
        }
        else
        {
            // 径向段按关节空间 1:−2:1 比例伸出：ΔJ2:ΔJ3:ΔJ4 = 1:−2:1，
            // 保持片叉朝向不变（延长线始终过基座法兰点），同时避免腕点穿越基座奇点。
            SolveIk(home, AngleToVector(radialAngle), true, out float homeJ2, out float homeJ3, out float homeJ4);
            float homeToolAngle = homeJ2 + homeJ3 + homeJ4;

            Vector2 rawInlineStartGlobal = _inlineStartGlobal;
            Vector2 inlineStartOffset = rawInlineStartGlobal - basePos;
            float inlineStartRadius = inlineStartOffset.Length();
            float inlineStartProjection = inlineStartOffset.Dot(radialDir);
            float radialUpper = Mathf.Max(HomeRadius + 35f, inlineStartRadius - 8f);
            float targetRadialRadius = Mathf.Clamp(inlineStartProjection, HomeRadius + 35f, radialUpper);
            float radialTrim = Mathf.Min(CurrentBezierTrimDistance(), Mathf.Max(0f, targetRadialRadius - (HomeRadius + 35f)));
            float trimmedRadialRadius = SmoothRadialTargetRadius(targetRadialRadius, targetRadialRadius - radialTrim);
            float inlineTrim = Mathf.Min(CurrentBezierTrimDistance(), Mathf.Max(0f, _inlineStroke - MinInlineStraightDistance()));
            _inlineStartGlobal = rawInlineStartGlobal + _motionDir * inlineTrim;

            float s = FindRadialExtensionParameter(homeJ2, homeJ3, homeJ4, radialDir, trimmedRadialRadius, basePos);
            float radialEndJ2 = homeJ2 + s;
            float radialEndJ3 = homeJ3 - 2f * s;
            float radialEndJ4 = homeJ4 + s;
            _radialEndGlobal = ComputeEndEffectorPosition(radialEndJ2, radialEndJ3, radialEndJ4, basePos);

            // 径向段片叉朝向恒定；过渡段从当前朝向转至工位直排方向。
            _segments.Add(new PathSegment(
                home,
                _radialEndGlobal,
                homeToolAngle,
                homeToolAngle,
                ScaledDuration(RadialDuration),
                SegmentKind.Radial,
                homeJ2,
                homeJ3,
                homeJ4,
                radialEndJ2,
                radialEndJ3,
                radialEndJ4));
            Vector2 bezierStartTangent = SafeNormalize(_radialEndGlobal - home, radialDir);
            BuildStableBezierControls(
                _radialEndGlobal,
                _inlineStartGlobal,
                bezierStartTangent,
                _motionDir,
                out Vector2 bezierControlA,
                out Vector2 bezierControlB);
            _segments.Add(new PathSegment(
                _radialEndGlobal,
                bezierControlA,
                bezierControlB,
                _inlineStartGlobal,
                homeToolAngle,
                inlineAngle,
                ScaledTransitionDuration(TransitionDuration),
                SegmentKind.Transition));
            float inlineDurationScale = Mathf.Clamp((_targetGlobal - _inlineStartGlobal).Length() / Mathf.Max(_inlineStroke, 0.001f), 0.35f, 1f);
            _segments.Add(new PathSegment(_inlineStartGlobal, _targetGlobal, inlineAngle, inlineAngle, ScaledDuration(InlineDuration * inlineDurationScale), SegmentKind.Inline));
        }

        StretchSegmentDurationsForJointSpeed();
        // ValidatePlannedPath();

        _totalDuration = 0f;
        foreach (PathSegment segment in _segments)
            _totalDuration += segment.Duration;

        UpdateStationVisual();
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

        // normalizedT先映射到整条路径的总时间，再落到具体PathSegment中。
        float time = Mathf.Clamp(normalizedT, 0f, 1f) * _totalDuration;
        foreach (PathSegment segment in _segments)
        {
            if (time <= segment.Duration)
            {
                // Ease用于位置和角度插值，让段首段尾速度为0，视觉上更接近程序化演示动画。
                float t = Ease(time / segment.Duration);
                Vector2 position = SampleSegmentPosition(segment, t);
                float angle = SampleSegmentAngle(segment, t);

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

            time -= segment.Duration;
        }

        PathSegment last = _segments[^1];
        return new PoseSample(last.B, last.AngleB, last.Kind);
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

    private void StretchSegmentDurationsForJointSpeed()
    {
        if (_segments.Count == 0)
            return;

        float savedJ2 = _j2;
        float savedJ3 = _j3;
        float savedJ4 = _j4;
        float[] requiredDurations = new float[_segments.Count];

        for (int i = 0; i < _segments.Count; i++)
            requiredDurations[i] = _segments[i].Duration;

        EstimateRequiredDurations(false, requiredDurations);
        EstimateRequiredDurations(true, requiredDurations);

        for (int i = 0; i < _segments.Count; i++)
        {
            if (requiredDurations[i] > _segments[i].Duration)
                _segments[i] = _segments[i].WithDuration(requiredDurations[i]);
        }

        _j2 = savedJ2;
        _j3 = savedJ3;
        _j4 = savedJ4;
    }

    private void EstimateRequiredDurations(bool reverse, float[] requiredDurations)
    {
        if (reverse)
        {
            SeedEstimatorAtPathEnd();
            for (int i = _segments.Count - 1; i >= 0; i--)
                EstimateSegmentDuration(i, true, requiredDurations);
        }
        else
        {
            ApplySegmentPoseForEstimate(_segments[0], 0f, true);
            for (int i = 0; i < _segments.Count; i++)
                EstimateSegmentDuration(i, false, requiredDurations);
        }
    }

    private void SeedEstimatorAtPathEnd()
    {
        ApplySegmentPoseForEstimate(_segments[0], 0f, true);
        for (int i = 0; i < _segments.Count; i++)
            ApplySegmentPoseForEstimate(_segments[i], 1f);
    }

    private void EstimateSegmentDuration(int segmentIndex, bool reverse, float[] requiredDurations)
    {
        PathSegment segment = _segments[segmentIndex];
        const int samples = 64;
        float previousJ2 = _j2;
        float previousJ3 = _j3;
        float previousJ4 = _j4;
        float peakDegreesPerUnitDuration = 0f;

        for (int step = 1; step <= samples; step++)
        {
            float u = step / (float)samples;
            float segmentT = reverse ? 1f - u : u;
            ApplySegmentPoseForEstimate(segment, Ease(segmentT));

            float stepScale = samples;
            float j2Speed = Mathf.Abs(_j2 - previousJ2) * stepScale * 180f / Mathf.Pi;
            float j3Speed = Mathf.Abs(_j3 - previousJ3) * stepScale * 180f / Mathf.Pi;
            float j4Speed = Mathf.Abs(_j4 - previousJ4) * stepScale * 180f / Mathf.Pi;
            peakDegreesPerUnitDuration = Mathf.Max(peakDegreesPerUnitDuration, Mathf.Max(j2Speed, Mathf.Max(j3Speed, j4Speed)));

            previousJ2 = _j2;
            previousJ3 = _j3;
            previousJ4 = _j4;
        }

        float speedLimit = segment.Kind == SegmentKind.Transition
            ? CurrentTransitionSpeed()
            : CurrentMotionSpeed();
        float minDuration = peakDegreesPerUnitDuration / Mathf.Max(speedLimit, 0.001f) * 1.12f;
        if (minDuration > requiredDurations[segmentIndex])
            requiredDurations[segmentIndex] = minDuration;
    }

    private void ApplySegmentPoseForEstimate(PathSegment segment, float easedT, bool resetIkBranch = false)
    {
        if (segment.HasJointPose)
        {
            _j2 = Mathf.Lerp(segment.J2A, segment.J2B, easedT);
            _j3 = Mathf.Lerp(segment.J3A, segment.J3B, easedT);
            _j4 = Mathf.Lerp(segment.J4A, segment.J4B, easedT);
            return;
        }

        Vector2 position = SampleSegmentPosition(segment, easedT);
        float angle = SampleSegmentAngle(segment, easedT);
        SolveIk(position, AngleToVector(angle), resetIkBranch, out _j2, out _j3, out _j4);
    }

    private void ValidatePlannedPath()
    {
        if (!PlannerDiagnosticsEnabled || _segments.Count == 0)
            return;

        foreach (PathSegment segment in _segments)
        {
            if (!segment.UseBezier)
                continue;

            if (!BezierCurvatureSignIsStable(segment.A, segment.ControlA, segment.ControlB, segment.B, Vector2.Right, Vector2.Right))
            {
                GD.PushWarning(
                    "[BezierPlannerWarning] transition curvature changes sign after planning. " +
                    $"station={SideName(_stationSide)}, target={FormatVector(_targetGlobal)}, radialEnd={FormatVector(_radialEndGlobal)}, inlineStart={FormatVector(_inlineStartGlobal)}"
                );
            }
        }

        float savedJ2 = _j2;
        float savedJ3 = _j3;
        float savedJ4 = _j4;
        float[] requiredDurations = new float[_segments.Count];

        for (int i = 0; i < _segments.Count; i++)
            requiredDurations[i] = _segments[i].Duration;

        EstimateRequiredDurations(false, requiredDurations);
        EstimateRequiredDurations(true, requiredDurations);

        for (int i = 0; i < _segments.Count; i++)
        {
            if (requiredDurations[i] <= _segments[i].Duration * 1.05f)
                continue;

            GD.PushWarning(
                "[BezierPlannerWarning] segment duration is still too short for the configured joint speed. " +
                $"segment={SegmentName(_segments[i].Kind)}, duration={_segments[i].Duration:F3}s, required={requiredDurations[i]:F3}s, speedLimit={CurrentMotionSpeed():F1}deg/s"
            );
        }

        _j2 = savedJ2;
        _j3 = savedJ3;
        _j4 = savedJ4;
    }

    #endregion

    #region 08 关节速度诊断：连续性监控、速度阈值告警和调试输出

    private void SeedJointVelocityMonitor()
    {
        _lastMonitorJ2 = _j2;
        _lastMonitorJ3 = _j3;
        _lastMonitorJ4 = _j4;
        _jointVelocityMonitorReady = true;
    }

    private void ResetJointVelocityMonitor()
    {
        _jointVelocityMonitorReady = false;
        _lastMonitorJ2 = _j2;
        _lastMonitorJ3 = _j3;
        _lastMonitorJ4 = _j4;
    }

    private void CheckJointVelocity(float dt, PoseSample pose, float pathT)
    {
        if (!JointVelocityWarningsEnabled || _state == RunState.Idle || dt <= 0.0001f)
        {
            SeedJointVelocityMonitor();
            return;
        }

        if (!_jointVelocityMonitorReady)
        {
            SeedJointVelocityMonitor();
            return;
        }

        // 监视器看展开后的真实关节角差；这样等价角度换解不会被最短角差隐藏。
        float j2Speed = Mathf.Abs(_j2 - _lastMonitorJ2) / dt * 180f / Mathf.Pi;
        float j3Speed = Mathf.Abs(_j3 - _lastMonitorJ3) / dt * 180f / Mathf.Pi;
        float j4Speed = Mathf.Abs(_j4 - _lastMonitorJ4) / dt * 180f / Mathf.Pi;
        float limit = Mathf.Max(0.001f, CurrentMotionSpeed());

        if (j2Speed > limit || j3Speed > limit || j4Speed > limit)
        {
            GD.PushWarning(
                "[JointVelocityWarning] joint angular speed exceeds limit. " +
                $"limit={limit:F1}deg/s, state={_state}, segment={SegmentName(pose.Kind)}, " +
                $"pathT={pathT:F3}, stateTime={_stateTime:F3}s, totalDuration={_totalDuration:F3}s, dt={dt:F4}s, " +
                $"speeds(deg/s)=J2:{j2Speed:F1}, J3:{j3Speed:F1}, J4:{j4Speed:F1}, " +
                $"angles(deg)=J2:{ToDegrees(_j2):F1}, J3:{ToDegrees(_j3):F1}, J4:{ToDegrees(_j4):F1}, " +
                $"foldSign={( _j3 >= 0f ? "+" : "-")}, poseHasJoint={pose.HasJointPose}, " +
                $"posePos={FormatVector(pose.Position)}, poseAngle={ToDegrees(pose.Angle):F1}, " +
                $"station={SideName(_stationSide)}, axis={_axisDistance:F1}, offset={_lateralOffset:F1}, " +
                $"inlineStroke={_inlineStroke:F1}, homeRadius={HomeRadius:F1}, " +
                $"target={FormatVector(_targetGlobal)}, inlineStart={FormatVector(_inlineStartGlobal)}, radialEnd={FormatVector(_radialEndGlobal)}"
            );
        }

        SeedJointVelocityMonitor();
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
            MotionSpeedLabel.Text = $"Motion speed: {CurrentMotionSpeed():F0} deg/s";
        if (TransitionSpeedLabel != null)
            TransitionSpeedLabel.Text = $"Trans. speed: {CurrentTransitionSpeed():F0} deg/s";
        if (BezierTrimLabel != null)
            BezierTrimLabel.Text = $"Bezier trim: {CurrentBezierTrimDistance():F0}";
        if (BezierHandleLabel != null)
            BezierHandleLabel.Text = $"Bezier handle: {CurrentBezierHandleRatio():F2}";

        if (ModeLabel != null)
            ModeLabel.Text = _isCentered
                ? "Mode: centered station, radial only"
                : "Mode: side station, radial -> bezier -> inline";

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

    private float CurrentMotionSpeed()
    {
        return Mathf.Clamp(MotionSpeedDegPerSecond, 15f, 90f);
    }

    private float ScaledDuration(float baseDuration)
    {
        return Mathf.Max(0.001f, baseDuration * (90f / CurrentMotionSpeed()));
    }

    private float CurrentTransitionSpeed()
    {
        return Mathf.Clamp(TransitionSpeedDegPerSecond, 15f, 300f);
    }

    private float ScaledTransitionDuration(float baseDuration)
    {
        return Mathf.Max(0.001f, baseDuration * (90f / CurrentTransitionSpeed()));
    }

    private float CurrentWristSingularityMargin()
    {
        return Mathf.Clamp(WristSingularityMargin, 48f, 120f);
    }

    private float CurrentBezierTrimDistance()
    {
        return Mathf.Clamp(BezierTrimDistance, 24f, 140f);
    }

    private float MinInlineStraightDistance()
    {
        return Mathf.Clamp(StationMouthInset + 48f, 64f, Mathf.Max(64f, _inlineStroke));
    }

    private float SmoothRadialTargetRadius(float reachableRadius, float requestedRadius)
    {
        float minRadius = HomeRadius + 35f;
        float toolRadius = ToolLocalOffset().Length();
        float margin = CurrentWristSingularityMargin();
        float beforeSingularity = Mathf.Max(minRadius, toolRadius - margin);
        float afterSingularity = toolRadius + margin;
        float radius = Mathf.Clamp(requestedRadius, minRadius, reachableRadius);

        if (reachableRadius >= afterSingularity)
            return Mathf.Clamp(Mathf.Max(radius, afterSingularity), minRadius, reachableRadius);

        if (radius > beforeSingularity && radius < afterSingularity)
            return Mathf.Clamp(beforeSingularity, minRadius, reachableRadius);

        return radius;
    }

    private float CurrentBezierHandleRatio()
    {
        return Mathf.Clamp(BezierHandleRatio, 0.15f, 0.75f);
    }

    private void BuildStableBezierControls(
        Vector2 a,
        Vector2 b,
        Vector2 tangentA,
        Vector2 tangentB,
        out Vector2 controlA,
        out Vector2 controlB)
    {
        float chord = (b - a).Length();
        if (chord <= 0.001f)
        {
            controlA = a;
            controlB = b;
            return;
        }

        tangentA = SafeNormalize(tangentA, b - a);
        tangentB = SafeNormalize(tangentB, b - a);
        float handle = Mathf.Min(chord * CurrentBezierHandleRatio(), chord * 0.62f);
        float minHandle = Mathf.Max(8f, chord * 0.08f);

        for (int i = 0; i < 10; i++)
        {
            Vector2 candidateA = a + tangentA * handle;
            Vector2 candidateB = b - tangentB * handle;
            if (BezierCurvatureSignIsStable(a, candidateA, candidateB, b, tangentA, tangentB))
            {
                controlA = candidateA;
                controlB = candidateB;
                return;
            }

            handle *= 0.78f;
            if (handle < minHandle)
                break;
        }

        if (TryFindAsymmetricBezierControls(a, b, tangentA, tangentB, chord, handle, out controlA, out controlB))
            return;

        controlA = a + tangentA * minHandle;
        controlB = b - tangentB * minHandle;
        if (!BezierCurvatureSignIsStable(a, controlA, controlB, b, tangentA, tangentB))
        {
            controlA = a;
            controlB = b;
            GD.PushWarning(
                "[BezierPlannerWarning] could not keep transition curvature sign stable; falling back to a degenerate connector. " +
                $"station={SideName(_stationSide)}, target={FormatVector(_targetGlobal)}, radialEnd={FormatVector(_radialEndGlobal)}, inlineStart={FormatVector(_inlineStartGlobal)}"
            );
        }
    }

    private bool TryFindAsymmetricBezierControls(
        Vector2 a,
        Vector2 b,
        Vector2 tangentA,
        Vector2 tangentB,
        float chord,
        float preferredHandle,
        out Vector2 controlA,
        out Vector2 controlB)
    {
        float minHandle = Mathf.Max(4f, chord * 0.04f);
        float maxStartHandle = chord * 1.45f;
        float maxEndHandle = chord * 0.9f;
        float bestScore = float.PositiveInfinity;
        controlA = a;
        controlB = b;

        for (int startIndex = 0; startIndex <= 16; startIndex++)
        {
            float startT = startIndex / 16f;
            float startHandle = Mathf.Lerp(minHandle, maxStartHandle, startT);

            for (int endIndex = 0; endIndex <= 16; endIndex++)
            {
                float endT = endIndex / 16f;
                float endHandle = Mathf.Lerp(minHandle, maxEndHandle, endT);
                Vector2 candidateA = a + tangentA * startHandle;
                Vector2 candidateB = b - tangentB * endHandle;

                if (!BezierCurvatureSignIsStable(a, candidateA, candidateB, b, tangentA, tangentB))
                    continue;

                float score =
                    Mathf.Abs(startHandle - preferredHandle) +
                    Mathf.Abs(endHandle - preferredHandle) +
                    Mathf.Abs(startHandle - endHandle) * 0.2f;

                if (score >= bestScore)
                    continue;

                bestScore = score;
                controlA = candidateA;
                controlB = candidateB;
            }
        }

        return bestScore < float.PositiveInfinity;
    }

    private static bool BezierCurvatureSignIsStable(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 tangentA, Vector2 tangentB)
    {
        const float eps = 0.0001f;
        int observedSign = 0;

        for (int i = 1; i < 32; i++)
        {
            float t = i / 32f;
            Vector2 d1 = CubicBezierDerivative(p0, p1, p2, p3, t);
            Vector2 d2 = CubicBezierSecondDerivative(p0, p1, p2, p3, t);
            float curvatureNumerator = Cross(d1, d2);

            if (Mathf.Abs(curvatureNumerator) <= eps)
                continue;

            int sign = Math.Sign(curvatureNumerator);
            if (observedSign == 0)
            {
                observedSign = sign;
                continue;
            }

            if (sign != observedSign)
                return false;
        }

        return true;
    }

    private static Vector2 SampleSegmentPosition(PathSegment segment, float t)
    {
        return segment.UseBezier
            ? CubicBezier(segment.A, segment.ControlA, segment.ControlB, segment.B, t)
            : segment.A.Lerp(segment.B, t);
    }

    private static float SampleSegmentAngle(PathSegment segment, float t)
    {
        if (!segment.UseBezier)
            return Mathf.LerpAngle(segment.AngleA, segment.AngleB, t);

        Vector2 tangent = CubicBezierDerivative(segment.A, segment.ControlA, segment.ControlB, segment.B, t);
        if (tangent.LengthSquared() <= 0.000001f)
            return Mathf.LerpAngle(segment.AngleA, segment.AngleB, t);

        float tangentAngle = tangent.Angle();
        return UnwrapNear(Mathf.LerpAngle(segment.AngleA, segment.AngleB, t), tangentAngle);
    }

    private static Vector2 CubicBezier(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        float u = 1f - t;
        return p0 * (u * u * u) +
               p1 * (3f * u * u * t) +
               p2 * (3f * u * t * t) +
               p3 * (t * t * t);
    }

    private static Vector2 CubicBezierDerivative(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        float u = 1f - t;
        return (p1 - p0) * (3f * u * u) +
               (p2 - p1) * (6f * u * t) +
               (p3 - p2) * (3f * t * t);
    }

    private static Vector2 CubicBezierSecondDerivative(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        return (p2 - p1 * 2f + p0) * (6f * (1f - t)) +
               (p3 - p2 * 2f + p1) * (6f * t);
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
        float previousS = 0f;
        const float step = 0.02f;
        const int maxIter = 600;

        for (int i = 0; i < maxIter; i++)
        {
            float s = i * step;
            float radialDist = RadialDistanceAt(homeJ2, homeJ3, homeJ4, s, radialDir, basePos);
            float diff = Mathf.Abs(radialDist - targetRadius);

            if (diff < bestDiff)
            {
                bestDiff = diff;
                bestS = s;
            }

            if (radialDist >= targetRadius)
            {
                bestS = RefineRadialExtensionParameter(homeJ2, homeJ3, homeJ4, previousS, s, targetRadius, radialDir, basePos);
                break;
            }

            previousS = s;
        }

        return bestS;
    }

    private float RefineRadialExtensionParameter(
        float homeJ2, float homeJ3, float homeJ4,
        float lowS, float highS, float targetRadius, Vector2 radialDir, Vector2 basePos)
    {
        for (int i = 0; i < 18; i++)
        {
            float midS = (lowS + highS) * 0.5f;
            float midRadius = RadialDistanceAt(homeJ2, homeJ3, homeJ4, midS, radialDir, basePos);
            if (midRadius < targetRadius)
                lowS = midS;
            else
                highS = midS;
        }

        return (lowS + highS) * 0.5f;
    }

    private float RadialDistanceAt(
        float homeJ2, float homeJ3, float homeJ4,
        float s, Vector2 radialDir, Vector2 basePos)
    {
        float j2 = homeJ2 + s;
        float j3 = homeJ3 - 2f * s;
        float j4 = homeJ4 + s;
        Vector2 eePos = ComputeEndEffectorPosition(j2, j3, j4, basePos);
        return (eePos - basePos).Dot(radialDir);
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

    private static float Ease(float t)
    {
        // Smoothstep：端点速度为0，适合演示型机械臂动画。
        t = Mathf.Clamp(t, 0f, 1f);
        return t * t * (3f - 2f * t);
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
