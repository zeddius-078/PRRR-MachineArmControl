# TransferJointSpaceRadialPath.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Shared/TransferJointSpaceRadialPath.cs`。
> 范围说明：这是核心目录的直接外部依赖，重点解释与 Transfer Mask / Procedural 调用链相关的公开接口。

## 1. 一句话作用

[代码事实] 在固定工具方向和关节耦合约束下生成可过奇异区的关节空间径向路径，并提供弧长采样与拓扑信息。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Shared/TransferJointSpaceRadialPath.cs`。
- [代码事实] 物理行数：806；语法树行数：746。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：直接外部依赖。
- [工程推断] 分层定位：运动规划、运动学或约束层。

## 3. 该文件解决什么问题

[代码事实] 在固定工具方向和关节耦合约束下生成可过奇异区的关节空间径向路径，并提供弧长采样与拓扑信息。
[工程推断] 它把几何意图固化为可验证、可按弧长采样的路径对象，避免控制器逐帧临时拼接几何。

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
| `TransferJointSpaceRadialTravelDirection` | enum | `public` | 无显式基类/接口 | 4-9 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferJointSpaceRadialSettings` | struct | `public, readonly` | 无显式基类/接口 | 11-53 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferJointSpaceRadialSample` | struct | `public, readonly` | 无显式基类/接口 | 55-82 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `TransferJointSpaceRadialPath` | class | `public, sealed` | 无显式基类/接口 | 89-257 | [代码事实] 不可变或受控构建的运动路径及其采样数据。 |
| `TransferJointSpaceRadialPlanner` | class | `public, static` | 无显式基类/接口 | 259-745 | [代码事实] 把场景几何与约束转换为可执行运动计划。 |

### `TransferJointSpaceRadialTravelDirection`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferJointSpaceRadialTravelDirection` |
| 所在文件 | `Scripts/Demos/Transfer/Shared/TransferJointSpaceRadialPath.cs` |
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

[代码事实] `TransferJointSpaceRadialTravelDirection` 表示 有限的离散配置或结果集合。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `Shortest` | `0` | [代码事实] `TransferJointSpaceRadialTravelDirection` 中名为 `Shortest` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferStationMotionPath.cs:L621`；进入/离开条件由这些分支决定。 |
| `Positive` | `1` | [代码事实] `TransferJointSpaceRadialTravelDirection` 中名为 `Positive` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferArm2FoldedHomeMotion.cs:L163, TransferJointSpaceRadialPath.cs:L449`；进入/离开条件由这些分支决定。 |
| `Negative` | `-1` | [代码事实] `TransferJointSpaceRadialTravelDirection` 中名为 `Negative` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferArm2FoldedHomeMotion.cs:L164, TransferJointSpaceRadialPath.cs:L450`；进入/离开条件由这些分支决定。 |

### `TransferJointSpaceRadialSettings`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferJointSpaceRadialSettings` |
| 所在文件 | `Scripts/Demos/Transfer/Shared/TransferJointSpaceRadialPath.cs` |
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

### `TransferJointSpaceRadialSample`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferJointSpaceRadialSample` |
| 所在文件 | `Scripts/Demos/Transfer/Shared/TransferJointSpaceRadialPath.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 7 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `TransferJointSpaceRadialPath`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferJointSpaceRadialPath` |
| 所在文件 | `Scripts/Demos/Transfer/Shared/TransferJointSpaceRadialPath.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 不可变或受控构建的运动路径及其采样数据。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 17 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 是，包含几何、插值、运动学或约束计算 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `TransferJointSpaceRadialPlanner`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferJointSpaceRadialPlanner` |
| 所在文件 | `Scripts/Demos/Transfer/Shared/TransferJointSpaceRadialPath.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 把场景几何与约束转换为可执行运动计划。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 没有字段/属性状态 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

## 6. 继承、组合和引用关系

- [代码事实] `TransferJointSpaceRadialTravelDirection` 没有显式基类或接口。
- [代码事实] `TransferJointSpaceRadialSettings` 没有显式基类或接口。
- [代码事实] `TransferJointSpaceRadialSample` 没有显式基类或接口。
- [代码事实] `TransferJointSpaceRadialPath` 没有显式基类或接口。
- [代码事实] `TransferJointSpaceRadialPlanner` 没有显式基类或接口。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`PlanarArmGeometry`、`TransferJointSpaceRadialSettings`、`TransferWristTopologyRegion`。
- [代码事实] 方法中显式创建：`PlanarJointPose`、`TransferJointSpaceRadialPath`、`TransferJointSpaceRadialSample`。
- [工程推断] 路径对象组合几何段、累计弧长和关节采样；规划器创建它，控制器只按进度读取。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `EqualLinkTolerance` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26, TransferJointSpaceRadialPlanner.TryValidateCommon@L496` | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26` | 对象实例生命周期 |
| `AlignmentToleranceRadians` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26, TransferJointSpaceRadialPlanner.TryValidateCommon@L496, TransferJointSpaceRadialPlanner.ValidatePath@L627` | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26` | 对象实例生命周期 |
| `PositionTolerance` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26, TransferJointSpaceRadialPlanner.TryCreateForTargetTcpRadius@L263, TransferJointSpaceRadialPlanner.TryValidat…` | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26` | 对象实例生命周期 |
| `TargetTolerance` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26, TransferJointSpaceRadialPlanner.TryCreateValidated@L372, TransferJointSpaceRadialPlanner.TryValidateCommon@L…` | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26` | 对象实例生命周期 |
| `MaxJointTravelRadians` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `MaxJointTravelRadians` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26, TransferJointSpaceRadialPlanner.TryCreateValidated@L372, TransferJointSpaceRadialPlanner.TryValidateCommon@L…` | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26` | 对象实例生命周期 |
| `SearchSamples` | `int` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `SearchSamples` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26, TransferJointSpaceRadialPlanner.TryCreateValidated@L372, TransferJointSpaceRadialPlanner.TryValidateCommon@L…` | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26` | 对象实例生命周期 |
| `ValidationSamples` | `int` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `ValidationSamples` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26, TransferJointSpaceRadialPlanner.TryValidateCommon@L496, TransferJointSpaceRadialPlanner.ValidatePath@L627` | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26` | 对象实例生命周期 |
| `ArcLengthSamples` | `int` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `ArcLengthSamples` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26, TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110, TransferJointSpaceRadialPlanner.TryValidateC…` | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26` | 对象实例生命周期 |
| `SingularEnterDistance` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `SingularEnterDistance` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26, TransferJointSpaceRadialPath.SampleByParameter@L175, TransferJointSpaceRadialPlanner.TryValidateCommon@L496` | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26` | 对象实例生命周期 |
| `SingularExitDistance` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `SingularExitDistance` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26, TransferJointSpaceRadialPlanner.TryValidateCommon@L496` | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26` | 对象实例生命周期 |
| `RequireTopologyCrossing` | `bool` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `RequireTopologyCrossing` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26, TransferJointSpaceRadialPlanner.ValidatePath@L627` | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26` | 对象实例生命周期 |
| `JointLimits` | `PlanarJointLimits` | `property` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26, TransferJointSpaceRadialPlanner.TryValidateCommon@L496, TransferJointSpaceRadialPlanner.ValidatePath@L627` | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26` | 对象实例生命周期 |
| `Parameter` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Parameter` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialSample.TransferJointSpaceRadialSample@L65` | `TransferJointSpaceRadialSample.TransferJointSpaceRadialSample@L65` | 对象实例生命周期 |
| `Joints` | `PlanarJointPose` | `property` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferJointSpaceRadialSample.TransferJointSpaceRadialSample@L65, TransferJointSpaceRadialPlanner.ValidatePath@L627` | `TransferJointSpaceRadialSample.TransferJointSpaceRadialSample@L65` | 对象实例生命周期 |
| `WristGlobal` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferJointSpaceRadialSample.TransferJointSpaceRadialSample@L65, TransferJointSpaceRadialPlanner.ValidatePath@L627` | `TransferJointSpaceRadialSample.TransferJointSpaceRadialSample@L65` | 对象实例生命周期 |
| `TcpGlobal` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferJointSpaceRadialSample.TransferJointSpaceRadialSample@L65, TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110, TransferJointSpaceRadialPlanner.ValidatePath@L627` | `TransferJointSpaceRadialSample.TransferJointSpaceRadialSample@L65` | 对象实例生命周期 |
| `WristDistance` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `WristDistance` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialSample.TransferJointSpaceRadialSample@L65, TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | `TransferJointSpaceRadialSample.TransferJointSpaceRadialSample@L65` | 对象实例生命周期 |
| `SignedWristDistance` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `SignedWristDistance` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialSample.TransferJointSpaceRadialSample@L65, TransferJointSpaceRadialPath.HasOppositeEndpointSides@L243, TransferJointSpaceRadialPath.SideSign@L251, Transfer…` | `TransferJointSpaceRadialSample.TransferJointSpaceRadialSample@L65` | 对象实例生命周期 |
| `Topology` | `TransferWristTopologyRegion` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Topology` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialSample.TransferJointSpaceRadialSample@L65, TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110, TransferJointSpaceRadialPath.SideSign@L251` | `TransferJointSpaceRadialSample.TransferJointSpaceRadialSample@L65` | 对象实例生命周期 |
| `_arcLengthTable` | `float[]` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110, TransferJointSpaceRadialPath.SampleByNormalizedDistance@L206` | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | 节点或对象实例运行期 |
| `_settings` | `TransferJointSpaceRadialSettings` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110, TransferJointSpaceRadialPath.SampleByParameter@L175` | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | 节点或对象实例运行期 |
| `Geometry` | `PlanarArmGeometry` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Geometry` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110, TransferJointSpaceRadialPath.SampleByParameter@L175` | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | 对象实例生命周期 |
| `BaseGlobal` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110, TransferJointSpaceRadialPath.SampleByParameter@L175, TransferJointSpaceRadialPlanner.ValidatePath@L627` | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | 对象实例生命周期 |
| `RadialAxis` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `RadialAxis` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110, TransferJointSpaceRadialPath.SampleByParameter@L175, TransferJointSpaceRadialPlanner.ValidatePath@L627` | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | 对象实例生命周期 |
| `ToolDirection` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `ToolDirection` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110, TransferJointSpaceRadialPlanner.ValidatePath@L627` | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | 对象实例生命周期 |
| `StartJoints` | `PlanarJointPose` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `StartJoints` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110, TransferJointSpaceRadialPath.JointsAt@L234` | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | 对象实例生命周期 |
| `EndJoints` | `PlanarJointPose` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `EndJoints` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | 对象实例生命周期 |
| `JointParameterEnd` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110, TransferJointSpaceRadialPath.JointsAt@L234` | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | 对象实例生命周期 |
| `TotalTcpLength` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `TotalTcpLength` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110, TransferJointSpaceRadialPath.SampleByNormalizedDistance@L206` | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | 对象实例生命周期 |
| `MaximumJointTravelRadians` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `MaximumJointTravelRadians` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | 对象实例生命周期 |
| `MinimumWristDistance` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `MinimumWristDistance` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | 对象实例生命周期 |
| `SingularEnterDistance` | `float` | `property` / `public` | `_settings.SingularEnterDistance` | [代码事实] 保存 `SingularEnterDistance` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26, TransferJointSpaceRadialPath.SampleByParameter@L175, TransferJointSpaceRadialPlanner.TryValidateCommon@L496` | `TransferJointSpaceRadialSettings.TransferJointSpaceRadialSettings@L26` | 对象实例生命周期 |
| `TopologyCrossingCount` | `int` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `TopologyCrossingCount` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110, TransferJointSpaceRadialPlanner.ValidatePath@L627` | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | 对象实例生命周期 |
| `SingularSampleCount` | `int` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `SingularSampleCount` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | 对象实例生命周期 |
| `StartTopology` | `TransferWristTopologyRegion` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `StartTopology` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110, TransferJointSpaceRadialPlanner.ValidatePath@L627` | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | 对象实例生命周期 |
| `EndTopology` | `TransferWristTopologyRegion` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `EndTopology` 对应的配置、结构化结果或运行数据。 | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110, TransferJointSpaceRadialPlanner.ValidatePath@L627` | `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` | 对象实例生命周期 |
| `DirectionEpsilonSquared` | `float` | `constant` / `private` | `0.0000001f` | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferJointSpaceRadialPlanner.TryValidateCommon@L496` | [待确认] 静态扫描未定位 | 编译期常量 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public TransferJointSpaceRadialSettings( float equalLinkTolerance, float alignmentToleranceRadians, float positionTolerance, float targetTolerance, float maxJointTravelRadians, int searchSamples, int validationSamples, int arcLengthSamples, float singularEnterDistance, float singularExitDistance, bool requireTopologyCrossing, PlanarJointLimits jointLimits)` | 26-52 | `public` / instance | `(constructor)` | [代码事实] 实现 `TransferJointSpaceRadialSettings` 对应的局部计算、状态转换或辅助操作。 |
| `public TransferJointSpaceRadialSample( float parameter, PlanarJointPose joints, Vector2 wristGlobal, Vector2 tcpGlobal, float wristDistance, float signedWristDistance, TransferWristTopologyRegion topology)` | 65-81 | `public` / instance | `(constructor)` | [代码事实] 实现 `TransferJointSpaceRadialSample` 对应的局部计算、状态转换或辅助操作。 |
| `internal TransferJointSpaceRadialPath( PlanarArmGeometry geometry, Vector2 baseGlobal, Vector2 radialAxis, Vector2 toolDirection, PlanarJointPose startJoints, float jointParameterEnd, TransferJointSpaceRadialSettings settings)` | 110-173 | `internal` / instance | `(constructor)` | [代码事实] 实现 `TransferJointSpaceRadialPath` 对应的局部计算、状态转换或辅助操作。 |
| `public TransferJointSpaceRadialSample SampleByParameter(float normalizedT)` | 175-204 | `public` / instance | `TransferJointSpaceRadialSample` | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| `public TransferJointSpaceRadialSample SampleByNormalizedDistance( float normalizedDistance)` | 206-232 | `public` / instance | `TransferJointSpaceRadialSample` | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| `private PlanarJointPose JointsAt(float t)` | 234-241 | `private` / instance | `PlanarJointPose` | [代码事实] 实现 `JointsAt` 对应的局部计算、状态转换或辅助操作。 |
| `private bool HasOppositeEndpointSides()` | 243-249 | `private` / instance | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| `private static int SideSign(TransferJointSpaceRadialSample sample)` | 251-256 | `private` / static | `int` | [代码事实] 实现 `SideSign` 对应的局部计算、状态转换或辅助操作。 |
| `public static bool TryCreateForTargetTcpRadius( PlanarArmGeometry geometry, Vector2 baseGlobal, PlanarJointPose startJoints, Vector2 radialAxis, Vector2 toolDirection, float targetTcpRadius, TransferJointSpaceRadialTravelDirection travelDirection, TransferJointSpaceRadialSettings settings, out TransferJointSpaceRadialPath path, out string error)` | 263-322 | `public` / static | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `public static bool TryCreateForTargetSignedWristDistance( PlanarArmGeometry geometry, Vector2 baseGlobal, PlanarJointPose startJoints, Vector2 radialAxis, Vector2 toolDirection, float targetSignedWristDistance, TransferJointSpaceRadialTravelDirection travelDirection, TransferJointSpaceRadialSettings settings, out TransferJointSpaceRadialPath path, out string error)` | 324-370 | `public` / static | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private static bool TryCreateValidated( PlanarArmGeometry geometry, Vector2 baseGlobal, PlanarJointPose startJoints, Vector2 radialAxis, Vector2 toolDirection, float targetSignedWristDistance, TransferJointSpaceRadialTravelDirection travelDirection, TransferJointSpaceRadialSettings settings, out TransferJointSpaceRadialPath path, out string error)` | 372-494 | `private` / static | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private static bool TryValidateCommon( PlanarArmGeometry geometry, Vector2 baseGlobal, PlanarJointPose startJoints, Vector2 radialAxis, Vector2 toolDirection, TransferJointSpaceRadialSettings settings, out Vector2 axis, out Vector2 direction, out string error)` | 496-625 | `private` / static | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private static bool ValidatePath( TransferJointSpaceRadialPath path, TransferJointSpaceRadialSettings settings, out string error)` | 627-706 | `private` / static | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private static float SignedWristDistance( PlanarArmGeometry geometry, Vector2 baseGlobal, PlanarJointPose startJoints, Vector2 radialAxis, float s)` | 708-726 | `private` / static | `float` | [代码事实] 实现 `SignedWristDistance` 对应的局部计算、状态转换或辅助操作。 |
| `private static float Cross(Vector2 a, Vector2 b)` | 728-731 | `private` / static | `float` | [代码事实] 实现 `Cross` 对应的局部计算、状态转换或辅助操作。 |
| `private static bool IsFinite(Vector2 value)` | 733-737 | `private` / static | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| `private static bool IsFinite(PlanarJointPose pose)` | 739-744 | `private` / static | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-3 | `using Godot; / using System;` | [代码事实] 引入本块所需命名空间。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 4-10 | `public enum TransferJointSpaceRadialTravelDirection / Shortest = 0, / …` | [代码事实] 声明类型或离散状态域；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 11-12 | `public readonly struct TransferJointSpaceRadialSettings` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 13-13 | `public float EqualLinkTolerance { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 14-14 | `public float AlignmentToleranceRadians { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 15-15 | `public float PositionTolerance { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 16-16 | `public float TargetTolerance { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 17-17 | `public float MaxJointTravelRadians { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 18-18 | `public int SearchSamples { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 19-19 | `public int ValidationSamples { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 20-20 | `public int ArcLengthSamples { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 21-21 | `public float SingularEnterDistance { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 22-22 | `public float SingularExitDistance { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 23-23 | `public bool RequireTopologyCrossing { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 24-25 | `public PlanarJointLimits JointLimits { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 55-56 | `public readonly struct TransferJointSpaceRadialSample` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 57-57 | `public float Parameter { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 58-58 | `public PlanarJointPose Joints { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 59-59 | `public Vector2 WristGlobal { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 60-60 | `public Vector2 TcpGlobal { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 61-61 | `public float WristDistance { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 62-62 | `public float SignedWristDistance { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 63-64 | `public TransferWristTopologyRegion Topology { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 89-90 | `public sealed class TransferJointSpaceRadialPath` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 91-91 | `private readonly float[] _arcLengthTable;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 92-92 | `private readonly TransferJointSpaceRadialSettings _settings;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 93-93 | `private readonly int _startSideSign;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 94-95 | `private readonly int _endSideSign;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 96-96 | `public PlanarArmGeometry Geometry { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 97-97 | `public Vector2 BaseGlobal { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 98-98 | `public Vector2 RadialAxis { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 99-99 | `public Vector2 ToolDirection { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 100-100 | `public PlanarJointPose StartJoints { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 101-101 | `public PlanarJointPose EndJoints { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 102-102 | `public float JointParameterEnd { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 103-103 | `public float TotalTcpLength { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 104-104 | `public float MaximumJointTravelRadians { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 105-105 | `public float MinimumWristDistance { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 106-106 | `public float SingularEnterDistance => _settings.SingularEnterDistance;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 107-107 | `public int TopologyCrossingCount { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 108-108 | `public int SingularSampleCount { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 109-109 | `public TransferWristTopologyRegion StartTopology { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 174-174 | `: minimumWristDistance;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 205-205 | `wristDistance,` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 233-233 | `float parameter =` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 242-242 | `StartJoints.Theta1 + s,` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 250-250 | `Vector2 wrist =` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 259-262 | `private TransferWristTopologyRegion ClassifyTopology( / float wristDistance, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 371-371 | `targetTcpRadius - rotatedToolOffset.Dot(axis);` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 495-495 | `for (int iteration = 0; iteration < 48; iteration++)` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 707-707 | `!settings.JointLimits.Contains(sample.Joints))` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 727-727 | `path.RadialAxis,` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 732-732 | `"[JointSpaceRadialInvalid] Wrist left the radial axis at " +` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 738-738 | `monotonicSign != 0f &&` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 745-756 | `return false; / previousSigned = sample.SignedWristDistance; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 757-768 | `error = / "[PlannedFoldThroughViolation] Planned FoldThrough must have " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 769-780 | `private static float SignedWristDistance( / PlanarArmGeometry geometry, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 781-788 | `PlanarArmKinematics.WristPosition( / geometry, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 789-793 | `private static float Cross(Vector2 a, Vector2 b) / return a.X * b.Y - a.Y * b.X;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 794-799 | `private static bool IsFinite(Vector2 value) / return float.IsFinite(value.X) && / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 800-806 | `private static bool IsFinite(PlanarJointPose pose) / return float.IsFinite(pose.Theta1) && / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

### `public TransferJointSpaceRadialSettings( float equalLinkTolerance, float alignmentToleranceRadians, float positionTolerance, float targetTolerance, float maxJointTravelRadians, int searchSamples, int validationSamples, int arcLengthSamples, float singularEnterDistance, float singularExitDistance, bool requireTopologyCrossing, PlanarJointLimits jointLimits)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TransferJointSpaceRadialSettings` |
| 行号 | `TransferJointSpaceRadialPath.cs:L26-L52` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `float equalLinkTolerance`<br>`float alignmentToleranceRadians`<br>`float positionTolerance`<br>`float targetTolerance`<br>`float maxJointTravelRadians`<br>`int searchSamples`<br>`int validationSamples`<br>`int arcLengthSamples`<br>`float singularEnterDistance`<br>`float singularExitDistance`<br>`bool requireTopologyCrossing`<br>`PlanarJointLimits jointLimits` |
| 主要作用 | [代码事实] 实现 `TransferJointSpaceRadialSettings` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `EqualLinkTolerance, AlignmentToleranceRadians, PositionTolerance, TargetTolerance, MaxJointTravelRadians, SearchSamples, ValidationSamples, ArcLengthSamples, SingularEnterDistance, SingularExitDistance, RequireTopologyCrossing, JointLimits` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 26-37 | `public TransferJointSpaceRadialSettings( / float equalLinkTolerance, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 38-49 | `PlanarJointLimits jointLimits) / EqualLinkTolerance = equalLinkTolerance; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 50-52 | `RequireTopologyCrossing = requireTopologyCrossing; / JointLimits = jointLimits;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public TransferJointSpaceRadialSample( float parameter, PlanarJointPose joints, Vector2 wristGlobal, Vector2 tcpGlobal, float wristDistance, float signedWristDistance, TransferWristTopologyRegion topology)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TransferJointSpaceRadialSample` |
| 行号 | `TransferJointSpaceRadialPath.cs:L65-L81` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `float parameter`<br>`PlanarJointPose joints`<br>`Vector2 wristGlobal`<br>`Vector2 tcpGlobal`<br>`float wristDistance`<br>`float signedWristDistance`<br>`TransferWristTopologyRegion topology` |
| 主要作用 | [代码事实] 实现 `TransferJointSpaceRadialSample` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Parameter, Joints, WristGlobal, TcpGlobal, WristDistance, SignedWristDistance, Topology` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 65-76 | `public TransferJointSpaceRadialSample( / float parameter, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 77-81 | `TcpGlobal = tcpGlobal; / WristDistance = wristDistance; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `internal TransferJointSpaceRadialPath( PlanarArmGeometry geometry, Vector2 baseGlobal, Vector2 radialAxis, Vector2 toolDirection, PlanarJointPose startJoints, float jointParameterEnd, TransferJointSpaceRadialSettings settings)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TransferJointSpaceRadialPath` |
| 行号 | `TransferJointSpaceRadialPath.cs:L110-L173` |
| 访问级别 | `internal` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `PlanarArmGeometry geometry`<br>`Vector2 baseGlobal`<br>`Vector2 radialAxis`<br>`Vector2 toolDirection`<br>`PlanarJointPose startJoints`<br>`float jointParameterEnd`<br>`TransferJointSpaceRadialSettings settings` |
| 主要作用 | [代码事实] 实现 `TransferJointSpaceRadialPath` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Geometry, BaseGlobal, RadialAxis, ToolDirection, StartJoints, JointParameterEnd, EndJoints, _settings, MaximumJointTravelRadians, _arcLengthTable, _arcLengthTable[i], minimumWristDistance, previousSide, previous, TotalTcpLength, MinimumWristDistance, TopologyCrossingCount, SingularSampleCount, StartTopology, EndTopology, i, singularSamples, crossingCount` |
| 调用的方法 | [代码事实] `JointsAt, Mathf.Max, Mathf.Abs, SampleByParameter, SideSign, previous.TcpGlobal.DistanceTo, Mathf.Min, HasOppositeEndpointSides` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 110-121 | `public TransferWristTopologyRegion EndTopology { get; } / internal TransferJointSpaceRadialPath( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 122-133 | `BaseGlobal = baseGlobal; / RadialAxis = radialAxis; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 134-138 | `MaximumJointTravelRadians = Mathf.Max( / Mathf.Abs(EndJoints.Theta1 - StartJoints.Theta1), / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 140-151 | `int samples = Mathf.Max(settings.ArcLengthSamples, 32); / _arcLengthTable = new float[samples + 1]; / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 152-159 | `_arcLengthTable[i] = / _arcLengthTable[i - 1] + / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 161-169 | `int currentSide = SideSign(current); / if (currentSide != 0) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 171-173 | `TotalTcpLength = _arcLengthTable[^1]; / MinimumWristDistance = HasOppositeEndpointSides() / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public TransferJointSpaceRadialSample SampleByParameter(float normalizedT)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SampleByParameter` |
| 行号 | `TransferJointSpaceRadialPath.cs:L175-L204` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `TransferJointSpaceRadialSample` |
| 参数 | `float normalizedT` |
| 主要作用 | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `TransferJointSpaceRadialSample` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Clamp, JointsAt, PlanarArmKinematics.WristPosition, PlanarArmKinematics.Forward, wristFromBase.Length, wristFromBase.Dot` |
| 被谁调用 | [代码事实] `TransferArm2FoldedHomeMotion.SampleAtElapsed@L304, TransferStationMotionPlanner.TryBuild@L303, TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110, TransferJointSpaceRadialPath.SampleByNormalizedDistance@L206, TransferJointSpaceRadialPath.HasOppositeEndpointSides@L243, TransferJointSpaceRadialPlanner.ValidatePath@L627` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 由关节角和连杆长度重建 TCP，用于显示或残差校验。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 175-179 | `TopologyCrossingCount = crossingCount; / SingularSampleCount = singularSamples; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 181-192 | `public TransferJointSpaceRadialSample SampleByParameter(float normalizedT) / float t = Mathf.Clamp(normalizedT, 0f, 1f); / …` | [代码事实] 执行正运动学或残差复核；计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 193-204 | `Vector2 wristFromBase = wrist - BaseGlobal; / float wristDistance = wristFromBase.Length(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `public TransferJointSpaceRadialSample SampleByNormalizedDistance( float normalizedDistance)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SampleByNormalizedDistance` |
| 行号 | `TransferJointSpaceRadialPath.cs:L206-L232` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `TransferJointSpaceRadialSample` |
| 参数 | `float normalizedDistance` |
| 主要作用 | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `TransferJointSpaceRadialSample` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `low, high` |
| 调用的方法 | [代码事实] `SampleByParameter, Mathf.Clamp` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 206-208 | `signedWristDistance, / topology);` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 210-214 | `public TransferJointSpaceRadialSample SampleByNormalizedDistance( / float normalizedDistance) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 216-227 | `float targetDistance = / Mathf.Clamp(normalizedDistance, 0f, 1f) * TotalTcpLength; / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 229-232 | `float interval = _arcLengthTable[high] - _arcLengthTable[low]; / float fraction = interval <= 0.000001f / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private PlanarJointPose JointsAt(float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `JointsAt` |
| 行号 | `TransferJointSpaceRadialPath.cs:L234-L241` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `PlanarJointPose` |
| 参数 | `float t` |
| 主要作用 | [代码事实] 实现 `JointsAt` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `PlanarJointPose` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110, TransferJointSpaceRadialPath.SampleByParameter@L175` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 234-236 | `(low + fraction) / (_arcLengthTable.Length - 1f); / return SampleByParameter(parameter);` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 238-241 | `private PlanarJointPose JointsAt(float t) / float s = JointParameterEnd * t; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool HasOppositeEndpointSides()`

| 项目 | 内容 |
|---|---|
| 方法名 | `HasOppositeEndpointSides` |
| 行号 | `TransferJointSpaceRadialPath.cs:L243-L249` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | 无 |
| 主要作用 | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `SampleByParameter, Mathf.Sign` |
| 被谁调用 | [代码事实] `TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 243-245 | `StartJoints.Theta2 - 2f * s, / StartJoints.Theta3 + s);` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 247-249 | `private float SignedWristDistanceForJoints( / PlanarJointPose joints)` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static int SideSign(TransferJointSpaceRadialSample sample)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SideSign` |
| 行号 | `TransferJointSpaceRadialPath.cs:L251-L256` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `int` |
| 参数 | `TransferJointSpaceRadialSample sample` |
| 主要作用 | [代码事实] 实现 `SideSign` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `int` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.AppendArm@L498, TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 251-256 | `PlanarArmKinematics.WristPosition( / Geometry, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `public static bool TryCreateForTargetTcpRadius( PlanarArmGeometry geometry, Vector2 baseGlobal, PlanarJointPose startJoints, Vector2 radialAxis, Vector2 toolDirection, float targetTcpRadius, TransferJointSpaceRadialTravelDirection travelDirection, TransferJointSpaceRadialSettings settings, out TransferJointSpaceRadialPath path, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryCreateForTargetTcpRadius` |
| 行号 | `TransferJointSpaceRadialPath.cs:L263-L322` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `PlanarArmGeometry geometry`<br>`Vector2 baseGlobal`<br>`PlanarJointPose startJoints`<br>`Vector2 radialAxis`<br>`Vector2 toolDirection`<br>`float targetTcpRadius`<br>`TransferJointSpaceRadialTravelDirection travelDirection`<br>`TransferJointSpaceRadialSettings settings`<br>`out TransferJointSpaceRadialPath path`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `path, error` |
| 调用的方法 | [代码事实] `float.IsFinite, TryValidateCommon, PlanarArmKinematics.Rotate, direction.Angle, Mathf.Abs, Cross, rotatedToolOffset.Dot, TryCreateValidated` |
| 被谁调用 | [代码事实] `TransferStationMotionPlanner.TryBuildJointSpaceRadialPath@L587` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 263-269 | `if (_startSideSign > 0 && _endSideSign < 0) / if (signedWristDistance > / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 271-275 | `if (signedWristDistance < / -_settings.SingularExitDistance) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 277-286 | `return TransferWristTopologyRegion.Singular; / if (_startSideSign < 0 && _endSideSign > 0) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 288-292 | `if (signedWristDistance > / _settings.SingularExitDistance) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 294-302 | `return TransferWristTopologyRegion.Singular; / return wristDistance <= _settings.SingularEnterDistance / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 304-310 | `private bool HasOppositeEndpointSides() / TransferJointSpaceRadialSample start = SampleByParameter(0f); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 312-318 | `private static int SideSign(TransferJointSpaceRadialSample sample) / if (sample.Topology == TransferWristTopologyRegion.Singular) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 320-322 | `public static class TransferJointSpaceRadialPlanner / private const float DirectionEpsilonSquared = 0.0000001f;` | [代码事实] 声明类型或离散状态域；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public static bool TryCreateForTargetSignedWristDistance( PlanarArmGeometry geometry, Vector2 baseGlobal, PlanarJointPose startJoints, Vector2 radialAxis, Vector2 toolDirection, float targetSignedWristDistance, TransferJointSpaceRadialTravelDirection travelDirection, TransferJointSpaceRadialSettings settings, out TransferJointSpaceRadialPath path, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryCreateForTargetSignedWristDistance` |
| 行号 | `TransferJointSpaceRadialPath.cs:L324-L370` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `PlanarArmGeometry geometry`<br>`Vector2 baseGlobal`<br>`PlanarJointPose startJoints`<br>`Vector2 radialAxis`<br>`Vector2 toolDirection`<br>`float targetSignedWristDistance`<br>`TransferJointSpaceRadialTravelDirection travelDirection`<br>`TransferJointSpaceRadialSettings settings`<br>`out TransferJointSpaceRadialPath path`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `path, error` |
| 调用的方法 | [代码事实] `float.IsFinite, TryValidateCommon, TryCreateValidated` |
| 被谁调用 | [代码事实] `TransferArm2FoldedHomeMotion.TryCreate@L120` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 324-335 | `public static bool TryCreateForTargetTcpRadius( / PlanarArmGeometry geometry, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 336-342 | `path = null; / if (!float.IsFinite(targetTcpRadius)) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 344-355 | `if (!TryValidateCommon( / geometry, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 356-367 | `Vector2 rotatedToolOffset = PlanarArmKinematics.Rotate( / geometry.ToolLocalOffset, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 368-370 | `float targetSignedWristDistance =` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static bool TryCreateValidated( PlanarArmGeometry geometry, Vector2 baseGlobal, PlanarJointPose startJoints, Vector2 radialAxis, Vector2 toolDirection, float targetSignedWristDistance, TransferJointSpaceRadialTravelDirection travelDirection, TransferJointSpaceRadialSettings settings, out TransferJointSpaceRadialPath path, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryCreateValidated` |
| 行号 | `TransferJointSpaceRadialPath.cs:L372-L494` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `PlanarArmGeometry geometry`<br>`Vector2 baseGlobal`<br>`PlanarJointPose startJoints`<br>`Vector2 radialAxis`<br>`Vector2 toolDirection`<br>`float targetSignedWristDistance`<br>`TransferJointSpaceRadialTravelDirection travelDirection`<br>`TransferJointSpaceRadialSettings settings`<br>`out TransferJointSpaceRadialPath path`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `path, bestError, bestS, bestIndex, localMaximum, localMinimum, error, i, iteration` |
| 调用的方法 | [代码事实] `Mathf.Max, Mathf.Lerp, SignedWristDistance, Mathf.Abs, Mathf.Min, ValidatePath` |
| 被谁调用 | [代码事实] `TransferJointSpaceRadialPlanner.TryCreateForTargetTcpRadius@L263, TransferJointSpaceRadialPlanner.TryCreateForTargetSignedWristDistance@L324` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 372-383 | `return TryCreateValidated( / geometry, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 385-396 | `public static bool TryCreateForTargetSignedWristDistance( / PlanarArmGeometry geometry, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 397-404 | `path = null; / if (!float.IsFinite(targetSignedWristDistance)) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 406-417 | `if (!TryValidateCommon( / geometry, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 418-429 | `return TryCreateValidated( / geometry, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 430-441 | `out error); / private static bool TryCreateValidated( / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 442-453 | `out TransferJointSpaceRadialPath path, / out string error) / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 454-465 | `TransferJointSpaceRadialTravelDirection.Positive => maxTravel, / TransferJointSpaceRadialTravelDirection.Negative => 0f, / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 466-477 | `minimumS, / maximumS, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 478-485 | `(Mathf.Abs(candidateError - bestError) <= 0.0000001f && / Mathf.Abs(s) < Mathf.Abs(bestS))) / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 487-494 | `float searchStep = / (maximumS - minimumS) / searchSamples; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static bool TryValidateCommon( PlanarArmGeometry geometry, Vector2 baseGlobal, PlanarJointPose startJoints, Vector2 radialAxis, Vector2 toolDirection, TransferJointSpaceRadialSettings settings, out Vector2 axis, out Vector2 direction, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryValidateCommon` |
| 行号 | `TransferJointSpaceRadialPath.cs:L496-L625` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `PlanarArmGeometry geometry`<br>`Vector2 baseGlobal`<br>`PlanarJointPose startJoints`<br>`Vector2 radialAxis`<br>`Vector2 toolDirection`<br>`TransferJointSpaceRadialSettings settings`<br>`out Vector2 axis`<br>`out Vector2 direction`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `axis, direction, error` |
| 调用的方法 | [代码事实] `IsFinite, radialAxis.LengthSquared, toolDirection.LengthSquared, float.IsFinite, Mathf.Abs, settings.JointLimits.Contains, radialAxis.Normalized, toolDirection.Normalized, Mathf.AngleDifference, axis.Angle, direction.Angle, PlanarArmKinematics.WristPosition, Cross, Mathf.Min` |
| 被谁调用 | [代码事实] `TransferJointSpaceRadialPlanner.TryCreateForTargetTcpRadius@L263, TransferJointSpaceRadialPlanner.TryCreateForTargetSignedWristDistance@L324` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 496-507 | `float oneThird = / localMinimum + (localMaximum - localMinimum) / 3f; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 508-519 | `targetSignedWristDistance); / float twoError = Mathf.Abs( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 520-531 | `localMinimum = oneThird; / bestS = (localMinimum + localMaximum) * 0.5f; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 532-539 | `error = / "[JointSpaceRadialInvalid] No 1:-2:1 endpoint reaches the " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 541-550 | `var candidate = new TransferJointSpaceRadialPath( / geometry, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 552-555 | `path = candidate; / error = string.Empty; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 557-568 | `private static bool TryValidateCommon( / PlanarArmGeometry geometry, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 569-580 | `direction = Vector2.Right; / if (!geometry.IsValid \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 581-592 | `return false; / if (!float.IsFinite(settings.EqualLinkTolerance) \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 593-604 | `return false; / if (!float.IsFinite(settings.AlignmentToleranceRadians) \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 605-616 | `settings.SingularEnterDistance < 0f \|\| / !float.IsFinite(settings.SingularExitDistance) \|\| / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 617-625 | `if (!settings.JointLimits.Contains(startJoints)) / error = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |

### `private static bool ValidatePath( TransferJointSpaceRadialPath path, TransferJointSpaceRadialSettings settings, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidatePath` |
| 行号 | `TransferJointSpaceRadialPath.cs:L627-L706` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `TransferJointSpaceRadialPath path`<br>`TransferJointSpaceRadialSettings settings`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `error, previousSigned, i` |
| 调用的方法 | [代码事实] `Mathf.Max, path.SampleByParameter, Mathf.Sign, IsFinite, float.IsFinite, settings.JointLimits.Contains, Mathf.Abs, Mathf.AngleDifference, path.ToolDirection.Angle, Cross` |
| 被谁调用 | [代码事实] `TransferStationMotionPlanner.TryBuild@L303, TransferJointSpaceRadialPlanner.TryCreateValidated@L372` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 627-638 | `axis = radialAxis.Normalized(); / direction = toolDirection.Normalized(); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 640-649 | `if (Mathf.Abs(Mathf.AngleDifference( / startJoints.ToolAngle, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 651-662 | `Vector2 startWrist = / PlanarArmKinematics.WristPosition( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 663-674 | `return false; / float invariantAngle = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 675-682 | `if (invariantAxisError > / settings.AlignmentToleranceRadians) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 684-686 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 688-699 | `private static bool ValidatePath( / TransferJointSpaceRadialPath path, / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 700-706 | `TransferJointSpaceRadialSample sample = / path.SampleByParameter(i / (float)samples); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

### `private static float SignedWristDistance( PlanarArmGeometry geometry, Vector2 baseGlobal, PlanarJointPose startJoints, Vector2 radialAxis, float s)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SignedWristDistance` |
| 行号 | `TransferJointSpaceRadialPath.cs:L708-L726` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `PlanarArmGeometry geometry`<br>`Vector2 baseGlobal`<br>`PlanarJointPose startJoints`<br>`Vector2 radialAxis`<br>`float s` |
| 主要作用 | [代码事实] 实现 `SignedWristDistance` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `PlanarArmKinematics.WristPosition, wrist.Dot` |
| 被谁调用 | [代码事实] `TransferJointSpaceRadialPlanner.TryCreateValidated@L372` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 708-713 | `error = / "[JointSpaceRadialInvalid] Non-finite or joint-limit " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 715-724 | `if (Mathf.Abs(Mathf.AngleDifference( / sample.Joints.ToolAngle, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 726-726 | `float lateral = Mathf.Abs(Cross(` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static float Cross(Vector2 a, Vector2 b)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Cross` |
| 行号 | `TransferJointSpaceRadialPath.cs:L728-L731` |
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
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 728-731 | `sample.WristGlobal - path.BaseGlobal)); / if (lateral > settings.PositionTolerance) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private static bool IsFinite(Vector2 value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsFinite` |
| 行号 | `TransferJointSpaceRadialPath.cs:L733-L737` |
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
| 733-735 | `$"sample {i}/{samples}; lateral={lateral:F6}."; / return false;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 737-737 | `if (i > 0 &&` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static bool IsFinite(PlanarJointPose pose)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsFinite` |
| 行号 | `TransferJointSpaceRadialPath.cs:L739-L744` |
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
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 739-744 | `(sample.SignedWristDistance - previousSigned) * / monotonicSign < -settings.PositionTolerance) / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

## 10. 运行时调用流程

[代码事实] 调用者通过 `TransferJointSpaceRadialSettings()`、`TransferJointSpaceRadialSample()`、`SampleByParameter()`、`SampleByNormalizedDistance()`、`TryCreateForTargetTcpRadius()`、`TryCreateForTargetSignedWristDistance()` 等公开接口取得结果；内部私有方法分解计算和校验。

## 11. 机械或数学含义

[数学解释] 文件中的 `Vector2` 采用 Godot 2D 全局/局部坐标；角度在 API 内通常用弧度，面向 UI/日志时才转为度。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [数学解释] 曲线参数 `t` 等步长通常不对应等距离；弧长表用于把速度意图映射到真实路径距离。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Shared/TransferJointSpaceRadialPath.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
