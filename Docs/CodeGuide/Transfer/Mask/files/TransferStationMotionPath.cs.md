# TransferStationMotionPath.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs`。

## 1. 一句话作用

[代码事实] 构建并采样 Arm1 工位局部的 Radial、Transition、Inline 路径及连续 IK 姿态。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs`。
- [代码事实] 物理行数：703；语法树行数：704。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：运动规划、运动学或约束层。

## 3. 该文件解决什么问题

[代码事实] 构建并采样 Arm1 工位局部的 Radial、Transition、Inline 路径及连续 IK 姿态。
[工程推断] 它把几何意图固化为可验证、可按弧长采样的路径对象，避免控制器逐帧临时拼接几何。

## 4. using 与命名空间

- [代码事实] 显式命名空间：`(global)`。
- [代码事实] 文件没有 `namespace` 声明，因此类型位于 C# 全局命名空间；不能依据目录名虚构命名空间。

| 行 | using | 用途 | 静态检查 |
|---:|---|---|---|
| 1 | `using Godot;` | [代码事实] 使用 Godot 节点、Resource、Vector2、Mathf、Signal 和场景 API。 | 语法文本中检测到相关标识符 |
| 2 | `using System;` | [代码事实] 使用 .NET 基础类型、数学、字符串或异常 API。 | [待确认] 简单文本检查未确认使用；编译器语义检查为准 |
| 3 | `using System.Collections.Generic;` | [代码事实] 使用 List、Dictionary、HashSet 等泛型集合。 | 语法文本中检测到相关标识符 |

## 5. 定义的类型

| 类型 | 种类 | 修饰符 | 基类/接口 | 行号 | 主要职责 |
|---|---|---|---|---:|---|
| `TransferMotionSegmentKind` | enum | `internal` | 无显式基类/接口 | 5-11 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferStationMotionSample` | struct | `internal, readonly` | 无显式基类/接口 | 13-45 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `TransferStationMotionSettings` | struct | `internal, readonly` | 无显式基类/接口 | 47-83 | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| `TransferStationMotionPath` | class | `internal, sealed` | 无显式基类/接口 | 85-299 | [代码事实] 不可变或受控构建的运动路径及其采样数据。 |
| `Segment` | struct | `internal, readonly` | 无显式基类/接口 | 154-234 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferStationMotionPlanner` | class | `internal, static` | 无显式基类/接口 | 301-703 | [代码事实] 把场景几何与约束转换为可执行运动计划。 |

### `TransferMotionSegmentKind`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferMotionSegmentKind` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 没有字段/属性状态 |
| 数学计算 | [代码事实] 是，包含几何、插值、运动学或约束计算 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

#### 枚举成员

[代码事实] `TransferMotionSegmentKind` 表示 路径分段类型。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `Centered` | 按声明顺序 | [代码事实] 工位轴线通过基座中心，仅需对心径向路径。 | [代码事实] 见 `TransferStationMotionPath.cs:L409`；进入/离开条件由这些分支决定。 |
| `Radial` | 按声明顺序 | [代码事实] 保持选定折叠分支的径向伸缩段。 | [代码事实] 见 `TransferStationMotionPath.cs:L456`；进入/离开条件由这些分支决定。 |
| `Transition` | 按声明顺序 | [代码事实] 在径向线与工位直排轴之间调整位置和工具朝向。 | [代码事实] 见 `TransferStationMotionPath.cs:L218`；进入/离开条件由这些分支决定。 |
| `Inline` | 按声明顺序 | [代码事实] 严格沿工位进出轴直线运动。 | [代码事实] 见 `TransferStationMotionPath.cs:L487`；进入/离开条件由这些分支决定。 |

### `TransferStationMotionSample`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferStationMotionSample` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 5 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 是，包含几何、插值、运动学或约束计算 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `TransferStationMotionSettings`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferStationMotionSettings` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 10 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 是，包含几何、插值、运动学或约束计算 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `TransferStationMotionPath`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferStationMotionPath` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 不可变或受控构建的运动路径及其采样数据。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 12 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 是，包含几何、插值、运动学或约束计算 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `Segment`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `Segment` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 11 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `TransferStationMotionPlanner`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferStationMotionPlanner` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 把场景几何与约束转换为可执行运动计划。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 没有字段/属性状态 |
| 数学计算 | [代码事实] 是，包含几何、插值、运动学或约束计算 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

## 6. 继承、组合和引用关系

- [代码事实] `TransferMotionSegmentKind` 没有显式基类或接口。
- [代码事实] `TransferStationMotionSample` 没有显式基类或接口。
- [代码事实] `TransferStationMotionSettings` 没有显式基类或接口。
- [代码事实] `TransferStationMotionPath` 没有显式基类或接口。
- [代码事实] `Segment` 没有显式基类或接口。
- [代码事实] `TransferStationMotionPlanner` 没有显式基类或接口。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`PlanarArmGeometry`、`TransferMotionSegmentKind`。
- [代码事实] 方法中显式创建：`List<float>`、`List<float[]>`、`TransferJointSpaceRadialSettings`、`TransferStationMotionPath`、`TransferStationMotionPath.Segment`、`TransferStationMotionSample`。
- [工程推断] 路径对象组合几何段、累计弧长和关节采样；规划器创建它，控制器只按进度读取。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `TcpGlobal` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferStationMotionSample.TransferStationMotionSample@L21, TransferStationMotionSample.TransferStationMotionSample@L33, TransferStationMotionPath.BuildArcLengthTable@L236, Trans…` | `TransferStationMotionSample.TransferStationMotionSample@L21, TransferStationMotionSample.TransferStationMotionSample@L33` | 对象实例生命周期 |
| `ToolAngle` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferStationMotionSample.TransferStationMotionSample@L21, TransferStationMotionSample.TransferStationMotionSample@L33, TransferStationMotionPlanner.TryBuild@L303, TransferStati…` | `TransferStationMotionSample.TransferStationMotionSample@L21, TransferStationMotionSample.TransferStationMotionSample@L33` | 对象实例生命周期 |
| `Kind` | `TransferMotionSegmentKind` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Kind` 对应的配置、结构化结果或运行数据。 | `TransferStationMotionSample.TransferStationMotionSample@L21, TransferStationMotionSample.TransferStationMotionSample@L33, Segment.Segment@L168, Segment.Segment@L190, Segment.Sampl…` | `TransferStationMotionSample.TransferStationMotionSample@L21, TransferStationMotionSample.TransferStationMotionSample@L33, Segment.Segment@L168, Segment.Segment@L190` | 对象实例生命周期 |
| `HasJointPose` | `bool` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `HasJointPose` 对应的配置、结构化结果或运行数据。 | `TransferStationMotionSample.TransferStationMotionSample@L21, TransferStationMotionSample.TransferStationMotionSample@L33, TransferStationMotionPath.BuildArcLengthTable@L236, Segme…` | `TransferStationMotionSample.TransferStationMotionSample@L21, TransferStationMotionSample.TransferStationMotionSample@L33, Segment.Segment@L168, Segment.Segment@L190` | 对象实例生命周期 |
| `Joints` | `PlanarJointPose` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferStationMotionSample.TransferStationMotionSample@L21, TransferStationMotionSample.TransferStationMotionSample@L33, TransferStationMotionPlanner.ValidatePath@L516` | `TransferStationMotionSample.TransferStationMotionSample@L21, TransferStationMotionSample.TransferStationMotionSample@L33` | 对象实例生命周期 |
| `Geometry` | `PlanarArmGeometry` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Geometry` 对应的配置、结构化结果或运行数据。 | `TransferStationMotionSettings.TransferStationMotionSettings@L60, TransferStationMotionPlanner.TryBuild@L303, TransferStationMotionPlanner.ValidatePath@L516` | `TransferStationMotionSettings.TransferStationMotionSettings@L60` | 对象实例生命周期 |
| `CenterLineTolerance` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferStationMotionSettings.TransferStationMotionSettings@L60, TransferStationMotionPlanner.TryBuild@L303` | `TransferStationMotionSettings.TransferStationMotionSettings@L60` | 对象实例生命周期 |
| `RadialClearance` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `RadialClearance` 对应的配置、结构化结果或运行数据。 | `TransferStationMotionSettings.TransferStationMotionSettings@L60, TransferStationMotionPlanner.TryBuild@L303` | `TransferStationMotionSettings.TransferStationMotionSettings@L60` | 对象实例生命周期 |
| `TransitionTrimDistance` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `TransitionTrimDistance` 对应的配置、结构化结果或运行数据。 | `TransferStationMotionSettings.TransferStationMotionSettings@L60, TransferStationMotionPlanner.TryBuild@L303` | `TransferStationMotionSettings.TransferStationMotionSettings@L60` | 对象实例生命周期 |
| `BezierHandleRatio` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `BezierHandleRatio` 对应的配置、结构化结果或运行数据。 | `TransferStationMotionSettings.TransferStationMotionSettings@L60, TransferStationMotionPlanner.TryBuild@L303` | `TransferStationMotionSettings.TransferStationMotionSettings@L60` | 对象实例生命周期 |
| `WristSingularityMargin` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferStationMotionSettings.TransferStationMotionSettings@L60, TransferStationMotionPlanner.TryBuild@L303, TransferStationMotionPlanner.TryBuildJointSpaceRadialPath@L587` | `TransferStationMotionSettings.TransferStationMotionSettings@L60` | 对象实例生命周期 |
| `MaxRadialJointTravel` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `MaxRadialJointTravel` 对应的配置、结构化结果或运行数据。 | `TransferStationMotionSettings.TransferStationMotionSettings@L60, TransferStationMotionPlanner.TryBuildJointSpaceRadialPath@L587` | `TransferStationMotionSettings.TransferStationMotionSettings@L60` | 对象实例生命周期 |
| `ResidualTolerance` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferStationMotionSettings.TransferStationMotionSettings@L60, TransferStationMotionPlanner.TryBuild@L303, TransferStationMotionPlanner.ValidatePath@L516, TransferStationMotionP…` | `TransferStationMotionSettings.TransferStationMotionSettings@L60` | 对象实例生命周期 |
| `JointStepLimit` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferStationMotionSettings.TransferStationMotionSettings@L60, TransferStationMotionPlanner.ValidatePath@L516` | `TransferStationMotionSettings.TransferStationMotionSettings@L60` | 对象实例生命周期 |
| `ValidationSamples` | `int` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `ValidationSamples` 对应的配置、结构化结果或运行数据。 | `TransferStationMotionSettings.TransferStationMotionSettings@L60, TransferStationMotionPlanner.ValidatePath@L516, TransferStationMotionPlanner.TryBuildJointSpaceRadialPath@L587` | `TransferStationMotionSettings.TransferStationMotionSettings@L60` | 对象实例生命周期 |
| `_segments` | `List<Segment>` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferStationMotionPath.TransferStationMotionPath@L101, TransferStationMotionPath.Sample@L136` | `TransferStationMotionPath.TransferStationMotionPath@L101` | 节点或对象实例运行期 |
| `_segmentLengths` | `List<float>` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferStationMotionPath.TransferStationMotionPath@L101, TransferStationMotionPath.Sample@L136, TransferStationMotionPath.SegmentParameterAtDistance@L252` | `TransferStationMotionPath.TransferStationMotionPath@L101` | 节点或对象实例运行期 |
| `_segmentArcLengthTables` | `List<float[]>` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferStationMotionPath.TransferStationMotionPath@L101, TransferStationMotionPath.SegmentParameterAtDistance@L252` | `TransferStationMotionPath.TransferStationMotionPath@L101` | 节点或对象实例运行期 |
| `BaseGlobal` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferStationMotionPath.TransferStationMotionPath@L101, TransferStationMotionPlanner.ValidatePath@L516` | `TransferStationMotionPath.TransferStationMotionPath@L101` | 对象实例生命周期 |
| `TargetGlobal` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferStationMotionPath.TransferStationMotionPath@L101` | `TransferStationMotionPath.TransferStationMotionPath@L101` | 对象实例生命周期 |
| `HomeGlobal` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferStationMotionPath.TransferStationMotionPath@L101` | `TransferStationMotionPath.TransferStationMotionPath@L101` | 对象实例生命周期 |
| `InlineStartGlobal` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferStationMotionPath.TransferStationMotionPath@L101` | `TransferStationMotionPath.TransferStationMotionPath@L101` | 对象实例生命周期 |
| `MotionDirection` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `MotionDirection` 对应的配置、结构化结果或运行数据。 | `TransferStationMotionPath.TransferStationMotionPath@L101, TransferStationMotionPlanner.ValidatePath@L516` | `TransferStationMotionPath.TransferStationMotionPath@L101` | 对象实例生命周期 |
| `IsCentered` | `bool` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `IsCentered` 对应的配置、结构化结果或运行数据。 | `TransferStationMotionPath.TransferStationMotionPath@L101` | `TransferStationMotionPath.TransferStationMotionPath@L101` | 对象实例生命周期 |
| `HomeJoints` | `PlanarJointPose` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `HomeJoints` 对应的配置、结构化结果或运行数据。 | `TransferStationMotionPath.TransferStationMotionPath@L101` | `TransferStationMotionPath.TransferStationMotionPath@L101` | 对象实例生命周期 |
| `PreferredBendSign` | `int` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `PreferredBendSign` 对应的配置、结构化结果或运行数据。 | `TransferStationMotionPath.TransferStationMotionPath@L101` | `TransferStationMotionPath.TransferStationMotionPath@L101` | 对象实例生命周期 |
| `TotalLength` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `TotalLength` 对应的配置、结构化结果或运行数据。 | `TransferStationMotionPath.TransferStationMotionPath@L101, TransferStationMotionPath.Sample@L136` | `TransferStationMotionPath.TransferStationMotionPath@L101` | 对象实例生命周期 |
| `A` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `A` 对应的配置、结构化结果或运行数据。 | `TransferStationMotionPath.BuildArcLengthTable@L236, Segment.Segment@L168, Segment.Segment@L190, Segment.Sample@L213` | `Segment.Segment@L168, Segment.Segment@L190` | 对象实例生命周期 |
| `B` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `B` 对应的配置、结构化结果或运行数据。 | `Segment.Segment@L168, Segment.Segment@L190, Segment.Sample@L213` | `Segment.Segment@L168, Segment.Segment@L190` | 对象实例生命周期 |
| `ControlA` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `ControlA` 对应的配置、结构化结果或运行数据。 | `Segment.Segment@L168, Segment.Segment@L190, Segment.Sample@L213` | `Segment.Segment@L168, Segment.Segment@L190` | 对象实例生命周期 |
| `ControlB` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `ControlB` 对应的配置、结构化结果或运行数据。 | `Segment.Segment@L168, Segment.Segment@L190, Segment.Sample@L213` | `Segment.Segment@L168, Segment.Segment@L190` | 对象实例生命周期 |
| `AngleA` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `Segment.Segment@L168, Segment.Segment@L190, Segment.Sample@L213` | `Segment.Segment@L168, Segment.Segment@L190` | 对象实例生命周期 |
| `AngleB` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `Segment.Segment@L168, Segment.Segment@L190, Segment.Sample@L213` | `Segment.Segment@L168, Segment.Segment@L190` | 对象实例生命周期 |
| `Kind` | `TransferMotionSegmentKind` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Kind` 对应的配置、结构化结果或运行数据。 | `TransferStationMotionSample.TransferStationMotionSample@L21, TransferStationMotionSample.TransferStationMotionSample@L33, Segment.Segment@L168, Segment.Segment@L190, Segment.Sampl…` | `TransferStationMotionSample.TransferStationMotionSample@L21, TransferStationMotionSample.TransferStationMotionSample@L33, Segment.Segment@L168, Segment.Segment@L190` | 对象实例生命周期 |
| `UseBezier` | `bool` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `UseBezier` 对应的配置、结构化结果或运行数据。 | `TransferStationMotionPath.BuildArcLengthTable@L236, Segment.Segment@L168, Segment.Segment@L190, Segment.Sample@L213` | `Segment.Segment@L168, Segment.Segment@L190` | 对象实例生命周期 |
| `HasJointPose` | `bool` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `HasJointPose` 对应的配置、结构化结果或运行数据。 | `TransferStationMotionSample.TransferStationMotionSample@L21, TransferStationMotionSample.TransferStationMotionSample@L33, TransferStationMotionPath.BuildArcLengthTable@L236, Segme…` | `TransferStationMotionSample.TransferStationMotionSample@L21, TransferStationMotionSample.TransferStationMotionSample@L33, Segment.Segment@L168, Segment.Segment@L190` | 对象实例生命周期 |
| `JointsA` | `PlanarJointPose` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `Segment.Segment@L168, Segment.Segment@L190, Segment.Sample@L213` | `Segment.Segment@L168, Segment.Segment@L190` | 对象实例生命周期 |
| `JointsB` | `PlanarJointPose` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `Segment.Segment@L168, Segment.Segment@L190, Segment.Sample@L213` | `Segment.Segment@L168, Segment.Segment@L190` | 对象实例生命周期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public TransferStationMotionSample( Vector2 tcpGlobal, float toolAngle, TransferMotionSegmentKind kind)` | 21-31 | `public` / instance | `(constructor)` | [代码事实] 实现 `TransferStationMotionSample` 对应的局部计算、状态转换或辅助操作。 |
| `public TransferStationMotionSample( Vector2 tcpGlobal, float toolAngle, TransferMotionSegmentKind kind, PlanarJointPose joints)` | 33-44 | `public` / instance | `(constructor)` | [代码事实] 实现 `TransferStationMotionSample` 对应的局部计算、状态转换或辅助操作。 |
| `public TransferStationMotionSettings( PlanarArmGeometry geometry, float centerLineTolerance, float radialClearance, float transitionTrimDistance, float bezierHandleRatio, float wristSingularityMargin, float maxRadialJointTravel, float residualTolerance, float jointStepLimit, int validationSamples)` | 60-82 | `public` / instance | `(constructor)` | [代码事实] 实现 `TransferStationMotionSettings` 对应的局部计算、状态转换或辅助操作。 |
| `internal TransferStationMotionPath( List<Segment> segments, Vector2 baseGlobal, Vector2 targetGlobal, Vector2 homeGlobal, Vector2 inlineStartGlobal, Vector2 motionDirection, bool isCentered, PlanarJointPose homeJoints, int preferredBendSign)` | 101-134 | `internal` / instance | `(constructor)` | [代码事实] 实现 `TransferStationMotionPath` 对应的局部计算、状态转换或辅助操作。 |
| `public TransferStationMotionSample Sample(float normalizedT)` | 136-152 | `public` / instance | `TransferStationMotionSample` | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| `public Segment( Vector2 a, Vector2 b, float angleA, float angleB, TransferMotionSegmentKind kind, PlanarJointPose jointsA, PlanarJointPose jointsB)` | 168-188 | `public` / instance | `(constructor)` | [代码事实] 实现 `Segment` 对应的局部计算、状态转换或辅助操作。 |
| `public Segment( Vector2 a, Vector2 controlA, Vector2 controlB, Vector2 b, float angleA, float angleB, TransferMotionSegmentKind kind, bool useBezier)` | 190-211 | `public` / instance | `(constructor)` | [代码事实] 实现 `Segment` 对应的局部计算、状态转换或辅助操作。 |
| `public TransferStationMotionSample Sample(float t)` | 213-233 | `public` / instance | `TransferStationMotionSample` | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| `private static float[] BuildArcLengthTable(Segment segment)` | 236-250 | `private` / static | `float[]` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| `private float SegmentParameterAtDistance( int segmentIndex, float distance)` | 252-278 | `private` / instance | `float` | [代码事实] 实现 `SegmentParameterAtDistance` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 CubicBezier( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)` | 280-292 | `private` / static | `Vector2` | [代码事实] 实现 `CubicBezier` 对应的局部计算、状态转换或辅助操作。 |
| `private static float QuinticSmoothStep(float t)` | 294-298 | `private` / static | `float` | [代码事实] 实现 `QuinticSmoothStep` 对应的局部计算、状态转换或辅助操作。 |
| `public static bool TryBuild( Vector2 baseGlobal, Vector2 targetGlobal, Vector2 homeGlobal, Vector2 inlineStartGlobal, PlanarJointPose parkReference, int preferredBendSign, TransferStationMotionSettings settings, out TransferStationMotionPath path, out string error)` | 303-514 | `public` / static | `bool` | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| `private static bool ValidatePath( TransferStationMotionPath path, PlanarJointPose reference, int preferredBendSign, TransferStationMotionSettings settings, out string error)` | 516-585 | `private` / static | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private static bool TryBuildJointSpaceRadialPath( PlanarArmGeometry geometry, Vector2 baseGlobal, PlanarJointPose home, Vector2 radialDirection, float targetRadius, TransferStationMotionSettings settings, out TransferJointSpaceRadialPath path, out string error)` | 587-625 | `private` / static | `bool` | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| `private static float SmoothRadialTargetRadius( float reachableRadius, float requestedRadius, float minimumRadius, float toolRadius, float singularityMargin)` | 627-650 | `private` / static | `float` | [代码事实] 实现 `SmoothRadialTargetRadius` 对应的局部计算、状态转换或辅助操作。 |
| `private static void BuildBezierControls( Vector2 a, Vector2 b, Vector2 tangentA, Vector2 tangentB, float handleRatio, out Vector2 controlA, out Vector2 controlB)` | 652-676 | `private` / static | `void` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| `private static Vector2 SafeNormalize(Vector2 value, Vector2 fallback)` | 678-685 | `private` / static | `Vector2` | [代码事实] 实现 `SafeNormalize` 对应的局部计算、状态转换或辅助操作。 |
| `private static float Cross(Vector2 a, Vector2 b)` | 687-690 | `private` / static | `float` | [代码事实] 实现 `Cross` 对应的局部计算、状态转换或辅助操作。 |
| `private static bool IsFinite(Vector2 value)` | 692-695 | `private` / static | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| `private static bool IsFinite(PlanarJointPose pose)` | 697-702 | `private` / static | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-4 | `using Godot; / using System; / …` | [代码事实] 引入本块所需命名空间。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 5-12 | `internal enum TransferMotionSegmentKind / Centered, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 13-14 | `internal readonly struct TransferStationMotionSample` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 15-15 | `public readonly Vector2 TcpGlobal;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 16-16 | `public readonly float ToolAngle;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 17-17 | `public readonly TransferMotionSegmentKind Kind;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 18-18 | `public readonly bool HasJointPose;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 19-20 | `public readonly PlanarJointPose Joints;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 47-48 | `internal readonly struct TransferStationMotionSettings` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 49-49 | `public readonly PlanarArmGeometry Geometry;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 50-50 | `public readonly float CenterLineTolerance;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 51-51 | `public readonly float RadialClearance;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 52-52 | `public readonly float TransitionTrimDistance;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 53-53 | `public readonly float BezierHandleRatio;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 54-54 | `public readonly float WristSingularityMargin;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 55-55 | `public readonly float MaxRadialJointTravel;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 56-56 | `public readonly float ResidualTolerance;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 57-57 | `public readonly float JointStepLimit;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 58-59 | `public readonly int ValidationSamples;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 85-86 | `internal sealed class TransferStationMotionPath` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 87-87 | `private readonly List<Segment> _segments;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 88-88 | `private readonly List<float> _segmentLengths;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 89-90 | `private readonly List<float[]> _segmentArcLengthTables;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 91-91 | `public Vector2 BaseGlobal { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 92-92 | `public Vector2 TargetGlobal { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 93-93 | `public Vector2 HomeGlobal { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 94-94 | `public Vector2 InlineStartGlobal { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 95-95 | `public Vector2 MotionDirection { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 96-96 | `public bool IsCentered { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 97-97 | `public PlanarJointPose HomeJoints { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 98-98 | `public int PreferredBendSign { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 99-100 | `public float TotalLength { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 154-155 | `internal readonly struct Segment` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 156-156 | `public readonly Vector2 A;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 157-157 | `public readonly Vector2 B;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 158-158 | `public readonly Vector2 ControlA;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 159-159 | `public readonly Vector2 ControlB;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 160-160 | `public readonly float AngleA;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 161-161 | `public readonly float AngleB;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 162-162 | `public readonly TransferMotionSegmentKind Kind;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 163-163 | `public readonly bool UseBezier;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 164-164 | `public readonly bool HasJointPose;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 165-165 | `public readonly PlanarJointPose JointsA;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 166-167 | `public readonly PlanarJointPose JointsB;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 301-302 | `internal static class TransferStationMotionPlanner` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public TransferStationMotionSample( Vector2 tcpGlobal, float toolAngle, TransferMotionSegmentKind kind)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TransferStationMotionSample` |
| 行号 | `TransferStationMotionPath.cs:L21-L31` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `Vector2 tcpGlobal`<br>`float toolAngle`<br>`TransferMotionSegmentKind kind` |
| 主要作用 | [代码事实] 实现 `TransferStationMotionSample` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `TcpGlobal, ToolAngle, Kind, HasJointPose, Joints` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 21-31 | `public TransferStationMotionSample( / Vector2 tcpGlobal, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `public TransferStationMotionSample( Vector2 tcpGlobal, float toolAngle, TransferMotionSegmentKind kind, PlanarJointPose joints)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TransferStationMotionSample` |
| 行号 | `TransferStationMotionPath.cs:L33-L44` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `Vector2 tcpGlobal`<br>`float toolAngle`<br>`TransferMotionSegmentKind kind`<br>`PlanarJointPose joints` |
| 主要作用 | [代码事实] 实现 `TransferStationMotionSample` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `TcpGlobal, ToolAngle, Kind, HasJointPose, Joints` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 33-44 | `public TransferStationMotionSample( / Vector2 tcpGlobal, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `public TransferStationMotionSettings( PlanarArmGeometry geometry, float centerLineTolerance, float radialClearance, float transitionTrimDistance, float bezierHandleRatio, float wristSingularityMargin, float maxRadialJointTravel, float residualTolerance, float jointStepLimit, int validationSamples)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TransferStationMotionSettings` |
| 行号 | `TransferStationMotionPath.cs:L60-L82` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `PlanarArmGeometry geometry`<br>`float centerLineTolerance`<br>`float radialClearance`<br>`float transitionTrimDistance`<br>`float bezierHandleRatio`<br>`float wristSingularityMargin`<br>`float maxRadialJointTravel`<br>`float residualTolerance`<br>`float jointStepLimit`<br>`int validationSamples` |
| 主要作用 | [代码事实] 实现 `TransferStationMotionSettings` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Geometry, CenterLineTolerance, RadialClearance, TransitionTrimDistance, BezierHandleRatio, WristSingularityMargin, MaxRadialJointTravel, ResidualTolerance, JointStepLimit, ValidationSamples` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 60-71 | `public TransferStationMotionSettings( / PlanarArmGeometry geometry, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 72-82 | `Geometry = geometry; / CenterLineTolerance = centerLineTolerance; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `internal TransferStationMotionPath( List<Segment> segments, Vector2 baseGlobal, Vector2 targetGlobal, Vector2 homeGlobal, Vector2 inlineStartGlobal, Vector2 motionDirection, bool isCentered, PlanarJointPose homeJoints, int preferredBendSign)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TransferStationMotionPath` |
| 行号 | `TransferStationMotionPath.cs:L101-L134` |
| 访问级别 | `internal` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `List<Segment> segments`<br>`Vector2 baseGlobal`<br>`Vector2 targetGlobal`<br>`Vector2 homeGlobal`<br>`Vector2 inlineStartGlobal`<br>`Vector2 motionDirection`<br>`bool isCentered`<br>`PlanarJointPose homeJoints`<br>`int preferredBendSign` |
| 主要作用 | [代码事实] 实现 `TransferStationMotionPath` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_segments, _segmentLengths, _segmentArcLengthTables, BaseGlobal, TargetGlobal, HomeGlobal, InlineStartGlobal, MotionDirection, IsCentered, HomeJoints, PreferredBendSign, total, TotalLength` |
| 调用的方法 | [代码事实] `BuildArcLengthTable, Mathf.Max, _segmentArcLengthTables.Add, _segmentLengths.Add` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 101-112 | `internal TransferStationMotionPath( / List<Segment> segments, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 113-122 | `_segmentLengths = new List<float>(segments.Count); / _segmentArcLengthTables = new List<float[]>(segments.Count); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 124-134 | `float total = 0f; / foreach (Segment segment in segments) / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `public TransferStationMotionSample Sample(float normalizedT)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Sample` |
| 行号 | `TransferStationMotionPath.cs:L136-L152` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `TransferStationMotionSample` |
| 参数 | `float normalizedT` |
| 主要作用 | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `TransferStationMotionSample` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `distance, i` |
| 调用的方法 | [代码事实] `Mathf.Clamp, SegmentParameterAtDistance, segment.Sample, _segments[^1].Sample` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferStationMotionPath.Sample@L136, TransferStationMotionPath.BuildArcLengthTable@L236, TransferStationMotionPlanner.ValidatePath@L516` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 136-147 | `public TransferStationMotionSample Sample(float normalizedT) / float distance = Mathf.Clamp(normalizedT, 0f, 1f) * TotalLength; / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 148-152 | `distance -= length; / return _segments[^1].Sample(1f);` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public Segment( Vector2 a, Vector2 b, float angleA, float angleB, TransferMotionSegmentKind kind, PlanarJointPose jointsA, PlanarJointPose jointsB)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Segment` |
| 行号 | `TransferStationMotionPath.cs:L168-L188` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `Vector2 a`<br>`Vector2 b`<br>`float angleA`<br>`float angleB`<br>`TransferMotionSegmentKind kind`<br>`PlanarJointPose jointsA`<br>`PlanarJointPose jointsB` |
| 主要作用 | [代码事实] 实现 `Segment` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `A, B, ControlA, ControlB, AngleA, AngleB, Kind, UseBezier, HasJointPose, JointsA, JointsB` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 168-179 | `public Segment( / Vector2 a, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 180-188 | `ControlB = b; / AngleA = angleA; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public Segment( Vector2 a, Vector2 controlA, Vector2 controlB, Vector2 b, float angleA, float angleB, TransferMotionSegmentKind kind, bool useBezier)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Segment` |
| 行号 | `TransferStationMotionPath.cs:L190-L211` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `Vector2 a`<br>`Vector2 controlA`<br>`Vector2 controlB`<br>`Vector2 b`<br>`float angleA`<br>`float angleB`<br>`TransferMotionSegmentKind kind`<br>`bool useBezier` |
| 主要作用 | [代码事实] 实现 `Segment` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `A, B, ControlA, ControlB, AngleA, AngleB, Kind, UseBezier, HasJointPose, JointsA, JointsB` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 190-201 | `public Segment( / Vector2 a, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 202-211 | `ControlA = controlA; / ControlB = controlB; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public TransferStationMotionSample Sample(float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Sample` |
| 行号 | `TransferStationMotionPath.cs:L213-L233` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `TransferStationMotionSample` |
| 参数 | `float t` |
| 主要作用 | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `TransferStationMotionSample` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `CubicBezier, A.Lerp, QuinticSmoothStep, Mathf.LerpAngle, Mathf.Lerp` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferStationMotionPath.Sample@L136, TransferStationMotionPath.BuildArcLengthTable@L236, TransferStationMotionPlanner.ValidatePath@L516` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 213-224 | `public TransferStationMotionSample Sample(float t) / Vector2 position = UseBezier / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 225-233 | `if (!HasJointPose) / return new TransferStationMotionSample(position, angle, Kind); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static float[] BuildArcLengthTable(Segment segment)`

| 项目 | 内容 |
|---|---|
| 方法名 | `BuildArcLengthTable` |
| 行号 | `TransferStationMotionPath.cs:L236-L250` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float[]` |
| 参数 | `Segment segment` |
| 主要作用 | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float[]` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `cumulativeLengths[i], previous, i` |
| 调用的方法 | [代码事实] `segment.Sample, previous.DistanceTo` |
| 被谁调用 | [代码事实] `TransferStationMotionPath.TransferStationMotionPath@L101` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 236-247 | `private static float[] BuildArcLengthTable(Segment segment) / int samples = segment.UseBezier \|\| segment.HasJointPose ? 96 : 1; / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 248-250 | `return cumulativeLengths;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private float SegmentParameterAtDistance( int segmentIndex, float distance)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SegmentParameterAtDistance` |
| 行号 | `TransferStationMotionPath.cs:L252-L278` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `int segmentIndex`<br>`float distance` |
| 主要作用 | [代码事实] 实现 `SegmentParameterAtDistance` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `distance, low, high` |
| 调用的方法 | [代码事实] `Mathf.Max, Mathf.Clamp` |
| 被谁调用 | [代码事实] `TransferStationMotionPath.Sample@L136, ProceduralTransferController.SamplePath@L2623` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 252-260 | `private float SegmentParameterAtDistance( / int segmentIndex, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 262-271 | `int low = 0; / int high = table.Length - 1; / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 273-278 | `float intervalLength = table[high] - table[low]; / float fraction = intervalLength <= 0.000001f / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static Vector2 CubicBezier( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `CubicBezier` |
| 行号 | `TransferStationMotionPath.cs:L280-L292` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `Vector2 p0`<br>`Vector2 p1`<br>`Vector2 p2`<br>`Vector2 p3`<br>`float t` |
| 主要作用 | [代码事实] 实现 `CubicBezier` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `Segment.Sample@L213` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 280-291 | `private static Vector2 CubicBezier( / Vector2 p0, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 292-292 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static float QuinticSmoothStep(float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `QuinticSmoothStep` |
| 行号 | `TransferStationMotionPath.cs:L294-L298` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `float t` |
| 主要作用 | [代码事实] 实现 `QuinticSmoothStep` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `t` |
| 调用的方法 | [代码事实] `Mathf.Clamp` |
| 被谁调用 | [代码事实] `Segment.Sample@L213, ProceduralTransferController.ValidateInlineJunctionKinematics@L2044, ProceduralTransferController.SampleSegment@L2653` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 294-298 | `private static float QuinticSmoothStep(float t) / t = Mathf.Clamp(t, 0f, 1f); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `public static bool TryBuild( Vector2 baseGlobal, Vector2 targetGlobal, Vector2 homeGlobal, Vector2 inlineStartGlobal, PlanarJointPose parkReference, int preferredBendSign, TransferStationMotionSettings settings, out TransferStationMotionPath path, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryBuild` |
| 行号 | `TransferStationMotionPath.cs:L303-L514` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `Vector2 baseGlobal`<br>`Vector2 targetGlobal`<br>`Vector2 homeGlobal`<br>`Vector2 inlineStartGlobal`<br>`PlanarJointPose parkReference`<br>`int preferredBendSign`<br>`TransferStationMotionSettings settings`<br>`out TransferStationMotionPath path`<br>`out string error` |
| 主要作用 | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `path, error, motionDirection, radialDirection, continuationBendSign` |
| 调用的方法 | [代码事实] `IsFinite, motionDirection.LengthSquared, radialDirection.LengthSquared, motionDirection.Normalized, radialDirection.Normalized, Mathf.Abs, Cross, Mathf.Max, (centered ? motionDirection : radialDirection).Angle, PlanarArmKinematics.Solve, (homeGlobal - baseGlobal).Length, (targetGlobal - baseGlobal).Dot, TryBuildJointSpaceRadialPath, radialPath.SampleByParameter, PlanarArmKinematics.PhysicalBendSign, radialEndGlobal.DistanceTo, segments.Add, inlineOffset.Length, inlineOffset.Dot, Mathf.Clamp, Mathf.Min, SmoothRadialTargetRadius, settings.Geometry.ToolLocalOffset.Length, SafeNormalize, BuildBezierControls, motionDirection.Angle, ValidatePath` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryBuildArm1StationPath@L3350` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 303-314 | `public static bool TryBuild( / Vector2 baseGlobal, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 315-323 | `if (!settings.Geometry.IsValid \|\| / !IsFinite(baseGlobal) \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 325-334 | `Vector2 motionDirection = targetGlobal - inlineStartGlobal; / Vector2 radialDirection = homeGlobal - baseGlobal; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 336-347 | `Vector2 targetOffset = targetGlobal - baseGlobal; / bool centered = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 348-357 | `PlanarJointLimits.Unbounded, / radialDirection, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 359-365 | `if (homeResult.PositionResidual > settings.ResidualTolerance) / error = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 367-371 | `PlanarJointPose homeJoints = homeResult.Pose; / int continuationBendSign = preferredBendSign; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 373-384 | `if (centered) / float targetRadius = (targetGlobal - baseGlobal).Dot(radialDirection); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 385-396 | `error = / "Centered radial endpoint misses the requested station: " + / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 397-402 | `error = / $"Centered radial endpoint misses the station by " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 404-415 | `segments.Add(new TransferStationMotionPath.Segment( / homeGlobal, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 416-427 | `float inlineRadius = inlineOffset.Length(); / float inlineProjection = inlineOffset.Dot(radialDirection); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 428-439 | `reachableRadius, / reachableRadius - trim, / …` | [代码事实] 检查条件并选择失败或分支路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 440-451 | `out TransferJointSpaceRadialPath radialPath, / out error)) / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 452-458 | `homeGlobal, / radialEndGlobal, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 460-471 | `Vector2 radialTangent = SafeNormalize( / radialEndGlobal - homeGlobal, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 472-483 | `radialEndGlobal, / controlA, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 484-489 | `targetGlobal, / motionDirection.Angle(), / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 491-502 | `path = new TransferStationMotionPath( / segments, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 503-510 | `parkReference, / continuationBendSign, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 512-514 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static bool ValidatePath( TransferStationMotionPath path, PlanarJointPose reference, int preferredBendSign, TransferStationMotionSettings settings, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidatePath` |
| 行号 | `TransferStationMotionPath.cs:L516-L585` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `TransferStationMotionPath path`<br>`PlanarJointPose reference`<br>`int preferredBendSign`<br>`TransferStationMotionSettings settings`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `pose, residual, error, previous, i` |
| 调用的方法 | [代码事实] `Mathf.Max, path.Sample, PlanarArmKinematics.Forward(                     settings.Geometry,                     pose,                     path.BaseGlobal).DistanceTo, PlanarArmKinematics.Forward, PlanarArmKinematics.Solve, IsFinite, Mathf.Abs` |
| 被谁调用 | [代码事实] `TransferStationMotionPlanner.TryBuild@L303, TransferJointSpaceRadialPlanner.TryCreateValidated@L372` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 由关节角和连杆长度重建 TCP，用于显示或残差校验。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 516-527 | `private static bool ValidatePath( / TransferStationMotionPath path, / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 528-539 | `PlanarJointPose pose; / float residual; / …` | [代码事实] 检查条件并选择失败或分支路径；执行正运动学或残差复核；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 540-551 | `PlanarIkResult result = PlanarArmKinematics.Solve( / settings.Geometry, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 552-559 | `error = / $"Generated {sample.Kind} path is not exactly reachable at " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 561-567 | `if (!IsFinite(pose) \|\| residual > settings.ResidualTolerance) / error = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 569-578 | `if (i > 0 && / (Mathf.Abs(pose.Theta1 - previous.Theta1) > settings.JointStepLimit \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 580-585 | `previous = pose; / error = string.Empty; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static bool TryBuildJointSpaceRadialPath( PlanarArmGeometry geometry, Vector2 baseGlobal, PlanarJointPose home, Vector2 radialDirection, float targetRadius, TransferStationMotionSettings settings, out TransferJointSpaceRadialPath path, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryBuildJointSpaceRadialPath` |
| 行号 | `TransferStationMotionPath.cs:L587-L625` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `PlanarArmGeometry geometry`<br>`Vector2 baseGlobal`<br>`PlanarJointPose home`<br>`Vector2 radialDirection`<br>`float targetRadius`<br>`TransferStationMotionSettings settings`<br>`out TransferJointSpaceRadialPath path`<br>`out string error` |
| 主要作用 | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Max, Mathf.DegToRad, TransferJointSpaceRadialPlanner.TryCreateForTargetTcpRadius` |
| 被谁调用 | [代码事实] `TransferStationMotionPlanner.TryBuild@L303` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 587-598 | `private static bool TryBuildJointSpaceRadialPath( / PlanarArmGeometry geometry, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 599-610 | `0.001f); / var radialSettings = new TransferJointSpaceRadialSettings( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 611-622 | `Mathf.Max(settings.WristSingularityMargin, 0.001f), / false, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 623-625 | `out path, / out error);` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static float SmoothRadialTargetRadius( float reachableRadius, float requestedRadius, float minimumRadius, float toolRadius, float singularityMargin)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SmoothRadialTargetRadius` |
| 行号 | `TransferStationMotionPath.cs:L627-L650` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `float reachableRadius`<br>`float requestedRadius`<br>`float minimumRadius`<br>`float toolRadius`<br>`float singularityMargin` |
| 主要作用 | [代码事实] 实现 `SmoothRadialTargetRadius` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Max, Mathf.Clamp, Mathf.Min` |
| 被谁调用 | [代码事实] `TransferStationMotionPlanner.TryBuild@L303, ProceduralTransferController.BuildLegacyOffsetPath@L1080` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 627-638 | `private static float SmoothRadialTargetRadius( / float reachableRadius, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 639-650 | `float bestAvailableAfterSingularity = / Mathf.Min(afterSingularity, reachableRadius); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private static void BuildBezierControls( Vector2 a, Vector2 b, Vector2 tangentA, Vector2 tangentB, float handleRatio, out Vector2 controlA, out Vector2 controlB)`

| 项目 | 内容 |
|---|---|
| 方法名 | `BuildBezierControls` |
| 行号 | `TransferStationMotionPath.cs:L652-L676` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `Vector2 a`<br>`Vector2 b`<br>`Vector2 tangentA`<br>`Vector2 tangentB`<br>`float handleRatio`<br>`out Vector2 controlA`<br>`out Vector2 controlB` |
| 主要作用 | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `controlA, controlB, tangentA, tangentB` |
| 调用的方法 | [代码事实] `a.DistanceTo, SafeNormalize, Mathf.Min, Mathf.Clamp` |
| 被谁调用 | [代码事实] `TransferStationMotionPlanner.TryBuild@L303` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 652-663 | `private static void BuildBezierControls( / Vector2 a, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 664-667 | `controlA = a; / controlB = b; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 669-676 | `tangentA = SafeNormalize(tangentA, b - a); / tangentB = SafeNormalize(tangentB, b - a); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private static Vector2 SafeNormalize(Vector2 value, Vector2 fallback)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SafeNormalize` |
| 行号 | `TransferStationMotionPath.cs:L678-L685` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `Vector2 value`<br>`Vector2 fallback` |
| 主要作用 | [代码事实] 实现 `SafeNormalize` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `value.LengthSquared, value.Normalized, fallback.LengthSquared, fallback.Normalized` |
| 被谁调用 | [代码事实] `TransferStationMotionPlanner.TryBuild@L303, TransferStationMotionPlanner.BuildBezierControls@L652, ProceduralTransferController.DrawPlannerArrow@L699, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.TryPlanOptimizedInlineJunction@L1209, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.PreferredBendSignForStation@L1858, ProceduralTransferController.TryBuildG2BezierControls@L2294, ProceduralTransferController.UpdateBendPreference@L2554, ProceduralTransferController.SelectBendPreferenceForHome@L2570, ProceduralTransferController.SolveIk@L2739, PlanarArmKinematics.Solve@L203` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 678-685 | `private static Vector2 SafeNormalize(Vector2 value, Vector2 fallback) / if (value.LengthSquared() > 0.000001f) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static float Cross(Vector2 a, Vector2 b)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Cross` |
| 行号 | `TransferStationMotionPath.cs:L687-L690` |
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
| 687-690 | `private static float Cross(Vector2 a, Vector2 b) / return a.X * b.Y - a.Y * b.X;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static bool IsFinite(Vector2 value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsFinite` |
| 行号 | `TransferStationMotionPath.cs:L692-L695` |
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
| 692-695 | `private static bool IsFinite(Vector2 value) / return float.IsFinite(value.X) && float.IsFinite(value.Y);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

### `private static bool IsFinite(PlanarJointPose pose)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsFinite` |
| 行号 | `TransferStationMotionPath.cs:L697-L702` |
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
| 697-702 | `private static bool IsFinite(PlanarJointPose pose) / return float.IsFinite(pose.Theta1) && / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

## 10. 运行时调用流程

[代码事实] 调用者通过 `TransferStationMotionSample()`、`TransferStationMotionSettings()`、`Sample()`、`Segment()`、`TryBuild()` 等公开接口取得结果；内部私有方法分解计算和校验。

## 11. 机械或数学含义

[数学解释] 工位路径由径向段、过渡曲线和严格轴向直排段组成；每个样本同时包含 TCP 位置、工具方向和连续关节姿态。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [数学解释] 曲线参数 `t` 等步长通常不对应等距离；弧长表用于把速度意图映射到真实路径距离。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
