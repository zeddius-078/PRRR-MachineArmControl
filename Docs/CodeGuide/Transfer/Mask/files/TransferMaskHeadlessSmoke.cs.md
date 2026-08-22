# TransferMaskHeadlessSmoke.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Mask/TransferMaskHeadlessSmoke.cs`。

## 1. 一句话作用

[代码事实] 以无界面方式执行 Mask Demo 的初始化或完整循环，验证关键运行入口和约束。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Mask/TransferMaskHeadlessSmoke.cs`。
- [代码事实] 物理行数：836；语法树行数：837。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：诊断与验证层。

## 3. 该文件解决什么问题

[代码事实] 以无界面方式执行 Mask Demo 的初始化或完整循环，验证关键运行入口和约束。
[工程推断] 它提供可重复证据，但验证范围受测试入口和断言限制，不能替代全部视觉或硬件验证。

## 4. using 与命名空间

- [代码事实] 显式命名空间：`(global)`。
- [代码事实] 文件没有 `namespace` 声明，因此类型位于 C# 全局命名空间；不能依据目录名虚构命名空间。

| 行 | using | 用途 | 静态检查 |
|---:|---|---|---|
| 1 | `using Godot;` | [代码事实] 使用 Godot 节点、Resource、Vector2、Mathf、Signal 和场景 API。 | 语法文本中检测到相关标识符 |
| 2 | `using System;` | [代码事实] 使用 .NET 基础类型、数学、字符串或异常 API。 | [待确认] 简单文本检查未确认使用；编译器语义检查为准 |

## 5. 定义的类型

| 类型 | 种类 | 修饰符 | 基类/接口 | 行号 | 主要职责 |
|---|---|---|---|---:|---|
| `TransferMaskHeadlessSmoke` | class | `public, partial` | `Node` | 4-836 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| `SmokeStage` | enum | `private` | 无显式基类/接口 | 9-17 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |

### `TransferMaskHeadlessSmoke`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferMaskHeadlessSmoke` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskHeadlessSmoke.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | `Node` |
| partial | 是 |
| Godot 节点类型 | `Node`，参与场景树生命周期 |
| 生命周期 | 覆写 `_Ready()`、`_Process()` |
| 主要职责 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| 创建方式 | [场景事实] 通常由 `.tscn` 实例化，或由脚本运行时创建 |
| 保存运行状态 | [代码事实] 声明 37 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 依赖场景树或 NodePath，宜用 Godot headless/场景契约测试 |

### `SmokeStage`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `SmokeStage` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskHeadlessSmoke.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 没有字段/属性状态 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

#### 枚举成员

[代码事实] `SmokeStage` 表示 有限的离散配置或结果集合。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `ShuttleOutbound` | 按声明顺序 | [代码事实] `SmokeStage` 中名为 `ShuttleOutbound` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskHeadlessSmoke.cs:L74`；进入/离开条件由这些分支决定。 |
| `ShuttleReturnReset` | 按声明顺序 | [代码事实] `SmokeStage` 中名为 `ShuttleReturnReset` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskHeadlessSmoke.cs:L138`；进入/离开条件由这些分支决定。 |
| `FullCycle` | 按声明顺序 | [代码事实] `SmokeStage` 中名为 `FullCycle` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskHeadlessSmoke.cs:L141`；进入/离开条件由这些分支决定。 |
| `ContinuousRestart` | 按声明顺序 | [代码事实] `SmokeStage` 中名为 `ContinuousRestart` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskHeadlessSmoke.cs:L144`；进入/离开条件由这些分支决定。 |
| `GlobalDefaultReturn` | 按声明顺序 | [代码事实] `SmokeStage` 中名为 `GlobalDefaultReturn` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskHeadlessSmoke.cs:L147`；进入/离开条件由这些分支决定。 |
| `Complete` | 按声明顺序 | [代码事实] `SmokeStage` 中名为 `Complete` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskHeadlessSmoke.cs:L344`；进入/离开条件由这些分支决定。 |

## 6. 继承、组合和引用关系

- [代码事实] `TransferMaskHeadlessSmoke` 继承或实现 `Node`。
- [代码事实] `SmokeStage` 没有显式基类或接口。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`TransferMaskDemoController`、`TransferProgressSnapshot`。
- [代码事实] 方法中显式创建：`PlanarJointPose`。
- [工程推断] 此文件通过参数、返回值或字段与主控制器协作；组合关系与继承关系需要分开理解。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `AutomaticCyclesToRun` | `int` | `property` / `public`<br>`[Export(PropertyHint.Range, "1,20,1")]` | `10` | [代码事实] 由 Godot Inspector 配置的 `AutomaticCyclesToRun`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskHeadlessSmoke.TickContinuousRestart@L253, TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `_controller` | `TransferMaskDemoController` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke._Ready@L56, TransferMaskHeadlessSmoke._ExitTree@L77, TransferMaskHeadlessSmoke._Process@L83, TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, Transfer…` | `TransferMaskHeadlessSmoke._Ready@L56` | 节点或对象实例运行期 |
| `_snapshot` | `TransferProgressSnapshot` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke._Process@L83, TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickShuttleReturnReset@L199, TransferMaskHeadlessSmoke.TickFu…` | `TransferMaskHeadlessSmoke.OnProgressChanged@L824` | 节点或对象实例运行期 |
| `_stage` | `SmokeStage` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke._Ready@L56, TransferMaskHeadlessSmoke._Process@L83, TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickShuttleReturnReset@…` | `TransferMaskHeadlessSmoke._Ready@L56, TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickShuttleReturnReset@L199, TransferMaskHeadlessSmoke.TickFull…` | 节点或对象实例运行期 |
| `_pauseFrames` | `int` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282` | `TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282` | 节点或对象实例运行期 |
| `_pauseStarted` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickShuttleOutbound@L153` | `TransferMaskHeadlessSmoke.TickShuttleOutbound@L153` | 节点或对象实例运行期 |
| `_pausedBase` | `Vector2` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282` | `TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282` | 节点或对象实例运行期 |
| `_pausedJoints` | `PlanarJointPose` | `field` / `private` | 未显式初始化 | [代码事实] 缓存关节节点或连续角度状态，避免 IK 分支和角度环绕跳变。 | `TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282` | `TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282` | 节点或对象实例运行期 |
| `_fullCycleCompletedLegs` | `int` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickShuttleReturnReset@L199, TransferMaskHeadlessSmoke.TickFullCycle@L223` | `TransferMaskHeadlessSmoke.TickShuttleReturnReset@L199, TransferMaskHeadlessSmoke.TickFullCycle@L223` | 节点或对象实例运行期 |
| `_frames` | `int` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke._Process@L83, TransferMaskHeadlessSmoke.TrackArm1Continuity@L432` | `TransferMaskHeadlessSmoke._Process@L83` | 节点或对象实例运行期 |
| `_suppressDiagnostics` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.StartRoute@L363, TransferMaskHeadlessSmoke.OnProgressChanged@L824` | `TransferMaskHeadlessSmoke.StartRoute@L363` | 节点或对象实例运行期 |
| `_jointTrackingReady` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 缓存关节节点或连续角度状态，避免 IK 分支和角度环绕跳变。 | `TransferMaskHeadlessSmoke.TickShuttleReturnReset@L199, TransferMaskHeadlessSmoke.StartRoute@L363, TransferMaskHeadlessSmoke.TrackArm1Continuity@L432` | `TransferMaskHeadlessSmoke.TickShuttleReturnReset@L199, TransferMaskHeadlessSmoke.StartRoute@L363, TransferMaskHeadlessSmoke.TrackArm1Continuity@L432` | 节点或对象实例运行期 |
| `_previousJoints` | `PlanarJointPose` | `field` / `private` | 未显式初始化 | [代码事实] 缓存关节节点或连续角度状态，避免 IK 分支和角度环绕跳变。 | `TransferMaskHeadlessSmoke.TrackArm1Continuity@L432` | `TransferMaskHeadlessSmoke.TrackArm1Continuity@L432` | 节点或对象实例运行期 |
| `_previousBase` | `Vector2` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TrackArm1Continuity@L432` | `TransferMaskHeadlessSmoke.TrackArm1Continuity@L432` | 节点或对象实例运行期 |
| `_maximumJointStepDegrees` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 缓存关节节点或连续角度状态，避免 IK 分支和角度环绕跳变。 | `TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282, TransferMaskHeadlessSmoke.TrackArm1Continuity@L432` | `TransferMaskHeadlessSmoke.TrackArm1Continuity@L432` | 节点或对象实例运行期 |
| `_maximumBaseStep` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282, TransferMaskHeadlessSmoke.TrackArm1Continuity@L432` | `TransferMaskHeadlessSmoke.TrackArm1Continuity@L432` | 节点或对象实例运行期 |
| `_automaticCycleRunning` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickFullCycle@L223, TransferMaskHeadlessSmoke.TickContinuousRestart@L253` | `TransferMaskHeadlessSmoke.TickFullCycle@L223, TransferMaskHeadlessSmoke.TickContinuousRestart@L253` | 节点或对象实例运行期 |
| `_automaticCyclesCompleted` | `int` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickFullCycle@L223, TransferMaskHeadlessSmoke.TickContinuousRestart@L253` | `TransferMaskHeadlessSmoke.TickFullCycle@L223, TransferMaskHeadlessSmoke.TickContinuousRestart@L253` | 节点或对象实例运行期 |
| `_simulationTime` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 保存阶段或动画累计时间，用于时间参数化。 | `TransferMaskHeadlessSmoke._Process@L83, TransferMaskHeadlessSmoke.TickShuttleOutbound@L153` | `TransferMaskHeadlessSmoke._Process@L83` | 节点或对象实例运行期 |
| `_shuttleHomeTransferStart` | `float` | `field` / `private` | `-1f` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickShuttleOutbound@L153` | `TransferMaskHeadlessSmoke.TickShuttleOutbound@L153` | 节点或对象实例运行期 |
| `_shuttleOutboundComplete` | `float` | `field` / `private` | `-1f` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickShuttleOutbound@L153` | `TransferMaskHeadlessSmoke.TickShuttleOutbound@L153` | 节点或对象实例运行期 |
| `_arm2PolarTrackingReady` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.ValidateArm2PolarMotionInterlock@L562` | `TransferMaskHeadlessSmoke.ValidateArm2PolarMotionInterlock@L562` | 节点或对象实例运行期 |
| `_previousArm2TcpOffset` | `Vector2` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.ValidateArm2PolarMotionInterlock@L562` | `TransferMaskHeadlessSmoke.ValidateArm2PolarMotionInterlock@L562` | 节点或对象实例运行期 |
| `_arm2ActionZeroBendDegrees` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282, TransferMaskHeadlessSmoke.ValidateInitialArm2ActionZero@L611` | `TransferMaskHeadlessSmoke.ValidateInitialArm2ActionZero@L611` | 节点或对象实例运行期 |
| `_arm1ActionZeroBendDegrees` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282, TransferMaskHeadlessSmoke.ValidateIdleArm1ActionZero@L734` | `TransferMaskHeadlessSmoke.ValidateIdleArm1ActionZero@L734` | 节点或对象实例运行期 |
| `_globalDefaultReturnObserved` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282, TransferMaskHeadlessSmoke.ValidateIdleArm1ActionZero@L734` | `TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282` | 节点或对象实例运行期 |
| `_globalDefaultPauseStarted` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282` | `TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282` | 节点或对象实例运行期 |
| `_arm1HomeTransferTracking` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | `TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | 节点或对象实例运行期 |
| `_arm1HomeTransferStart` | `PlanarJointPose` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | `TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | 节点或对象实例运行期 |
| `_maximumHomeTransferJ3DeltaDegrees` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | `TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | 节点或对象实例运行期 |
| `_maximumHomeTransferJ4DeltaDegrees` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | `TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | 节点或对象实例运行期 |
| `_maximumObservedHomeTransferJ3DeltaDegrees` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282, TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | `TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | 节点或对象实例运行期 |
| `_maximumObservedHomeTransferJ4DeltaDegrees` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282, TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | `TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | 节点或对象实例运行期 |
| `_ebToS03MaximumJ3DeltaDegrees` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282, TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | `TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | 节点或对象实例运行期 |
| `_ebToS03MaximumJ4DeltaDegrees` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282, TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | `TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | 节点或对象实例运行期 |
| `_validatedArm1HomeTransfers` | `int` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282, TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | `TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | 节点或对象实例运行期 |
| `_ebToS03Observed` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282, TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | `TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` | 节点或对象实例运行期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public override void _Ready()` | 56-75 | `public` / instance | `void` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| `public override void _ExitTree()` | 77-81 | `public` / instance | `void` | [代码事实] 实现 `_ExitTree` 对应的局部计算、状态转换或辅助操作。 |
| `public override void _Process(double delta)` | 83-151 | `public` / instance | `void` | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 |
| `private void TickShuttleOutbound()` | 153-197 | `private` / instance | `void` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| `private void TickShuttleReturnReset()` | 199-221 | `private` / instance | `void` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| `private void TickFullCycle()` | 223-251 | `private` / instance | `void` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| `private void TickContinuousRestart()` | 253-280 | `private` / instance | `void` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| `private void TickGlobalDefaultReturn()` | 282-361 | `private` / instance | `void` | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| `private void StartRoute(TransferRouteKind kind)` | 363-393 | `private` / instance | `void` | [代码事实] 实现 `StartRoute` 对应的局部计算、状态转换或辅助操作。 |
| `private bool ValidateArm1BaseOnAxis(out string error)` | 395-422 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private PlanarJointPose CurrentArm1Joints()` | 424-430 | `private` / instance | `PlanarJointPose` | [代码事实] 实现 `CurrentArm1Joints` 对应的局部计算、状态转换或辅助操作。 |
| `private bool TrackArm1Continuity(out string error)` | 432-486 | `private` / instance | `bool` | [代码事实] 实现 `TrackArm1Continuity` 对应的局部计算、状态转换或辅助操作。 |
| `private bool ValidateArm1ConstrainedHomeTransfer(out string error)` | 488-560 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool ValidateArm2PolarMotionInterlock(out string error)` | 562-609 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool ValidateInitialArm2ActionZero(out string error)` | 611-669 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool ValidateParkedMaskPose(out string error)` | 671-732 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private bool ValidateIdleArm1ActionZero(out string error)` | 734-815 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private static bool JointPoseEqual(PlanarJointPose a, PlanarJointPose b)` | 817-822 | `private` / static | `bool` | [代码事实] 实现 `JointPoseEqual` 对应的局部计算、状态转换或辅助操作。 |
| `private void OnProgressChanged(TransferProgressSnapshot snapshot)` | 824-829 | `private` / instance | `void` | [代码事实] 响应 Signal、按钮或状态变化回调并更新控制状态。 |
| `private void Fail(string message)` | 831-835 | `private` / instance | `void` | [代码事实] 实现 `Fail` 对应的局部计算、状态转换或辅助操作。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-3 | `using Godot; / using System;` | [代码事实] 引入本块所需命名空间。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 4-5 | `public partial class TransferMaskHeadlessSmoke : Node` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 6-6 | `[Export(PropertyHint.Range, "1,20,1")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 7-8 | `public int AutomaticCyclesToRun { get; set; } = 10;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 9-18 | `private enum SmokeStage / ShuttleOutbound, / …` | [代码事实] 声明类型或离散状态域。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 19-19 | `private TransferMaskDemoController _controller;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 20-20 | `private TransferProgressSnapshot _snapshot;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 21-21 | `private SmokeStage _stage;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 22-22 | `private int _pauseFrames;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 23-23 | `private bool _pauseStarted;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 24-24 | `private Vector2 _pausedBase;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 25-25 | `private PlanarJointPose _pausedJoints;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 26-26 | `private int _fullCycleCompletedLegs;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 27-27 | `private int _frames;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 28-28 | `private bool _suppressDiagnostics;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 29-29 | `private bool _jointTrackingReady;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 30-30 | `private PlanarJointPose _previousJoints;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 31-31 | `private Vector2 _previousBase;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 32-32 | `private float _maximumJointStepDegrees;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 33-33 | `private float _maximumBaseStep;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 34-34 | `private bool _automaticCycleRunning;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 35-35 | `private int _automaticCyclesCompleted;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 36-36 | `private float _simulationTime;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 37-37 | `private float _shuttleHomeTransferStart = -1f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 38-38 | `private float _shuttleOutboundComplete = -1f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 39-39 | `private bool _arm2PolarTrackingReady;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 40-40 | `private Vector2 _previousArm2TcpOffset;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 41-41 | `private float _arm2ActionZeroBendDegrees;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 42-42 | `private float _arm1ActionZeroBendDegrees;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 43-43 | `private bool _globalDefaultReturnObserved;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 44-44 | `private bool _globalDefaultPauseStarted;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 45-45 | `private bool _arm1HomeTransferTracking;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 46-46 | `private PlanarJointPose _arm1HomeTransferStart;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 47-47 | `private float _maximumHomeTransferJ3DeltaDegrees;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 48-48 | `private float _maximumHomeTransferJ4DeltaDegrees;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 49-49 | `private float _maximumObservedHomeTransferJ3DeltaDegrees;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 50-50 | `private float _maximumObservedHomeTransferJ4DeltaDegrees;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 51-51 | `private float _ebToS03MaximumJ3DeltaDegrees;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 52-52 | `private float _ebToS03MaximumJ4DeltaDegrees;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 53-53 | `private int _validatedArm1HomeTransfers;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 54-55 | `private bool _ebToS03Observed;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public override void _Ready()`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Ready` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L56-L75` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_controller, _controller.ProgressChanged, _stage` |
| 调用的方法 | [代码事实] `GetNodeOrNull<TransferMaskDemoController>, Fail, ValidateInitialArm2ActionZero, _controller.SetContinuousEnabled, StartRoute` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 56-63 | `public override void _Ready() / _controller = GetNodeOrNull<TransferMaskDemoController>("TransferMaskDemo"); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 65-69 | `if (!ValidateInitialArm2ActionZero(out string actionZeroError)) / Fail(actionZeroError); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 71-75 | `_controller.ProgressChanged += OnProgressChanged; / _controller.SetContinuousEnabled(false); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public override void _ExitTree()`

| 项目 | 内容 |
|---|---|
| 方法名 | `_ExitTree` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L77-L81` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `_ExitTree` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_controller.ProgressChanged` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 77-81 | `public override void _ExitTree() / if (_controller != null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `public override void _Process(double delta)`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Process` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L83-L151` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `double delta` |
| 主要作用 | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_simulationTime, _frames` |
| 调用的方法 | [代码事实] `Fail, ValidateArm1BaseOnAxis, TrackArm1Continuity, ValidateArm1ConstrainedHomeTransfer, ValidateArm2PolarMotionInterlock, ValidateParkedMaskPose, ValidateIdleArm1ActionZero, TickShuttleOutbound, TickShuttleReturnReset, TickFullCycle, TickContinuousRestart, TickGlobalDefaultReturn` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 83-91 | `public override void _Process(double delta) / _simulationTime += (float)delta; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 93-100 | `if (_controller == null \|\| _snapshot == null) / return; / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 102-106 | `if (!TrackArm1Continuity(out string continuityError)) / Fail(continuityError); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 108-113 | `if (!ValidateArm1ConstrainedHomeTransfer( / out string homeTransferError)) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 115-119 | `if (!ValidateArm2PolarMotionInterlock(out string polarError)) / Fail(polarError); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 121-125 | `if (!ValidateParkedMaskPose(out string waferError)) / Fail(waferError); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 127-131 | `if (!ValidateIdleArm1ActionZero(out string actionZeroError)) / Fail(actionZeroError); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 133-144 | `switch (_stage) / case SmokeStage.ShuttleOutbound: / …` | [代码事实] 按枚举/阶段分派处理逻辑。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 145-151 | `TickContinuousRestart(); / break; / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private void TickShuttleOutbound()`

| 项目 | 内容 |
|---|---|
| 方法名 | `TickShuttleOutbound` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L153-L197` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_shuttleHomeTransferStart, _pauseStarted, _pauseFrames, _pausedBase, _pausedJoints, _shuttleOutboundComplete, _stage` |
| 调用的方法 | [代码事实] `CurrentArm1Joints, _controller.Pause, _controller.Arm1BaseMover.GlobalPosition.IsEqualApprox, JointPoseEqual, Fail, _controller.Resume, GD.Print, _controller.RunNext` |
| 被谁调用 | [代码事实] `TransferMaskHeadlessSmoke._Process@L83` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 153-164 | `private void TickShuttleOutbound() / if (_snapshot.ExecutionPhase == TransferExecutionPhase.HomeTransfer && / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 165-171 | `if (_pauseStarted && _snapshot.IsPaused) / _pauseFrames++; / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 173-178 | `if (!_controller.Arm1BaseMover.GlobalPosition.IsEqualApprox(_pausedBase) \|\| / !JointPoseEqual(CurrentArm1Joints(), _pausedJoints)) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 180-182 | `_controller.Resume(); / return;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 184-195 | `if (_pauseStarted && / !_snapshot.IsPaused && / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 196-197 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void TickShuttleReturnReset()`

| 项目 | 内容 |
|---|---|
| 方法名 | `TickShuttleReturnReset` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L199-L221` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_jointTrackingReady, _fullCycleCompletedLegs, _stage` |
| 调用的方法 | [代码事实] `current.DistanceTo, _controller.ResetDemo, _controller.Arm1BaseMover.GlobalPosition.IsEqualApprox, Fail, StartRoute` |
| 被谁调用 | [代码事实] `TransferMaskHeadlessSmoke._Process@L83` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 199-202 | `private void TickShuttleReturnReset() / if (_snapshot.ExecutionPhase != TransferExecutionPhase.HomeTransfer) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 204-208 | `Vector2 current = _controller.Arm1BaseMover.GlobalPosition; / Vector2 dockA = _controller.Arm1DockA.GlobalPosition; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 210-216 | `_controller.ResetDemo(); / _jointTrackingReady = false; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 218-221 | `StartRoute(TransferRouteKind.InboundReturnCycle); / _fullCycleCompletedLegs = 0; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void TickFullCycle()`

| 项目 | 内容 |
|---|---|
| 方法名 | `TickFullCycle` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L223-L251` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_fullCycleCompletedLegs, _automaticCycleRunning, _automaticCyclesCompleted, _stage` |
| 调用的方法 | [代码事实] `_controller.RunNext, _controller.Arm1BaseMover.GlobalPosition.IsEqualApprox, Fail, _controller.SetContinuousEnabled` |
| 被谁调用 | [代码事实] `TransferMaskHeadlessSmoke._Process@L83` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 约束 Arm1 的 P 关节只在 DockA-DockB 标定轴上移动。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 223-226 | `private void TickFullCycle() / if (_snapshot.ExecutionPhase != TransferExecutionPhase.Idle) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 228-230 | `int completedLegs = _snapshot.CurrentSourceStepIndex; / if (completedLegs <= _fullCycleCompletedLegs) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 232-238 | `_fullCycleCompletedLegs = completedLegs; / int finalStep = _snapshot.Route.Steps.Count - 1; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 240-245 | `if (!_controller.Arm1BaseMover.GlobalPosition.IsEqualApprox( / _controller.Arm1DockA.GlobalPosition)) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 247-251 | `_controller.SetContinuousEnabled(true); / _automaticCycleRunning = false; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void TickContinuousRestart()`

| 项目 | 内容 |
|---|---|
| 方法名 | `TickContinuousRestart` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L253-L280` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_automaticCycleRunning, _stage, _automaticCyclesCompleted` |
| 调用的方法 | [代码事实] `Mathf.Max, _controller.SetContinuousEnabled` |
| 被谁调用 | [代码事实] `TransferMaskHeadlessSmoke._Process@L83` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 253-264 | `private void TickContinuousRestart() / int finalStep = _snapshot.Route.Steps.Count - 1; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 266-270 | `if (_snapshot.CurrentSourceStepIndex != finalStep \|\| / _snapshot.ExecutionPhase != TransferExecutionPhase.Idle) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 272-276 | `_automaticCyclesCompleted++; / _automaticCycleRunning = false; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 278-280 | `_controller.SetContinuousEnabled(false); / _stage = SmokeStage.GlobalDefaultReturn;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private void TickGlobalDefaultReturn()`

| 项目 | 内容 |
|---|---|
| 方法名 | `TickGlobalDefaultReturn` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L282-L361` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 按当前帧增量推进指定阶段或运动分支。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_globalDefaultReturnObserved, _globalDefaultPauseStarted, _pauseFrames, _pausedBase, _pausedJoints, _stage` |
| 调用的方法 | [代码事实] `CurrentArm1Joints, _controller.Pause, _controller.Arm1BaseMover.GlobalPosition.IsEqualApprox, JointPoseEqual, Fail, _controller.Resume, _controller.PickupLocalOffset.Rotated, tcp.DistanceTo, GD.Print, Mathf.Max, GetTree().Quit, GetTree` |
| 被谁调用 | [代码事实] `TransferMaskHeadlessSmoke._Process@L83` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 282-293 | `private void TickGlobalDefaultReturn() / if (_snapshot.ExecutionPhase == / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 294-296 | `_controller.Pause(); / return;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 298-302 | `if (_snapshot.IsPaused) / _pauseFrames++; / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 304-310 | `if (!_controller.Arm1BaseMover.GlobalPosition.IsEqualApprox( / _pausedBase) \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 312-315 | `_controller.Resume(); / return;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 317-321 | `if (!_globalDefaultReturnObserved \|\| / _snapshot.ExecutionPhase != TransferExecutionPhase.Idle) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 323-334 | `Vector2 tcp = / _controller.Arm1EndEffector.GlobalPosition + / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 335-342 | `if (!_ebToS03Observed \|\| _validatedArm1HomeTransfers < 1) / Fail( / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 344-355 | `_stage = SmokeStage.Complete; / GD.Print( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 356-361 | `$"arm1ActionZeroJ3={_arm1ActionZeroBendDegrees:F2}deg, " + / $"arm2ActionZeroJ3={_arm2ActionZeroBendDegrees:F2}deg, " + / …` | [代码事实] 结束节点或 headless 进程；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void StartRoute(TransferRouteKind kind)`

| 项目 | 内容 |
|---|---|
| 方法名 | `StartRoute` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L363-L393` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `TransferRouteKind kind` |
| 主要作用 | [代码事实] 实现 `StartRoute` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `routeIndex, _suppressDiagnostics, _jointTrackingReady, i` |
| 调用的方法 | [代码事实] `Fail, _controller.SelectRoute, _controller.ResetDemo, _controller.RunNext` |
| 被谁调用 | [代码事实] `TransferMaskHeadlessSmoke._Ready@L56, TransferMaskHeadlessSmoke.TickShuttleReturnReset@L199` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 363-374 | `private void StartRoute(TransferRouteKind kind) / int routeIndex = -1; / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 375-379 | `if (routeIndex < 0) / Fail($"No route with kind {kind} is configured."); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 381-392 | `_suppressDiagnostics = true; / _jointTrackingReady = false; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 393-393 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private bool ValidateArm1BaseOnAxis(out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateArm1BaseOnAxis` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L395-L422` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `error` |
| 调用的方法 | [代码事实] `axis.LengthSquared, (current - a).Dot, current.DistanceTo` |
| 被谁调用 | [代码事实] `TransferMaskHeadlessSmoke._Process@L83` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 395-406 | `private bool ValidateArm1BaseOnAxis(out string error) / Vector2 a = _controller.Arm1DockA.GlobalPosition; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 408-419 | `float normalized = (current - a).Dot(axis) / lengthSquared; / Vector2 projected = a + axis * normalized; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 420-422 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private PlanarJointPose CurrentArm1Joints()`

| 项目 | 内容 |
|---|---|
| 方法名 | `CurrentArm1Joints` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L424-L430` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `PlanarJointPose` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `CurrentArm1Joints` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `PlanarJointPose` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282, TransferMaskHeadlessSmoke.TrackArm1Continuity@L432, TransferMaskHeadlessSmoke.ValidateArm1ConstrainedHomeTransfer@L488` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 424-430 | `private PlanarJointPose CurrentArm1Joints() / return new PlanarJointPose( / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool TrackArm1Continuity(out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TrackArm1Continuity` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L432-L486` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `out string error` |
| 主要作用 | [代码事实] 实现 `TrackArm1Continuity` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `_previousJoints, _previousBase, _jointTrackingReady, error, _maximumJointStepDegrees, _maximumBaseStep` |
| 调用的方法 | [代码事实] `CurrentArm1Joints, Mathf.RadToDeg, Mathf.Max, Mathf.Abs, Mathf.AngleDifference, currentBase.DistanceTo` |
| 被谁调用 | [代码事实] `TransferMaskHeadlessSmoke._Process@L83` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 432-443 | `private bool TrackArm1Continuity(out string error) / PlanarJointPose currentJoints = CurrentArm1Joints(); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 445-456 | `PlanarJointPose previousJoints = _previousJoints; / float jointStep = Mathf.RadToDeg(Mathf.Max( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 457-461 | `float baseStep = currentBase.DistanceTo(_previousBase); / _maximumJointStepDegrees = Mathf.Max(_maximumJointStepDegrees, jointStep); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 463-474 | `if (jointStep > 15f) / error = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 476-482 | `if (baseStep > 10f) / error = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 484-486 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidateArm1ConstrainedHomeTransfer(out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateArm1ConstrainedHomeTransfer` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L488-L560` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `_arm1HomeTransferTracking, error, _arm1HomeTransferStart, _maximumHomeTransferJ3DeltaDegrees, _maximumHomeTransferJ4DeltaDegrees, _maximumObservedHomeTransferJ3DeltaDegrees, _maximumObservedHomeTransferJ4DeltaDegrees, _ebToS03Observed, _ebToS03MaximumJ3DeltaDegrees, _ebToS03MaximumJ4DeltaDegrees, _validatedArm1HomeTransfers` |
| 调用的方法 | [代码事实] `CurrentArm1Joints, Mathf.Max, Mathf.RadToDeg, Mathf.Abs, Mathf.AngleDifference` |
| 被谁调用 | [代码事实] `TransferMaskHeadlessSmoke._Process@L83` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 488-499 | `private bool ValidateArm1ConstrainedHomeTransfer(out string error) / bool isArm1HomeTransfer = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 500-509 | `if (_maximumHomeTransferJ3DeltaDegrees > 0.1f \|\| / _maximumHomeTransferJ4DeltaDegrees > 0.1f) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 511-513 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 515-522 | `PlanarJointPose current = CurrentArm1Joints(); / if (!_arm1HomeTransferTracking) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 524-535 | `_maximumHomeTransferJ3DeltaDegrees = Mathf.Max( / _maximumHomeTransferJ3DeltaDegrees, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 536-539 | `_maximumHomeTransferJ3DeltaDegrees); / _maximumObservedHomeTransferJ4DeltaDegrees = Mathf.Max( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 541-552 | `int sourceIndex = _snapshot.CurrentSourceStepIndex; / if (sourceIndex >= 0 && / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 553-556 | `_ebToS03MaximumJ4DeltaDegrees = Mathf.Max( / _ebToS03MaximumJ4DeltaDegrees, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 558-560 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidateArm2PolarMotionInterlock(out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateArm2PolarMotionInterlock` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L562-L609` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `_arm2PolarTrackingReady, error, _previousArm2TcpOffset` |
| 调用的方法 | [代码事实] `_controller.PickupLocalOffset.Rotated, Mathf.Abs, offset.Length, _previousArm2TcpOffset.Length, Mathf.AngleDifference, _previousArm2TcpOffset.Angle, offset.Angle, Mathf.Min` |
| 被谁调用 | [代码事实] `TransferMaskHeadlessSmoke._Process@L83` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 562-571 | `private bool ValidateArm2PolarMotionInterlock(out string error) / if (_snapshot.ActiveArm != TransferArmId.Arm2 \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 573-584 | `Vector2 tcp = / _controller.Arm2EndEffector.GlobalPosition + / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 586-594 | `float radialStep = / Mathf.Abs(offset.Length() - _previousArm2TcpOffset.Length()); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 596-605 | `float motionTolerance = _controller.Arm2PolarInterlockTolerance; / if (radialStep > motionTolerance && / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 607-609 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidateInitialArm2ActionZero(out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateInitialArm2ActionZero` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L611-L669` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `_arm2ActionZeroBendDegrees, error` |
| 调用的方法 | [代码事实] `_controller.PickupLocalOffset.Rotated, tcp.DistanceTo, _controller.Arm2ActionZeroTcp.GlobalPosition.DistanceTo, Mathf.Wrap, Mathf.RadToDeg, Mathf.Abs, TransferActionZeroConstraint.TryValidate, Mathf.DegToRad, Mathf.Max` |
| 被谁调用 | [代码事实] `TransferMaskHeadlessSmoke._Ready@L56` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 611-622 | `private bool ValidateInitialArm2ActionZero(out string error) / Vector2 tcp = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 623-626 | `_controller.Arm2Joint3.Rotation, / -Mathf.Pi, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 628-635 | `if (Mathf.Abs(actualRadius - expectedRadius) > / _controller.Arm2PolarInterlockTolerance) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 637-648 | `PlanarArmGeometry geometry = new( / _controller.Link1Length, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 649-660 | `physicalBend, / _controller.Arm2ActionZeroBendSign, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 661-665 | `error = / $"Arm2 waiting pose violates its action-zero constraint: " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 667-669 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidateParkedMaskPose(out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateParkedMaskPose` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L671-L732` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `routeStepIndex, error, station` |
| 调用的方法 | [代码事实] `_controller.StationsRoot.GetChildren, _controller.Wafer.GlobalPosition.DistanceTo, Mathf.Abs, Mathf.AngleDifference, Mathf.RadToDeg` |
| 被谁调用 | [代码事实] `TransferMaskHeadlessSmoke._Process@L83` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 671-682 | `private bool ValidateParkedMaskPose(out string error) / int routeStepIndex; / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 683-688 | `routeStepIndex = _snapshot.CurrentSourceStepIndex + 1; / break; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 690-695 | `if (routeStepIndex < 0 \|\| / routeStepIndex >= _snapshot.Route.Steps.Count) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 697-708 | `TransferStationId stationId = / _snapshot.Route.Steps[routeStepIndex].Station; / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 710-714 | `if (station == null) / error = $"Parked Mask station {stationId} is missing."; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 716-727 | `float positionError = / _controller.Wafer.GlobalPosition.DistanceTo(station.GlobalPosition); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 728-732 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidateIdleArm1ActionZero(out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateIdleArm1ActionZero` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L734-L815` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `error, station, _arm1ActionZeroBendDegrees` |
| 调用的方法 | [代码事实] `_controller.StationsRoot.GetChildren, station.Supports, _controller.PickupLocalOffset.Rotated, tcp.DistanceTo, PlanarArmKinematics.WrapAngle, Mathf.RadToDeg, Vector2.FromAngle, TransferActionZeroConstraint.TryValidate, Mathf.DegToRad, Mathf.Max` |
| 被谁调用 | [代码事实] `TransferMaskHeadlessSmoke._Process@L83` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 734-742 | `private bool ValidateIdleArm1ActionZero(out string error) / if (_snapshot.ExecutionPhase != TransferExecutionPhase.Idle \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 744-755 | `TransferStationId stationId = / _snapshot.Route.Steps[_snapshot.CurrentSourceStepIndex].Station; / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 757-764 | `if (station == null \|\| / !station.Supports(TransferArmId.Arm1) \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 766-777 | `Vector2 tcp = / _controller.Arm1EndEffector.GlobalPosition + / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 779-790 | `float bend = PlanarArmKinematics.WrapAngle( / _controller.Arm1Joint3.Rotation); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 791-802 | `geometry, / _controller.Arm1BaseOrigin.GlobalPosition, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 803-811 | `Mathf.Max(_controller.PathResidualTolerance, 0.001f), / out _, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 813-815 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static bool JointPoseEqual(PlanarJointPose a, PlanarJointPose b)`

| 项目 | 内容 |
|---|---|
| 方法名 | `JointPoseEqual` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L817-L822` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `PlanarJointPose a`<br>`PlanarJointPose b` |
| 主要作用 | [代码事实] 实现 `JointPoseEqual` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.IsEqualApprox` |
| 被谁调用 | [代码事实] `TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 817-822 | `private static bool JointPoseEqual(PlanarJointPose a, PlanarJointPose b) / return Mathf.IsEqualApprox(a.Theta1, b.Theta1) && / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private void OnProgressChanged(TransferProgressSnapshot snapshot)`

| 项目 | 内容 |
|---|---|
| 方法名 | `OnProgressChanged` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L824-L829` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `TransferProgressSnapshot snapshot` |
| 主要作用 | [代码事实] 响应 Signal、按钮或状态变化回调并更新控制状态。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_snapshot` |
| 调用的方法 | [代码事实] `string.IsNullOrEmpty, Fail` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 824-829 | `private void OnProgressChanged(TransferProgressSnapshot snapshot) / _snapshot = snapshot; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void Fail(string message)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Fail` |
| 行号 | `TransferMaskHeadlessSmoke.cs:L831-L835` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `string message` |
| 主要作用 | [代码事实] 实现 `Fail` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `GD.PrintErr, GetTree().Quit, GetTree` |
| 被谁调用 | [代码事实] `TransferMaskHeadlessSmoke._Ready@L56, TransferMaskHeadlessSmoke._Process@L83, TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickShuttleReturnReset@L199, TransferMaskHeadlessSmoke.TickFullCycle@L223, TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282, TransferMaskHeadlessSmoke.StartRoute@L363, TransferMaskHeadlessSmoke.OnProgressChanged@L824, ProceduralTransferHeadlessSmoke._Ready@L18, ProceduralTransferHeadlessSmoke._Process@L37, ProceduralTransferHeadlessSmoke.ValidateExtendMeasurement@L95` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 831-835 | `private void Fail(string message) / GD.PrintErr($"[TransferMaskHeadlessSmoke] FAIL: {message}"); / …` | [代码事实] 结束节点或 headless 进程。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

## 10. 运行时调用流程

[代码事实] 场景树调用 `_Ready()`、`_Process()`；这些入口再调用文件内的规划、采样、校验或显示方法。

## 11. 机械或数学含义

[数学解释] 文件中的 `Vector2` 采用 Godot 2D 全局/局部坐标；角度在 API 内通常用弧度，面向 UI/日志时才转为度。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [场景事实] `[Export]` 只让值可序列化/可在 Inspector 配置，不保证 NodePath 指向的节点存在或类型正确。
- [代码事实] 冒烟/数值测试通过只证明断言覆盖的范围，不等于视觉效果和真实设备安全已经验证。
- [场景事实] `GlobalPosition` 受父节点 Transform 影响；Marker 绑定错误会让数学正确但视觉位置错误。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Mask/TransferMaskHeadlessSmoke.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
