# TransferMaskDemoController.cs

> 基线：`c018426147a37a41c68347e378edeff76e2b37d2`；当前工作区实际内容；源文件：`Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs`。

## 1. 一句话作用

[代码事实] Mask 搬运 Demo 的主控制器，负责场景校验、路由推进、双臂规划、晶圆归属和 UI 状态。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs`。
- [代码事实] 物理行数：3565；语法树行数：3566。末尾空行可能使两者相差 1。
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
| `TransferMaskDemoController` | class | `public, partial` | `Node2D` | 5-3565 | [代码事实] 场景控制器，保存运行状态并协调规划、节点写入和 UI。 |
| `RobotRig` | class | `private, sealed` | 无显式基类/接口 | 142-178 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `Arm1ParkPose` | struct | `private, readonly` | 无显式基类/接口 | 180-198 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `Arm1TransferMotion` | class | `private, sealed` | 无显式基类/接口 | 200-206 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |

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
| 保存运行状态 | [代码事实] 声明 125 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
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
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`Action<TransferProgressSnapshot>`、`Dictionary<TransferStationId, TransferStationNode>`、`Godot.Collections.Array<TransferRouteDefinition>`、`List<TransferPathEdge>`、`TransferActionZeroCompatibilityOverride`、`TransferActionZeroProfile`、`TransferActionZeroProfileFingerprint`、`TransferActionZeroSolution`、`TransferActionZeroWristSide`、`TransferArm1ActionZeroPlan`、`TransferArm2ActionZeroCalibration`、`TransferArmId`、`TransferBaseAxis`、`TransferExecutionPhase`、`TransferPathEdge`、`TransferPathPhase`、`TransferPolarMotionPath`、`TransferRouteDefinition`、`TransferStationId`、`TransferStationMotionPath`、`TransferStationNode`。
- [代码事实] 方法中显式创建：`Arm1ParkPose`、`Arm1TransferMotion`、`PlanarJointPose`、`RobotRig`、`TransferWristSideSnapshot`、`Vector2`。
- [工程推断] 控制器通过组合持有节点和规划对象，不通过继承获得某一种机械臂算法。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `Arm1BaseMover` | `Node2D` | `property` / `public`<br>`[ExportGroup("Arm 1 - X moving base")], [Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1BaseMover`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L252, TransferMaskDemoController.ValidateRequiredNodes@L530, TransferMaskDemoController.BeginArm1GlobalDefaultReturn@L1850, TransferMaskDemoContr…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1BaseOrigin` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1BaseOrigin`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L252` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1Joint2` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1Joint2`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L252` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1Joint3` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1Joint3`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L252` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1Joint4` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1Joint4`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L252` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1EndEffector` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1EndEffector`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L252` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1DockA` | `Marker2D` | `property` / `public`<br>`[ExportGroup("Arm 1 base axis calibration")], [Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1DockA`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L530, TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.ValidateArm1BaseCalibrationUnchanged@L3121` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1DockB` | `Marker2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1DockB`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L530, TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.ValidateArm1BaseCalibrationUnchanged@L3121` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1BaseAxisTolerance` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.01,10,0.01")]` | `0.5f` | [代码事实] 由 Godot Inspector 配置的 `Arm1BaseAxisTolerance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoController.PrintArm1ActionZeroPlan@L3519` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1ParkTcpA` | `Marker2D` | `property` / `public`<br>`[ExportGroup("Arm 1 park pose calibration")], [Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1ParkTcpA`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L530, TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TryGetArm1ParkPoseForStation@L2818` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1ParkDirectionA` | `Marker2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1ParkDirectionA`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L530, TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TryGetArm1ParkPoseForStation@L2818` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1ParkTcpB` | `Marker2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1ParkTcpB`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L530, TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TryGetArm1ParkPoseForStation@L2818` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1ParkDirectionB` | `Marker2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1ParkDirectionB`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L530, TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TryGetArm1ParkPoseForStation@L2818` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1ParkBendSign` | `int` | `property` / `public`<br>`[Export(PropertyHint.Range, "-1,1,2")]` | `1` | [代码事实] 由 Godot Inspector 配置的 `Arm1ParkBendSign`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateConfiguration@L647` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1ParkDirectionToleranceDegrees` | `float` | `property` / `public`<br>`[Export]` | `1f` | [代码事实] 由 Godot Inspector 配置的 `Arm1ParkDirectionToleranceDegrees`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TryGetArm1ParkPoseForStation@L2818` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1GlobalDefaultIdleDelay` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.1,120,0.1")]` | `8f` | [代码事实] 由 Godot Inspector 配置的 `Arm1GlobalDefaultIdleDelay`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Process@L297` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1ActionZeroTcpReference` | `Marker2D` | `property` / `public`<br>`[ExportGroup("Arm 1 action zero calibration")], [Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1ActionZeroTcpReference`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L530, TransferMaskDemoController.ValidateConfiguration@L647` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1ActionZeroDirectionReference` | `Marker2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1ActionZeroDirectionReference`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L530, TransferMaskDemoController.ValidateConfiguration@L647` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1ActionZeroJointToleranceDegrees` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.01,2,0.01")]` | `0.1f` | [代码事实] 由 Godot Inspector 配置的 `Arm1ActionZeroJointToleranceDegrees`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoController.TryBuildArm1StationPath@L2862` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1HomeTransferMode` | `Arm1HomeTransferMode` | `property` / `public`<br>`[Export]` | `global::Arm1HomeTransferMode.ConstrainedActionZero` | [代码事实] 由 Godot Inspector 配置的 `Arm1HomeTransferMode`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoController.TickArm1HomeTransfer@L1767, TransferMaskDemoController.Arm1ActionZeroTransferDuration@L20…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1CenterLineTolerance` | `float` | `property` / `public`<br>`[ExportGroup("Arm 1 station motion")], [Export]` | `8f` | [代码事实] 由 Godot Inspector 配置的 `Arm1CenterLineTolerance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryBuildArm1StationPath@L2862, TransferMaskDemoController.TryBuildArm1CanonicalActionZeroPose@L2996` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1RadialClearance` | `float` | `property` / `public`<br>`[Export]` | `35f` | [代码事实] 由 Godot Inspector 配置的 `Arm1RadialClearance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryBuildArm1StationPath@L2862` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1TransitionTrimDistance` | `float` | `property` / `public`<br>`[Export]` | `24f` | [代码事实] 由 Godot Inspector 配置的 `Arm1TransitionTrimDistance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryBuildArm1StationPath@L2862` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1BezierHandleRatio` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.15,0.75,0.01")]` | `0.42f` | [代码事实] 由 Godot Inspector 配置的 `Arm1BezierHandleRatio`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryBuildArm1StationPath@L2862` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1WristSingularityMargin` | `float` | `property` / `public`<br>`[Export]` | `20f` | [代码事实] 由 Godot Inspector 配置的 `Arm1WristSingularityMargin`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryBuildArm1StationPath@L2862` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1MaxRadialJointTravelDegrees` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "1,170,1")]` | `85f` | [代码事实] 由 Godot Inspector 配置的 `Arm1MaxRadialJointTravelDegrees`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryBuildArm1StationPath@L2862` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1EndEffectorSpeedPxPerSecond` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "50,1200,10")]` | `110f` | [代码事实] 由 Godot Inspector 配置的 `Arm1EndEffectorSpeedPxPerSecond`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryCreateArm1StationMotionProfile@L2045` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1MotionRampDuration` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.02,0.50,0.01")]` | `0.08f` | [代码事实] 由 Godot Inspector 配置的 `Arm1MotionRampDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryCreateArm1StationMotionProfile@L2045` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2BaseOrigin` | `Node2D` | `property` / `public`<br>`[ExportGroup("Arm 2 - fixed chamber center")], [Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm2BaseOrigin`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L252` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2Joint2` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm2Joint2`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L252` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2Joint3` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm2Joint3`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L252` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2Joint4` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm2Joint4`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L252` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2EndEffector` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm2EndEffector`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L252` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2ActionZeroTcp` | `Marker2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm2ActionZeroTcp`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L530, TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.ApplyArm2PolarPose@L2344` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2PolarInterlockTolerance` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.001,5,0.001")]` | `0.05f` | [代码事实] 由 Godot Inspector 配置的 `Arm2PolarInterlockTolerance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ApplyArm2PolarPose@L2344, TransferMaskDemoController.IsArm2ActionZeroSample@L2551` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ActionZeroProfile` | `TransferActionZeroProfile` | `property` / `public`<br>`[ExportGroup("Shared action zero")], [Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `ActionZeroProfile`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L530, TransferMaskDemoController.ValidateActionZeroProfileUnchanged@L584, TransferMaskDemoController.ValidateConfiguration@L647` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2UseCompatibilityTargetBendOverride` | `bool` | `property` / `public`<br>`[Export]` | `true` | [代码事实] 由 Godot Inspector 配置的 `Arm2UseCompatibilityTargetBendOverride`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateActionZeroProfileUnchanged@L584, TransferMaskDemoController.ValidateConfiguration@L647` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2CompatibilityTargetBendDegrees` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "1,179,0.1")]` | `170f` | [代码事实] 由 Godot Inspector 配置的 `Arm2CompatibilityTargetBendDegrees`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateActionZeroProfileUnchanged@L584, TransferMaskDemoController.ValidateConfiguration@L647` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2UseCompatibilityWristSideOverride` | `bool` | `property` / `public`<br>`[Export]` | `true` | [代码事实] 由 Godot Inspector 配置的 `Arm2UseCompatibilityWristSideOverride`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateActionZeroProfileUnchanged@L584, TransferMaskDemoController.ValidateConfiguration@L647` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2CompatibilityWristSide` | `TransferActionZeroWristSide` | `property` / `public`<br>`[Export]` | `TransferActionZeroWristSide.Front` | [代码事实] 由 Godot Inspector 配置的 `Arm2CompatibilityWristSide`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateActionZeroProfileUnchanged@L584, TransferMaskDemoController.ValidateConfiguration@L647` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ActionZeroBendToleranceDegrees` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.01,2,0.01")]` | `0.1f` | [代码事实] 由 Godot Inspector 配置的 `ActionZeroBendToleranceDegrees`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.ValidateArm2ActionZeroPose@L2560, TransferMaskDemoController.TryBuildArm1StationPath@L2862` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `StationsRoot` | `Node` | `property` / `public`<br>`[ExportGroup("Scene data")], [Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `StationsRoot`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L530, TransferMaskDemoController.DiscoverSceneData@L623` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PathsRoot` | `Node` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `PathsRoot`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L530, TransferMaskDemoController.DiscoverSceneData@L623` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2AllowedMotionArea` | `Polygon2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm2AllowedMotionArea`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L530, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ValidatePathSamples@L1215, Trans…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Wafer` | `Sprite2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Wafer`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRequiredNodes@L530, TransferMaskDemoController.RefreshWafer@L3323` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Routes` | `Godot.Collections.Array<TransferRouteDefinition>` | `property` / `public`<br>`[ExportGroup("Routes")], [Export]` | `new()` | [代码事实] 由 Godot Inspector 配置的 `Routes`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L252, TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.ValidateRequiredNodes@L530, TransferMaskDemoController.ValidateConf…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `DefaultRouteIndex` | `int` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `DefaultRouteIndex`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Ready@L252` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ContinuousEnabled` | `bool` | `property` / `public`<br>`[Export]` | `true` | [代码事实] 由 Godot Inspector 配置的 `ContinuousEnabled`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController._Process@L297, TransferMaskDemoController.SetContinuousEnabled@L463, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.TickArm1Globa…` | `TransferMaskDemoController.SetContinuousEnabled@L463` | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PickupLocalOffset` | `Vector2` | `property` / `public`<br>`[ExportGroup("Rig pickup binding")], [Export]` | `new(41f, 0f)` | [代码事实] 由 Godot Inspector 配置的 `PickupLocalOffset`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateRigGeometryAgainstProfile@L562, TransferMaskDemoController.ToolLocalOffset@L3275, TransferMaskDemoController.PickupGlobalPosition@L3291` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `CurveApproachFraction` | `float` | `property` / `public`<br>`[ExportGroup("Path sampling")], [Export(PropertyHint.Range, "0.05,0.45,0.01")]` | `0.20f` | [代码事实] 由 Godot Inspector 配置的 `CurveApproachFraction`；改变它会影响场景绑定、规划阈值或显示参数。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `TangentSampleDistance` | `float` | `property` / `public`<br>`[Export]` | `4f` | [代码事实] 由 Godot Inspector 配置的 `TangentSampleDistance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidatePathSamples@L1215, TransferMaskDemoController.ValidateArm2RadialTangents@L1310, TransferMaskDemoController.ApplyEdgePose@L2612` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PathEndpointTolerance` | `float` | `property` / `public`<br>`[Export]` | `2f` | [代码事实] 由 Godot Inspector 配置的 `PathEndpointTolerance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.ValidateRouteLeg@L936, TransferMaskDemoController.ApplyArm1StationPathSample@L1916, TransferMaskD…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PathResidualTolerance` | `float` | `property` / `public`<br>`[Export]` | `2f` | [代码事实] 由 Godot Inspector 配置的 `PathResidualTolerance`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ValidatePathSamples@L1215, Trans…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PathValidationSamples` | `int` | `property` / `public`<br>`[Export]` | `48` | [代码事实] 由 Godot Inspector 配置的 `PathValidationSamples`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ValidatePathSamples@L1215, TransferMaskDemoController.TryPrepareArm1TransferMotion@L163…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm2RadialTangentToleranceDegrees` | `float` | `property` / `public`<br>`[Export]` | `70f` | [代码事实] 由 Godot Inspector 配置的 `Arm2RadialTangentToleranceDegrees`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidatePathSamples@L1215, TransferMaskDemoController.ValidateArm2RadialTangents@L1310` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ValidationJointStepLimitDegrees` | `float` | `property` / `public`<br>`[Export]` | `170f` | [代码事实] 由 Godot Inspector 配置的 `ValidationJointStepLimitDegrees`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ValidatePathSamples@L1215, TransferMaskDemoController.ApplyArm2PolarPose@L2344, Transfe…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `MotionSpeedDegPerSecond` | `float` | `property` / `public`<br>`[ExportGroup("Motion timing")], [Export]` | `90f` | [代码事实] 由 Godot Inspector 配置的 `MotionSpeedDegPerSecond`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoController.JointTravelDuration@L2033, TransferMaskDemoController.ScaledDuration@L3473` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ReferenceMotionSpeedDegPerSecond` | `float` | `property` / `public`<br>`[Export]` | `90f` | [代码事实] 由 Godot Inspector 配置的 `ReferenceMotionSpeedDegPerSecond`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ScaledDuration@L3473` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ExtendToPickDuration` | `float` | `property` / `public`<br>`[Export]` | `0.65f` | [代码事实] 由 Godot Inspector 配置的 `ExtendToPickDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TickTransferPhase@L1490, TransferMaskDemoController.ArrivalProgress@L3344` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PickDwellDuration` | `float` | `property` / `public`<br>`[Export]` | `0.28f` | [代码事实] 由 Godot Inspector 配置的 `PickDwellDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TickTransferPhase@L1490, TransferMaskDemoController.ArrivalProgress@L3344` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `RetractFromPickDuration` | `float` | `property` / `public`<br>`[Export]` | `0.55f` | [代码事实] 由 Godot Inspector 配置的 `RetractFromPickDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TickTransferPhase@L1490, TransferMaskDemoController.ArrivalProgress@L3344` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `HomeTransferDuration` | `float` | `property` / `public`<br>`[Export]` | `1.60f` | [代码事实] 由 Godot Inspector 配置的 `HomeTransferDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TickTransferPhase@L1490, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L1869, Tr…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ExtendToPlaceDuration` | `float` | `property` / `public`<br>`[Export]` | `0.55f` | [代码事实] 由 Godot Inspector 配置的 `ExtendToPlaceDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TickTransferPhase@L1490, TransferMaskDemoController.ArrivalProgress@L3344` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlaceDwellDuration` | `float` | `property` / `public`<br>`[Export]` | `0.28f` | [代码事实] 由 Godot Inspector 配置的 `PlaceDwellDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TickTransferPhase@L1490` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `RetractFromPlaceDuration` | `float` | `property` / `public`<br>`[Export]` | `0.55f` | [代码事实] 由 Godot Inspector 配置的 `RetractFromPlaceDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TickTransferPhase@L1490` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `AutoLoopDelay` | `float` | `property` / `public`<br>`[Export]` | `0.25f` | [代码事实] 由 Godot Inspector 配置的 `AutoLoopDelay`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.SetContinuousEnabled@L463, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L1869, TransferMaskDemoCont…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `DebugActionZeroTransfer` | `bool` | `property` / `public`<br>`[ExportGroup("Diagnostics")], [Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `DebugActionZeroTransfer`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `DebugBendMetrics` | `bool` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `DebugBendMetrics`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.ValidateConfiguration@L647` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `DebugStationParameters` | `bool` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `DebugStationParameters`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskDemoController.TryBuildArm1CanonicalActionZeroPose@L2996` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ProgressChanged` | `Action<TransferProgressSnapshot>` | `event` / `public` | 未显式初始化 | [代码事实] 保存 `ProgressChanged` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.EmitProgress@L3385` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `SelectedRouteIndex` | `int` | `property` / `public` | `-1` | [代码事实] 保存 `SelectedRouteIndex` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController._Ready@L252, TransferMaskDemoController.SelectRoute@L368` | `TransferMaskDemoController._Ready@L252, TransferMaskDemoController.SelectRoute@L368` | 对象实例生命周期 |
| `Link1Length` | `float` | `property` / `public` | `ActionZeroProfile?.Link1Length ?? float.NaN` | [代码事实] 保存 `Link1Length` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ApplyArm1StationPathSample@L1916, TransferMaskDemoController.ValidateArm2ActionZeroPose@L2560, TransferMaskDemoController.TrySolvePose@L3177, TransferMa…` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Link2Length` | `float` | `property` / `public` | `ActionZeroProfile?.Link2Length ?? float.NaN` | [代码事实] 保存 `Link2Length` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ApplyArm1StationPathSample@L1916, TransferMaskDemoController.ValidateArm2ActionZeroPose@L2560, TransferMaskDemoController.TrySolvePose@L3177, TransferMa…` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `ReachEpsilon` | `float` | `property` / `public` | `ActionZeroProfile?.ReachEpsilon ?? float.NaN` | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferMaskDemoController.ApplyArm1StationPathSample@L1916, TransferMaskDemoController.ValidateArm2ActionZeroPose@L2560, TransferMaskDemoController.TrySolvePose@L3177` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm1ActionZeroBendSign` | `int` | `property` / `public` | `_arm1ActionZeroSolution.BendSign` | [代码事实] 保存 `Arm1ActionZeroBendSign` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm1ActionZeroTargetBendDegrees` | `float` | `property` / `public` | `Mathf.RadToDeg(_arm1ActionZeroSolution.TargetBendRadians)` | [代码事实] 保存 `Arm1ActionZeroTargetBendDegrees` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm1ActionZeroExpectedWristSide` | `TransferActionZeroWristSide` | `property` / `public` | `_arm1ActionZeroSolution.WristSide` | [代码事实] 保存 `Arm1ActionZeroExpectedWristSide` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm1ActionZeroWristSideSign` | `int` | `property` / `public` | `_arm1ActionZeroSolution.WristSideSign` | [代码事实] 保存 `Arm1ActionZeroWristSideSign` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm1ActionZeroSignedWristDistance` | `float` | `property` / `public` | `_arm1ActionZeroSolution.SignedWristDistance` | [代码事实] 保存 `Arm1ActionZeroSignedWristDistance` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm2ActionZeroBendSign` | `int` | `property` / `public` | `_arm2ActionZeroSolution.BendSign` | [代码事实] 保存 `Arm2ActionZeroBendSign` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ApplyArm2PolarPose@L2344, TransferMaskDemoController.ValidateArm2ActionZeroPose@L2560` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm2ActionZeroTargetBendDegrees` | `float` | `property` / `public` | `Mathf.RadToDeg(_arm2ActionZeroSolution.TargetBendRadians)` | [代码事实] 保存 `Arm2ActionZeroTargetBendDegrees` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TryValidateArm2WristTopology@L2516, TransferMaskDemoController.ValidateArm2ActionZeroPose@L2560, …` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm2ActionZeroExpectedWristSide` | `TransferActionZeroWristSide` | `property` / `public` | `_arm2ActionZeroSolution.WristSide` | [代码事实] 保存 `Arm2ActionZeroExpectedWristSide` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.ValidateArm2ActionZeroPose@L2560, TransferMaskDemoController.StopForArm2MotionError@L2595` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm2ActionZeroWristSideSign` | `int` | `property` / `public` | `_arm2ActionZeroSolution.WristSideSign` | [代码事实] 保存 `Arm2ActionZeroWristSideSign` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ValidateConfiguration@L647` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Arm2ActionZeroSignedWristDistance` | `float` | `property` / `public` | `_arm2ActionZeroSolution.SignedWristDistance` | [代码事实] 保存 `Arm2ActionZeroSignedWristDistance` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ValidateConfiguration@L647` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Id` | `TransferArmId` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Id` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ApplyWaitingPose@L1326, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.TickTransferPhase@L1490, TransferMaskDemoControll…` | `RobotRig.RobotRig@L157` | 对象实例生命周期 |
| `BaseMover` | `Node2D` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `BaseMover` 对应的配置、结构化结果或运行数据。 | `RobotRig.RobotRig@L157` | `RobotRig.RobotRig@L157` | 对象实例生命周期 |
| `BaseOrigin` | `Node2D` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `BaseOrigin` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ValidateRig@L553, TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TryCreateArm2PolarMotion@L1006, TransferMaskDemoCont…` | `RobotRig.RobotRig@L157` | 对象实例生命周期 |
| `Joint2` | `Node2D` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskDemoController.ValidateRig@L553, TransferMaskDemoController.CacheRigAngles@L616, TransferMaskDemoController.ApplyJoints@L3297, RobotRig.RobotRig@L157` | `RobotRig.RobotRig@L157` | 对象实例生命周期 |
| `Joint3` | `Node2D` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskDemoController.ValidateRig@L553, TransferMaskDemoController.ValidateRigGeometryAgainstProfile@L562, TransferMaskDemoController.CacheRigAngles@L616, TransferMaskDemoCon…` | `RobotRig.RobotRig@L157` | 对象实例生命周期 |
| `Joint4` | `Node2D` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskDemoController.ValidateRig@L553, TransferMaskDemoController.ValidateRigGeometryAgainstProfile@L562, TransferMaskDemoController.CacheRigAngles@L616, TransferMaskDemoCon…` | `RobotRig.RobotRig@L157` | 对象实例生命周期 |
| `EndEffector` | `Node2D` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `EndEffector` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ValidateRig@L553, TransferMaskDemoController.ValidateRigGeometryAgainstProfile@L562, TransferMaskDemoController.ToolLocalOffset@L3275, TransferMaskDemoC…` | `RobotRig.RobotRig@L157` | 对象实例生命周期 |
| `NominalMoverGlobal` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `RobotRig.RobotRig@L157` | `RobotRig.RobotRig@L157` | 对象实例生命周期 |
| `BaseOffsetFromMover` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `BaseOffsetFromMover` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.Arm1MoverGlobalForPath@L2118, TransferMaskDemoController.TryGetBaseGlobalForSample@L2274, Transfe…` | `RobotRig.RobotRig@L157` | 对象实例生命周期 |
| `J2` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskDemoController.CacheRigAngles@L616, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ValidatePathSamples@L1215, TransferMask…` | `TransferMaskDemoController.CacheRigAngles@L616, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ValidatePathSamples@L1215, TransferMask…` | 对象实例生命周期 |
| `J3` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskDemoController.CacheRigAngles@L616, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ValidatePathSamples@L1215, TransferMask…` | `TransferMaskDemoController.CacheRigAngles@L616, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ValidatePathSamples@L1215, TransferMask…` | 对象实例生命周期 |
| `J4` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskDemoController.CacheRigAngles@L616, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ValidatePathSamples@L1215, TransferMask…` | `TransferMaskDemoController.CacheRigAngles@L616, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ValidatePathSamples@L1215, TransferMask…` | 对象实例生命周期 |
| `MoverGlobal` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferMaskDemoController.TickArm1GlobalDefaultReturn@L1869, TransferMaskDemoController.TryBuildArm1StationPath@L2862, Arm1ParkPose.Arm1ParkPose@L187` | `Arm1ParkPose.Arm1ParkPose@L187` | 对象实例生命周期 |
| `TcpGlobal` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ApplyArm1StationPathSample@L1916, TransferMaskDemoController.ApplyArm2PolarPose@L2344, …` | `Arm1ParkPose.Arm1ParkPose@L187` | 对象实例生命周期 |
| `ToolAngle` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskDemoController.ApplyArm1StationPathSample@L1916, TransferMaskDemoController.TryGetArm1ParkPoseForStation@L2818, TransferMaskDemoController.TryBuildArm1StationPath@L286…` | `Arm1ParkPose.Arm1ParkPose@L187` | 对象实例生命周期 |
| `Joints` | `PlanarJointPose` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L1869,…` | `Arm1ParkPose.Arm1ParkPose@L187` | 对象实例生命周期 |
| `SourcePath` | `TransferStationMotionPath` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `SourcePath` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoController.TickArm1LocalMotion@L1725, TransferMa…` | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634` | 对象实例生命周期 |
| `TargetPath` | `TransferStationMotionPath` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `TargetPath` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoController.TickArm1LocalMotion@L1725, TransferMaskDemoController.TickArm1HomeTransfer@L1767, Transfe…` | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634` | 对象实例生命周期 |
| `ActionZeroPlan` | `TransferArm1ActionZeroPlan` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `ActionZeroPlan` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoController.TickArm1ConstrainedActionZeroTransfer@L1819, TransferMaskDemoController.Arm1ActionZeroTra…` | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634` | 对象实例生命周期 |
| `HasConstrainedActionZeroPlan` | `bool` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `HasConstrainedActionZeroPlan` 对应的配置、结构化结果或运行数据。 | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoController.TickArm1ConstrainedActionZeroTransfer@L1819, TransferMaskDemoController.Arm1ActionZeroTra…` | `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634` | 对象实例生命周期 |
| `_stations` | `Dictionary<TransferStationId, TransferStationNode>` | `field` / `private` | `new()` | [代码事实] 缓存当前工位或路线状态，供拓扑推进与 UI 查询。 | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.DiscoverSceneData@L623, TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.Val…` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_pathEdges` | `List<TransferPathEdge>` | `field` / `private` | `new()` | [代码事实] 缓存当前已构建的路径/计划，供逐帧采样而无需重复规划。 | `TransferMaskDemoController.DiscoverSceneData@L623, TransferMaskDemoController.FindEdge@L2251` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_progressStates` | `List<StationProgressState>` | `field` / `private` | `new()` | [代码事实] 保存当前状态机阶段，决定每帧执行哪个分支。 | `TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.EnterPhase@L…` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_arm1` | `RobotRig` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController._Ready@L252, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.ValidateRequiredNodes@L530, TransferMaskDemoController.ValidateConfig…` | `TransferMaskDemoController._Ready@L252` | 节点或对象实例运行期 |
| `_arm2` | `RobotRig` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController._Ready@L252, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.ValidateRequiredNodes@L530, TransferMaskDemoController.ValidateConfig…` | `TransferMaskDemoController._Ready@L252` | 节点或对象实例运行期 |
| `_arm1BaseAxis` | `TransferBaseAxis` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L1869,…` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_arm1ParkA` | `Arm1ParkPose` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L1869, TransferMaskDemoController.TryGetArm1ParkPoseForStation@L2818` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_arm1ParkB` | `Arm1ParkPose` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TryGetArm1ParkPoseForStation@L2818` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_arm1CanonicalActionZero` | `Arm1ParkPose` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoController.TryBuildArm1CanonicalActionZeroPos…` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_arm1ActionZeroSolution` | `TransferActionZeroSolution` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ValidateRigGeometryAgainstProfile@L562, TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TryBuildArm1Pose@L2760, Transf…` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_arm2ActionZeroSolution` | `TransferActionZeroSolution` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TryValidateArm2WristTopology@L2516, TransferMaskDemoController.EmitProgress@L3385` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_actionZeroProfileFingerprint` | `TransferActionZeroProfileFingerprint` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ValidateActionZeroProfileUnchanged@L584, TransferMaskDemoController.ValidateConfiguration@L647` | `TransferMaskDemoController.ValidateConfiguration@L647` | 节点或对象实例运行期 |
| `_arm2ActionZeroCompatibility` | `TransferActionZeroCompatibilityOverride` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ValidateActionZeroProfileUnchanged@L584, TransferMaskDemoController.ValidateConfiguration@L647` | `TransferMaskDemoController.ValidateConfiguration@L647` | 节点或对象实例运行期 |
| `_arm1TransferMotion` | `Arm1TransferMotion` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoContr…` | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoController.CompleteTransfer@L2194` | 节点或对象实例运行期 |
| `_arm2ActionZeroCalibration` | `TransferArm2ActionZeroCalibration` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TryCreateArm2PolarMotion@L1006, TransferMaskDemoController.ApplyArm2PolarPose@L2344, TransferMask…` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_arm2TransferMotion` | `TransferPolarMotionPath` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.TickTransferPhase@L1490, TransferMaskDemoController.TickA…` | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.CompleteTransfer@L2194` | 节点或对象实例运行期 |
| `_arm2CommandReady` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.ApplyWaitingPose@L1326, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.Comple…` | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.ApplyWaitingPose@L1326, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.Comple…` | 节点或对象实例运行期 |
| `_arm2LastCommandedTcp` | `Vector2` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ApplyArm2PolarPose@L2344` | `TransferMaskDemoController.ApplyArm2PolarPose@L2344` | 节点或对象实例运行期 |
| `_activeRig` | `RobotRig` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.TickTransferPhase@L1490, TransferMaskDemoController.Begin…` | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.BeginArm1GlobalDefaultReturn@L1850, TransferMaskDemoContr…` | 节点或对象实例运行期 |
| `_route` | `TransferRouteDefinition` | `field` / `private` | 未显式初始化 | [代码事实] 缓存当前工位或路线状态，供拓扑推进与 UI 查询。 | `TransferMaskDemoController._Ready@L252, TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.RunNext@L411, TransferMaskDemoController.ResetDemo@L477, TransferMa…` | `TransferMaskDemoController._Ready@L252, TransferMaskDemoController.SelectRoute@L368` | 节点或对象实例运行期 |
| `_activeEdge` | `TransferPathEdge` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.CompleteTransfer@L2194, TransferMaskDemoController.ApplyA…` | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.CompleteTransfer@L2194` | 节点或对象实例运行期 |
| `_sourceStation` | `TransferStationNode` | `field` / `private` | 未显式初始化 | [代码事实] 缓存当前工位或路线状态，供拓扑推进与 UI 查询。 | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoContr…` | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.CompleteTransfer@L2194` | 节点或对象实例运行期 |
| `_targetStation` | `TransferStationNode` | `field` / `private` | 未显式初始化 | [代码事实] 缓存当前工位或路线状态，供拓扑推进与 UI 查询。 | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoContr…` | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.CompleteTransfer@L2194` | 节点或对象实例运行期 |
| `_waferCarrier` | `TransferArmId` | `field` / `private` | `TransferArmId.None` | [代码事实] 保存晶圆所在工位或承载机械臂的运行时归属。 | `TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.TickTransfer…` | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.TickTransferPhase@L1490, TransferMaskDemoController.TickArm1LocalMotion@L1725, TransferMaskDemoController.Tic…` | 节点或对象实例运行期 |
| `_waferStation` | `TransferStationId` | `field` / `private` | `TransferStationId.F01` | [代码事实] 缓存当前工位或路线状态，供拓扑推进与 UI 查询。 | `TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.ApplyWaitingPose@L1326, TransferMaskDemoController.StartNextTran…` | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.EnterPhase@L2177` | 节点或对象实例运行期 |
| `_phase` | `TransferExecutionPhase` | `field` / `private` | `TransferExecutionPhase.Idle` | [代码事实] 保存当前状态机阶段，决定每帧执行哪个分支。 | `TransferMaskDemoController._Process@L297, TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.RunNext@L411, TransferMaskDemoController.TogglePause@L434, Transf…` | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L1869, TransferMaskDemoController.EnterPhase@L2177, TransferMaskDemoController.Co…` | 节点或对象实例运行期 |
| `_pathPhase` | `TransferPathPhase` | `field` / `private` | `TransferPathPhase.None` | [代码事实] 保存当前状态机阶段，决定每帧执行哪个分支。 | `TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.ResetProgres…` | `TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.ResetProgres…` | 节点或对象实例运行期 |
| `_activeEdgeReverse` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.ApplyActiveEdgePose@L2304` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_initialized` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController._Ready@L252, TransferMaskDemoController._Process@L297, TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.RunNext@L411, TransferMas…` | `TransferMaskDemoController._Ready@L252` | 节点或对象实例运行期 |
| `_configurationValid` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController._Ready@L252, TransferMaskDemoController.RunNext@L411, TransferMaskDemoController.EmitProgress@L3385` | `TransferMaskDemoController._Ready@L252` | 节点或对象实例运行期 |
| `_routeAligned` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 缓存当前工位或路线状态，供拓扑推进与 UI 查询。 | `TransferMaskDemoController._Process@L297, TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.RunNext@L411, TransferMaskDemoController.SetContinuousEnabled@L46…` | `TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.ResetProgressForNextCycle@L2221` | 节点或对象实例运行期 |
| `_running` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController._Process@L297, TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.RunNext@L411, TransferMaskDemoController.SetContinuousEnabled@L46…` | `TransferMaskDemoController._Process@L297, TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.RunNext@L411, TransferMaskDemoController.SetContinuousEnabled@L46…` | 节点或对象实例运行期 |
| `_paused` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController._Process@L297, TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.RunNext@L411, TransferMaskDemoController.TogglePause@L434, Transf…` | `TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.RunNext@L411, TransferMaskDemoController.Pause@L445, TransferMaskDemoController.Resume@L454, TransferMaskDe…` | 节点或对象实例运行期 |
| `_cycleComplete` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController._Process@L297, TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.RunNext@L411, TransferMaskDemoController.ResetDemo@L477, Transfer…` | `TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.CompleteTran…` | 节点或对象实例运行期 |
| `_sourceStepIndex` | `int` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.EnterPhase@L…` | `TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.CompleteTransfer@L2194, TransferMaskDemoController.ResetProgress…` | 节点或对象实例运行期 |
| `_phaseTime` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 保存当前状态机阶段，决定每帧执行哪个分支。 | `TransferMaskDemoController._Process@L297, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.TickTransferPhase@L1490, TransferMaskDemoController.TickArm1LocalMo…` | `TransferMaskDemoController._Process@L297, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L1869, TransferMaskDemoController.Enter…` | 节点或对象实例运行期 |
| `_idleDelay` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController._Process@L297, TransferMaskDemoController.RunNext@L411, TransferMaskDemoController.SetContinuousEnabled@L463, TransferMaskDemoController.ResetDemo@L477,…` | `TransferMaskDemoController._Process@L297, TransferMaskDemoController.RunNext@L411, TransferMaskDemoController.SetContinuousEnabled@L463, TransferMaskDemoController.ResetDemo@L477,…` | 节点或对象实例运行期 |
| `_arm1GlobalDefaultIdleTime` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 保存阶段或动画累计时间，用于时间参数化。 | `TransferMaskDemoController._Process@L297, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.TickArm1GlobalD…` | `TransferMaskDemoController._Process@L297, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.TickArm1GlobalD…` | 节点或对象实例运行期 |
| `_arm1AtGlobalDefault` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController._Process@L297, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.TickArm1GlobalD…` | `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L1869` | 节点或对象实例运行期 |
| `_arm1GlobalReturnStartJoints` | `PlanarJointPose` | `field` / `private` | 未显式初始化 | [代码事实] 缓存关节节点或连续角度状态，避免 IK 分支和角度环绕跳变。 | `TransferMaskDemoController.BeginArm1GlobalDefaultReturn@L1850, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L1869` | `TransferMaskDemoController.BeginArm1GlobalDefaultReturn@L1850` | 节点或对象实例运行期 |
| `_arm1GlobalReturnStartMover` | `Vector2` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.BeginArm1GlobalDefaultReturn@L1850, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L1869` | `TransferMaskDemoController.BeginArm1GlobalDefaultReturn@L1850` | 节点或对象实例运行期 |
| `_diagnostic` | `string` | `field` / `private` | `string.Empty` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.EmitProgress…` | `TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.ReportError@…` | 节点或对象实例运行期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public RobotRig( TransferArmId id, Node2D baseMover, Node2D baseOrigin, Node2D joint2, Node2D joint3, Node2D joint4, Node2D endEffector)` | 157-177 | `public` / instance | `(constructor)` | [代码事实] 实现 `RobotRig` 对应的局部计算、状态转换或辅助操作。 |
| `public Arm1ParkPose( Vector2 moverGlobal, Vector2 tcpGlobal, float toolAngle, PlanarJointPose joints)` | 187-197 | `public` / instance | `(constructor)` | [代码事实] 实现 `Arm1ParkPose` 对应的局部计算、状态转换或辅助操作。 |
| `public override void _Ready()` | 252-295 | `public` / instance | `void` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| `public override void _Process(double delta)` | 297-366 | `public` / instance | `void` | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 |
| `public bool SelectRoute(int routeIndex)` | 368-409 | `public` / instance | `bool` | [代码事实] 实现 `SelectRoute` 对应的局部计算、状态转换或辅助操作。 |
| `public void RunNext()` | 411-432 | `public` / instance | `void` | [代码事实] 实现 `RunNext` 对应的局部计算、状态转换或辅助操作。 |
| `public void TogglePause()` | 434-443 | `public` / instance | `void` | [代码事实] 在坐标、角度或表示形式之间转换。 |
| `public void Pause()` | 445-452 | `public` / instance | `void` | [代码事实] 实现 `Pause` 对应的局部计算、状态转换或辅助操作。 |
| `public void Resume()` | 454-461 | `public` / instance | `void` | [代码事实] 实现 `Resume` 对应的局部计算、状态转换或辅助操作。 |
| `public void SetContinuousEnabled(bool enabled)` | 463-475 | `public` / instance | `void` | [代码事实] 更新配置或运行状态，并同步必要的派生显示/缓存。 |
| `public void ResetDemo()` | 477-528 | `public` / instance | `void` | [代码事实] 清空运行态并把工位、晶圆和机械臂恢复到路线初始状态。 |
| `private bool ValidateRequiredNodes()` | 530-551 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private static bool ValidateRig(RobotRig rig)` | 553-560 | `private` / static | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool ValidateRigGeometryAgainstProfile( RobotRig rig, out string error)` | 562-582 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool ValidateActionZeroProfileUnchanged(out string error)` | 584-614 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private static void CacheRigAngles(RobotRig rig)` | 616-621 | `private` / static | `void` | [代码事实] 实现 `CacheRigAngles` 对应的局部计算、状态转换或辅助操作。 |
| `private void DiscoverSceneData()` | 623-645 | `private` / instance | `void` | [代码事实] 实现 `DiscoverSceneData` 对应的局部计算、状态转换或辅助操作。 |
| `private bool ValidateConfiguration(out string error)` | 647-934 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool ValidateRouteLeg( TransferRouteDefinition route, int targetIndex, out string error)` | 936-1004 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool TryCreateArm2PolarMotion( TransferStationNode source, TransferStationNode target, out TransferPolarMotionPath motion, out string error)` | 1006-1033 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private bool ValidateArm2PolarMotionSamples( TransferPolarMotionPath motion, TransferStationNode source, TransferStationNode target, out string error)` | 1035-1213 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool ValidatePathSamples( TransferPathEdge edge, bool reverse, TransferStationNode source, TransferStationNode target, TransferArmId arm, out string error)` | 1215-1308 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool ValidateArm2RadialTangents( TransferPathEdge edge, bool reverse, TransferStationNode source, TransferStationNode target, Vector2 baseGlobal)` | 1310-1324 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private void ApplyWaitingPose(RobotRig rig)` | 1326-1380 | `private` / instance | `void` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private void StartNextTransfer()` | 1382-1488 | `private` / instance | `void` | [代码事实] 验证当前路线步骤并创建一次源工位到目标工位的搬运计划。 |
| `private void TickTransferPhase()` | 1490-1632 | `private` / instance | `void` | [代码事实] 根据执行阶段分派伸出、停留、缩回和跨工位动作。 |
| `private bool TryPrepareArm1TransferMotion(out string error)` | 1634-1723 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private void TickArm1LocalMotion( bool sourceSide, bool extending, bool carrying, TransferExecutionPhase next)` | 1725-1765 | `private` / instance | `void` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| `private void TickArm1HomeTransfer()` | 1767-1817 | `private` / instance | `void` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| `private void TickArm1ConstrainedActionZeroTransfer()` | 1819-1848 | `private` / instance | `void` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| `private void BeginArm1GlobalDefaultReturn()` | 1850-1867 | `private` / instance | `void` | [代码事实] 实现 `BeginArm1GlobalDefaultReturn` 对应的局部计算、状态转换或辅助操作。 |
| `private void TickArm1GlobalDefaultReturn()` | 1869-1906 | `private` / instance | `void` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| `private bool ApplyArm1ActionZero( TransferStationMotionPath path, TransferStationNode station, string context)` | 1908-1914 | `private` / instance | `bool` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private bool ApplyArm1StationPathSample( TransferStationMotionPath path, float normalizedT, TransferStationNode station, string context)` | 1916-2008 | `private` / instance | `bool` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private bool ApplyArm1JointPose( Vector2 moverGlobal, PlanarJointPose joints, string context)` | 2010-2031 | `private` / instance | `bool` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private float JointTravelDuration(PlanarJointPose from, PlanarJointPose to)` | 2033-2043 | `private` / instance | `float` | [代码事实] 实现 `JointTravelDuration` 对应的局部计算、状态转换或辅助操作。 |
| `private bool TryCreateArm1StationMotionProfile( TransferStationMotionPath path, out ArcLengthMotionProfile profile, out string error)` | 2045-2063 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private float Arm1StationPathDuration( TransferStationMotionPath path)` | 2065-2074 | `private` / instance | `float` | [代码事实] 实现 `Arm1StationPathDuration` 对应的局部计算、状态转换或辅助操作。 |
| `private float Arm1LocalMotionDuration( TransferStationMotionPath path)` | 2076-2080 | `private` / instance | `float` | [代码事实] 实现 `Arm1LocalMotionDuration` 对应的局部计算、状态转换或辅助操作。 |
| `private float Arm1ActionZeroTransferDuration( Arm1TransferMotion motion)` | 2082-2098 | `private` / instance | `float` | [代码事实] 实现 `Arm1ActionZeroTransferDuration` 对应的局部计算、状态转换或辅助操作。 |
| `private float LegacyArm1ActionZeroTransferDuration( TransferStationMotionPath source, TransferStationMotionPath target)` | 2100-2116 | `private` / instance | `float` | [代码事实] 实现 `LegacyArm1ActionZeroTransferDuration` 对应的局部计算、状态转换或辅助操作。 |
| `private Vector2 Arm1MoverGlobalForPath(TransferStationMotionPath path)` | 2118-2121 | `private` / instance | `Vector2` | [代码事实] 实现 `Arm1MoverGlobalForPath` 对应的局部计算、状态转换或辅助操作。 |
| `private static PlanarJointPose LerpJointPose( PlanarJointPose from, PlanarJointPose to, float t)` | 2123-2132 | `private` / static | `PlanarJointPose` | [代码事实] 实现 `LerpJointPose` 对应的局部计算、状态转换或辅助操作。 |
| `private static bool IsFinite(PlanarJointPose pose)` | 2134-2139 | `private` / static | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| `private static bool IsFinite(Vector2 value)` | 2141-2145 | `private` / static | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| `private void TickArm2PolarMotion( TransferPolarMotionSegment segment, float from, float to, float configuredDuration, bool carrying, TransferExecutionPhase next)` | 2147-2175 | `private` / instance | `void` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| `private void EnterPhase(TransferExecutionPhase phase)` | 2177-2192 | `private` / instance | `void` | [代码事实] 切换执行阶段并处理阶段入口副作用。 |
| `private void CompleteTransfer()` | 2194-2219 | `private` / instance | `void` | [代码事实] 提交本次搬运结果并推进路线游标。 |
| `private void ResetProgressForNextCycle()` | 2221-2239 | `private` / instance | `void` | [代码事实] 恢复该对象管理的状态与缓存到确定初值。 |
| `private void InitializeProgressStates()` | 2241-2249 | `private` / instance | `void` | [代码事实] 实现 `InitializeProgressStates` 对应的局部计算、状态转换或辅助操作。 |
| `private TransferPathEdge FindEdge( TransferStationId from, TransferStationId to, TransferArmId arm, out bool reverse)` | 2251-2265 | `private` / instance | `TransferPathEdge` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| `private RobotRig RigFor(TransferArmId arm)` | 2267-2272 | `private` / instance | `RobotRig` | [代码事实] 实现 `RigFor` 对应的局部计算、状态转换或辅助操作。 |
| `private bool TryGetBaseGlobalForSample( RobotRig rig, TransferStationNode source, TransferStationNode target, float normalizedT, out Vector2 baseGlobal, out string error)` | 2274-2302 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private bool ApplyActiveEdgePose(float normalizedT)` | 2304-2342 | `private` / instance | `bool` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private bool ApplyArm2PolarPose( TransferPolarMotionPath motion, TransferPolarMotionSegment segment, float normalizedProgress, string context)` | 2344-2514 | `private` / instance | `bool` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private bool TryValidateArm2WristTopology( TransferPolarMotionPath motion, TransferPolarMotionSample sample, string context, out TransferWristTopologyMetrics metrics, out string error)` | 2516-2549 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool IsArm2ActionZeroSample( TransferPolarMotionPath motion, TransferPolarMotionSample sample)` | 2551-2558 | `private` / instance | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| `private bool ValidateArm2ActionZeroPose( TransferPolarMotionPath motion, TransferPolarMotionSample sample, float joint3, out string error)` | 2560-2593 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool StopForArm2MotionError(string context, string detail)` | 2595-2610 | `private` / instance | `bool` | [代码事实] 实现 `StopForArm2MotionError` 对应的局部计算、状态转换或辅助操作。 |
| `private bool ApplyEdgePose( RobotRig rig, TransferPathEdge edge, bool reverse, TransferStationNode source, TransferStationNode target, float normalizedT, Vector2? arm1MoverOverride = null)` | 2612-2695 | `private` / instance | `bool` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private bool TryGetArm1MoverAtStationDock( TransferStationNode station, out Vector2 moverGlobal, out string error)` | 2697-2727 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private bool TryBuildArm1ParkPose( Vector2 moverGlobal, Marker2D tcpMarker, Marker2D directionMarker, int preferredBendSign, out Arm1ParkPose park, out string error)` | 2729-2758 | `private` / instance | `bool` | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| `private bool TryBuildArm1Pose( Vector2 moverGlobal, Vector2 tcpGlobal, Vector2 toolDirection, int preferredBendSign, out Arm1ParkPose park, out string error)` | 2760-2816 | `private` / instance | `bool` | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| `private bool TryGetArm1ParkPoseForStation( TransferStationNode station, out Arm1ParkPose park, out string error)` | 2818-2860 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private bool TryBuildArm1StationPath( TransferStationNode station, out TransferStationMotionPath path, out string error)` | 2862-2994 | `private` / instance | `bool` | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| `private bool TryBuildArm1CanonicalActionZeroPose( TransferStationNode station, Vector2 baseGlobal, out PlanarJointPose pose, out string error)` | 2996-3074 | `private` / instance | `bool` | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| `private bool TryGetArm1MoverForSample( TransferStationNode source, TransferStationNode target, float normalizedT, out Vector2 moverGlobal, out string error)` | 3076-3119 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private bool ValidateArm1BaseCalibrationUnchanged(out string error)` | 3121-3144 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool TryWriteArm1BasePosition(Vector2 requestedMoverGlobal, string context)` | 3146-3161 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private bool StopForArm1BaseError(string context, string detail)` | 3163-3175 | `private` / instance | `bool` | [代码事实] 实现 `StopForArm1BaseError` 对应的局部计算、状态转换或辅助操作。 |
| `private bool TrySolvePose( RobotRig rig, Vector2 baseGlobal, Vector2 targetGlobal, Vector2 toolDirection, bool allowProjection, out float theta1, out float theta2, out float theta3, out float residual, int preferredBendSign = 0)` | 3177-3260 | `private` / instance | `bool` | [代码事实] 尝试求解运动学或约束方程，并以布尔值与错误文本报告结果。 |
| `private Vector2 ComputeEndEffectorPosition( RobotRig rig, float j2, float j3, float j4, Vector2 baseGlobal)` | 3262-3273 | `private` / instance | `Vector2` | [代码事实] 实现 `ComputeEndEffectorPosition` 对应的局部计算、状态转换或辅助操作。 |
| `private Vector2 ToolLocalOffset(RobotRig rig)` | 3275-3278 | `private` / instance | `Vector2` | [代码事实] 在坐标、角度或表示形式之间转换。 |
| `private static Vector2 ToolDirectionForSample( Vector2 baseGlobal, Vector2 tcpGlobal, Vector2 fallback)` | 3280-3289 | `private` / static | `Vector2` | [代码事实] 在坐标、角度或表示形式之间转换。 |
| `private Vector2 PickupGlobalPosition(RobotRig rig)` | 3291-3295 | `private` / instance | `Vector2` | [代码事实] 实现 `PickupGlobalPosition` 对应的局部计算、状态转换或辅助操作。 |
| `private static void ApplyJoints(RobotRig rig, float j2, float j3, float j4)` | 3297-3305 | `private` / static | `void` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private static void RestoreRigAngles(RobotRig rig, float j2, float j3, float j4)` | 3307-3312 | `private` / static | `void` | [代码事实] 实现 `RestoreRigAngles` 对应的局部计算、状态转换或辅助操作。 |
| `private static void NormalizeEquivalentJointTurns(RobotRig rig)` | 3314-3321 | `private` / static | `void` | [代码事实] 实现 `NormalizeEquivalentJointTurns` 对应的局部计算、状态转换或辅助操作。 |
| `private void RefreshWafer()` | 3323-3342 | `private` / instance | `void` | [代码事实] 实现 `RefreshWafer` 对应的局部计算、状态转换或辅助操作。 |
| `private float ArrivalProgress()` | 3344-3383 | `private` / instance | `float` | [代码事实] 实现 `ArrivalProgress` 对应的局部计算、状态转换或辅助操作。 |
| `private void EmitProgress()` | 3385-3412 | `private` / instance | `void` | [代码事实] 实现 `EmitProgress` 对应的局部计算、状态转换或辅助操作。 |
| `private TransferWristSideSnapshot BuildWristSideSnapshot( RobotRig rig, TransferActionZeroSolution actionZero)` | 3414-3465 | `private` / instance | `TransferWristSideSnapshot` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| `private void ReportError(string message)` | 3467-3471 | `private` / instance | `void` | [代码事实] 实现 `ReportError` 对应的局部计算、状态转换或辅助操作。 |
| `private float ScaledDuration(float configuredDuration)` | 3473-3478 | `private` / instance | `float` | [代码事实] 实现 `ScaledDuration` 对应的局部计算、状态转换或辅助操作。 |
| `private static float Ease(float t)` | 3480-3484 | `private` / static | `float` | [代码事实] 实现 `Ease` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 AngleToVector(float angle)` | 3486-3489 | `private` / static | `Vector2` | [代码事实] 实现 `AngleToVector` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 Rotate(Vector2 vector, float angle)` | 3491-3498 | `private` / static | `Vector2` | [代码事实] 实现 `Rotate` 对应的局部计算、状态转换或辅助操作。 |
| `private static float WrapAngle(float angle)` | 3500-3507 | `private` / static | `float` | [代码事实] 实现 `WrapAngle` 对应的局部计算、状态转换或辅助操作。 |
| `private static float AngleDelta(float from, float to)` | 3509-3512 | `private` / static | `float` | [代码事实] 实现 `AngleDelta` 对应的局部计算、状态转换或辅助操作。 |
| `private static float UnwrapNear(float reference, float angle)` | 3514-3517 | `private` / static | `float` | [代码事实] 实现 `UnwrapNear` 对应的局部计算、状态转换或辅助操作。 |
| `private void PrintArm1ActionZeroPlan( TransferArm1ActionZeroPlan plan)` | 3519-3546 | `private` / instance | `void` | [代码事实] 实现 `PrintArm1ActionZeroPlan` 对应的局部计算、状态转换或辅助操作。 |
| `private static float Cross(Vector2 a, Vector2 b)` | 3548-3551 | `private` / static | `float` | [代码事实] 实现 `Cross` 对应的局部计算、状态转换或辅助操作。 |
| `private static string FormatJoints(PlanarJointPose pose)` | 3553-3559 | `private` / static | `string` | [代码事实] 实现 `FormatJoints` 对应的局部计算、状态转换或辅助操作。 |
| `private static string FormatVector(Vector2 value)` | 3561-3564 | `private` / static | `string` | [代码事实] 实现 `FormatVector` 对应的局部计算、状态转换或辅助操作。 |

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
| 64-64 | `[ExportGroup("Shared action zero")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 65-65 | `[Export] public TransferActionZeroProfile ActionZeroProfile { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 66-66 | `[Export] public bool Arm2UseCompatibilityTargetBendOverride { get; set; } = true;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 67-67 | `[Export(PropertyHint.Range, "1,179,0.1")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 68-68 | `public float Arm2CompatibilityTargetBendDegrees { get; set; } = 170f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 69-69 | `[Export] public bool Arm2UseCompatibilityWristSideOverride { get; set; } = true;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 70-70 | `[Export]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 71-72 | `public TransferActionZeroWristSide Arm2CompatibilityWristSide { get; set; } = / TransferActionZeroWristSide.Front;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 73-73 | `[Export(PropertyHint.Range, "0.01,2,0.01")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 74-75 | `public float ActionZeroBendToleranceDegrees { get; set; } = 0.1f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 76-76 | `[ExportGroup("Scene data")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 77-77 | `[Export] public Node StationsRoot { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 78-78 | `[Export] public Node PathsRoot { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 79-79 | `[Export] public Polygon2D Arm2AllowedMotionArea { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 80-81 | `[Export] public Sprite2D Wafer { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 82-82 | `[ExportGroup("Routes")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 83-83 | `[Export] public Godot.Collections.Array<TransferRouteDefinition> Routes { get; set; } = new();` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 84-84 | `[Export] public int DefaultRouteIndex { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 85-86 | `[Export] public bool ContinuousEnabled { get; set; } = true;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 87-87 | `[ExportGroup("Rig pickup binding")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 88-89 | `[Export] public Vector2 PickupLocalOffset { get; set; } = new(41f, 0f);` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 90-90 | `[ExportGroup("Path sampling")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 91-91 | `[Export(PropertyHint.Range, "0.05,0.45,0.01")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 92-92 | `public float CurveApproachFraction { get; set; } = 0.20f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 93-93 | `[Export] public float TangentSampleDistance { get; set; } = 4f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 94-94 | `[Export] public float PathEndpointTolerance { get; set; } = 2f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 95-95 | `[Export] public float PathResidualTolerance { get; set; } = 2f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 96-96 | `[Export] public int PathValidationSamples { get; set; } = 48;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 97-97 | `[Export] public float Arm2RadialTangentToleranceDegrees { get; set; } = 70f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 98-99 | `[Export] public float ValidationJointStepLimitDegrees { get; set; } = 170f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 100-100 | `[ExportGroup("Motion timing")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 101-101 | `[Export] public float MotionSpeedDegPerSecond { get; set; } = 90f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 102-102 | `[Export] public float ReferenceMotionSpeedDegPerSecond { get; set; } = 90f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 103-103 | `[Export] public float ExtendToPickDuration { get; set; } = 0.65f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 104-104 | `[Export] public float PickDwellDuration { get; set; } = 0.28f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 105-105 | `[Export] public float RetractFromPickDuration { get; set; } = 0.55f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 106-106 | `[Export] public float HomeTransferDuration { get; set; } = 1.60f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 107-107 | `[Export] public float ExtendToPlaceDuration { get; set; } = 0.55f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 108-108 | `[Export] public float PlaceDwellDuration { get; set; } = 0.28f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 109-109 | `[Export] public float RetractFromPlaceDuration { get; set; } = 0.55f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 110-111 | `[Export] public float AutoLoopDelay { get; set; } = 0.25f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 112-112 | `[ExportGroup("Diagnostics")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 113-113 | `[Export] public bool DebugActionZeroTransfer { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 114-114 | `[Export] public bool DebugBendMetrics { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 115-116 | `[Export] public bool DebugStationParameters { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 117-118 | `public event Action<TransferProgressSnapshot> ProgressChanged;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 119-119 | `public int SelectedRouteIndex { get; private set; } = -1;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 120-120 | `public float Link1Length => ActionZeroProfile?.Link1Length ?? float.NaN;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 121-121 | `public float Link2Length => ActionZeroProfile?.Link2Length ?? float.NaN;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 122-122 | `public float ReachEpsilon => ActionZeroProfile?.ReachEpsilon ?? float.NaN;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 123-123 | `public int Arm1ActionZeroBendSign => _arm1ActionZeroSolution.BendSign;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 124-125 | `public float Arm1ActionZeroTargetBendDegrees => / Mathf.RadToDeg(_arm1ActionZeroSolution.TargetBendRadians);` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 126-127 | `public TransferActionZeroWristSide Arm1ActionZeroExpectedWristSide => / _arm1ActionZeroSolution.WristSide;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 128-129 | `public int Arm1ActionZeroWristSideSign => / _arm1ActionZeroSolution.WristSideSign;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 130-131 | `public float Arm1ActionZeroSignedWristDistance => / _arm1ActionZeroSolution.SignedWristDistance;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 132-132 | `public int Arm2ActionZeroBendSign => _arm2ActionZeroSolution.BendSign;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 133-134 | `public float Arm2ActionZeroTargetBendDegrees => / Mathf.RadToDeg(_arm2ActionZeroSolution.TargetBendRadians);` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 135-136 | `public TransferActionZeroWristSide Arm2ActionZeroExpectedWristSide => / _arm2ActionZeroSolution.WristSide;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 137-138 | `public int Arm2ActionZeroWristSideSign => / _arm2ActionZeroSolution.WristSideSign;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 139-141 | `public float Arm2ActionZeroSignedWristDistance => / _arm2ActionZeroSolution.SignedWristDistance;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 142-143 | `private sealed class RobotRig` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 144-144 | `public readonly TransferArmId Id;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 145-145 | `public readonly Node2D BaseMover;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 146-146 | `public readonly Node2D BaseOrigin;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 147-147 | `public readonly Node2D Joint2;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 148-148 | `public readonly Node2D Joint3;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 149-149 | `public readonly Node2D Joint4;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 150-150 | `public readonly Node2D EndEffector;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 151-151 | `public readonly Vector2 NominalMoverGlobal;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 152-152 | `public readonly Vector2 BaseOffsetFromMover;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 153-153 | `public float J2;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 154-154 | `public float J3;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 155-156 | `public float J4;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 180-181 | `private readonly struct Arm1ParkPose` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 182-182 | `public readonly Vector2 MoverGlobal;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 183-183 | `public readonly Vector2 TcpGlobal;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 184-184 | `public readonly float ToolAngle;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 185-186 | `public readonly PlanarJointPose Joints;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 200-201 | `private sealed class Arm1TransferMotion` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 202-202 | `public TransferStationMotionPath SourcePath;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 203-203 | `public TransferStationMotionPath TargetPath;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 204-204 | `public TransferArm1ActionZeroPlan ActionZeroPlan;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 205-207 | `public bool HasConstrainedActionZeroPlan;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 208-208 | `private readonly Dictionary<TransferStationId, TransferStationNode> _stations = new();` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 209-209 | `private readonly List<TransferPathEdge> _pathEdges = new();` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 210-211 | `private readonly List<StationProgressState> _progressStates = new();` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 212-212 | `private RobotRig _arm1;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 213-213 | `private RobotRig _arm2;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 214-214 | `private TransferBaseAxis _arm1BaseAxis;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 215-215 | `private Arm1ParkPose _arm1ParkA;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 216-216 | `private Arm1ParkPose _arm1ParkB;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 217-217 | `private Arm1ParkPose _arm1CanonicalActionZero;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 218-218 | `private TransferActionZeroSolution _arm1ActionZeroSolution;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 219-219 | `private TransferActionZeroSolution _arm2ActionZeroSolution;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 220-220 | `private TransferActionZeroProfileFingerprint _actionZeroProfileFingerprint;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 221-221 | `private TransferActionZeroCompatibilityOverride _arm2ActionZeroCompatibility;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 222-222 | `private Arm1TransferMotion _arm1TransferMotion;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 223-223 | `private TransferArm2ActionZeroCalibration _arm2ActionZeroCalibration;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 224-224 | `private TransferPolarMotionPath _arm2TransferMotion;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 225-225 | `private bool _arm2CommandReady;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 226-226 | `private Vector2 _arm2LastCommandedTcp;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 227-227 | `private RobotRig _activeRig;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 228-228 | `private TransferRouteDefinition _route;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 229-229 | `private TransferPathEdge _activeEdge;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 230-230 | `private TransferStationNode _sourceStation;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 231-231 | `private TransferStationNode _targetStation;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 232-232 | `private TransferArmId _waferCarrier = TransferArmId.None;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 233-233 | `private TransferStationId _waferStation = TransferStationId.F01;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 234-234 | `private TransferExecutionPhase _phase = TransferExecutionPhase.Idle;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 235-235 | `private TransferPathPhase _pathPhase = TransferPathPhase.None;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 236-236 | `private bool _activeEdgeReverse;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 237-237 | `private bool _initialized;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 238-238 | `private bool _configurationValid;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 239-239 | `private bool _routeAligned;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 240-240 | `private bool _running;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 241-241 | `private bool _paused;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 242-242 | `private bool _cycleComplete;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 243-243 | `private int _sourceStepIndex;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 244-244 | `private float _phaseTime;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 245-245 | `private float _idleDelay;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 246-246 | `private float _arm1GlobalDefaultIdleTime;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 247-247 | `private bool _arm1AtGlobalDefault;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 248-248 | `private PlanarJointPose _arm1GlobalReturnStartJoints;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 249-249 | `private Vector2 _arm1GlobalReturnStartMover;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 250-251 | `private string _diagnostic = string.Empty;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public RobotRig( TransferArmId id, Node2D baseMover, Node2D baseOrigin, Node2D joint2, Node2D joint3, Node2D joint4, Node2D endEffector)`

| 项目 | 内容 |
|---|---|
| 方法名 | `RobotRig` |
| 行号 | `TransferMaskDemoController.cs:L157-L177` |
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
| 157-168 | `public RobotRig( / TransferArmId id, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 169-177 | `Joint2 = joint2; / Joint3 = joint3; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `public Arm1ParkPose( Vector2 moverGlobal, Vector2 tcpGlobal, float toolAngle, PlanarJointPose joints)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Arm1ParkPose` |
| 行号 | `TransferMaskDemoController.cs:L187-L197` |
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
| 187-197 | `public Arm1ParkPose( / Vector2 moverGlobal, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `public override void _Ready()`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Ready` |
| 行号 | `TransferMaskDemoController.cs:L252-L295` |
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
| 252-263 | `public override void _Ready() / _arm1 = new RobotRig( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 264-269 | `null, / Arm2BaseOrigin, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 271-277 | `if (!ValidateRequiredNodes()) / ReportError("TransferMaskDemoController: required scene node bindings are missing."); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 279-290 | `CacheRigAngles(_arm1); / CacheRigAngles(_arm2); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 291-295 | `_initialized = true; / SelectedRouteIndex = Mathf.Clamp(DefaultRouteIndex, 0, Routes.Count - 1); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `public override void _Process(double delta)`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Process` |
| 行号 | `TransferMaskDemoController.cs:L297-L366` |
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
| 297-300 | `public override void _Process(double delta) / if (!_initialized) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 302-306 | `if (_paused) / EmitProgress(); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 308-316 | `if (_phase != TransferExecutionPhase.Idle && / !ValidateActionZeroProfileUnchanged( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 318-329 | `float dt = (float)delta; / if (_phase == TransferExecutionPhase.Idle) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 330-332 | `BeginArm1GlobalDefaultReturn();` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 334-336 | `EmitProgress(); / return;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 338-342 | `if (!_running \|\| !ContinuousEnabled \|\| !_routeAligned) / EmitProgress(); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 344-350 | `_idleDelay -= dt; / if (_idleDelay <= 0f) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 352-354 | `EmitProgress(); / return;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 356-360 | `if (!_running) / EmitProgress(); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 362-366 | `_phaseTime += dt; / TickTransferPhase(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public bool SelectRoute(int routeIndex)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SelectRoute` |
| 行号 | `TransferMaskDemoController.cs:L368-L409` |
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
| 368-375 | `public bool SelectRoute(int routeIndex) / if (!_initialized \|\| _phase != TransferExecutionPhase.Idle) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 377-382 | `if (routeIndex < 0 \|\| routeIndex >= Routes.Count) / ReportError($"Route index {routeIndex} is outside the configured route collection."); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 384-391 | `SelectedRouteIndex = routeIndex; / _route = Routes[routeIndex]; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 393-404 | `_routeAligned = _waferCarrier == TransferArmId.None && / _waferStation == _route.Steps[0].Station; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 405-409 | `EmitProgress(); / return _routeAligned;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public void RunNext()`

| 项目 | 内容 |
|---|---|
| 方法名 | `RunNext` |
| 行号 | `TransferMaskDemoController.cs:L411-L432` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `RunNext` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_paused, _running, _idleDelay` |
| 调用的方法 | [代码事实] `ReportError, EmitProgress, ResetProgressForNextCycle, StartNextTransfer` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.BeginTrace@L132, TransferMaskArmMotionTrace.DriveFullCycle@L186, TransferMaskVisualCapture._Process@L58, TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickFullCycle@L223, TransferMaskHeadlessSmoke.StartRoute@L363` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 411-414 | `public void RunNext() / if (!_initialized \|\| !_configurationValid \|\| _phase != TransferExecutionPhase.Idle) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 416-422 | `if (!_routeAligned) / ReportError( / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 424-432 | `if (_cycleComplete) / ResetProgressForNextCycle(); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `public void TogglePause()`

| 项目 | 内容 |
|---|---|
| 方法名 | `TogglePause` |
| 行号 | `TransferMaskDemoController.cs:L434-L443` |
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
| 434-437 | `public void TogglePause() / if (!_initialized \|\| _phase == TransferExecutionPhase.Idle) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 439-443 | `if (_paused) / Resume(); / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `public void Pause()`

| 项目 | 内容 |
|---|---|
| 方法名 | `Pause` |
| 行号 | `TransferMaskDemoController.cs:L445-L452` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `Pause` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_paused` |
| 调用的方法 | [代码事实] `EmitProgress` |
| 被谁调用 | [代码事实] `TransferMaskVisualCapture._Process@L58, TransferMaskDemoController.TogglePause@L434, TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 445-448 | `public void Pause() / if (!_initialized \|\| _phase == TransferExecutionPhase.Idle \|\| _paused) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 450-452 | `_paused = true; / EmitProgress();` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public void Resume()`

| 项目 | 内容 |
|---|---|
| 方法名 | `Resume` |
| 行号 | `TransferMaskDemoController.cs:L454-L461` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `Resume` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_paused` |
| 调用的方法 | [代码事实] `EmitProgress` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TogglePause@L434, TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 454-457 | `public void Resume() / if (!_initialized \|\| _phase == TransferExecutionPhase.Idle \|\| !_paused) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 459-461 | `_paused = false; / EmitProgress();` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public void SetContinuousEnabled(bool enabled)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SetContinuousEnabled` |
| 行号 | `TransferMaskDemoController.cs:L463-L475` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `bool enabled` |
| 主要作用 | [代码事实] 更新配置或运行状态，并同步必要的派生显示/缓存。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `ContinuousEnabled, _running, _idleDelay` |
| 调用的方法 | [代码事实] `EmitProgress` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.BeginTrace@L132, TransferMaskVisualCapture._Ready@L25, TransferMaskVisualCapture._Process@L58, TransferMaskHeadlessSmoke._Ready@L56, TransferMaskHeadlessSmoke.TickFullCycle@L223, TransferMaskHeadlessSmoke.TickContinuousRestart@L253` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 463-472 | `public void SetContinuousEnabled(bool enabled) / ContinuousEnabled = enabled; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 474-475 | `EmitProgress();` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public void ResetDemo()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ResetDemo` |
| 行号 | `TransferMaskDemoController.cs:L477-L528` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 清空运行态并把工位、晶圆和机械臂恢复到路线初始状态。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_phase, _pathPhase, _phaseTime, _idleDelay, _arm1GlobalDefaultIdleTime, _arm1AtGlobalDefault, _sourceStepIndex, _activeRig, _activeEdge, _sourceStation, _targetStation, _arm1TransferMotion, _arm2TransferMotion, _arm2CommandReady, _waferCarrier, _waferStation, _routeAligned, _cycleComplete, _paused, _running, _diagnostic, _progressStates[0]` |
| 调用的方法 | [代码事实] `_route.PhaseForTargetStep, InitializeProgressStates, TryGetArm1MoverAtStationDock, StopForArm1BaseError, EmitProgress, TryWriteArm1BasePosition, ApplyWaitingPose, RefreshWafer` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.BeginTrace@L132, TransferMaskVisualCapture._Ready@L25, TransferMaskDemoController._Ready@L252, TransferMaskHeadlessSmoke.TickShuttleReturnReset@L199, TransferMaskHeadlessSmoke.StartRoute@L363` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 约束 Arm1 的 P 关节只在 DockA-DockB 标定轴上移动。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 477-480 | `public void ResetDemo() / if (!_initialized \|\| _route == null) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 482-493 | `_phase = TransferExecutionPhase.Idle; / _pathPhase = _route.PhaseForTargetStep(1); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 494-505 | `_arm2TransferMotion = null; / _arm2CommandReady = false; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 506-514 | `TransferStationNode resetStation = _stations[_waferStation]; / if (!TryGetArm1MoverAtStationDock(resetStation, out Vector2 resetMoverGlobal, out stri…` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 516-522 | `if (!TryWriteArm1BasePosition( / resetMoverGlobal, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 524-528 | `ApplyWaitingPose(_arm1); / ApplyWaitingPose(_arm2); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private bool ValidateRequiredNodes()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateRequiredNodes` |
| 行号 | `TransferMaskDemoController.cs:L530-L551` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | 无 |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `ValidateRig` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Ready@L252` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 530-541 | `private bool ValidateRequiredNodes() / return ValidateRig(_arm1) && / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 542-551 | `Arm1ActionZeroTcpReference != null && / Arm1ActionZeroDirectionReference != null && / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static bool ValidateRig(RobotRig rig)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateRig` |
| 行号 | `TransferMaskDemoController.cs:L553-L560` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `RobotRig rig` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateRequiredNodes@L530` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 553-560 | `private static bool ValidateRig(RobotRig rig) / return rig?.BaseOrigin != null && / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidateRigGeometryAgainstProfile( RobotRig rig, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateRigGeometryAgainstProfile` |
| 行号 | `TransferMaskDemoController.cs:L562-L582` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `RobotRig rig`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `error` |
| 调用的方法 | [代码事实] `PlanarArmKinematics.ValidateSceneGeometry, validation.ToString` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateConfiguration@L647` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 562-573 | `private bool ValidateRigGeometryAgainstProfile( / RobotRig rig, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 574-578 | `if (!validation.IsValid) / error = validation.ToString(); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 580-582 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidateActionZeroProfileUnchanged(out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateActionZeroProfileUnchanged` |
| 行号 | `TransferMaskDemoController.cs:L584-L614` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `error` |
| 调用的方法 | [代码事实] `_actionZeroProfileFingerprint.Matches, Mathf.Abs` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Process@L297, TransferMaskDemoController.StartNextTransfer@L1382` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 584-593 | `private bool ValidateActionZeroProfileUnchanged(out string error) / if (!_actionZeroProfileFingerprint.Matches(ActionZeroProfile)) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 595-606 | `if (_arm2ActionZeroCompatibility.UseTargetBendOverride != / Arm2UseCompatibilityTargetBendOverride \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 607-610 | `"after scene configuration. Reset the scene before applying a " + / "different TargetBend or WristSide."; / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 612-614 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static void CacheRigAngles(RobotRig rig)`

| 项目 | 内容 |
|---|---|
| 方法名 | `CacheRigAngles` |
| 行号 | `TransferMaskDemoController.cs:L616-L621` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `RobotRig rig` |
| 主要作用 | [代码事实] 实现 `CacheRigAngles` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `rig.J2, rig.J3, rig.J4` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Ready@L252` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 616-621 | `private static void CacheRigAngles(RobotRig rig) / rig.J2 = rig.Joint2.Rotation; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void DiscoverSceneData()`

| 项目 | 内容 |
|---|---|
| 方法名 | `DiscoverSceneData` |
| 行号 | `TransferMaskDemoController.cs:L623-L645` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `DiscoverSceneData` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `_stations.Clear, StationsRoot.GetChildren, _stations.ContainsKey, ReportError, _stations.Add, _pathEdges.Clear, PathsRoot.GetChildren, _pathEdges.Add` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Ready@L252` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 623-629 | `private void DiscoverSceneData() / _stations.Clear(); / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 631-637 | `if (_stations.ContainsKey(station.StationId)) / ReportError($"Duplicate station node for {station.StationId}."); / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 639-645 | `_pathEdges.Clear(); / foreach (Node child in PathsRoot.GetChildren()) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private bool ValidateConfiguration(out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateConfiguration` |
| 行号 | `TransferMaskDemoController.cs:L647-L934` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `error, _arm2ActionZeroCompatibility, _actionZeroProfileFingerprint, targetIndex` |
| 调用的方法 | [代码事实] `ActionZeroProfile.TryResolve, ActionZeroProfile.CaptureFingerprint, GD.Print, ValidateRigGeometryAgainstProfile, TransferBaseAxis.TryCreate, TryBuildArm1ParkPose, PlanarArmKinematics.Rotate, Arm1ActionZeroTcpReference.GlobalPosition.DistanceTo, markerDirection.LengthSquared, Mathf.Abs, Mathf.AngleDifference, markerDirection.Angle, canonicalDirection.Angle, Mathf.DegToRad, Mathf.Max, FormatVector, TryBuildArm1Pose, TransferActionZeroConstraint.TryValidate, _arm2.BaseOrigin.ToGlobal, Arm2ActionZeroTcp.GlobalPosition.DistanceTo, TransferArm2ActionZeroCalibration.TryCreate, Mathf.RadToDeg, PlanarArmKinematics.WrapAngle, Enum.GetValues<TransferStationId>, _stations.ContainsKey, station.Supports, _arm1BaseAxis.TryResolveDock, TryBuildArm1StationPath, route.TryValidate, ValidateRouteLeg` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Ready@L252` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 647-658 | `private bool ValidateConfiguration(out string error) / if (!ActionZeroProfile.TryResolve( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 660-671 | `_arm2ActionZeroCompatibility = new( / Arm2UseCompatibilityTargetBendOverride, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 672-674 | `arm2ProfileError; / return false;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 676-687 | `_actionZeroProfileFingerprint = / ActionZeroProfile.CaptureFingerprint(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 688-699 | `$"signedWristDistance=" + / $"{Arm2ActionZeroSignedWristDistance:+0.000;-0.000;0.000}px."); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 700-704 | `"[ActionZeroProfileMismatch] Scene rig geometry does not match " + / $"the shared profile. Arm1={arm1GeometryError}; " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 706-715 | `if (!TransferBaseAxis.TryCreate( / Arm1DockA.GlobalPosition, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 717-728 | `if (!TryBuildArm1ParkPose( / _arm1BaseAxis.DockA, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 729-740 | `if (!TryBuildArm1ParkPose( / _arm1BaseAxis.DockB, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 741-752 | `Vector2 arm1CanonicalBase = / _arm1BaseAxis.DockA + _arm1.BaseOffsetFromMover; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 753-764 | `Vector2 markerDirection = / Arm1ActionZeroDirectionReference.GlobalPosition - / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 765-771 | `error = / "[ActionZeroProfileMismatch] Arm1 canonical reference Marker " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 773-784 | `if (!TryBuildArm1Pose( / _arm1BaseAxis.DockA, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 785-796 | `PlanarArmGeometry arm1Geometry = / _arm1ActionZeroSolution.Geometry; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 797-808 | `Mathf.DegToRad(ActionZeroBendToleranceDegrees), / _arm1ActionZeroSolution.WristSide, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 810-821 | `PlanarArmGeometry arm2Geometry = / _arm2ActionZeroSolution.Geometry; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 822-824 | `$"marker={FormatVector(Arm2ActionZeroTcp.GlobalPosition)}."; / return false;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 826-837 | `if (!TransferArm2ActionZeroCalibration.TryCreate( / _arm2.BaseOrigin.GlobalPosition, / …` | [代码事实] 检查条件并选择失败或分支路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 838-843 | `error = / $"TransferMaskDemo Arm2 action-zero calibration is invalid: " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 845-856 | `if (DebugBendMetrics) / GD.Print( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 857-860 | `$"{Mathf.RadToDeg(_arm2ActionZeroCalibration.BendMagnitudeRadians):F2}deg, " + / $"Arm2 signed wrist=" + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 862-869 | `foreach (TransferStationId stationId in Enum.GetValues<TransferStationId>()) / if (!_stations.ContainsKey(stationId)) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 871-874 | `foreach (TransferStationNode station in _stations.Values) / if (!station.Supports(TransferArmId.Arm1)) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 876-881 | `if (station.Arm1BaseAnchor == null) / error = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 883-889 | `if (station.Arm1HomeTcp == null \|\| station.Arm1InlineStart == null) / error = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 891-900 | `if (!_arm1BaseAxis.TryResolveDock( / station.Arm1BaseAnchor.GlobalPosition, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 902-913 | `if (!TryBuildArm1StationPath( / station, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 914-920 | `foreach (TransferRouteDefinition route in Routes) / if (route == null) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 922-930 | `if (!route.TryValidate(out error)) / return false; / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 932-934 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidateRouteLeg( TransferRouteDefinition route, int targetIndex, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateRouteLeg` |
| 行号 | `TransferMaskDemoController.cs:L936-L1004` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferRouteDefinition route`<br>`int targetIndex`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `error` |
| 调用的方法 | [代码事实] `source.Supports, target.Supports, FindEdge, edge.SampleGlobal(0f, reverse).DistanceTo, edge.SampleGlobal, edge.SampleGlobal(1f, reverse).DistanceTo, TryCreateArm2PolarMotion, ValidateArm2PolarMotionSamples` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateConfiguration@L647` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 936-945 | `private bool ValidateRouteLeg( / TransferRouteDefinition route, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 947-953 | `if (!source.Supports(arm) \|\| !target.Supports(arm)) / error = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 955-959 | `if (arm == TransferArmId.Arm1) / error = string.Empty; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 961-968 | `TransferPathEdge edge = FindEdge(source.StationId, target.StationId, arm, out bool reverse); / if (edge == null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 970-974 | `if (edge.Curve == null \|\| edge.BakedLength <= PathEndpointTolerance) / error = $"Path '{edge.Name}' has no usable Curve2D data."; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 976-983 | `if (edge.SampleGlobal(0f, reverse).DistanceTo(source.GlobalPosition) > PathEndpointTolerance \|\| / edge.SampleGlobal(1f, reverse).DistanceTo(target.Gl…` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 985-992 | `if (!TryCreateArm2PolarMotion( / source, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 994-1001 | `if (!ValidateArm2PolarMotionSamples( / polarMotion, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1003-1004 | `return true;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool TryCreateArm2PolarMotion( TransferStationNode source, TransferStationNode target, out TransferPolarMotionPath motion, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryCreateArm2PolarMotion` |
| 行号 | `TransferMaskDemoController.cs:L1006-L1033` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationNode source`<br>`TransferStationNode target`<br>`out TransferPolarMotionPath motion`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `motion, error` |
| 调用的方法 | [代码事实] `TransferPolarMotionPath.TryCreate` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateRouteLeg@L936, TransferMaskDemoController.ApplyWaitingPose@L1326, TransferMaskDemoController.StartNextTransfer@L1382` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1006-1017 | `private bool TryCreateArm2PolarMotion( / TransferStationNode source, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1019-1030 | `if (!TransferPolarMotionPath.TryCreate( / _arm2.BaseOrigin.GlobalPosition, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1032-1033 | `return true;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidateArm2PolarMotionSamples( TransferPolarMotionPath motion, TransferStationNode source, TransferStationNode target, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateArm2PolarMotionSamples` |
| 行号 | `TransferMaskDemoController.cs:L1035-L1213` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferPolarMotionPath motion`<br>`TransferStationNode source`<br>`TransferStationNode target`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `error, _arm2.J2, _arm2.J3, _arm2.J4, previousTcp, hasPrevious, i` |
| 调用的方法 | [代码事实] `Mathf.Max, Mathf.DegToRad, Mathf.Lerp, motion.TrySample, RestoreRigAngles, motion.TryValidateStep, TryValidateArm2WristTopology, Arm2AllowedMotionArea.ToLocal, Geometry2D.IsPointInPolygon, Mathf.IsZeroApprox, TrySolvePose, FormatVector, IsArm2ActionZeroSample, ValidateArm2ActionZeroPose, PlanarArmKinematics.PhysicalBendSign, Mathf.RadToDeg, Mathf.Abs, AngleDelta` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateRouteLeg@L936` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1035-1046 | `private bool ValidateArm2PolarMotionSamples( / TransferPolarMotionPath motion, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1047-1056 | `var passes = new[] / (TransferPolarMotionSegment.SourceRadial, 0f, 1f), / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1058-1069 | `foreach ((TransferPolarMotionSegment segment, float from, float to) in passes) / for (int i = 0; i <= samples; i++) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1070-1074 | `error = / $"Arm2 polar motion {source.StationId}->{target.StationId} " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1076-1087 | `if (hasPrevious && / !motion.TryValidateStep( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1088-1090 | `$"{i}/{samples}: {interlockError}"; / return false;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1092-1103 | `if (!TryValidateArm2WristTopology( / motion, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1105-1116 | `Vector2 localPoint = / Arm2AllowedMotionArea.ToLocal(sample.TcpGlobal); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1117-1128 | `float previousJ2 = _arm2.J2; / float previousJ3 = _arm2.J3; / …` | [代码事实] 检查条件并选择失败或分支路径；执行逆运动学/可达性求解；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1129-1140 | `sample.TcpGlobal, / sample.ToolDirection, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1141-1146 | `error = / $"Arm2 polar motion {source.StationId}->{target.StationId} " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1148-1159 | `if (IsArm2ActionZeroSample(motion, sample) && / !ValidateArm2ActionZeroPose( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1160-1171 | `return false; / if (residual > PathResidualTolerance) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1173-1184 | `if (PlanarArmKinematics.PhysicalBendSign(j3) != / Arm2ActionZeroBendSign) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1185-1187 | `$"{Mathf.RadToDeg(j4):F3})deg."; / return false;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 1189-1200 | `if (hasPrevious && / (Mathf.Abs(AngleDelta(previousJ2, j2)) > jointStepLimit \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1202-1208 | `_arm2.J2 = j2; / _arm2.J3 = j3; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1210-1213 | `RestoreRigAngles(_arm2, savedJ2, savedJ3, savedJ4); / error = string.Empty; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidatePathSamples( TransferPathEdge edge, bool reverse, TransferStationNode source, TransferStationNode target, TransferArmId arm, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidatePathSamples` |
| 行号 | `TransferMaskDemoController.cs:L1215-L1308` |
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
| 1215-1226 | `private bool ValidatePathSamples( / TransferPathEdge edge, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1227-1238 | `int samples = Mathf.Max(PathValidationSamples, 2); / float jointStepLimit = Mathf.DegToRad(Mathf.Max(ValidationJointStepLimitDegrees, 1f)); / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1239-1250 | `out string baseError)) / RestoreRigAngles(rig, savedJ2, savedJ3, savedJ4); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1251-1262 | `if (arm == TransferArmId.Arm2) / Vector2 localPoint = Arm2AllowedMotionArea.ToLocal(tcp); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1263-1269 | `if (!TrySolvePose(rig, baseGlobal, tcp, toolDirection, false, out float j2, out float j3, out float j4, out float residual)) / RestoreRigAngles(rig, …` | [代码事实] 检查条件并选择失败或分支路径；执行逆运动学/可达性求解；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1271-1278 | `if (residual > PathResidualTolerance) / RestoreRigAngles(rig, savedJ2, savedJ3, savedJ4); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1280-1288 | `if (i > 0 && / (Mathf.Abs(AngleDelta(rig.J2, j2)) > jointStepLimit \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1290-1293 | `rig.J2 = j2; / rig.J3 = j3; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1295-1303 | `if (arm == TransferArmId.Arm2 && / !ValidateArm2RadialTangents(edge, reverse, source, target, rig.BaseOrigin.GlobalPosition)) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1305-1308 | `RestoreRigAngles(rig, savedJ2, savedJ3, savedJ4); / error = string.Empty; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidateArm2RadialTangents( TransferPathEdge edge, bool reverse, TransferStationNode source, TransferStationNode target, Vector2 baseGlobal)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateArm2RadialTangents` |
| 行号 | `TransferMaskDemoController.cs:L1310-L1324` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferPathEdge edge`<br>`bool reverse`<br>`TransferStationNode source`<br>`TransferStationNode target`<br>`Vector2 baseGlobal` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `edge.TangentGlobal, (baseGlobal - source.GlobalPosition).Normalized, (target.GlobalPosition - baseGlobal).Normalized, Mathf.DegToRad, Mathf.Max, Mathf.Abs, startTangent.AngleTo, endTangent.AngleTo` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidatePathSamples@L1215` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1310-1321 | `private bool ValidateArm2RadialTangents( / TransferPathEdge edge, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1322-1324 | `return Mathf.Abs(startTangent.AngleTo(expectedStart)) <= tolerance && / Mathf.Abs(endTangent.AngleTo(expectedEnd)) <= tolerance;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private void ApplyWaitingPose(RobotRig rig)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyWaitingPose` |
| 行号 | `TransferMaskDemoController.cs:L1326-L1380` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `RobotRig rig` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `_arm2CommandReady, targetIndex` |
| 调用的方法 | [代码事实] `TryBuildArm1StationPath, StopForArm1BaseError, ApplyArm1ActionZero, FindEdge, TryCreateArm2PolarMotion, StopForArm2MotionError, ApplyArm2PolarPose` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ResetDemo@L477` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1326-1337 | `private void ApplyWaitingPose(RobotRig rig) / if (rig.Id == TransferArmId.Arm1) / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1338-1346 | `return; / ApplyArm1ActionZero( / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 1348-1352 | `for (int targetIndex = 1; targetIndex < _route.Steps.Count; targetIndex++) / TransferRouteStep targetStep = _route.Steps[targetIndex]; / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1354-1365 | `TransferStationNode source = _stations[_route.Steps[targetIndex - 1].Station]; / TransferStationNode target = _stations[targetStep.Station]; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1366-1369 | `$"Apply waiting pose for {source.StationId}->{target.StationId}", / waitingError); / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1371-1380 | `_arm2CommandReady = false; / ApplyArm2PolarPose( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private void StartNextTransfer()`

| 项目 | 内容 |
|---|---|
| 方法名 | `StartNextTransfer` |
| 行号 | `TransferMaskDemoController.cs:L1382-L1488` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 验证当前路线步骤并创建一次源工位到目标工位的搬运计划。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_running, _cycleComplete, _sourceStation, _targetStation, _activeRig, _activeEdge, _pathPhase, _progressStates[_sourceStepIndex], _progressStates[_sourceStepIndex + 1], _diagnostic, _arm1GlobalDefaultIdleTime, _arm1AtGlobalDefault, _arm2CommandReady` |
| 调用的方法 | [代码事实] `ValidateActionZeroProfileUnchanged, ReportError, RigFor, FindEdge, TryPrepareArm1TransferMotion, TryCreateArm2PolarMotion, _route.PhaseForTargetStep, EnterPhase, ApplyArm1ActionZero, ApplyArm2PolarPose, RefreshWafer` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Process@L297, TransferMaskDemoController.RunNext@L411` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1382-1385 | `private void StartNextTransfer() / if (_phase != TransferExecutionPhase.Idle \|\| !_routeAligned) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1387-1392 | `if (!ValidateActionZeroProfileUnchanged(out string profileError)) / _running = false; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1394-1401 | `if (_sourceStepIndex < 0 \|\| _sourceStepIndex >= _route.Steps.Count) / _running = false; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1403-1407 | `if (_sourceStepIndex >= _route.Steps.Count - 1) / _cycleComplete = true; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1409-1418 | `TransferRouteStep sourceStep = _route.Steps[_sourceStepIndex]; / TransferRouteStep targetStep = _route.Steps[_sourceStepIndex + 1]; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1420-1431 | `_sourceStation = _stations[sourceStep.Station]; / _targetStation = _stations[targetStep.Station]; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1432-1435 | `$"No path edge for {targetStep.ArrivalArm} " + / $"{_sourceStation.StationId}->{_targetStation.StationId}."); / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1437-1445 | `if (_activeRig.Id == TransferArmId.Arm1 && / !TryPrepareArm1TransferMotion(out string arm1MotionError)) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1447-1458 | `if (_activeRig.Id == TransferArmId.Arm2 && / !TryCreateArm2PolarMotion( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1459-1470 | `return; / _pathPhase = _route.PhaseForTargetStep(_sourceStepIndex + 1); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1471-1482 | `if (_activeRig.Id == TransferArmId.Arm1) / ApplyArm1ActionZero( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1483-1488 | `TransferPolarMotionSegment.SourceRadial, / 0f, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void TickTransferPhase()`

| 项目 | 内容 |
|---|---|
| 方法名 | `TickTransferPhase` |
| 行号 | `TransferMaskDemoController.cs:L1490-L1632` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 根据执行阶段分派伸出、停留、缩回和跨工位动作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_waferCarrier` |
| 调用的方法 | [代码事实] `TickArm1LocalMotion, TickArm2PolarMotion, ApplyActiveEdgePose, ApplyArm2PolarPose, EnterPhase, TickArm1HomeTransfer, TickArm1GlobalDefaultReturn` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Process@L297` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1490-1501 | `private void TickTransferPhase() / switch (_phase) / …` | [代码事实] 检查条件并选择失败或分支路径；按枚举/阶段分派处理逻辑。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1502-1513 | `else / TickArm2PolarMotion( / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1515-1526 | `case TransferExecutionPhase.PickDwell: / if (_activeRig.Id == TransferArmId.Arm1) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1527-1532 | `return; / _waferCarrier = _activeRig.Id; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1534-1545 | `case TransferExecutionPhase.RetractFromPick: / if (_activeRig.Id == TransferArmId.Arm1) / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1546-1553 | `TransferPolarMotionSegment.SourceRadial, / 1f, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1555-1566 | `case TransferExecutionPhase.HomeTransfer: / if (_activeRig.Id == TransferArmId.Arm1) / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1568-1579 | `case TransferExecutionPhase.ExtendToPlace: / if (_activeRig.Id == TransferArmId.Arm1) / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1580-1587 | `TransferPolarMotionSegment.TargetRadial, / 0f, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1589-1600 | `case TransferExecutionPhase.PlaceDwell: / if (_activeRig.Id == TransferArmId.Arm1) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1601-1605 | `return; / if (_phaseTime >= PlaceDwellDuration) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1607-1618 | `case TransferExecutionPhase.RetractFromPlace: / if (_activeRig.Id == TransferArmId.Arm1) / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1619-1626 | `TransferPolarMotionSegment.TargetRadial, / 1f, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1628-1632 | `case TransferExecutionPhase.ReturnToGlobalDefault: / TickArm1GlobalDefaultReturn(); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool TryPrepareArm1TransferMotion(out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryPrepareArm1TransferMotion` |
| 行号 | `TransferMaskDemoController.cs:L1634-L1723` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `error, SourcePath, TargetPath, motion.ActionZeroPlan, motion.HasConstrainedActionZeroPlan, _arm1TransferMotion, i` |
| 调用的方法 | [代码事实] `TryBuildArm1StationPath, PlanarArmKinematics.UnwrapNear, TransferArm1ActionZeroPlan.TryCreate, Arm1MoverGlobalForPath, Mathf.DegToRad, Mathf.Max, ScaledDuration, actionZeroPlan.SampleMover, _arm1BaseAxis.TryConstrain, constrainedMover.DistanceTo, PrintArm1ActionZeroPlan` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.StartNextTransfer@L1382` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1634-1643 | `private bool TryPrepareArm1TransferMotion(out string error) / if (!TryBuildArm1StationPath( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1645-1652 | `if (!TryBuildArm1StationPath( / _targetStation, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1654-1658 | `var motion = new Arm1TransferMotion / SourcePath = sourcePath, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1660-1671 | `if (Arm1HomeTransferMode == / global::Arm1HomeTransferMode.ConstrainedActionZero) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 1672-1683 | `sourcePath.HomeJoints.Theta3)); / if (!TransferArm1ActionZeroPlan.TryCreate( / …` | [代码事实] 检查条件并选择失败或分支路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1684-1693 | `Mathf.Max(MotionSpeedDegPerSecond, 0.001f)), / out TransferArm1ActionZeroPlan actionZeroPlan, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1695-1706 | `int validationSamples = Mathf.Max(PathValidationSamples, 2); / for (int i = 0; i <= validationSamples; i++) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1707-1712 | `error = / $"Constrained action-zero plan sample {i}/{validationSamples} " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1714-1718 | `motion.ActionZeroPlan = actionZeroPlan; / motion.HasConstrainedActionZeroPlan = true; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1720-1723 | `_arm1TransferMotion = motion; / error = string.Empty; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private void TickArm1LocalMotion( bool sourceSide, bool extending, bool carrying, TransferExecutionPhase next)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TickArm1LocalMotion` |
| 行号 | `TransferMaskDemoController.cs:L1725-L1765` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `bool sourceSide`<br>`bool extending`<br>`bool carrying`<br>`TransferExecutionPhase next` |
| 主要作用 | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_running, _waferCarrier` |
| 调用的方法 | [代码事实] `TryCreateArm1StationMotionProfile, ReportError, Mathf.Clamp, motionProfile.NormalizedDistanceAtElapsed, ApplyArm1StationPathSample, CompleteTransfer, EnterPhase` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickTransferPhase@L1490` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1725-1736 | `private void TickArm1LocalMotion( / bool sourceSide, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1737-1743 | `out string timingError)) / _running = false; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 1745-1752 | `float pathDuration = motionProfile.Duration; / float elapsed = Mathf.Clamp(_phaseTime, 0f, pathDuration); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 1754-1759 | `if (!applied) / return; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1761-1765 | `if (next == TransferExecutionPhase.Idle) / CompleteTransfer(); / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void TickArm1HomeTransfer()`

| 项目 | 内容 |
|---|---|
| 方法名 | `TickArm1HomeTransfer` |
| 行号 | `TransferMaskDemoController.cs:L1767-L1817` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_waferCarrier` |
| 调用的方法 | [代码事实] `TickArm1ConstrainedActionZeroTransfer, Arm1MoverGlobalForPath, LegacyArm1ActionZeroTransferDuration, ApplyArm1ActionZero, EnterPhase, Mathf.Clamp, Ease, sourceMover.Lerp, LerpJointPose, ApplyArm1JointPose` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickTransferPhase@L1490` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1767-1776 | `private void TickArm1HomeTransfer() / TransferStationMotionPath sourcePath = _arm1TransferMotion.SourcePath; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1778-1782 | `Vector2 sourceMover = Arm1MoverGlobalForPath(sourcePath); / Vector2 targetMover = Arm1MoverGlobalForPath(targetPath); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1784-1792 | `if (duration <= 0.0001f) / if (!ApplyArm1ActionZero( / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1794-1797 | `_waferCarrier = TransferArmId.Arm1; / EnterPhase(TransferExecutionPhase.ExtendToPlace); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 1799-1810 | `float rawT = Mathf.Clamp(_phaseTime / duration, 0f, 1f); / float t = Ease(rawT); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 1811-1817 | `return; / _waferCarrier = TransferArmId.Arm1; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void TickArm1ConstrainedActionZeroTransfer()`

| 项目 | 内容 |
|---|---|
| 方法名 | `TickArm1ConstrainedActionZeroTransfer` |
| 行号 | `TransferMaskDemoController.cs:L1819-L1848` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_running, _waferCarrier` |
| 调用的方法 | [代码事实] `ReportError, Mathf.Clamp, Ease, ApplyArm1JointPose, plan.SampleMover, plan.SampleJoints, EnterPhase` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1HomeTransfer@L1767` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1819-1830 | `private void TickArm1ConstrainedActionZeroTransfer() / if (!_arm1TransferMotion.HasConstrainedActionZeroPlan) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1831-1842 | `TransferArm1ActionZeroPlan plan = / _arm1TransferMotion.ActionZeroPlan; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 1843-1848 | `_waferCarrier = TransferArmId.Arm1; / if (rawT >= 1f) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void BeginArm1GlobalDefaultReturn()`

| 项目 | 内容 |
|---|---|
| 方法名 | `BeginArm1GlobalDefaultReturn` |
| 行号 | `TransferMaskDemoController.cs:L1850-L1867` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `BeginArm1GlobalDefaultReturn` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_arm1GlobalReturnStartMover, _arm1GlobalReturnStartJoints, _activeRig, _running` |
| 调用的方法 | [代码事实] `EnterPhase` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Process@L297` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1850-1857 | `private void BeginArm1GlobalDefaultReturn() / if (_phase != TransferExecutionPhase.Idle \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1859-1867 | `_arm1GlobalReturnStartMover = Arm1BaseMover.GlobalPosition; / _arm1GlobalReturnStartJoints = new PlanarJointPose( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private void TickArm1GlobalDefaultReturn()`

| 项目 | 内容 |
|---|---|
| 方法名 | `TickArm1GlobalDefaultReturn` |
| 行号 | `TransferMaskDemoController.cs:L1869-L1906` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_phase, _phaseTime, _arm1GlobalDefaultIdleTime, _arm1AtGlobalDefault, _activeRig, _running, _idleDelay` |
| 调用的方法 | [代码事实] `_arm1GlobalReturnStartMover.DistanceTo, Mathf.Max, ScaledDuration, Mathf.Clamp, JointTravelDuration, Ease, ApplyArm1JointPose, _arm1GlobalReturnStartMover.Lerp, LerpJointPose` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickTransferPhase@L1490` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1869-1880 | `private void TickArm1GlobalDefaultReturn() / float baseDistanceFraction = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 1881-1892 | `float rawT = duration <= 0.0001f / ? 1f / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 1893-1897 | `return; / if (rawT < 1f) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1899-1906 | `_phase = TransferExecutionPhase.Idle; / _phaseTime = 0f; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool ApplyArm1ActionZero( TransferStationMotionPath path, TransferStationNode station, string context)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyArm1ActionZero` |
| 行号 | `TransferMaskDemoController.cs:L1908-L1914` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationMotionPath path`<br>`TransferStationNode station`<br>`string context` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `ApplyArm1StationPathSample` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ApplyWaitingPose@L1326, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.TickArm1HomeTransfer@L1767` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1908-1914 | `private bool ApplyArm1ActionZero( / TransferStationMotionPath path, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ApplyArm1StationPathSample( TransferStationMotionPath path, float normalizedT, TransferStationNode station, string context)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyArm1StationPathSample` |
| 行号 | `TransferMaskDemoController.cs:L1916-L2008` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationMotionPath path`<br>`float normalizedT`<br>`TransferStationNode station`<br>`string context` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `_running` |
| 调用的方法 | [代码事实] `station.GlobalPosition.DistanceTo, station.Arm1HomeTcp.GlobalPosition.DistanceTo, station.Arm1InlineStart.GlobalPosition.DistanceTo, ReportError, .StationId.ToString, path.Sample, Arm1MoverGlobalForPath, PlanarArmKinematics.UnwrapNear, ApplyArm1JointPose, TryWriteArm1BasePosition, ToolLocalOffset, PlanarArmKinematics.Solve, FormatVector, ApplyJoints` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1LocalMotion@L1725, TransferMaskDemoController.ApplyArm1ActionZero@L1908, TransferMaskDemoController.ApplyActiveEdgePose@L2304` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1916-1927 | `private bool ApplyArm1StationPathSample( / TransferStationMotionPath path, / …` | [代码事实] 检查条件并选择失败或分支路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1928-1935 | `_running = false; / ReportError( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1937-1948 | `TransferStationMotionSample sample = path.Sample(normalizedT); / Vector2 moverGlobal = Arm1MoverGlobalForPath(path); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 1949-1955 | `_arm1.J4, / sample.Joints.Theta3)); / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1957-1968 | `if (!TryWriteArm1BasePosition(moverGlobal, context)) / return false; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1969-1980 | `path.BaseGlobal, / sample.ToolAngle, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1981-1984 | `$"TCP {FormatVector(sample.TcpGlobal)} is not exactly reachable; " + / $"status={result.Status}, projection={result.ProjectionReason}."); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1986-1994 | `if (result.PositionResidual > PathResidualTolerance) / _running = false; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1996-2007 | `ApplyJoints( / _arm1, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 2008-2008 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private bool ApplyArm1JointPose( Vector2 moverGlobal, PlanarJointPose joints, string context)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyArm1JointPose` |
| 行号 | `TransferMaskDemoController.cs:L2010-L2031` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `Vector2 moverGlobal`<br>`PlanarJointPose joints`<br>`string context` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `_running` |
| 调用的方法 | [代码事实] `TryWriteArm1BasePosition, IsFinite, ReportError, ApplyJoints` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1HomeTransfer@L1767, TransferMaskDemoController.TickArm1ConstrainedActionZeroTransfer@L1819, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L1869, TransferMaskDemoController.ApplyArm1StationPathSample@L1916` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2010-2016 | `private bool ApplyArm1JointPose( / Vector2 moverGlobal, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2018-2023 | `if (!IsFinite(joints)) / _running = false; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 2025-2031 | `ApplyJoints( / _arm1, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private float JointTravelDuration(PlanarJointPose from, PlanarJointPose to)`

| 项目 | 内容 |
|---|---|
| 方法名 | `JointTravelDuration` |
| 行号 | `TransferMaskDemoController.cs:L2033-L2043` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `PlanarJointPose from`<br>`PlanarJointPose to` |
| 主要作用 | [代码事实] 实现 `JointTravelDuration` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Max, Mathf.Abs, Mathf.DegToRad` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1GlobalDefaultReturn@L1869, TransferMaskDemoController.LegacyArm1ActionZeroTransferDuration@L2100` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2033-2043 | `private float JointTravelDuration(PlanarJointPose from, PlanarJointPose to) / float travel = Mathf.Max( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool TryCreateArm1StationMotionProfile( TransferStationMotionPath path, out ArcLengthMotionProfile profile, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryCreateArm1StationMotionProfile` |
| 行号 | `TransferMaskDemoController.cs:L2045-L2063` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationMotionPath path`<br>`out ArcLengthMotionProfile profile`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `profile, error` |
| 调用的方法 | [代码事实] `ArcLengthMotionProfile.TryCreate` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1LocalMotion@L1725, TransferMaskDemoController.Arm1StationPathDuration@L2065, TransferMaskDemoController.TryBuildArm1StationPath@L2862` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2045-2056 | `private bool TryCreateArm1StationMotionProfile( / TransferStationMotionPath path, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2057-2063 | `return ArcLengthMotionProfile.TryCreate( / path.TotalLength, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private float Arm1StationPathDuration( TransferStationMotionPath path)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Arm1StationPathDuration` |
| 行号 | `TransferMaskDemoController.cs:L2065-L2074` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `TransferStationMotionPath path` |
| 主要作用 | [代码事实] 实现 `Arm1StationPathDuration` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `TryCreateArm1StationMotionProfile` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.Arm1LocalMotionDuration@L2076` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2065-2074 | `private float Arm1StationPathDuration( / TransferStationMotionPath path) / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private float Arm1LocalMotionDuration( TransferStationMotionPath path)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Arm1LocalMotionDuration` |
| 行号 | `TransferMaskDemoController.cs:L2076-L2080` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `TransferStationMotionPath path` |
| 主要作用 | [代码事实] 实现 `Arm1LocalMotionDuration` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Arm1StationPathDuration` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ArrivalProgress@L3344` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2076-2080 | `private float Arm1LocalMotionDuration( / TransferStationMotionPath path) / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private float Arm1ActionZeroTransferDuration( Arm1TransferMotion motion)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Arm1ActionZeroTransferDuration` |
| 行号 | `TransferMaskDemoController.cs:L2082-L2098` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `Arm1TransferMotion motion` |
| 主要作用 | [代码事实] 实现 `Arm1ActionZeroTransferDuration` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `LegacyArm1ActionZeroTransferDuration` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ArrivalProgress@L3344` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2082-2091 | `private float Arm1ActionZeroTransferDuration( / Arm1TransferMotion motion) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2093-2098 | `return motion == null / ? 0f / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private float LegacyArm1ActionZeroTransferDuration( TransferStationMotionPath source, TransferStationMotionPath target)`

| 项目 | 内容 |
|---|---|
| 方法名 | `LegacyArm1ActionZeroTransferDuration` |
| 行号 | `TransferMaskDemoController.cs:L2100-L2116` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `TransferStationMotionPath source`<br>`TransferStationMotionPath target` |
| 主要作用 | [代码事实] 实现 `LegacyArm1ActionZeroTransferDuration` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Arm1MoverGlobalForPath, sourceMover.DistanceTo, Mathf.Max, ScaledDuration, Mathf.Clamp, JointTravelDuration` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1HomeTransfer@L1767, TransferMaskDemoController.Arm1ActionZeroTransferDuration@L2082` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2100-2111 | `private float LegacyArm1ActionZeroTransferDuration( / TransferStationMotionPath source, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2112-2116 | `float jointDuration = JointTravelDuration( / source.HomeJoints, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private Vector2 Arm1MoverGlobalForPath(TransferStationMotionPath path)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Arm1MoverGlobalForPath` |
| 行号 | `TransferMaskDemoController.cs:L2118-L2121` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `Vector2` |
| 参数 | `TransferStationMotionPath path` |
| 主要作用 | [代码事实] 实现 `Arm1MoverGlobalForPath` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoController.TickArm1HomeTransfer@L1767, TransferMaskDemoController.ApplyArm1StationPathSample@L1916, TransferMaskDemoController.LegacyArm1ActionZeroTransferDuration@L2100, TransferMaskDemoController.ApplyActiveEdgePose@L2304` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2118-2121 | `private Vector2 Arm1MoverGlobalForPath(TransferStationMotionPath path) / return path.BaseGlobal - _arm1.BaseOffsetFromMover;` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private static PlanarJointPose LerpJointPose( PlanarJointPose from, PlanarJointPose to, float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `LerpJointPose` |
| 行号 | `TransferMaskDemoController.cs:L2123-L2132` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `PlanarJointPose` |
| 参数 | `PlanarJointPose from`<br>`PlanarJointPose to`<br>`float t` |
| 主要作用 | [代码事实] 实现 `LerpJointPose` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `PlanarJointPose` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Lerp` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1HomeTransfer@L1767, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L1869, ProceduralTransferController.ValidateInlineJunctionKinematics@L2044, ProceduralTransferController.EstimateRadialJointPathLength@L2185` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2123-2132 | `private static PlanarJointPose LerpJointPose( / PlanarJointPose from, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static bool IsFinite(PlanarJointPose pose)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsFinite` |
| 行号 | `TransferMaskDemoController.cs:L2134-L2139` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `PlanarJointPose pose` |
| 主要作用 | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `float.IsFinite` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.Add@L598, TransferMaskArmMotionTrace.F@L1012, TransferActionZeroConstraint.TryValidate@L33, TransferActionZeroConstraint.IsFinite@L193, TransferArm1ActionZeroPlan.TryCreate@L51, TransferArm1ActionZeroPlan.IsFinite@L183, TransferArm1ActionZeroPlan.IsFinite@L188, TransferArm2ActionZeroCalibration.TryCreate@L30, TransferArm2ActionZeroCalibration.Matches@L112, TransferArm2ActionZeroCalibration.IsFinite@L131, TransferBaseAxis.TryCreate@L28, TransferBaseAxis.MatchesCalibration@L62, TransferBaseAxis.TryResolveDock@L70, TransferBaseAxis.TryInterpolate@L97, TransferBaseAxis.TryConstrain@L137, TransferBaseAxis.IsFinite@L180, TransferMaskDemoController.ApplyArm1JointPose@L2010, TransferMaskDemoController.IsFinite@L2134, TransferMaskDemoController.IsFinite@L2141, TransferMaskDemoController.ApplyEdgePose@L2612, TransferMaskDemoController.TryBuildArm1Pose@L2760, TransferMaskDemoController.TrySolvePose@L3177, TransferPolarMotionPath.TryCreate@L61, TransferPolarMotionPath.TrySample@L111, TransferPolarMotionPath.TryValidateStep@L159, TransferPolarMotionPath.IsFinite@L217, TransferStationMotionPlanner.TryBuild@L303, TransferStationMotionPlanner.ValidatePath@L504, TransferStationMotionPlanner.IsFinite@L674, TransferStationMotionPlanner.IsFinite@L679, PlanarArmKinematics.Solve@L203, PlanarArmKinematics.IsFinite@L426, ArcLengthMotionProfile.TryCreate@L31, TransferActionZeroResolver.TryResolve@L187, TransferActionZeroResolver.IsFinitePositive@L341, TransferActionZeroResolver.IsFinite@L346, TransferWristTopologyGuard.TryEvaluate@L49, TransferWristTopologyGuard.IsFinite@L175` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2134-2139 | `private static bool IsFinite(PlanarJointPose pose) / return float.IsFinite(pose.Theta1) && / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

### `private static bool IsFinite(Vector2 value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsFinite` |
| 行号 | `TransferMaskDemoController.cs:L2141-L2145` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `Vector2 value` |
| 主要作用 | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `float.IsFinite` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.Add@L598, TransferMaskArmMotionTrace.F@L1012, TransferActionZeroConstraint.TryValidate@L33, TransferActionZeroConstraint.IsFinite@L193, TransferArm1ActionZeroPlan.TryCreate@L51, TransferArm1ActionZeroPlan.IsFinite@L183, TransferArm1ActionZeroPlan.IsFinite@L188, TransferArm2ActionZeroCalibration.TryCreate@L30, TransferArm2ActionZeroCalibration.Matches@L112, TransferArm2ActionZeroCalibration.IsFinite@L131, TransferBaseAxis.TryCreate@L28, TransferBaseAxis.MatchesCalibration@L62, TransferBaseAxis.TryResolveDock@L70, TransferBaseAxis.TryInterpolate@L97, TransferBaseAxis.TryConstrain@L137, TransferBaseAxis.IsFinite@L180, TransferMaskDemoController.ApplyArm1JointPose@L2010, TransferMaskDemoController.IsFinite@L2134, TransferMaskDemoController.IsFinite@L2141, TransferMaskDemoController.ApplyEdgePose@L2612, TransferMaskDemoController.TryBuildArm1Pose@L2760, TransferMaskDemoController.TrySolvePose@L3177, TransferPolarMotionPath.TryCreate@L61, TransferPolarMotionPath.TrySample@L111, TransferPolarMotionPath.TryValidateStep@L159, TransferPolarMotionPath.IsFinite@L217, TransferStationMotionPlanner.TryBuild@L303, TransferStationMotionPlanner.ValidatePath@L504, TransferStationMotionPlanner.IsFinite@L674, TransferStationMotionPlanner.IsFinite@L679, PlanarArmKinematics.Solve@L203, PlanarArmKinematics.IsFinite@L426, ArcLengthMotionProfile.TryCreate@L31, TransferActionZeroResolver.TryResolve@L187, TransferActionZeroResolver.IsFinitePositive@L341, TransferActionZeroResolver.IsFinite@L346, TransferWristTopologyGuard.TryEvaluate@L49, TransferWristTopologyGuard.IsFinite@L175` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2141-2145 | `private static bool IsFinite(Vector2 value) / return float.IsFinite(value.X) && / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

### `private void TickArm2PolarMotion( TransferPolarMotionSegment segment, float from, float to, float configuredDuration, bool carrying, TransferExecutionPhase next)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TickArm2PolarMotion` |
| 行号 | `TransferMaskDemoController.cs:L2147-L2175` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `TransferPolarMotionSegment segment`<br>`float from`<br>`float to`<br>`float configuredDuration`<br>`bool carrying`<br>`TransferExecutionPhase next` |
| 主要作用 | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_waferCarrier` |
| 调用的方法 | [代码事实] `ScaledDuration, Mathf.Clamp, Mathf.Lerp, Ease, ApplyArm2PolarPose, CompleteTransfer, EnterPhase` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickTransferPhase@L1490` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2147-2158 | `private void TickArm2PolarMotion( / TransferPolarMotionSegment segment, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2159-2166 | `_arm2TransferMotion, / segment, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 2168-2175 | `if (rawT < 1f) / return; / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void EnterPhase(TransferExecutionPhase phase)`

| 项目 | 内容 |
|---|---|
| 方法名 | `EnterPhase` |
| 行号 | `TransferMaskDemoController.cs:L2177-L2192` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `TransferExecutionPhase phase` |
| 主要作用 | [代码事实] 切换执行阶段并处理阶段入口副作用。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_phase, _phaseTime, _waferCarrier, _waferStation, _progressStates[_sourceStepIndex + 1]` |
| 调用的方法 | [代码事实] `RefreshWafer` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.TickTransferPhase@L1490, TransferMaskDemoController.TickArm1LocalMotion@L1725, TransferMaskDemoController.TickArm1HomeTransfer@L1767, TransferMaskDemoController.TickArm1ConstrainedActionZeroTransfer@L1819, TransferMaskDemoController.BeginArm1GlobalDefaultReturn@L1850, TransferMaskDemoController.TickArm2PolarMotion@L2147` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2177-2180 | `private void EnterPhase(TransferExecutionPhase phase) / _phase = phase; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2182-2192 | `if (phase == TransferExecutionPhase.PickDwell) / _waferCarrier = _activeRig.Id; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void CompleteTransfer()`

| 项目 | 内容 |
|---|---|
| 方法名 | `CompleteTransfer` |
| 行号 | `TransferMaskDemoController.cs:L2194-L2219` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 提交本次搬运结果并推进路线游标。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_progressStates[_sourceStepIndex + 1], _phase, _phaseTime, _idleDelay, _activeRig, _activeEdge, _sourceStation, _targetStation, _arm1TransferMotion, _arm2TransferMotion, _arm2CommandReady, _waferCarrier, _cycleComplete, _running, _sourceStepIndex` |
| 调用的方法 | [代码事实] `NormalizeEquivalentJointTurns` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1LocalMotion@L1725, TransferMaskDemoController.TickArm2PolarMotion@L2147` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2194-2205 | `private void CompleteTransfer() / _progressStates[_sourceStepIndex + 1] = StationProgressState.Completed; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2206-2210 | `_targetStation = null; / _arm1TransferMotion = null; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2212-2215 | `if (_sourceStepIndex >= _route.Steps.Count - 1) / _cycleComplete = true;` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2217-2219 | `if (!ContinuousEnabled) / _running = false;` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void ResetProgressForNextCycle()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ResetProgressForNextCycle` |
| 行号 | `TransferMaskDemoController.cs:L2221-L2239` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 恢复该对象管理的状态与缓存到确定初值。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_routeAligned, _running, _progressStates[0], _sourceStepIndex, _cycleComplete, _pathPhase, _idleDelay` |
| 调用的方法 | [代码事实] `ReportError, InitializeProgressStates, _route.PhaseForTargetStep` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Process@L297, TransferMaskDemoController.RunNext@L411` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2221-2232 | `private void ResetProgressForNextCycle() / TransferStationId first = _route.Steps[0].Station; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2233-2239 | `InitializeProgressStates(); / _progressStates[0] = StationProgressState.Completed; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void InitializeProgressStates()`

| 项目 | 内容 |
|---|---|
| 方法名 | `InitializeProgressStates` |
| 行号 | `TransferMaskDemoController.cs:L2241-L2249` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `InitializeProgressStates` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `i` |
| 调用的方法 | [代码事实] `_progressStates.Clear, _progressStates.Add` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.ResetProgressForNextCycle@L2221` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2241-2245 | `private void InitializeProgressStates() / _progressStates.Clear(); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2247-2249 | `for (int i = 0; i < _route.Steps.Count; i++) / _progressStates.Add(StationProgressState.NotReached);` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private TransferPathEdge FindEdge( TransferStationId from, TransferStationId to, TransferArmId arm, out bool reverse)`

| 项目 | 内容 |
|---|---|
| 方法名 | `FindEdge` |
| 行号 | `TransferMaskDemoController.cs:L2251-L2265` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `TransferPathEdge` |
| 参数 | `TransferStationId from`<br>`TransferStationId to`<br>`TransferArmId arm`<br>`out bool reverse` |
| 主要作用 | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `TransferPathEdge` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `reverse` |
| 调用的方法 | [代码事实] `edge.TryMatch` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateRouteLeg@L936, TransferMaskDemoController.ApplyWaitingPose@L1326, TransferMaskDemoController.StartNextTransfer@L1382` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2251-2262 | `private TransferPathEdge FindEdge( / TransferStationId from, / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2263-2265 | `reverse = false; / return null;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private RobotRig RigFor(TransferArmId arm)`

| 项目 | 内容 |
|---|---|
| 方法名 | `RigFor` |
| 行号 | `TransferMaskDemoController.cs:L2267-L2272` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `RobotRig` |
| 参数 | `TransferArmId arm` |
| 主要作用 | [代码事实] 实现 `RigFor` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `RobotRig` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidatePathSamples@L1215, TransferMaskDemoController.StartNextTransfer@L1382` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2267-2272 | `private RobotRig RigFor(TransferArmId arm) => arm switch / TransferArmId.Arm1 => _arm1, / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private bool TryGetBaseGlobalForSample( RobotRig rig, TransferStationNode source, TransferStationNode target, float normalizedT, out Vector2 baseGlobal, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryGetBaseGlobalForSample` |
| 行号 | `TransferMaskDemoController.cs:L2274-L2302` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `RobotRig rig`<br>`TransferStationNode source`<br>`TransferStationNode target`<br>`float normalizedT`<br>`out Vector2 baseGlobal`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `baseGlobal, error` |
| 调用的方法 | [代码事实] `TryGetArm1MoverForSample` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidatePathSamples@L1215` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2274-2285 | `private bool TryGetBaseGlobalForSample( / RobotRig rig, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2286-2297 | `return true; / if (!TryGetArm1MoverForSample( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2298-2302 | `baseGlobal = moverGlobal + rig.BaseOffsetFromMover; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool ApplyActiveEdgePose(float normalizedT)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyActiveEdgePose` |
| 行号 | `TransferMaskDemoController.cs:L2304-L2342` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `float normalizedT` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `arm1MoverOverride` |
| 调用的方法 | [代码事实] `ApplyArm1StationPathSample, Arm1MoverGlobalForPath, ApplyEdgePose` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickTransferPhase@L1490` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2304-2315 | `private bool ApplyActiveEdgePose(float normalizedT) / if (_activeRig?.Id == TransferArmId.Arm1 && _arm1TransferMotion != null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2316-2320 | `path, / 1f, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2322-2333 | `Vector2? arm1MoverOverride = null; / if (_activeRig?.Id == TransferArmId.Arm1 && _arm1TransferMotion != null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2334-2342 | `return ApplyEdgePose( / _activeRig, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ApplyArm2PolarPose( TransferPolarMotionPath motion, TransferPolarMotionSegment segment, float normalizedProgress, string context)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyArm2PolarPose` |
| 行号 | `TransferMaskDemoController.cs:L2344-L2514` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferPolarMotionPath motion`<br>`TransferPolarMotionSegment segment`<br>`float normalizedProgress`<br>`string context` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `_arm2LastCommandedTcp, _arm2CommandReady` |
| 调用的方法 | [代码事实] `StopForArm2MotionError, _arm2.BaseOrigin.GlobalPosition.DistanceTo, FormatVector, _arm2ActionZeroCalibration.Matches, motion.TrySample, motion.TryValidateStep, TryValidateArm2WristTopology, Arm2AllowedMotionArea.ToLocal, Geometry2D.IsPointInPolygon, Mathf.IsZeroApprox, TrySolvePose, IsArm2ActionZeroSample, ValidateArm2ActionZeroPose, PlanarArmKinematics.PhysicalBendSign, Mathf.RadToDeg, Mathf.DegToRad, Mathf.Max, Mathf.Abs, AngleDelta, ComputeEndEffectorPosition, solvedTcp.DistanceTo, ApplyJoints` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ApplyWaitingPose@L1326, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.TickTransferPhase@L1490, TransferMaskDemoController.TickArm2PolarMotion@L2147` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2344-2355 | `private bool ApplyArm2PolarPose( / TransferPolarMotionPath motion, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2357-2365 | `if (_arm2.BaseOrigin.GlobalPosition.DistanceTo(motion.BaseGlobal) > / Arm2PolarInterlockTolerance) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2367-2375 | `if (!_arm2ActionZeroCalibration.Matches( / _arm2.BaseOrigin.GlobalPosition, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2377-2384 | `if (!motion.TrySample( / segment, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2386-2395 | `if (_arm2CommandReady && / !motion.TryValidateStep( / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2397-2405 | `if (!TryValidateArm2WristTopology( / motion, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2407-2418 | `Vector2 localPoint = / Arm2AllowedMotionArea.ToLocal(sample.TcpGlobal); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2419-2430 | `bool resetActionZeroBranch = / !_arm2CommandReady && / …` | [代码事实] 检查条件并选择失败或分支路径；执行逆运动学/可达性求解；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2431-2442 | `out float j4, / out float residual, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2443-2451 | `if (IsArm2ActionZeroSample(motion, sample) && / !ValidateArm2ActionZeroPose( / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2453-2459 | `if (residual > PathResidualTolerance) / return StopForArm2MotionError( / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2461-2472 | `if (PlanarArmKinematics.PhysicalBendSign(j3) != / Arm2ActionZeroBendSign) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2474-2485 | `if (_arm2CommandReady) / float jointStepLimit = Mathf.DegToRad( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2486-2493 | `$"previous=({Mathf.RadToDeg(_arm2.J2):F3}, " + / $"{Mathf.RadToDeg(_arm2.J3):F3}, " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2495-2506 | `Vector2 solvedTcp = ComputeEndEffectorPosition( / _arm2, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2507-2514 | `$"solved={FormatVector(solvedTcp)}."); / ApplyJoints(_arm2, j2, j3, j4); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool TryValidateArm2WristTopology( TransferPolarMotionPath motion, TransferPolarMotionSample sample, string context, out TransferWristTopologyMetrics metrics, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryValidateArm2WristTopology` |
| 行号 | `TransferMaskDemoController.cs:L2516-L2549` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferPolarMotionPath motion`<br>`TransferPolarMotionSample sample`<br>`string context`<br>`out TransferWristTopologyMetrics metrics`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `error` |
| 调用的方法 | [代码事实] `TransferWristTopologyGuard.TryEvaluate, Mathf.Max, FormatVector` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ApplyArm2PolarPose@L2344` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2516-2527 | `private bool TryValidateArm2WristTopology( / TransferPolarMotionPath motion, / …` | [代码事实] 检查条件并选择失败或分支路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2528-2539 | `_arm2ActionZeroSolution.WristSingularityMargin, / Mathf.Max( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2540-2549 | `return false; / error = string.Empty; / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |

### `private bool IsArm2ActionZeroSample( TransferPolarMotionPath motion, TransferPolarMotionSample sample)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsArm2ActionZeroSample` |
| 行号 | `TransferMaskDemoController.cs:L2551-L2558` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferPolarMotionPath motion`<br>`TransferPolarMotionSample sample` |
| 主要作用 | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `sample.TcpGlobal.DistanceTo, Mathf.Abs, Mathf.Max` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ApplyArm2PolarPose@L2344` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2551-2558 | `private bool IsArm2ActionZeroSample( / TransferPolarMotionPath motion, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool ValidateArm2ActionZeroPose( TransferPolarMotionPath motion, TransferPolarMotionSample sample, float joint3, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateArm2ActionZeroPose` |
| 行号 | `TransferMaskDemoController.cs:L2560-L2593` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferPolarMotionPath motion`<br>`TransferPolarMotionSample sample`<br>`float joint3`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `error` |
| 调用的方法 | [代码事实] `ToolLocalOffset, TransferActionZeroConstraint.TryValidate, Mathf.DegToRad, Mathf.Max` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ApplyArm2PolarPose@L2344` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2560-2571 | `private bool ValidateArm2ActionZeroPose( / TransferPolarMotionPath motion, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2572-2583 | `geometry, / motion.BaseGlobal, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2584-2589 | `out string constraintError)) / error = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2591-2593 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool StopForArm2MotionError(string context, string detail)`

| 项目 | 内容 |
|---|---|
| 方法名 | `StopForArm2MotionError` |
| 行号 | `TransferMaskDemoController.cs:L2595-L2610` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `string context`<br>`string detail` |
| 主要作用 | [代码事实] 实现 `StopForArm2MotionError` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `_running` |
| 调用的方法 | [代码事实] `ReportError, .StationId.ToString, FormatVector, PickupGlobalPosition` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ApplyWaitingPose@L1326, TransferMaskDemoController.ApplyArm2PolarPose@L2344` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2595-2606 | `private bool StopForArm2MotionError(string context, string detail) / _running = false; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2607-2610 | `$"expectedWristSide={Arm2ActionZeroExpectedWristSide}. " + / detail); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ApplyEdgePose( RobotRig rig, TransferPathEdge edge, bool reverse, TransferStationNode source, TransferStationNode target, float normalizedT, Vector2? arm1MoverOverride = null)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyEdgePose` |
| 行号 | `TransferMaskDemoController.cs:L2612-L2695` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `RobotRig rig`<br>`TransferPathEdge edge`<br>`bool reverse`<br>`TransferStationNode source`<br>`TransferStationNode target`<br>`float normalizedT`<br>`Vector2? arm1MoverOverride = null` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `_running, requestedMoverGlobal` |
| 调用的方法 | [代码事实] `float.IsFinite, ReportError, Mathf.Clamp, TryGetArm1MoverForSample, StopForArm1BaseError, TryWriteArm1BasePosition, edge.SampleGlobal, edge.TangentGlobal, ToolDirectionForSample, TrySolvePose, ApplyJoints` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ApplyActiveEdgePose@L2304` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2612-2623 | `private bool ApplyEdgePose( / RobotRig rig, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2624-2631 | `if (!float.IsFinite(normalizedT)) / ReportError( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 2633-2644 | `float t = Mathf.Clamp(normalizedT, 0f, 1f); / if (rig.Id == TransferArmId.Arm1) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2645-2651 | `out requestedMoverGlobal, / out string sampleError)) / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2653-2659 | `if (!TryWriteArm1BasePosition( / requestedMoverGlobal, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2661-2672 | `Vector2 targetGlobal = edge.SampleGlobal(t, reverse); / Vector2 tangent = edge.TangentGlobal(t, reverse, TangentSampleDistance); / …` | [代码事实] 检查条件并选择失败或分支路径；执行逆运动学/可达性求解；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2673-2682 | `out float j2, / out float j3, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2684-2691 | `if (residual > PathResidualTolerance) / ReportError( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2693-2695 | `ApplyJoints(rig, j2, j3, j4); / return true;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool TryGetArm1MoverAtStationDock( TransferStationNode station, out Vector2 moverGlobal, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryGetArm1MoverAtStationDock` |
| 行号 | `TransferMaskDemoController.cs:L2697-L2727` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationNode station`<br>`out Vector2 moverGlobal`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `moverGlobal, error` |
| 调用的方法 | [代码事实] `.StationId.ToString, ValidateArm1BaseCalibrationUnchanged, _arm1BaseAxis.TryResolveDock, _arm1BaseAxis.TryInterpolate` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ResetDemo@L477` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 约束 Arm1 的 P 关节只在 DockA-DockB 标定轴上移动。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2697-2708 | `private bool TryGetArm1MoverAtStationDock( / TransferStationNode station, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2710-2719 | `if (!ValidateArm1BaseCalibrationUnchanged(out error)) / return false; / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2721-2727 | `return _arm1BaseAxis.TryInterpolate( / dock, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool TryBuildArm1ParkPose( Vector2 moverGlobal, Marker2D tcpMarker, Marker2D directionMarker, int preferredBendSign, out Arm1ParkPose park, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryBuildArm1ParkPose` |
| 行号 | `TransferMaskDemoController.cs:L2729-L2758` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `Vector2 moverGlobal`<br>`Marker2D tcpMarker`<br>`Marker2D directionMarker`<br>`int preferredBendSign`<br>`out Arm1ParkPose park`<br>`out string error` |
| 主要作用 | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `park, error` |
| 调用的方法 | [代码事实] `direction.LengthSquared, TryBuildArm1Pose` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateConfiguration@L647` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2729-2740 | `private bool TryBuildArm1ParkPose( / Vector2 moverGlobal, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2741-2749 | `return false; / Vector2 direction = directionMarker.GlobalPosition - tcpMarker.GlobalPosition; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2751-2758 | `return TryBuildArm1Pose( / moverGlobal, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool TryBuildArm1Pose( Vector2 moverGlobal, Vector2 tcpGlobal, Vector2 toolDirection, int preferredBendSign, out Arm1ParkPose park, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryBuildArm1Pose` |
| 行号 | `TransferMaskDemoController.cs:L2760-L2816` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `Vector2 moverGlobal`<br>`Vector2 tcpGlobal`<br>`Vector2 toolDirection`<br>`int preferredBendSign`<br>`out Arm1ParkPose park`<br>`out string error` |
| 主要作用 | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `park, error` |
| 调用的方法 | [代码事实] `IsFinite, toolDirection.LengthSquared, PlanarArmKinematics.Solve, toolDirection.Angle, FormatVector` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TryBuildArm1ParkPose@L2729` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2760-2771 | `private bool TryBuildArm1Pose( / Vector2 moverGlobal, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 2772-2775 | `error = "Action-zero TCP or tool direction is invalid."; / return false;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2777-2788 | `Vector2 baseGlobal = moverGlobal + _arm1.BaseOffsetFromMover; / PlanarArmGeometry geometry = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2789-2798 | `true); / if (!result.Success \|\| result.WasProjected) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2800-2807 | `if (result.PositionResidual > PathResidualTolerance \|\| / !IsFinite(result.Pose)) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 2809-2816 | `park = new Arm1ParkPose( / moverGlobal, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool TryGetArm1ParkPoseForStation( TransferStationNode station, out Arm1ParkPose park, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryGetArm1ParkPoseForStation` |
| 行号 | `TransferMaskDemoController.cs:L2818-L2860` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationNode station`<br>`out Arm1ParkPose park`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `park, error` |
| 调用的方法 | [代码事实] `.StationId.ToString, _arm1BaseAxis.TryResolveDock, direction.LengthSquared, Mathf.Abs, Mathf.AngleDifference, direction.Angle, tcpMarker.GlobalPosition.DistanceTo, Mathf.DegToRad, Mathf.Max` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryBuildArm1StationPath@L2862` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2818-2829 | `private bool TryGetArm1ParkPoseForStation( / TransferStationNode station, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2831-2837 | `if (!_arm1BaseAxis.TryResolveDock( / station.Arm1BaseAnchor.GlobalPosition, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2839-2850 | `bool useDockB = dock >= 0.5f; / park = useDockB ? _arm1ParkB : _arm1ParkA; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2851-2856 | `Mathf.DegToRad(Mathf.Max(Arm1ParkDirectionToleranceDegrees, 0f))) / error = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2858-2860 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool TryBuildArm1StationPath( TransferStationNode station, out TransferStationMotionPath path, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryBuildArm1StationPath` |
| 行号 | `TransferMaskDemoController.cs:L2862-L2994` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationNode station`<br>`out TransferStationMotionPath path`<br>`out string error` |
| 主要作用 | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `path, error` |
| 调用的方法 | [代码事实] `TryGetArm1ParkPoseForStation, TryBuildArm1CanonicalActionZeroPose, PlanarArmKinematics.Forward, station.Arm1HomeTcp.GlobalPosition.DistanceTo, FormatVector, Mathf.Max, Mathf.Clamp, Mathf.DegToRad, TransferStationMotionPlanner.TryBuild, Mathf.Abs, Mathf.AngleDifference, FormatJoints, Vector2.FromAngle, TransferActionZeroConstraint.TryValidate, TryCreateArm1StationMotionProfile` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.ApplyWaitingPose@L1326, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 由关节角和连杆长度重建 TCP，用于显示或残差校验。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2862-2873 | `private bool TryBuildArm1StationPath( / TransferStationNode station, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2874-2882 | `if (!TryGetArm1ParkPoseForStation( / station, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2884-2893 | `Vector2 baseGlobal = / park.MoverGlobal + _arm1.BaseOffsetFromMover; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2895-2906 | `PlanarArmGeometry geometry = / _arm1ActionZeroSolution.Geometry; / …` | [代码事实] 检查条件并选择失败或分支路径；执行正运动学或残差复核；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2907-2910 | `$"{FormatVector(derivedHomeGlobal)}, marker=" + / $"{FormatVector(station.Arm1HomeTcp.GlobalPosition)}."; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2912-2923 | `TransferStationMotionSettings settings = new( / geometry, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2924-2935 | `baseGlobal, / station.GlobalPosition, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2937-2948 | `float actionZeroTolerance = Mathf.DegToRad( / Mathf.Max(Arm1ActionZeroJointToleranceDegrees, 0f)); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2949-2956 | `error = / $"Station {station.StationId} Home IK does not match the canonical " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2958-2969 | `Vector2 actionZeroToolDirection = / Vector2.FromAngle(path.HomeJoints.ToolAngle); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2970-2981 | `_arm1ActionZeroSolution.WristSingularityMargin, / Mathf.Max(PathResidualTolerance, 0.001f), / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2982-2991 | `if (!TryCreateArm1StationMotionProfile( / path, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 2993-2994 | `return true;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool TryBuildArm1CanonicalActionZeroPose( TransferStationNode station, Vector2 baseGlobal, out PlanarJointPose pose, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryBuildArm1CanonicalActionZeroPose` |
| 行号 | `TransferMaskDemoController.cs:L2996-L3074` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationNode station`<br>`Vector2 baseGlobal`<br>`out PlanarJointPose pose`<br>`out string error` |
| 主要作用 | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `pose, error, motionDirection, radialDirection` |
| 调用的方法 | [代码事实] `motionDirection.LengthSquared, radialDirection.LengthSquared, motionDirection.Normalized, radialDirection.Normalized, Mathf.Abs, Cross, Mathf.Max, (centered ? motionDirection : radialDirection).Angle, PlanarArmKinematics.WrapAngle, PlanarArmKinematics.PhysicalBendSign, PlanarArmKinematics.Forward, expectedTcp.DistanceTo, FormatVector, GD.Print, targetOffset.Dot, (station.GlobalPosition - station.Arm1InlineStart.GlobalPosition).Dot, (station.Arm1HomeTcp.GlobalPosition - baseGlobal).Length` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryBuildArm1StationPath@L2862` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 由关节角和连杆长度重建 TCP，用于显示或残差校验。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2996-3007 | `private bool TryBuildArm1CanonicalActionZeroPose( / TransferStationNode station, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3008-3013 | `radialDirection.LengthSquared() <= 0.000001f) / error = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3015-3026 | `motionDirection = motionDirection.Normalized(); / radialDirection = radialDirection.Normalized(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 3027-3029 | `_arm1CanonicalActionZero.Joints.Theta1 + joint2Rotation, / _arm1CanonicalActionZero.Joints.Theta2, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 3031-3039 | `if (_arm1ActionZeroSolution.BendSign != / PlanarArmKinematics.PhysicalBendSign(pose.Theta2)) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3041-3052 | `PlanarArmGeometry geometry = / _arm1ActionZeroSolution.Geometry; / …` | [代码事实] 检查条件并选择失败或分支路径；执行正运动学或残差复核；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3053-3057 | `$"canonical action zero by {tcpError:F3}px; expected " + / $"{FormatVector(expectedTcp)}, marker " + / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3059-3070 | `if (DebugStationParameters) / Vector2 sideTangent = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3072-3074 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool TryGetArm1MoverForSample( TransferStationNode source, TransferStationNode target, float normalizedT, out Vector2 moverGlobal, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryGetArm1MoverForSample` |
| 行号 | `TransferMaskDemoController.cs:L3076-L3119` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationNode source`<br>`TransferStationNode target`<br>`float normalizedT`<br>`out Vector2 moverGlobal`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `moverGlobal, error` |
| 调用的方法 | [代码事实] `.StationId.ToString, ValidateArm1BaseCalibrationUnchanged, _arm1BaseAxis.TryResolveDock, _arm1BaseAxis.TryInterpolate, Ease` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryGetBaseGlobalForSample@L2274, TransferMaskDemoController.ApplyEdgePose@L2612` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 约束 Arm1 的 P 关节只在 DockA-DockB 标定轴上移动。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3076-3087 | `private bool TryGetArm1MoverForSample( / TransferStationNode source, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3088-3090 | `$"{target?.StationId.ToString() ?? "<null>"} requires both station dock mappings."; / return false;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 3092-3103 | `if (!ValidateArm1BaseCalibrationUnchanged(out error)) / return false; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3104-3111 | `if (!_arm1BaseAxis.TryResolveDock( / target.Arm1BaseAnchor.GlobalPosition, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3113-3119 | `return _arm1BaseAxis.TryInterpolate( / sourceDock, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool ValidateArm1BaseCalibrationUnchanged(out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateArm1BaseCalibrationUnchanged` |
| 行号 | `TransferMaskDemoController.cs:L3121-L3144` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `error` |
| 调用的方法 | [代码事实] `_arm1BaseAxis.MatchesCalibration, FormatVector` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryGetArm1MoverAtStationDock@L2697, TransferMaskDemoController.TryGetArm1MoverForSample@L3076, TransferMaskDemoController.TryWriteArm1BasePosition@L3146` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 约束 Arm1 的 P 关节只在 DockA-DockB 标定轴上移动。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3121-3127 | `private bool ValidateArm1BaseCalibrationUnchanged(out string error) / if (Arm1DockA == null \|\| Arm1DockB == null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3129-3140 | `if (!_arm1BaseAxis.MatchesCalibration( / Arm1DockA.GlobalPosition, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3142-3144 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool TryWriteArm1BasePosition(Vector2 requestedMoverGlobal, string context)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryWriteArm1BasePosition` |
| 行号 | `TransferMaskDemoController.cs:L3146-L3161` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `Vector2 requestedMoverGlobal`<br>`string context` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `Arm1BaseMover.GlobalPosition` |
| 调用的方法 | [代码事实] `ValidateArm1BaseCalibrationUnchanged, StopForArm1BaseError, _arm1BaseAxis.TryConstrain` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.ApplyArm1StationPathSample@L1916, TransferMaskDemoController.ApplyArm1JointPose@L2010, TransferMaskDemoController.ApplyEdgePose@L2612` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3146-3149 | `private bool TryWriteArm1BasePosition(Vector2 requestedMoverGlobal, string context) / if (!ValidateArm1BaseCalibrationUnchanged(out string calibratio…` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3151-3157 | `if (!_arm1BaseAxis.TryConstrain( / requestedMoverGlobal, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3159-3161 | `Arm1BaseMover.GlobalPosition = safeMoverGlobal; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool StopForArm1BaseError(string context, string detail)`

| 项目 | 内容 |
|---|---|
| 方法名 | `StopForArm1BaseError` |
| 行号 | `TransferMaskDemoController.cs:L3163-L3175` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `string context`<br>`string detail` |
| 主要作用 | [代码事实] 实现 `StopForArm1BaseError` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `_running` |
| 调用的方法 | [代码事实] `ReportError, .StationId.ToString, FormatVector` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.ApplyWaitingPose@L1326, TransferMaskDemoController.ApplyEdgePose@L2612, TransferMaskDemoController.TryWriteArm1BasePosition@L3146` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 约束 Arm1 的 P 关节只在 DockA-DockB 标定轴上移动。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3163-3174 | `private bool StopForArm1BaseError(string context, string detail) / _running = false; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 3175-3175 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private bool TrySolvePose( RobotRig rig, Vector2 baseGlobal, Vector2 targetGlobal, Vector2 toolDirection, bool allowProjection, out float theta1, out float theta2, out float theta3, out float residual, int preferredBendSign = 0)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TrySolvePose` |
| 行号 | `TransferMaskDemoController.cs:L3177-L3260` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `RobotRig rig`<br>`Vector2 baseGlobal`<br>`Vector2 targetGlobal`<br>`Vector2 toolDirection`<br>`bool allowProjection`<br>`out float theta1`<br>`out float theta2`<br>`out float theta3`<br>`out float residual`<br>`int preferredBendSign = 0` |
| 主要作用 | [代码事实] 尝试求解运动学或约束方程，并以布尔值与错误文本报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `theta1, theta2, theta3, residual, distance, toWrist, sign, bestScore, turn` |
| 调用的方法 | [代码事实] `toolDirection.LengthSquared, toolDirection.Normalized, toolDir.Angle, Rotate, ToolLocalOffset, toWrist.Length, Mathf.Max, Mathf.Abs, toWrist.LengthSquared, Mathf.Clamp, toWrist.Normalized, Mathf.Acos, toWrist.Angle, Mathf.Atan2, Mathf.Sin, Mathf.Cos, UnwrapNear, ComputeEndEffectorPosition, actual.DistanceTo, float.IsFinite` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ValidatePathSamples@L1215, TransferMaskDemoController.ApplyArm2PolarPose@L2344, TransferMaskDemoController.ApplyEdgePose@L2612` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3177-3188 | `private bool TrySolvePose( / RobotRig rig, / …` | [代码事实] 执行逆运动学/可达性求解；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3189-3192 | `theta1 = rig.J2; / theta2 = rig.J3; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 3194-3202 | `Vector2 toolDir = toolDirection.LengthSquared() > 0.000001f / ? toolDirection.Normalized() / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3204-3207 | `if (distance > maxReach \|\| distance < minReach) / if (!allowProjection \|\| toWrist.LengthSquared() <= 0.000001f) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3209-3211 | `distance = Mathf.Clamp(distance, minReach, maxReach); / toWrist = toWrist.Normalized() * distance;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 3213-3218 | `float cosBend = / (distance * distance - Link1Length * Link1Length - Link2Length * Link2Length) / / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 3220-3223 | `for (int sign = -1; sign <= 1; sign += 2) / if (preferredBendSign != 0 && sign != preferredBendSign) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3225-3236 | `int minimumTurn = preferredBendSign == 0 ? -1 : 0; / int maximumTurn = preferredBendSign == 0 ? 1 : 0; / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 3237-3242 | `: bend; / float j4 = UnwrapNear(rig.J4, toolAngle - j2 - j3); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 3244-3252 | `if (score >= bestScore) / continue; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3254-3260 | `Vector2 actual = ComputeEndEffectorPosition(rig, theta1, theta2, theta3, baseGlobal); / residual = actual.DistanceTo(targetGlobal); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

### `private Vector2 ComputeEndEffectorPosition( RobotRig rig, float j2, float j3, float j4, Vector2 baseGlobal)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ComputeEndEffectorPosition` |
| 行号 | `TransferMaskDemoController.cs:L3262-L3273` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `Vector2` |
| 参数 | `RobotRig rig`<br>`float j2`<br>`float j3`<br>`float j4`<br>`Vector2 baseGlobal` |
| 主要作用 | [代码事实] 实现 `ComputeEndEffectorPosition` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `AngleToVector, Rotate, ToolLocalOffset` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ApplyArm2PolarPose@L2344, TransferMaskDemoController.TrySolvePose@L3177, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.FindOptimizedRadialExtensionParameter@L1596, ProceduralTransferController.ValidateInlineJunctionKinematics@L2044, ProceduralTransferController.EstimateRadialJointPathLength@L2185, ProceduralTransferController.FindRadialExtensionParameter@L3029, ProceduralTransferController.SegmentPosition@L3123` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3262-3273 | `private Vector2 ComputeEndEffectorPosition( / RobotRig rig, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private Vector2 ToolLocalOffset(RobotRig rig)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ToolLocalOffset` |
| 行号 | `TransferMaskDemoController.cs:L3275-L3278` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `Vector2` |
| 参数 | `RobotRig rig` |
| 主要作用 | [代码事实] 在坐标、角度或表示形式之间转换。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ApplyArm1StationPathSample@L1916, TransferMaskDemoController.ValidateArm2ActionZeroPose@L2560, TransferMaskDemoController.TrySolvePose@L3177, TransferMaskDemoController.ComputeEndEffectorPosition@L3262, ProceduralTransferController.TryEvaluateUnclampedReachability@L1934, ProceduralTransferController.SelectBendPreferenceForHome@L2570, ProceduralTransferController.SolveIk@L2739, ProceduralTransferController.MaxEndReach@L2974, ProceduralTransferController.MaxRetractRadius@L2980, ProceduralTransferController.SmoothRadialTargetRadius@L2986, ProceduralTransferController.ComputeEndEffectorPosition@L3021` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3275-3278 | `private Vector2 ToolLocalOffset(RobotRig rig) / return rig.EndEffector.Position + PickupLocalOffset;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static Vector2 ToolDirectionForSample( Vector2 baseGlobal, Vector2 tcpGlobal, Vector2 fallback)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ToolDirectionForSample` |
| 行号 | `TransferMaskDemoController.cs:L3280-L3289` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `Vector2 baseGlobal`<br>`Vector2 tcpGlobal`<br>`Vector2 fallback` |
| 主要作用 | [代码事实] 在坐标、角度或表示形式之间转换。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `radial.LengthSquared, radial.Normalized, fallback.Normalized` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidatePathSamples@L1215, TransferMaskDemoController.ApplyEdgePose@L2612` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3280-3289 | `private static Vector2 ToolDirectionForSample( / Vector2 baseGlobal, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private Vector2 PickupGlobalPosition(RobotRig rig)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PickupGlobalPosition` |
| 行号 | `TransferMaskDemoController.cs:L3291-L3295` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `Vector2` |
| 参数 | `RobotRig rig` |
| 主要作用 | [代码事实] 实现 `PickupGlobalPosition` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Rotate` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.StopForArm2MotionError@L2595, TransferMaskDemoController.RefreshWafer@L3323, TransferMaskDemoController.BuildWristSideSnapshot@L3414, ProceduralTransferController.RefreshWafer@L2872, ProceduralTransferHeadlessSmoke._Process@L37` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3291-3295 | `private Vector2 PickupGlobalPosition(RobotRig rig) / return rig.EndEffector.GlobalPosition + / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private static void ApplyJoints(RobotRig rig, float j2, float j3, float j4)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyJoints` |
| 行号 | `TransferMaskDemoController.cs:L3297-L3305` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `RobotRig rig`<br>`float j2`<br>`float j3`<br>`float j4` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `rig.J2, rig.J3, rig.J4, rig.Joint2.Rotation, rig.Joint3.Rotation, rig.Joint4.Rotation` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ApplyArm1StationPathSample@L1916, TransferMaskDemoController.ApplyArm1JointPose@L2010, TransferMaskDemoController.ApplyArm2PolarPose@L2344, TransferMaskDemoController.ApplyEdgePose@L2612, TransferMaskDemoController.NormalizeEquivalentJointTurns@L3314` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3297-3305 | `private static void ApplyJoints(RobotRig rig, float j2, float j3, float j4) / rig.J2 = j2; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static void RestoreRigAngles(RobotRig rig, float j2, float j3, float j4)`

| 项目 | 内容 |
|---|---|
| 方法名 | `RestoreRigAngles` |
| 行号 | `TransferMaskDemoController.cs:L3307-L3312` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `RobotRig rig`<br>`float j2`<br>`float j3`<br>`float j4` |
| 主要作用 | [代码事实] 实现 `RestoreRigAngles` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `rig.J2, rig.J3, rig.J4` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ValidatePathSamples@L1215` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3307-3312 | `private static void RestoreRigAngles(RobotRig rig, float j2, float j3, float j4) / rig.J2 = j2; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static void NormalizeEquivalentJointTurns(RobotRig rig)`

| 项目 | 内容 |
|---|---|
| 方法名 | `NormalizeEquivalentJointTurns` |
| 行号 | `TransferMaskDemoController.cs:L3314-L3321` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `RobotRig rig` |
| 主要作用 | [代码事实] 实现 `NormalizeEquivalentJointTurns` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `ApplyJoints, PlanarArmKinematics.WrapAngle` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.CompleteTransfer@L2194` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3314-3321 | `private static void NormalizeEquivalentJointTurns(RobotRig rig) / ApplyJoints( / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |

### `private void RefreshWafer()`

| 项目 | 内容 |
|---|---|
| 方法名 | `RefreshWafer` |
| 行号 | `TransferMaskDemoController.cs:L3323-L3342` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `RefreshWafer` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Wafer.GlobalPosition, Wafer.GlobalRotation` |
| 调用的方法 | [代码事实] `PickupGlobalPosition` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Process@L297, TransferMaskDemoController.ResetDemo@L477, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.EnterPhase@L2177, ProceduralTransferController._Ready@L441, ProceduralTransferController._Process@L464, ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.StartCycle@L813, ProceduralTransferController.ResetToHome@L830, ProceduralTransferController.MoveToCenterLine@L846, ProceduralTransferController.ApplyPreset@L871, ProceduralTransferController.SetStationFromOffset@L889` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3323-3330 | `private void RefreshWafer() / if (_waferCarrier == TransferArmId.Arm1) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3332-3337 | `if (_waferCarrier == TransferArmId.Arm2) / Wafer.GlobalPosition = PickupGlobalPosition(_arm2); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3339-3342 | `TransferStationNode station = _stations[_waferStation]; / Wafer.GlobalPosition = station.GlobalPosition; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private float ArrivalProgress()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ArrivalProgress` |
| 行号 | `TransferMaskDemoController.cs:L3344-L3383` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `ArrivalProgress` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `extendPick, retractPick, transfer, extendPlace` |
| 调用的方法 | [代码事实] `ScaledDuration, Arm1LocalMotionDuration, Arm1ActionZeroTransferDuration, Mathf.Min, Mathf.Clamp` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.EmitProgress@L3385` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3344-3355 | `private float ArrivalProgress() / float extendPick = ScaledDuration(ExtendToPickDuration); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3356-3363 | `transfer = Arm1ActionZeroTransferDuration( / _arm1TransferMotion); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3365-3376 | `float elapsed = _phase switch / TransferExecutionPhase.ExtendToPick => / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3377-3380 | `TransferExecutionPhase.PlaceDwell or TransferExecutionPhase.RetractFromPlace => / total, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 3382-3383 | `return Mathf.Clamp(elapsed / total, 0f, 1f);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private void EmitProgress()`

| 项目 | 内容 |
|---|---|
| 方法名 | `EmitProgress` |
| 行号 | `TransferMaskDemoController.cs:L3385-L3412` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `EmitProgress` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `_progressStates.ToArray, ArrivalProgress, BuildWristSideSnapshot, .Invoke` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Ready@L252, TransferMaskDemoController._Process@L297, TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.RunNext@L411, TransferMaskDemoController.Pause@L445, TransferMaskDemoController.Resume@L454, TransferMaskDemoController.SetContinuousEnabled@L463, TransferMaskDemoController.ResetDemo@L477` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3385-3388 | `private void EmitProgress() / if (_route == null) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3390-3401 | `StationProgressState[] states = _progressStates.ToArray(); / bool canRun = _configurationValid && _routeAligned && _phase == TransferExecutionPhase.I…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 3402-3412 | `canRun, / ContinuousEnabled, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private TransferWristSideSnapshot BuildWristSideSnapshot( RobotRig rig, TransferActionZeroSolution actionZero)`

| 项目 | 内容 |
|---|---|
| 方法名 | `BuildWristSideSnapshot` |
| 行号 | `TransferMaskDemoController.cs:L3414-L3465` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `TransferWristSideSnapshot` |
| 参数 | `RobotRig rig`<br>`TransferActionZeroSolution actionZero` |
| 主要作用 | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `TransferWristSideSnapshot` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `AngleToVector, TransferWristTopologyGuard.TryEvaluate, PickupGlobalPosition, Mathf.Max` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.EmitProgress@L3385` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3414-3425 | `private TransferWristSideSnapshot BuildWristSideSnapshot( / RobotRig rig, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3426-3429 | `0, / float.NaN, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 3431-3442 | `Vector2 toolDirection = / AngleToVector(rig.EndEffector.GlobalRotation); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3443-3450 | `return new TransferWristSideSnapshot( / rig.Id, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 3452-3463 | `int sideSign = metrics.Region switch / TransferWristTopologyRegion.Rear => -1, / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3464-3465 | `metrics.SignedWristDistance);` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void ReportError(string message)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ReportError` |
| 行号 | `TransferMaskDemoController.cs:L3467-L3471` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `string message` |
| 主要作用 | [代码事实] 实现 `ReportError` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_diagnostic` |
| 调用的方法 | [代码事实] `GD.PrintErr` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Ready@L252, TransferMaskDemoController._Process@L297, TransferMaskDemoController.SelectRoute@L368, TransferMaskDemoController.RunNext@L411, TransferMaskDemoController.DiscoverSceneData@L623, TransferMaskDemoController.StartNextTransfer@L1382, TransferMaskDemoController.TickArm1LocalMotion@L1725, TransferMaskDemoController.TickArm1ConstrainedActionZeroTransfer@L1819, TransferMaskDemoController.ApplyArm1StationPathSample@L1916, TransferMaskDemoController.ApplyArm1JointPose@L2010, TransferMaskDemoController.ResetProgressForNextCycle@L2221, TransferMaskDemoController.StopForArm2MotionError@L2595, TransferMaskDemoController.ApplyEdgePose@L2612, TransferMaskDemoController.StopForArm1BaseError@L3163` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3467-3471 | `private void ReportError(string message) / _diagnostic = message; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private float ScaledDuration(float configuredDuration)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ScaledDuration` |
| 行号 | `TransferMaskDemoController.cs:L3473-L3478` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `float configuredDuration` |
| 主要作用 | [代码事实] 实现 `ScaledDuration` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Max` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L1869, TransferMaskDemoController.LegacyArm1ActionZeroTransferDuration@L2100, TransferMaskDemoController.TickArm2PolarMotion@L2147, TransferMaskDemoController.ArrivalProgress@L3344` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3473-3478 | `private float ScaledDuration(float configuredDuration) / return Mathf.Max(0.001f, configuredDuration) * / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static float Ease(float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Ease` |
| 行号 | `TransferMaskDemoController.cs:L3480-L3484` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `float t` |
| 主要作用 | [代码事实] 实现 `Ease` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `t` |
| 调用的方法 | [代码事实] `Mathf.Clamp` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1HomeTransfer@L1767, TransferMaskDemoController.TickArm1ConstrainedActionZeroTransfer@L1819, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L1869, TransferMaskDemoController.TickArm2PolarMotion@L2147, TransferMaskDemoController.TryGetArm1MoverForSample@L3076` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3480-3484 | `private static float Ease(float t) / t = Mathf.Clamp(t, 0f, 1f); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private static Vector2 AngleToVector(float angle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `AngleToVector` |
| 行号 | `TransferMaskDemoController.cs:L3486-L3489` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `float angle` |
| 主要作用 | [代码事实] 实现 `AngleToVector` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Cos, Mathf.Sin` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ComputeEndEffectorPosition@L3262, TransferMaskDemoController.BuildWristSideSnapshot@L3414, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.SearchInlinePlannerCandidates@L1333, ProceduralTransferController.ApplyPose@L2711, ProceduralTransferController.ComputeEndEffectorPosition@L3021` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3486-3489 | `private static Vector2 AngleToVector(float angle) / return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static Vector2 Rotate(Vector2 vector, float angle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Rotate` |
| 行号 | `TransferMaskDemoController.cs:L3491-L3498` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `Vector2 vector`<br>`float angle` |
| 主要作用 | [代码事实] 实现 `Rotate` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Cos, Mathf.Sin` |
| 被谁调用 | [代码事实] `TransferActionZeroConstraint.TryValidate@L33, TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TrySolvePose@L3177, TransferMaskDemoController.ComputeEndEffectorPosition@L3262, TransferMaskDemoController.PickupGlobalPosition@L3291, ProceduralTransferController.DrawPlannerArrow@L699, ProceduralTransferController.TryEvaluateUnclampedReachability@L1934, ProceduralTransferController.SelectBendPreferenceForHome@L2570, ProceduralTransferController.SolveIk@L2739, ProceduralTransferController.PickupGlobalPosition@L3012, ProceduralTransferController.ComputeEndEffectorPosition@L3021, PlanarArmKinematics.Forward@L190, PlanarArmKinematics.Solve@L203, TransferActionZeroResolver.TryResolve@L187, TransferWristTopologyGuard.TryEvaluate@L49` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3491-3498 | `private static Vector2 Rotate(Vector2 vector, float angle) / float cos = Mathf.Cos(angle); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static float WrapAngle(float angle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `WrapAngle` |
| 行号 | `TransferMaskDemoController.cs:L3500-L3507` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `float angle` |
| 主要作用 | [代码事实] 实现 `WrapAngle` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `angle` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.CaptureArm@L207, TransferActionZeroConstraint.TryValidate@L33, TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.TryBuildArm1CanonicalActionZeroPose@L2996, TransferMaskDemoController.NormalizeEquivalentJointTurns@L3314, TransferMaskDemoController.AngleDelta@L3509, TransferMaskDemoController.PrintArm1ActionZeroPlan@L3519, TransferMaskHeadlessSmoke.ValidateIdleArm1ActionZero@L734, ProceduralTransferController.ComputeIkCandidate@L2856, ProceduralTransferController.AngleDelta@L3270, PlanarArmKinematics.UnwrapNear@L414, TransferActionZeroResolver.TryResolve@L187` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3500-3507 | `private static float WrapAngle(float angle) / while (angle <= -Mathf.Pi) / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |

### `private static float AngleDelta(float from, float to)`

| 项目 | 内容 |
|---|---|
| 方法名 | `AngleDelta` |
| 行号 | `TransferMaskDemoController.cs:L3509-L3512` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `float from`<br>`float to` |
| 主要作用 | [代码事实] 实现 `AngleDelta` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `WrapAngle` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ValidatePathSamples@L1215, TransferMaskDemoController.ApplyArm2PolarPose@L2344, TransferMaskDemoController.UnwrapNear@L3514, ProceduralInlinePlannerBaselineProbe.Evaluate@L69, JointPose.DistanceTo@L433, JointPose.UnwrappedNear@L440, ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.AddUniquePlannerAngle@L1786, ProceduralTransferController.ScoreHomeJointPose@L1911, ProceduralTransferController.HomeBendScore@L2602, ProceduralTransferController.UnwrapNear@L3265` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3509-3512 | `private static float AngleDelta(float from, float to) / return WrapAngle(to - from);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |

### `private static float UnwrapNear(float reference, float angle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `UnwrapNear` |
| 行号 | `TransferMaskDemoController.cs:L3514-L3517` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `float reference`<br>`float angle` |
| 主要作用 | [代码事实] 实现 `UnwrapNear` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `AngleDelta` |
| 被谁调用 | [代码事实] `TransferArm1ActionZeroPlan.TryCreate@L51, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634, TransferMaskDemoController.ApplyArm1StationPathSample@L1916, TransferMaskDemoController.TrySolvePose@L3177, ProceduralTransferController.TrySolveContinuousIkWithoutMutation@L1981, ProceduralTransferController.EvaluateContinuousIkCandidate@L2811` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3514-3517 | `private static float UnwrapNear(float reference, float angle) / return reference + AngleDelta(reference, angle);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |

### `private void PrintArm1ActionZeroPlan( TransferArm1ActionZeroPlan plan)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PrintArm1ActionZeroPlan` |
| 行号 | `TransferMaskDemoController.cs:L3519-L3546` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `TransferArm1ActionZeroPlan plan` |
| 主要作用 | [代码事实] 实现 `PrintArm1ActionZeroPlan` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `plan.SourceMover.DistanceTo, Mathf.Max, plan.TargetMover.DistanceTo, GD.Print, FormatVector, Mathf.RadToDeg, PlanarArmKinematics.PhysicalBendSign, Mathf.Abs, PlanarArmKinematics.WrapAngle` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1634` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3519-3530 | `private void PrintArm1ActionZeroPlan( / TransferArm1ActionZeroPlan plan) / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 3531-3542 | `: "B"; / GD.Print( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 3543-3546 | `$"baseDistance={plan.BaseDistance:F2}px, " + / $"J2Travel={Mathf.RadToDeg(plan.Joint2Travel):F2}deg, " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static float Cross(Vector2 a, Vector2 b)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Cross` |
| 行号 | `TransferMaskDemoController.cs:L3548-L3551` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `Vector2 a`<br>`Vector2 b` |
| 主要作用 | [代码事实] 实现 `Cross` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferActionZeroConstraint.TryValidate@L33, TransferMaskDemoController.TryBuildArm1CanonicalActionZeroPose@L2996, TransferStationMotionPlanner.TryBuild@L303, ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProceduralInlinePlannerValidation.Curvature@L614, ProceduralInlinePlannerValidation.SegmentsIntersectStrict@L638, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.TryIntersectPlanningLines@L1635, ProceduralTransferController.PreferredBendSignForStation@L1858, ProceduralTransferController.TryScoreG2Transition@L2397, ProceduralTransferController.SegmentsIntersectStrict@L2490, ProceduralTransferController.UpdateBendPreference@L2554` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3548-3551 | `private static float Cross(Vector2 a, Vector2 b) / return a.X * b.Y - a.Y * b.X;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static string FormatJoints(PlanarJointPose pose)`

| 项目 | 内容 |
|---|---|
| 方法名 | `FormatJoints` |
| 行号 | `TransferMaskDemoController.cs:L3553-L3559` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `string` |
| 参数 | `PlanarJointPose pose` |
| 主要作用 | [代码事实] 实现 `FormatJoints` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.RadToDeg` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryBuildArm1StationPath@L2862` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3553-3559 | `private static string FormatJoints(PlanarJointPose pose) / return / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static string FormatVector(Vector2 value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `FormatVector` |
| 行号 | `TransferMaskDemoController.cs:L3561-L3564` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `string` |
| 参数 | `Vector2 value` |
| 主要作用 | [代码事实] 实现 `FormatVector` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateConfiguration@L647, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1035, TransferMaskDemoController.ValidatePathSamples@L1215, TransferMaskDemoController.ApplyArm1StationPathSample@L1916, TransferMaskDemoController.ApplyArm2PolarPose@L2344, TransferMaskDemoController.TryValidateArm2WristTopology@L2516, TransferMaskDemoController.StopForArm2MotionError@L2595, TransferMaskDemoController.TryBuildArm1Pose@L2760, TransferMaskDemoController.TryBuildArm1StationPath@L2862, TransferMaskDemoController.TryBuildArm1CanonicalActionZeroPose@L2996, TransferMaskDemoController.ValidateArm1BaseCalibrationUnchanged@L3121, TransferMaskDemoController.StopForArm1BaseError@L3163, TransferMaskDemoController.PrintArm1ActionZeroPlan@L3519, ProceduralTransferController.PrintSelectedPlannerDiagnostics@L2225, ProceduralTransferController.BuildG2BezierControls@L2262` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3561-3564 | `private static string FormatVector(Vector2 value) / return $"({value.X:F2}, {value.Y:F2})";` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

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
