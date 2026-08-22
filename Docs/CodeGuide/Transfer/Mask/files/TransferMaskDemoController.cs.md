# TransferMaskDemoController.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs`。

## 1. 一句话作用

[代码事实] Mask 搬运 Demo 的主控制器，负责场景校验、路由推进、双臂规划、晶圆归属和 UI 状态。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs`。
- [代码事实] 物理行数：4050；语法树行数：4051。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：场景编排与运行控制层。

## 3. 该文件解决什么问题

[代码事实] Mask 搬运 Demo 的主控制器，负责场景校验、路由推进、双臂规划、晶圆归属和 UI 状态。
[工程推断] 它把场景节点、配置 Resource、运动规划器和状态机组合起来；单独的运动学函数不会主动推进搬运流程。

## 4. using 与命名空间

- [代码事实] 显式命名空间：`(global)`。
- [代码事实] 文件没有 `namespace` 声明，因此类型位于 C# 全局命名空间；不能依据目录名虚构命名空间。

| 行 | using | 用途 | 静态检查 |
|---:|---|---|---|
| 1 | `using Godot;` | [代码事实] 使用 Godot 节点、Resource、Vector2、Mathf、Signal 和场景 API。 | 语法文本中检测到相关标识符 |
| 2 | `using System;` | [代码事实] 使用 .NET 基础类型、数学、字符串或异常 API。 | 语法文本中检测到相关标识符 |
| 3 | `using System.Collections.Generic;` | [代码事实] 使用 List、Dictionary、HashSet 等泛型集合。 | 语法文本中检测到相关标识符 |

## 5. 定义的类型

| 类型 | 种类 | 修饰符 | 基类/接口 | 行号 | 主要职责 |
|---|---|---|---|---:|---|
| `TransferMaskDemoController` | class | `public, partial` | `Node2D` | 5-4050 | [代码事实] 场景控制器，保存运行状态并协调规划、节点写入和 UI。 |
| `RobotRig` | class | `private, sealed` | 无显式基类/接口 | 166-202 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `Arm1ParkPose` | struct | `private, readonly` | 无显式基类/接口 | 204-222 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `Arm1TransferMotion` | class | `private, sealed` | 无显式基类/接口 | 224-230 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |

### `TransferMaskDemoController`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferMaskDemoController` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | `Node2D` |
| partial | 是 |
| Godot 节点类型 | `Node2D`，拥有 2D Transform 与 `_Draw()` 能力 |
| 生命周期 | 覆写 `_Ready()`、`_Process()` |
| 主要职责 | [代码事实] 场景控制器，保存运行状态并协调规划、节点写入和 UI。 |
| 创建方式 | [场景事实] 通常由 `.tscn` 实例化，或由脚本运行时创建 |
| 保存运行状态 | [代码事实] 声明 138 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 是，负责路径构建、连续 IK 求解、弧长采样或关节姿态写入等运动学编排 |
| 直接写关节 | [代码事实] 是；采样后把旋转写入 Joint2/Joint3/Joint4 节点 |
| 可独立测试性 | [工程推断] 依赖场景树或 NodePath，宜用 Godot headless/场景契约测试 |

### `RobotRig`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `RobotRig` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 12 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `Arm1ParkPose`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `Arm1ParkPose` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 4 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `Arm1TransferMotion`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `Arm1TransferMotion` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 4 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 是，包含几何、插值、运动学或约束计算 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

## 6. 继承、组合和引用关系

- [代码事实] `TransferMaskDemoController` 继承或实现 `Node2D`。
- [代码事实] `RobotRig` 没有显式基类或接口。
- [代码事实] `Arm1ParkPose` 没有显式基类或接口。
- [代码事实] `Arm1TransferMotion` 没有显式基类或接口。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`Action<TransferProgressSnapshot>`、`Dictionary<TransferStationId, TransferStationNode>`、`Godot.Collections.Array<TransferRouteDefinition>`、`List<TransferPathEdge>`、`TransferActionZeroCompatibilityOverride`、`TransferActionZeroProfile`、`TransferActionZeroProfileFingerprint`、`TransferActionZeroSolution`、`TransferActionZeroWristSide`、`TransferArm1ActionZeroPlan`、`TransferArm2ActionZeroCalibration`、`TransferArm2FoldedHomeMotion`、`TransferArmId`、`TransferBaseAxis`、`TransferExecutionPhase`、`TransferPathEdge`、`TransferPathPhase`、`TransferPolarMotionPath`、`TransferRouteDefinition`、`TransferStationId`、`TransferStationMotionPath`、`TransferStationNode`。
- [代码事实] 方法中显式创建：`Arm1ParkPose`、`Arm1TransferMotion`、`PlanarJointPose`、`RobotRig`、`TransferJointSpaceRadialSettings`、`TransferWristSideSnapshot`、`Vector2`。
- [工程推断] 控制器通过组合持有节点和规划对象，不通过继承获得某一种机械臂算法。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `Arm1BaseMover` | `Node2D` | `property` / `public`<br>`[ExportGroup("Arm 1 - X moving base")], [Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1BaseMover`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L278, TransferMaskDemoController.ValidateRequiredNodes@L558, TransferMaskDemoController.BeginArm1GlobalDefaultReturn@L2183, TransferMaskDemoContr…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1BaseOrigin` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1BaseOrigin`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L278` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1Joint2` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1Joint2`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L278` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1Joint3` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1Joint3`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L278` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1Joint4` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1Joint4`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L278` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1EndEffector` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1EndEffector`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L278` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1DockA` | `Marker2D` | `property` / `public`<br>`[ExportGroup("Arm 1 base axis calibration")], [Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1DockA`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L558, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.ValidateArm1BaseCalibrationUnchanged@L3609` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1DockB` | `Marker2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1DockB`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L558, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.ValidateArm1BaseCalibrationUnchanged@L3609` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1BaseAxisTolerance` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.01,10,0.01")]` | `0.5f` | [代码事实] 由 Godot Inspector 配置的 `Arm1BaseAxisTolerance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.PrintArm1ActionZeroPlan@L4004` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1ParkTcpA` | `Marker2D` | `property` / `public`<br>`[ExportGroup("Arm 1 park pose calibration")], [Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1ParkTcpA`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L558, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryGetArm1ParkPoseForStation@L3306` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1ParkDirectionA` | `Marker2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1ParkDirectionA`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L558, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryGetArm1ParkPoseForStation@L3306` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1ParkTcpB` | `Marker2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1ParkTcpB`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L558, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryGetArm1ParkPoseForStation@L3306` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1ParkDirectionB` | `Marker2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1ParkDirectionB`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L558, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryGetArm1ParkPoseForStation@L3306` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1ParkBendSign` | `int` | `property` / `public`<br>`[Export(PropertyHint.Range, "-1,1,2")]` | `1` | [代码事实] 由 Godot Inspector 配置的 `Arm1ParkBendSign`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateConfiguration@L675` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1ParkDirectionToleranceDegrees` | `float` | `property` / `public`<br>`[Export]` | `1f` | [代码事实] 由 Godot Inspector 配置的 `Arm1ParkDirectionToleranceDegrees`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryGetArm1ParkPoseForStation@L3306` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1GlobalDefaultIdleDelay` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.1,120,0.1")]` | `8f` | [代码事实] 由 Godot Inspector 配置的 `Arm1GlobalDefaultIdleDelay`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Process@L323` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1ActionZeroTcpReference` | `Marker2D` | `property` / `public`<br>`[ExportGroup("Arm 1 action zero calibration")], [Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1ActionZeroTcpReference`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L558, TransferMaskDemoController.ValidateConfiguration@L675` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1ActionZeroDirectionReference` | `Marker2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1ActionZeroDirectionReference`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L558, TransferMaskDemoController.ValidateConfiguration@L675` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1ActionZeroJointToleranceDegrees` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.01,2,0.01")]` | `0.1f` | [代码事实] 由 Godot Inspector 配置的 `Arm1ActionZeroJointToleranceDegrees`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.TryBuildArm1StationPath@L3350` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1HomeTransferMode` | `Arm1HomeTransferMode` | `property` / `public`<br>`[Export]` | `global::Arm1HomeTransferMode.ConstrainedActionZero` | [代码事实] 由 Godot Inspector 配置的 `Arm1HomeTransferMode`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.TickArm1HomeTransfer@L2100, TransferMaskDemoController.Arm1ActionZeroTransferDuration@L24…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1CenterLineTolerance` | `float` | `property` / `public`<br>`[ExportGroup("Arm 1 station motion")], [Export]` | `8f` | [代码事实] 由 Godot Inspector 配置的 `Arm1CenterLineTolerance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryBuildArm1StationPath@L3350, TransferMaskDemoController.TryBuildArm1CanonicalActionZeroPose@L3484` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1RadialClearance` | `float` | `property` / `public`<br>`[Export]` | `35f` | [代码事实] 由 Godot Inspector 配置的 `Arm1RadialClearance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryBuildArm1StationPath@L3350` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1TransitionTrimDistance` | `float` | `property` / `public`<br>`[Export]` | `24f` | [代码事实] 由 Godot Inspector 配置的 `Arm1TransitionTrimDistance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryBuildArm1StationPath@L3350` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1BezierHandleRatio` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.15,0.75,0.01")]` | `0.42f` | [代码事实] 由 Godot Inspector 配置的 `Arm1BezierHandleRatio`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryBuildArm1StationPath@L3350` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1WristSingularityMargin` | `float` | `property` / `public`<br>`[Export]` | `20f` | [代码事实] 由 Godot Inspector 配置的 `Arm1WristSingularityMargin`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryBuildArm1StationPath@L3350` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1MaxRadialJointTravelDegrees` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "1,170,1")]` | `85f` | [代码事实] 由 Godot Inspector 配置的 `Arm1MaxRadialJointTravelDegrees`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryBuildArm1StationPath@L3350` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1EndEffectorSpeedPxPerSecond` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "50,1200,10")]` | `110f` | [代码事实] 由 Godot Inspector 配置的 `Arm1EndEffectorSpeedPxPerSecond`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryCreateArm1StationMotionProfile@L2378` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1MotionRampDuration` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.02,0.50,0.01")]` | `0.08f` | [代码事实] 由 Godot Inspector 配置的 `Arm1MotionRampDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryCreateArm1StationMotionProfile@L2378` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2BaseOrigin` | `Node2D` | `property` / `public`<br>`[ExportGroup("Arm 2 - fixed chamber center")], [Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm2BaseOrigin`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L278` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2Joint2` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm2Joint2`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L278` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2Joint3` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm2Joint3`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L278` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2Joint4` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm2Joint4`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L278` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2EndEffector` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm2EndEffector`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L278` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2ActionZeroTcp` | `Marker2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm2ActionZeroTcp`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L558, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.ApplyArm2PolarPose@L2818` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2PolarInterlockTolerance` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.001,5,0.001")]` | `0.05f` | [代码事实] 由 Godot Inspector 配置的 `Arm2PolarInterlockTolerance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.Arm2FoldThroughSettings@L1075, TransferMaskDemoController.ValidateArm2FoldedHomeMotionSamples@L1141, TransferMaskDemoController.ValidateArm2PolarMotionS…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2UsePlannedFoldThrough` | `bool` | `property` / `public`<br>`[ExportGroup("Arm 2 planned fold-through")], [Export]` | `true` | [代码事实] 由 Godot Inspector 配置的 `Arm2UsePlannedFoldThrough`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRouteLeg@L964, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.StartNextTransfer@L1691, TransferMask…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2FoldThroughRampDuration` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.02,0.50,0.01")]` | `0.08f` | [代码事实] 由 Godot Inspector 配置的 `Arm2FoldThroughRampDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryCreateArm2FoldedHomeMotion@L1092` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2FoldThroughMaxJointTravelDegrees` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "1,90,0.1")]` | `45f` | [代码事实] 由 Godot Inspector 配置的 `Arm2FoldThroughMaxJointTravelDegrees`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.Arm2FoldThroughSettings@L1075` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2FoldThroughEqualLinkTolerance` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.0001,1,0.0001")]` | `0.01f` | [代码事实] 由 Godot Inspector 配置的 `Arm2FoldThroughEqualLinkTolerance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.Arm2FoldThroughSettings@L1075` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2FoldThroughAlignmentToleranceDegrees` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.01,2,0.01")]` | `0.1f` | [代码事实] 由 Godot Inspector 配置的 `Arm2FoldThroughAlignmentToleranceDegrees`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.Arm2FoldThroughSettings@L1075` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2FoldThroughSingularEnterDistance` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0,20,0.01")]` | `0.5f` | [代码事实] 由 Godot Inspector 配置的 `Arm2FoldThroughSingularEnterDistance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.Arm2FoldThroughSettings@L1075` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2FoldThroughSingularExitDistance` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.01,30,0.01")]` | `1f` | [代码事实] 由 Godot Inspector 配置的 `Arm2FoldThroughSingularExitDistance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.Arm2FoldThroughSettings@L1075` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2FoldThroughSearchSamples` | `int` | `property` / `public`<br>`[Export(PropertyHint.Range, "64,8192,64")]` | `2048` | [代码事实] 由 Godot Inspector 配置的 `Arm2FoldThroughSearchSamples`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.Arm2FoldThroughSettings@L1075` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2FoldThroughValidationSamples` | `int` | `property` / `public`<br>`[Export(PropertyHint.Range, "64,4096,64")]` | `512` | [代码事实] 由 Godot Inspector 配置的 `Arm2FoldThroughValidationSamples`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.Arm2FoldThroughSettings@L1075, TransferMaskDemoController.ValidateArm2FoldedHomeMotionSamples@L1141` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2FoldThroughArcLengthSamples` | `int` | `property` / `public`<br>`[Export(PropertyHint.Range, "64,4096,64")]` | `512` | [代码事实] 由 Godot Inspector 配置的 `Arm2FoldThroughArcLengthSamples`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.Arm2FoldThroughSettings@L1075` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2FoldThroughRuntimeStepToleranceDegrees` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.01,10,0.01")]` | `0.5f` | [代码事实] 由 Godot Inspector 配置的 `Arm2FoldThroughRuntimeStepToleranceDegrees`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ApplyArm2FoldedHomePose@L2511` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ActionZeroProfile` | `TransferActionZeroProfile` | `property` / `public`<br>`[ExportGroup("Shared action zero")], [Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `ActionZeroProfile`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L558, TransferMaskDemoController.ValidateActionZeroProfileUnchanged@L612, TransferMaskDemoController.ValidateConfiguration@L675` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2UseCompatibilityTargetBendOverride` | `bool` | `property` / `public`<br>`[Export]` | `true` | [代码事实] 由 Godot Inspector 配置的 `Arm2UseCompatibilityTargetBendOverride`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateActionZeroProfileUnchanged@L612, TransferMaskDemoController.ValidateConfiguration@L675` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2CompatibilityTargetBendDegrees` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "1,179,0.1")]` | `170f` | [代码事实] 由 Godot Inspector 配置的 `Arm2CompatibilityTargetBendDegrees`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateActionZeroProfileUnchanged@L612, TransferMaskDemoController.ValidateConfiguration@L675` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2UseCompatibilityWristSideOverride` | `bool` | `property` / `public`<br>`[Export]` | `true` | [代码事实] 由 Godot Inspector 配置的 `Arm2UseCompatibilityWristSideOverride`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateActionZeroProfileUnchanged@L612, TransferMaskDemoController.ValidateConfiguration@L675` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2CompatibilityWristSide` | `TransferActionZeroWristSide` | `property` / `public`<br>`[Export]` | `TransferActionZeroWristSide.Front` | [代码事实] 由 Godot Inspector 配置的 `Arm2CompatibilityWristSide`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateActionZeroProfileUnchanged@L612, TransferMaskDemoController.ValidateConfiguration@L675` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ActionZeroBendToleranceDegrees` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.01,2,0.01")]` | `0.1f` | [代码事实] 由 Godot Inspector 配置的 `ActionZeroBendToleranceDegrees`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.ValidateArm2ActionZeroPose@L3048, TransferMaskDemoController.TryBuildArm1StationPath@L3350` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `StationsRoot` | `Node` | `property` / `public`<br>`[ExportGroup("Scene data")], [Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `StationsRoot`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L558, TransferMaskDemoController.DiscoverSceneData@L651` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PathsRoot` | `Node` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `PathsRoot`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L558, TransferMaskDemoController.DiscoverSceneData@L651` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2AllowedMotionArea` | `Polygon2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm2AllowedMotionArea`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L558, TransferMaskDemoController.TryValidateArm2FoldedPoseEnvelope@L1282, TransferMaskDemoController.ValidateArm2PolarMotionSample…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Wafer` | `Sprite2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Wafer`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L558, TransferMaskDemoController.RefreshWafer@L3802` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Routes` | `Godot.Collections.Array<TransferRouteDefinition>` | `property` / `public`<br>`[ExportGroup("Routes")], [Export]` | `new()` | [代码事实] 由 Godot Inspector 配置的 `Routes`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L278, TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.ValidateRequiredNodes@L558, TransferMaskDemoController.ValidateConf…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `DefaultRouteIndex` | `int` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `DefaultRouteIndex`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L278` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ContinuousEnabled` | `bool` | `property` / `public`<br>`[Export]` | `true` | [代码事实] 由 Godot Inspector 配置的 `ContinuousEnabled`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Process@L323, TransferMaskDemoController.SetContinuousEnabled@L489, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.TickArm1Globa…` | `TransferMaskDemoController.SetContinuousEnabled@L489` | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PickupLocalOffset` | `Vector2` | `property` / `public`<br>`[ExportGroup("Rig pickup binding")], [Export]` | `new(41f, 0f)` | [代码事实] 由 Godot Inspector 配置的 `PickupLocalOffset`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRigGeometryAgainstProfile@L590, TransferMaskDemoController.ToolLocalOffset@L3763, TransferMaskDemoController.PickupGlobalPosition@L3779` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `CurveApproachFraction` | `float` | `property` / `public`<br>`[ExportGroup("Path sampling")], [Export(PropertyHint.Range, "0.05,0.45,0.01")]` | `0.20f` | [代码事实] 由 Godot Inspector 配置的 `CurveApproachFraction`；改变它会影响场景绑定、规划阈值或显示参数。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `TangentSampleDistance` | `float` | `property` / `public`<br>`[Export]` | `4f` | [代码事实] 由 Godot Inspector 配置的 `TangentSampleDistance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidatePathSamples@L1524, TransferMaskDemoController.ValidateArm2RadialTangents@L1619, TransferMaskDemoController.ApplyEdgePose@L3100` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PathEndpointTolerance` | `float` | `property` / `public`<br>`[Export]` | `2f` | [代码事实] 由 Godot Inspector 配置的 `PathEndpointTolerance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.ValidateRouteLeg@L964, TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferMaskD…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PathResidualTolerance` | `float` | `property` / `public`<br>`[Export]` | `2f` | [代码事实] 由 Godot Inspector 配置的 `PathResidualTolerance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.ValidateArm2FoldedHomeMotionSamples@L1141, TransferMaskDemoController.ValidateArm2PolarMotionSamp…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PathValidationSamples` | `int` | `property` / `public`<br>`[Export]` | `48` | [代码事实] 由 Godot Inspector 配置的 `PathValidationSamples`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ValidatePathSamples@L1524, TransferMaskDemoController.TryPrepareArm1TransferMotion@L196…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2RadialTangentToleranceDegrees` | `float` | `property` / `public`<br>`[Export]` | `70f` | [代码事实] 由 Godot Inspector 配置的 `Arm2RadialTangentToleranceDegrees`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidatePathSamples@L1524, TransferMaskDemoController.ValidateArm2RadialTangents@L1619` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ValidationJointStepLimitDegrees` | `float` | `property` / `public`<br>`[Export]` | `170f` | [代码事实] 由 Godot Inspector 配置的 `ValidationJointStepLimitDegrees`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateArm2FoldedHomeMotionSamples@L1141, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ValidatePathSampl…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `MotionSpeedDegPerSecond` | `float` | `property` / `public`<br>`[ExportGroup("Motion timing")], [Export]` | `90f` | [代码事实] 由 Godot Inspector 配置的 `MotionSpeedDegPerSecond`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryCreateArm2FoldedHomeMotion@L1092, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.JointTravelDuration@L2366…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ReferenceMotionSpeedDegPerSecond` | `float` | `property` / `public`<br>`[Export]` | `90f` | [代码事实] 由 Godot Inspector 配置的 `ReferenceMotionSpeedDegPerSecond`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ScaledDuration@L3958` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ExtendToPickDuration` | `float` | `property` / `public`<br>`[Export]` | `0.65f` | [代码事实] 由 Godot Inspector 配置的 `ExtendToPickDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TickTransferPhase@L1821, TransferMaskDemoController.ArrivalProgress@L3823` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PickDwellDuration` | `float` | `property` / `public`<br>`[Export]` | `0.28f` | [代码事实] 由 Godot Inspector 配置的 `PickDwellDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TickTransferPhase@L1821, TransferMaskDemoController.ArrivalProgress@L3823` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `RetractFromPickDuration` | `float` | `property` / `public`<br>`[Export]` | `0.55f` | [代码事实] 由 Godot Inspector 配置的 `RetractFromPickDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TickTransferPhase@L1821, TransferMaskDemoController.ArrivalProgress@L3823` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `HomeTransferDuration` | `float` | `property` / `public`<br>`[Export]` | `1.60f` | [代码事实] 由 Godot Inspector 配置的 `HomeTransferDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TickTransferPhase@L1821, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L2202, Tr…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ExtendToPlaceDuration` | `float` | `property` / `public`<br>`[Export]` | `0.55f` | [代码事实] 由 Godot Inspector 配置的 `ExtendToPlaceDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TickTransferPhase@L1821, TransferMaskDemoController.ArrivalProgress@L3823` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlaceDwellDuration` | `float` | `property` / `public`<br>`[Export]` | `0.28f` | [代码事实] 由 Godot Inspector 配置的 `PlaceDwellDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TickTransferPhase@L1821` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `RetractFromPlaceDuration` | `float` | `property` / `public`<br>`[Export]` | `0.55f` | [代码事实] 由 Godot Inspector 配置的 `RetractFromPlaceDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TickTransferPhase@L1821` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `AutoLoopDelay` | `float` | `property` / `public`<br>`[Export]` | `0.25f` | [代码事实] 由 Godot Inspector 配置的 `AutoLoopDelay`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.SetContinuousEnabled@L489, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L2202, TransferMaskDemoCont…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `DebugActionZeroTransfer` | `bool` | `property` / `public`<br>`[ExportGroup("Diagnostics")], [Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `DebugActionZeroTransfer`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `DebugBendMetrics` | `bool` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `DebugBendMetrics`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateConfiguration@L675` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `DebugStationParameters` | `bool` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `DebugStationParameters`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryBuildArm1CanonicalActionZeroPose@L3484` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ProgressChanged` | `Action<TransferProgressSnapshot>` | `event` / `public` | 未显式初始化 | [代码事实] 保存 `ProgressChanged` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.EmitProgress@L3870` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `SelectedRouteIndex` | `int` | `property` / `public` | `-1` | [代码事实] 保存 `SelectedRouteIndex` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController._Ready@L278, TransferMaskDemoController.SelectRoute@L394` | `TransferMaskDemoController._Ready@L278, TransferMaskDemoController.SelectRoute@L394` | 对象实例生命周期 |
| `Link1Length` | `float` | `property` / `public` | `ActionZeroProfile?.Link1Length ?? float.NaN` | [代码事实] 保存 `Link1Length` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.TryValidateArm2FoldedPoseEnvelope@L1282, TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferMaskDemoController.ValidateArm2ActionZeroP…` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Link2Length` | `float` | `property` / `public` | `ActionZeroProfile?.Link2Length ?? float.NaN` | [代码事实] 保存 `Link2Length` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.TryValidateArm2FoldedPoseEnvelope@L1282, TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferMaskDemoController.ValidateArm2ActionZeroP…` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `ReachEpsilon` | `float` | `property` / `public` | `ActionZeroProfile?.ReachEpsilon ?? float.NaN` | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferMaskDemoController.ValidateArm2ActionZeroPose@L3048, TransferMaskDemoController.TrySolvePose@L3665` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm1ActionZeroBendSign` | `int` | `property` / `public` | `_arm1ActionZeroSolution.BendSign` | [代码事实] 保存 `Arm1ActionZeroBendSign` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm1ActionZeroTargetBendDegrees` | `float` | `property` / `public` | `Mathf.RadToDeg(_arm1ActionZeroSolution.TargetBendRadians)` | [代码事实] 保存 `Arm1ActionZeroTargetBendDegrees` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm1ActionZeroExpectedWristSide` | `TransferActionZeroWristSide` | `property` / `public` | `_arm1ActionZeroSolution.WristSide` | [代码事实] 保存 `Arm1ActionZeroExpectedWristSide` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm1ActionZeroWristSideSign` | `int` | `property` / `public` | `_arm1ActionZeroSolution.WristSideSign` | [代码事实] 保存 `Arm1ActionZeroWristSideSign` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm1ActionZeroSignedWristDistance` | `float` | `property` / `public` | `_arm1ActionZeroSolution.SignedWristDistance` | [代码事实] 保存 `Arm1ActionZeroSignedWristDistance` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm2ActionZeroBendSign` | `int` | `property` / `public` | `_arm2ActionZeroSolution.BendSign` | [代码事实] 保存 `Arm2ActionZeroBendSign` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ApplyArm2PolarPose@L2818, TransferMaskDemoController.ValidateArm2ActionZeroPose@L3048` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm2ActionZeroTargetBendDegrees` | `float` | `property` / `public` | `Mathf.RadToDeg(_arm2ActionZeroSolution.TargetBendRadians)` | [代码事实] 保存 `Arm2ActionZeroTargetBendDegrees` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryValidateArm2WristTopology@L2990, TransferMaskDemoController.ValidateArm2ActionZeroPose@L3048, …` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm2ActionZeroExpectedWristSide` | `TransferActionZeroWristSide` | `property` / `public` | `_arm2ActionZeroSolution.WristSide` | [代码事实] 保存 `Arm2ActionZeroExpectedWristSide` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.ValidateArm2ActionZeroPose@L3048, TransferMaskDemoController.StopForArm2MotionError@L3083` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm2ActionZeroWristSideSign` | `int` | `property` / `public` | `_arm2ActionZeroSolution.WristSideSign` | [代码事实] 保存 `Arm2ActionZeroWristSideSign` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ValidateConfiguration@L675` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm2ActionZeroSignedWristDistance` | `float` | `property` / `public` | `_arm2ActionZeroSolution.SignedWristDistance` | [代码事实] 保存 `Arm2ActionZeroSignedWristDistance` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ValidateConfiguration@L675` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Id` | `TransferArmId` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Id` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ApplyWaitingPose@L1635, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.TickTransferPhase@L1821, TransferMaskDemoControll…` | `RobotRig.RobotRig@L181` | 对象实例生命周期 |
| `BaseMover` | `Node2D` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `BaseMover` 对应的配置、结构化结果或运行数据。 | `RobotRig.RobotRig@L181` | `RobotRig.RobotRig@L181` | 对象实例生命周期 |
| `BaseOrigin` | `Node2D` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `BaseOrigin` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ValidateRig@L581, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryCreateArm2PolarMotion@L1046, TransferMaskDemoCont…` | `RobotRig.RobotRig@L181` | 对象实例生命周期 |
| `Joint2` | `Node2D` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskDemoController.ValidateRig@L581, TransferMaskDemoController.CacheRigAngles@L644, TransferMaskDemoController.ApplyJoints@L3785, RobotRig.RobotRig@L181` | `RobotRig.RobotRig@L181` | 对象实例生命周期 |
| `Joint3` | `Node2D` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskDemoController.ValidateRig@L581, TransferMaskDemoController.ValidateRigGeometryAgainstProfile@L590, TransferMaskDemoController.CacheRigAngles@L644, TransferMaskDemoCon…` | `RobotRig.RobotRig@L181` | 对象实例生命周期 |
| `Joint4` | `Node2D` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskDemoController.ValidateRig@L581, TransferMaskDemoController.ValidateRigGeometryAgainstProfile@L590, TransferMaskDemoController.CacheRigAngles@L644, TransferMaskDemoCon…` | `RobotRig.RobotRig@L181` | 对象实例生命周期 |
| `EndEffector` | `Node2D` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `EndEffector` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ValidateRig@L581, TransferMaskDemoController.ValidateRigGeometryAgainstProfile@L590, TransferMaskDemoController.ToolLocalOffset@L3763, TransferMaskDemoC…` | `RobotRig.RobotRig@L181` | 对象实例生命周期 |
| `NominalMoverGlobal` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `RobotRig.RobotRig@L181` | `RobotRig.RobotRig@L181` | 对象实例生命周期 |
| `BaseOffsetFromMover` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `BaseOffsetFromMover` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.Arm1MoverGlobalForPath@L2451, TransferMaskDemoController.TryGetBaseGlobalForSample@L2748, Transfe…` | `RobotRig.RobotRig@L181` | 对象实例生命周期 |
| `J2` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskDemoController.CacheRigAngles@L644, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ValidatePathSamples@L1524, TransferMask…` | `TransferMaskDemoController.CacheRigAngles@L644, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ValidatePathSamples@L1524, TransferMask…` | 对象实例生命周期 |
| `J3` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskDemoController.CacheRigAngles@L644, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ValidatePathSamples@L1524, TransferMask…` | `TransferMaskDemoController.CacheRigAngles@L644, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ValidatePathSamples@L1524, TransferMask…` | 对象实例生命周期 |
| `J4` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskDemoController.CacheRigAngles@L644, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ValidatePathSamples@L1524, TransferMask…` | `TransferMaskDemoController.CacheRigAngles@L644, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ValidatePathSamples@L1524, TransferMask…` | 对象实例生命周期 |
| `MoverGlobal` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferMaskDemoController.TickArm1GlobalDefaultReturn@L2202, TransferMaskDemoController.TryBuildArm1StationPath@L3350, Arm1ParkPose.Arm1ParkPose@L211` | `Arm1ParkPose.Arm1ParkPose@L211` | 对象实例生命周期 |
| `TcpGlobal` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferMaskDemoController.ValidateArm2FoldedHomeMotionSamples@L1141, TransferMaskDemoController.TryValidateArm2FoldedPoseEnvelope@L1282, TransferMaskDemoController.ValidateArm2Po…` | `Arm1ParkPose.Arm1ParkPose@L211` | 对象实例生命周期 |
| `ToolAngle` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferMaskDemoController.TryGetArm1ParkPoseForStation@L3306, TransferMaskDemoController.TryBuildArm1StationPath@L335…` | `Arm1ParkPose.Arm1ParkPose@L211` | 对象实例生命周期 |
| `Joints` | `PlanarJointPose` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.ValidateArm2FoldedHomeMotionSamples@L1141, TransferMaskDemoController.TryValidateArm2FoldedPoseEn…` | `Arm1ParkPose.Arm1ParkPose@L211` | 对象实例生命周期 |
| `SourcePath` | `TransferStationMotionPath` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `SourcePath` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.TickArm1LocalMotion@L2058, TransferMa…` | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967` | 对象实例生命周期 |
| `TargetPath` | `TransferStationMotionPath` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `TargetPath` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.TickArm1LocalMotion@L2058, TransferMaskDemoController.TickArm1HomeTransfer@L2100, Transfe…` | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967` | 对象实例生命周期 |
| `ActionZeroPlan` | `TransferArm1ActionZeroPlan` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `ActionZeroPlan` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.TickArm1ConstrainedActionZeroTransfer@L2152, TransferMaskDemoController.Arm1ActionZeroTra…` | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967` | 对象实例生命周期 |
| `HasConstrainedActionZeroPlan` | `bool` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `HasConstrainedActionZeroPlan` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.TickArm1ConstrainedActionZeroTransfer@L2152, TransferMaskDemoController.Arm1ActionZeroTra…` | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967` | 对象实例生命周期 |
| `_stations` | `Dictionary<TransferStationId, TransferStationNode>` | `field` / `private` | `new()` | [代码事实] 缓存当前工位或路线状态，供拓扑推进与 UI 查询。 | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.DiscoverSceneData@L651, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.Val…` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_pathEdges` | `List<TransferPathEdge>` | `field` / `private` | `new()` | [代码事实] 缓存当前已构建的路径/计划，供逐帧采样而无需重复规划。 | `TransferMaskDemoController.DiscoverSceneData@L651, TransferMaskDemoController.FindEdge@L2725` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_progressStates` | `List<StationProgressState>` | `field` / `private` | `new()` | [代码事实] 保存当前状态机阶段，决定每帧执行哪个分支。 | `TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.EnterPhase@L…` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_arm1` | `RobotRig` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController._Ready@L278, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.ValidateRequiredNodes@L558, TransferMaskDemoController.ValidateConfig…` | `TransferMaskDemoController._Ready@L278` | 节点或对象实例运行期 |
| `_arm2` | `RobotRig` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController._Ready@L278, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.ValidateRequiredNodes@L558, TransferMaskDemoController.ValidateConfig…` | `TransferMaskDemoController._Ready@L278` | 节点或对象实例运行期 |
| `_arm1BaseAxis` | `TransferBaseAxis` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L2202,…` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_arm1ParkA` | `Arm1ParkPose` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L2202, TransferMaskDemoController.TryGetArm1ParkPoseForStation@L3306` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_arm1ParkB` | `Arm1ParkPose` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryGetArm1ParkPoseForStation@L3306` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_arm1CanonicalActionZero` | `Arm1ParkPose` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.TryBuildArm1CanonicalActionZeroPos…` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_arm1ActionZeroSolution` | `TransferActionZeroSolution` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ValidateRigGeometryAgainstProfile@L590, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryBuildArm1Pose@L3248, Transf…` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_arm2ActionZeroSolution` | `TransferActionZeroSolution` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryCreateArm2FoldedHomeMotion@L1092, TransferMaskDemoController.TryValidateArm2WristTopology@L299…` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_actionZeroProfileFingerprint` | `TransferActionZeroProfileFingerprint` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ValidateActionZeroProfileUnchanged@L612, TransferMaskDemoController.ValidateConfiguration@L675` | `TransferMaskDemoController.ValidateConfiguration@L675` | 节点或对象实例运行期 |
| `_arm2ActionZeroCompatibility` | `TransferActionZeroCompatibilityOverride` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ValidateActionZeroProfileUnchanged@L612, TransferMaskDemoController.ValidateConfiguration@L675` | `TransferMaskDemoController.ValidateConfiguration@L675` | 节点或对象实例运行期 |
| `_arm1TransferMotion` | `Arm1TransferMotion` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoContr…` | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.CompleteTransfer@L2668` | 节点或对象实例运行期 |
| `_arm2ActionZeroCalibration` | `TransferArm2ActionZeroCalibration` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryCreateArm2PolarMotion@L1046, TransferMaskDemoController.ApplyArm2PolarPose@L2818, TransferMask…` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_arm2TransferMotion` | `TransferPolarMotionPath` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.TickTransferPhase@L1821, TransferMaskDemoController.TickA…` | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.CompleteTransfer@L2668` | 节点或对象实例运行期 |
| `_arm2FoldedHomeMotion` | `TransferArm2FoldedHomeMotion` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.TickArm2FoldedHomeTransfer@L2480, TransferMaskDemoControl…` | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.CompleteTransfer@L2668` | 节点或对象实例运行期 |
| `_arm2FoldedHomeLastElapsed` | `float` | `field` / `private` | `-1f` | [代码事实] 保存阶段或动画累计时间，用于时间参数化。 | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.ApplyArm2FoldedHomePose@L2511, TransferMaskDemoController…` | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.ApplyArm2FoldedHomePose@L2511, TransferMaskDemoController…` | 节点或对象实例运行期 |
| `_arm2CommandReady` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.ApplyWaitingPose@L1635, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.ApplyA…` | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.ApplyWaitingPose@L1635, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.ApplyA…` | 节点或对象实例运行期 |
| `_arm2LastCommandedTcp` | `Vector2` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ApplyArm2FoldedHomePose@L2511, TransferMaskDemoController.ApplyArm2PolarPose@L2818` | `TransferMaskDemoController.ApplyArm2FoldedHomePose@L2511, TransferMaskDemoController.ApplyArm2PolarPose@L2818` | 节点或对象实例运行期 |
| `_activeRig` | `RobotRig` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.TickTransferPhase@L1821, TransferMaskDemoController.Begin…` | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.BeginArm1GlobalDefaultReturn@L2183, TransferMaskDemoContr…` | 节点或对象实例运行期 |
| `_route` | `TransferRouteDefinition` | `field` / `private` | 未显式初始化 | [代码事实] 缓存当前工位或路线状态，供拓扑推进与 UI 查询。 | `TransferMaskDemoController._Ready@L278, TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.RunNext@L437, TransferMaskDemoController.ResetDemo@L503, TransferMa…` | `TransferMaskDemoController._Ready@L278, TransferMaskDemoController.SelectRoute@L394` | 节点或对象实例运行期 |
| `_activeEdge` | `TransferPathEdge` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.CompleteTransfer@L2668, TransferMaskDemoController.ApplyA…` | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.CompleteTransfer@L2668` | 节点或对象实例运行期 |
| `_sourceStation` | `TransferStationNode` | `field` / `private` | 未显式初始化 | [代码事实] 缓存当前工位或路线状态，供拓扑推进与 UI 查询。 | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoContr…` | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.CompleteTransfer@L2668` | 节点或对象实例运行期 |
| `_targetStation` | `TransferStationNode` | `field` / `private` | 未显式初始化 | [代码事实] 缓存当前工位或路线状态，供拓扑推进与 UI 查询。 | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoContr…` | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.CompleteTransfer@L2668` | 节点或对象实例运行期 |
| `_waferCarrier` | `TransferArmId` | `field` / `private` | `TransferArmId.None` | [代码事实] 保存晶圆所在工位或承载机械臂的运行时归属。 | `TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.TickTransfer…` | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.TickTransferPhase@L1821, TransferMaskDemoController.TickArm1LocalMotion@L2058, TransferMaskDemoController.Tic…` | 节点或对象实例运行期 |
| `_waferStation` | `TransferStationId` | `field` / `private` | `TransferStationId.F01` | [代码事实] 缓存当前工位或路线状态，供拓扑推进与 UI 查询。 | `TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.ApplyWaitingPose@L1635, TransferMaskDemoController.StartNextTran…` | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.EnterPhase@L2645` | 节点或对象实例运行期 |
| `_phase` | `TransferExecutionPhase` | `field` / `private` | `TransferExecutionPhase.Idle` | [代码事实] 保存当前状态机阶段，决定每帧执行哪个分支。 | `TransferMaskDemoController._Process@L323, TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.RunNext@L437, TransferMaskDemoController.TogglePause@L460, Transf…` | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L2202, TransferMaskDemoController.EnterPhase@L2645, TransferMaskDemoController.Co…` | 节点或对象实例运行期 |
| `_pathPhase` | `TransferPathPhase` | `field` / `private` | `TransferPathPhase.None` | [代码事实] 保存当前状态机阶段，决定每帧执行哪个分支。 | `TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.ResetProgres…` | `TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.ResetProgres…` | 节点或对象实例运行期 |
| `_activeEdgeReverse` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.ApplyActiveEdgePose@L2778` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_initialized` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController._Ready@L278, TransferMaskDemoController._Process@L323, TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.RunNext@L437, TransferMas…` | `TransferMaskDemoController._Ready@L278` | 节点或对象实例运行期 |
| `_configurationValid` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController._Ready@L278, TransferMaskDemoController.RunNext@L437, TransferMaskDemoController.EmitProgress@L3870` | `TransferMaskDemoController._Ready@L278` | 节点或对象实例运行期 |
| `_routeAligned` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 缓存当前工位或路线状态，供拓扑推进与 UI 查询。 | `TransferMaskDemoController._Process@L323, TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.RunNext@L437, TransferMaskDemoController.SetContinuousEnabled@L48…` | `TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.ResetProgressForNextCycle@L2695` | 节点或对象实例运行期 |
| `_running` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController._Process@L323, TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.RunNext@L437, TransferMaskDemoController.SetContinuousEnabled@L48…` | `TransferMaskDemoController._Process@L323, TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.RunNext@L437, TransferMaskDemoController.SetContinuousEnabled@L48…` | 节点或对象实例运行期 |
| `_paused` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController._Process@L323, TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.RunNext@L437, TransferMaskDemoController.TogglePause@L460, Transf…` | `TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.RunNext@L437, TransferMaskDemoController.Pause@L471, TransferMaskDemoController.Resume@L480, TransferMaskDe…` | 节点或对象实例运行期 |
| `_cycleComplete` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController._Process@L323, TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.RunNext@L437, TransferMaskDemoController.ResetDemo@L503, Transfer…` | `TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.CompleteTran…` | 节点或对象实例运行期 |
| `_sourceStepIndex` | `int` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.EnterPhase@L…` | `TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.CompleteTransfer@L2668, TransferMaskDemoController.ResetProgress…` | 节点或对象实例运行期 |
| `_phaseTime` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 保存当前状态机阶段，决定每帧执行哪个分支。 | `TransferMaskDemoController._Process@L323, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.TickTransferPhase@L1821, TransferMaskDemoController.TickArm1LocalMo…` | `TransferMaskDemoController._Process@L323, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L2202, TransferMaskDemoController.Enter…` | 节点或对象实例运行期 |
| `_idleDelay` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController._Process@L323, TransferMaskDemoController.RunNext@L437, TransferMaskDemoController.SetContinuousEnabled@L489, TransferMaskDemoController.ResetDemo@L503,…` | `TransferMaskDemoController._Process@L323, TransferMaskDemoController.RunNext@L437, TransferMaskDemoController.SetContinuousEnabled@L489, TransferMaskDemoController.ResetDemo@L503,…` | 节点或对象实例运行期 |
| `_arm1GlobalDefaultIdleTime` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 保存阶段或动画累计时间，用于时间参数化。 | `TransferMaskDemoController._Process@L323, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.TickArm1GlobalD…` | `TransferMaskDemoController._Process@L323, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.TickArm1GlobalD…` | 节点或对象实例运行期 |
| `_arm1AtGlobalDefault` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController._Process@L323, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.TickArm1GlobalD…` | `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L2202` | 节点或对象实例运行期 |
| `_arm1GlobalReturnStartJoints` | `PlanarJointPose` | `field` / `private` | 未显式初始化 | [代码事实] 缓存关节节点或连续角度状态，避免 IK 分支和角度环绕跳变。 | `TransferMaskDemoController.BeginArm1GlobalDefaultReturn@L2183, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L2202` | `TransferMaskDemoController.BeginArm1GlobalDefaultReturn@L2183` | 节点或对象实例运行期 |
| `_arm1GlobalReturnStartMover` | `Vector2` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.BeginArm1GlobalDefaultReturn@L2183, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L2202` | `TransferMaskDemoController.BeginArm1GlobalDefaultReturn@L2183` | 节点或对象实例运行期 |
| `_diagnostic` | `string` | `field` / `private` | `string.Empty` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.EmitProgress…` | `TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.ReportError@…` | 节点或对象实例运行期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public RobotRig( TransferArmId id, Node2D baseMover, Node2D baseOrigin, Node2D joint2, Node2D joint3, Node2D joint4, Node2D endEffector)` | 181-201 | `public` / instance | `(constructor)` | [代码事实] 实现 `RobotRig` 对应的局部计算、状态转换或辅助操作。 |
| `public Arm1ParkPose( Vector2 moverGlobal, Vector2 tcpGlobal, float toolAngle, PlanarJointPose joints)` | 211-221 | `public` / instance | `(constructor)` | [代码事实] 实现 `Arm1ParkPose` 对应的局部计算、状态转换或辅助操作。 |
| `public override void _Ready()` | 278-321 | `public` / instance | `void` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| `public override void _Process(double delta)` | 323-392 | `public` / instance | `void` | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 |
| `public bool SelectRoute(int routeIndex)` | 394-435 | `public` / instance | `bool` | [代码事实] 实现 `SelectRoute` 对应的局部计算、状态转换或辅助操作。 |
| `public void RunNext()` | 437-458 | `public` / instance | `void` | [代码事实] 实现 `RunNext` 对应的局部计算、状态转换或辅助操作。 |
| `public void TogglePause()` | 460-469 | `public` / instance | `void` | [代码事实] 在坐标、角度或表示形式之间转换。 |
| `public void Pause()` | 471-478 | `public` / instance | `void` | [代码事实] 实现 `Pause` 对应的局部计算、状态转换或辅助操作。 |
| `public void Resume()` | 480-487 | `public` / instance | `void` | [代码事实] 实现 `Resume` 对应的局部计算、状态转换或辅助操作。 |
| `public void SetContinuousEnabled(bool enabled)` | 489-501 | `public` / instance | `void` | [代码事实] 更新配置或运行状态，并同步必要的派生显示/缓存。 |
| `public void ResetDemo()` | 503-556 | `public` / instance | `void` | [代码事实] 清空运行态并把工位、晶圆和机械臂恢复到路线初始状态。 |
| `private bool ValidateRequiredNodes()` | 558-579 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private static bool ValidateRig(RobotRig rig)` | 581-588 | `private` / static | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool ValidateRigGeometryAgainstProfile( RobotRig rig, out string error)` | 590-610 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool ValidateActionZeroProfileUnchanged(out string error)` | 612-642 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private static void CacheRigAngles(RobotRig rig)` | 644-649 | `private` / static | `void` | [代码事实] 实现 `CacheRigAngles` 对应的局部计算、状态转换或辅助操作。 |
| `private void DiscoverSceneData()` | 651-673 | `private` / instance | `void` | [代码事实] 实现 `DiscoverSceneData` 对应的局部计算、状态转换或辅助操作。 |
| `private bool ValidateConfiguration(out string error)` | 675-962 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool ValidateRouteLeg( TransferRouteDefinition route, int targetIndex, out string error)` | 964-1044 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool TryCreateArm2PolarMotion( TransferStationNode source, TransferStationNode target, out TransferPolarMotionPath motion, out string error)` | 1046-1073 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private TransferJointSpaceRadialSettings Arm2FoldThroughSettings()` | 1075-1090 | `private` / instance | `TransferJointSpaceRadialSettings` | [代码事实] 实现 `Arm2FoldThroughSettings` 对应的局部计算、状态转换或辅助操作。 |
| `private bool TryCreateArm2FoldedHomeMotion( TransferPolarMotionPath polarMotion, PlanarJointPose? sourceReference, TransferStationNode source, TransferStationNode target, out TransferArm2FoldedHomeMotion motion, out string error)` | 1092-1139 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private bool ValidateArm2FoldedHomeMotionSamples( TransferArm2FoldedHomeMotion motion, TransferStationNode source, TransferStationNode target, out string error)` | 1141-1280 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool TryValidateArm2FoldedPoseEnvelope( TransferArm2FoldedHomeMotion motion, TransferArm2FoldedHomeSample sample, string context, out string error)` | 1282-1331 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool ValidateArm2PolarMotionSamples( TransferPolarMotionPath motion, TransferStationNode source, TransferStationNode target, out string error)` | 1333-1522 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool ValidatePathSamples( TransferPathEdge edge, bool reverse, TransferStationNode source, TransferStationNode target, TransferArmId arm, out string error)` | 1524-1617 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool ValidateArm2RadialTangents( TransferPathEdge edge, bool reverse, TransferStationNode source, TransferStationNode target, Vector2 baseGlobal)` | 1619-1633 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private void ApplyWaitingPose(RobotRig rig)` | 1635-1689 | `private` / instance | `void` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private void StartNextTransfer()` | 1691-1819 | `private` / instance | `void` | [代码事实] 验证当前路线步骤并创建一次源工位到目标工位的搬运计划。 |
| `private void TickTransferPhase()` | 1821-1965 | `private` / instance | `void` | [代码事实] 根据执行阶段分派伸出、停留、缩回和跨工位动作。 |
| `private bool TryPrepareArm1TransferMotion(out string error)` | 1967-2056 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private void TickArm1LocalMotion( bool sourceSide, bool extending, bool carrying, TransferExecutionPhase next)` | 2058-2098 | `private` / instance | `void` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| `private void TickArm1HomeTransfer()` | 2100-2150 | `private` / instance | `void` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| `private void TickArm1ConstrainedActionZeroTransfer()` | 2152-2181 | `private` / instance | `void` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| `private void BeginArm1GlobalDefaultReturn()` | 2183-2200 | `private` / instance | `void` | [代码事实] 实现 `BeginArm1GlobalDefaultReturn` 对应的局部计算、状态转换或辅助操作。 |
| `private void TickArm1GlobalDefaultReturn()` | 2202-2239 | `private` / instance | `void` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| `private bool ApplyArm1ActionZero( TransferStationMotionPath path, TransferStationNode station, string context)` | 2241-2247 | `private` / instance | `bool` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private bool ApplyArm1StationPathSample( TransferStationMotionPath path, float normalizedT, TransferStationNode station, string context)` | 2249-2341 | `private` / instance | `bool` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private bool ApplyArm1JointPose( Vector2 moverGlobal, PlanarJointPose joints, string context)` | 2343-2364 | `private` / instance | `bool` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private float JointTravelDuration(PlanarJointPose from, PlanarJointPose to)` | 2366-2376 | `private` / instance | `float` | [代码事实] 实现 `JointTravelDuration` 对应的局部计算、状态转换或辅助操作。 |
| `private bool TryCreateArm1StationMotionProfile( TransferStationMotionPath path, out ArcLengthMotionProfile profile, out string error)` | 2378-2396 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private float Arm1StationPathDuration( TransferStationMotionPath path)` | 2398-2407 | `private` / instance | `float` | [代码事实] 实现 `Arm1StationPathDuration` 对应的局部计算、状态转换或辅助操作。 |
| `private float Arm1LocalMotionDuration( TransferStationMotionPath path)` | 2409-2413 | `private` / instance | `float` | [代码事实] 实现 `Arm1LocalMotionDuration` 对应的局部计算、状态转换或辅助操作。 |
| `private float Arm1ActionZeroTransferDuration( Arm1TransferMotion motion)` | 2415-2431 | `private` / instance | `float` | [代码事实] 实现 `Arm1ActionZeroTransferDuration` 对应的局部计算、状态转换或辅助操作。 |
| `private float LegacyArm1ActionZeroTransferDuration( TransferStationMotionPath source, TransferStationMotionPath target)` | 2433-2449 | `private` / instance | `float` | [代码事实] 实现 `LegacyArm1ActionZeroTransferDuration` 对应的局部计算、状态转换或辅助操作。 |
| `private Vector2 Arm1MoverGlobalForPath(TransferStationMotionPath path)` | 2451-2454 | `private` / instance | `Vector2` | [代码事实] 实现 `Arm1MoverGlobalForPath` 对应的局部计算、状态转换或辅助操作。 |
| `private static PlanarJointPose LerpJointPose( PlanarJointPose from, PlanarJointPose to, float t)` | 2456-2465 | `private` / static | `PlanarJointPose` | [代码事实] 实现 `LerpJointPose` 对应的局部计算、状态转换或辅助操作。 |
| `private static bool IsFinite(PlanarJointPose pose)` | 2467-2472 | `private` / static | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| `private static bool IsFinite(Vector2 value)` | 2474-2478 | `private` / static | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| `private void TickArm2FoldedHomeTransfer()` | 2480-2509 | `private` / instance | `void` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| `private bool ApplyArm2FoldedHomePose( TransferArm2FoldedHomeMotion motion, float elapsed, string context)` | 2511-2613 | `private` / instance | `bool` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private void TickArm2PolarMotion( TransferPolarMotionSegment segment, float from, float to, float configuredDuration, bool carrying, TransferExecutionPhase next)` | 2615-2643 | `private` / instance | `void` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| `private void EnterPhase(TransferExecutionPhase phase)` | 2645-2666 | `private` / instance | `void` | [代码事实] 切换执行阶段并处理阶段入口副作用。 |
| `private void CompleteTransfer()` | 2668-2693 | `private` / instance | `void` | [代码事实] 提交本次搬运结果并推进路线游标。 |
| `private void ResetProgressForNextCycle()` | 2695-2713 | `private` / instance | `void` | [代码事实] 恢复该对象管理的状态与缓存到确定初值。 |
| `private void InitializeProgressStates()` | 2715-2723 | `private` / instance | `void` | [代码事实] 实现 `InitializeProgressStates` 对应的局部计算、状态转换或辅助操作。 |
| `private TransferPathEdge FindEdge( TransferStationId from, TransferStationId to, TransferArmId arm, out bool reverse)` | 2725-2739 | `private` / instance | `TransferPathEdge` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| `private RobotRig RigFor(TransferArmId arm)` | 2741-2746 | `private` / instance | `RobotRig` | [代码事实] 实现 `RigFor` 对应的局部计算、状态转换或辅助操作。 |
| `private bool TryGetBaseGlobalForSample( RobotRig rig, TransferStationNode source, TransferStationNode target, float normalizedT, out Vector2 baseGlobal, out string error)` | 2748-2776 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private bool ApplyActiveEdgePose(float normalizedT)` | 2778-2816 | `private` / instance | `bool` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private bool ApplyArm2PolarPose( TransferPolarMotionPath motion, TransferPolarMotionSegment segment, float normalizedProgress, string context)` | 2818-2988 | `private` / instance | `bool` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private bool TryValidateArm2WristTopology( TransferPolarMotionPath motion, TransferPolarMotionSample sample, string context, out TransferWristTopologyMetrics metrics, out string error)` | 2990-3037 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool IsArm2ActionZeroSample( TransferPolarMotionPath motion, TransferPolarMotionSample sample)` | 3039-3046 | `private` / instance | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| `private bool ValidateArm2ActionZeroPose( TransferPolarMotionPath motion, TransferPolarMotionSample sample, float joint3, out string error)` | 3048-3081 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool StopForArm2MotionError(string context, string detail)` | 3083-3098 | `private` / instance | `bool` | [代码事实] 实现 `StopForArm2MotionError` 对应的局部计算、状态转换或辅助操作。 |
| `private bool ApplyEdgePose( RobotRig rig, TransferPathEdge edge, bool reverse, TransferStationNode source, TransferStationNode target, float normalizedT, Vector2? arm1MoverOverride = null)` | 3100-3183 | `private` / instance | `bool` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private bool TryGetArm1MoverAtStationDock( TransferStationNode station, out Vector2 moverGlobal, out string error)` | 3185-3215 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private bool TryBuildArm1ParkPose( Vector2 moverGlobal, Marker2D tcpMarker, Marker2D directionMarker, int preferredBendSign, out Arm1ParkPose park, out string error)` | 3217-3246 | `private` / instance | `bool` | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| `private bool TryBuildArm1Pose( Vector2 moverGlobal, Vector2 tcpGlobal, Vector2 toolDirection, int preferredBendSign, out Arm1ParkPose park, out string error)` | 3248-3304 | `private` / instance | `bool` | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| `private bool TryGetArm1ParkPoseForStation( TransferStationNode station, out Arm1ParkPose park, out string error)` | 3306-3348 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private bool TryBuildArm1StationPath( TransferStationNode station, out TransferStationMotionPath path, out string error)` | 3350-3482 | `private` / instance | `bool` | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| `private bool TryBuildArm1CanonicalActionZeroPose( TransferStationNode station, Vector2 baseGlobal, out PlanarJointPose pose, out string error)` | 3484-3562 | `private` / instance | `bool` | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| `private bool TryGetArm1MoverForSample( TransferStationNode source, TransferStationNode target, float normalizedT, out Vector2 moverGlobal, out string error)` | 3564-3607 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private bool ValidateArm1BaseCalibrationUnchanged(out string error)` | 3609-3632 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool TryWriteArm1BasePosition(Vector2 requestedMoverGlobal, string context)` | 3634-3649 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private bool StopForArm1BaseError(string context, string detail)` | 3651-3663 | `private` / instance | `bool` | [代码事实] 实现 `StopForArm1BaseError` 对应的局部计算、状态转换或辅助操作。 |
| `private bool TrySolvePose( RobotRig rig, Vector2 baseGlobal, Vector2 targetGlobal, Vector2 toolDirection, bool allowProjection, out float theta1, out float theta2, out float theta3, out float residual, int preferredBendSign = 0)` | 3665-3748 | `private` / instance | `bool` | [代码事实] 尝试求解运动学或约束方程，并以布尔值与错误文本报告结果。 |
| `private Vector2 ComputeEndEffectorPosition( RobotRig rig, float j2, float j3, float j4, Vector2 baseGlobal)` | 3750-3761 | `private` / instance | `Vector2` | [代码事实] 实现 `ComputeEndEffectorPosition` 对应的局部计算、状态转换或辅助操作。 |
| `private Vector2 ToolLocalOffset(RobotRig rig)` | 3763-3766 | `private` / instance | `Vector2` | [代码事实] 在坐标、角度或表示形式之间转换。 |
| `private static Vector2 ToolDirectionForSample( Vector2 baseGlobal, Vector2 tcpGlobal, Vector2 fallback)` | 3768-3777 | `private` / static | `Vector2` | [代码事实] 在坐标、角度或表示形式之间转换。 |
| `private Vector2 PickupGlobalPosition(RobotRig rig)` | 3779-3783 | `private` / instance | `Vector2` | [代码事实] 实现 `PickupGlobalPosition` 对应的局部计算、状态转换或辅助操作。 |
| `private static void ApplyJoints(RobotRig rig, float j2, float j3, float j4)` | 3785-3793 | `private` / static | `void` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private static void RestoreRigAngles(RobotRig rig, float j2, float j3, float j4)` | 3795-3800 | `private` / static | `void` | [代码事实] 实现 `RestoreRigAngles` 对应的局部计算、状态转换或辅助操作。 |
| `private void RefreshWafer()` | 3802-3821 | `private` / instance | `void` | [代码事实] 实现 `RefreshWafer` 对应的局部计算、状态转换或辅助操作。 |
| `private float ArrivalProgress()` | 3823-3868 | `private` / instance | `float` | [代码事实] 实现 `ArrivalProgress` 对应的局部计算、状态转换或辅助操作。 |
| `private void EmitProgress()` | 3870-3897 | `private` / instance | `void` | [代码事实] 实现 `EmitProgress` 对应的局部计算、状态转换或辅助操作。 |
| `private TransferWristSideSnapshot BuildWristSideSnapshot( RobotRig rig, TransferActionZeroSolution actionZero)` | 3899-3950 | `private` / instance | `TransferWristSideSnapshot` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| `private void ReportError(string message)` | 3952-3956 | `private` / instance | `void` | [代码事实] 实现 `ReportError` 对应的局部计算、状态转换或辅助操作。 |
| `private float ScaledDuration(float configuredDuration)` | 3958-3963 | `private` / instance | `float` | [代码事实] 实现 `ScaledDuration` 对应的局部计算、状态转换或辅助操作。 |
| `private static float Ease(float t)` | 3965-3969 | `private` / static | `float` | [代码事实] 实现 `Ease` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 AngleToVector(float angle)` | 3971-3974 | `private` / static | `Vector2` | [代码事实] 实现 `AngleToVector` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 Rotate(Vector2 vector, float angle)` | 3976-3983 | `private` / static | `Vector2` | [代码事实] 实现 `Rotate` 对应的局部计算、状态转换或辅助操作。 |
| `private static float WrapAngle(float angle)` | 3985-3992 | `private` / static | `float` | [代码事实] 实现 `WrapAngle` 对应的局部计算、状态转换或辅助操作。 |
| `private static float AngleDelta(float from, float to)` | 3994-3997 | `private` / static | `float` | [代码事实] 实现 `AngleDelta` 对应的局部计算、状态转换或辅助操作。 |
| `private static float UnwrapNear(float reference, float angle)` | 3999-4002 | `private` / static | `float` | [代码事实] 实现 `UnwrapNear` 对应的局部计算、状态转换或辅助操作。 |
| `private void PrintArm1ActionZeroPlan( TransferArm1ActionZeroPlan plan)` | 4004-4031 | `private` / instance | `void` | [代码事实] 实现 `PrintArm1ActionZeroPlan` 对应的局部计算、状态转换或辅助操作。 |
| `private static float Cross(Vector2 a, Vector2 b)` | 4033-4036 | `private` / static | `float` | [代码事实] 实现 `Cross` 对应的局部计算、状态转换或辅助操作。 |
| `private static string FormatJoints(PlanarJointPose pose)` | 4038-4044 | `private` / static | `string` | [代码事实] 实现 `FormatJoints` 对应的局部计算、状态转换或辅助操作。 |
| `private static string FormatVector(Vector2 value)` | 4046-4049 | `private` / static | `string` | [代码事实] 实现 `FormatVector` 对应的局部计算、状态转换或辅助操作。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-4 | `using Godot; / using System; / …` | [代码事实] 引入本块所需命名空间。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 5-6 | `public partial class TransferMaskDemoController : Node2D` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 7-7 | `[ExportGroup("Arm 1 - X moving base")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 8-8 | `[Export] public Node2D Arm1BaseMover { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 9-9 | `[Export] public Node2D Arm1BaseOrigin { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 10-10 | `[Export] public Node2D Arm1Joint2 { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 11-11 | `[Export] public Node2D Arm1Joint3 { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 12-12 | `[Export] public Node2D Arm1Joint4 { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 13-14 | `[Export] public Node2D Arm1EndEffector { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 15-15 | `[ExportGroup("Arm 1 base axis calibration")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 16-16 | `[Export] public Marker2D Arm1DockA { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 17-17 | `[Export] public Marker2D Arm1DockB { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 18-18 | `[Export(PropertyHint.Range, "0.01,10,0.01")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 19-20 | `public float Arm1BaseAxisTolerance { get; set; } = 0.5f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 21-21 | `[ExportGroup("Arm 1 park pose calibration")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 22-22 | `[Export] public Marker2D Arm1ParkTcpA { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 23-23 | `[Export] public Marker2D Arm1ParkDirectionA { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 24-24 | `[Export] public Marker2D Arm1ParkTcpB { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 25-25 | `[Export] public Marker2D Arm1ParkDirectionB { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 26-26 | `[Export(PropertyHint.Range, "-1,1,2")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 27-27 | `public int Arm1ParkBendSign { get; set; } = 1;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 28-28 | `[Export] public float Arm1ParkDirectionToleranceDegrees { get; set; } = 1f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 29-29 | `[Export(PropertyHint.Range, "0.1,120,0.1")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 30-31 | `public float Arm1GlobalDefaultIdleDelay { get; set; } = 8f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 32-32 | `[ExportGroup("Arm 1 action zero calibration")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 33-33 | `[Export] public Marker2D Arm1ActionZeroTcpReference { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 34-34 | `[Export] public Marker2D Arm1ActionZeroDirectionReference { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 35-35 | `[Export(PropertyHint.Range, "0.01,2,0.01")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 36-36 | `public float Arm1ActionZeroJointToleranceDegrees { get; set; } = 0.1f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 37-39 | `[Export] public Arm1HomeTransferMode Arm1HomeTransferMode { get; set; } = / global::Arm1HomeTransferMode.ConstrainedActionZero;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 40-40 | `[ExportGroup("Arm 1 station motion")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 41-41 | `[Export] public float Arm1CenterLineTolerance { get; set; } = 8f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 42-42 | `[Export] public float Arm1RadialClearance { get; set; } = 35f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 43-43 | `[Export] public float Arm1TransitionTrimDistance { get; set; } = 24f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 44-44 | `[Export(PropertyHint.Range, "0.15,0.75,0.01")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 45-45 | `public float Arm1BezierHandleRatio { get; set; } = 0.42f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 46-46 | `[Export] public float Arm1WristSingularityMargin { get; set; } = 20f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 47-47 | `[Export(PropertyHint.Range, "1,170,1")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 48-48 | `public float Arm1MaxRadialJointTravelDegrees { get; set; } = 85f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 49-49 | `[Export(PropertyHint.Range, "50,1200,10")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 50-50 | `public float Arm1EndEffectorSpeedPxPerSecond { get; set; } = 110f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 51-51 | `[Export(PropertyHint.Range, "0.02,0.50,0.01")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 52-53 | `public float Arm1MotionRampDuration { get; set; } = 0.08f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 54-54 | `[ExportGroup("Arm 2 - fixed chamber center")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 55-55 | `[Export] public Node2D Arm2BaseOrigin { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 56-56 | `[Export] public Node2D Arm2Joint2 { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 57-57 | `[Export] public Node2D Arm2Joint3 { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 58-58 | `[Export] public Node2D Arm2Joint4 { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 59-59 | `[Export] public Node2D Arm2EndEffector { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 60-60 | `[Export] public Marker2D Arm2ActionZeroTcp { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 61-61 | `[Export(PropertyHint.Range, "0.001,5,0.001")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 62-63 | `public float Arm2PolarInterlockTolerance { get; set; } = 0.05f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 64-64 | `[ExportGroup("Arm 2 planned fold-through")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 65-65 | `[Export] public bool Arm2UsePlannedFoldThrough { get; set; } = true;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 66-66 | `[Export(PropertyHint.Range, "0.02,0.50,0.01")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 67-67 | `public float Arm2FoldThroughRampDuration { get; set; } = 0.08f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 68-68 | `[Export(PropertyHint.Range, "1,90,0.1")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 69-69 | `public float Arm2FoldThroughMaxJointTravelDegrees { get; set; } = 45f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 70-70 | `[Export(PropertyHint.Range, "0.0001,1,0.0001")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 71-71 | `public float Arm2FoldThroughEqualLinkTolerance { get; set; } = 0.01f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 72-72 | `[Export(PropertyHint.Range, "0.01,2,0.01")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 73-73 | `public float Arm2FoldThroughAlignmentToleranceDegrees { get; set; } = 0.1f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 74-74 | `[Export(PropertyHint.Range, "0,20,0.01")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 75-75 | `public float Arm2FoldThroughSingularEnterDistance { get; set; } = 0.5f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 76-76 | `[Export(PropertyHint.Range, "0.01,30,0.01")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 77-77 | `public float Arm2FoldThroughSingularExitDistance { get; set; } = 1f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 78-78 | `[Export(PropertyHint.Range, "64,8192,64")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 79-79 | `public int Arm2FoldThroughSearchSamples { get; set; } = 2048;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 80-80 | `[Export(PropertyHint.Range, "64,4096,64")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 81-81 | `public int Arm2FoldThroughValidationSamples { get; set; } = 512;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 82-82 | `[Export(PropertyHint.Range, "64,4096,64")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 83-83 | `public int Arm2FoldThroughArcLengthSamples { get; set; } = 512;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 84-84 | `[Export(PropertyHint.Range, "0.01,10,0.01")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 85-87 | `public float Arm2FoldThroughRuntimeStepToleranceDegrees { get; set; } = / 0.5f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 88-88 | `[ExportGroup("Shared action zero")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 89-89 | `[Export] public TransferActionZeroProfile ActionZeroProfile { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 90-90 | `[Export] public bool Arm2UseCompatibilityTargetBendOverride { get; set; } = true;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 91-91 | `[Export(PropertyHint.Range, "1,179,0.1")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 92-92 | `public float Arm2CompatibilityTargetBendDegrees { get; set; } = 170f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 93-93 | `[Export] public bool Arm2UseCompatibilityWristSideOverride { get; set; } = true;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 94-94 | `[Export]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 95-96 | `public TransferActionZeroWristSide Arm2CompatibilityWristSide { get; set; } = / TransferActionZeroWristSide.Front;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 97-97 | `[Export(PropertyHint.Range, "0.01,2,0.01")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 98-99 | `public float ActionZeroBendToleranceDegrees { get; set; } = 0.1f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 100-100 | `[ExportGroup("Scene data")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 101-101 | `[Export] public Node StationsRoot { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 102-102 | `[Export] public Node PathsRoot { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 103-103 | `[Export] public Polygon2D Arm2AllowedMotionArea { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 104-105 | `[Export] public Sprite2D Wafer { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 106-106 | `[ExportGroup("Routes")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 107-107 | `[Export] public Godot.Collections.Array<TransferRouteDefinition> Routes { get; set; } = new();` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 108-108 | `[Export] public int DefaultRouteIndex { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 109-110 | `[Export] public bool ContinuousEnabled { get; set; } = true;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 111-111 | `[ExportGroup("Rig pickup binding")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 112-113 | `[Export] public Vector2 PickupLocalOffset { get; set; } = new(41f, 0f);` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 114-114 | `[ExportGroup("Path sampling")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 115-115 | `[Export(PropertyHint.Range, "0.05,0.45,0.01")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 116-116 | `public float CurveApproachFraction { get; set; } = 0.20f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 117-117 | `[Export] public float TangentSampleDistance { get; set; } = 4f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 118-118 | `[Export] public float PathEndpointTolerance { get; set; } = 2f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 119-119 | `[Export] public float PathResidualTolerance { get; set; } = 2f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 120-120 | `[Export] public int PathValidationSamples { get; set; } = 48;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 121-121 | `[Export] public float Arm2RadialTangentToleranceDegrees { get; set; } = 70f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 122-123 | `[Export] public float ValidationJointStepLimitDegrees { get; set; } = 170f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 124-124 | `[ExportGroup("Motion timing")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 125-125 | `[Export] public float MotionSpeedDegPerSecond { get; set; } = 90f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 126-126 | `[Export] public float ReferenceMotionSpeedDegPerSecond { get; set; } = 90f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 127-127 | `[Export] public float ExtendToPickDuration { get; set; } = 0.65f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 128-128 | `[Export] public float PickDwellDuration { get; set; } = 0.28f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 129-129 | `[Export] public float RetractFromPickDuration { get; set; } = 0.55f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 130-130 | `[Export] public float HomeTransferDuration { get; set; } = 1.60f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 131-131 | `[Export] public float ExtendToPlaceDuration { get; set; } = 0.55f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 132-132 | `[Export] public float PlaceDwellDuration { get; set; } = 0.28f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 133-133 | `[Export] public float RetractFromPlaceDuration { get; set; } = 0.55f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 134-135 | `[Export] public float AutoLoopDelay { get; set; } = 0.25f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 136-136 | `[ExportGroup("Diagnostics")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 137-137 | `[Export] public bool DebugActionZeroTransfer { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 138-138 | `[Export] public bool DebugBendMetrics { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 139-140 | `[Export] public bool DebugStationParameters { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 141-142 | `public event Action<TransferProgressSnapshot> ProgressChanged;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 143-143 | `public int SelectedRouteIndex { get; private set; } = -1;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 144-144 | `public float Link1Length => ActionZeroProfile?.Link1Length ?? float.NaN;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 145-145 | `public float Link2Length => ActionZeroProfile?.Link2Length ?? float.NaN;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 146-146 | `public float ReachEpsilon => ActionZeroProfile?.ReachEpsilon ?? float.NaN;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 147-147 | `public int Arm1ActionZeroBendSign => _arm1ActionZeroSolution.BendSign;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 148-149 | `public float Arm1ActionZeroTargetBendDegrees => / Mathf.RadToDeg(_arm1ActionZeroSolution.TargetBendRadians);` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 150-151 | `public TransferActionZeroWristSide Arm1ActionZeroExpectedWristSide => / _arm1ActionZeroSolution.WristSide;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 152-153 | `public int Arm1ActionZeroWristSideSign => / _arm1ActionZeroSolution.WristSideSign;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 154-155 | `public float Arm1ActionZeroSignedWristDistance => / _arm1ActionZeroSolution.SignedWristDistance;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 156-156 | `public int Arm2ActionZeroBendSign => _arm2ActionZeroSolution.BendSign;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 157-158 | `public float Arm2ActionZeroTargetBendDegrees => / Mathf.RadToDeg(_arm2ActionZeroSolution.TargetBendRadians);` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 159-160 | `public TransferActionZeroWristSide Arm2ActionZeroExpectedWristSide => / _arm2ActionZeroSolution.WristSide;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 161-162 | `public int Arm2ActionZeroWristSideSign => / _arm2ActionZeroSolution.WristSideSign;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 163-165 | `public float Arm2ActionZeroSignedWristDistance => / _arm2ActionZeroSolution.SignedWristDistance;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 166-167 | `private sealed class RobotRig` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 168-168 | `public readonly TransferArmId Id;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 169-169 | `public readonly Node2D BaseMover;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 170-170 | `public readonly Node2D BaseOrigin;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 171-171 | `public readonly Node2D Joint2;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 172-172 | `public readonly Node2D Joint3;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 173-173 | `public readonly Node2D Joint4;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 174-174 | `public readonly Node2D EndEffector;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 175-175 | `public readonly Vector2 NominalMoverGlobal;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 176-176 | `public readonly Vector2 BaseOffsetFromMover;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 177-177 | `public float J2;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 178-178 | `public float J3;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 179-180 | `public float J4;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 204-205 | `private readonly struct Arm1ParkPose` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 206-206 | `public readonly Vector2 MoverGlobal;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 207-207 | `public readonly Vector2 TcpGlobal;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 208-208 | `public readonly float ToolAngle;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 209-210 | `public readonly PlanarJointPose Joints;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 224-225 | `private sealed class Arm1TransferMotion` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 226-226 | `public TransferStationMotionPath SourcePath;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 227-227 | `public TransferStationMotionPath TargetPath;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 228-228 | `public TransferArm1ActionZeroPlan ActionZeroPlan;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 229-231 | `public bool HasConstrainedActionZeroPlan;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 232-232 | `private readonly Dictionary<TransferStationId, TransferStationNode> _stations = new();` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 233-233 | `private readonly List<TransferPathEdge> _pathEdges = new();` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 234-235 | `private readonly List<StationProgressState> _progressStates = new();` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 236-236 | `private RobotRig _arm1;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 237-237 | `private RobotRig _arm2;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 238-238 | `private TransferBaseAxis _arm1BaseAxis;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 239-239 | `private Arm1ParkPose _arm1ParkA;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 240-240 | `private Arm1ParkPose _arm1ParkB;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 241-241 | `private Arm1ParkPose _arm1CanonicalActionZero;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 242-242 | `private TransferActionZeroSolution _arm1ActionZeroSolution;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 243-243 | `private TransferActionZeroSolution _arm2ActionZeroSolution;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 244-244 | `private TransferActionZeroProfileFingerprint _actionZeroProfileFingerprint;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 245-245 | `private TransferActionZeroCompatibilityOverride _arm2ActionZeroCompatibility;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 246-246 | `private Arm1TransferMotion _arm1TransferMotion;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 247-247 | `private TransferArm2ActionZeroCalibration _arm2ActionZeroCalibration;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 248-248 | `private TransferPolarMotionPath _arm2TransferMotion;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 249-249 | `private TransferArm2FoldedHomeMotion _arm2FoldedHomeMotion;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 250-250 | `private float _arm2FoldedHomeLastElapsed = -1f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 251-251 | `private bool _arm2CommandReady;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 252-252 | `private Vector2 _arm2LastCommandedTcp;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 253-253 | `private RobotRig _activeRig;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 254-254 | `private TransferRouteDefinition _route;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 255-255 | `private TransferPathEdge _activeEdge;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 256-256 | `private TransferStationNode _sourceStation;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 257-257 | `private TransferStationNode _targetStation;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 258-258 | `private TransferArmId _waferCarrier = TransferArmId.None;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 259-259 | `private TransferStationId _waferStation = TransferStationId.F01;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 260-260 | `private TransferExecutionPhase _phase = TransferExecutionPhase.Idle;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 261-261 | `private TransferPathPhase _pathPhase = TransferPathPhase.None;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 262-262 | `private bool _activeEdgeReverse;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 263-263 | `private bool _initialized;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 264-264 | `private bool _configurationValid;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 265-265 | `private bool _routeAligned;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 266-266 | `private bool _running;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 267-267 | `private bool _paused;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 268-268 | `private bool _cycleComplete;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 269-269 | `private int _sourceStepIndex;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 270-270 | `private float _phaseTime;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 271-271 | `private float _idleDelay;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 272-272 | `private float _arm1GlobalDefaultIdleTime;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 273-273 | `private bool _arm1AtGlobalDefault;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 274-274 | `private PlanarJointPose _arm1GlobalReturnStartJoints;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 275-275 | `private Vector2 _arm1GlobalReturnStartMover;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 276-277 | `private string _diagnostic = string.Empty;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public RobotRig( TransferArmId id, Node2D baseMover, Node2D baseOrigin, Node2D joint2, Node2D joint3, Node2D joint4, Node2D endEffector)`

| 项目 | 内容 |
|---|---|
| 方法名 | `RobotRig` |
| 行号 | `TransferMaskDemoController.cs:L181-L201` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `TransferArmId id`<br>`Node2D baseMover`<br>`Node2D baseOrigin`<br>`Node2D joint2`<br>`Node2D joint3`<br>`Node2D joint4`<br>`Node2D endEffector` |
| 主要作用 | [代码事实] 实现 `RobotRig` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Id, BaseMover, BaseOrigin, Joint2, Joint3, Joint4, EndEffector, NominalMoverGlobal, BaseOffsetFromMover` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 181-192 | `public RobotRig( / TransferArmId id, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 193-201 | `Joint2 = joint2; / Joint3 = joint3; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `public Arm1ParkPose( Vector2 moverGlobal, Vector2 tcpGlobal, float toolAngle, PlanarJointPose joints)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Arm1ParkPose` |
| 行号 | `TransferMaskDemoController.cs:L211-L221` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `Vector2 moverGlobal`<br>`Vector2 tcpGlobal`<br>`float toolAngle`<br>`PlanarJointPose joints` |
| 主要作用 | [代码事实] 实现 `Arm1ParkPose` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `MoverGlobal, TcpGlobal, ToolAngle, Joints` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 211-221 | `public Arm1ParkPose( / Vector2 moverGlobal, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `public override void _Ready()`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Ready` |
| 行号 | `TransferMaskDemoController.cs:L278-L321` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_arm1, _arm2, _configurationValid, _initialized, SelectedRouteIndex, _route` |
| 调用的方法 | [代码事实] `ValidateRequiredNodes, ReportError, SetProcess, EmitProgress, CacheRigAngles, DiscoverSceneData, ValidateConfiguration, Mathf.Clamp, ResetDemo` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 278-289 | `public override void _Ready() / _arm1 = new RobotRig( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 290-295 | `null, / Arm2BaseOrigin, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 297-303 | `if (!ValidateRequiredNodes()) / ReportError("TransferMaskDemoController: required scene node bindings are missing."); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 305-316 | `CacheRigAngles(_arm1); / CacheRigAngles(_arm2); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 317-321 | `_initialized = true; / SelectedRouteIndex = Mathf.Clamp(DefaultRouteIndex, 0, Routes.Count - 1); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `public override void _Process(double delta)`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Process` |
| 行号 | `TransferMaskDemoController.cs:L323-L392` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `double delta` |
| 主要作用 | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_running, _arm1GlobalDefaultIdleTime, _idleDelay, _phaseTime` |
| 调用的方法 | [代码事实] `EmitProgress, ValidateActionZeroProfileUnchanged, ReportError, Mathf.Max, BeginArm1GlobalDefaultReturn, ResetProgressForNextCycle, StartNextTransfer, TickTransferPhase, RefreshWafer` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 323-326 | `public override void _Process(double delta) / if (!_initialized) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 328-332 | `if (_paused) / EmitProgress(); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 334-342 | `if (_phase != TransferExecutionPhase.Idle && / !ValidateActionZeroProfileUnchanged( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 344-355 | `float dt = (float)delta; / if (_phase == TransferExecutionPhase.Idle) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 356-358 | `BeginArm1GlobalDefaultReturn();` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 360-362 | `EmitProgress(); / return;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 364-368 | `if (!_running \|\| !ContinuousEnabled \|\| !_routeAligned) / EmitProgress(); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 370-376 | `_idleDelay -= dt; / if (_idleDelay <= 0f) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 378-380 | `EmitProgress(); / return;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 382-386 | `if (!_running) / EmitProgress(); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 388-392 | `_phaseTime += dt; / TickTransferPhase(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public bool SelectRoute(int routeIndex)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SelectRoute` |
| 行号 | `TransferMaskDemoController.cs:L394-L435` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `int routeIndex` |
| 主要作用 | [代码事实] 实现 `SelectRoute` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `SelectedRouteIndex, _route, _sourceStepIndex, _pathPhase, _cycleComplete, _running, _paused, _routeAligned, _progressStates[0], _diagnostic` |
| 调用的方法 | [代码事实] `ReportError, EmitProgress, _route.PhaseForTargetStep, InitializeProgressStates` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.BeginTrace@L132, TransferMaskHeadlessSmoke.StartRoute@L363, TransferProgressPanel.OnRouteSelected@L85` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 394-401 | `public bool SelectRoute(int routeIndex) / if (!_initialized \|\| _phase != TransferExecutionPhase.Idle) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 403-408 | `if (routeIndex < 0 \|\| routeIndex >= Routes.Count) / ReportError($"Route index {routeIndex} is outside the configured route collection."); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 410-417 | `SelectedRouteIndex = routeIndex; / _route = Routes[routeIndex]; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 419-430 | `_routeAligned = _waferCarrier == TransferArmId.None && / _waferStation == _route.Steps[0].Station; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 431-435 | `EmitProgress(); / return _routeAligned;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public void RunNext()`

| 项目 | 内容 |
|---|---|
| 方法名 | `RunNext` |
| 行号 | `TransferMaskDemoController.cs:L437-L458` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `RunNext` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_paused, _running, _idleDelay` |
| 调用的方法 | [代码事实] `ReportError, EmitProgress, ResetProgressForNextCycle, StartNextTransfer` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.BeginTrace@L132, TransferMaskArmMotionTrace.DriveFullCycle@L186, TransferMaskVisualCapture._Process@L64, TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickFullCycle@L223, TransferMaskHeadlessSmoke.StartRoute@L363` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 437-440 | `public void RunNext() / if (!_initialized \|\| !_configurationValid \|\| _phase != TransferExecutionPhase.Idle) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 442-448 | `if (!_routeAligned) / ReportError( / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 450-458 | `if (_cycleComplete) / ResetProgressForNextCycle(); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `public void TogglePause()`

| 项目 | 内容 |
|---|---|
| 方法名 | `TogglePause` |
| 行号 | `TransferMaskDemoController.cs:L460-L469` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 在坐标、角度或表示形式之间转换。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Resume, Pause` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 460-463 | `public void TogglePause() / if (!_initialized \|\| _phase == TransferExecutionPhase.Idle) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 465-469 | `if (_paused) / Resume(); / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `public void Pause()`

| 项目 | 内容 |
|---|---|
| 方法名 | `Pause` |
| 行号 | `TransferMaskDemoController.cs:L471-L478` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `Pause` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_paused` |
| 调用的方法 | [代码事实] `EmitProgress` |
| 被谁调用 | [代码事实] `TransferMaskVisualCapture._Process@L64, TransferMaskDemoController.TogglePause@L460, TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 471-474 | `public void Pause() / if (!_initialized \|\| _phase == TransferExecutionPhase.Idle \|\| _paused) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 476-478 | `_paused = true; / EmitProgress();` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public void Resume()`

| 项目 | 内容 |
|---|---|
| 方法名 | `Resume` |
| 行号 | `TransferMaskDemoController.cs:L480-L487` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `Resume` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_paused` |
| 调用的方法 | [代码事实] `EmitProgress` |
| 被谁调用 | [代码事实] `TransferMaskVisualCapture._Process@L64, TransferMaskDemoController.TogglePause@L460, TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 480-483 | `public void Resume() / if (!_initialized \|\| _phase == TransferExecutionPhase.Idle \|\| !_paused) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 485-487 | `_paused = false; / EmitProgress();` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public void SetContinuousEnabled(bool enabled)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SetContinuousEnabled` |
| 行号 | `TransferMaskDemoController.cs:L489-L501` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `bool enabled` |
| 主要作用 | [代码事实] 更新配置或运行状态，并同步必要的派生显示/缓存。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `ContinuousEnabled, _running, _idleDelay` |
| 调用的方法 | [代码事实] `EmitProgress` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.BeginTrace@L132, TransferMaskVisualCapture._Ready@L31, TransferMaskVisualCapture._Process@L64, TransferMaskHeadlessSmoke._Ready@L56, TransferMaskHeadlessSmoke.TickFullCycle@L223, TransferMaskHeadlessSmoke.TickContinuousRestart@L253` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 489-498 | `public void SetContinuousEnabled(bool enabled) / ContinuousEnabled = enabled; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 500-501 | `EmitProgress();` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public void ResetDemo()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ResetDemo` |
| 行号 | `TransferMaskDemoController.cs:L503-L556` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 清空运行态并把工位、晶圆和机械臂恢复到路线初始状态。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_phase, _pathPhase, _phaseTime, _idleDelay, _arm1GlobalDefaultIdleTime, _arm1AtGlobalDefault, _sourceStepIndex, _activeRig, _activeEdge, _sourceStation, _targetStation, _arm1TransferMotion, _arm2TransferMotion, _arm2FoldedHomeMotion, _arm2FoldedHomeLastElapsed, _arm2CommandReady, _waferCarrier, _waferStation, _routeAligned, _cycleComplete, _paused, _running, _diagnostic, _progressStates[0]` |
| 调用的方法 | [代码事实] `_route.PhaseForTargetStep, InitializeProgressStates, TryGetArm1MoverAtStationDock, StopForArm1BaseError, EmitProgress, TryWriteArm1BasePosition, ApplyWaitingPose, RefreshWafer` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.BeginTrace@L132, TransferMaskVisualCapture._Ready@L31, TransferMaskDemoController._Ready@L278, TransferMaskHeadlessSmoke.TickShuttleReturnReset@L199, TransferMaskHeadlessSmoke.StartRoute@L363` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 约束 Arm1 的 P 关节只在 DockA-DockB 标定轴上移动。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 503-506 | `public void ResetDemo() / if (!_initialized \|\| _route == null) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 508-519 | `_phase = TransferExecutionPhase.Idle; / _pathPhase = _route.PhaseForTargetStep(1); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 520-531 | `_arm2TransferMotion = null; / _arm2FoldedHomeMotion = null; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 532-543 | `_progressStates[0] = StationProgressState.Completed; / TransferStationNode resetStation = _stations[_waferStation]; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 544-550 | `if (!TryWriteArm1BasePosition( / resetMoverGlobal, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 552-556 | `ApplyWaitingPose(_arm1); / ApplyWaitingPose(_arm2); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private bool ValidateRequiredNodes()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateRequiredNodes` |
| 行号 | `TransferMaskDemoController.cs:L558-L579` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | 无 |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `ValidateRig` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Ready@L278` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 558-569 | `private bool ValidateRequiredNodes() / return ValidateRig(_arm1) && / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 570-579 | `Arm1ActionZeroTcpReference != null && / Arm1ActionZeroDirectionReference != null && / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static bool ValidateRig(RobotRig rig)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateRig` |
| 行号 | `TransferMaskDemoController.cs:L581-L588` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `RobotRig rig` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateRequiredNodes@L558` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 581-588 | `private static bool ValidateRig(RobotRig rig) / return rig?.BaseOrigin != null && / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidateRigGeometryAgainstProfile( RobotRig rig, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateRigGeometryAgainstProfile` |
| 行号 | `TransferMaskDemoController.cs:L590-L610` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `RobotRig rig`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `error` |
| 调用的方法 | [代码事实] `PlanarArmKinematics.ValidateSceneGeometry, validation.ToString` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateConfiguration@L675` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 590-601 | `private bool ValidateRigGeometryAgainstProfile( / RobotRig rig, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 602-606 | `if (!validation.IsValid) / error = validation.ToString(); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 608-610 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidateActionZeroProfileUnchanged(out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateActionZeroProfileUnchanged` |
| 行号 | `TransferMaskDemoController.cs:L612-L642` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `error` |
| 调用的方法 | [代码事实] `_actionZeroProfileFingerprint.Matches, Mathf.Abs` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Process@L323, TransferMaskDemoController.StartNextTransfer@L1691` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 612-621 | `private bool ValidateActionZeroProfileUnchanged(out string error) / if (!_actionZeroProfileFingerprint.Matches(ActionZeroProfile)) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 623-634 | `if (_arm2ActionZeroCompatibility.UseTargetBendOverride != / Arm2UseCompatibilityTargetBendOverride \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 635-638 | `"after scene configuration. Reset the scene before applying a " + / "different TargetBend or WristSide."; / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 640-642 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static void CacheRigAngles(RobotRig rig)`

| 项目 | 内容 |
|---|---|
| 方法名 | `CacheRigAngles` |
| 行号 | `TransferMaskDemoController.cs:L644-L649` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `RobotRig rig` |
| 主要作用 | [代码事实] 实现 `CacheRigAngles` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `rig.J2, rig.J3, rig.J4` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Ready@L278` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 644-649 | `private static void CacheRigAngles(RobotRig rig) / rig.J2 = rig.Joint2.Rotation; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void DiscoverSceneData()`

| 项目 | 内容 |
|---|---|
| 方法名 | `DiscoverSceneData` |
| 行号 | `TransferMaskDemoController.cs:L651-L673` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `DiscoverSceneData` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `_stations.Clear, StationsRoot.GetChildren, _stations.ContainsKey, ReportError, _stations.Add, _pathEdges.Clear, PathsRoot.GetChildren, _pathEdges.Add` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Ready@L278` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 651-657 | `private void DiscoverSceneData() / _stations.Clear(); / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 659-665 | `if (_stations.ContainsKey(station.StationId)) / ReportError($"Duplicate station node for {station.StationId}."); / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 667-673 | `_pathEdges.Clear(); / foreach (Node child in PathsRoot.GetChildren()) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private bool ValidateConfiguration(out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateConfiguration` |
| 行号 | `TransferMaskDemoController.cs:L675-L962` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `error, _arm2ActionZeroCompatibility, _actionZeroProfileFingerprint, targetIndex` |
| 调用的方法 | [代码事实] `ActionZeroProfile.TryResolve, ActionZeroProfile.CaptureFingerprint, GD.Print, ValidateRigGeometryAgainstProfile, TransferBaseAxis.TryCreate, TryBuildArm1ParkPose, PlanarArmKinematics.Rotate, Arm1ActionZeroTcpReference.GlobalPosition.DistanceTo, markerDirection.LengthSquared, Mathf.Abs, Mathf.AngleDifference, markerDirection.Angle, canonicalDirection.Angle, Mathf.DegToRad, Mathf.Max, FormatVector, TryBuildArm1Pose, TransferActionZeroConstraint.TryValidate, _arm2.BaseOrigin.ToGlobal, Arm2ActionZeroTcp.GlobalPosition.DistanceTo, TransferArm2ActionZeroCalibration.TryCreate, Mathf.RadToDeg, PlanarArmKinematics.WrapAngle, Enum.GetValues<TransferStationId>, _stations.ContainsKey, station.Supports, _arm1BaseAxis.TryResolveDock, TryBuildArm1StationPath, route.TryValidate, ValidateRouteLeg` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Ready@L278` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 675-686 | `private bool ValidateConfiguration(out string error) / if (!ActionZeroProfile.TryResolve( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 688-699 | `_arm2ActionZeroCompatibility = new( / Arm2UseCompatibilityTargetBendOverride, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 700-702 | `arm2ProfileError; / return false;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 704-715 | `_actionZeroProfileFingerprint = / ActionZeroProfile.CaptureFingerprint(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 716-727 | `$"signedWristDistance=" + / $"{Arm2ActionZeroSignedWristDistance:+0.000;-0.000;0.000}px."); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 728-732 | `"[ActionZeroProfileMismatch] Scene rig geometry does not match " + / $"the shared profile. Arm1={arm1GeometryError}; " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 734-743 | `if (!TransferBaseAxis.TryCreate( / Arm1DockA.GlobalPosition, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 745-756 | `if (!TryBuildArm1ParkPose( / _arm1BaseAxis.DockA, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 757-768 | `if (!TryBuildArm1ParkPose( / _arm1BaseAxis.DockB, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 769-780 | `Vector2 arm1CanonicalBase = / _arm1BaseAxis.DockA + _arm1.BaseOffsetFromMover; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 781-792 | `Vector2 markerDirection = / Arm1ActionZeroDirectionReference.GlobalPosition - / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 793-799 | `error = / "[ActionZeroProfileMismatch] Arm1 canonical reference Marker " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 801-812 | `if (!TryBuildArm1Pose( / _arm1BaseAxis.DockA, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 813-824 | `PlanarArmGeometry arm1Geometry = / _arm1ActionZeroSolution.Geometry; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 825-836 | `Mathf.DegToRad(ActionZeroBendToleranceDegrees), / _arm1ActionZeroSolution.WristSide, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 838-849 | `PlanarArmGeometry arm2Geometry = / _arm2ActionZeroSolution.Geometry; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 850-852 | `$"marker={FormatVector(Arm2ActionZeroTcp.GlobalPosition)}."; / return false;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 854-865 | `if (!TransferArm2ActionZeroCalibration.TryCreate( / _arm2.BaseOrigin.GlobalPosition, / …` | [代码事实] 检查条件并选择失败或分支路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 866-871 | `error = / $"TransferMaskDemo Arm2 action-zero calibration is invalid: " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 873-884 | `if (DebugBendMetrics) / GD.Print( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 885-888 | `$"{Mathf.RadToDeg(_arm2ActionZeroCalibration.BendMagnitudeRadians):F2}deg, " + / $"Arm2 signed wrist=" + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 890-897 | `foreach (TransferStationId stationId in Enum.GetValues<TransferStationId>()) / if (!_stations.ContainsKey(stationId)) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 899-902 | `foreach (TransferStationNode station in _stations.Values) / if (!station.Supports(TransferArmId.Arm1)) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 904-909 | `if (station.Arm1BaseAnchor == null) / error = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 911-917 | `if (station.Arm1HomeTcp == null \|\| station.Arm1InlineStart == null) / error = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 919-928 | `if (!_arm1BaseAxis.TryResolveDock( / station.Arm1BaseAnchor.GlobalPosition, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 930-941 | `if (!TryBuildArm1StationPath( / station, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 942-948 | `foreach (TransferRouteDefinition route in Routes) / if (route == null) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 950-958 | `if (!route.TryValidate(out error)) / return false; / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 960-962 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidateRouteLeg( TransferRouteDefinition route, int targetIndex, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateRouteLeg` |
| 行号 | `TransferMaskDemoController.cs:L964-L1044` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferRouteDefinition route`<br>`int targetIndex`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `error` |
| 调用的方法 | [代码事实] `source.Supports, target.Supports, FindEdge, edge.SampleGlobal(0f, reverse).DistanceTo, edge.SampleGlobal, edge.SampleGlobal(1f, reverse).DistanceTo, TryCreateArm2PolarMotion, ValidateArm2PolarMotionSamples, TryCreateArm2FoldedHomeMotion` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateConfiguration@L675` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 964-973 | `private bool ValidateRouteLeg( / TransferRouteDefinition route, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 975-981 | `if (!source.Supports(arm) \|\| !target.Supports(arm)) / error = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 983-987 | `if (arm == TransferArmId.Arm1) / error = string.Empty; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 989-996 | `TransferPathEdge edge = FindEdge(source.StationId, target.StationId, arm, out bool reverse); / if (edge == null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 998-1002 | `if (edge.Curve == null \|\| edge.BakedLength <= PathEndpointTolerance) / error = $"Path '{edge.Name}' has no usable Curve2D data."; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1004-1011 | `if (edge.SampleGlobal(0f, reverse).DistanceTo(source.GlobalPosition) > PathEndpointTolerance \|\| / edge.SampleGlobal(1f, reverse).DistanceTo(target.Gl…` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1013-1020 | `if (!TryCreateArm2PolarMotion( / source, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1022-1029 | `if (!ValidateArm2PolarMotionSamples( / polarMotion, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1031-1042 | `if (Arm2UsePlannedFoldThrough && / !TryCreateArm2FoldedHomeMotion( / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1043-1044 | `return true;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool TryCreateArm2PolarMotion( TransferStationNode source, TransferStationNode target, out TransferPolarMotionPath motion, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryCreateArm2PolarMotion` |
| 行号 | `TransferMaskDemoController.cs:L1046-L1073` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationNode source`<br>`TransferStationNode target`<br>`out TransferPolarMotionPath motion`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `motion, error` |
| 调用的方法 | [代码事实] `TransferPolarMotionPath.TryCreate` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateRouteLeg@L964, TransferMaskDemoController.ApplyWaitingPose@L1635, TransferMaskDemoController.StartNextTransfer@L1691` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1046-1057 | `private bool TryCreateArm2PolarMotion( / TransferStationNode source, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1059-1070 | `if (!TransferPolarMotionPath.TryCreate( / _arm2.BaseOrigin.GlobalPosition, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1072-1073 | `return true;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private TransferJointSpaceRadialSettings Arm2FoldThroughSettings()`

| 项目 | 内容 |
|---|---|
| 方法名 | `Arm2FoldThroughSettings` |
| 行号 | `TransferMaskDemoController.cs:L1075-L1090` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `TransferJointSpaceRadialSettings` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `Arm2FoldThroughSettings` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `TransferJointSpaceRadialSettings` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.DegToRad, Mathf.Max` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryCreateArm2FoldedHomeMotion@L1092` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1075-1086 | `private TransferJointSpaceRadialSettings Arm2FoldThroughSettings() / return new TransferJointSpaceRadialSettings( / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 1087-1090 | `Arm2FoldThroughSingularExitDistance, / true, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private bool TryCreateArm2FoldedHomeMotion( TransferPolarMotionPath polarMotion, PlanarJointPose? sourceReference, TransferStationNode source, TransferStationNode target, out TransferArm2FoldedHomeMotion motion, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryCreateArm2FoldedHomeMotion` |
| 行号 | `TransferMaskDemoController.cs:L1092-L1139` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferPolarMotionPath polarMotion`<br>`PlanarJointPose? sourceReference`<br>`TransferStationNode source`<br>`TransferStationNode target`<br>`out TransferArm2FoldedHomeMotion motion`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `motion, error` |
| 调用的方法 | [代码事实] `TransferArm2FoldedHomeMotion.TryCreate, Mathf.DegToRad, Mathf.Max, Arm2FoldThroughSettings, ValidateArm2FoldedHomeMotionSamples` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateRouteLeg@L964, TransferMaskDemoController.StartNextTransfer@L1691` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1092-1103 | `private bool TryCreateArm2FoldedHomeMotion( / TransferPolarMotionPath polarMotion, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1104-1107 | `"[PlannedFoldThroughViolation] Arm2 polar station motion " + / "was not prepared."; / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 1109-1120 | `if (!TransferArm2FoldedHomeMotion.TryCreate( / _arm2ActionZeroSolution, / …` | [代码事实] 检查条件并选择失败或分支路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1121-1126 | `error = / $"Arm2 planned FoldThrough {source?.StationId}->" + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1128-1136 | `if (!ValidateArm2FoldedHomeMotionSamples( / motion, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1138-1139 | `return true;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidateArm2FoldedHomeMotionSamples( TransferArm2FoldedHomeMotion motion, TransferStationNode source, TransferStationNode target, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateArm2FoldedHomeMotionSamples` |
| 行号 | `TransferMaskDemoController.cs:L1141-L1280` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferArm2FoldedHomeMotion motion`<br>`TransferStationNode source`<br>`TransferStationNode target`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `error, previous, hasPrevious, i` |
| 调用的方法 | [代码事实] `Mathf.Max, Mathf.DegToRad, motion.SampleAtElapsed, IsFinite, PlanarArmKinematics.Forward, solvedTcp.DistanceTo, TryValidateArm2FoldedPoseEnvelope, Mathf.Abs, sample.WristGlobal.DistanceTo, previous.WristGlobal.DistanceTo, Mathf.AngleDifference, sample.ToolDirection.Angle, previous.ToolDirection.Angle, Mathf.Min, sample.TcpGlobal.DistanceTo, previous.TcpGlobal.DistanceTo` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryCreateArm2FoldedHomeMotion@L1092` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 由关节角和连杆长度重建 TCP，用于显示或残差校验。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1141-1152 | `private bool ValidateArm2FoldedHomeMotionSamples( / TransferArm2FoldedHomeMotion motion, / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1153-1164 | `float elapsed = motion.Duration * i / samples; / TransferArm2FoldedHomeSample sample = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 1165-1167 | `$"{target?.StationId}."; / return false;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 1169-1180 | `Vector2 solvedTcp = PlanarArmKinematics.Forward( / motion.Geometry, / …` | [代码事实] 检查条件并选择失败或分支路径；执行正运动学或残差复核；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1182-1190 | `if (!TryValidateArm2FoldedPoseEnvelope( / motion, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1192-1201 | `if (sample.Segment == TransferArm2FoldedHomeSegment.Rotation && / sample.Topology != TransferWristTopologyRegion.Rear) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1203-1214 | `if (hasPrevious) / float maxStep = Mathf.Max( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1215-1219 | `"[PlannedFoldThroughViolation] Raw joint-space sample " + / $"step exceeds {ValidationJointStepLimitDegrees:F2}deg " + / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 1221-1232 | `if (sample.Segment == previous.Segment) / float radialStep = Mathf.Abs( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1233-1244 | `motion.BaseGlobal)) * / angularStep; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1246-1257 | `if (sample.Segment != / TransferArm2FoldedHomeSegment.Rotation && / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1259-1261 | `previous = sample; / hasPrevious = true;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1263-1274 | `TransferArm2FoldedHomeSample start = / motion.SampleAtElapsed(0f); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1275-1280 | `return false; / error = string.Empty; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |

### `private bool TryValidateArm2FoldedPoseEnvelope( TransferArm2FoldedHomeMotion motion, TransferArm2FoldedHomeSample sample, string context, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryValidateArm2FoldedPoseEnvelope` |
| 行号 | `TransferMaskDemoController.cs:L1282-L1331` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferArm2FoldedHomeMotion motion`<br>`TransferArm2FoldedHomeSample sample`<br>`string context`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `error, i` |
| 调用的方法 | [代码事实] `Vector2.FromAngle, motion.BaseGlobal.Lerp, joint3.Lerp, wrist.Lerp, Arm2AllowedMotionArea.ToLocal, Geometry2D.IsPointInPolygon, FormatVector` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateArm2FoldedHomeMotionSamples@L1141, TransferMaskDemoController.ApplyArm2FoldedHomePose@L2511` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1282-1293 | `private bool TryValidateArm2FoldedPoseEnvelope( / TransferArm2FoldedHomeMotion motion, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1294-1305 | `sample.Joints.Theta1 + sample.Joints.Theta2) * / motion.Geometry.Link2Length; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1306-1317 | `wrist.Lerp(sample.TcpGlobal, 0.25f), / wrist.Lerp(sample.TcpGlobal, 0.50f), / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1318-1327 | `error = / "[PlannedFoldThroughViolation] The planned Arm2 " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1329-1331 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidateArm2PolarMotionSamples( TransferPolarMotionPath motion, TransferStationNode source, TransferStationNode target, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateArm2PolarMotionSamples` |
| 行号 | `TransferMaskDemoController.cs:L1333-L1522` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferPolarMotionPath motion`<br>`TransferStationNode source`<br>`TransferStationNode target`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `hasPrevious, error, _arm2.J2, _arm2.J3, _arm2.J4, previousTcp, i` |
| 调用的方法 | [代码事实] `Mathf.Max, Mathf.DegToRad, Mathf.Lerp, motion.TrySample, RestoreRigAngles, motion.TryValidateStep, TryValidateArm2WristTopology, Arm2AllowedMotionArea.ToLocal, Geometry2D.IsPointInPolygon, Mathf.IsZeroApprox, TrySolvePose, FormatVector, IsArm2ActionZeroSample, ValidateArm2ActionZeroPose, PlanarArmKinematics.PhysicalBendSign, Mathf.RadToDeg, Mathf.Abs, AngleDelta` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateRouteLeg@L964` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1333-1344 | `private bool ValidateArm2PolarMotionSamples( / TransferPolarMotionPath motion, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1345-1356 | `var passes = Arm2UsePlannedFoldThrough / ? new[] / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1357-1362 | `(TransferPolarMotionSegment.Rotation, 0f, 1f), / (TransferPolarMotionSegment.TargetRadial, 0f, 1f), / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1364-1367 | `foreach ((TransferPolarMotionSegment segment, float from, float to) in passes) / if (Arm2UsePlannedFoldThrough) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1369-1380 | `for (int i = 0; i <= samples; i++) / float progress = Mathf.Lerp(from, to, (float)i / samples); / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1381-1383 | `$"failed to sample {segment} at {i}/{samples}: {sampleError}"; / return false;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1385-1396 | `if (hasPrevious && / !motion.TryValidateStep( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1397-1399 | `$"{i}/{samples}: {interlockError}"; / return false;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1401-1412 | `if (!TryValidateArm2WristTopology( / motion, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1414-1425 | `Vector2 localPoint = / Arm2AllowedMotionArea.ToLocal(sample.TcpGlobal); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1426-1437 | `float previousJ2 = _arm2.J2; / float previousJ3 = _arm2.J3; / …` | [代码事实] 检查条件并选择失败或分支路径；执行逆运动学/可达性求解；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1438-1449 | `sample.TcpGlobal, / sample.ToolDirection, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1450-1455 | `error = / $"Arm2 polar motion {source.StationId}->{target.StationId} " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1457-1468 | `if (IsArm2ActionZeroSample(motion, sample) && / !ValidateArm2ActionZeroPose( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1469-1480 | `return false; / if (residual > PathResidualTolerance) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1482-1493 | `if (PlanarArmKinematics.PhysicalBendSign(j3) != / Arm2ActionZeroBendSign) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1494-1496 | `$"{Mathf.RadToDeg(j4):F3})deg."; / return false;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 1498-1509 | `if (hasPrevious && / (Mathf.Abs(AngleDelta(previousJ2, j2)) > jointStepLimit \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1511-1517 | `_arm2.J2 = j2; / _arm2.J3 = j3; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1519-1522 | `RestoreRigAngles(_arm2, savedJ2, savedJ3, savedJ4); / error = string.Empty; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidatePathSamples( TransferPathEdge edge, bool reverse, TransferStationNode source, TransferStationNode target, TransferArmId arm, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidatePathSamples` |
| 行号 | `TransferMaskDemoController.cs:L1524-L1617` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferPathEdge edge`<br>`bool reverse`<br>`TransferStationNode source`<br>`TransferStationNode target`<br>`TransferArmId arm`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `error, rig.J2, rig.J3, rig.J4, i` |
| 调用的方法 | [代码事实] `RigFor, Mathf.Max, Mathf.DegToRad, TryGetBaseGlobalForSample, RestoreRigAngles, edge.SampleGlobal, edge.TangentGlobal, ToolDirectionForSample, Arm2AllowedMotionArea.ToLocal, Geometry2D.IsPointInPolygon, TrySolvePose, FormatVector, Mathf.Abs, AngleDelta, ValidateArm2RadialTangents` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1524-1535 | `private bool ValidatePathSamples( / TransferPathEdge edge, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1536-1547 | `int samples = Mathf.Max(PathValidationSamples, 2); / float jointStepLimit = Mathf.DegToRad(Mathf.Max(ValidationJointStepLimitDegrees, 1f)); / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1548-1559 | `out string baseError)) / RestoreRigAngles(rig, savedJ2, savedJ3, savedJ4); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1560-1571 | `if (arm == TransferArmId.Arm2) / Vector2 localPoint = Arm2AllowedMotionArea.ToLocal(tcp); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1572-1578 | `if (!TrySolvePose(rig, baseGlobal, tcp, toolDirection, false, out float j2, out float j3, out float j4, out float residual)) / RestoreRigAngles(rig, …` | [代码事实] 检查条件并选择失败或分支路径；执行逆运动学/可达性求解；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1580-1587 | `if (residual > PathResidualTolerance) / RestoreRigAngles(rig, savedJ2, savedJ3, savedJ4); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1589-1597 | `if (i > 0 && / (Mathf.Abs(AngleDelta(rig.J2, j2)) > jointStepLimit \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1599-1602 | `rig.J2 = j2; / rig.J3 = j3; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1604-1612 | `if (arm == TransferArmId.Arm2 && / !ValidateArm2RadialTangents(edge, reverse, source, target, rig.BaseOrigin.GlobalPosition)) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1614-1617 | `RestoreRigAngles(rig, savedJ2, savedJ3, savedJ4); / error = string.Empty; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidateArm2RadialTangents( TransferPathEdge edge, bool reverse, TransferStationNode source, TransferStationNode target, Vector2 baseGlobal)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateArm2RadialTangents` |
| 行号 | `TransferMaskDemoController.cs:L1619-L1633` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferPathEdge edge`<br>`bool reverse`<br>`TransferStationNode source`<br>`TransferStationNode target`<br>`Vector2 baseGlobal` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `edge.TangentGlobal, (baseGlobal - source.GlobalPosition).Normalized, (target.GlobalPosition - baseGlobal).Normalized, Mathf.DegToRad, Mathf.Max, Mathf.Abs, startTangent.AngleTo, endTangent.AngleTo` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidatePathSamples@L1524` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1619-1630 | `private bool ValidateArm2RadialTangents( / TransferPathEdge edge, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1631-1633 | `return Mathf.Abs(startTangent.AngleTo(expectedStart)) <= tolerance && / Mathf.Abs(endTangent.AngleTo(expectedEnd)) <= tolerance;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private void ApplyWaitingPose(RobotRig rig)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyWaitingPose` |
| 行号 | `TransferMaskDemoController.cs:L1635-L1689` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `RobotRig rig` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `_arm2CommandReady, targetIndex` |
| 调用的方法 | [代码事实] `TryBuildArm1StationPath, StopForArm1BaseError, ApplyArm1ActionZero, FindEdge, TryCreateArm2PolarMotion, StopForArm2MotionError, ApplyArm2PolarPose` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ResetDemo@L503` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1635-1646 | `private void ApplyWaitingPose(RobotRig rig) / if (rig.Id == TransferArmId.Arm1) / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1647-1655 | `return; / ApplyArm1ActionZero( / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 1657-1661 | `for (int targetIndex = 1; targetIndex < _route.Steps.Count; targetIndex++) / TransferRouteStep targetStep = _route.Steps[targetIndex]; / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1663-1674 | `TransferStationNode source = _stations[_route.Steps[targetIndex - 1].Station]; / TransferStationNode target = _stations[targetStep.Station]; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1675-1678 | `$"Apply waiting pose for {source.StationId}->{target.StationId}", / waitingError); / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1680-1689 | `_arm2CommandReady = false; / ApplyArm2PolarPose( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private void StartNextTransfer()`

| 项目 | 内容 |
|---|---|
| 方法名 | `StartNextTransfer` |
| 行号 | `TransferMaskDemoController.cs:L1691-L1819` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 验证当前路线步骤并创建一次源工位到目标工位的搬运计划。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_running, _cycleComplete, _sourceStation, _targetStation, _activeRig, _activeEdge, _arm2FoldedHomeLastElapsed, _pathPhase, _progressStates[_sourceStepIndex], _progressStates[_sourceStepIndex + 1], _diagnostic, _arm1GlobalDefaultIdleTime, _arm1AtGlobalDefault, _arm2CommandReady` |
| 调用的方法 | [代码事实] `ValidateActionZeroProfileUnchanged, ReportError, RigFor, FindEdge, TryPrepareArm1TransferMotion, TryCreateArm2PolarMotion, TryCreateArm2FoldedHomeMotion, _route.PhaseForTargetStep, EnterPhase, ApplyArm1ActionZero, ApplyArm2PolarPose, RefreshWafer` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Process@L323, TransferMaskDemoController.RunNext@L437` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1691-1694 | `private void StartNextTransfer() / if (_phase != TransferExecutionPhase.Idle \|\| !_routeAligned) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1696-1701 | `if (!ValidateActionZeroProfileUnchanged(out string profileError)) / _running = false; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1703-1710 | `if (_sourceStepIndex < 0 \|\| _sourceStepIndex >= _route.Steps.Count) / _running = false; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1712-1716 | `if (_sourceStepIndex >= _route.Steps.Count - 1) / _cycleComplete = true; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1718-1727 | `TransferRouteStep sourceStep = _route.Steps[_sourceStepIndex]; / TransferRouteStep targetStep = _route.Steps[_sourceStepIndex + 1]; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1729-1740 | `_sourceStation = _stations[sourceStep.Station]; / _targetStation = _stations[targetStep.Station]; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1741-1744 | `$"No path edge for {targetStep.ArrivalArm} " + / $"{_sourceStation.StationId}->{_targetStation.StationId}."); / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1746-1754 | `if (_activeRig.Id == TransferArmId.Arm1 && / !TryPrepareArm1TransferMotion(out string arm1MotionError)) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1756-1767 | `if (_activeRig.Id == TransferArmId.Arm2 && / !TryCreateArm2PolarMotion( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1768-1779 | `return; / if (_activeRig.Id == TransferArmId.Arm2 && / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1780-1791 | `_targetStation, / out _arm2FoldedHomeMotion, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 1793-1804 | `_pathPhase = _route.PhaseForTargetStep(_sourceStepIndex + 1); / _progressStates[_sourceStepIndex] = StationProgressState.Completed; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1805-1816 | `_arm1TransferMotion.SourcePath, / _sourceStation, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1817-1819 | `RefreshWafer();` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void TickTransferPhase()`

| 项目 | 内容 |
|---|---|
| 方法名 | `TickTransferPhase` |
| 行号 | `TransferMaskDemoController.cs:L1821-L1965` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 根据执行阶段分派伸出、停留、缩回和跨工位动作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_waferCarrier` |
| 调用的方法 | [代码事实] `TickArm1LocalMotion, TickArm2PolarMotion, ApplyActiveEdgePose, ApplyArm2PolarPose, EnterPhase, TickArm1HomeTransfer, TickArm2FoldedHomeTransfer, TickArm1GlobalDefaultReturn` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Process@L323` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1821-1832 | `private void TickTransferPhase() / switch (_phase) / …` | [代码事实] 检查条件并选择失败或分支路径；按枚举/阶段分派处理逻辑。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1833-1844 | `else / TickArm2PolarMotion( / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1846-1857 | `case TransferExecutionPhase.PickDwell: / if (_activeRig.Id == TransferArmId.Arm1) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1858-1863 | `return; / _waferCarrier = _activeRig.Id; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1865-1876 | `case TransferExecutionPhase.RetractFromPick: / if (_activeRig.Id == TransferArmId.Arm1) / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1877-1884 | `TransferPolarMotionSegment.SourceRadial, / 1f, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1886-1897 | `case TransferExecutionPhase.HomeTransfer: / if (_activeRig.Id == TransferArmId.Arm1) / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1898-1909 | `TransferExecutionPhase.ExtendToPlace); / break; / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1910-1921 | `else / TickArm2PolarMotion( / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1922-1933 | `case TransferExecutionPhase.PlaceDwell: / if (_activeRig.Id == TransferArmId.Arm1) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1934-1938 | `return; / if (_phaseTime >= PlaceDwellDuration) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1940-1951 | `case TransferExecutionPhase.RetractFromPlace: / if (_activeRig.Id == TransferArmId.Arm1) / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1952-1959 | `TransferPolarMotionSegment.TargetRadial, / 1f, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1961-1965 | `case TransferExecutionPhase.ReturnToGlobalDefault: / TickArm1GlobalDefaultReturn(); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool TryPrepareArm1TransferMotion(out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryPrepareArm1TransferMotion` |
| 行号 | `TransferMaskDemoController.cs:L1967-L2056` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `error, SourcePath, TargetPath, motion.ActionZeroPlan, motion.HasConstrainedActionZeroPlan, _arm1TransferMotion, i` |
| 调用的方法 | [代码事实] `TryBuildArm1StationPath, PlanarArmKinematics.UnwrapNear, TransferArm1ActionZeroPlan.TryCreate, Arm1MoverGlobalForPath, Mathf.DegToRad, Mathf.Max, ScaledDuration, actionZeroPlan.SampleMover, _arm1BaseAxis.TryConstrain, constrainedMover.DistanceTo, PrintArm1ActionZeroPlan` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.StartNextTransfer@L1691` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1967-1976 | `private bool TryPrepareArm1TransferMotion(out string error) / if (!TryBuildArm1StationPath( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1978-1985 | `if (!TryBuildArm1StationPath( / _targetStation, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1987-1991 | `var motion = new Arm1TransferMotion / SourcePath = sourcePath, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1993-2004 | `if (Arm1HomeTransferMode == / global::Arm1HomeTransferMode.ConstrainedActionZero) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 2005-2016 | `sourcePath.HomeJoints.Theta3)); / if (!TransferArm1ActionZeroPlan.TryCreate( / …` | [代码事实] 检查条件并选择失败或分支路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2017-2026 | `Mathf.Max(MotionSpeedDegPerSecond, 0.001f)), / out TransferArm1ActionZeroPlan actionZeroPlan, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2028-2039 | `int validationSamples = Mathf.Max(PathValidationSamples, 2); / for (int i = 0; i <= validationSamples; i++) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2040-2045 | `error = / $"Constrained action-zero plan sample {i}/{validationSamples} " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2047-2051 | `motion.ActionZeroPlan = actionZeroPlan; / motion.HasConstrainedActionZeroPlan = true; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2053-2056 | `_arm1TransferMotion = motion; / error = string.Empty; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private void TickArm1LocalMotion( bool sourceSide, bool extending, bool carrying, TransferExecutionPhase next)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TickArm1LocalMotion` |
| 行号 | `TransferMaskDemoController.cs:L2058-L2098` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `bool sourceSide`<br>`bool extending`<br>`bool carrying`<br>`TransferExecutionPhase next` |
| 主要作用 | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_running, _waferCarrier` |
| 调用的方法 | [代码事实] `TryCreateArm1StationMotionProfile, ReportError, Mathf.Clamp, motionProfile.NormalizedDistanceAtElapsed, ApplyArm1StationPathSample, CompleteTransfer, EnterPhase` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickTransferPhase@L1821` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2058-2069 | `private void TickArm1LocalMotion( / bool sourceSide, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2070-2076 | `out string timingError)) / _running = false; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 2078-2085 | `float pathDuration = motionProfile.Duration; / float elapsed = Mathf.Clamp(_phaseTime, 0f, pathDuration); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2087-2092 | `if (!applied) / return; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2094-2098 | `if (next == TransferExecutionPhase.Idle) / CompleteTransfer(); / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void TickArm1HomeTransfer()`

| 项目 | 内容 |
|---|---|
| 方法名 | `TickArm1HomeTransfer` |
| 行号 | `TransferMaskDemoController.cs:L2100-L2150` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_waferCarrier` |
| 调用的方法 | [代码事实] `TickArm1ConstrainedActionZeroTransfer, Arm1MoverGlobalForPath, LegacyArm1ActionZeroTransferDuration, ApplyArm1ActionZero, EnterPhase, Mathf.Clamp, Ease, sourceMover.Lerp, LerpJointPose, ApplyArm1JointPose` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickTransferPhase@L1821` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2100-2109 | `private void TickArm1HomeTransfer() / TransferStationMotionPath sourcePath = _arm1TransferMotion.SourcePath; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2111-2115 | `Vector2 sourceMover = Arm1MoverGlobalForPath(sourcePath); / Vector2 targetMover = Arm1MoverGlobalForPath(targetPath); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2117-2125 | `if (duration <= 0.0001f) / if (!ApplyArm1ActionZero( / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2127-2130 | `_waferCarrier = TransferArmId.Arm1; / EnterPhase(TransferExecutionPhase.ExtendToPlace); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 2132-2143 | `float rawT = Mathf.Clamp(_phaseTime / duration, 0f, 1f); / float t = Ease(rawT); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2144-2150 | `return; / _waferCarrier = TransferArmId.Arm1; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void TickArm1ConstrainedActionZeroTransfer()`

| 项目 | 内容 |
|---|---|
| 方法名 | `TickArm1ConstrainedActionZeroTransfer` |
| 行号 | `TransferMaskDemoController.cs:L2152-L2181` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_running, _waferCarrier` |
| 调用的方法 | [代码事实] `ReportError, Mathf.Clamp, Ease, ApplyArm1JointPose, plan.SampleMover, plan.SampleJoints, EnterPhase` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1HomeTransfer@L2100` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2152-2163 | `private void TickArm1ConstrainedActionZeroTransfer() / if (!_arm1TransferMotion.HasConstrainedActionZeroPlan) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2164-2175 | `TransferArm1ActionZeroPlan plan = / _arm1TransferMotion.ActionZeroPlan; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2176-2181 | `_waferCarrier = TransferArmId.Arm1; / if (rawT >= 1f) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void BeginArm1GlobalDefaultReturn()`

| 项目 | 内容 |
|---|---|
| 方法名 | `BeginArm1GlobalDefaultReturn` |
| 行号 | `TransferMaskDemoController.cs:L2183-L2200` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `BeginArm1GlobalDefaultReturn` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_arm1GlobalReturnStartMover, _arm1GlobalReturnStartJoints, _activeRig, _running` |
| 调用的方法 | [代码事实] `EnterPhase` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Process@L323` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2183-2190 | `private void BeginArm1GlobalDefaultReturn() / if (_phase != TransferExecutionPhase.Idle \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2192-2200 | `_arm1GlobalReturnStartMover = Arm1BaseMover.GlobalPosition; / _arm1GlobalReturnStartJoints = new PlanarJointPose( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private void TickArm1GlobalDefaultReturn()`

| 项目 | 内容 |
|---|---|
| 方法名 | `TickArm1GlobalDefaultReturn` |
| 行号 | `TransferMaskDemoController.cs:L2202-L2239` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_phase, _phaseTime, _arm1GlobalDefaultIdleTime, _arm1AtGlobalDefault, _activeRig, _running, _idleDelay` |
| 调用的方法 | [代码事实] `_arm1GlobalReturnStartMover.DistanceTo, Mathf.Max, ScaledDuration, Mathf.Clamp, JointTravelDuration, Ease, ApplyArm1JointPose, _arm1GlobalReturnStartMover.Lerp, LerpJointPose` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickTransferPhase@L1821` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2202-2213 | `private void TickArm1GlobalDefaultReturn() / float baseDistanceFraction = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2214-2225 | `float rawT = duration <= 0.0001f / ? 1f / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2226-2230 | `return; / if (rawT < 1f) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2232-2239 | `_phase = TransferExecutionPhase.Idle; / _phaseTime = 0f; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool ApplyArm1ActionZero( TransferStationMotionPath path, TransferStationNode station, string context)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyArm1ActionZero` |
| 行号 | `TransferMaskDemoController.cs:L2241-L2247` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationMotionPath path`<br>`TransferStationNode station`<br>`string context` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `ApplyArm1StationPathSample` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ApplyWaitingPose@L1635, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.TickArm1HomeTransfer@L2100` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2241-2247 | `private bool ApplyArm1ActionZero( / TransferStationMotionPath path, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ApplyArm1StationPathSample( TransferStationMotionPath path, float normalizedT, TransferStationNode station, string context)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyArm1StationPathSample` |
| 行号 | `TransferMaskDemoController.cs:L2249-L2341` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationMotionPath path`<br>`float normalizedT`<br>`TransferStationNode station`<br>`string context` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `_running` |
| 调用的方法 | [代码事实] `station.GlobalPosition.DistanceTo, station.Arm1HomeTcp.GlobalPosition.DistanceTo, station.Arm1InlineStart.GlobalPosition.DistanceTo, ReportError, .StationId.ToString, path.Sample, Arm1MoverGlobalForPath, PlanarArmKinematics.UnwrapNear, ApplyArm1JointPose, TryWriteArm1BasePosition, ToolLocalOffset, PlanarArmKinematics.Solve, FormatVector, ApplyJoints` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1LocalMotion@L2058, TransferMaskDemoController.ApplyArm1ActionZero@L2241, TransferMaskDemoController.ApplyActiveEdgePose@L2778` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2249-2260 | `private bool ApplyArm1StationPathSample( / TransferStationMotionPath path, / …` | [代码事实] 检查条件并选择失败或分支路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2261-2268 | `_running = false; / ReportError( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2270-2281 | `TransferStationMotionSample sample = path.Sample(normalizedT); / Vector2 moverGlobal = Arm1MoverGlobalForPath(path); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 2282-2288 | `_arm1.J4, / sample.Joints.Theta3)); / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2290-2301 | `if (!TryWriteArm1BasePosition(moverGlobal, context)) / return false; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2302-2313 | `path.BaseGlobal, / sample.ToolAngle, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2314-2317 | `$"TCP {FormatVector(sample.TcpGlobal)} is not exactly reachable; " + / $"status={result.Status}, projection={result.ProjectionReason}."); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2319-2327 | `if (result.PositionResidual > PathResidualTolerance) / _running = false; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2329-2340 | `ApplyJoints( / _arm1, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 2341-2341 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private bool ApplyArm1JointPose( Vector2 moverGlobal, PlanarJointPose joints, string context)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyArm1JointPose` |
| 行号 | `TransferMaskDemoController.cs:L2343-L2364` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `Vector2 moverGlobal`<br>`PlanarJointPose joints`<br>`string context` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `_running` |
| 调用的方法 | [代码事实] `TryWriteArm1BasePosition, IsFinite, ReportError, ApplyJoints` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1HomeTransfer@L2100, TransferMaskDemoController.TickArm1ConstrainedActionZeroTransfer@L2152, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L2202, TransferMaskDemoController.ApplyArm1StationPathSample@L2249` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2343-2349 | `private bool ApplyArm1JointPose( / Vector2 moverGlobal, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2351-2356 | `if (!IsFinite(joints)) / _running = false; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 2358-2364 | `ApplyJoints( / _arm1, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private float JointTravelDuration(PlanarJointPose from, PlanarJointPose to)`

| 项目 | 内容 |
|---|---|
| 方法名 | `JointTravelDuration` |
| 行号 | `TransferMaskDemoController.cs:L2366-L2376` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `PlanarJointPose from`<br>`PlanarJointPose to` |
| 主要作用 | [代码事实] 实现 `JointTravelDuration` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Max, Mathf.Abs, Mathf.DegToRad` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1GlobalDefaultReturn@L2202, TransferMaskDemoController.LegacyArm1ActionZeroTransferDuration@L2433` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2366-2376 | `private float JointTravelDuration(PlanarJointPose from, PlanarJointPose to) / float travel = Mathf.Max( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool TryCreateArm1StationMotionProfile( TransferStationMotionPath path, out ArcLengthMotionProfile profile, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryCreateArm1StationMotionProfile` |
| 行号 | `TransferMaskDemoController.cs:L2378-L2396` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationMotionPath path`<br>`out ArcLengthMotionProfile profile`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `profile, error` |
| 调用的方法 | [代码事实] `ArcLengthMotionProfile.TryCreate` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1LocalMotion@L2058, TransferMaskDemoController.Arm1StationPathDuration@L2398, TransferMaskDemoController.TryBuildArm1StationPath@L3350` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2378-2389 | `private bool TryCreateArm1StationMotionProfile( / TransferStationMotionPath path, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2390-2396 | `return ArcLengthMotionProfile.TryCreate( / path.TotalLength, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private float Arm1StationPathDuration( TransferStationMotionPath path)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Arm1StationPathDuration` |
| 行号 | `TransferMaskDemoController.cs:L2398-L2407` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `TransferStationMotionPath path` |
| 主要作用 | [代码事实] 实现 `Arm1StationPathDuration` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `TryCreateArm1StationMotionProfile` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.Arm1LocalMotionDuration@L2409` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2398-2407 | `private float Arm1StationPathDuration( / TransferStationMotionPath path) / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private float Arm1LocalMotionDuration( TransferStationMotionPath path)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Arm1LocalMotionDuration` |
| 行号 | `TransferMaskDemoController.cs:L2409-L2413` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `TransferStationMotionPath path` |
| 主要作用 | [代码事实] 实现 `Arm1LocalMotionDuration` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Arm1StationPathDuration` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ArrivalProgress@L3823` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2409-2413 | `private float Arm1LocalMotionDuration( / TransferStationMotionPath path) / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private float Arm1ActionZeroTransferDuration( Arm1TransferMotion motion)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Arm1ActionZeroTransferDuration` |
| 行号 | `TransferMaskDemoController.cs:L2415-L2431` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `Arm1TransferMotion motion` |
| 主要作用 | [代码事实] 实现 `Arm1ActionZeroTransferDuration` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `LegacyArm1ActionZeroTransferDuration` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ArrivalProgress@L3823` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2415-2424 | `private float Arm1ActionZeroTransferDuration( / Arm1TransferMotion motion) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2426-2431 | `return motion == null / ? 0f / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private float LegacyArm1ActionZeroTransferDuration( TransferStationMotionPath source, TransferStationMotionPath target)`

| 项目 | 内容 |
|---|---|
| 方法名 | `LegacyArm1ActionZeroTransferDuration` |
| 行号 | `TransferMaskDemoController.cs:L2433-L2449` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `TransferStationMotionPath source`<br>`TransferStationMotionPath target` |
| 主要作用 | [代码事实] 实现 `LegacyArm1ActionZeroTransferDuration` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Arm1MoverGlobalForPath, sourceMover.DistanceTo, Mathf.Max, ScaledDuration, Mathf.Clamp, JointTravelDuration` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1HomeTransfer@L2100, TransferMaskDemoController.Arm1ActionZeroTransferDuration@L2415` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2433-2444 | `private float LegacyArm1ActionZeroTransferDuration( / TransferStationMotionPath source, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2445-2449 | `float jointDuration = JointTravelDuration( / source.HomeJoints, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private Vector2 Arm1MoverGlobalForPath(TransferStationMotionPath path)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Arm1MoverGlobalForPath` |
| 行号 | `TransferMaskDemoController.cs:L2451-L2454` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `Vector2` |
| 参数 | `TransferStationMotionPath path` |
| 主要作用 | [代码事实] 实现 `Arm1MoverGlobalForPath` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.TickArm1HomeTransfer@L2100, TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferMaskDemoController.LegacyArm1ActionZeroTransferDuration@L2433, TransferMaskDemoController.ApplyActiveEdgePose@L2778` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2451-2454 | `private Vector2 Arm1MoverGlobalForPath(TransferStationMotionPath path) / return path.BaseGlobal - _arm1.BaseOffsetFromMover;` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private static PlanarJointPose LerpJointPose( PlanarJointPose from, PlanarJointPose to, float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `LerpJointPose` |
| 行号 | `TransferMaskDemoController.cs:L2456-L2465` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `PlanarJointPose` |
| 参数 | `PlanarJointPose from`<br>`PlanarJointPose to`<br>`float t` |
| 主要作用 | [代码事实] 实现 `LerpJointPose` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `PlanarJointPose` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Lerp` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1HomeTransfer@L2100, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L2202, ProceduralTransferController.ValidateInlineJunctionKinematics@L2044, ProceduralTransferController.EstimateRadialJointPathLength@L2185` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2456-2465 | `private static PlanarJointPose LerpJointPose( / PlanarJointPose from, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static bool IsFinite(PlanarJointPose pose)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsFinite` |
| 行号 | `TransferMaskDemoController.cs:L2467-L2472` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `PlanarJointPose pose` |
| 主要作用 | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `float.IsFinite` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.Add@L598, TransferMaskArmMotionTrace.F@L1037, TransferActionZeroConstraint.TryValidate@L33, TransferActionZeroConstraint.IsFinite@L193, TransferArm1ActionZeroPlan.TryCreate@L51, TransferArm1ActionZeroPlan.IsFinite@L183, TransferArm1ActionZeroPlan.IsFinite@L188, TransferArm2ActionZeroCalibration.TryCreate@L30, TransferArm2ActionZeroCalibration.Matches@L112, TransferArm2ActionZeroCalibration.IsFinite@L131, TransferArm2FoldedHomeMotion.TryCreate@L120, TransferArm2FoldedHomeMotion.IsFinite@L433, TransferBaseAxis.TryCreate@L28, TransferBaseAxis.MatchesCalibration@L62, TransferBaseAxis.TryResolveDock@L70, TransferBaseAxis.TryInterpolate@L97, TransferBaseAxis.TryConstrain@L137, TransferBaseAxis.IsFinite@L180, TransferMaskDemoController.ValidateArm2FoldedHomeMotionSamples@L1141, TransferMaskDemoController.ApplyArm1JointPose@L2343, TransferMaskDemoController.IsFinite@L2467, TransferMaskDemoController.IsFinite@L2474, TransferMaskDemoController.ApplyArm2FoldedHomePose@L2511, TransferMaskDemoController.ApplyEdgePose@L3100, TransferMaskDemoController.TryBuildArm1Pose@L3248, TransferMaskDemoController.TrySolvePose@L3665, TransferPolarMotionPath.TryCreate@L61, TransferPolarMotionPath.TrySample@L111, TransferPolarMotionPath.TryValidateStep@L159, TransferPolarMotionPath.IsFinite@L217, TransferStationMotionPlanner.TryBuild@L303, TransferStationMotionPlanner.ValidatePath@L516, TransferStationMotionPlanner.IsFinite@L692, TransferStationMotionPlanner.IsFinite@L697, PlanarArmKinematics.Solve@L203, PlanarArmKinematics.IsFinite@L426, ArcLengthMotionProfile.TryCreate@L31, TransferActionZeroResolver.TryResolve@L187, TransferActionZeroResolver.IsFinitePositive@L341, TransferActionZeroResolver.IsFinite@L346, TransferWristTopologyGuard.TryEvaluate@L49, TransferWristTopologyGuard.IsFinite@L175, TransferJointSpaceRadialPlanner.TryCreateForTargetTcpRadius@L263, TransferJointSpaceRadialPlanner.TryCreateForTargetSignedWristDistance@L324, TransferJointSpaceRadialPlanner.TryValidateCommon@L496, TransferJointSpaceRadialPlanner.ValidatePath@L627, TransferJointSpaceRadialPlanner.IsFinite@L733, TransferJointSpaceRadialPlanner.IsFinite@L739` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2467-2472 | `private static bool IsFinite(PlanarJointPose pose) / return float.IsFinite(pose.Theta1) && / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

### `private static bool IsFinite(Vector2 value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsFinite` |
| 行号 | `TransferMaskDemoController.cs:L2474-L2478` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `Vector2 value` |
| 主要作用 | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `float.IsFinite` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.Add@L598, TransferMaskArmMotionTrace.F@L1037, TransferActionZeroConstraint.TryValidate@L33, TransferActionZeroConstraint.IsFinite@L193, TransferArm1ActionZeroPlan.TryCreate@L51, TransferArm1ActionZeroPlan.IsFinite@L183, TransferArm1ActionZeroPlan.IsFinite@L188, TransferArm2ActionZeroCalibration.TryCreate@L30, TransferArm2ActionZeroCalibration.Matches@L112, TransferArm2ActionZeroCalibration.IsFinite@L131, TransferArm2FoldedHomeMotion.TryCreate@L120, TransferArm2FoldedHomeMotion.IsFinite@L433, TransferBaseAxis.TryCreate@L28, TransferBaseAxis.MatchesCalibration@L62, TransferBaseAxis.TryResolveDock@L70, TransferBaseAxis.TryInterpolate@L97, TransferBaseAxis.TryConstrain@L137, TransferBaseAxis.IsFinite@L180, TransferMaskDemoController.ValidateArm2FoldedHomeMotionSamples@L1141, TransferMaskDemoController.ApplyArm1JointPose@L2343, TransferMaskDemoController.IsFinite@L2467, TransferMaskDemoController.IsFinite@L2474, TransferMaskDemoController.ApplyArm2FoldedHomePose@L2511, TransferMaskDemoController.ApplyEdgePose@L3100, TransferMaskDemoController.TryBuildArm1Pose@L3248, TransferMaskDemoController.TrySolvePose@L3665, TransferPolarMotionPath.TryCreate@L61, TransferPolarMotionPath.TrySample@L111, TransferPolarMotionPath.TryValidateStep@L159, TransferPolarMotionPath.IsFinite@L217, TransferStationMotionPlanner.TryBuild@L303, TransferStationMotionPlanner.ValidatePath@L516, TransferStationMotionPlanner.IsFinite@L692, TransferStationMotionPlanner.IsFinite@L697, PlanarArmKinematics.Solve@L203, PlanarArmKinematics.IsFinite@L426, ArcLengthMotionProfile.TryCreate@L31, TransferActionZeroResolver.TryResolve@L187, TransferActionZeroResolver.IsFinitePositive@L341, TransferActionZeroResolver.IsFinite@L346, TransferWristTopologyGuard.TryEvaluate@L49, TransferWristTopologyGuard.IsFinite@L175, TransferJointSpaceRadialPlanner.TryCreateForTargetTcpRadius@L263, TransferJointSpaceRadialPlanner.TryCreateForTargetSignedWristDistance@L324, TransferJointSpaceRadialPlanner.TryValidateCommon@L496, TransferJointSpaceRadialPlanner.ValidatePath@L627, TransferJointSpaceRadialPlanner.IsFinite@L733, TransferJointSpaceRadialPlanner.IsFinite@L739` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2474-2478 | `private static bool IsFinite(Vector2 value) / return float.IsFinite(value.X) && / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

### `private void TickArm2FoldedHomeTransfer()`

| 项目 | 内容 |
|---|---|
| 方法名 | `TickArm2FoldedHomeTransfer` |
| 行号 | `TransferMaskDemoController.cs:L2480-L2509` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_waferCarrier` |
| 调用的方法 | [代码事实] `StopForArm2MotionError, Mathf.Clamp, ApplyArm2FoldedHomePose, EnterPhase` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickTransferPhase@L1821` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2480-2489 | `private void TickArm2FoldedHomeTransfer() / if (_arm2FoldedHomeMotion == null) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2491-2502 | `float elapsed = Mathf.Clamp( / _phaseTime, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2504-2506 | `_waferCarrier = _activeRig.Id; / if (_phaseTime < _arm2FoldedHomeMotion.Duration) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2508-2509 | `EnterPhase(TransferExecutionPhase.ExtendToPlace);` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private bool ApplyArm2FoldedHomePose( TransferArm2FoldedHomeMotion motion, float elapsed, string context)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyArm2FoldedHomePose` |
| 行号 | `TransferMaskDemoController.cs:L2511-L2613` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferArm2FoldedHomeMotion motion`<br>`float elapsed`<br>`string context` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `_arm2LastCommandedTcp, _arm2CommandReady, _arm2FoldedHomeLastElapsed` |
| 调用的方法 | [代码事实] `float.IsFinite, _arm2.BaseOrigin.GlobalPosition.DistanceTo, StopForArm2MotionError, motion.SampleAtElapsed, IsFinite, TryValidateArm2FoldedPoseEnvelope, Mathf.Max, Mathf.DegToRad, Mathf.Abs, Mathf.RadToDeg, PlanarArmKinematics.Forward, solvedTcp.DistanceTo, ApplyJoints` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm2FoldedHomeTransfer@L2480` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 由关节角和连杆长度重建 TCP，用于显示或残差校验。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2511-2522 | `private bool ApplyArm2FoldedHomePose( / TransferArm2FoldedHomeMotion motion, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 2523-2525 | `"[PlannedFoldThroughViolation] The fixed base or elapsed " + / "time no longer matches the prepared motion.");` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2527-2538 | `TransferArm2FoldedHomeSample sample = / motion.SampleAtElapsed(elapsed); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 2540-2548 | `if (sample.Segment == TransferArm2FoldedHomeSegment.Rotation && / sample.Topology != TransferWristTopologyRegion.Rear) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2550-2557 | `if (!TryValidateArm2FoldedPoseEnvelope( / motion, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2559-2570 | `float previousElapsed = / _arm2FoldedHomeLastElapsed < 0f / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2571-2582 | `0.001f)); / float rawJ2Step = Mathf.Abs(sample.Joints.Theta1 - _arm2.J2); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 2583-2589 | `$"dt={elapsedStep:F6}s, allowed=" + / $"{Mathf.RadToDeg(allowedStep):F3}deg, actual=" + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 2591-2602 | `Vector2 solvedTcp = PlanarArmKinematics.Forward( / motion.Geometry, / …` | [代码事实] 检查条件并选择失败或分支路径；执行正运动学或残差复核；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2604-2613 | `ApplyJoints( / _arm2, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private void TickArm2PolarMotion( TransferPolarMotionSegment segment, float from, float to, float configuredDuration, bool carrying, TransferExecutionPhase next)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TickArm2PolarMotion` |
| 行号 | `TransferMaskDemoController.cs:L2615-L2643` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `TransferPolarMotionSegment segment`<br>`float from`<br>`float to`<br>`float configuredDuration`<br>`bool carrying`<br>`TransferExecutionPhase next` |
| 主要作用 | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_waferCarrier` |
| 调用的方法 | [代码事实] `ScaledDuration, Mathf.Clamp, Mathf.Lerp, Ease, ApplyArm2PolarPose, CompleteTransfer, EnterPhase` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickTransferPhase@L1821` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2615-2626 | `private void TickArm2PolarMotion( / TransferPolarMotionSegment segment, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2627-2634 | `_arm2TransferMotion, / segment, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 2636-2643 | `if (rawT < 1f) / return; / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void EnterPhase(TransferExecutionPhase phase)`

| 项目 | 内容 |
|---|---|
| 方法名 | `EnterPhase` |
| 行号 | `TransferMaskDemoController.cs:L2645-L2666` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `TransferExecutionPhase phase` |
| 主要作用 | [代码事实] 切换执行阶段并处理阶段入口副作用。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_phase, _phaseTime, _arm2FoldedHomeLastElapsed, _waferCarrier, _waferStation, _progressStates[_sourceStepIndex + 1]` |
| 调用的方法 | [代码事实] `RefreshWafer` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.TickTransferPhase@L1821, TransferMaskDemoController.TickArm1LocalMotion@L2058, TransferMaskDemoController.TickArm1HomeTransfer@L2100, TransferMaskDemoController.TickArm1ConstrainedActionZeroTransfer@L2152, TransferMaskDemoController.BeginArm1GlobalDefaultReturn@L2183, TransferMaskDemoController.TickArm2FoldedHomeTransfer@L2480, TransferMaskDemoController.TickArm2PolarMotion@L2615` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2645-2654 | `private void EnterPhase(TransferExecutionPhase phase) / _phase = phase; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2656-2666 | `if (phase == TransferExecutionPhase.PickDwell) / _waferCarrier = _activeRig.Id; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void CompleteTransfer()`

| 项目 | 内容 |
|---|---|
| 方法名 | `CompleteTransfer` |
| 行号 | `TransferMaskDemoController.cs:L2668-L2693` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 提交本次搬运结果并推进路线游标。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_progressStates[_sourceStepIndex + 1], _phase, _phaseTime, _idleDelay, _activeRig, _activeEdge, _sourceStation, _targetStation, _arm1TransferMotion, _arm2TransferMotion, _arm2FoldedHomeMotion, _arm2FoldedHomeLastElapsed, _arm2CommandReady, _waferCarrier, _cycleComplete, _running, _sourceStepIndex` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1LocalMotion@L2058, TransferMaskDemoController.TickArm2PolarMotion@L2615` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2668-2679 | `private void CompleteTransfer() / _progressStates[_sourceStepIndex + 1] = StationProgressState.Completed; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2680-2684 | `_arm2TransferMotion = null; / _arm2FoldedHomeMotion = null; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2686-2689 | `if (_sourceStepIndex >= _route.Steps.Count - 1) / _cycleComplete = true;` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2691-2693 | `if (!ContinuousEnabled) / _running = false;` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void ResetProgressForNextCycle()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ResetProgressForNextCycle` |
| 行号 | `TransferMaskDemoController.cs:L2695-L2713` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 恢复该对象管理的状态与缓存到确定初值。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_routeAligned, _running, _progressStates[0], _sourceStepIndex, _cycleComplete, _pathPhase, _idleDelay` |
| 调用的方法 | [代码事实] `ReportError, InitializeProgressStates, _route.PhaseForTargetStep` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Process@L323, TransferMaskDemoController.RunNext@L437` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2695-2706 | `private void ResetProgressForNextCycle() / TransferStationId first = _route.Steps[0].Station; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2707-2713 | `InitializeProgressStates(); / _progressStates[0] = StationProgressState.Completed; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void InitializeProgressStates()`

| 项目 | 内容 |
|---|---|
| 方法名 | `InitializeProgressStates` |
| 行号 | `TransferMaskDemoController.cs:L2715-L2723` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `InitializeProgressStates` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `i` |
| 调用的方法 | [代码事实] `_progressStates.Clear, _progressStates.Add` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.ResetProgressForNextCycle@L2695` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2715-2719 | `private void InitializeProgressStates() / _progressStates.Clear(); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2721-2723 | `for (int i = 0; i < _route.Steps.Count; i++) / _progressStates.Add(StationProgressState.NotReached);` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private TransferPathEdge FindEdge( TransferStationId from, TransferStationId to, TransferArmId arm, out bool reverse)`

| 项目 | 内容 |
|---|---|
| 方法名 | `FindEdge` |
| 行号 | `TransferMaskDemoController.cs:L2725-L2739` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `TransferPathEdge` |
| 参数 | `TransferStationId from`<br>`TransferStationId to`<br>`TransferArmId arm`<br>`out bool reverse` |
| 主要作用 | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `TransferPathEdge` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `reverse` |
| 调用的方法 | [代码事实] `edge.TryMatch` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateRouteLeg@L964, TransferMaskDemoController.ApplyWaitingPose@L1635, TransferMaskDemoController.StartNextTransfer@L1691` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2725-2736 | `private TransferPathEdge FindEdge( / TransferStationId from, / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2737-2739 | `reverse = false; / return null;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private RobotRig RigFor(TransferArmId arm)`

| 项目 | 内容 |
|---|---|
| 方法名 | `RigFor` |
| 行号 | `TransferMaskDemoController.cs:L2741-L2746` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `RobotRig` |
| 参数 | `TransferArmId arm` |
| 主要作用 | [代码事实] 实现 `RigFor` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `RobotRig` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidatePathSamples@L1524, TransferMaskDemoController.StartNextTransfer@L1691` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2741-2746 | `private RobotRig RigFor(TransferArmId arm) => arm switch / TransferArmId.Arm1 => _arm1, / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private bool TryGetBaseGlobalForSample( RobotRig rig, TransferStationNode source, TransferStationNode target, float normalizedT, out Vector2 baseGlobal, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryGetBaseGlobalForSample` |
| 行号 | `TransferMaskDemoController.cs:L2748-L2776` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `RobotRig rig`<br>`TransferStationNode source`<br>`TransferStationNode target`<br>`float normalizedT`<br>`out Vector2 baseGlobal`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `baseGlobal, error` |
| 调用的方法 | [代码事实] `TryGetArm1MoverForSample` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidatePathSamples@L1524` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2748-2759 | `private bool TryGetBaseGlobalForSample( / RobotRig rig, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2760-2771 | `return true; / if (!TryGetArm1MoverForSample( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2772-2776 | `baseGlobal = moverGlobal + rig.BaseOffsetFromMover; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool ApplyActiveEdgePose(float normalizedT)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyActiveEdgePose` |
| 行号 | `TransferMaskDemoController.cs:L2778-L2816` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `float normalizedT` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `arm1MoverOverride` |
| 调用的方法 | [代码事实] `ApplyArm1StationPathSample, Arm1MoverGlobalForPath, ApplyEdgePose` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickTransferPhase@L1821` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2778-2789 | `private bool ApplyActiveEdgePose(float normalizedT) / if (_activeRig?.Id == TransferArmId.Arm1 && _arm1TransferMotion != null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2790-2794 | `path, / 1f, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2796-2807 | `Vector2? arm1MoverOverride = null; / if (_activeRig?.Id == TransferArmId.Arm1 && _arm1TransferMotion != null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2808-2816 | `return ApplyEdgePose( / _activeRig, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ApplyArm2PolarPose( TransferPolarMotionPath motion, TransferPolarMotionSegment segment, float normalizedProgress, string context)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyArm2PolarPose` |
| 行号 | `TransferMaskDemoController.cs:L2818-L2988` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferPolarMotionPath motion`<br>`TransferPolarMotionSegment segment`<br>`float normalizedProgress`<br>`string context` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `_arm2LastCommandedTcp, _arm2CommandReady` |
| 调用的方法 | [代码事实] `StopForArm2MotionError, _arm2.BaseOrigin.GlobalPosition.DistanceTo, FormatVector, _arm2ActionZeroCalibration.Matches, motion.TrySample, motion.TryValidateStep, TryValidateArm2WristTopology, Arm2AllowedMotionArea.ToLocal, Geometry2D.IsPointInPolygon, Mathf.IsZeroApprox, TrySolvePose, IsArm2ActionZeroSample, ValidateArm2ActionZeroPose, PlanarArmKinematics.PhysicalBendSign, Mathf.RadToDeg, Mathf.DegToRad, Mathf.Max, Mathf.Abs, AngleDelta, ComputeEndEffectorPosition, solvedTcp.DistanceTo, ApplyJoints` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ApplyWaitingPose@L1635, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.TickTransferPhase@L1821, TransferMaskDemoController.TickArm2PolarMotion@L2615` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2818-2829 | `private bool ApplyArm2PolarPose( / TransferPolarMotionPath motion, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2831-2839 | `if (_arm2.BaseOrigin.GlobalPosition.DistanceTo(motion.BaseGlobal) > / Arm2PolarInterlockTolerance) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2841-2849 | `if (!_arm2ActionZeroCalibration.Matches( / _arm2.BaseOrigin.GlobalPosition, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2851-2858 | `if (!motion.TrySample( / segment, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2860-2869 | `if (_arm2CommandReady && / !motion.TryValidateStep( / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2871-2879 | `if (!TryValidateArm2WristTopology( / motion, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2881-2892 | `Vector2 localPoint = / Arm2AllowedMotionArea.ToLocal(sample.TcpGlobal); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2893-2904 | `bool resetActionZeroBranch = / !_arm2CommandReady && / …` | [代码事实] 检查条件并选择失败或分支路径；执行逆运动学/可达性求解；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2905-2916 | `out float j4, / out float residual, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2917-2925 | `if (IsArm2ActionZeroSample(motion, sample) && / !ValidateArm2ActionZeroPose( / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2927-2933 | `if (residual > PathResidualTolerance) / return StopForArm2MotionError( / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2935-2946 | `if (PlanarArmKinematics.PhysicalBendSign(j3) != / Arm2ActionZeroBendSign) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2948-2959 | `if (_arm2CommandReady) / float jointStepLimit = Mathf.DegToRad( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2960-2967 | `$"previous=({Mathf.RadToDeg(_arm2.J2):F3}, " + / $"{Mathf.RadToDeg(_arm2.J3):F3}, " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2969-2980 | `Vector2 solvedTcp = ComputeEndEffectorPosition( / _arm2, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2981-2988 | `$"solved={FormatVector(solvedTcp)}."); / ApplyJoints(_arm2, j2, j3, j4); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool TryValidateArm2WristTopology( TransferPolarMotionPath motion, TransferPolarMotionSample sample, string context, out TransferWristTopologyMetrics metrics, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryValidateArm2WristTopology` |
| 行号 | `TransferMaskDemoController.cs:L2990-L3037` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferPolarMotionPath motion`<br>`TransferPolarMotionSample sample`<br>`string context`<br>`out TransferWristTopologyMetrics metrics`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `error` |
| 调用的方法 | [代码事实] `TransferWristTopologyGuard.TryEvaluate, Mathf.Max, FormatVector, TransferWristTopologyGuard.TryRequireSide, .StationId.ToString` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ApplyArm2PolarPose@L2818` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2990-3001 | `private bool TryValidateArm2WristTopology( / TransferPolarMotionPath motion, / …` | [代码事实] 检查条件并选择失败或分支路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3002-3013 | `_arm2ActionZeroSolution.WristSingularityMargin, / Mathf.Max( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3014-3025 | `return false; / if (!TransferWristTopologyGuard.TryRequireSide( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3026-3030 | `$"source={_sourceStation?.StationId.ToString() ?? "<none>"}, " + / $"target={_targetStation?.StationId.ToString() ?? "<none>"}, " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 3032-3037 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool IsArm2ActionZeroSample( TransferPolarMotionPath motion, TransferPolarMotionSample sample)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsArm2ActionZeroSample` |
| 行号 | `TransferMaskDemoController.cs:L3039-L3046` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferPolarMotionPath motion`<br>`TransferPolarMotionSample sample` |
| 主要作用 | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `sample.TcpGlobal.DistanceTo, Mathf.Abs, Mathf.Max` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ApplyArm2PolarPose@L2818` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3039-3046 | `private bool IsArm2ActionZeroSample( / TransferPolarMotionPath motion, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool ValidateArm2ActionZeroPose( TransferPolarMotionPath motion, TransferPolarMotionSample sample, float joint3, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateArm2ActionZeroPose` |
| 行号 | `TransferMaskDemoController.cs:L3048-L3081` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferPolarMotionPath motion`<br>`TransferPolarMotionSample sample`<br>`float joint3`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `error` |
| 调用的方法 | [代码事实] `ToolLocalOffset, TransferActionZeroConstraint.TryValidate, Mathf.DegToRad, Mathf.Max` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ApplyArm2PolarPose@L2818` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3048-3059 | `private bool ValidateArm2ActionZeroPose( / TransferPolarMotionPath motion, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3060-3071 | `geometry, / motion.BaseGlobal, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3072-3077 | `out string constraintError)) / error = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3079-3081 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool StopForArm2MotionError(string context, string detail)`

| 项目 | 内容 |
|---|---|
| 方法名 | `StopForArm2MotionError` |
| 行号 | `TransferMaskDemoController.cs:L3083-L3098` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `string context`<br>`string detail` |
| 主要作用 | [代码事实] 实现 `StopForArm2MotionError` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `_running` |
| 调用的方法 | [代码事实] `ReportError, .StationId.ToString, FormatVector, PickupGlobalPosition` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ApplyWaitingPose@L1635, TransferMaskDemoController.TickArm2FoldedHomeTransfer@L2480, TransferMaskDemoController.ApplyArm2FoldedHomePose@L2511, TransferMaskDemoController.ApplyArm2PolarPose@L2818` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3083-3094 | `private bool StopForArm2MotionError(string context, string detail) / _running = false; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3095-3098 | `$"expectedWristSide={Arm2ActionZeroExpectedWristSide}. " + / detail); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ApplyEdgePose( RobotRig rig, TransferPathEdge edge, bool reverse, TransferStationNode source, TransferStationNode target, float normalizedT, Vector2? arm1MoverOverride = null)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyEdgePose` |
| 行号 | `TransferMaskDemoController.cs:L3100-L3183` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `RobotRig rig`<br>`TransferPathEdge edge`<br>`bool reverse`<br>`TransferStationNode source`<br>`TransferStationNode target`<br>`float normalizedT`<br>`Vector2? arm1MoverOverride = null` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `_running, requestedMoverGlobal` |
| 调用的方法 | [代码事实] `float.IsFinite, ReportError, Mathf.Clamp, TryGetArm1MoverForSample, StopForArm1BaseError, TryWriteArm1BasePosition, edge.SampleGlobal, edge.TangentGlobal, ToolDirectionForSample, TrySolvePose, ApplyJoints` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ApplyActiveEdgePose@L2778` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3100-3111 | `private bool ApplyEdgePose( / RobotRig rig, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3112-3119 | `if (!float.IsFinite(normalizedT)) / ReportError( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 3121-3132 | `float t = Mathf.Clamp(normalizedT, 0f, 1f); / if (rig.Id == TransferArmId.Arm1) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 3133-3139 | `out requestedMoverGlobal, / out string sampleError)) / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3141-3147 | `if (!TryWriteArm1BasePosition( / requestedMoverGlobal, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3149-3160 | `Vector2 targetGlobal = edge.SampleGlobal(t, reverse); / Vector2 tangent = edge.TangentGlobal(t, reverse, TangentSampleDistance); / …` | [代码事实] 检查条件并选择失败或分支路径；执行逆运动学/可达性求解；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3161-3170 | `out float j2, / out float j3, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3172-3179 | `if (residual > PathResidualTolerance) / ReportError( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3181-3183 | `ApplyJoints(rig, j2, j3, j4); / return true;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool TryGetArm1MoverAtStationDock( TransferStationNode station, out Vector2 moverGlobal, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryGetArm1MoverAtStationDock` |
| 行号 | `TransferMaskDemoController.cs:L3185-L3215` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationNode station`<br>`out Vector2 moverGlobal`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `moverGlobal, error` |
| 调用的方法 | [代码事实] `.StationId.ToString, ValidateArm1BaseCalibrationUnchanged, _arm1BaseAxis.TryResolveDock, _arm1BaseAxis.TryInterpolate` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ResetDemo@L503` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 约束 Arm1 的 P 关节只在 DockA-DockB 标定轴上移动。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3185-3196 | `private bool TryGetArm1MoverAtStationDock( / TransferStationNode station, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3198-3207 | `if (!ValidateArm1BaseCalibrationUnchanged(out error)) / return false; / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3209-3215 | `return _arm1BaseAxis.TryInterpolate( / dock, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool TryBuildArm1ParkPose( Vector2 moverGlobal, Marker2D tcpMarker, Marker2D directionMarker, int preferredBendSign, out Arm1ParkPose park, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryBuildArm1ParkPose` |
| 行号 | `TransferMaskDemoController.cs:L3217-L3246` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `Vector2 moverGlobal`<br>`Marker2D tcpMarker`<br>`Marker2D directionMarker`<br>`int preferredBendSign`<br>`out Arm1ParkPose park`<br>`out string error` |
| 主要作用 | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `park, error` |
| 调用的方法 | [代码事实] `direction.LengthSquared, TryBuildArm1Pose` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateConfiguration@L675` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3217-3228 | `private bool TryBuildArm1ParkPose( / Vector2 moverGlobal, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3229-3237 | `return false; / Vector2 direction = directionMarker.GlobalPosition - tcpMarker.GlobalPosition; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3239-3246 | `return TryBuildArm1Pose( / moverGlobal, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool TryBuildArm1Pose( Vector2 moverGlobal, Vector2 tcpGlobal, Vector2 toolDirection, int preferredBendSign, out Arm1ParkPose park, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryBuildArm1Pose` |
| 行号 | `TransferMaskDemoController.cs:L3248-L3304` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `Vector2 moverGlobal`<br>`Vector2 tcpGlobal`<br>`Vector2 toolDirection`<br>`int preferredBendSign`<br>`out Arm1ParkPose park`<br>`out string error` |
| 主要作用 | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `park, error` |
| 调用的方法 | [代码事实] `IsFinite, toolDirection.LengthSquared, PlanarArmKinematics.Solve, toolDirection.Angle, FormatVector` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryBuildArm1ParkPose@L3217` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3248-3259 | `private bool TryBuildArm1Pose( / Vector2 moverGlobal, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 3260-3263 | `error = "Action-zero TCP or tool direction is invalid."; / return false;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3265-3276 | `Vector2 baseGlobal = moverGlobal + _arm1.BaseOffsetFromMover; / PlanarArmGeometry geometry = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3277-3286 | `true); / if (!result.Success \|\| result.WasProjected) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3288-3295 | `if (result.PositionResidual > PathResidualTolerance \|\| / !IsFinite(result.Pose)) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 3297-3304 | `park = new Arm1ParkPose( / moverGlobal, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool TryGetArm1ParkPoseForStation( TransferStationNode station, out Arm1ParkPose park, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryGetArm1ParkPoseForStation` |
| 行号 | `TransferMaskDemoController.cs:L3306-L3348` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationNode station`<br>`out Arm1ParkPose park`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `park, error` |
| 调用的方法 | [代码事实] `.StationId.ToString, _arm1BaseAxis.TryResolveDock, direction.LengthSquared, Mathf.Abs, Mathf.AngleDifference, direction.Angle, tcpMarker.GlobalPosition.DistanceTo, Mathf.DegToRad, Mathf.Max` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryBuildArm1StationPath@L3350` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3306-3317 | `private bool TryGetArm1ParkPoseForStation( / TransferStationNode station, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3319-3325 | `if (!_arm1BaseAxis.TryResolveDock( / station.Arm1BaseAnchor.GlobalPosition, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3327-3338 | `bool useDockB = dock >= 0.5f; / park = useDockB ? _arm1ParkB : _arm1ParkA; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3339-3344 | `Mathf.DegToRad(Mathf.Max(Arm1ParkDirectionToleranceDegrees, 0f))) / error = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3346-3348 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool TryBuildArm1StationPath( TransferStationNode station, out TransferStationMotionPath path, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryBuildArm1StationPath` |
| 行号 | `TransferMaskDemoController.cs:L3350-L3482` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationNode station`<br>`out TransferStationMotionPath path`<br>`out string error` |
| 主要作用 | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `path, error` |
| 调用的方法 | [代码事实] `TryGetArm1ParkPoseForStation, TryBuildArm1CanonicalActionZeroPose, PlanarArmKinematics.Forward, station.Arm1HomeTcp.GlobalPosition.DistanceTo, FormatVector, Mathf.Max, Mathf.Clamp, Mathf.DegToRad, TransferStationMotionPlanner.TryBuild, Mathf.Abs, Mathf.AngleDifference, FormatJoints, Vector2.FromAngle, TransferActionZeroConstraint.TryValidate, TryCreateArm1StationMotionProfile` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.ApplyWaitingPose@L1635, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 由关节角和连杆长度重建 TCP，用于显示或残差校验。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3350-3361 | `private bool TryBuildArm1StationPath( / TransferStationNode station, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3362-3370 | `if (!TryGetArm1ParkPoseForStation( / station, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3372-3381 | `Vector2 baseGlobal = / park.MoverGlobal + _arm1.BaseOffsetFromMover; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3383-3394 | `PlanarArmGeometry geometry = / _arm1ActionZeroSolution.Geometry; / …` | [代码事实] 检查条件并选择失败或分支路径；执行正运动学或残差复核；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3395-3398 | `$"{FormatVector(derivedHomeGlobal)}, marker=" + / $"{FormatVector(station.Arm1HomeTcp.GlobalPosition)}."; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3400-3411 | `TransferStationMotionSettings settings = new( / geometry, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 3412-3423 | `baseGlobal, / station.GlobalPosition, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3425-3436 | `float actionZeroTolerance = Mathf.DegToRad( / Mathf.Max(Arm1ActionZeroJointToleranceDegrees, 0f)); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3437-3444 | `error = / $"Station {station.StationId} Home IK does not match the canonical " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3446-3457 | `Vector2 actionZeroToolDirection = / Vector2.FromAngle(path.HomeJoints.ToolAngle); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3458-3469 | `_arm1ActionZeroSolution.WristSingularityMargin, / Mathf.Max(PathResidualTolerance, 0.001f), / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3470-3479 | `if (!TryCreateArm1StationMotionProfile( / path, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3481-3482 | `return true;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool TryBuildArm1CanonicalActionZeroPose( TransferStationNode station, Vector2 baseGlobal, out PlanarJointPose pose, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryBuildArm1CanonicalActionZeroPose` |
| 行号 | `TransferMaskDemoController.cs:L3484-L3562` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationNode station`<br>`Vector2 baseGlobal`<br>`out PlanarJointPose pose`<br>`out string error` |
| 主要作用 | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `pose, error, motionDirection, radialDirection` |
| 调用的方法 | [代码事实] `motionDirection.LengthSquared, radialDirection.LengthSquared, motionDirection.Normalized, radialDirection.Normalized, Mathf.Abs, Cross, Mathf.Max, (centered ? motionDirection : radialDirection).Angle, PlanarArmKinematics.WrapAngle, PlanarArmKinematics.PhysicalBendSign, PlanarArmKinematics.Forward, expectedTcp.DistanceTo, FormatVector, GD.Print, targetOffset.Dot, (station.GlobalPosition - station.Arm1InlineStart.GlobalPosition).Dot, (station.Arm1HomeTcp.GlobalPosition - baseGlobal).Length` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryBuildArm1StationPath@L3350` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 由关节角和连杆长度重建 TCP，用于显示或残差校验。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3484-3495 | `private bool TryBuildArm1CanonicalActionZeroPose( / TransferStationNode station, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3496-3501 | `radialDirection.LengthSquared() <= 0.000001f) / error = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3503-3514 | `motionDirection = motionDirection.Normalized(); / radialDirection = radialDirection.Normalized(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 3515-3517 | `_arm1CanonicalActionZero.Joints.Theta1 + joint2Rotation, / _arm1CanonicalActionZero.Joints.Theta2, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 3519-3527 | `if (_arm1ActionZeroSolution.BendSign != / PlanarArmKinematics.PhysicalBendSign(pose.Theta2)) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3529-3540 | `PlanarArmGeometry geometry = / _arm1ActionZeroSolution.Geometry; / …` | [代码事实] 检查条件并选择失败或分支路径；执行正运动学或残差复核；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3541-3545 | `$"canonical action zero by {tcpError:F3}px; expected " + / $"{FormatVector(expectedTcp)}, marker " + / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3547-3558 | `if (DebugStationParameters) / Vector2 sideTangent = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3560-3562 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool TryGetArm1MoverForSample( TransferStationNode source, TransferStationNode target, float normalizedT, out Vector2 moverGlobal, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryGetArm1MoverForSample` |
| 行号 | `TransferMaskDemoController.cs:L3564-L3607` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationNode source`<br>`TransferStationNode target`<br>`float normalizedT`<br>`out Vector2 moverGlobal`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `moverGlobal, error` |
| 调用的方法 | [代码事实] `.StationId.ToString, ValidateArm1BaseCalibrationUnchanged, _arm1BaseAxis.TryResolveDock, _arm1BaseAxis.TryInterpolate, Ease` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryGetBaseGlobalForSample@L2748, TransferMaskDemoController.ApplyEdgePose@L3100` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 约束 Arm1 的 P 关节只在 DockA-DockB 标定轴上移动。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3564-3575 | `private bool TryGetArm1MoverForSample( / TransferStationNode source, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3576-3578 | `$"{target?.StationId.ToString() ?? "<null>"} requires both station dock mappings."; / return false;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 3580-3591 | `if (!ValidateArm1BaseCalibrationUnchanged(out error)) / return false; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3592-3599 | `if (!_arm1BaseAxis.TryResolveDock( / target.Arm1BaseAnchor.GlobalPosition, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3601-3607 | `return _arm1BaseAxis.TryInterpolate( / sourceDock, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool ValidateArm1BaseCalibrationUnchanged(out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateArm1BaseCalibrationUnchanged` |
| 行号 | `TransferMaskDemoController.cs:L3609-L3632` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `error` |
| 调用的方法 | [代码事实] `_arm1BaseAxis.MatchesCalibration, FormatVector` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryGetArm1MoverAtStationDock@L3185, TransferMaskDemoController.TryGetArm1MoverForSample@L3564, TransferMaskDemoController.TryWriteArm1BasePosition@L3634` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 约束 Arm1 的 P 关节只在 DockA-DockB 标定轴上移动。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3609-3615 | `private bool ValidateArm1BaseCalibrationUnchanged(out string error) / if (Arm1DockA == null \|\| Arm1DockB == null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3617-3628 | `if (!_arm1BaseAxis.MatchesCalibration( / Arm1DockA.GlobalPosition, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3630-3632 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool TryWriteArm1BasePosition(Vector2 requestedMoverGlobal, string context)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryWriteArm1BasePosition` |
| 行号 | `TransferMaskDemoController.cs:L3634-L3649` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `Vector2 requestedMoverGlobal`<br>`string context` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `Arm1BaseMover.GlobalPosition` |
| 调用的方法 | [代码事实] `ValidateArm1BaseCalibrationUnchanged, StopForArm1BaseError, _arm1BaseAxis.TryConstrain` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferMaskDemoController.ApplyArm1JointPose@L2343, TransferMaskDemoController.ApplyEdgePose@L3100` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3634-3637 | `private bool TryWriteArm1BasePosition(Vector2 requestedMoverGlobal, string context) / if (!ValidateArm1BaseCalibrationUnchanged(out string calibratio…` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3639-3645 | `if (!_arm1BaseAxis.TryConstrain( / requestedMoverGlobal, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3647-3649 | `Arm1BaseMover.GlobalPosition = safeMoverGlobal; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool StopForArm1BaseError(string context, string detail)`

| 项目 | 内容 |
|---|---|
| 方法名 | `StopForArm1BaseError` |
| 行号 | `TransferMaskDemoController.cs:L3651-L3663` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `string context`<br>`string detail` |
| 主要作用 | [代码事实] 实现 `StopForArm1BaseError` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `_running` |
| 调用的方法 | [代码事实] `ReportError, .StationId.ToString, FormatVector` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.ApplyWaitingPose@L1635, TransferMaskDemoController.ApplyEdgePose@L3100, TransferMaskDemoController.TryWriteArm1BasePosition@L3634` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 约束 Arm1 的 P 关节只在 DockA-DockB 标定轴上移动。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3651-3662 | `private bool StopForArm1BaseError(string context, string detail) / _running = false; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3663-3663 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private bool TrySolvePose( RobotRig rig, Vector2 baseGlobal, Vector2 targetGlobal, Vector2 toolDirection, bool allowProjection, out float theta1, out float theta2, out float theta3, out float residual, int preferredBendSign = 0)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TrySolvePose` |
| 行号 | `TransferMaskDemoController.cs:L3665-L3748` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `RobotRig rig`<br>`Vector2 baseGlobal`<br>`Vector2 targetGlobal`<br>`Vector2 toolDirection`<br>`bool allowProjection`<br>`out float theta1`<br>`out float theta2`<br>`out float theta3`<br>`out float residual`<br>`int preferredBendSign = 0` |
| 主要作用 | [代码事实] 尝试求解运动学或约束方程，并以布尔值与错误文本报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `theta1, theta2, theta3, residual, distance, toWrist, sign, bestScore, turn` |
| 调用的方法 | [代码事实] `toolDirection.LengthSquared, toolDirection.Normalized, toolDir.Angle, Rotate, ToolLocalOffset, toWrist.Length, Mathf.Max, Mathf.Abs, toWrist.LengthSquared, Mathf.Clamp, toWrist.Normalized, Mathf.Acos, toWrist.Angle, Mathf.Atan2, Mathf.Sin, Mathf.Cos, UnwrapNear, ComputeEndEffectorPosition, actual.DistanceTo, float.IsFinite` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ValidatePathSamples@L1524, TransferMaskDemoController.ApplyArm2PolarPose@L2818, TransferMaskDemoController.ApplyEdgePose@L3100` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3665-3676 | `private bool TrySolvePose( / RobotRig rig, / …` | [代码事实] 执行逆运动学/可达性求解；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3677-3680 | `theta1 = rig.J2; / theta2 = rig.J3; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 3682-3690 | `Vector2 toolDir = toolDirection.LengthSquared() > 0.000001f / ? toolDirection.Normalized() / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3692-3695 | `if (distance > maxReach \|\| distance < minReach) / if (!allowProjection \|\| toWrist.LengthSquared() <= 0.000001f) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3697-3699 | `distance = Mathf.Clamp(distance, minReach, maxReach); / toWrist = toWrist.Normalized() * distance;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 3701-3706 | `float cosBend = / (distance * distance - Link1Length * Link1Length - Link2Length * Link2Length) / / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 3708-3711 | `for (int sign = -1; sign <= 1; sign += 2) / if (preferredBendSign != 0 && sign != preferredBendSign) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3713-3724 | `int minimumTurn = preferredBendSign == 0 ? -1 : 0; / int maximumTurn = preferredBendSign == 0 ? 1 : 0; / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 3725-3730 | `: bend; / float j4 = UnwrapNear(rig.J4, toolAngle - j2 - j3); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 3732-3740 | `if (score >= bestScore) / continue; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3742-3748 | `Vector2 actual = ComputeEndEffectorPosition(rig, theta1, theta2, theta3, baseGlobal); / residual = actual.DistanceTo(targetGlobal); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

### `private Vector2 ComputeEndEffectorPosition( RobotRig rig, float j2, float j3, float j4, Vector2 baseGlobal)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ComputeEndEffectorPosition` |
| 行号 | `TransferMaskDemoController.cs:L3750-L3761` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `Vector2` |
| 参数 | `RobotRig rig`<br>`float j2`<br>`float j3`<br>`float j4`<br>`Vector2 baseGlobal` |
| 主要作用 | [代码事实] 实现 `ComputeEndEffectorPosition` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `AngleToVector, Rotate, ToolLocalOffset` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ApplyArm2PolarPose@L2818, TransferMaskDemoController.TrySolvePose@L3665, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.FindOptimizedRadialExtensionParameter@L1596, ProceduralTransferController.ValidateInlineJunctionKinematics@L2044, ProceduralTransferController.EstimateRadialJointPathLength@L2185, ProceduralTransferController.FindRadialExtensionParameter@L3029, ProceduralTransferController.SegmentPosition@L3123` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3750-3761 | `private Vector2 ComputeEndEffectorPosition( / RobotRig rig, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private Vector2 ToolLocalOffset(RobotRig rig)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ToolLocalOffset` |
| 行号 | `TransferMaskDemoController.cs:L3763-L3766` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `Vector2` |
| 参数 | `RobotRig rig` |
| 主要作用 | [代码事实] 在坐标、角度或表示形式之间转换。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferMaskDemoController.ValidateArm2ActionZeroPose@L3048, TransferMaskDemoController.TrySolvePose@L3665, TransferMaskDemoController.ComputeEndEffectorPosition@L3750, ProceduralTransferController.TryEvaluateUnclampedReachability@L1934, ProceduralTransferController.SelectBendPreferenceForHome@L2570, ProceduralTransferController.SolveIk@L2739, ProceduralTransferController.MaxEndReach@L2974, ProceduralTransferController.MaxRetractRadius@L2980, ProceduralTransferController.SmoothRadialTargetRadius@L2986, ProceduralTransferController.ComputeEndEffectorPosition@L3021` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3763-3766 | `private Vector2 ToolLocalOffset(RobotRig rig) / return rig.EndEffector.Position + PickupLocalOffset;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static Vector2 ToolDirectionForSample( Vector2 baseGlobal, Vector2 tcpGlobal, Vector2 fallback)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ToolDirectionForSample` |
| 行号 | `TransferMaskDemoController.cs:L3768-L3777` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `Vector2 baseGlobal`<br>`Vector2 tcpGlobal`<br>`Vector2 fallback` |
| 主要作用 | [代码事实] 在坐标、角度或表示形式之间转换。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `radial.LengthSquared, radial.Normalized, fallback.Normalized` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidatePathSamples@L1524, TransferMaskDemoController.ApplyEdgePose@L3100` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3768-3777 | `private static Vector2 ToolDirectionForSample( / Vector2 baseGlobal, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private Vector2 PickupGlobalPosition(RobotRig rig)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PickupGlobalPosition` |
| 行号 | `TransferMaskDemoController.cs:L3779-L3783` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `Vector2` |
| 参数 | `RobotRig rig` |
| 主要作用 | [代码事实] 实现 `PickupGlobalPosition` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Rotate` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.StopForArm2MotionError@L3083, TransferMaskDemoController.RefreshWafer@L3802, TransferMaskDemoController.BuildWristSideSnapshot@L3899, ProceduralTransferController.RefreshWafer@L2872, ProceduralTransferHeadlessSmoke._Process@L37` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3779-3783 | `private Vector2 PickupGlobalPosition(RobotRig rig) / return rig.EndEffector.GlobalPosition + / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private static void ApplyJoints(RobotRig rig, float j2, float j3, float j4)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyJoints` |
| 行号 | `TransferMaskDemoController.cs:L3785-L3793` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `RobotRig rig`<br>`float j2`<br>`float j3`<br>`float j4` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `rig.J2, rig.J3, rig.J4, rig.Joint2.Rotation, rig.Joint3.Rotation, rig.Joint4.Rotation` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferMaskDemoController.ApplyArm1JointPose@L2343, TransferMaskDemoController.ApplyArm2FoldedHomePose@L2511, TransferMaskDemoController.ApplyArm2PolarPose@L2818, TransferMaskDemoController.ApplyEdgePose@L3100` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3785-3793 | `private static void ApplyJoints(RobotRig rig, float j2, float j3, float j4) / rig.J2 = j2; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static void RestoreRigAngles(RobotRig rig, float j2, float j3, float j4)`

| 项目 | 内容 |
|---|---|
| 方法名 | `RestoreRigAngles` |
| 行号 | `TransferMaskDemoController.cs:L3795-L3800` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `RobotRig rig`<br>`float j2`<br>`float j3`<br>`float j4` |
| 主要作用 | [代码事实] 实现 `RestoreRigAngles` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `rig.J2, rig.J3, rig.J4` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ValidatePathSamples@L1524` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3795-3800 | `private static void RestoreRigAngles(RobotRig rig, float j2, float j3, float j4) / rig.J2 = j2; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void RefreshWafer()`

| 项目 | 内容 |
|---|---|
| 方法名 | `RefreshWafer` |
| 行号 | `TransferMaskDemoController.cs:L3802-L3821` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `RefreshWafer` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Wafer.GlobalPosition, Wafer.GlobalRotation` |
| 调用的方法 | [代码事实] `PickupGlobalPosition` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Process@L323, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.EnterPhase@L2645, ProceduralTransferController._Ready@L441, ProceduralTransferController._Process@L464, ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.StartCycle@L813, ProceduralTransferController.ResetToHome@L830, ProceduralTransferController.MoveToCenterLine@L846, ProceduralTransferController.ApplyPreset@L871, ProceduralTransferController.SetStationFromOffset@L889` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3802-3809 | `private void RefreshWafer() / if (_waferCarrier == TransferArmId.Arm1) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3811-3816 | `if (_waferCarrier == TransferArmId.Arm2) / Wafer.GlobalPosition = PickupGlobalPosition(_arm2); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3818-3821 | `TransferStationNode station = _stations[_waferStation]; / Wafer.GlobalPosition = station.GlobalPosition; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private float ArrivalProgress()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ArrivalProgress` |
| 行号 | `TransferMaskDemoController.cs:L3823-L3868` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `ArrivalProgress` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `extendPick, retractPick, transfer, extendPlace` |
| 调用的方法 | [代码事实] `ScaledDuration, Arm1LocalMotionDuration, Arm1ActionZeroTransferDuration, Mathf.Min, Mathf.Clamp` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.EmitProgress@L3870` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3823-3834 | `private float ArrivalProgress() / float extendPick = ScaledDuration(ExtendToPickDuration); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3835-3846 | `transfer = Arm1ActionZeroTransferDuration( / _arm1TransferMotion); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3847-3858 | `if (total <= 0.001f) / return 0f; / …` | [代码事实] 检查条件并选择失败或分支路径；按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3859-3865 | `extendPick + PickDwellDuration + retractPick + Mathf.Min(_phaseTime, transfer), / TransferExecutionPhase.ExtendToPlace => / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 3867-3868 | `return Mathf.Clamp(elapsed / total, 0f, 1f);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private void EmitProgress()`

| 项目 | 内容 |
|---|---|
| 方法名 | `EmitProgress` |
| 行号 | `TransferMaskDemoController.cs:L3870-L3897` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `EmitProgress` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `_progressStates.ToArray, ArrivalProgress, BuildWristSideSnapshot, .Invoke` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Ready@L278, TransferMaskDemoController._Process@L323, TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.RunNext@L437, TransferMaskDemoController.Pause@L471, TransferMaskDemoController.Resume@L480, TransferMaskDemoController.SetContinuousEnabled@L489, TransferMaskDemoController.ResetDemo@L503` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3870-3873 | `private void EmitProgress() / if (_route == null) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3875-3886 | `StationProgressState[] states = _progressStates.ToArray(); / bool canRun = _configurationValid && _routeAligned && _phase == TransferExecutionPhase.I…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 3887-3897 | `canRun, / ContinuousEnabled, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private TransferWristSideSnapshot BuildWristSideSnapshot( RobotRig rig, TransferActionZeroSolution actionZero)`

| 项目 | 内容 |
|---|---|
| 方法名 | `BuildWristSideSnapshot` |
| 行号 | `TransferMaskDemoController.cs:L3899-L3950` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `TransferWristSideSnapshot` |
| 参数 | `RobotRig rig`<br>`TransferActionZeroSolution actionZero` |
| 主要作用 | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `TransferWristSideSnapshot` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `AngleToVector, TransferWristTopologyGuard.TryEvaluate, PickupGlobalPosition, Mathf.Max` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.EmitProgress@L3870` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3899-3910 | `private TransferWristSideSnapshot BuildWristSideSnapshot( / RobotRig rig, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3911-3914 | `0, / float.NaN, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 3916-3927 | `Vector2 toolDirection = / AngleToVector(rig.EndEffector.GlobalRotation); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3928-3935 | `return new TransferWristSideSnapshot( / rig.Id, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 3937-3948 | `int sideSign = metrics.Region switch / TransferWristTopologyRegion.Rear => -1, / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3949-3950 | `metrics.SignedWristDistance);` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void ReportError(string message)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ReportError` |
| 行号 | `TransferMaskDemoController.cs:L3952-L3956` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `string message` |
| 主要作用 | [代码事实] 实现 `ReportError` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_diagnostic` |
| 调用的方法 | [代码事实] `GD.PrintErr` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Ready@L278, TransferMaskDemoController._Process@L323, TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.RunNext@L437, TransferMaskDemoController.DiscoverSceneData@L651, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.TickArm1LocalMotion@L2058, TransferMaskDemoController.TickArm1ConstrainedActionZeroTransfer@L2152, TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferMaskDemoController.ApplyArm1JointPose@L2343, TransferMaskDemoController.ResetProgressForNextCycle@L2695, TransferMaskDemoController.StopForArm2MotionError@L3083, TransferMaskDemoController.ApplyEdgePose@L3100, TransferMaskDemoController.StopForArm1BaseError@L3651` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3952-3956 | `private void ReportError(string message) / _diagnostic = message; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private float ScaledDuration(float configuredDuration)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ScaledDuration` |
| 行号 | `TransferMaskDemoController.cs:L3958-L3963` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `float configuredDuration` |
| 主要作用 | [代码事实] 实现 `ScaledDuration` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Max` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L2202, TransferMaskDemoController.LegacyArm1ActionZeroTransferDuration@L2433, TransferMaskDemoController.TickArm2PolarMotion@L2615, TransferMaskDemoController.ArrivalProgress@L3823` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3958-3963 | `private float ScaledDuration(float configuredDuration) / return Mathf.Max(0.001f, configuredDuration) * / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static float Ease(float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Ease` |
| 行号 | `TransferMaskDemoController.cs:L3965-L3969` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `float t` |
| 主要作用 | [代码事实] 实现 `Ease` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `t` |
| 调用的方法 | [代码事实] `Mathf.Clamp` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1HomeTransfer@L2100, TransferMaskDemoController.TickArm1ConstrainedActionZeroTransfer@L2152, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L2202, TransferMaskDemoController.TickArm2PolarMotion@L2615, TransferMaskDemoController.TryGetArm1MoverForSample@L3564` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3965-3969 | `private static float Ease(float t) / t = Mathf.Clamp(t, 0f, 1f); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private static Vector2 AngleToVector(float angle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `AngleToVector` |
| 行号 | `TransferMaskDemoController.cs:L3971-L3974` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `float angle` |
| 主要作用 | [代码事实] 实现 `AngleToVector` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Cos, Mathf.Sin` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ComputeEndEffectorPosition@L3750, TransferMaskDemoController.BuildWristSideSnapshot@L3899, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.SearchInlinePlannerCandidates@L1333, ProceduralTransferController.ApplyPose@L2711, ProceduralTransferController.ComputeEndEffectorPosition@L3021` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3971-3974 | `private static Vector2 AngleToVector(float angle) / return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static Vector2 Rotate(Vector2 vector, float angle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Rotate` |
| 行号 | `TransferMaskDemoController.cs:L3976-L3983` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `Vector2 vector`<br>`float angle` |
| 主要作用 | [代码事实] 实现 `Rotate` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Cos, Mathf.Sin` |
| 被谁调用 | [代码事实] `TransferActionZeroConstraint.TryValidate@L33, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TrySolvePose@L3665, TransferMaskDemoController.ComputeEndEffectorPosition@L3750, TransferMaskDemoController.PickupGlobalPosition@L3779, ProceduralTransferController.DrawPlannerArrow@L699, ProceduralTransferController.TryEvaluateUnclampedReachability@L1934, ProceduralTransferController.SelectBendPreferenceForHome@L2570, ProceduralTransferController.SolveIk@L2739, ProceduralTransferController.PickupGlobalPosition@L3012, ProceduralTransferController.ComputeEndEffectorPosition@L3021, PlanarArmKinematics.Forward@L190, PlanarArmKinematics.Solve@L203, TransferActionZeroResolver.TryResolve@L187, TransferWristTopologyGuard.TryEvaluate@L49, TransferJointSpaceRadialPlanner.TryCreateForTargetTcpRadius@L263` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3976-3983 | `private static Vector2 Rotate(Vector2 vector, float angle) / float cos = Mathf.Cos(angle); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static float WrapAngle(float angle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `WrapAngle` |
| 行号 | `TransferMaskDemoController.cs:L3985-L3992` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `float angle` |
| 主要作用 | [代码事实] 实现 `WrapAngle` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `angle` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.CaptureArm@L207, TransferActionZeroConstraint.TryValidate@L33, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryBuildArm1CanonicalActionZeroPose@L3484, TransferMaskDemoController.AngleDelta@L3994, TransferMaskDemoController.PrintArm1ActionZeroPlan@L4004, TransferMaskHeadlessSmoke.ValidateIdleArm1ActionZero@L734, ProceduralTransferController.ComputeIkCandidate@L2856, ProceduralTransferController.AngleDelta@L3270, PlanarArmKinematics.UnwrapNear@L414, TransferActionZeroResolver.TryResolve@L187` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3985-3992 | `private static float WrapAngle(float angle) / while (angle <= -Mathf.Pi) / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |

### `private static float AngleDelta(float from, float to)`

| 项目 | 内容 |
|---|---|
| 方法名 | `AngleDelta` |
| 行号 | `TransferMaskDemoController.cs:L3994-L3997` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `float from`<br>`float to` |
| 主要作用 | [代码事实] 实现 `AngleDelta` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `WrapAngle` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ValidatePathSamples@L1524, TransferMaskDemoController.ApplyArm2PolarPose@L2818, TransferMaskDemoController.UnwrapNear@L3999, ProceduralInlinePlannerBaselineProbe.Evaluate@L69, JointPose.DistanceTo@L433, JointPose.UnwrappedNear@L440, ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.AddUniquePlannerAngle@L1786, ProceduralTransferController.ScoreHomeJointPose@L1911, ProceduralTransferController.HomeBendScore@L2602, ProceduralTransferController.UnwrapNear@L3265` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3994-3997 | `private static float AngleDelta(float from, float to) / return WrapAngle(to - from);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |

### `private static float UnwrapNear(float reference, float angle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `UnwrapNear` |
| 行号 | `TransferMaskDemoController.cs:L3999-L4002` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `float reference`<br>`float angle` |
| 主要作用 | [代码事实] 实现 `UnwrapNear` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `AngleDelta` |
| 被谁调用 | [代码事实] `TransferArm1ActionZeroPlan.TryCreate@L51, TransferArm2FoldedHomeMotion.TryCreate@L120, TransferArm2FoldedHomeMotion.UnwrapPoseNear@L406, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferMaskDemoController.TrySolvePose@L3665, ProceduralTransferController.TrySolveContinuousIkWithoutMutation@L1981, ProceduralTransferController.EvaluateContinuousIkCandidate@L2811` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3999-4002 | `private static float UnwrapNear(float reference, float angle) / return reference + AngleDelta(reference, angle);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |

### `private void PrintArm1ActionZeroPlan( TransferArm1ActionZeroPlan plan)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PrintArm1ActionZeroPlan` |
| 行号 | `TransferMaskDemoController.cs:L4004-L4031` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `TransferArm1ActionZeroPlan plan` |
| 主要作用 | [代码事实] 实现 `PrintArm1ActionZeroPlan` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `plan.SourceMover.DistanceTo, Mathf.Max, plan.TargetMover.DistanceTo, GD.Print, FormatVector, Mathf.RadToDeg, PlanarArmKinematics.PhysicalBendSign, Mathf.Abs, PlanarArmKinematics.WrapAngle` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 4004-4015 | `private void PrintArm1ActionZeroPlan( / TransferArm1ActionZeroPlan plan) / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 4016-4027 | `: "B"; / GD.Print( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 4028-4031 | `$"baseDistance={plan.BaseDistance:F2}px, " + / $"J2Travel={Mathf.RadToDeg(plan.Joint2Travel):F2}deg, " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static float Cross(Vector2 a, Vector2 b)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Cross` |
| 行号 | `TransferMaskDemoController.cs:L4033-L4036` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `Vector2 a`<br>`Vector2 b` |
| 主要作用 | [代码事实] 实现 `Cross` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferActionZeroConstraint.TryValidate@L33, TransferMaskDemoController.TryBuildArm1CanonicalActionZeroPose@L3484, TransferStationMotionPlanner.TryBuild@L303, ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProceduralInlinePlannerValidation.Curvature@L614, ProceduralInlinePlannerValidation.SegmentsIntersectStrict@L638, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.TryIntersectPlanningLines@L1635, ProceduralTransferController.PreferredBendSignForStation@L1858, ProceduralTransferController.TryScoreG2Transition@L2397, ProceduralTransferController.SegmentsIntersectStrict@L2490, ProceduralTransferController.UpdateBendPreference@L2554, TransferJointSpaceRadialPlanner.TryCreateForTargetTcpRadius@L263, TransferJointSpaceRadialPlanner.TryValidateCommon@L496, TransferJointSpaceRadialPlanner.ValidatePath@L627` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 4033-4036 | `private static float Cross(Vector2 a, Vector2 b) / return a.X * b.Y - a.Y * b.X;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static string FormatJoints(PlanarJointPose pose)`

| 项目 | 内容 |
|---|---|
| 方法名 | `FormatJoints` |
| 行号 | `TransferMaskDemoController.cs:L4038-L4044` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `string` |
| 参数 | `PlanarJointPose pose` |
| 主要作用 | [代码事实] 实现 `FormatJoints` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.RadToDeg` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryBuildArm1StationPath@L3350` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 4038-4044 | `private static string FormatJoints(PlanarJointPose pose) / return / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static string FormatVector(Vector2 value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `FormatVector` |
| 行号 | `TransferMaskDemoController.cs:L4046-L4049` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `string` |
| 参数 | `Vector2 value` |
| 主要作用 | [代码事实] 实现 `FormatVector` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryValidateArm2FoldedPoseEnvelope@L1282, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ValidatePathSamples@L1524, TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferMaskDemoController.ApplyArm2PolarPose@L2818, TransferMaskDemoController.TryValidateArm2WristTopology@L2990, TransferMaskDemoController.StopForArm2MotionError@L3083, TransferMaskDemoController.TryBuildArm1Pose@L3248, TransferMaskDemoController.TryBuildArm1StationPath@L3350, TransferMaskDemoController.TryBuildArm1CanonicalActionZeroPose@L3484, TransferMaskDemoController.ValidateArm1BaseCalibrationUnchanged@L3609, TransferMaskDemoController.StopForArm1BaseError@L3651, TransferMaskDemoController.PrintArm1ActionZeroPlan@L4004, ProceduralTransferController.PrintSelectedPlannerDiagnostics@L2225, ProceduralTransferController.BuildG2BezierControls@L2262` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 4046-4049 | `private static string FormatVector(Vector2 value) / return $"({value.X:F2}, {value.Y:F2})";` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

## 10. 运行时调用流程

[代码事实] 场景树调用 `_Ready()`、`_Process()`；这些入口再调用文件内的规划、采样、校验或显示方法。

## 11. 机械或数学含义

[数学解释] 文件中的 `Vector2` 采用 Godot 2D 全局/局部坐标；角度在 API 内通常用弧度，面向 UI/日志时才转为度。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [场景事实] `[Export]` 只让值可序列化/可在 Inspector 配置，不保证 NodePath 指向的节点存在或类型正确。
- [数学解释] 曲线参数 `t` 等步长通常不对应等距离；弧长表用于把速度意图映射到真实路径距离。
- [场景事实] `GlobalPosition` 受父节点 Transform 影响；Marker 绑定错误会让数学正确但视觉位置错误。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
