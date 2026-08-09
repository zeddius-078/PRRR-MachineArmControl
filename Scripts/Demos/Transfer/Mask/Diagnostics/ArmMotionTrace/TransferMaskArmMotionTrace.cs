using Godot;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;

/// <summary>
/// Read-only, test-scene-only full-cycle motion recorder for TransferMaskDemo.
///
/// This node owns no production rig, never writes a base or joint property,
/// and only drives the existing public route commands. All kinematic values
/// are sampled from the live production nodes after their _Process update.
/// </summary>
public partial class TransferMaskArmMotionTrace : Node
{
    private const float MovementEpsilon = 0.0001f;

    [Export(PropertyHint.Dir)]
    public string ReportDirectory { get; set; } =
        "res://output/arm_motion_trace/latest";

    [Export(PropertyHint.Range, "1000,240000,1000")]
    public int WatchdogFrames { get; set; } = 120000;

    [Export]
    public bool QuitWhenComplete { get; set; } = true;

    private TransferMaskDemoController _controller;
    private TransferProgressSnapshot _snapshot;
    private StreamWriter _csv;
    private readonly List<TraceEvent> _events = new();
    private readonly ArmAggregate _arm1 = new("Arm1");
    private readonly ArmAggregate _arm2 = new("Arm2");
    private ArmFrame _previousArm1;
    private ArmFrame _previousArm2;
    private bool _hasPrevious;
    private bool _started;
    private bool _finished;
    private int _frame;
    private double _elapsed;
    private int _lastCompletedStep;
    private int _routeIndex = -1;
    private string _lastEventKey = string.Empty;
    private string _absoluteReportDirectory = string.Empty;
    private DateTimeOffset _startedAt;

    public override void _Ready()
    {
        // Production controller uses the default priority. A positive priority
        // samples after it without changing its lifecycle or implementation.
        ProcessPriority = 100;
        _controller =
            GetNodeOrNull<TransferMaskDemoController>("TransferMaskDemo");
        if (_controller == null)
        {
            Finish(false, "TransferMaskDemo child controller is missing.");
            return;
        }

        _controller.ProgressChanged += OnProgressChanged;
        CallDeferred(nameof(BeginTrace));
    }

    public override void _ExitTree()
    {
        if (_controller != null)
            _controller.ProgressChanged -= OnProgressChanged;
        _csv?.Dispose();
        _csv = null;
    }

    public override void _Process(double delta)
    {
        if (!_started || _finished || _snapshot == null)
            return;

        _frame++;
        _elapsed += delta;
        if (_frame > WatchdogFrames)
        {
            Finish(
                false,
                $"Watchdog exceeded {WatchdogFrames} frames at " +
                $"{_snapshot.ExecutionPhase}, step " +
                $"{_snapshot.CurrentSourceStepIndex}.");
            return;
        }

        float dt = Mathf.Max((float)delta, 0.000001f);
        ArmFrame arm1 = CaptureArm(
            TransferArmId.Arm1,
            _controller.Arm1BaseMover,
            _controller.Arm1BaseOrigin,
            _controller.Arm1Joint2,
            _controller.Arm1Joint3,
            _controller.Arm1Joint4,
            _controller.Arm1EndEffector,
            _hasPrevious ? _previousArm1 : null,
            dt);
        ArmFrame arm2 = CaptureArm(
            TransferArmId.Arm2,
            _controller.Arm2BaseOrigin,
            _controller.Arm2BaseOrigin,
            _controller.Arm2Joint2,
            _controller.Arm2Joint3,
            _controller.Arm2Joint4,
            _controller.Arm2EndEffector,
            _hasPrevious ? _previousArm2 : null,
            dt);

        bool arm1Commanded =
            _snapshot.ActiveArm == TransferArmId.Arm1 ||
            _snapshot.ExecutionPhase ==
            TransferExecutionPhase.ReturnToGlobalDefault;
        bool arm2Commanded =
            _snapshot.ActiveArm == TransferArmId.Arm2;
        _arm1.Observe(
            arm1,
            arm1Commanded,
            _snapshot.ExecutionPhase,
            _snapshot.IsPaused,
            dt);
        _arm2.Observe(
            arm2,
            arm2Commanded,
            _snapshot.ExecutionPhase,
            _snapshot.IsPaused,
            dt);
        WriteCsvRow(arm1, arm2, dt);
        _previousArm1 = arm1;
        _previousArm2 = arm2;
        _hasPrevious = true;

        if (_frame % 60 == 0)
            _csv.Flush();

        DriveFullCycle();
    }

    private void BeginTrace()
    {
        if (_controller == null || _finished)
            return;

        try
        {
            _absoluteReportDirectory =
                ProjectSettings.GlobalizePath(ReportDirectory);
            Directory.CreateDirectory(_absoluteReportDirectory);
            _csv = new StreamWriter(
                Path.Combine(
                    _absoluteReportDirectory,
                    "arm_motion_trace.csv"),
                false,
                new UTF8Encoding(false));
            WriteCsvHeader();
        }
        catch (Exception exception)
        {
            Finish(
                false,
                $"Cannot create trace report directory: {exception.Message}");
            return;
        }

        _routeIndex = FindRoute(TransferRouteKind.InboundReturnCycle);
        if (_routeIndex < 0)
        {
            Finish(false, "InboundReturnCycle route is not configured.");
            return;
        }

        _startedAt = DateTimeOffset.Now;
        _controller.SetContinuousEnabled(false);
        _controller.SelectRoute(_routeIndex);
        _controller.ResetDemo();
        _lastCompletedStep = 0;
        _started = true;
        AddEvent("TraceStarted");
        _controller.RunNext();
    }

    private int FindRoute(TransferRouteKind kind)
    {
        for (int i = 0; i < _controller.Routes.Count; i++)
        {
            if (_controller.Routes[i]?.RouteKind == kind)
                return i;
        }

        return -1;
    }

    private void DriveFullCycle()
    {
        if (_snapshot.ExecutionPhase != TransferExecutionPhase.Idle)
            return;

        int completedStep = _snapshot.CurrentSourceStepIndex;
        if (completedStep <= _lastCompletedStep)
            return;

        _lastCompletedStep = completedStep;
        int finalStep = _snapshot.Route.Steps.Count - 1;
        if (completedStep >= finalStep)
        {
            AddEvent("TraceCompleted");
            Finish(true, "Full transfer cycle captured.");
            return;
        }

        _controller.RunNext();
    }

    private ArmFrame CaptureArm(
        TransferArmId arm,
        Node2D baseMover,
        Node2D baseOrigin,
        Node2D joint2,
        Node2D joint3,
        Node2D joint4,
        Node2D endEffector,
        ArmFrame previous,
        float dt)
    {
        ArmFrame sample = new()
        {
            Arm = arm,
            BaseMover = baseMover.GlobalPosition,
            BaseOrigin = baseOrigin.GlobalPosition,
            Joint2Position = joint2.GlobalPosition,
            Joint3Position = joint3.GlobalPosition,
            Joint4Position = joint4.GlobalPosition,
            J2 = joint2.Rotation,
            J3 = joint3.Rotation,
            J4 = joint4.Rotation,
            EndEffector = endEffector.GlobalPosition,
            ToolAngle = endEffector.GlobalRotation
        };
        sample.J2Wrapped = PlanarArmKinematics.WrapAngle(sample.J2);
        sample.J3Wrapped = PlanarArmKinematics.WrapAngle(sample.J3);
        sample.J4Wrapped = PlanarArmKinematics.WrapAngle(sample.J4);
        sample.BendMagnitude = Mathf.Abs(sample.J3Wrapped);
        sample.Link1Measured =
            sample.Joint2Position.DistanceTo(sample.Joint3Position);
        sample.Link2Measured =
            sample.Joint3Position.DistanceTo(sample.Joint4Position);
        sample.Tcp =
            endEffector.GlobalPosition +
            _controller.PickupLocalOffset.Rotated(
                endEffector.GlobalRotation);

        Vector2 toolDirection = Vector2.FromAngle(sample.ToolAngle);
        PlanarArmGeometry geometry = new(
            _controller.Link1Length,
            _controller.Link2Length,
            endEffector.Position + _controller.PickupLocalOffset,
            _controller.ReachEpsilon);
        float singularityMargin =
            _controller.ActionZeroProfile?.WristSingularityMargin ?? 0f;
        if (TransferWristTopologyGuard.TryEvaluate(
                geometry,
                sample.BaseOrigin,
                sample.Tcp,
                toolDirection,
                Mathf.Max(singularityMargin, 0f),
                Mathf.Max(_controller.ReachEpsilon, 0.001f),
                out TransferWristTopologyMetrics topology,
                out string topologyError))
        {
            sample.TopologyValid = true;
            sample.Wrist = topology.WristGlobal;
            sample.WristDistance = topology.WristDistance;
            sample.SignedWristDistance =
                topology.SignedWristDistance;
            sample.TopologyRegion = topology.Region;
            sample.WristJointResidual =
                topology.WristGlobal.DistanceTo(sample.Joint4Position);
        }
        else
        {
            sample.TopologyValid = false;
            sample.TopologyError = topologyError;
            sample.Wrist = sample.Joint4Position;
            sample.WristDistance =
                sample.Wrist.DistanceTo(sample.BaseOrigin);
            sample.SignedWristDistance =
                (sample.Wrist - sample.BaseOrigin).Dot(toolDirection);
            sample.TopologyRegion =
                TransferWristTopologyRegion.Singular;
            sample.WristJointResidual = float.NaN;
        }

        Vector2 polarOffset = sample.Tcp - sample.BaseOrigin;
        sample.RadialDistance = polarOffset.Length();
        sample.PolarAngle =
            polarOffset.LengthSquared() > 0.000001f
                ? polarOffset.Angle()
                : 0f;

        if (previous != null)
        {
            sample.BaseVelocity =
                (sample.BaseMover - previous.BaseMover) / dt;
            sample.TcpVelocity = (sample.Tcp - previous.Tcp) / dt;
            sample.J2Velocity =
                Mathf.AngleDifference(previous.J2, sample.J2) / dt;
            sample.J3Velocity =
                Mathf.AngleDifference(previous.J3, sample.J3) / dt;
            sample.J4Velocity =
                Mathf.AngleDifference(previous.J4, sample.J4) / dt;
            sample.ToolAngularVelocity =
                Mathf.AngleDifference(
                    previous.ToolAngle,
                    sample.ToolAngle) / dt;
            sample.RadialVelocity =
                (sample.RadialDistance -
                 previous.RadialDistance) / dt;
            sample.TangentialVelocity =
                Mathf.Min(
                    sample.RadialDistance,
                    previous.RadialDistance) *
                Mathf.AngleDifference(
                    previous.PolarAngle,
                    sample.PolarAngle) / dt;
            sample.RadialStep =
                Mathf.Abs(
                    sample.RadialDistance -
                    previous.RadialDistance);
            sample.TangentialStep =
                Mathf.Min(
                    sample.RadialDistance,
                    previous.RadialDistance) *
                Mathf.Abs(Mathf.AngleDifference(
                    previous.PolarAngle,
                    sample.PolarAngle));
        }

        return sample;
    }

    private void OnProgressChanged(TransferProgressSnapshot snapshot)
    {
        _snapshot = snapshot;
        string key =
            $"{snapshot.CurrentSourceStepIndex}|" +
            $"{snapshot.ExecutionPhase}|{snapshot.PathPhase}|" +
            $"{snapshot.ActiveArm}|{snapshot.IsPaused}";
        if (key == _lastEventKey)
            return;

        _lastEventKey = key;
        if (_started)
            AddEvent("StateChanged");
    }

    private void AddEvent(string eventType)
    {
        if (_snapshot == null)
            return;

        TraceEvent traceEvent = new()
        {
            Event = eventType,
            Frame = _frame,
            TimeSeconds = _elapsed,
            Route = _snapshot.Route?.DisplayName ?? string.Empty,
            SourceStepIndex =
                _snapshot.CurrentSourceStepIndex,
            SourceStation = SourceStation(),
            TargetStepIndex = TargetStepIndex(),
            TargetStation = TargetStation(),
            PathPhase = _snapshot.PathPhase.ToString(),
            ExecutionPhase =
                _snapshot.ExecutionPhase.ToString(),
            ActiveArm = _snapshot.ActiveArm.ToString(),
            ArrivalProgress = _snapshot.ArrivalProgress,
            IsPaused = _snapshot.IsPaused,
            Diagnostic = _snapshot.Diagnostic ?? string.Empty,
            Arm1J2Degrees =
                Mathf.RadToDeg(_controller.Arm1Joint2.Rotation),
            Arm1J3Degrees =
                Mathf.RadToDeg(_controller.Arm1Joint3.Rotation),
            Arm1J4Degrees =
                Mathf.RadToDeg(_controller.Arm1Joint4.Rotation),
            Arm2J2Degrees =
                Mathf.RadToDeg(_controller.Arm2Joint2.Rotation),
            Arm2J3Degrees =
                Mathf.RadToDeg(_controller.Arm2Joint3.Rotation),
            Arm2J4Degrees =
                Mathf.RadToDeg(_controller.Arm2Joint4.Rotation)
        };
        _events.Add(traceEvent);
    }

    private string SourceStation()
    {
        if (_snapshot?.Route?.Steps == null)
            return string.Empty;
        int index = _snapshot.CurrentSourceStepIndex;
        return index >= 0 && index < _snapshot.Route.Steps.Count
            ? _snapshot.Route.Steps[index].Station.ToString()
            : string.Empty;
    }

    private int TargetStepIndex()
    {
        if (_snapshot?.Route?.Steps == null)
            return -1;
        int index = _snapshot.CurrentSourceStepIndex + 1;
        return index < _snapshot.Route.Steps.Count ? index : -1;
    }

    private string TargetStation()
    {
        int index = TargetStepIndex();
        return index >= 0
            ? _snapshot.Route.Steps[index].Station.ToString()
            : string.Empty;
    }

    private void WriteCsvHeader()
    {
        StringBuilder line = new();
        line.Append(
            "time_s,frame,delta_s,route,source_step_index," +
            "source_station,target_step_index,target_station," +
            "path_phase,execution_phase,active_arm,arrival_progress," +
            "is_running,is_paused,wafer_x,wafer_y," +
            "wafer_rotation_deg,wafer_to_arm1_tcp," +
            "wafer_to_arm2_tcp");
        AppendArmHeader(line, "arm1");
        AppendArmHeader(line, "arm2");
        _csv.WriteLine(line);
    }

    private static void AppendArmHeader(StringBuilder line, string prefix)
    {
        string[] fields =
        {
            "commanded",
            "base_mover_x", "base_mover_y",
            "base_origin_x", "base_origin_y",
            "base_velocity_x", "base_velocity_y", "base_speed",
            "j2_raw_deg", "j3_raw_deg", "j4_raw_deg",
            "j2_wrapped_deg", "j3_wrapped_deg", "j4_wrapped_deg",
            "j2_velocity_deg_s", "j3_velocity_deg_s",
            "j4_velocity_deg_s",
            "bend_magnitude_deg",
            "joint2_x", "joint2_y", "joint3_x", "joint3_y",
            "joint4_x", "joint4_y",
            "link1_measured", "link2_measured",
            "end_effector_x", "end_effector_y",
            "tool_angle_deg", "tool_angular_velocity_deg_s",
            "tcp_x", "tcp_y", "tcp_velocity_x", "tcp_velocity_y",
            "tcp_speed",
            "wrist_x", "wrist_y", "wrist_distance",
            "signed_wrist_distance", "wrist_side_sign",
            "topology_region", "topology_valid",
            "wrist_joint_residual",
            "radial_distance", "polar_angle_deg",
            "radial_velocity", "tangential_velocity",
            "radial_step", "tangential_step",
            "radial_and_tangential_same_frame"
        };
        foreach (string field in fields)
            line.Append(',').Append(prefix).Append('_').Append(field);
    }

    private void WriteCsvRow(ArmFrame arm1, ArmFrame arm2, float dt)
    {
        Vector2 wafer = _controller.Wafer.GlobalPosition;
        StringBuilder line = new();
        Add(line, _elapsed);
        Add(line, _frame);
        Add(line, dt);
        Add(line, _snapshot.Route?.DisplayName ?? string.Empty);
        Add(line, _snapshot.CurrentSourceStepIndex);
        Add(line, SourceStation());
        Add(line, TargetStepIndex());
        Add(line, TargetStation());
        Add(line, _snapshot.PathPhase.ToString());
        Add(line, _snapshot.ExecutionPhase.ToString());
        Add(line, _snapshot.ActiveArm.ToString());
        Add(line, _snapshot.ArrivalProgress);
        Add(line, _snapshot.IsRunning);
        Add(line, _snapshot.IsPaused);
        Add(line, wafer.X);
        Add(line, wafer.Y);
        Add(line, Mathf.RadToDeg(_controller.Wafer.GlobalRotation));
        Add(line, wafer.DistanceTo(arm1.Tcp));
        Add(line, wafer.DistanceTo(arm2.Tcp));
        AppendArm(
            line,
            arm1,
            _snapshot.ActiveArm == TransferArmId.Arm1 ||
            _snapshot.ExecutionPhase ==
            TransferExecutionPhase.ReturnToGlobalDefault);
        AppendArm(
            line,
            arm2,
            _snapshot.ActiveArm == TransferArmId.Arm2);
        _csv.WriteLine(line);
    }

    private void AppendArm(
        StringBuilder line,
        ArmFrame arm,
        bool commanded)
    {
        Add(line, commanded);
        Add(line, arm.BaseMover.X);
        Add(line, arm.BaseMover.Y);
        Add(line, arm.BaseOrigin.X);
        Add(line, arm.BaseOrigin.Y);
        Add(line, arm.BaseVelocity.X);
        Add(line, arm.BaseVelocity.Y);
        Add(line, arm.BaseVelocity.Length());
        Add(line, Mathf.RadToDeg(arm.J2));
        Add(line, Mathf.RadToDeg(arm.J3));
        Add(line, Mathf.RadToDeg(arm.J4));
        Add(line, Mathf.RadToDeg(arm.J2Wrapped));
        Add(line, Mathf.RadToDeg(arm.J3Wrapped));
        Add(line, Mathf.RadToDeg(arm.J4Wrapped));
        Add(line, Mathf.RadToDeg(arm.J2Velocity));
        Add(line, Mathf.RadToDeg(arm.J3Velocity));
        Add(line, Mathf.RadToDeg(arm.J4Velocity));
        Add(line, Mathf.RadToDeg(arm.BendMagnitude));
        Add(line, arm.Joint2Position.X);
        Add(line, arm.Joint2Position.Y);
        Add(line, arm.Joint3Position.X);
        Add(line, arm.Joint3Position.Y);
        Add(line, arm.Joint4Position.X);
        Add(line, arm.Joint4Position.Y);
        Add(line, arm.Link1Measured);
        Add(line, arm.Link2Measured);
        Add(line, arm.EndEffector.X);
        Add(line, arm.EndEffector.Y);
        Add(line, Mathf.RadToDeg(arm.ToolAngle));
        Add(line, Mathf.RadToDeg(arm.ToolAngularVelocity));
        Add(line, arm.Tcp.X);
        Add(line, arm.Tcp.Y);
        Add(line, arm.TcpVelocity.X);
        Add(line, arm.TcpVelocity.Y);
        Add(line, arm.TcpVelocity.Length());
        Add(line, arm.Wrist.X);
        Add(line, arm.Wrist.Y);
        Add(line, arm.WristDistance);
        Add(line, arm.SignedWristDistance);
        Add(line, SideSign(arm.TopologyRegion));
        Add(line, arm.TopologyRegion.ToString());
        Add(line, arm.TopologyValid);
        Add(line, arm.WristJointResidual);
        Add(line, arm.RadialDistance);
        Add(line, Mathf.RadToDeg(arm.PolarAngle));
        Add(line, arm.RadialVelocity);
        Add(line, arm.TangentialVelocity);
        Add(line, arm.RadialStep);
        Add(line, arm.TangentialStep);
        Add(
            line,
            arm.RadialStep >
            _controller.Arm2PolarInterlockTolerance &&
            arm.TangentialStep >
            _controller.Arm2PolarInterlockTolerance);
    }

    private static int SideSign(TransferWristTopologyRegion region)
    {
        return region switch
        {
            TransferWristTopologyRegion.Rear => -1,
            TransferWristTopologyRegion.Front => 1,
            _ => 0
        };
    }

    private static void Add(
        StringBuilder line,
        string value)
    {
        if (line.Length > 0)
            line.Append(',');
        line.Append('"')
            .Append((value ?? string.Empty).Replace("\"", "\"\""))
            .Append('"');
    }

    private static void Add(StringBuilder line, bool value)
    {
        Add(line, value ? "true" : "false");
    }

    private static void Add(StringBuilder line, int value)
    {
        Add(line, value.ToString(CultureInfo.InvariantCulture));
    }

    private static void Add(StringBuilder line, double value)
    {
        Add(
            line,
            value.ToString("F6", CultureInfo.InvariantCulture));
    }

    private static void Add(StringBuilder line, float value)
    {
        Add(
            line,
            float.IsFinite(value)
                ? value.ToString("F6", CultureInfo.InvariantCulture)
                : value.ToString(CultureInfo.InvariantCulture));
    }

    private void Finish(bool success, string message)
    {
        if (_finished)
            return;
        _finished = true;

        try
        {
            _csv?.Flush();
            _csv?.Dispose();
            _csv = null;
            if (!string.IsNullOrEmpty(_absoluteReportDirectory))
            {
                WriteEvents();
                WriteMetadata(success, message);
                WriteAnalysis(success, message);
            }
        }
        catch (Exception exception)
        {
            success = false;
            message += $" Report write failed: {exception.Message}";
        }

        string prefix = success ? "PASS" : "FAIL";
        GD.Print(
            $"[ArmMotionTrace] {prefix}: {message} " +
            $"frames={_frame}, elapsed={_elapsed:F3}s, " +
            $"reports={_absoluteReportDirectory}");
        if (QuitWhenComplete)
            GetTree().Quit(success ? 0 : 1);
    }

    private void WriteEvents()
    {
        JsonSerializerOptions options = new()
        {
            WriteIndented = true
        };
        File.WriteAllText(
            Path.Combine(
                _absoluteReportDirectory,
                "arm_motion_events.json"),
            JsonSerializer.Serialize(_events, options),
            new UTF8Encoding(false));
    }

    private void WriteMetadata(bool success, string message)
    {
        var metadata = new
        {
            success,
            message,
            startedAt = _startedAt,
            finishedAt = DateTimeOffset.Now,
            fixedProcessFrames = _frame,
            simulationSeconds = _elapsed,
            route = _snapshot?.Route?.DisplayName ?? string.Empty,
            routeKind =
                _snapshot?.Route?.RouteKind.ToString() ?? string.Empty,
            sourceScene =
                "res://PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn",
            tracerScene =
                "res://Tests/Diagnostics/ArmMotionTrace/" +
                "transfer_mask_arm_motion_trace.tscn",
            productionWritesPerformedByTracer = false
        };
        File.WriteAllText(
            Path.Combine(
                _absoluteReportDirectory,
                "run_metadata.json"),
            JsonSerializer.Serialize(
                metadata,
                new JsonSerializerOptions { WriteIndented = true }),
            new UTF8Encoding(false));
    }

    private void WriteAnalysis(bool success, string message)
    {
        StringBuilder report = new();
        report.AppendLine("# Arm1 / Arm2 实时运动差异分析");
        report.AppendLine();
        report.AppendLine("## 运行结论");
        report.AppendLine();
        report.Append("- 结果：")
            .Append(success ? "通过" : "失败")
            .Append("。")
            .AppendLine();
        report.Append("- 说明：").Append(message).AppendLine();
        report.Append("- 路线：")
            .Append(_snapshot?.Route?.DisplayName ?? string.Empty)
            .AppendLine("。");
        report.Append("- 采样：")
            .Append(_frame)
            .Append(" 帧，仿真时间 ")
            .Append(_elapsed.ToString("F3", CultureInfo.InvariantCulture))
            .AppendLine(" s。");
        report.AppendLine(
            "- “通过”只表示完整路线成功采样并生成报告，" +
            "不等同于机械碰撞或奇异位安全认证。");
        report.AppendLine(
            "- 探针只读取生产节点，并通过既有公开命令驱动路线；" +
            "没有写入基座、关节、Mask 或状态机属性。");
        report.AppendLine();

        report.AppendLine("## 数学口径");
        report.AppendLine();
        report.AppendLine(
            "真实腕点和带符号腕点侧向按下式逐帧计算：");
        report.AppendLine();
        report.AppendLine(
            "\\[\\mathbf W=\\mathbf P_{TCP}-\\mathbf R(\\phi)" +
            "\\mathbf t\\]");
        report.AppendLine();
        report.AppendLine(
            "\\[d_w=\\|\\mathbf W-\\mathbf B\\|,\\qquad " +
            "s_w=(\\mathbf W-\\mathbf B)\\cdot\\mathbf e_\\phi\\]");
        report.AppendLine();
        report.AppendLine(
            "`s_w<0` 为 Rear，`s_w>0` 为 Front；" +
            "内半径小于 Profile 的奇异余量时只记录为 Singular 标记。");
        report.AppendLine();

        report.AppendLine("## 配置语义对比");
        report.AppendLine();
        report.AppendLine(
            "| 项目 | Arm1 | Arm2 |");
        report.AppendLine("|---|---:|---:|");
        report.Append("| 基座职责 | A—B 轴移动 | 腔室中心固定 |")
            .AppendLine();
        report.Append("| Action Zero TargetBend | ")
            .Append(F(_controller.Arm1ActionZeroTargetBendDegrees))
            .Append("° | ")
            .Append(F(_controller.Arm2ActionZeroTargetBendDegrees))
            .AppendLine("° |");
        report.Append("| BendSign | ")
            .Append(_controller.Arm1ActionZeroBendSign)
            .Append(" | ")
            .Append(_controller.Arm2ActionZeroBendSign)
            .AppendLine(" |");
        report.Append("| 期望 WristSide | ")
            .Append(_controller.Arm1ActionZeroExpectedWristSide)
            .Append(" | ")
            .Append(_controller.Arm2ActionZeroExpectedWristSide)
            .AppendLine(" |");
        report.Append("| Action Zero 带符号腕点距离 | ")
            .Append(F(_controller.Arm1ActionZeroSignedWristDistance))
            .Append(" px | ")
            .Append(F(_controller.Arm2ActionZeroSignedWristDistance))
            .AppendLine(" px |");
        report.Append("| 基准连杆 L1 / L2 | ")
            .Append(F(_controller.Link1Length))
            .Append(" / ")
            .Append(F(_controller.Link2Length))
            .Append(" px | ")
            .Append(F(_controller.Link1Length))
            .Append(" / ")
            .Append(F(_controller.Link2Length))
            .AppendLine(" px |");
        report.AppendLine();

        report.AppendLine("## 实测汇总");
        report.AppendLine();
        report.AppendLine("| 指标 | Arm1 | Arm2 |");
        report.AppendLine("|---|---:|---:|");
        AddMetric(
            report,
            "被命令帧数",
            _arm1.CommandedFrames,
            _arm2.CommandedFrames,
            " 帧");
        AddMetric(
            report,
            "基座累计位移",
            _arm1.BaseTravel,
            _arm2.BaseTravel,
            " px");
        AddMetric(
            report,
            "TCP 路径长度",
            _arm1.TcpTravel,
            _arm2.TcpTravel,
            " px");
        AddMetric(
            report,
            "J2 累计角行程",
            _arm1.J2TravelDegrees,
            _arm2.J2TravelDegrees,
            "°");
        AddMetric(
            report,
            "J3 累计角行程",
            _arm1.J3TravelDegrees,
            _arm2.J3TravelDegrees,
            "°");
        AddMetric(
            report,
            "J4 累计角行程",
            _arm1.J4TravelDegrees,
            _arm2.J4TravelDegrees,
            "°");
        AddMetric(
            report,
            "最大单帧关节步长",
            _arm1.MaxJointStepDegrees,
            _arm2.MaxJointStepDegrees,
            "°");
        AddMetric(
            report,
            "最大单帧原始关节步长（不做角度 Wrap）",
            _arm1.MaxRawJointStepDegrees,
            _arm2.MaxRawJointStepDegrees,
            "°");
        AddMetric(
            report,
            "最大 TCP 速度",
            _arm1.MaxTcpSpeed,
            _arm2.MaxTcpSpeed,
            " px/s");
        AddMetric(
            report,
            "最大基座速度",
            _arm1.MaxBaseSpeed,
            _arm2.MaxBaseSpeed,
            " px/s");
        AddRangeMetric(
            report,
            "J3 折弯范围",
            Mathf.RadToDeg(_arm1.MinBend),
            Mathf.RadToDeg(_arm1.MaxBend),
            Mathf.RadToDeg(_arm2.MinBend),
            Mathf.RadToDeg(_arm2.MaxBend),
            "°");
        AddRangeMetric(
            report,
            "腕点距离范围",
            _arm1.MinWristDistance,
            _arm1.MaxWristDistance,
            _arm2.MinWristDistance,
            _arm2.MaxWristDistance,
            " px");
        AddRangeMetric(
            report,
            "带符号腕点距离范围",
            _arm1.MinSignedWristDistance,
            _arm1.MaxSignedWristDistance,
            _arm2.MinSignedWristDistance,
            _arm2.MaxSignedWristDistance,
            " px");
        AddMetric(
            report,
            "非命令期关节累计漂移",
            _arm1.InactiveJointTravelDegrees,
            _arm2.InactiveJointTravelDegrees,
            "°");
        AddMetric(
            report,
            "非命令期基座累计漂移",
            _arm1.InactiveBaseTravel,
            _arm2.InactiveBaseTravel,
            " px");
        AddMetric(
            report,
            "径向和切向同帧变化",
            _arm1.SimultaneousPolarFrames,
            _arm2.SimultaneousPolarFrames,
            " 帧");
        AddMetric(
            report,
            "腕点拓扑区域切换",
            _arm1.TopologyTransitions,
            _arm2.TopologyTransitions,
            " 次");
        AddMetric(
            report,
            "Front / Rear 实际侧别跨越",
            _arm1.TopologyCrossings,
            _arm2.TopologyCrossings,
            " 次");
        report.AppendLine();

        report.AppendLine("## Arm2 分阶段 TCP 速度");
        report.AppendLine();
        report.AppendLine(
            "局部取放阶段采用共享 `110 px/s` 弧长速度与 `0.08 s` " +
            "加减速；HomeTransfer 是独立的 J2-only 回转，不属于该末端巡航速度。");
        report.AppendLine();
        report.AppendLine("| 阶段 | 运动帧 | 平均速度 | 峰值速度 |");
        report.AppendLine("|---|---:|---:|---:|");
        foreach (TransferExecutionPhase phase in new[]
                 {
                     TransferExecutionPhase.ExtendToPick,
                     TransferExecutionPhase.RetractFromPick,
                     TransferExecutionPhase.HomeTransfer,
                     TransferExecutionPhase.ExtendToPlace,
                     TransferExecutionPhase.RetractFromPlace
                 })
        {
            PhaseSpeedStats speed = _arm2.SpeedFor(phase);
            report.Append("| ").Append(phase).Append(" | ")
                .Append(speed.MovingFrames).Append(" | ")
                .Append(F(speed.AverageSpeed)).Append(" px/s | ")
                .Append(F(speed.MaxSpeed)).AppendLine(" px/s |");
        }
        report.AppendLine();

        report.AppendLine("## 腕点拓扑分布");
        report.AppendLine();
        report.AppendLine("| 区域 | Arm1 帧数 | Arm2 帧数 |");
        report.AppendLine("|---|---:|---:|");
        foreach (TransferWristTopologyRegion region in
                 Enum.GetValues<TransferWristTopologyRegion>())
        {
            report.Append("| ").Append(region).Append(" | ")
                .Append(_arm1.RegionFrames(region))
                .Append(" | ")
                .Append(_arm2.RegionFrames(region))
                .AppendLine(" |");
        }
        report.AppendLine();

        report.AppendLine("## 自动差异分析");
        report.AppendLine();
        report.Append("- Arm1 基座累计移动 ")
            .Append(F(_arm1.BaseTravel))
            .Append(" px；Arm2 为 ")
            .Append(F(_arm2.BaseTravel))
            .AppendLine(
                " px。该差异验证了移动 EFEM 基座与固定腔室基座的职责分离。");
        report.Append("- Arm1 / Arm2 的 Action Zero 分别为 ")
            .Append(F(_controller.Arm1ActionZeroTargetBendDegrees))
            .Append("° ")
            .Append(_controller.Arm1ActionZeroExpectedWristSide)
            .Append(" 与 ")
            .Append(F(_controller.Arm2ActionZeroTargetBendDegrees))
            .Append("° ")
            .Append(_controller.Arm2ActionZeroExpectedWristSide)
            .AppendLine(
                "；两臂使用同一共享 Profile，生产兼容覆盖已退出数据流。");
        report.Append("- Arm2 径向与切向同帧超过阈值的采样为 ")
            .Append(_arm2.SimultaneousPolarFrames)
            .AppendLine(
                " 帧；0 表示本次完整循环满足径向/回转互锁。");
        report.Append("- 非命令期累计关节漂移：Arm1 ")
            .Append(F(_arm1.InactiveJointTravelDegrees))
            .Append("°，Arm2 ")
            .Append(F(_arm2.InactiveJointTravelDegrees))
            .AppendLine(
                "°。统计已排除活动臂切换边界帧；显著非零才意味着" +
                "待机臂仍可能被其他阶段写入。");
        report.Append("- Arm1 与 Arm2 的 TCP 路径长度分别为 ")
            .Append(F(_arm1.TcpTravel))
            .Append(" px 和 ")
            .Append(F(_arm2.TcpTravel))
            .AppendLine(
                " px；差值来自服务工位、基座自由度和路径分段语义，不等同于机械结构差异。");
        report.AppendLine();

        report.AppendLine("## 风险标记");
        report.AppendLine();
        report.Append("- Arm1 最小腕点距离为 ")
            .Append(F(_arm1.MinWristDistance))
            .Append(" px，Singular 标记 ")
            .Append(_arm1.RegionFrames(
                TransferWristTopologyRegion.Singular))
            .Append(" 帧，Front 标记 ")
            .Append(_arm1.RegionFrames(
                TransferWristTopologyRegion.Front))
            .AppendLine(
                " 帧。它说明当前局部路径经过接近完全折叠的腕点零半径邻域，" +
                "并发生 Rear/Front 拓扑变化；这是后续运动学审计的高优先级风险，" +
                "本跟踪任务不修改该路径。");
        report.Append("- Arm2 最小腕点距离为 ")
            .Append(F(_arm2.MinWristDistance))
            .Append(" px，Singular/Lateral 合计 ")
            .Append(
                _arm2.RegionFrames(
                    TransferWristTopologyRegion.Singular) +
                _arm2.RegionFrames(
                    TransferWristTopologyRegion.Lateral))
            .Append(" 帧；");
        report.Append("本轮按计划主动完成 ")
            .Append(_arm2.TopologyCrossings)
            .AppendLine(
                " 次 Front / Rear 侧别跨越。完全折叠邻域是显式 " +
                "1:-2:1 原始关节空间事件，不调用 IK；取片或放片后沿" +
                "同一路径反向回到 Rear，再由 J2-only HomeTransfer 换向。");
        report.Append("- Arm1 最大单帧关节步长 ")
            .Append(F(_arm1.MaxJointStepDegrees))
            .Append("°，Arm2 为 ")
            .Append(F(_arm2.MaxJointStepDegrees))
            .AppendLine(
                "°。该差异需与 Arm1 奇异邻域和更复杂的工位局部路径联合解释，" +
                "不能仅归因于机械臂结构。");
        report.Append("- Arm1 的径向/切向同帧计数来自其 " +
                          "Radial/Transition/Inline 混合路径，仅作比较；")
            .AppendLine(
                "生产中的刚性互锁验收对象是 Arm2 极坐标运动。");
        report.AppendLine();

        report.AppendLine("## 文件解释");
        report.AppendLine();
        report.AppendLine(
            "- `arm_motion_trace.csv`：逐帧完整数值，可用于 Python、Excel 或绘图分析。");
        report.AppendLine(
            "- `arm_motion_events.json`：步骤、阶段、活动机械臂和暂停状态的事件边界。");
        report.AppendLine(
            "- `run_metadata.json`：运行入口、时间、帧数和只读声明。");
        report.AppendLine(
            "- 本文件：从本次真实采样自动生成的差异汇总。");

        File.WriteAllText(
            Path.Combine(
                _absoluteReportDirectory,
                "arm_motion_comparison.md"),
            report.ToString(),
            new UTF8Encoding(false));
    }

    private static void AddMetric(
        StringBuilder report,
        string name,
        double arm1,
        double arm2,
        string unit)
    {
        report.Append("| ").Append(name).Append(" | ")
            .Append(F(arm1)).Append(unit).Append(" | ")
            .Append(F(arm2)).Append(unit).AppendLine(" |");
    }

    private static void AddRangeMetric(
        StringBuilder report,
        string name,
        double arm1Min,
        double arm1Max,
        double arm2Min,
        double arm2Max,
        string unit)
    {
        report.Append("| ").Append(name).Append(" | ")
            .Append(F(arm1Min)).Append("～").Append(F(arm1Max))
            .Append(unit).Append(" | ")
            .Append(F(arm2Min)).Append("～").Append(F(arm2Max))
            .Append(unit).AppendLine(" |");
    }

    private static string F(double value)
    {
        return double.IsFinite(value)
            ? value.ToString("F3", CultureInfo.InvariantCulture)
            : value.ToString(CultureInfo.InvariantCulture);
    }

    private sealed class ArmFrame
    {
        public TransferArmId Arm;
        public Vector2 BaseMover;
        public Vector2 BaseOrigin;
        public Vector2 BaseVelocity;
        public Vector2 Joint2Position;
        public Vector2 Joint3Position;
        public Vector2 Joint4Position;
        public float J2;
        public float J3;
        public float J4;
        public float J2Wrapped;
        public float J3Wrapped;
        public float J4Wrapped;
        public float J2Velocity;
        public float J3Velocity;
        public float J4Velocity;
        public float BendMagnitude;
        public float Link1Measured;
        public float Link2Measured;
        public Vector2 EndEffector;
        public float ToolAngle;
        public float ToolAngularVelocity;
        public Vector2 Tcp;
        public Vector2 TcpVelocity;
        public Vector2 Wrist;
        public float WristDistance;
        public float SignedWristDistance;
        public bool TopologyValid;
        public string TopologyError = string.Empty;
        public TransferWristTopologyRegion TopologyRegion;
        public float WristJointResidual;
        public float RadialDistance;
        public float PolarAngle;
        public float RadialVelocity;
        public float TangentialVelocity;
        public float RadialStep;
        public float TangentialStep;
    }

    private sealed class PhaseSpeedStats
    {
        public int MovingFrames { get; private set; }
        public double MaxSpeed { get; private set; }
        public double AverageSpeed =>
            MovingFrames > 0 ? _speedSum / MovingFrames : 0d;

        private double _speedSum;

        public void Observe(double speed)
        {
            if (!double.IsFinite(speed) || speed <= 0.01d)
                return;

            MovingFrames++;
            _speedSum += speed;
            MaxSpeed = Math.Max(MaxSpeed, speed);
        }
    }

    private sealed class ArmAggregate
    {
        private readonly Dictionary<TransferWristTopologyRegion, int>
            _regionFrames = new();
        private readonly Dictionary<TransferExecutionPhase, PhaseSpeedStats>
            _phaseSpeeds = new();
        private ArmFrame _previous;
        private bool _previousCommanded;

        public string Name { get; }
        public int Frames { get; private set; }
        public int CommandedFrames { get; private set; }
        public double BaseTravel { get; private set; }
        public double TcpTravel { get; private set; }
        public double J2TravelDegrees { get; private set; }
        public double J3TravelDegrees { get; private set; }
        public double J4TravelDegrees { get; private set; }
        public double InactiveJointTravelDegrees { get; private set; }
        public double InactiveBaseTravel { get; private set; }
        public double MaxJointStepDegrees { get; private set; }
        public double MaxRawJointStepDegrees { get; private set; }
        public double MaxTcpSpeed { get; private set; }
        public double MaxBaseSpeed { get; private set; }
        public double MinBend { get; private set; } =
            double.PositiveInfinity;
        public double MaxBend { get; private set; } =
            double.NegativeInfinity;
        public double MinWristDistance { get; private set; } =
            double.PositiveInfinity;
        public double MaxWristDistance { get; private set; } =
            double.NegativeInfinity;
        public double MinSignedWristDistance { get; private set; } =
            double.PositiveInfinity;
        public double MaxSignedWristDistance { get; private set; } =
            double.NegativeInfinity;
        public int SimultaneousPolarFrames { get; private set; }
        public int TopologyTransitions { get; private set; }
        public int TopologyCrossings { get; private set; }
        private int _lastDefinedTopologySide;

        public ArmAggregate(string name)
        {
            Name = name;
            foreach (TransferWristTopologyRegion region in
                     Enum.GetValues<TransferWristTopologyRegion>())
            {
                _regionFrames[region] = 0;
            }
        }

        public void Observe(
            ArmFrame sample,
            bool commanded,
            TransferExecutionPhase phase,
            bool paused,
            float dt)
        {
            Frames++;
            if (commanded)
                CommandedFrames++;
            _regionFrames[sample.TopologyRegion]++;
            int topologySide = sample.TopologyRegion switch
            {
                TransferWristTopologyRegion.Rear => -1,
                TransferWristTopologyRegion.Front => 1,
                _ => 0
            };
            if (topologySide != 0)
            {
                if (_lastDefinedTopologySide != 0 &&
                    topologySide != _lastDefinedTopologySide)
                {
                    TopologyCrossings++;
                }

                _lastDefinedTopologySide = topologySide;
            }
            MinBend = Math.Min(MinBend, sample.BendMagnitude);
            MaxBend = Math.Max(MaxBend, sample.BendMagnitude);
            MinWristDistance =
                Math.Min(MinWristDistance, sample.WristDistance);
            MaxWristDistance =
                Math.Max(MaxWristDistance, sample.WristDistance);
            MinSignedWristDistance =
                Math.Min(
                    MinSignedWristDistance,
                    sample.SignedWristDistance);
            MaxSignedWristDistance =
                Math.Max(
                    MaxSignedWristDistance,
                    sample.SignedWristDistance);
            MaxTcpSpeed =
                Math.Max(MaxTcpSpeed, sample.TcpVelocity.Length());
            MaxBaseSpeed =
                Math.Max(MaxBaseSpeed, sample.BaseVelocity.Length());
            if (commanded && !paused)
            {
                if (!_phaseSpeeds.TryGetValue(
                        phase,
                        out PhaseSpeedStats speed))
                {
                    speed = new PhaseSpeedStats();
                    _phaseSpeeds.Add(phase, speed);
                }
                speed.Observe(sample.TcpVelocity.Length());
            }
            if (sample.RadialStep > 0.05f &&
                sample.TangentialStep > 0.05f)
            {
                SimultaneousPolarFrames++;
            }

            if (_previous != null)
            {
                double baseStep =
                    sample.BaseMover.DistanceTo(_previous.BaseMover);
                double tcpStep = sample.Tcp.DistanceTo(_previous.Tcp);
                double j2Step = Mathf.RadToDeg(Mathf.Abs(
                    Mathf.AngleDifference(_previous.J2, sample.J2)));
                double j3Step = Mathf.RadToDeg(Mathf.Abs(
                    Mathf.AngleDifference(_previous.J3, sample.J3)));
                double j4Step = Mathf.RadToDeg(Mathf.Abs(
                    Mathf.AngleDifference(_previous.J4, sample.J4)));
                double rawJ2Step = Mathf.RadToDeg(Mathf.Abs(
                    sample.J2 - _previous.J2));
                double rawJ3Step = Mathf.RadToDeg(Mathf.Abs(
                    sample.J3 - _previous.J3));
                double rawJ4Step = Mathf.RadToDeg(Mathf.Abs(
                    sample.J4 - _previous.J4));
                BaseTravel += baseStep;
                TcpTravel += tcpStep;
                J2TravelDegrees += j2Step;
                J3TravelDegrees += j3Step;
                J4TravelDegrees += j4Step;
                MaxJointStepDegrees =
                    Math.Max(
                        MaxJointStepDegrees,
                        Math.Max(j2Step, Math.Max(j3Step, j4Step)));
                MaxRawJointStepDegrees =
                    Math.Max(
                        MaxRawJointStepDegrees,
                        Math.Max(
                            rawJ2Step,
                            Math.Max(rawJ3Step, rawJ4Step)));
                if (_previous.TopologyRegion != sample.TopologyRegion)
                    TopologyTransitions++;
                if (!commanded && !_previousCommanded)
                {
                    InactiveBaseTravel += baseStep;
                    InactiveJointTravelDegrees +=
                        j2Step + j3Step + j4Step;
                }
            }

            _previous = sample;
            _previousCommanded = commanded;
        }

        public int RegionFrames(TransferWristTopologyRegion region)
        {
            return _regionFrames.TryGetValue(region, out int frames)
                ? frames
                : 0;
        }

        public PhaseSpeedStats SpeedFor(TransferExecutionPhase phase)
        {
            return _phaseSpeeds.TryGetValue(
                phase,
                out PhaseSpeedStats speed)
                ? speed
                : new PhaseSpeedStats();
        }
    }

    private sealed class TraceEvent
    {
        public string Event { get; set; } = string.Empty;
        public int Frame { get; set; }
        public double TimeSeconds { get; set; }
        public string Route { get; set; } = string.Empty;
        public int SourceStepIndex { get; set; }
        public string SourceStation { get; set; } = string.Empty;
        public int TargetStepIndex { get; set; }
        public string TargetStation { get; set; } = string.Empty;
        public string PathPhase { get; set; } = string.Empty;
        public string ExecutionPhase { get; set; } = string.Empty;
        public string ActiveArm { get; set; } = string.Empty;
        public float ArrivalProgress { get; set; }
        public bool IsPaused { get; set; }
        public string Diagnostic { get; set; } = string.Empty;
        public float Arm1J2Degrees { get; set; }
        public float Arm1J3Degrees { get; set; }
        public float Arm1J4Degrees { get; set; }
        public float Arm2J2Degrees { get; set; }
        public float Arm2J3Degrees { get; set; }
        public float Arm2J4Degrees { get; set; }
    }
}
