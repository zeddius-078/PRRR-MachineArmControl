# 文件与类型索引

> [代码事实] Git HEAD `c018426147a37a41c68347e378edeff76e2b37d2`；统计基于审计结束时的最终工作区，排除 `bin/`、`obj/`、`.godot/`。

## 核心文件清单

| 编号 | 相对路径 | 类型 | 行数 | 主要类型 | 完整分析 |
|---:|---|---|---:|---|---|
| 1 | `Scripts/Demos/Transfer/Mask/Diagnostics/ArmMotionTrace/TransferMaskArmMotionTrace.cs` | C# | 1259 | `TransferMaskArmMotionTrace, ArmFrame, ArmAggregate, TraceEvent` | Full |
| 2 | `Scripts/Demos/Transfer/Mask/Diagnostics/TransferMaskVisualCapture.cs` | C# | 255 | `TransferMaskVisualCapture, CaptureStage` | Full |
| 3 | `Scripts/Demos/Transfer/Mask/StationProgressItem.cs` | C# | 102 | `StationProgressItem` | Full |
| 4 | `Scripts/Demos/Transfer/Mask/TransferActionZeroConstraint.cs` | C# | 197 | `TransferActionZeroMetrics, TransferActionZeroConstraint` | Full |
| 5 | `Scripts/Demos/Transfer/Mask/TransferArm1ActionZeroPlan.cs` | C# | 194 | `TransferArm1ActionZeroPlan` | Full |
| 6 | `Scripts/Demos/Transfer/Mask/TransferArm2ActionZeroCalibration.cs` | C# | 135 | `TransferArm2ActionZeroCalibration` | Full |
| 7 | `Scripts/Demos/Transfer/Mask/TransferArm2FoldedHomeMotion.cs` | C# | 438 | `TransferArm2FoldedHomeSegment, TransferArm2FoldedHomeSample, TransferArm2FoldedHomeMotion` | Full |
| 8 | `Scripts/Demos/Transfer/Mask/TransferBaseAxis.cs` | C# | 189 | `TransferBaseAxis` | Full |
| 9 | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` | C# | 315 | `TransferArmId, TransferArmCapability, TransferStationId, TransferRouteKind, TransferPathPhase, TransferStepMarker, StationProgressState, TransferExecutionPhase, Arm1HomeTransferMode, TransferActionZeroWristSide, TransferWristSideSnapshot, TransferRouteStepValue, TransferMaskRouteRules, TransferArmCapabilityRules, TransferPathEdgeRules, TransferProgressSnapshot` | Full |
| 10 | `Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs` | C# | 4050 | `TransferMaskDemoController, RobotRig, Arm1ParkPose, Arm1TransferMotion` | Full |
| 11 | `Scripts/Demos/Transfer/Mask/TransferMaskHeadlessSmoke.cs` | C# | 836 | `TransferMaskHeadlessSmoke, SmokeStage` | Full |
| 12 | `Scripts/Demos/Transfer/Mask/TransferPathEdge.cs` | C# | 57 | `TransferPathEdge` | Full |
| 13 | `Scripts/Demos/Transfer/Mask/TransferPolarMotionPath.cs` | C# | 221 | `TransferPolarMotionSegment, TransferPolarMotionSample, TransferPolarMotionPath` | Full |
| 14 | `Scripts/Demos/Transfer/Mask/TransferProgressPanel.cs` | C# | 180 | `TransferProgressPanel` | Full |
| 15 | `Scripts/Demos/Transfer/Mask/TransferRouteDefinition.cs` | C# | 71 | `TransferRouteDefinition` | Full |
| 16 | `Scripts/Demos/Transfer/Mask/TransferRouteStep.cs` | C# | 9 | `TransferRouteStep` | Full |
| 17 | `Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs` | C# | 703 | `TransferMotionSegmentKind, TransferStationMotionSample, TransferStationMotionSettings, TransferStationMotionPath, Segment, TransferStationMotionPlanner` | Full |
| 18 | `Scripts/Demos/Transfer/Mask/TransferStationNode.cs` | C# | 31 | `TransferStationNode` | Full |
| 19 | `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerBaselineProbe.cs` | C# | 619 | `ProceduralInlinePlannerBaselineProbe, JointPose, ProbeResult` | Full |
| 20 | `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerValidation.cs` | C# | 889 | `ProceduralInlinePlannerValidation, Scenario, BoundaryMetrics, RadialMobilityMetrics, ValidationRow` | Full |
| 21 | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` | C# | 3276 | `ProceduralTransferController, RunState, SegmentKind, SegmentCurveKind, InlinePlannerMode, TransitionOrientationMode, StationSide, PathSegment, PoseSample, StationPreset, G2TransitionMetrics, JointPose, InlineJunctionPlan` | Full |
| 22 | `Scripts/Demos/Transfer/Procedural/ProceduralTransferHeadlessSmoke.cs` | C# | 138 | `ProceduralTransferHeadlessSmoke` | Full |
| 23 | `Scripts/Demos/Transfer/Procedural/Diagnostics/procedural_inline_planner_runtime_validation.gd` | GDScript | 130 | `SceneTree script` | Full |

## 类型总表

| 类型 | 文件 | 命名空间 | 基类/接口 | 修饰符 | 主要职责 |
|---|---|---|---|---|---|
| `TransferMaskArmMotionTrace` (class) | `Scripts/Demos/Transfer/Mask/Diagnostics/ArmMotionTrace/TransferMaskArmMotionTrace.cs` | `(global)` | `Node` | `public, partial` | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| `ArmFrame` (class) | `Scripts/Demos/Transfer/Mask/Diagnostics/ArmMotionTrace/TransferMaskArmMotionTrace.cs` | `(global)` | 无显式声明 | `private, sealed` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `ArmAggregate` (class) | `Scripts/Demos/Transfer/Mask/Diagnostics/ArmMotionTrace/TransferMaskArmMotionTrace.cs` | `(global)` | 无显式声明 | `private, sealed` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TraceEvent` (class) | `Scripts/Demos/Transfer/Mask/Diagnostics/ArmMotionTrace/TransferMaskArmMotionTrace.cs` | `(global)` | 无显式声明 | `private, sealed` | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| `TransferMaskVisualCapture` (class) | `Scripts/Demos/Transfer/Mask/Diagnostics/TransferMaskVisualCapture.cs` | `(global)` | `Node` | `public, partial` | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| `CaptureStage` (enum) | `Scripts/Demos/Transfer/Mask/Diagnostics/TransferMaskVisualCapture.cs` | `(global)` | 无显式声明 | `private` | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| `StationProgressItem` (class) | `Scripts/Demos/Transfer/Mask/StationProgressItem.cs` | `(global)` | `Control` | `public, partial` | [代码事实] Godot 场景节点或 UI 组件。 |
| `TransferActionZeroMetrics` (struct) | `Scripts/Demos/Transfer/Mask/TransferActionZeroConstraint.cs` | `(global)` | 无显式声明 | `internal, readonly` | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `TransferActionZeroConstraint` (class) | `Scripts/Demos/Transfer/Mask/TransferActionZeroConstraint.cs` | `(global)` | 无显式声明 | `internal, static` | [代码事实] 无场景所有权的规则、约束或保护函数集合。 |
| `TransferArm1ActionZeroPlan` (struct) | `Scripts/Demos/Transfer/Mask/TransferArm1ActionZeroPlan.cs` | `(global)` | 无显式声明 | `internal, readonly` | [代码事实] 把场景几何与约束转换为可执行运动计划。 |
| `TransferArm2ActionZeroCalibration` (struct) | `Scripts/Demos/Transfer/Mask/TransferArm2ActionZeroCalibration.cs` | `(global)` | 无显式声明 | `public, readonly` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferArm2FoldedHomeSegment` (enum) | `Scripts/Demos/Transfer/Mask/TransferArm2FoldedHomeMotion.cs` | `(global)` | 无显式声明 | `public` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferArm2FoldedHomeSample` (struct) | `Scripts/Demos/Transfer/Mask/TransferArm2FoldedHomeMotion.cs` | `(global)` | 无显式声明 | `public, readonly` | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `TransferArm2FoldedHomeMotion` (class) | `Scripts/Demos/Transfer/Mask/TransferArm2FoldedHomeMotion.cs` | `(global)` | 无显式声明 | `public, sealed` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferBaseAxis` (struct) | `Scripts/Demos/Transfer/Mask/TransferBaseAxis.cs` | `(global)` | 无显式声明 | `internal, readonly` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferArmId` (enum) | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` | `(global)` | 无显式声明 | `public` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferArmCapability` (enum) | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` | `(global)` | 无显式声明 | `public` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferStationId` (enum) | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` | `(global)` | 无显式声明 | `public` | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| `TransferRouteKind` (enum) | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` | `(global)` | 无显式声明 | `public` | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| `TransferPathPhase` (enum) | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` | `(global)` | 无显式声明 | `public` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferStepMarker` (enum) | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` | `(global)` | 无显式声明 | `public` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `StationProgressState` (enum) | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` | `(global)` | 无显式声明 | `public` | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| `TransferExecutionPhase` (enum) | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` | `(global)` | 无显式声明 | `public` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `Arm1HomeTransferMode` (enum) | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` | `(global)` | 无显式声明 | `public` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferActionZeroWristSide` (enum) | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` | `(global)` | 无显式声明 | `public` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferWristSideSnapshot` (record struct) | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` | `(global)` | 无显式声明 | `public, readonly` | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `TransferRouteStepValue` (record struct) | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` | `(global)` | 无显式声明 | `public, readonly` | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| `TransferMaskRouteRules` (class) | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` | `(global)` | 无显式声明 | `public, static` | [代码事实] 无场景所有权的规则、约束或保护函数集合。 |
| `TransferArmCapabilityRules` (class) | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` | `(global)` | 无显式声明 | `public, static` | [代码事实] 无场景所有权的规则、约束或保护函数集合。 |
| `TransferPathEdgeRules` (class) | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` | `(global)` | 无显式声明 | `public, static` | [代码事实] 无场景所有权的规则、约束或保护函数集合。 |
| `TransferProgressSnapshot` (class) | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` | `(global)` | 无显式声明 | `public, sealed` | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `TransferMaskDemoController` (class) | `Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs` | `(global)` | `Node2D` | `public, partial` | [代码事实] 场景控制器，保存运行状态并协调规划、节点写入和 UI。 |
| `RobotRig` (class) | `Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs` | `(global)` | 无显式声明 | `private, sealed` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `Arm1ParkPose` (struct) | `Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs` | `(global)` | 无显式声明 | `private, readonly` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `Arm1TransferMotion` (class) | `Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs` | `(global)` | 无显式声明 | `private, sealed` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferMaskHeadlessSmoke` (class) | `Scripts/Demos/Transfer/Mask/TransferMaskHeadlessSmoke.cs` | `(global)` | `Node` | `public, partial` | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| `SmokeStage` (enum) | `Scripts/Demos/Transfer/Mask/TransferMaskHeadlessSmoke.cs` | `(global)` | 无显式声明 | `private` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferPathEdge` (class) | `Scripts/Demos/Transfer/Mask/TransferPathEdge.cs` | `(global)` | `Path2D` | `public, partial` | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| `TransferPolarMotionSegment` (enum) | `Scripts/Demos/Transfer/Mask/TransferPolarMotionPath.cs` | `(global)` | 无显式声明 | `public` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferPolarMotionSample` (struct) | `Scripts/Demos/Transfer/Mask/TransferPolarMotionPath.cs` | `(global)` | 无显式声明 | `public, readonly` | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `TransferPolarMotionPath` (class) | `Scripts/Demos/Transfer/Mask/TransferPolarMotionPath.cs` | `(global)` | 无显式声明 | `public, sealed` | [代码事实] 不可变或受控构建的运动路径及其采样数据。 |
| `TransferProgressPanel` (class) | `Scripts/Demos/Transfer/Mask/TransferProgressPanel.cs` | `(global)` | `Control` | `public, partial` | [代码事实] Godot 场景节点或 UI 组件。 |
| `TransferRouteDefinition` (class) | `Scripts/Demos/Transfer/Mask/TransferRouteDefinition.cs` | `(global)` | `Resource` | `public, partial` | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| `TransferRouteStep` (class) | `Scripts/Demos/Transfer/Mask/TransferRouteStep.cs` | `(global)` | `Resource` | `public, partial` | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| `TransferMotionSegmentKind` (enum) | `Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs` | `(global)` | 无显式声明 | `internal` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferStationMotionSample` (struct) | `Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs` | `(global)` | 无显式声明 | `internal, readonly` | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `TransferStationMotionSettings` (struct) | `Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs` | `(global)` | 无显式声明 | `internal, readonly` | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| `TransferStationMotionPath` (class) | `Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs` | `(global)` | 无显式声明 | `internal, sealed` | [代码事实] 不可变或受控构建的运动路径及其采样数据。 |
| `Segment` (struct) | `Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs` | `(global)` | 无显式声明 | `internal, readonly` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferStationMotionPlanner` (class) | `Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs` | `(global)` | 无显式声明 | `internal, static` | [代码事实] 把场景几何与约束转换为可执行运动计划。 |
| `TransferStationNode` (class) | `Scripts/Demos/Transfer/Mask/TransferStationNode.cs` | `(global)` | `Node2D` | `public, partial` | [代码事实] Godot 场景节点或 UI 组件。 |
| `ProceduralInlinePlannerBaselineProbe` (class) | `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerBaselineProbe.cs` | `(global)` | `Node` | `public, partial` | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| `JointPose` (struct) | `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerBaselineProbe.cs` | `(global)` | 无显式声明 | `private, readonly` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `ProbeResult` (class) | `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerBaselineProbe.cs` | `(global)` | 无显式声明 | `internal, sealed` | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| `ProceduralInlinePlannerValidation` (class) | `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerValidation.cs` | `(global)` | `Node` | `public, partial` | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| `Scenario` (struct) | `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerValidation.cs` | `(global)` | 无显式声明 | `private, readonly` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `BoundaryMetrics` (struct) | `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerValidation.cs` | `(global)` | 无显式声明 | `private` | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `RadialMobilityMetrics` (struct) | `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerValidation.cs` | `(global)` | 无显式声明 | `private` | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `ValidationRow` (class) | `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerValidation.cs` | `(global)` | 无显式声明 | `private, sealed` | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| `ProceduralTransferController` (class) | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` | `(global)` | `Node2D` | `public, partial` | [代码事实] 场景控制器，保存运行状态并协调规划、节点写入和 UI。 |
| `RunState` (enum) | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` | `(global)` | 无显式声明 | `private` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `SegmentKind` (enum) | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` | `(global)` | 无显式声明 | `private` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `SegmentCurveKind` (enum) | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` | `(global)` | 无显式声明 | `private` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `InlinePlannerMode` (enum) | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` | `(global)` | 无显式声明 | `public` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransitionOrientationMode` (enum) | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` | `(global)` | 无显式声明 | `public` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `StationSide` (enum) | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` | `(global)` | 无显式声明 | `private` | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| `PathSegment` (struct) | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` | `(global)` | 无显式声明 | `private, readonly` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `PoseSample` (struct) | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` | `(global)` | 无显式声明 | `private, readonly` | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `StationPreset` (struct) | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` | `(global)` | 无显式声明 | `private, readonly` | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| `G2TransitionMetrics` (struct) | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` | `(global)` | 无显式声明 | `private, readonly` | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `JointPose` (struct) | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` | `(global)` | 无显式声明 | `private, readonly` | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `InlineJunctionPlan` (class) | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` | `(global)` | 无显式声明 | `private, sealed` | [代码事实] 把场景几何与约束转换为可执行运动计划。 |
| `ProceduralTransferHeadlessSmoke` (class) | `Scripts/Demos/Transfer/Procedural/ProceduralTransferHeadlessSmoke.cs` | `(global)` | `Node` | `public, partial` | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| GDScript runtime validator | `Scripts/Demos/Transfer/Procedural/Diagnostics/procedural_inline_planner_runtime_validation.gd` | 不适用 | `SceneTree` | - | [代码事实] Godot 运行时规划验证入口。 |

## 直接外部依赖

| 文件 | 被引用原因 | 独立导读 |
|---|---|---|
| `Scripts/Core/Kinematics/PlanarArmKinematics.cs` | [代码事实] 提供平面二连杆加工具偏置的正运动学、逆运动学和角度连续化函数。 | [files/external__PlanarArmKinematics.cs.md](files/external__PlanarArmKinematics.cs.md) |
| `Scripts/Core/Motion/ArcLengthMotionProfile.cs` | [代码事实] 把路径总弧长、目标速度和首尾坡道转换为时间到累计距离的映射。 | [files/external__ArcLengthMotionProfile.cs.md](files/external__ArcLengthMotionProfile.cs.md) |
| `Scripts/Demos/Transfer/ActionZero/TransferActionZeroProfile.cs` | [代码事实] 保存两台搬运机械臂共用的 Action Zero 几何参数并解析世界姿态。 | [files/external__TransferActionZeroProfile.cs.md](files/external__TransferActionZeroProfile.cs.md) |
| `Scripts/Demos/Transfer/ActionZero/TransferWristTopologyGuard.cs` | [代码事实] 依据真实腕点位置分类 Front、Rear、Lateral 和 Singular 拓扑区域。 | [files/external__TransferWristTopologyGuard.cs.md](files/external__TransferWristTopologyGuard.cs.md) |
| `Scripts/Demos/Transfer/Shared/TransferJointSpaceRadialPath.cs` | [代码事实] 在固定工具方向和关节耦合约束下生成可过奇异区的关节空间径向路径，并提供弧长采样与拓扑信息。 | [files/external__TransferJointSpaceRadialPath.cs.md](files/external__TransferJointSpaceRadialPath.cs.md) |
