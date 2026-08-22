# 类与方法索引

> [代码事实] Git HEAD `c018426147a37a41c68347e378edeff76e2b37d2`；内容基于审计结束时的最终工作区，包含核心 C# 的全部 public/private/static/instance 方法。

## TransferMaskArmMotionTrace.cs

### `TransferMaskArmMotionTrace`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 49 | `public override void _Ready()` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 66 | `public override void _ExitTree()` | [代码事实] 实现 `_ExitTree` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 74 | `public override void _Process(double delta)` | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 132 | `private void BeginTrace()` | [代码事实] 实现 `BeginTrace` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 175 | `private int FindRoute(TransferRouteKind kind)` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 186 | `private void DriveFullCycle()` | [代码事实] 实现 `DriveFullCycle` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 207 | `private ArmFrame CaptureArm( TransferArmId arm, Node2D baseMover, Node2D baseOrigin, Node2D joint2, Node2D joint3, Node2D joint4, Node2D endEffector, ArmFrame previous, float dt)` | [代码事实] 实现 `CaptureArm` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 334 | `private void OnProgressChanged(TransferProgressSnapshot snapshot)` | [代码事实] 响应 Signal、按钮或状态变化回调并更新控制状态。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 349 | `private void AddEvent(string eventType)` | [代码事实] 实现 `AddEvent` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 388 | `private string SourceStation()` | [代码事实] 实现 `SourceStation` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 398 | `private int TargetStepIndex()` | [代码事实] 实现 `TargetStepIndex` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 406 | `private string TargetStation()` | [代码事实] 实现 `TargetStation` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 414 | `private void WriteCsvHeader()` | [代码事实] 把诊断或运行结果序列化到输出介质。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 429 | `private static void AppendArmHeader(StringBuilder line, string prefix)` | [代码事实] 实现 `AppendArmHeader` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 462 | `private void WriteCsvRow(ArmFrame arm1, ArmFrame arm2, float dt)` | [代码事实] 把诊断或运行结果序列化到输出介质。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 498 | `private void AppendArm( StringBuilder line, ArmFrame arm, bool commanded)` | [代码事实] 实现 `AppendArm` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 560 | `private static int SideSign(TransferWristTopologyRegion region)` | [代码事实] 实现 `SideSign` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 570 | `private static void Add( StringBuilder line, string value)` | [代码事实] 实现 `Add` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 581 | `private static void Add(StringBuilder line, bool value)` | [代码事实] 实现 `Add` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 586 | `private static void Add(StringBuilder line, int value)` | [代码事实] 实现 `Add` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 591 | `private static void Add(StringBuilder line, double value)` | [代码事实] 实现 `Add` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 598 | `private static void Add(StringBuilder line, float value)` | [代码事实] 实现 `Add` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 607 | `private void Finish(bool success, string message)` | [代码事实] 实现 `Finish` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 640 | `private void WriteEvents()` | [代码事实] 把诊断或运行结果序列化到输出介质。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 654 | `private void WriteMetadata(bool success, string message)` | [代码事实] 把诊断或运行结果序列化到输出介质。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 684 | `private void WriteAnalysis(bool success, string message)` | [代码事实] 把诊断或运行结果序列化到输出介质。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 1009 | `private static void AddMetric( StringBuilder report, string name, double arm1, double arm2, string unit)` | [代码事实] 实现 `AddMetric` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 1021 | `private static void AddRangeMetric( StringBuilder report, string name, double arm1Min, double arm1Max, double arm2Min, double arm2Max, string unit)` | [代码事实] 实现 `AddRangeMetric` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 1037 | `private static string F(double value)` | [代码事实] 实现 `F` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |

### `ArmFrame`

- [代码事实] 无方法。

### `ArmAggregate`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 1123 | `public ArmAggregate(string name)` | [代码事实] 实现 `ArmAggregate` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 1133 | `public void Observe( ArmFrame sample, bool commanded, float dt)` | [代码事实] 实现 `Observe` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |
| 1228 | `public int RegionFrames(TransferWristTopologyRegion region)` | [代码事实] 实现 `RegionFrames` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskArmMotionTrace.cs.md) |

### `TraceEvent`

- [代码事实] 无方法。

## TransferMaskVisualCapture.cs

### `TransferMaskVisualCapture`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 31 | `public override void _Ready()` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 | [文件导读](files/TransferMaskVisualCapture.cs.md) |
| 58 | `public override void _ExitTree()` | [代码事实] 实现 `_ExitTree` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskVisualCapture.cs.md) |
| 64 | `public override void _Process(double delta)` | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 | [文件导读](files/TransferMaskVisualCapture.cs.md) |
| 226 | `private void OnProgressChanged(TransferProgressSnapshot snapshot)` | [代码事实] 响应 Signal、按钮或状态变化回调并更新控制状态。 | [文件导读](files/TransferMaskVisualCapture.cs.md) |
| 231 | `private bool Capture(string fileName)` | [代码事实] 实现 `Capture` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskVisualCapture.cs.md) |

### `CaptureStage`

- [代码事实] 无方法。

## StationProgressItem.cs

### `StationProgressItem`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 15 | `public void SetData( int stepIndex, TransferStationId station, TransferPathPhase phase, StationProgressState state, float progress)` | [代码事实] 更新配置或运行状态，并同步必要的派生显示/缓存。 | [文件导读](files/StationProgressItem.cs.md) |
| 35 | `public override void _Draw()` | [代码事实] 依据当前状态绘制路径、进度或诊断图形。 | [文件导读](files/StationProgressItem.cs.md) |
| 74 | `private void DrawCheck(Vector2 center, float radius, Color color)` | [代码事实] 把当前几何或状态绘制到 Canvas。 | [文件导读](files/StationProgressItem.cs.md) |
| 88 | `private static string PhaseName(TransferPathPhase phase)` | [代码事实] 实现 `PhaseName` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/StationProgressItem.cs.md) |
| 95 | `private static string StateName(StationProgressState state)` | [代码事实] 实现 `StateName` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/StationProgressItem.cs.md) |

## TransferActionZeroConstraint.cs

### `TransferActionZeroMetrics`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 12 | `public TransferActionZeroMetrics( Vector2 wristGlobal, float signedWristDistance, float wristRadius, float radialResidual, float geometricBendRadians, float jointBendRadians)` | [代码事实] 实现 `TransferActionZeroMetrics` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferActionZeroConstraint.cs.md) |

### `TransferActionZeroConstraint`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 33 | `public static bool TryValidate( PlanarArmGeometry geometry, Vector2 baseGlobal, Vector2 tcpGlobal, Vector2 toolDirection, float joint3, int expectedBendSign, float targetBendRadians, float bendToleranceRadians, TransferActionZeroWristSide expectedWristSide, float wristSideMargin, float radialTolerance, out TransferActionZeroMetrics metrics, out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferActionZeroConstraint.cs.md) |
| 188 | `private static float Cross(Vector2 a, Vector2 b)` | [代码事实] 实现 `Cross` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferActionZeroConstraint.cs.md) |
| 193 | `private static bool IsFinite(Vector2 value)` | [代码事实] 返回输入或当前状态是否满足指定谓词。 | [文件导读](files/TransferActionZeroConstraint.cs.md) |

## TransferArm1ActionZeroPlan.cs

### `TransferArm1ActionZeroPlan`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 16 | `private TransferArm1ActionZeroPlan( Vector2 sourceMover, Vector2 targetMover, float sourceJ2, float targetJ2, float fixedJ3, float fixedJ4, float duration)` | [代码事实] 实现 `TransferArm1ActionZeroPlan` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferArm1ActionZeroPlan.cs.md) |
| 37 | `public Vector2 SampleMover(float normalizedT)` | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 | [文件导读](files/TransferArm1ActionZeroPlan.cs.md) |
| 42 | `public PlanarJointPose SampleJoints(float normalizedT)` | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 | [文件导读](files/TransferArm1ActionZeroPlan.cs.md) |
| 51 | `public static bool TryCreate( Vector2 sourceMover, Vector2 targetMover, PlanarJointPose sourceActionZero, PlanarJointPose targetActionZero, PlanarJointPose canonicalReference, float jointTolerance, float baseAxisLength, float fullAxisDuration, float joint2Speed, out TransferArm1ActionZeroPlan plan, out string error)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferArm1ActionZeroPlan.cs.md) |
| 175 | `private static bool MatchesCanonical( float value, float canonical, float tolerance)` | [代码事实] 实现 `MatchesCanonical` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferArm1ActionZeroPlan.cs.md) |
| 183 | `private static bool IsFinite(Vector2 value)` | [代码事实] 返回输入或当前状态是否满足指定谓词。 | [文件导读](files/TransferArm1ActionZeroPlan.cs.md) |
| 188 | `private static bool IsFinite(PlanarJointPose pose)` | [代码事实] 返回输入或当前状态是否满足指定谓词。 | [文件导读](files/TransferArm1ActionZeroPlan.cs.md) |

## TransferArm2ActionZeroCalibration.cs

### `TransferArm2ActionZeroCalibration`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 14 | `private TransferArm2ActionZeroCalibration( Vector2 markerGlobal, float radius, float wristRadius, float signedWristDistance, float bendMagnitudeRadians, TransferActionZeroWristSide wristSide)` | [代码事实] 实现 `TransferArm2ActionZeroCalibration` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferArm2ActionZeroCalibration.cs.md) |
| 30 | `public static bool TryCreate( Vector2 baseGlobal, Vector2 actionZeroMarkerGlobal, PlanarArmGeometry geometry, int expectedBendSign, float targetBendRadians, float bendToleranceRadians, TransferActionZeroWristSide expectedWristSide, float wristSideMargin, float radialTolerance, out TransferArm2ActionZeroCalibration calibration, out string error)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferArm2ActionZeroCalibration.cs.md) |
| 112 | `public bool Matches( Vector2 baseGlobal, Vector2 actionZeroMarkerGlobal, float tolerance)` | [代码事实] 实现 `Matches` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferArm2ActionZeroCalibration.cs.md) |
| 131 | `private static bool IsFinite(Vector2 value)` | [代码事实] 返回输入或当前状态是否满足指定谓词。 | [文件导读](files/TransferArm2ActionZeroCalibration.cs.md) |

## TransferArm2FoldedHomeMotion.cs

### `TransferArm2FoldedHomeSegment`

- [代码事实] 无方法。

### `TransferArm2FoldedHomeSample`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 22 | `public TransferArm2FoldedHomeSample( TransferArm2FoldedHomeSegment segment, float segmentProgress, PlanarJointPose joints, Vector2 wristGlobal, Vector2 tcpGlobal, Vector2 toolDirection, float signedWristDistance, TransferWristTopologyRegion topology)` | [代码事实] 实现 `TransferArm2FoldedHomeSample` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferArm2FoldedHomeMotion.cs.md) |

### `TransferArm2FoldedHomeMotion`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 68 | `private TransferArm2FoldedHomeMotion( PlanarArmGeometry geometry, Vector2 baseGlobal, float sourceAngle, float targetAngle, float rotationAngleDelta, TransferJointSpaceRadialPath sourceFoldThrough, TransferJointSpaceRadialPath targetFrontToRearPath, ArcLengthMotionProfile sourceFoldProfile, ArcLengthMotionProfile rotationProfile, ArcLengthMotionProfile targetFoldProfile)` | [代码事实] 实现 `TransferArm2FoldedHomeMotion` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferArm2FoldedHomeMotion.cs.md) |
| 96 | `public static bool TryCreate( TransferActionZeroSolution frontActionZero, Vector2 baseGlobal, float sourceAngle, float targetAngle, float jointSpeedRadiansPerSecond, float rampDuration, TransferJointSpaceRadialSettings foldSettings, out TransferArm2FoldedHomeMotion motion, out string error)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferArm2FoldedHomeMotion.cs.md) |
| 120 | `public static bool TryCreate( TransferActionZeroSolution frontActionZero, Vector2 baseGlobal, float sourceAngle, float targetAngle, float jointSpeedRadiansPerSecond, float rampDuration, TransferJointSpaceRadialSettings foldSettings, PlanarJointPose? sourceReferenceJoints, out TransferArm2FoldedHomeMotion motion, out string error)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferArm2FoldedHomeMotion.cs.md) |
| 304 | `public TransferArm2FoldedHomeSample SampleAtElapsed(float elapsed)` | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 | [文件导读](files/TransferArm2FoldedHomeMotion.cs.md) |
| 346 | `private TransferArm2FoldedHomeSample FromPose( TransferArm2FoldedHomeSegment segment, float progress, PlanarJointPose joints, Vector2 direction)` | [代码事实] 在坐标、角度或表示形式之间转换。 | [文件导读](files/TransferArm2FoldedHomeMotion.cs.md) |
| 380 | `private static TransferArm2FoldedHomeSample FromRadial( TransferArm2FoldedHomeSegment segment, float progress, TransferJointSpaceRadialSample sample)` | [代码事实] 在坐标、角度或表示形式之间转换。 | [文件导读](files/TransferArm2FoldedHomeMotion.cs.md) |
| 396 | `private static PlanarJointPose RotatePose( PlanarJointPose pose, float rotation)` | [代码事实] 实现 `RotatePose` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferArm2FoldedHomeMotion.cs.md) |
| 406 | `private static PlanarJointPose UnwrapPoseNear( PlanarJointPose reference, PlanarJointPose pose)` | [代码事实] 实现 `UnwrapPoseNear` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferArm2FoldedHomeMotion.cs.md) |
| 422 | `private static float MaximumJointDifference( PlanarJointPose a, PlanarJointPose b)` | [代码事实] 实现 `MaximumJointDifference` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferArm2FoldedHomeMotion.cs.md) |
| 433 | `private static bool IsFinite(Vector2 value)` | [代码事实] 返回输入或当前状态是否满足指定谓词。 | [文件导读](files/TransferArm2FoldedHomeMotion.cs.md) |

## TransferBaseAxis.cs

### `TransferBaseAxis`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 19 | `private TransferBaseAxis(Vector2 dockA, Vector2 dockB, float tolerance)` | [代码事实] 实现 `TransferBaseAxis` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferBaseAxis.cs.md) |
| 28 | `public static bool TryCreate( Vector2 dockA, Vector2 dockB, float tolerance, out TransferBaseAxis axis, out string error)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferBaseAxis.cs.md) |
| 62 | `public bool MatchesCalibration(Vector2 dockA, Vector2 dockB)` | [代码事实] 实现 `MatchesCalibration` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferBaseAxis.cs.md) |
| 70 | `public bool TryResolveDock( Vector2 markerGlobal, out float normalizedDock, out string error)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferBaseAxis.cs.md) |
| 97 | `public bool TryInterpolate( float sourceDock, float targetDock, float normalizedProgress, out Vector2 position, out string error)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferBaseAxis.cs.md) |
| 137 | `public bool TryConstrain( Vector2 requested, out Vector2 safePosition, out string error)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferBaseAxis.cs.md) |
| 173 | `private bool IsDockValue(float value)` | [代码事实] 返回输入或当前状态是否满足指定谓词。 | [文件导读](files/TransferBaseAxis.cs.md) |
| 180 | `private static bool IsFinite(Vector2 value)` | [代码事实] 返回输入或当前状态是否满足指定谓词。 | [文件导读](files/TransferBaseAxis.cs.md) |
| 185 | `private static string Format(Vector2 value)` | [代码事实] 实现 `Format` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferBaseAxis.cs.md) |

## TransferMaskContracts.cs

### `TransferArmId`

- [代码事实] 无方法。

### `TransferArmCapability`

- [代码事实] 无方法。

### `TransferStationId`

- [代码事实] 无方法。

### `TransferRouteKind`

- [代码事实] 无方法。

### `TransferPathPhase`

- [代码事实] 无方法。

### `TransferStepMarker`

- [代码事实] 无方法。

### `StationProgressState`

- [代码事实] 无方法。

### `TransferExecutionPhase`

- [代码事实] 无方法。

### `Arm1HomeTransferMode`

- [代码事实] 无方法。

### `TransferActionZeroWristSide`

- [代码事实] 无方法。

### `TransferWristSideSnapshot`

- [代码事实] 无方法。

### `TransferRouteStepValue`

- [代码事实] 无方法。

### `TransferMaskRouteRules`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 102 | `public static bool TryValidate( string displayName, TransferRouteKind routeKind, IReadOnlyList<TransferRouteStepValue> steps, out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskContracts.cs.md) |
| 187 | `public static int FindTurnaroundStepIndex(IReadOnlyList<TransferRouteStepValue> steps)` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 | [文件导读](files/TransferMaskContracts.cs.md) |
| 201 | `public static TransferPathPhase PhaseForTargetStep( TransferRouteKind routeKind, IReadOnlyList<TransferRouteStepValue> steps, int targetStepIndex)` | [代码事实] 实现 `PhaseForTargetStep` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskContracts.cs.md) |

### `TransferArmCapabilityRules`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 221 | `public static bool Supports( TransferArmCapability capabilities, TransferArmId arm)` | [代码事实] 实现 `Supports` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskContracts.cs.md) |

### `TransferPathEdgeRules`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 238 | `public static bool TryMatch( TransferStationId configuredFrom, TransferStationId configuredTo, TransferArmId configuredArm, bool bidirectional, TransferStationId requestedFrom, TransferStationId requestedTo, TransferArmId requestedArm, out bool reverse)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferMaskContracts.cs.md) |

### `TransferProgressSnapshot`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 284 | `public TransferProgressSnapshot( TransferRouteDefinition route, IReadOnlyList<StationProgressState> stepStates, int currentSourceStepIndex, TransferExecutionPhase executionPhase, TransferPathPhase pathPhase, TransferArmId activeArm, float arrivalProgress, bool isRunning, bool isPaused, bool canRun, bool continuousEnabled, TransferWristSideSnapshot arm1WristSide, TransferWristSideSnapshot arm2WristSide, string diagnostic)` | [代码事实] 实现 `TransferProgressSnapshot` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskContracts.cs.md) |

## TransferMaskDemoController.cs

### `TransferMaskDemoController`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 278 | `public override void _Ready()` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 323 | `public override void _Process(double delta)` | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 394 | `public bool SelectRoute(int routeIndex)` | [代码事实] 实现 `SelectRoute` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 437 | `public void RunNext()` | [代码事实] 实现 `RunNext` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 460 | `public void TogglePause()` | [代码事实] 在坐标、角度或表示形式之间转换。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 471 | `public void Pause()` | [代码事实] 实现 `Pause` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 480 | `public void Resume()` | [代码事实] 实现 `Resume` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 489 | `public void SetContinuousEnabled(bool enabled)` | [代码事实] 更新配置或运行状态，并同步必要的派生显示/缓存。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 503 | `public void ResetDemo()` | [代码事实] 清空运行态并把工位、晶圆和机械臂恢复到路线初始状态。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 558 | `private bool ValidateRequiredNodes()` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 581 | `private static bool ValidateRig(RobotRig rig)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 590 | `private bool ValidateRigGeometryAgainstProfile( RobotRig rig, out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 612 | `private bool ValidateActionZeroProfileUnchanged(out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 644 | `private static void CacheRigAngles(RobotRig rig)` | [代码事实] 实现 `CacheRigAngles` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 651 | `private void DiscoverSceneData()` | [代码事实] 实现 `DiscoverSceneData` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 675 | `private bool ValidateConfiguration(out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 964 | `private bool ValidateRouteLeg( TransferRouteDefinition route, int targetIndex, out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 1046 | `private bool TryCreateArm2PolarMotion( TransferStationNode source, TransferStationNode target, out TransferPolarMotionPath motion, out string error)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 1075 | `private TransferJointSpaceRadialSettings Arm2FoldThroughSettings()` | [代码事实] 实现 `Arm2FoldThroughSettings` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 1092 | `private bool TryCreateArm2FoldedHomeMotion( TransferPolarMotionPath polarMotion, PlanarJointPose? sourceReference, TransferStationNode source, TransferStationNode target, out TransferArm2FoldedHomeMotion motion, out string error)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 1141 | `private bool ValidateArm2FoldedHomeMotionSamples( TransferArm2FoldedHomeMotion motion, TransferStationNode source, TransferStationNode target, out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 1282 | `private bool TryValidateArm2FoldedPoseEnvelope( TransferArm2FoldedHomeMotion motion, TransferArm2FoldedHomeSample sample, string context, out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 1333 | `private bool ValidateArm2PolarMotionSamples( TransferPolarMotionPath motion, TransferStationNode source, TransferStationNode target, out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 1524 | `private bool ValidatePathSamples( TransferPathEdge edge, bool reverse, TransferStationNode source, TransferStationNode target, TransferArmId arm, out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 1619 | `private bool ValidateArm2RadialTangents( TransferPathEdge edge, bool reverse, TransferStationNode source, TransferStationNode target, Vector2 baseGlobal)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 1635 | `private void ApplyWaitingPose(RobotRig rig)` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 1691 | `private void StartNextTransfer()` | [代码事实] 验证当前路线步骤并创建一次源工位到目标工位的搬运计划。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 1821 | `private void TickTransferPhase()` | [代码事实] 根据执行阶段分派伸出、停留、缩回和跨工位动作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 1967 | `private bool TryPrepareArm1TransferMotion(out string error)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2058 | `private void TickArm1LocalMotion( bool sourceSide, bool extending, bool carrying, TransferExecutionPhase next)` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2100 | `private void TickArm1HomeTransfer()` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2152 | `private void TickArm1ConstrainedActionZeroTransfer()` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2183 | `private void BeginArm1GlobalDefaultReturn()` | [代码事实] 实现 `BeginArm1GlobalDefaultReturn` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2202 | `private void TickArm1GlobalDefaultReturn()` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2241 | `private bool ApplyArm1ActionZero( TransferStationMotionPath path, TransferStationNode station, string context)` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2249 | `private bool ApplyArm1StationPathSample( TransferStationMotionPath path, float normalizedT, TransferStationNode station, string context)` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2343 | `private bool ApplyArm1JointPose( Vector2 moverGlobal, PlanarJointPose joints, string context)` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2366 | `private float JointTravelDuration(PlanarJointPose from, PlanarJointPose to)` | [代码事实] 实现 `JointTravelDuration` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2378 | `private bool TryCreateArm1StationMotionProfile( TransferStationMotionPath path, out ArcLengthMotionProfile profile, out string error)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2398 | `private float Arm1StationPathDuration( TransferStationMotionPath path)` | [代码事实] 实现 `Arm1StationPathDuration` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2409 | `private float Arm1LocalMotionDuration( TransferStationMotionPath path)` | [代码事实] 实现 `Arm1LocalMotionDuration` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2415 | `private float Arm1ActionZeroTransferDuration( Arm1TransferMotion motion)` | [代码事实] 实现 `Arm1ActionZeroTransferDuration` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2433 | `private float LegacyArm1ActionZeroTransferDuration( TransferStationMotionPath source, TransferStationMotionPath target)` | [代码事实] 实现 `LegacyArm1ActionZeroTransferDuration` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2451 | `private Vector2 Arm1MoverGlobalForPath(TransferStationMotionPath path)` | [代码事实] 实现 `Arm1MoverGlobalForPath` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2456 | `private static PlanarJointPose LerpJointPose( PlanarJointPose from, PlanarJointPose to, float t)` | [代码事实] 实现 `LerpJointPose` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2467 | `private static bool IsFinite(PlanarJointPose pose)` | [代码事实] 返回输入或当前状态是否满足指定谓词。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2474 | `private static bool IsFinite(Vector2 value)` | [代码事实] 返回输入或当前状态是否满足指定谓词。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2480 | `private void TickArm2FoldedHomeTransfer()` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2511 | `private bool ApplyArm2FoldedHomePose( TransferArm2FoldedHomeMotion motion, float elapsed, string context)` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2615 | `private void TickArm2PolarMotion( TransferPolarMotionSegment segment, float from, float to, float configuredDuration, bool carrying, TransferExecutionPhase next)` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2645 | `private void EnterPhase(TransferExecutionPhase phase)` | [代码事实] 切换执行阶段并处理阶段入口副作用。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2668 | `private void CompleteTransfer()` | [代码事实] 提交本次搬运结果并推进路线游标。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2695 | `private void ResetProgressForNextCycle()` | [代码事实] 恢复该对象管理的状态与缓存到确定初值。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2715 | `private void InitializeProgressStates()` | [代码事实] 实现 `InitializeProgressStates` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2725 | `private TransferPathEdge FindEdge( TransferStationId from, TransferStationId to, TransferArmId arm, out bool reverse)` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2741 | `private RobotRig RigFor(TransferArmId arm)` | [代码事实] 实现 `RigFor` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2748 | `private bool TryGetBaseGlobalForSample( RobotRig rig, TransferStationNode source, TransferStationNode target, float normalizedT, out Vector2 baseGlobal, out string error)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2778 | `private bool ApplyActiveEdgePose(float normalizedT)` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2818 | `private bool ApplyArm2PolarPose( TransferPolarMotionPath motion, TransferPolarMotionSegment segment, float normalizedProgress, string context)` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 2990 | `private bool TryValidateArm2WristTopology( TransferPolarMotionPath motion, TransferPolarMotionSample sample, string context, out TransferWristTopologyMetrics metrics, out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3039 | `private bool IsArm2ActionZeroSample( TransferPolarMotionPath motion, TransferPolarMotionSample sample)` | [代码事实] 返回输入或当前状态是否满足指定谓词。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3048 | `private bool ValidateArm2ActionZeroPose( TransferPolarMotionPath motion, TransferPolarMotionSample sample, float joint3, out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3083 | `private bool StopForArm2MotionError(string context, string detail)` | [代码事实] 实现 `StopForArm2MotionError` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3100 | `private bool ApplyEdgePose( RobotRig rig, TransferPathEdge edge, bool reverse, TransferStationNode source, TransferStationNode target, float normalizedT, Vector2? arm1MoverOverride = null)` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3185 | `private bool TryGetArm1MoverAtStationDock( TransferStationNode station, out Vector2 moverGlobal, out string error)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3217 | `private bool TryBuildArm1ParkPose( Vector2 moverGlobal, Marker2D tcpMarker, Marker2D directionMarker, int preferredBendSign, out Arm1ParkPose park, out string error)` | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3248 | `private bool TryBuildArm1Pose( Vector2 moverGlobal, Vector2 tcpGlobal, Vector2 toolDirection, int preferredBendSign, out Arm1ParkPose park, out string error)` | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3306 | `private bool TryGetArm1ParkPoseForStation( TransferStationNode station, out Arm1ParkPose park, out string error)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3350 | `private bool TryBuildArm1StationPath( TransferStationNode station, out TransferStationMotionPath path, out string error)` | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3484 | `private bool TryBuildArm1CanonicalActionZeroPose( TransferStationNode station, Vector2 baseGlobal, out PlanarJointPose pose, out string error)` | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3564 | `private bool TryGetArm1MoverForSample( TransferStationNode source, TransferStationNode target, float normalizedT, out Vector2 moverGlobal, out string error)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3609 | `private bool ValidateArm1BaseCalibrationUnchanged(out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3634 | `private bool TryWriteArm1BasePosition(Vector2 requestedMoverGlobal, string context)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3651 | `private bool StopForArm1BaseError(string context, string detail)` | [代码事实] 实现 `StopForArm1BaseError` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3665 | `private bool TrySolvePose( RobotRig rig, Vector2 baseGlobal, Vector2 targetGlobal, Vector2 toolDirection, bool allowProjection, out float theta1, out float theta2, out float theta3, out float residual, int preferredBendSign = 0)` | [代码事实] 尝试求解运动学或约束方程，并以布尔值与错误文本报告结果。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3750 | `private Vector2 ComputeEndEffectorPosition( RobotRig rig, float j2, float j3, float j4, Vector2 baseGlobal)` | [代码事实] 实现 `ComputeEndEffectorPosition` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3763 | `private Vector2 ToolLocalOffset(RobotRig rig)` | [代码事实] 在坐标、角度或表示形式之间转换。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3768 | `private static Vector2 ToolDirectionForSample( Vector2 baseGlobal, Vector2 tcpGlobal, Vector2 fallback)` | [代码事实] 在坐标、角度或表示形式之间转换。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3779 | `private Vector2 PickupGlobalPosition(RobotRig rig)` | [代码事实] 实现 `PickupGlobalPosition` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3785 | `private static void ApplyJoints(RobotRig rig, float j2, float j3, float j4)` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3795 | `private static void RestoreRigAngles(RobotRig rig, float j2, float j3, float j4)` | [代码事实] 实现 `RestoreRigAngles` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3802 | `private void RefreshWafer()` | [代码事实] 实现 `RefreshWafer` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3823 | `private float ArrivalProgress()` | [代码事实] 实现 `ArrivalProgress` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3870 | `private void EmitProgress()` | [代码事实] 实现 `EmitProgress` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3899 | `private TransferWristSideSnapshot BuildWristSideSnapshot( RobotRig rig, TransferActionZeroSolution actionZero)` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3952 | `private void ReportError(string message)` | [代码事实] 实现 `ReportError` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3958 | `private float ScaledDuration(float configuredDuration)` | [代码事实] 实现 `ScaledDuration` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3965 | `private static float Ease(float t)` | [代码事实] 实现 `Ease` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3971 | `private static Vector2 AngleToVector(float angle)` | [代码事实] 实现 `AngleToVector` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3976 | `private static Vector2 Rotate(Vector2 vector, float angle)` | [代码事实] 实现 `Rotate` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3985 | `private static float WrapAngle(float angle)` | [代码事实] 实现 `WrapAngle` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3994 | `private static float AngleDelta(float from, float to)` | [代码事实] 实现 `AngleDelta` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 3999 | `private static float UnwrapNear(float reference, float angle)` | [代码事实] 实现 `UnwrapNear` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 4004 | `private void PrintArm1ActionZeroPlan( TransferArm1ActionZeroPlan plan)` | [代码事实] 实现 `PrintArm1ActionZeroPlan` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 4033 | `private static float Cross(Vector2 a, Vector2 b)` | [代码事实] 实现 `Cross` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 4038 | `private static string FormatJoints(PlanarJointPose pose)` | [代码事实] 实现 `FormatJoints` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |
| 4046 | `private static string FormatVector(Vector2 value)` | [代码事实] 实现 `FormatVector` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |

### `RobotRig`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 181 | `public RobotRig( TransferArmId id, Node2D baseMover, Node2D baseOrigin, Node2D joint2, Node2D joint3, Node2D joint4, Node2D endEffector)` | [代码事实] 实现 `RobotRig` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |

### `Arm1ParkPose`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 211 | `public Arm1ParkPose( Vector2 moverGlobal, Vector2 tcpGlobal, float toolAngle, PlanarJointPose joints)` | [代码事实] 实现 `Arm1ParkPose` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskDemoController.cs.md) |

### `Arm1TransferMotion`

- [代码事实] 无方法。

## TransferMaskHeadlessSmoke.cs

### `TransferMaskHeadlessSmoke`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 56 | `public override void _Ready()` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 77 | `public override void _ExitTree()` | [代码事实] 实现 `_ExitTree` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 83 | `public override void _Process(double delta)` | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 153 | `private void TickShuttleOutbound()` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 199 | `private void TickShuttleReturnReset()` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 223 | `private void TickFullCycle()` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 253 | `private void TickContinuousRestart()` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 282 | `private void TickGlobalDefaultReturn()` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 363 | `private void StartRoute(TransferRouteKind kind)` | [代码事实] 实现 `StartRoute` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 395 | `private bool ValidateArm1BaseOnAxis(out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 424 | `private PlanarJointPose CurrentArm1Joints()` | [代码事实] 实现 `CurrentArm1Joints` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 432 | `private bool TrackArm1Continuity(out string error)` | [代码事实] 实现 `TrackArm1Continuity` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 488 | `private bool ValidateArm1ConstrainedHomeTransfer(out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 562 | `private bool ValidateArm2PolarMotionInterlock(out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 611 | `private bool ValidateInitialArm2ActionZero(out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 671 | `private bool ValidateParkedMaskPose(out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 734 | `private bool ValidateIdleArm1ActionZero(out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 817 | `private static bool JointPoseEqual(PlanarJointPose a, PlanarJointPose b)` | [代码事实] 实现 `JointPoseEqual` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 824 | `private void OnProgressChanged(TransferProgressSnapshot snapshot)` | [代码事实] 响应 Signal、按钮或状态变化回调并更新控制状态。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |
| 831 | `private void Fail(string message)` | [代码事实] 实现 `Fail` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferMaskHeadlessSmoke.cs.md) |

### `SmokeStage`

- [代码事实] 无方法。

## TransferPathEdge.cs

### `TransferPathEdge`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 11 | `public bool TryMatch( TransferStationId from, TransferStationId to, TransferArmId arm, out bool reverse)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferPathEdge.cs.md) |
| 30 | `public Vector2 SampleGlobal(float normalizedT, bool reverse)` | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 | [文件导读](files/TransferPathEdge.cs.md) |
| 42 | `public Vector2 TangentGlobal(float normalizedT, bool reverse, float sampleDistance)` | [代码事实] 实现 `TangentGlobal` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferPathEdge.cs.md) |

## TransferPolarMotionPath.cs

### `TransferPolarMotionSegment`

- [代码事实] 无方法。

### `TransferPolarMotionSample`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 15 | `public TransferPolarMotionSample(Vector2 tcpGlobal, Vector2 toolDirection)` | [代码事实] 实现 `TransferPolarMotionSample` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferPolarMotionPath.cs.md) |

### `TransferPolarMotionPath`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 41 | `private TransferPolarMotionPath( Vector2 baseGlobal, Vector2 sourceGlobal, Vector2 targetGlobal, float safeRotationRadius)` | [代码事实] 实现 `TransferPolarMotionPath` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferPolarMotionPath.cs.md) |
| 61 | `public static bool TryCreate( Vector2 baseGlobal, Vector2 sourceGlobal, Vector2 targetGlobal, float safeRotationRadius, out TransferPolarMotionPath path, out string error)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferPolarMotionPath.cs.md) |
| 111 | `public bool TrySample( TransferPolarMotionSegment segment, float normalizedProgress, out TransferPolarMotionSample sample, out string error)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/TransferPolarMotionPath.cs.md) |
| 159 | `public bool TryValidateStep( Vector2 previousTcpGlobal, Vector2 nextTcpGlobal, TransferPolarMotionSegment segment, float tolerance, out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferPolarMotionPath.cs.md) |
| 217 | `private static bool IsFinite(Vector2 value)` | [代码事实] 返回输入或当前状态是否满足指定谓词。 | [文件导读](files/TransferPolarMotionPath.cs.md) |

## TransferProgressPanel.cs

### `TransferProgressPanel`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 23 | `public override void _Ready()` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 | [文件导读](files/TransferProgressPanel.cs.md) |
| 38 | `public override void _ExitTree()` | [代码事实] 实现 `_ExitTree` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferProgressPanel.cs.md) |
| 45 | `private bool ValidateBindings()` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferProgressPanel.cs.md) |
| 60 | `private void PopulateRoutes()` | [代码事实] 实现 `PopulateRoutes` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferProgressPanel.cs.md) |
| 76 | `private void WireControls()` | [代码事实] 实现 `WireControls` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferProgressPanel.cs.md) |
| 85 | `private void OnRouteSelected(long index)` | [代码事实] 响应 Signal、按钮或状态变化回调并更新控制状态。 | [文件导读](files/TransferProgressPanel.cs.md) |
| 90 | `private void OnProgressChanged(TransferProgressSnapshot snapshot)` | [代码事实] 响应 Signal、按钮或状态变化回调并更新控制状态。 | [文件导读](files/TransferProgressPanel.cs.md) |
| 133 | `private void RebuildItems(TransferRouteDefinition route)` | [代码事实] 实现 `RebuildItems` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferProgressPanel.cs.md) |
| 152 | `private static string PathPhaseName(TransferPathPhase phase)` | [代码事实] 实现 `PathPhaseName` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferProgressPanel.cs.md) |
| 159 | `private static string FormatWristSide( TransferWristSideSnapshot snapshot)` | [代码事实] 实现 `FormatWristSide` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferProgressPanel.cs.md) |

## TransferRouteDefinition.cs

### `TransferRouteDefinition`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 11 | `public bool TryValidate(out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferRouteDefinition.cs.md) |
| 41 | `public int FindTurnaroundStepIndex()` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 | [文件导读](files/TransferRouteDefinition.cs.md) |
| 46 | `public TransferPathPhase PhaseForTargetStep(int targetStepIndex)` | [代码事实] 实现 `PhaseForTargetStep` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferRouteDefinition.cs.md) |
| 54 | `private List<TransferRouteStepValue> ToValues()` | [代码事实] 在坐标、角度或表示形式之间转换。 | [文件导读](files/TransferRouteDefinition.cs.md) |

## TransferRouteStep.cs

### `TransferRouteStep`

- [代码事实] 无方法。

## TransferStationMotionPath.cs

### `TransferMotionSegmentKind`

- [代码事实] 无方法。

### `TransferStationMotionSample`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 21 | `public TransferStationMotionSample( Vector2 tcpGlobal, float toolAngle, TransferMotionSegmentKind kind)` | [代码事实] 实现 `TransferStationMotionSample` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferStationMotionPath.cs.md) |
| 33 | `public TransferStationMotionSample( Vector2 tcpGlobal, float toolAngle, TransferMotionSegmentKind kind, PlanarJointPose joints)` | [代码事实] 实现 `TransferStationMotionSample` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferStationMotionPath.cs.md) |

### `TransferStationMotionSettings`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 60 | `public TransferStationMotionSettings( PlanarArmGeometry geometry, float centerLineTolerance, float radialClearance, float transitionTrimDistance, float bezierHandleRatio, float wristSingularityMargin, float maxRadialJointTravel, float residualTolerance, float jointStepLimit, int validationSamples)` | [代码事实] 实现 `TransferStationMotionSettings` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferStationMotionPath.cs.md) |

### `TransferStationMotionPath`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 101 | `internal TransferStationMotionPath( List<Segment> segments, Vector2 baseGlobal, Vector2 targetGlobal, Vector2 homeGlobal, Vector2 inlineStartGlobal, Vector2 motionDirection, bool isCentered, PlanarJointPose homeJoints, int preferredBendSign)` | [代码事实] 实现 `TransferStationMotionPath` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferStationMotionPath.cs.md) |
| 136 | `public TransferStationMotionSample Sample(float normalizedT)` | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 | [文件导读](files/TransferStationMotionPath.cs.md) |
| 236 | `private static float[] BuildArcLengthTable(Segment segment)` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 | [文件导读](files/TransferStationMotionPath.cs.md) |
| 252 | `private float SegmentParameterAtDistance( int segmentIndex, float distance)` | [代码事实] 实现 `SegmentParameterAtDistance` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferStationMotionPath.cs.md) |
| 280 | `private static Vector2 CubicBezier( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)` | [代码事实] 实现 `CubicBezier` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferStationMotionPath.cs.md) |
| 294 | `private static float QuinticSmoothStep(float t)` | [代码事实] 实现 `QuinticSmoothStep` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferStationMotionPath.cs.md) |

### `Segment`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 168 | `public Segment( Vector2 a, Vector2 b, float angleA, float angleB, TransferMotionSegmentKind kind, PlanarJointPose jointsA, PlanarJointPose jointsB)` | [代码事实] 实现 `Segment` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferStationMotionPath.cs.md) |
| 190 | `public Segment( Vector2 a, Vector2 controlA, Vector2 controlB, Vector2 b, float angleA, float angleB, TransferMotionSegmentKind kind, bool useBezier)` | [代码事实] 实现 `Segment` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferStationMotionPath.cs.md) |
| 213 | `public TransferStationMotionSample Sample(float t)` | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 | [文件导读](files/TransferStationMotionPath.cs.md) |

### `TransferStationMotionPlanner`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 303 | `public static bool TryBuild( Vector2 baseGlobal, Vector2 targetGlobal, Vector2 homeGlobal, Vector2 inlineStartGlobal, PlanarJointPose parkReference, int preferredBendSign, TransferStationMotionSettings settings, out TransferStationMotionPath path, out string error)` | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 | [文件导读](files/TransferStationMotionPath.cs.md) |
| 516 | `private static bool ValidatePath( TransferStationMotionPath path, PlanarJointPose reference, int preferredBendSign, TransferStationMotionSettings settings, out string error)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/TransferStationMotionPath.cs.md) |
| 587 | `private static bool TryBuildJointSpaceRadialPath( PlanarArmGeometry geometry, Vector2 baseGlobal, PlanarJointPose home, Vector2 radialDirection, float targetRadius, TransferStationMotionSettings settings, out TransferJointSpaceRadialPath path, out string error)` | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 | [文件导读](files/TransferStationMotionPath.cs.md) |
| 627 | `private static float SmoothRadialTargetRadius( float reachableRadius, float requestedRadius, float minimumRadius, float toolRadius, float singularityMargin)` | [代码事实] 实现 `SmoothRadialTargetRadius` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferStationMotionPath.cs.md) |
| 652 | `private static void BuildBezierControls( Vector2 a, Vector2 b, Vector2 tangentA, Vector2 tangentB, float handleRatio, out Vector2 controlA, out Vector2 controlB)` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 | [文件导读](files/TransferStationMotionPath.cs.md) |
| 678 | `private static Vector2 SafeNormalize(Vector2 value, Vector2 fallback)` | [代码事实] 实现 `SafeNormalize` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferStationMotionPath.cs.md) |
| 687 | `private static float Cross(Vector2 a, Vector2 b)` | [代码事实] 实现 `Cross` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferStationMotionPath.cs.md) |
| 692 | `private static bool IsFinite(Vector2 value)` | [代码事实] 返回输入或当前状态是否满足指定谓词。 | [文件导读](files/TransferStationMotionPath.cs.md) |
| 697 | `private static bool IsFinite(PlanarJointPose pose)` | [代码事实] 返回输入或当前状态是否满足指定谓词。 | [文件导读](files/TransferStationMotionPath.cs.md) |

## TransferStationNode.cs

### `TransferStationNode`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 16 | `public override void _Ready()` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 | [文件导读](files/TransferStationNode.cs.md) |
| 22 | `public bool Supports(TransferArmId arm)` | [代码事实] 实现 `Supports` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/TransferStationNode.cs.md) |

## ProceduralInlinePlannerBaselineProbe.cs

### `ProceduralInlinePlannerBaselineProbe`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 22 | `public override async void _Ready()` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 52 | `private async Task ProcessFrames(int count)` | [代码事实] 实现 `ProcessFrames` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 58 | `private static void ConfigureProblemStation( ProceduralTransferController controller)` | [代码事实] 实现 `ConfigureProblemStation` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 69 | `internal static ProbeResult Evaluate( ProceduralTransferController controller)` | [代码事实] 实现 `Evaluate` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 283 | `private static bool TrySolveUnclamped( ProceduralTransferController controller, Vector2 target, float toolAngle, Vector2 toolOffset, JointPose? previous, out JointPose solution)` | [代码事实] 尝试求解运动学或约束方程，并以布尔值与错误文本报告结果。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 334 | `private static Vector2 InvokeSegmentPosition( ProceduralTransferController controller, MethodInfo method, object segment, float t)` | [代码事实] 实现 `InvokeSegmentPosition` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 345 | `private static T GetField<T>(object instance, string name)` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 351 | `private static FieldInfo RequireField(Type type, string name)` | [代码事实] 实现 `RequireField` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 361 | `private static MethodInfo RequireMethod(Type type, string name)` | [代码事实] 实现 `RequireMethod` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 367 | `private static float AngleDelta(float from, float to)` | [代码事实] 实现 `AngleDelta` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 372 | `private static float Cross(Vector2 a, Vector2 b)` | [代码事实] 实现 `Cross` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 377 | `private static void SaveResult(ProbeResult result)` | [代码事实] 把诊断或运行结果序列化到输出介质。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 387 | `private void SaveScreenshot()` | [代码事实] 把诊断或运行结果序列化到输出介质。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 449 | `private static Vector2 QuinticDerivative( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)` | [代码事实] 实现 `QuinticDerivative` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 469 | `private static Vector2 QuinticSecondDerivative( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)` | [代码事实] 实现 `QuinticSecondDerivative` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |

### `JointPose`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 426 | `public JointPose(float j2, float j3, float j4)` | [代码事实] 实现 `JointPose` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 433 | `public float DistanceTo(JointPose other)` | [代码事实] 实现 `DistanceTo` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 440 | `public JointPose UnwrappedNear(JointPose reference)` | [代码事实] 实现 `UnwrappedNear` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |

### `ProbeResult`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 509 | `public string ToLogLine(string prefix)` | [代码事实] 在坐标、角度或表示形式之间转换。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 535 | `public string ToJson()` | [代码事实] 在坐标、角度或表示形式之间转换。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 579 | `private static void Append( StringBuilder builder, string name, string value, bool comma)` | [代码事实] 实现 `Append` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 593 | `private static void Append( StringBuilder builder, string name, float value, bool comma)` | [代码事实] 实现 `Append` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |
| 606 | `private static void Append( StringBuilder builder, string name, int value, bool comma)` | [代码事实] 实现 `Append` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerBaselineProbe.cs.md) |

## ProceduralInlinePlannerValidation.cs

### `ProceduralInlinePlannerValidation`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 43 | `public override async void _Ready()` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 94 | `private async Task ProcessFrames(int count)` | [代码事实] 实现 `ProcessFrames` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 100 | `private static ValidationRow EvaluateScenario( ProceduralTransferController controller, Scenario scenario, ProceduralTransferController.InlinePlannerMode mode)` | [代码事实] 实现 `EvaluateScenario` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 211 | `private static void SetControllerScenario( ProceduralTransferController controller, Scenario scenario, ProceduralTransferController.InlinePlannerMode mode)` | [代码事实] 更新配置或运行状态，并同步必要的派生显示/缓存。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 230 | `private static BoundaryMetrics EvaluateBoundaries( ProceduralTransferController controller)` | [代码事实] 实现 `EvaluateBoundaries` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 325 | `private static RadialMobilityMetrics EvaluateRadialDirectionalMobility( ProceduralTransferController controller)` | [代码事实] 实现 `EvaluateRadialDirectionalMobility` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 430 | `private static void ValidateModeSwitchReproducibility( ProceduralTransferController controller, List<ValidationRow> rows)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 468 | `private static void ValidateOrientationModes( ProceduralTransferController controller, List<ValidationRow> rows)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 517 | `private static void ValidateProblemStationImprovement( List<ValidationRow> rows)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 539 | `private static void SaveCsv(List<ValidationRow> rows)` | [代码事实] 把诊断或运行结果序列化到输出介质。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 557 | `private static Vector2 QuinticPoint( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)` | [代码事实] 实现 `QuinticPoint` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 577 | `private static Vector2 QuinticDerivative( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)` | [代码事实] 实现 `QuinticDerivative` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 597 | `private static Vector2 QuinticSecondDerivative( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)` | [代码事实] 实现 `QuinticSecondDerivative` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 614 | `private static float Curvature(Vector2 derivative, Vector2 secondDerivative)` | [代码事实] 实现 `Curvature` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 622 | `private static bool PolylineSelfIntersects(Vector2[] points)` | [代码事实] 实现 `PolylineSelfIntersects` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 638 | `private static bool SegmentsIntersectStrict(Vector2 a, Vector2 b, Vector2 c, Vector2 d)` | [代码事实] 实现 `SegmentsIntersectStrict` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 648 | `private static float Cross(Vector2 a, Vector2 b)` | [代码事实] 实现 `Cross` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 653 | `private static float AngleDelta(float from, float to)` | [代码事实] 实现 `AngleDelta` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 658 | `private static string SideName(int side)` | [代码事实] 实现 `SideName` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 670 | `private static object SegmentField(object segment, string name)` | [代码事实] 实现 `SegmentField` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 675 | `private static Vector2 SegmentVector(object segment, string name)` | [代码事实] 实现 `SegmentVector` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 680 | `private static Vector2 InvokeSegmentPosition( ProceduralTransferController controller, MethodInfo method, object segment, float t)` | [代码事实] 实现 `InvokeSegmentPosition` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 689 | `private static T GetField<T>(object instance, string name)` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 694 | `private static float GetSelectedPlannerMetric(object controller, string name)` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 703 | `private static void SetField(object instance, string name, object value)` | [代码事实] 更新配置或运行状态，并同步必要的派生显示/缓存。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 711 | `private static FieldInfo RequireField(Type type, string name)` | [代码事实] 实现 `RequireField` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 721 | `private static MethodInfo RequireMethod(Type type, string name)` | [代码事实] 实现 `RequireMethod` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |

### `Scenario`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 738 | `public Scenario( string name, int side, float axisDistance, float offset, float inlineStroke, float homeRadius, bool expectOptimizedFallback = false, bool allowSingleInflection = false)` | [代码事实] 实现 `Scenario` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |

### `BoundaryMetrics`

- [代码事实] 无方法。

### `RadialMobilityMetrics`

- [代码事实] 无方法。

### `ValidationRow`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 792 | `public ValidationRow( Scenario scenario, ProceduralTransferController.InlinePlannerMode mode, ProceduralInlinePlannerBaselineProbe.ProbeResult probe, BoundaryMetrics boundary, RadialMobilityMetrics radialMobility, bool usedFallback, float plannerIkReachMargin, string orientation, List<string> failures)` | [代码事实] 实现 `ValidationRow` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 814 | `public string ToLogLine()` | [代码事实] 在坐标、角度或表示形式之间转换。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 843 | `public string ToCsv()` | [代码事实] 在坐标、角度或表示形式之间转换。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 879 | `private static string Number(float value)` | [代码事实] 实现 `Number` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |
| 884 | `private static string Csv(string value)` | [代码事实] 实现 `Csv` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralInlinePlannerValidation.cs.md) |

## ProceduralTransferController.cs

### `ProceduralTransferController`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 441 | `public override void _Ready()` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 464 | `public override void _Process(double delta)` | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 538 | `public override void _Input(InputEvent e)` | [代码事实] 接收场景输入并转换为工位或控制操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 556 | `public override void _Draw()` | [代码事实] 依据当前状态绘制路径、进度或诊断图形。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 606 | `private void DrawInlinePlannerDebug(Vector2 baseLocal)` | [代码事实] 把当前几何或状态绘制到 Canvas。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 679 | `private void DrawPlannerBezier(InlineJunctionPlan plan, Color color, float width)` | [代码事实] 把当前几何或状态绘制到 Canvas。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 699 | `private void DrawPlannerArrow(Vector2 origin, Vector2 direction, Color color)` | [代码事实] 把当前几何或状态绘制到 Canvas。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 712 | `private void ConfigureSliders()` | [代码事实] 实现 `ConfigureSliders` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 760 | `private void WireUi()` | [代码事实] 实现 `WireUi` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 785 | `private void OnStationControlsChanged()` | [代码事实] 响应 Signal、按钮或状态变化回调并更新控制状态。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 813 | `private void StartCycle()` | [代码事实] 实现 `StartCycle` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 830 | `private void ResetToHome()` | [代码事实] 恢复该对象管理的状态与缓存到确定初值。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 846 | `private void MoveToCenterLine()` | [代码事实] 实现 `MoveToCenterLine` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 862 | `private void NextPreset()` | [代码事实] 实现 `NextPreset` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 871 | `private void ApplyPreset(int index)` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 889 | `private void SetStationFromOffset(Vector2 offset)` | [代码事实] 更新配置或运行状态，并同步必要的派生显示/缓存。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 914 | `private void ClampStationParameters()` | [代码事实] 实现 `ClampStationParameters` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 936 | `private void SyncStationSliders()` | [代码事实] 实现 `SyncStationSliders` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 960 | `private void BuildPath()` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1080 | `private void BuildLegacyOffsetPath(Vector2 basePos, Vector2 rawInlineStartGlobal)` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1148 | `private void CommitOptimizedOffsetPath(InlineJunctionPlan plan)` | [代码事实] 实现 `CommitOptimizedOffsetPath` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1185 | `private void BuildPlannerFailureHoldPath(Vector2 basePos)` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1209 | `private bool TryPlanOptimizedInlineJunction( Vector2 basePos, Vector2 rawInlineStartGlobal, Vector2 legacyRadialDirection, int preferredBendSign, out InlineJunctionPlan selected, out InlineJunctionPlan runnerUp, out string failureReason)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1333 | `private void SearchInlinePlannerCandidates( Vector2 basePos, Vector2 naturalDirection, int preferredBendSign, List<float> angles, bool allowAsymmetricTrim, int maximumInflectionCount, InlineJunctionPlan trimSeed, string selectionNote, ref InlineJunctionPlan best, ref InlineJunctionPlan runnerUp, Dictionary<string, int> rejectionCounts, ref int evaluatedCount, ref int acceptedCount)` | [代码事实] 实现 `SearchInlinePlannerCandidates` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1448 | `private bool TryEvaluateInlineJunctionCandidate( Vector2 basePos, Vector2 naturalDirection, Vector2 radialDirection, Vector2 intersection, float intersectionRadialDistance, float stationOutsideDistance, float radialTrim, float inlineTrim, int preferredBendSign, int maximumInflectionCount, string selectionNote, out InlineJunctionPlan plan, out string rejectionReason)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1596 | `private float FindOptimizedRadialExtensionParameter( float homeJ2, float homeJ3, float homeJ4, Vector2 radialDirection, float targetRadius, Vector2 basePos)` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1635 | `private bool TryIntersectPlanningLines( Vector2 basePos, Vector2 radialDirection, Vector2 target, Vector2 motionDirection, out Vector2 intersection, out float radialDistance, out float stationOutsideDistance, out string failureReason)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1690 | `private bool ValidateTransitionMonotonicity( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, out string failureReason)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1733 | `private float ScoreInlineJunctionCandidate(InlineJunctionPlan plan)` | [代码事实] 实现 `ScoreInlineJunctionCandidate` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1754 | `private static void ConsiderInlinePlannerCandidate( InlineJunctionPlan candidate, ref InlineJunctionPlan best, ref InlineJunctionPlan runnerUp)` | [代码事实] 实现 `ConsiderInlinePlannerCandidate` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1770 | `private static List<float> BuildPlannerAngleCandidates( float centerAngle, float range, float step, float requiredAngle)` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1786 | `private static void AddUniquePlannerAngle(List<float> angles, float angle)` | [代码事实] 实现 `AddUniquePlannerAngle` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1797 | `private static List<float> BuildPlannerTrimCandidates(float minimum, float maximum, float step)` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1808 | `private static List<float> BuildLocalPlannerTrimCandidates( float minimum, float maximum, float center, float step)` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1821 | `private static void AddUniquePlannerTrim(List<float> trims, float value)` | [代码事实] 实现 `AddUniquePlannerTrim` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1832 | `private static void IncrementPlannerRejection(Dictionary<string, int> counts, string reason)` | [代码事实] 实现 `IncrementPlannerRejection` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1839 | `private static string SummarizePlannerRejections(Dictionary<string, int> counts)` | [代码事实] 实现 `SummarizePlannerRejections` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1858 | `private int PreferredBendSignForStation()` | [代码事实] 实现 `PreferredBendSignForStation` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1868 | `private bool TrySelectHomeJointPose( Vector2 home, float toolAngle, int fallbackBendSign, out JointPose pose, out int selectedBendSign, out string failureReason)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1911 | `private float ScoreHomeJointPose( JointPose pose, int sign, int currentFoldSign, int fallbackBendSign)` | [代码事实] 实现 `ScoreHomeJointPose` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1928 | `private JointPose ComputeWrappedIkPose(float bend, Vector2 toWrist, float toolAngle)` | [代码事实] 实现 `ComputeWrappedIkPose` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1934 | `private bool TryEvaluateUnclampedReachability( Vector2 pickupPosition, float toolAngle, float requiredMargin, out Vector2 toWrist, out float bendAbs, out float reachMargin, out string failureReason)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 1981 | `private bool TrySolveContinuousIkWithoutMutation( Vector2 pickupPosition, float toolAngle, JointPose previous, int preferredBendSign, out JointPose pose, out float reachMargin, out string failureReason)` | [代码事实] 尝试求解运动学或约束方程，并以布尔值与错误文本报告结果。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2044 | `private bool ValidateInlineJunctionKinematics( InlineJunctionPlan plan, Vector2 basePos, out string failureReason)` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2185 | `private float EstimateRadialJointPathLength( JointPose start, JointPose end, Vector2 basePos)` | [代码事实] 实现 `EstimateRadialJointPathLength` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2204 | `private static JointPose LerpJointPose(JointPose a, JointPose b, float t)` | [代码事实] 实现 `LerpJointPose` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2212 | `private static void AccumulateJointMetrics( JointPose previous, JointPose current, ref float maximumStep, ref float jointTravel)` | [代码事实] 实现 `AccumulateJointMetrics` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2225 | `private void PrintSelectedPlannerDiagnostics( InlineJunctionPlan selected, InlineJunctionPlan runnerUp)` | [代码事实] 实现 `PrintSelectedPlannerDiagnostics` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2262 | `private void BuildG2BezierControls( Vector2 a, Vector2 b, Vector2 tangentA, Vector2 tangentB, out Vector2 control1, out Vector2 control2, out Vector2 control3, out Vector2 control4)` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2294 | `private bool TryBuildG2BezierControls( Vector2 a, Vector2 b, Vector2 tangentA, Vector2 tangentB, int handleGridDivisions, int maximumInflectionCount, out Vector2 control1, out Vector2 control2, out Vector2 control3, out Vector2 control4, out G2TransitionMetrics metrics)` | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2397 | `private static bool TryScoreG2Transition( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, Vector2 chordDirection, float chord, int maximumInflectionCount, out G2TransitionMetrics metrics)` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2476 | `private static bool PolylineSelfIntersects(Vector2[] points)` | [代码事实] 实现 `PolylineSelfIntersects` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2490 | `private static bool SegmentsIntersectStrict(Vector2 a, Vector2 b, Vector2 c, Vector2 d)` | [代码事实] 实现 `SegmentsIntersectStrict` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2500 | `private void RebuildPathLengthCache()` | [代码事实] 实现 `RebuildPathLengthCache` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2530 | `private float SegmentParameterAtDistance(int segmentIndex, float distance)` | [代码事实] 实现 `SegmentParameterAtDistance` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2554 | `private void UpdateBendPreference()` | [代码事实] 根据当前运行数据刷新缓存、晶圆或 UI 状态。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2570 | `private void SelectBendPreferenceForHome(Vector2 home, Vector2 toolDir)` | [代码事实] 实现 `SelectBendPreferenceForHome` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2602 | `private float HomeBendScore(int sign, float bendAbs, Vector2 toWrist, float toolAngle, int currentFoldSign, int fallbackSign)` | [代码事实] 实现 `HomeBendScore` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2623 | `private PoseSample SamplePath(float normalizedT)` | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2653 | `private PoseSample SampleSegment(PathSegment segment, float t)` | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2697 | `private float PathDistanceAtElapsed(float elapsed)` | [代码事实] 实现 `PathDistanceAtElapsed` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2702 | `private void ApplyHomePose()` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2711 | `private void ApplyPose(PoseSample pose, bool resetIkBranch = false)` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2739 | `private void SolveIk(Vector2 targetGlobal, Vector2 toolDir, bool resetIkBranch, out float theta1, out float theta2, out float theta3)` | [代码事实] 实现 `SolveIk` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2781 | `private void SolveContinuousIk(float bendAbs, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3)` | [代码事实] 实现 `SolveContinuousIk` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2811 | `private void EvaluateContinuousIkCandidate( float bend, Vector2 toWrist, float toolAngle, ref float bestScore, ref float bestTheta1, ref float bestTheta2, ref float bestTheta3)` | [代码事实] 实现 `EvaluateContinuousIkCandidate` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2847 | `private void ComputeIkCandidateRaw(float bend, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3)` | [代码事实] 实现 `ComputeIkCandidateRaw` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2856 | `private void ComputeIkCandidate(float bend, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3)` | [代码事实] 实现 `ComputeIkCandidate` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2872 | `private void RefreshWafer()` | [代码事实] 实现 `RefreshWafer` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2882 | `private void RefreshUi(SegmentKind? currentKind = null)` | [代码事实] 实现 `RefreshUi` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2920 | `private void UpdateStationVisual()` | [代码事实] 根据当前运行数据刷新缓存、晶圆或 UI 状态。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2947 | `private float CurrentEndEffectorSpeed()` | [代码事实] 实现 `CurrentEndEffectorSpeed` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2952 | `private float CurrentMotionRampDuration()` | [代码事实] 实现 `CurrentMotionRampDuration` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2957 | `private float CurrentTransitionTrimDistance()` | [代码事实] 实现 `CurrentTransitionTrimDistance` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2962 | `private float MinInlineStraightDistance()` | [代码事实] 实现 `MinInlineStraightDistance` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2969 | `private float CurrentBezierHandleRatio()` | [代码事实] 实现 `CurrentBezierHandleRatio` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2974 | `private float MaxEndReach()` | [代码事实] 实现 `MaxEndReach` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2980 | `private float MaxRetractRadius()` | [代码事实] 实现 `MaxRetractRadius` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 2986 | `private float SmoothRadialTargetRadius(float reachableRadius, float requestedRadius)` | [代码事实] 实现 `SmoothRadialTargetRadius` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3003 | `private Vector2 ToolLocalOffset()` | [代码事实] 在坐标、角度或表示形式之间转换。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3012 | `private Vector2 PickupGlobalPosition()` | [代码事实] 实现 `PickupGlobalPosition` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3021 | `private Vector2 ComputeEndEffectorPosition(float j2, float j3, float j4, Vector2 basePos)` | [代码事实] 实现 `ComputeEndEffectorPosition` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3029 | `private float FindRadialExtensionParameter( float homeJ2, float homeJ3, float homeJ4, Vector2 radialDir, float targetRadius, Vector2 basePos)` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3065 | `private static Vector2 SideDirection(StationSide side)` | [代码事实] 实现 `SideDirection` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3078 | `private static Vector2 SideTangent(StationSide side)` | [代码事实] 实现 `SideTangent` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3084 | `private static string SideName(StationSide side)` | [代码事实] 实现 `SideName` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3096 | `private static Color SegmentColor(SegmentKind kind)` | [代码事实] 实现 `SegmentColor` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3107 | `private static Color WithAlpha(Color color, float alpha)` | [代码事实] 实现 `WithAlpha` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3112 | `private static string SegmentName(SegmentKind kind)` | [代码事实] 实现 `SegmentName` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3123 | `private Vector2 SegmentPosition(PathSegment segment, float t)` | [代码事实] 实现 `SegmentPosition` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3147 | `private static Vector2 QuinticBezier( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)` | [代码事实] 实现 `QuinticBezier` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3168 | `private static Vector2 QuinticBezierDerivative( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)` | [代码事实] 实现 `QuinticBezierDerivative` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3189 | `private static Vector2 QuinticBezierSecondDerivative( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)` | [代码事实] 实现 `QuinticBezierSecondDerivative` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3207 | `private static Vector2 AngleToVector(float angle)` | [代码事实] 实现 `AngleToVector` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3212 | `private static float ToDegrees(float radians)` | [代码事实] 在坐标、角度或表示形式之间转换。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3217 | `private static string FormatVector(Vector2 v)` | [代码事实] 实现 `FormatVector` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3222 | `private static Vector2 Rotate(Vector2 v, float angle)` | [代码事实] 实现 `Rotate` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3230 | `private static float Cross(Vector2 a, Vector2 b)` | [代码事实] 实现 `Cross` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3235 | `private static int PhysicalBendSign(float bend)` | [代码事实] 实现 `PhysicalBendSign` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3245 | `private static Vector2 SafeNormalize(Vector2 v, Vector2 fallback)` | [代码事实] 实现 `SafeNormalize` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3250 | `private static float QuinticSmoothStep(float t)` | [代码事实] 实现 `QuinticSmoothStep` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3257 | `private static float WrapAngle(float angle)` | [代码事实] 实现 `WrapAngle` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3265 | `private static float UnwrapNear(float reference, float angle)` | [代码事实] 实现 `UnwrapNear` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 3270 | `private static float AngleDelta(float from, float to)` | [代码事实] 实现 `AngleDelta` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |

### `RunState`

- [代码事实] 无方法。

### `SegmentKind`

- [代码事实] 无方法。

### `SegmentCurveKind`

- [代码事实] 无方法。

### `InlinePlannerMode`

- [代码事实] 无方法。

### `TransitionOrientationMode`

- [代码事实] 无方法。

### `StationSide`

- [代码事实] 无方法。

### `PathSegment`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 175 | `public PathSegment(Vector2 a, Vector2 b, float angleA, float angleB, SegmentKind kind)` | [代码事实] 实现 `PathSegment` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 196 | `public PathSegment( Vector2 a, Vector2 b, float angleA, float angleB, SegmentKind kind, float j2A, float j3A, float j4A, float j2B, float j3B, float j4B)` | [代码事实] 实现 `PathSegment` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 228 | `public PathSegment( Vector2 a, Vector2 control1, Vector2 control2, Vector2 control3, Vector2 control4, Vector2 b, float angleA, float angleB, SegmentKind kind)` | [代码事实] 实现 `PathSegment` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |

### `PoseSample`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 270 | `public PoseSample(Vector2 position, float angle, SegmentKind kind)` | [代码事实] 实现 `PoseSample` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |
| 281 | `public PoseSample(Vector2 position, float angle, SegmentKind kind, float j2, float j3, float j4)` | [代码事实] 实现 `PoseSample` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |

### `StationPreset`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 302 | `public StationPreset(StationSide side, float axisDistance, float lateralOffset, float inlineStroke)` | [代码事实] 实现 `StationPreset` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |

### `G2TransitionMetrics`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 319 | `public G2TransitionMetrics( float score, float length, float maximumCurvature, float curvatureVariation, int inflectionCount)` | [代码事实] 实现 `G2TransitionMetrics` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |

### `JointPose`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 340 | `public JointPose(float j2, float j3, float j4)` | [代码事实] 实现 `JointPose` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferController.cs.md) |

### `InlineJunctionPlan`

- [代码事实] 无方法。

## ProceduralTransferHeadlessSmoke.cs

### `ProceduralTransferHeadlessSmoke`

| 行号 | 方法 | 作用 | 详细文档 |
|---:|---|---|---|
| 18 | `public override void _Ready()` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 | [文件导读](files/ProceduralTransferHeadlessSmoke.cs.md) |
| 37 | `public override void _Process(double delta)` | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 | [文件导读](files/ProceduralTransferHeadlessSmoke.cs.md) |
| 95 | `private void ValidateExtendMeasurement()` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 | [文件导读](files/ProceduralTransferHeadlessSmoke.cs.md) |
| 126 | `private Vector2 PickupGlobalPosition()` | [代码事实] 实现 `PickupGlobalPosition` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferHeadlessSmoke.cs.md) |
| 133 | `private void Fail(string message)` | [代码事实] 实现 `Fail` 对应的局部计算、状态转换或辅助操作。 | [文件导读](files/ProceduralTransferHeadlessSmoke.cs.md) |

## GDScript

- [代码事实] `_init()`、`_run()`、`_fail()` 见 [运行时验证脚本导读](files/procedural_inline_planner_runtime_validation.gd.md)。
