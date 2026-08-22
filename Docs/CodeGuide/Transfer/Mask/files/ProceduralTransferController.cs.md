# ProceduralTransferController.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs`。

## 1. 一句话作用

[代码事实] 程序化单臂单叉 Demo 主控制器，构建径向、五次 Bézier 过渡和直排轨迹并执行连续 IK。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs`。
- [代码事实] 物理行数：3276；语法树行数：3277。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：场景编排与运行控制层。

## 3. 该文件解决什么问题

[代码事实] 程序化单臂单叉 Demo 主控制器，构建径向、五次 Bézier 过渡和直排轨迹并执行连续 IK。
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
| `ProceduralTransferController` | class | `public, partial` | `Node2D` | 5-3276 | [代码事实] 场景控制器，保存运行状态并协调规划、节点写入和 UI。 |
| `RunState` | enum | `private` | 无显式基类/接口 | 106-114 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `SegmentKind` | enum | `private` | 无显式基类/接口 | 116-124 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `SegmentCurveKind` | enum | `private` | 无显式基类/接口 | 126-130 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `InlinePlannerMode` | enum | `public` | 无显式基类/接口 | 132-136 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransitionOrientationMode` | enum | `public` | 无显式基类/接口 | 138-142 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `StationSide` | enum | `private` | 无显式基类/接口 | 144-151 | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| `PathSegment` | struct | `private, readonly` | 无显式基类/接口 | 153-257 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `PoseSample` | struct | `private, readonly` | 无显式基类/接口 | 259-291 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `StationPreset` | struct | `private, readonly` | 无显式基类/接口 | 293-309 | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| `G2TransitionMetrics` | struct | `private, readonly` | 无显式基类/接口 | 311-332 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `JointPose` | struct | `private, readonly` | 无显式基类/接口 | 334-346 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `InlineJunctionPlan` | class | `private, sealed` | 无显式基类/接口 | 348-379 | [代码事实] 把场景几何与约束转换为可执行运动计划。 |

### `ProceduralTransferController`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `ProceduralTransferController` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | `Node2D` |
| partial | 是 |
| Godot 节点类型 | `Node2D`，拥有 2D Transform 与 `_Draw()` 能力 |
| 生命周期 | 覆写 `_Ready()`、`_Process()`、`_Input()`、`_Draw()` |
| 主要职责 | [代码事实] 场景控制器，保存运行状态并协调规划、节点写入和 UI。 |
| 创建方式 | [场景事实] 通常由 `.tscn` 实例化，或由脚本运行时创建 |
| 保存运行状态 | [代码事实] 声明 97 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 是，负责路径构建、连续 IK 求解、弧长采样或关节姿态写入等运动学编排 |
| 直接写关节 | [代码事实] 是；采样后把旋转写入 Joint2/Joint3/Joint4 节点 |
| 可独立测试性 | [工程推断] 依赖场景树或 NodePath，宜用 Godot headless/场景契约测试 |

### `RunState`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `RunState` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` |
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

[代码事实] `RunState` 表示 运行阶段或状态机状态域。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `Idle` | 按声明顺序 | [代码事实] 空闲，当前没有正在推进的搬运动作。 | [代码事实] 见 `ProceduralTransferController.cs:L398`；进入/离开条件由这些分支决定。 |
| `Extend` | 按声明顺序 | [代码事实] `RunState` 中名为 `Extend` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `ProceduralTransferController.cs:L483`；进入/离开条件由这些分支决定。 |
| `Dwell` | 按声明顺序 | [代码事实] `RunState` 中名为 `Dwell` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `ProceduralTransferController.cs:L493`；进入/离开条件由这些分支决定。 |
| `Retract` | 按声明顺序 | [代码事实] `RunState` 中名为 `Retract` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `ProceduralTransferController.cs:L509`；进入/离开条件由这些分支决定。 |

### `SegmentKind`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `SegmentKind` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` |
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

[代码事实] `SegmentKind` 表示 路径分段类型。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `Centered` | 按声明顺序 | [代码事实] 工位轴线通过基座中心，仅需对心径向路径。 | [代码事实] 见 `TransferStationMotionPath.cs:L409, ProceduralTransferController.cs:L1007`；进入/离开条件由这些分支决定。 |
| `Radial` | 按声明顺序 | [代码事实] 保持选定折叠分支的径向伸缩段。 | [代码事实] 见 `TransferStationMotionPath.cs:L456, ProceduralTransferController.cs:L1113`；进入/离开条件由这些分支决定。 |
| `Transition` | 按声明顺序 | [代码事实] 在径向线与工位直排轴之间调整位置和工具朝向。 | [代码事实] 见 `TransferStationMotionPath.cs:L218, ProceduralTransferController.cs:L1139`；进入/离开条件由这些分支决定。 |
| `Inline` | 按声明顺序 | [代码事实] 严格沿工位进出轴直线运动。 | [代码事实] 见 `TransferStationMotionPath.cs:L487, ProceduralTransferController.cs:L1145`；进入/离开条件由这些分支决定。 |

### `SegmentCurveKind`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `SegmentCurveKind` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` |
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

[代码事实] `SegmentCurveKind` 表示 路径分段类型。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `Linear` | 按声明顺序 | [代码事实] `SegmentCurveKind` 中名为 `Linear` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `ProceduralTransferController.cs:L186`；进入/离开条件由这些分支决定。 |
| `QuinticBezier` | 按声明顺序 | [代码事实] `SegmentCurveKind` 中名为 `QuinticBezier` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `ProceduralTransferController.cs:L248`；进入/离开条件由这些分支决定。 |

### `InlinePlannerMode`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `InlinePlannerMode` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` |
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

[代码事实] `InlinePlannerMode` 表示 有限的离散配置或结果集合。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `Legacy` | 按声明顺序 | [代码事实] `InlinePlannerMode` 中名为 `Legacy` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `ProceduralInlinePlannerValidation.cs:L62`；进入/离开条件由这些分支决定。 |
| `TangentIntersectionOptimized` | 按声明顺序 | [代码事实] `InlinePlannerMode` 中名为 `TangentIntersectionOptimized` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `ProceduralInlinePlannerValidation.cs:L66, ProceduralTransferController.cs:L53`；进入/离开条件由这些分支决定。 |

### `TransitionOrientationMode`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransitionOrientationMode` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` |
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

[代码事实] `TransitionOrientationMode` 表示 有限的离散配置或结果集合。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `LegacySmoothStep` | 按声明顺序 | [代码事实] `TransitionOrientationMode` 中名为 `LegacySmoothStep` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `ProceduralInlinePlannerValidation.cs:L480`；进入/离开条件由这些分支决定。 |
| `FollowPathTangent` | 按声明顺序 | [代码事实] `TransitionOrientationMode` 中名为 `FollowPathTangent` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `ProceduralInlinePlannerValidation.cs:L190, ProceduralTransferController.cs:L57`；进入/离开条件由这些分支决定。 |

### `StationSide`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `StationSide` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 没有字段/属性状态 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

#### 枚举成员

[代码事实] `StationSide` 表示 工位或路线拓扑。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `Right` | `0` | [代码事实] `StationSide` 中名为 `Right` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `ProceduralTransferController.cs:L391`；进入/离开条件由这些分支决定。 |
| `Top` | `1` | [代码事实] `StationSide` 中名为 `Top` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `ProceduralTransferController.cs:L393`；进入/离开条件由这些分支决定。 |
| `Left` | `2` | [代码事实] `StationSide` 中名为 `Left` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `ProceduralTransferController.cs:L394`；进入/离开条件由这些分支决定。 |
| `Bottom` | `3` | [代码事实] `StationSide` 中名为 `Bottom` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `ProceduralTransferController.cs:L395`；进入/离开条件由这些分支决定。 |

### `PathSegment`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `PathSegment` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 17 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 是，包含几何、插值、运动学或约束计算 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `PoseSample`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `PoseSample` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` |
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

### `StationPreset`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `StationPreset` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 4 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `G2TransitionMetrics`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `G2TransitionMetrics` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 5 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `JointPose`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `JointPose` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 3 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `InlineJunctionPlan`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `InlineJunctionPlan` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 把场景几何与约束转换为可执行运动计划。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 29 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

## 6. 继承、组合和引用关系

- [代码事实] `ProceduralTransferController` 继承或实现 `Node2D`。
- [代码事实] `RunState` 没有显式基类或接口。
- [代码事实] `SegmentKind` 没有显式基类或接口。
- [代码事实] `SegmentCurveKind` 没有显式基类或接口。
- [代码事实] `InlinePlannerMode` 没有显式基类或接口。
- [代码事实] `TransitionOrientationMode` 没有显式基类或接口。
- [代码事实] `StationSide` 没有显式基类或接口。
- [代码事实] `PathSegment` 没有显式基类或接口。
- [代码事实] `PoseSample` 没有显式基类或接口。
- [代码事实] `StationPreset` 没有显式基类或接口。
- [代码事实] `G2TransitionMetrics` 没有显式基类或接口。
- [代码事实] `JointPose` 没有显式基类或接口。
- [代码事实] `InlineJunctionPlan` 没有显式基类或接口。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`ArcLengthMotionProfile`。
- [代码事实] 方法中显式创建：`Color`、`G2TransitionMetrics`、`JointPose`、`PathSegment`、`PoseSample`、`Vector2`。
- [工程推断] 控制器通过组合持有节点和规划对象，不通过继承获得某一种机械臂算法。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `BaseOrigin` | `Node2D` | `field` / `public`<br>`[ExportGroup("Robot")], [Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `BaseOrigin`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController._Ready@L441, ProceduralTransferController._Input@L538, ProceduralTransferController._Draw@L556, ProceduralTransferController.BuildPath@L960, Procedura…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Joint2` | `Node2D` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Joint2`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController._Ready@L441, ProceduralTransferController.TryEvaluateUnclampedReachability@L1934, ProceduralTransferController.SelectBendPreferenceForHome@L2570, Proc…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Joint3` | `Node2D` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Joint3`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController._Ready@L441, ProceduralTransferController.ApplyPose@L2711` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Joint4` | `Node2D` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Joint4`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController._Ready@L441, ProceduralTransferController.ApplyPose@L2711` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `EndEffector` | `Node2D` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `EndEffector`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController._Ready@L441, ProceduralTransferController.RefreshWafer@L2872, ProceduralTransferController.ToolLocalOffset@L3003, ProceduralTransferController.PickupG…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Wafer` | `Sprite2D` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Wafer`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.RefreshWafer@L2872` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `StationVisual` | `Sprite2D` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `StationVisual`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.UpdateStationVisual@L2920` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Link1Length` | `float` | `field` / `public`<br>`[ExportGroup("Geometry")], [Export]` | `168f` | [代码事实] 由 Godot Inspector 配置的 `Link1Length`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.TryEvaluateUnclampedReachability@L1934, ProceduralTransferController.SelectBendPreferenceForHome@L2570, ProceduralTransferController.SolveIk@L2739, Pr…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Link2Length` | `float` | `field` / `public`<br>`[Export]` | `168f` | [代码事实] 由 Godot Inspector 配置的 `Link2Length`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.TryEvaluateUnclampedReachability@L1934, ProceduralTransferController.SelectBendPreferenceForHome@L2570, ProceduralTransferController.SolveIk@L2739, Pr…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ToolLength` | `float` | `field` / `public`<br>`[Export]` | `220f` | [代码事实] 由 Godot Inspector 配置的 `ToolLength`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ToolLocalOffset@L3003` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `HomeRadius` | `float` | `field` / `public`<br>`[Export]` | `180f` | [代码事实] 由 Godot Inspector 配置的 `HomeRadius`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.ClampStationParameters@L914, ProceduralTransferController.SyncStationSliders@L936, Procedu…` | `ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.ClampStationParameters@L914` | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `RadialExtendDistance` | `float` | `field` / `public`<br>`[Export]` | `150f` | [代码事实] 由 Godot Inspector 配置的 `RadialExtendDistance`；改变它会影响场景绑定、规划阈值或显示参数。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `CenterLineTolerance` | `float` | `field` / `public`<br>`[Export]` | `8f` | [代码事实] 由 Godot Inspector 配置的 `CenterLineTolerance`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.BuildPath@L960` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `StationMouthInset` | `float` | `field` / `public`<br>`[Export]` | `32f` | [代码事实] 由 Godot Inspector 配置的 `StationMouthInset`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.UpdateStationVisual@L2920, ProceduralTransferController.MinInlineStraightDistance@L2962` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `StationVisualRotationOffsetDeg` | `float` | `field` / `public`<br>`[Export]` | `90f` | [代码事实] 由 Godot Inspector 配置的 `StationVisualRotationOffsetDeg`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.UpdateStationVisual@L2920` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PickupLocalOffset` | `Vector2` | `field` / `public`<br>`[Export]` | `new(69f, 0f)` | [代码事实] 由 Godot Inspector 配置的 `PickupLocalOffset`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ToolLocalOffset@L3003, ProceduralTransferController.PickupGlobalPosition@L3012` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `EndEffectorSpeedPxPerSecond` | `float` | `field` / `public`<br>`[ExportGroup("Motion")], [Export]` | `500f` | [代码事实] 由 Godot Inspector 配置的 `EndEffectorSpeedPxPerSecond`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ConfigureSliders@L712, ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.ClampStationParameters@L914, Procedura…` | `ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.ClampStationParameters@L914` | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `MotionRampDuration` | `float` | `field` / `public`<br>`[Export]` | `0.08f` | [代码事实] 由 Godot Inspector 配置的 `MotionRampDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ClampStationParameters@L914, ProceduralTransferController.CurrentMotionRampDuration@L2952` | `ProceduralTransferController.ClampStationParameters@L914` | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `DwellDuration` | `float` | `field` / `public`<br>`[Export]` | `0.35f` | [代码事实] 由 Godot Inspector 配置的 `DwellDuration`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController._Process@L464` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `TransitionTrimDistance` | `float` | `field` / `public`<br>`[Export]` | `72f` | [代码事实] 由 Godot Inspector 配置的 `TransitionTrimDistance`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ClampStationParameters@L914, ProceduralTransferController.CurrentTransitionTrimDistance@L2957` | `ProceduralTransferController.ClampStationParameters@L914` | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `MinimumInlineSafetyLength` | `float` | `field` / `public`<br>`[Export]` | `96f` | [代码事实] 由 Godot Inspector 配置的 `MinimumInlineSafetyLength`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ConfigureSliders@L712, ProceduralTransferController.ClampStationParameters@L914, ProceduralTransferController.MinInlineStraightDistance@L2962` | `ProceduralTransferController.ClampStationParameters@L914` | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `BezierHandleRatio` | `float` | `field` / `public`<br>`[Export]` | `0.42f` | [代码事实] 由 Godot Inspector 配置的 `BezierHandleRatio`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ClampStationParameters@L914, ProceduralTransferController.CurrentBezierHandleRatio@L2969` | `ProceduralTransferController.ClampStationParameters@L914` | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `WristSingularityMargin` | `float` | `field` / `public`<br>`[Export]` | `72f` | [代码事实] 由 Godot Inspector 配置的 `WristSingularityMargin`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ClampStationParameters@L914, ProceduralTransferController.SmoothRadialTargetRadius@L2986` | `ProceduralTransferController.ClampStationParameters@L914` | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `InlinePlanner` | `InlinePlannerMode` | `field` / `public`<br>`[ExportGroup("Inline Planner")], [Export]` | `InlinePlannerMode.TangentIntersectionOptimized` | [代码事实] 由 Godot Inspector 配置的 `InlinePlanner`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.BuildPath@L960, ProceduralTransferController.PrintSelectedPlannerDiagnostics@L2225` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `FallbackToLegacyOnPlannerFailure` | `bool` | `field` / `public`<br>`[Export]` | `true` | [代码事实] 由 Godot Inspector 配置的 `FallbackToLegacyOnPlannerFailure`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.BuildPath@L960` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `DebugDrawInlinePlanner` | `bool` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `DebugDrawInlinePlanner`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController._Draw@L556` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `OptimizedTransitionOrientation` | `TransitionOrientationMode` | `field` / `public`<br>`[Export]` | `TransitionOrientationMode.FollowPathTangent` | [代码事实] 由 Godot Inspector 配置的 `OptimizedTransitionOrientation`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.PrintSelectedPlannerDiagnostics@L2225` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlannerAngleSearchRangeDeg` | `float` | `field` / `public`<br>`[Export]` | `20f` | [代码事实] 由 Godot Inspector 配置的 `PlannerAngleSearchRangeDeg`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.TryPlanOptimizedInlineJunction@L1209, ProceduralTransferController.ScoreInlineJunctionCandidate@L1733` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlannerCoarseAngleStepDeg` | `float` | `field` / `public`<br>`[Export]` | `4f` | [代码事实] 由 Godot Inspector 配置的 `PlannerCoarseAngleStepDeg`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.TryPlanOptimizedInlineJunction@L1209` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlannerFineAngleStepDeg` | `float` | `field` / `public`<br>`[Export]` | `0.5f` | [代码事实] 由 Godot Inspector 配置的 `PlannerFineAngleStepDeg`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.TryPlanOptimizedInlineJunction@L1209` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlannerMinimumTrimDistance` | `float` | `field` / `public`<br>`[Export]` | `24f` | [代码事实] 由 Godot Inspector 配置的 `PlannerMinimumTrimDistance`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.SearchInlinePlannerCandidates@L1333` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlannerTrimStep` | `float` | `field` / `public`<br>`[Export]` | `12f` | [代码事实] 由 Godot Inspector 配置的 `PlannerTrimStep`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.SearchInlinePlannerCandidates@L1333` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlannerMinimumIkReachMargin` | `float` | `field` / `public`<br>`[Export]` | `4f` | [代码事实] 由 Godot Inspector 配置的 `PlannerMinimumIkReachMargin`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.TrySelectHomeJointPose@L1868, ProceduralTransferController.TrySolveContinuousIkWithoutMutation@L1981` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlannerMaximumJointStepDeg` | `float` | `field` / `public`<br>`[Export]` | `6f` | [代码事实] 由 Godot Inspector 配置的 `PlannerMaximumJointStepDeg`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ScoreInlineJunctionCandidate@L1733, ProceduralTransferController.ValidateInlineJunctionKinematics@L2044` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlannerMaximumCurvature` | `float` | `field` / `public`<br>`[Export]` | `0.035f` | [代码事实] 由 Godot Inspector 配置的 `PlannerMaximumCurvature`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlannerTotalLengthWeight` | `float` | `field` / `public`<br>`[Export]` | `1f` | [代码事实] 由 Godot Inspector 配置的 `PlannerTotalLengthWeight`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ScoreInlineJunctionCandidate@L1733, ProceduralTransferController.PrintSelectedPlannerDiagnostics@L2225` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlannerTransitionLengthWeight` | `float` | `field` / `public`<br>`[Export]` | `0.7f` | [代码事实] 由 Godot Inspector 配置的 `PlannerTransitionLengthWeight`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ScoreInlineJunctionCandidate@L1733, ProceduralTransferController.PrintSelectedPlannerDiagnostics@L2225` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlannerCurvatureWeight` | `float` | `field` / `public`<br>`[Export]` | `5f` | [代码事实] 由 Godot Inspector 配置的 `PlannerCurvatureWeight`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ScoreInlineJunctionCandidate@L1733, ProceduralTransferController.PrintSelectedPlannerDiagnostics@L2225` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlannerCurvatureVariationWeight` | `float` | `field` / `public`<br>`[Export]` | `2f` | [代码事实] 由 Godot Inspector 配置的 `PlannerCurvatureVariationWeight`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ScoreInlineJunctionCandidate@L1733, ProceduralTransferController.PrintSelectedPlannerDiagnostics@L2225` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlannerAngleDeviationWeight` | `float` | `field` / `public`<br>`[Export]` | `0.35f` | [代码事实] 由 Godot Inspector 配置的 `PlannerAngleDeviationWeight`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ScoreInlineJunctionCandidate@L1733, ProceduralTransferController.PrintSelectedPlannerDiagnostics@L2225` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlannerJointTravelWeight` | `float` | `field` / `public`<br>`[Export]` | `0.12f` | [代码事实] 由 Godot Inspector 配置的 `PlannerJointTravelWeight`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ScoreInlineJunctionCandidate@L1733, ProceduralTransferController.PrintSelectedPlannerDiagnostics@L2225` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlannerJointStepWeight` | `float` | `field` / `public`<br>`[Export]` | `0.35f` | [代码事实] 由 Godot Inspector 配置的 `PlannerJointStepWeight`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ScoreInlineJunctionCandidate@L1733, ProceduralTransferController.PrintSelectedPlannerDiagnostics@L2225` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlannerReachMarginWeight` | `float` | `field` / `public`<br>`[Export]` | `0.2f` | [代码事实] 由 Godot Inspector 配置的 `PlannerReachMarginWeight`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ScoreInlineJunctionCandidate@L1733, ProceduralTransferController.PrintSelectedPlannerDiagnostics@L2225` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlannerInlineExcessWeight` | `float` | `field` / `public`<br>`[Export]` | `0.1f` | [代码事实] 由 Godot Inspector 配置的 `PlannerInlineExcessWeight`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ScoreInlineJunctionCandidate@L1733, ProceduralTransferController.PrintSelectedPlannerDiagnostics@L2225` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `StationSideSlider` | `HSlider` | `field` / `public`<br>`[ExportGroup("UI")], [Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `StationSideSlider`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ConfigureSliders@L712, ProceduralTransferController.WireUi@L760, ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferControl…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `AxisDistanceSlider` | `HSlider` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `AxisDistanceSlider`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ConfigureSliders@L712, ProceduralTransferController.WireUi@L760, ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferControl…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `LateralOffsetSlider` | `HSlider` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `LateralOffsetSlider`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ConfigureSliders@L712, ProceduralTransferController.WireUi@L760, ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferControl…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `InlineStrokeSlider` | `HSlider` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `InlineStrokeSlider`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ConfigureSliders@L712, ProceduralTransferController.WireUi@L760, ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferControl…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `RetractRadiusSlider` | `HSlider` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `RetractRadiusSlider`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ConfigureSliders@L712, ProceduralTransferController.WireUi@L760, ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferControl…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `MotionSpeedSlider` | `HSlider` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `MotionSpeedSlider`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.ConfigureSliders@L712, ProceduralTransferController.WireUi@L760, ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferControl…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `StationSideLabel` | `Label` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `StationSideLabel`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.RefreshUi@L2882` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `AxisDistanceLabel` | `Label` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `AxisDistanceLabel`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.RefreshUi@L2882` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `LateralOffsetLabel` | `Label` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `LateralOffsetLabel`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.RefreshUi@L2882` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `InlineStrokeLabel` | `Label` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `InlineStrokeLabel`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.RefreshUi@L2882` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `RetractRadiusLabel` | `Label` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `RetractRadiusLabel`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.RefreshUi@L2882` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `MotionSpeedLabel` | `Label` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `MotionSpeedLabel`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.RefreshUi@L2882` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ModeLabel` | `Label` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `ModeLabel`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.RefreshUi@L2882` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PhaseLabel` | `Label` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `PhaseLabel`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.RefreshUi@L2882` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `RunButton` | `Button` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `RunButton`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.WireUi@L760, ProceduralTransferController.RefreshUi@L2882` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `CenterLineButton` | `Button` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `CenterLineButton`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.WireUi@L760` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PresetButton` | `Button` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `PresetButton`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.WireUi@L760` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `AutoLoopButton` | `CheckButton` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `AutoLoopButton`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController._Process@L464, ProceduralTransferController.ResetToHome@L830` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ResetButton` | `Button` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `ResetButton`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralTransferController.WireUi@L760` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `A` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `A` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.SampleSegment@L2653, ProceduralTransferController.SegmentPosition@L3123, PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathS…` | `PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `B` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `B` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.SamplePath@L2623, ProceduralTransferController.SampleSegment@L2653, ProceduralTransferController.WithAlpha@L3107, ProceduralTransferController.Segment…` | `PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `Control1` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Control1` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawPlannerBezier@L679, ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `Control2` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Control2` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawPlannerBezier@L679, ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `Control3` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Control3` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawPlannerBezier@L679, ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `Control4` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Control4` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawPlannerBezier@L679, ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `AngleA` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.SampleSegment@L2653, PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | `PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `AngleB` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.SamplePath@L2623, ProceduralTransferController.SampleSegment@L2653, PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegmen…` | `PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `Kind` | `SegmentKind` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Kind` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController._Draw@L556, ProceduralTransferController.SamplePath@L2623, ProceduralTransferController.SampleSegment@L2653, ProceduralTransferController.ApplyPose@L2…` | `PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228, PoseSample.PoseSample@L270, PoseSample.PoseSample@L281` | 对象实例生命周期 |
| `CurveKind` | `SegmentCurveKind` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `CurveKind` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.RebuildPathLengthCache@L2500, ProceduralTransferController.SampleSegment@L2653, ProceduralTransferController.SegmentPosition@L3123, PathSegment.PathSe…` | `PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `HasJointPose` | `bool` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `HasJointPose` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.RebuildPathLengthCache@L2500, ProceduralTransferController.SampleSegment@L2653, ProceduralTransferController.ApplyPose@L2711, ProceduralTransferContro…` | `PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228, PoseSample.PoseSample@L270, PoseSample.PoseSample@L281` | 对象实例生命周期 |
| `J2A` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.SampleSegment@L2653, ProceduralTransferController.SegmentPosition@L3123, PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathS…` | `PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `J3A` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.SampleSegment@L2653, ProceduralTransferController.SegmentPosition@L3123, PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathS…` | `PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `J4A` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.SampleSegment@L2653, ProceduralTransferController.SegmentPosition@L3123, PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathS…` | `PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `J2B` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.SampleSegment@L2653, ProceduralTransferController.SegmentPosition@L3123, PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathS…` | `PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `J3B` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.SampleSegment@L2653, ProceduralTransferController.SegmentPosition@L3123, PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathS…` | `PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `J4B` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.SampleSegment@L2653, ProceduralTransferController.SegmentPosition@L3123, PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathS…` | `PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `Position` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `ProceduralTransferController.ApplyPose@L2711, ProceduralTransferController.ToolLocalOffset@L3003, PoseSample.PoseSample@L270, PoseSample.PoseSample@L281` | `PoseSample.PoseSample@L270, PoseSample.PoseSample@L281` | 对象实例生命周期 |
| `Angle` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.TryPlanOptimizedInlineJunction@L1209, Procedura…` | `PoseSample.PoseSample@L270, PoseSample.PoseSample@L281` | 对象实例生命周期 |
| `Kind` | `SegmentKind` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Kind` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController._Draw@L556, ProceduralTransferController.SamplePath@L2623, ProceduralTransferController.SampleSegment@L2653, ProceduralTransferController.ApplyPose@L2…` | `PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228, PoseSample.PoseSample@L270, PoseSample.PoseSample@L281` | 对象实例生命周期 |
| `HasJointPose` | `bool` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `HasJointPose` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.RebuildPathLengthCache@L2500, ProceduralTransferController.SampleSegment@L2653, ProceduralTransferController.ApplyPose@L2711, ProceduralTransferContro…` | `PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228, PoseSample.PoseSample@L270, PoseSample.PoseSample@L281` | 对象实例生命周期 |
| `J2` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ScoreHomeJointPos…` | `PoseSample.PoseSample@L270, PoseSample.PoseSample@L281, JointPose.JointPose@L340` | 对象实例生命周期 |
| `J3` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ScoreHomeJointPos…` | `PoseSample.PoseSample@L270, PoseSample.PoseSample@L281, JointPose.JointPose@L340` | 对象实例生命周期 |
| `J4` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ScoreHomeJointPos…` | `PoseSample.PoseSample@L270, PoseSample.PoseSample@L281, JointPose.JointPose@L340` | 对象实例生命周期 |
| `Side` | `StationSide` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Side` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.ApplyPreset@L871, StationPreset.StationPreset@L302` | `StationPreset.StationPreset@L302` | 对象实例生命周期 |
| `AxisDistance` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `AxisDistance` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.ApplyPreset@L871, StationPreset.StationPreset@L302` | `StationPreset.StationPreset@L302` | 对象实例生命周期 |
| `LateralOffset` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `LateralOffset` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.ApplyPreset@L871, StationPreset.StationPreset@L302` | `StationPreset.StationPreset@L302` | 对象实例生命周期 |
| `InlineStroke` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `InlineStroke` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.ApplyPreset@L871, StationPreset.StationPreset@L302` | `StationPreset.StationPreset@L302` | 对象实例生命周期 |
| `Score` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Score` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ConsiderInlinePlanner…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, G2TransitionMetrics.G2TransitionMetrics@L319` | 对象实例生命周期 |
| `Length` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Length` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.NextPreset@L862, ProceduralTransferController.ApplyPreset@L871, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyO…` | `G2TransitionMetrics.G2TransitionMetrics@L319` | 对象实例生命周期 |
| `MaximumCurvature` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `MaximumCurvature` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ScoreInlineJunctionCa…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, G2TransitionMetrics.G2TransitionMetrics@L319` | 对象实例生命周期 |
| `CurvatureVariation` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `CurvatureVariation` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ScoreInlineJunctionCandidate@L1733, ProceduralTransferController.PrintSelectedP…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, G2TransitionMetrics.G2TransitionMetrics@L319` | 对象实例生命周期 |
| `InflectionCount` | `int` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `InflectionCount` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.TryPlanOptimizedInlineJunction@L1209, ProceduralTransferController.TryEvaluateInlineJunction…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, G2TransitionMetrics.G2TransitionMetrics@L319` | 对象实例生命周期 |
| `J2` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ScoreHomeJointPos…` | `PoseSample.PoseSample@L270, PoseSample.PoseSample@L281, JointPose.JointPose@L340` | 对象实例生命周期 |
| `J3` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ScoreHomeJointPos…` | `PoseSample.PoseSample@L270, PoseSample.PoseSample@L281, JointPose.JointPose@L340` | 对象实例生命周期 |
| `J4` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ScoreHomeJointPos…` | `PoseSample.PoseSample@L270, PoseSample.PoseSample@L281, JointPose.JointPose@L340` | 对象实例生命周期 |
| `Home` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Home` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | 对象实例生命周期 |
| `RadialDirection` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `RadialDirection` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.TryPlanOptimizedInlineJunction@L1209, ProceduralTransferController.TryEvaluateInlineJunction…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | 对象实例生命周期 |
| `Intersection` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Intersection` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.PrintSelectedPlannerD…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | 对象实例生命周期 |
| `RadialEnd` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `RadialEnd` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.DrawPlannerBezier@L679, ProceduralTransferController.CommitOptimizedOffsetPath@L1148, Proced…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | 对象实例生命周期 |
| `InlineStart` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `InlineStart` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.DrawPlannerBezier@L679, ProceduralTransferController.CommitOptimizedOffsetPath@L1148, Proced…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | 对象实例生命周期 |
| `Control1` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Control1` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawPlannerBezier@L679, ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `Control2` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Control2` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawPlannerBezier@L679, ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `Control3` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Control3` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawPlannerBezier@L679, ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `Control4` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Control4` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawPlannerBezier@L679, ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, PathSegment.PathSegment@L175, PathSegment.PathSegment@L196, PathSegment.PathSegment@L228` | 对象实例生命周期 |
| `HomeJoints` | `JointPose` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `HomeJoints` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ValidateInlineJun…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | 对象实例生命周期 |
| `RadialEndJoints` | `JointPose` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `RadialEndJoints` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ValidateInlineJun…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | 对象实例生命周期 |
| `HomeToolAngle` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ValidateInlineJun…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | 对象实例生命周期 |
| `InlineAngle` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ValidateInlineJun…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | 对象实例生命周期 |
| `BendSign` | `int` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `BendSign` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ValidateInlineJun…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | 对象实例生命周期 |
| `Score` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Score` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ConsiderInlinePlanner…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, G2TransitionMetrics.G2TransitionMetrics@L319` | 对象实例生命周期 |
| `TotalLength` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `TotalLength` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ScoreInlineJunctionCa…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | 对象实例生命周期 |
| `TransitionLength` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `TransitionLength` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ScoreInlineJunctionCa…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | 对象实例生命周期 |
| `MaximumCurvature` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `MaximumCurvature` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ScoreInlineJunctionCa…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, G2TransitionMetrics.G2TransitionMetrics@L319` | 对象实例生命周期 |
| `CurvatureVariation` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `CurvatureVariation` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ScoreInlineJunctionCandidate@L1733, ProceduralTransferController.PrintSelectedP…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, G2TransitionMetrics.G2TransitionMetrics@L319` | 对象实例生命周期 |
| `InflectionCount` | `int` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `InflectionCount` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.TryPlanOptimizedInlineJunction@L1209, ProceduralTransferController.TryEvaluateInlineJunction…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, G2TransitionMetrics.G2TransitionMetrics@L319` | 对象实例生命周期 |
| `MinimumIkReachMargin` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `ProceduralTransferController.ScoreInlineJunctionCandidate@L1733, ProceduralTransferController.ValidateInlineJunctionKinematics@L2044, ProceduralTransferController.PrintSelectedPla…` | `ProceduralTransferController.ValidateInlineJunctionKinematics@L2044` | 对象实例生命周期 |
| `MaximumJointStep` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `MaximumJointStep` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.ScoreInlineJunctionCandidate@L1733, ProceduralTransferController.ValidateInlineJunctionKinematics@L2044, ProceduralTransferController.PrintSelectedPla…` | `ProceduralTransferController.ValidateInlineJunctionKinematics@L2044` | 对象实例生命周期 |
| `JointTravel` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.ScoreInlineJunctionCandidate@L1733, ProceduralTransferController.ValidateInlineJunctionKinematics@L2044, ProceduralTransferController.PrintSelectedPla…` | `ProceduralTransferController.ValidateInlineJunctionKinematics@L2044` | 对象实例生命周期 |
| `InlineLength` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `InlineLength` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ScoreInlineJunctionCandidate@L1733, ProceduralTransferController.PrintSelectedP…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | 对象实例生命周期 |
| `RadialAngleDeviation` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ScoreInlineJunctionCandidate@L1733` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | 对象实例生命周期 |
| `RadialTrim` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `RadialTrim` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.SearchInlinePlannerCandidates@L1333, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.PrintSelected…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | 对象实例生命周期 |
| `InlineTrim` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `InlineTrim` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.SearchInlinePlannerCandidates@L1333, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.PrintSelected…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | 对象实例生命周期 |
| `UsesPathTangent` | `bool` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `UsesPathTangent` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ValidateInlineJun…` | `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | 对象实例生命周期 |
| `SelectionNote` | `string` | `field` / `public` | `string.Empty` | [代码事实] 保存 `SelectionNote` 对应的配置、结构化结果或运行数据。 | `ProceduralTransferController.TryPlanOptimizedInlineJunction@L1209, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.PrintSelecte…` | `ProceduralTransferController.TryPlanOptimizedInlineJunction@L1209, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` | 对象实例生命周期 |
| `_segments` | `List<PathSegment>` | `field` / `private` | `new()` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController._Draw@L556, ProceduralTransferController.StartCycle@L813, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetP…` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_segmentLengths` | `List<float>` | `field` / `private` | `new()` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController.RebuildPathLengthCache@L2500, ProceduralTransferController.SegmentParameterAtDistance@L2530, ProceduralTransferController.SamplePath@L2623` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_segmentArcLengthTables` | `List<float[]>` | `field` / `private` | `new()` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController.RebuildPathLengthCache@L2500, ProceduralTransferController.SegmentParameterAtDistance@L2530, ProceduralTransferController.SamplePath@L2623` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_presets` | `StationPreset[]` | `field` / `private` | `{         new(StationSide.Right, 500f, -160f, 145f),         new(StationSide.Right, 500f, 0f, 180f)…` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController.NextPreset@L862, ProceduralTransferController.ApplyPreset@L871` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_state` | `RunState` | `field` / `private` | `RunState.Idle` | [代码事实] 保存当前状态机阶段，决定每帧执行哪个分支。 | `ProceduralTransferController._Process@L464, ProceduralTransferController._Input@L538, ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.Star…` | `ProceduralTransferController._Process@L464, ProceduralTransferController.StartCycle@L813, ProceduralTransferController.ResetToHome@L830` | 节点或对象实例运行期 |
| `_stationSide` | `StationSide` | `field` / `private` | `StationSide.Right` | [代码事实] 缓存当前工位或路线状态，供拓扑推进与 UI 查询。 | `ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.ApplyPreset@L871, ProceduralTransferController.SetStationFromOffset@L889, ProceduralTransf…` | `ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.ApplyPreset@L871, ProceduralTransferController.SetStationFromOffset@L889` | 节点或对象实例运行期 |
| `_axisDistance` | `float` | `field` / `private` | `500f` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.ApplyPreset@L871, ProceduralTransferController.SetStationFromOffset@L889, ProceduralTransf…` | `ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.ApplyPreset@L871, ProceduralTransferController.SetStationFromOffset@L889, ProceduralTransf…` | 节点或对象实例运行期 |
| `_lateralOffset` | `float` | `field` / `private` | `-160f` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.MoveToCenterLine@L846, ProceduralTransferController.ApplyPreset@L871, ProceduralTransferCo…` | `ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.MoveToCenterLine@L846, ProceduralTransferController.ApplyPreset@L871, ProceduralTransferCo…` | 节点或对象实例运行期 |
| `_inlineStroke` | `float` | `field` / `private` | `180f` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.ApplyPreset@L871, ProceduralTran…` | `ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.ApplyPreset@L871, ProceduralTransferController.ClampStationParameters@L914` | 节点或对象实例运行期 |
| `_targetOffset` | `Vector2` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController.BuildPath@L960, ProceduralTransferController.PreferredBendSignForStation@L1858, ProceduralTransferController.UpdateBendPreference@L2554` | `ProceduralTransferController.BuildPath@L960` | 节点或对象实例运行期 |
| `_targetGlobal` | `Vector2` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController._Draw@L556, ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildL…` | `ProceduralTransferController.BuildPath@L960` | 节点或对象实例运行期 |
| `_inlineStartGlobal` | `Vector2` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController._Draw@L556, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.Commit…` | `ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTran…` | 节点或对象实例运行期 |
| `_radialEndGlobal` | `Vector2` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController._Draw@L556, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.Commit…` | `ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTran…` | 节点或对象实例运行期 |
| `_motionDir` | `Vector2` | `field` / `private` | `Vector2.Right` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController._Draw@L556, ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildL…` | `ProceduralTransferController.BuildPath@L960` | 节点或对象实例运行期 |
| `_sideTangent` | `Vector2` | `field` / `private` | `Vector2.Down` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController._Draw@L556, ProceduralTransferController.BuildPath@L960` | `ProceduralTransferController.BuildPath@L960` | 节点或对象实例运行期 |
| `_totalDuration` | `float` | `field` / `private` | `1f` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController._Process@L464, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.SamplePath@L2623, ProceduralTransferController.RefreshUi@L2882` | `ProceduralTransferController.BuildPath@L960` | 节点或对象实例运行期 |
| `_totalPathLength` | `float` | `field` / `private` | `1f` | [代码事实] 缓存当前已构建的路径/计划，供逐帧采样而无需重复规划。 | `ProceduralTransferController.BuildPath@L960, ProceduralTransferController.RebuildPathLengthCache@L2500` | `ProceduralTransferController.RebuildPathLengthCache@L2500` | 节点或对象实例运行期 |
| `_motionProfile` | `ArcLengthMotionProfile` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController.BuildPath@L960, ProceduralTransferController.PathDistanceAtElapsed@L2697` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_stateTime` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 保存当前状态机阶段，决定每帧执行哪个分支。 | `ProceduralTransferController._Process@L464, ProceduralTransferController.StartCycle@L813, ProceduralTransferController.ResetToHome@L830, ProceduralTransferController.RefreshUi@L28…` | `ProceduralTransferController._Process@L464, ProceduralTransferController.StartCycle@L813, ProceduralTransferController.ResetToHome@L830` | 节点或对象实例运行期 |
| `_j2` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController._Ready@L441, ProceduralTransferController.ScoreHomeJointPose@L1911, ProceduralTransferController.HomeBendScore@L2602, ProceduralTransferController.App…` | `ProceduralTransferController._Ready@L441, ProceduralTransferController.ApplyPose@L2711` | 节点或对象实例运行期 |
| `_j3` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController._Ready@L441, ProceduralTransferController.PreferredBendSignForStation@L1858, ProceduralTransferController.TrySelectHomeJointPose@L1868, ProceduralTran…` | `ProceduralTransferController._Ready@L441, ProceduralTransferController.ApplyPose@L2711` | 节点或对象实例运行期 |
| `_j4` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController._Ready@L441, ProceduralTransferController.ScoreHomeJointPose@L1911, ProceduralTransferController.HomeBendScore@L2602, ProceduralTransferController.App…` | `ProceduralTransferController._Ready@L441, ProceduralTransferController.ApplyPose@L2711` | 节点或对象实例运行期 |
| `_preferredBendSign` | `int` | `field` / `private` | `1` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.PreferredBendSignForStation@L1858, ProceduralTransferController.UpdateBendPreference@L25…` | `ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.UpdateBendPreference@L2554, ProceduralTransferController.SelectBendPreferenceForHome@L25…` | 节点或对象实例运行期 |
| `_isCentered` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController._Draw@L556, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.RefreshUi@L2882, ProceduralTransferController.UpdateStationVisua…` | `ProceduralTransferController.BuildPath@L960` | 节点或对象实例运行期 |
| `_carryingWafer` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 保存晶圆所在工位或承载机械臂的运行时归属。 | `ProceduralTransferController._Process@L464, ProceduralTransferController.StartCycle@L813, ProceduralTransferController.ResetToHome@L830, ProceduralTransferController.RefreshWafer@…` | `ProceduralTransferController._Process@L464, ProceduralTransferController.ResetToHome@L830` | 节点或对象实例运行期 |
| `_placing` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController._Process@L464, ProceduralTransferController.StartCycle@L813, ProceduralTransferController.ResetToHome@L830, ProceduralTransferController.RefreshUi@L28…` | `ProceduralTransferController.StartCycle@L813, ProceduralTransferController.ResetToHome@L830` | 节点或对象实例运行期 |
| `_presetIndex` | `int` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController.NextPreset@L862, ProceduralTransferController.ApplyPreset@L871` | `ProceduralTransferController.NextPreset@L862, ProceduralTransferController.ApplyPreset@L871` | 节点或对象实例运行期 |
| `_autoLoopDelay` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController._Process@L464, ProceduralTransferController.StartCycle@L813, ProceduralTransferController.ResetToHome@L830` | `ProceduralTransferController._Process@L464, ProceduralTransferController.StartCycle@L813, ProceduralTransferController.ResetToHome@L830` | 节点或对象实例运行期 |
| `_selectedInlinePlan` | `InlineJunctionPlan` | `field` / `private` | 未显式初始化 | [代码事实] 缓存当前已构建的路径/计划，供逐帧采样而无需重复规划。 | `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.BuildPath@L960` | `ProceduralTransferController.BuildPath@L960` | 节点或对象实例运行期 |
| `_runnerUpInlinePlan` | `InlineJunctionPlan` | `field` / `private` | 未显式初始化 | [代码事实] 缓存当前已构建的路径/计划，供逐帧采样而无需重复规划。 | `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.BuildPath@L960` | `ProceduralTransferController.BuildPath@L960` | 节点或对象实例运行期 |
| `_legacyRadialDirection` | `Vector2` | `field` / `private` | `Vector2.Right` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransfer…` | `ProceduralTransferController.BuildPath@L960` | 节点或对象实例运行期 |
| `_plannerUsedLegacyFallback` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 缓存当前已构建的路径/计划，供逐帧采样而无需重复规划。 | `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.BuildPath@L960` | `ProceduralTransferController.BuildPath@L960` | 节点或对象实例运行期 |
| `_plannerFallbackReason` | `string` | `field` / `private` | `string.Empty` | [代码事实] 缓存当前已构建的路径/计划，供逐帧采样而无需重复规划。 | `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.BuildPath@L960` | `ProceduralTransferController.BuildPath@L960` | 节点或对象实例运行期 |
| `_transitionUsesPathTangent` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 缓存当前已构建的路径/计划，供逐帧采样而无需重复规划。 | `ProceduralTransferController.BuildPath@L960, ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.SampleSegment@L2653` | `ProceduralTransferController.BuildPath@L960, ProceduralTransferController.CommitOptimizedOffsetPath@L1148` | 节点或对象实例运行期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public PathSegment(Vector2 a, Vector2 b, float angleA, float angleB, SegmentKind kind)` | 175-194 | `public` / instance | `(constructor)` | [代码事实] 实现 `PathSegment` 对应的局部计算、状态转换或辅助操作。 |
| `public PathSegment( Vector2 a, Vector2 b, float angleA, float angleB, SegmentKind kind, float j2A, float j3A, float j4A, float j2B, float j3B, float j4B)` | 196-226 | `public` / instance | `(constructor)` | [代码事实] 实现 `PathSegment` 对应的局部计算、状态转换或辅助操作。 |
| `public PathSegment( Vector2 a, Vector2 control1, Vector2 control2, Vector2 control3, Vector2 control4, Vector2 b, float angleA, float angleB, SegmentKind kind)` | 228-256 | `public` / instance | `(constructor)` | [代码事实] 实现 `PathSegment` 对应的局部计算、状态转换或辅助操作。 |
| `public PoseSample(Vector2 position, float angle, SegmentKind kind)` | 270-279 | `public` / instance | `(constructor)` | [代码事实] 实现 `PoseSample` 对应的局部计算、状态转换或辅助操作。 |
| `public PoseSample(Vector2 position, float angle, SegmentKind kind, float j2, float j3, float j4)` | 281-290 | `public` / instance | `(constructor)` | [代码事实] 实现 `PoseSample` 对应的局部计算、状态转换或辅助操作。 |
| `public StationPreset(StationSide side, float axisDistance, float lateralOffset, float inlineStroke)` | 302-308 | `public` / instance | `(constructor)` | [代码事实] 实现 `StationPreset` 对应的局部计算、状态转换或辅助操作。 |
| `public G2TransitionMetrics( float score, float length, float maximumCurvature, float curvatureVariation, int inflectionCount)` | 319-331 | `public` / instance | `(constructor)` | [代码事实] 实现 `G2TransitionMetrics` 对应的局部计算、状态转换或辅助操作。 |
| `public JointPose(float j2, float j3, float j4)` | 340-345 | `public` / instance | `(constructor)` | [代码事实] 实现 `JointPose` 对应的局部计算、状态转换或辅助操作。 |
| `public override void _Ready()` | 441-462 | `public` / instance | `void` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| `public override void _Process(double delta)` | 464-536 | `public` / instance | `void` | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 |
| `public override void _Input(InputEvent e)` | 538-554 | `public` / instance | `void` | [代码事实] 接收场景输入并转换为工位或控制操作。 |
| `public override void _Draw()` | 556-604 | `public` / instance | `void` | [代码事实] 依据当前状态绘制路径、进度或诊断图形。 |
| `private void DrawInlinePlannerDebug(Vector2 baseLocal)` | 606-677 | `private` / instance | `void` | [代码事实] 把当前几何或状态绘制到 Canvas。 |
| `private void DrawPlannerBezier(InlineJunctionPlan plan, Color color, float width)` | 679-697 | `private` / instance | `void` | [代码事实] 把当前几何或状态绘制到 Canvas。 |
| `private void DrawPlannerArrow(Vector2 origin, Vector2 direction, Color color)` | 699-706 | `private` / instance | `void` | [代码事实] 把当前几何或状态绘制到 Canvas。 |
| `private void ConfigureSliders()` | 712-758 | `private` / instance | `void` | [代码事实] 实现 `ConfigureSliders` 对应的局部计算、状态转换或辅助操作。 |
| `private void WireUi()` | 760-783 | `private` / instance | `void` | [代码事实] 实现 `WireUi` 对应的局部计算、状态转换或辅助操作。 |
| `private void OnStationControlsChanged()` | 785-811 | `private` / instance | `void` | [代码事实] 响应 Signal、按钮或状态变化回调并更新控制状态。 |
| `private void StartCycle()` | 813-828 | `private` / instance | `void` | [代码事实] 实现 `StartCycle` 对应的局部计算、状态转换或辅助操作。 |
| `private void ResetToHome()` | 830-844 | `private` / instance | `void` | [代码事实] 恢复该对象管理的状态与缓存到确定初值。 |
| `private void MoveToCenterLine()` | 846-860 | `private` / instance | `void` | [代码事实] 实现 `MoveToCenterLine` 对应的局部计算、状态转换或辅助操作。 |
| `private void NextPreset()` | 862-869 | `private` / instance | `void` | [代码事实] 实现 `NextPreset` 对应的局部计算、状态转换或辅助操作。 |
| `private void ApplyPreset(int index)` | 871-887 | `private` / instance | `void` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private void SetStationFromOffset(Vector2 offset)` | 889-912 | `private` / instance | `void` | [代码事实] 更新配置或运行状态，并同步必要的派生显示/缓存。 |
| `private void ClampStationParameters()` | 914-934 | `private` / instance | `void` | [代码事实] 实现 `ClampStationParameters` 对应的局部计算、状态转换或辅助操作。 |
| `private void SyncStationSliders()` | 936-954 | `private` / instance | `void` | [代码事实] 实现 `SyncStationSliders` 对应的局部计算、状态转换或辅助操作。 |
| `private void BuildPath()` | 960-1078 | `private` / instance | `void` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| `private void BuildLegacyOffsetPath(Vector2 basePos, Vector2 rawInlineStartGlobal)` | 1080-1146 | `private` / instance | `void` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| `private void CommitOptimizedOffsetPath(InlineJunctionPlan plan)` | 1148-1183 | `private` / instance | `void` | [代码事实] 实现 `CommitOptimizedOffsetPath` 对应的局部计算、状态转换或辅助操作。 |
| `private void BuildPlannerFailureHoldPath(Vector2 basePos)` | 1185-1207 | `private` / instance | `void` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| `private bool TryPlanOptimizedInlineJunction( Vector2 basePos, Vector2 rawInlineStartGlobal, Vector2 legacyRadialDirection, int preferredBendSign, out InlineJunctionPlan selected, out InlineJunctionPlan runnerUp, out string failureReason)` | 1209-1331 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private void SearchInlinePlannerCandidates( Vector2 basePos, Vector2 naturalDirection, int preferredBendSign, List<float> angles, bool allowAsymmetricTrim, int maximumInflectionCount, InlineJunctionPlan trimSeed, string selectionNote, ref InlineJunctionPlan best, ref InlineJunctionPlan runnerUp, Dictionary<string, int> rejectionCounts, ref int evaluatedCount, ref int acceptedCount)` | 1333-1446 | `private` / instance | `void` | [代码事实] 实现 `SearchInlinePlannerCandidates` 对应的局部计算、状态转换或辅助操作。 |
| `private bool TryEvaluateInlineJunctionCandidate( Vector2 basePos, Vector2 naturalDirection, Vector2 radialDirection, Vector2 intersection, float intersectionRadialDistance, float stationOutsideDistance, float radialTrim, float inlineTrim, int preferredBendSign, int maximumInflectionCount, string selectionNote, out InlineJunctionPlan plan, out string rejectionReason)` | 1448-1594 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private float FindOptimizedRadialExtensionParameter( float homeJ2, float homeJ3, float homeJ4, Vector2 radialDirection, float targetRadius, Vector2 basePos)` | 1596-1633 | `private` / instance | `float` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| `private bool TryIntersectPlanningLines( Vector2 basePos, Vector2 radialDirection, Vector2 target, Vector2 motionDirection, out Vector2 intersection, out float radialDistance, out float stationOutsideDistance, out string failureReason)` | 1635-1688 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private bool ValidateTransitionMonotonicity( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, out string failureReason)` | 1690-1731 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private float ScoreInlineJunctionCandidate(InlineJunctionPlan plan)` | 1733-1752 | `private` / instance | `float` | [代码事实] 实现 `ScoreInlineJunctionCandidate` 对应的局部计算、状态转换或辅助操作。 |
| `private static void ConsiderInlinePlannerCandidate( InlineJunctionPlan candidate, ref InlineJunctionPlan best, ref InlineJunctionPlan runnerUp)` | 1754-1768 | `private` / static | `void` | [代码事实] 实现 `ConsiderInlinePlannerCandidate` 对应的局部计算、状态转换或辅助操作。 |
| `private static List<float> BuildPlannerAngleCandidates( float centerAngle, float range, float step, float requiredAngle)` | 1770-1784 | `private` / static | `List<float>` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| `private static void AddUniquePlannerAngle(List<float> angles, float angle)` | 1786-1795 | `private` / static | `void` | [代码事实] 实现 `AddUniquePlannerAngle` 对应的局部计算、状态转换或辅助操作。 |
| `private static List<float> BuildPlannerTrimCandidates(float minimum, float maximum, float step)` | 1797-1806 | `private` / static | `List<float>` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| `private static List<float> BuildLocalPlannerTrimCandidates( float minimum, float maximum, float center, float step)` | 1808-1819 | `private` / static | `List<float>` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| `private static void AddUniquePlannerTrim(List<float> trims, float value)` | 1821-1830 | `private` / static | `void` | [代码事实] 实现 `AddUniquePlannerTrim` 对应的局部计算、状态转换或辅助操作。 |
| `private static void IncrementPlannerRejection(Dictionary<string, int> counts, string reason)` | 1832-1837 | `private` / static | `void` | [代码事实] 实现 `IncrementPlannerRejection` 对应的局部计算、状态转换或辅助操作。 |
| `private static string SummarizePlannerRejections(Dictionary<string, int> counts)` | 1839-1856 | `private` / static | `string` | [代码事实] 实现 `SummarizePlannerRejections` 对应的局部计算、状态转换或辅助操作。 |
| `private int PreferredBendSignForStation()` | 1858-1866 | `private` / instance | `int` | [代码事实] 实现 `PreferredBendSignForStation` 对应的局部计算、状态转换或辅助操作。 |
| `private bool TrySelectHomeJointPose( Vector2 home, float toolAngle, int fallbackBendSign, out JointPose pose, out int selectedBendSign, out string failureReason)` | 1868-1909 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private float ScoreHomeJointPose( JointPose pose, int sign, int currentFoldSign, int fallbackBendSign)` | 1911-1926 | `private` / instance | `float` | [代码事实] 实现 `ScoreHomeJointPose` 对应的局部计算、状态转换或辅助操作。 |
| `private JointPose ComputeWrappedIkPose(float bend, Vector2 toWrist, float toolAngle)` | 1928-1932 | `private` / instance | `JointPose` | [代码事实] 实现 `ComputeWrappedIkPose` 对应的局部计算、状态转换或辅助操作。 |
| `private bool TryEvaluateUnclampedReachability( Vector2 pickupPosition, float toolAngle, float requiredMargin, out Vector2 toWrist, out float bendAbs, out float reachMargin, out string failureReason)` | 1934-1979 | `private` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private bool TrySolveContinuousIkWithoutMutation( Vector2 pickupPosition, float toolAngle, JointPose previous, int preferredBendSign, out JointPose pose, out float reachMargin, out string failureReason)` | 1981-2042 | `private` / instance | `bool` | [代码事实] 尝试求解运动学或约束方程，并以布尔值与错误文本报告结果。 |
| `private bool ValidateInlineJunctionKinematics( InlineJunctionPlan plan, Vector2 basePos, out string failureReason)` | 2044-2183 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private float EstimateRadialJointPathLength( JointPose start, JointPose end, Vector2 basePos)` | 2185-2202 | `private` / instance | `float` | [代码事实] 实现 `EstimateRadialJointPathLength` 对应的局部计算、状态转换或辅助操作。 |
| `private static JointPose LerpJointPose(JointPose a, JointPose b, float t)` | 2204-2210 | `private` / static | `JointPose` | [代码事实] 实现 `LerpJointPose` 对应的局部计算、状态转换或辅助操作。 |
| `private static void AccumulateJointMetrics( JointPose previous, JointPose current, ref float maximumStep, ref float jointTravel)` | 2212-2223 | `private` / static | `void` | [代码事实] 实现 `AccumulateJointMetrics` 对应的局部计算、状态转换或辅助操作。 |
| `private void PrintSelectedPlannerDiagnostics( InlineJunctionPlan selected, InlineJunctionPlan runnerUp)` | 2225-2260 | `private` / instance | `void` | [代码事实] 实现 `PrintSelectedPlannerDiagnostics` 对应的局部计算、状态转换或辅助操作。 |
| `private void BuildG2BezierControls( Vector2 a, Vector2 b, Vector2 tangentA, Vector2 tangentB, out Vector2 control1, out Vector2 control2, out Vector2 control3, out Vector2 control4)` | 2262-2292 | `private` / instance | `void` | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| `private bool TryBuildG2BezierControls( Vector2 a, Vector2 b, Vector2 tangentA, Vector2 tangentB, int handleGridDivisions, int maximumInflectionCount, out Vector2 control1, out Vector2 control2, out Vector2 control3, out Vector2 control4, out G2TransitionMetrics metrics)` | 2294-2395 | `private` / instance | `bool` | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| `private static bool TryScoreG2Transition( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, Vector2 chordDirection, float chord, int maximumInflectionCount, out G2TransitionMetrics metrics)` | 2397-2474 | `private` / static | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private static bool PolylineSelfIntersects(Vector2[] points)` | 2476-2488 | `private` / static | `bool` | [代码事实] 实现 `PolylineSelfIntersects` 对应的局部计算、状态转换或辅助操作。 |
| `private static bool SegmentsIntersectStrict(Vector2 a, Vector2 b, Vector2 c, Vector2 d)` | 2490-2498 | `private` / static | `bool` | [代码事实] 实现 `SegmentsIntersectStrict` 对应的局部计算、状态转换或辅助操作。 |
| `private void RebuildPathLengthCache()` | 2500-2528 | `private` / instance | `void` | [代码事实] 实现 `RebuildPathLengthCache` 对应的局部计算、状态转换或辅助操作。 |
| `private float SegmentParameterAtDistance(int segmentIndex, float distance)` | 2530-2552 | `private` / instance | `float` | [代码事实] 实现 `SegmentParameterAtDistance` 对应的局部计算、状态转换或辅助操作。 |
| `private void UpdateBendPreference()` | 2554-2568 | `private` / instance | `void` | [代码事实] 根据当前运行数据刷新缓存、晶圆或 UI 状态。 |
| `private void SelectBendPreferenceForHome(Vector2 home, Vector2 toolDir)` | 2570-2600 | `private` / instance | `void` | [代码事实] 实现 `SelectBendPreferenceForHome` 对应的局部计算、状态转换或辅助操作。 |
| `private float HomeBendScore(int sign, float bendAbs, Vector2 toWrist, float toolAngle, int currentFoldSign, int fallbackSign)` | 2602-2617 | `private` / instance | `float` | [代码事实] 实现 `HomeBendScore` 对应的局部计算、状态转换或辅助操作。 |
| `private PoseSample SamplePath(float normalizedT)` | 2623-2651 | `private` / instance | `PoseSample` | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| `private PoseSample SampleSegment(PathSegment segment, float t)` | 2653-2695 | `private` / instance | `PoseSample` | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| `private float PathDistanceAtElapsed(float elapsed)` | 2697-2700 | `private` / instance | `float` | [代码事实] 实现 `PathDistanceAtElapsed` 对应的局部计算、状态转换或辅助操作。 |
| `private void ApplyHomePose()` | 2702-2709 | `private` / instance | `void` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private void ApplyPose(PoseSample pose, bool resetIkBranch = false)` | 2711-2733 | `private` / instance | `void` | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| `private void SolveIk(Vector2 targetGlobal, Vector2 toolDir, bool resetIkBranch, out float theta1, out float theta2, out float theta3)` | 2739-2779 | `private` / instance | `void` | [代码事实] 实现 `SolveIk` 对应的局部计算、状态转换或辅助操作。 |
| `private void SolveContinuousIk(float bendAbs, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3)` | 2781-2809 | `private` / instance | `void` | [代码事实] 实现 `SolveContinuousIk` 对应的局部计算、状态转换或辅助操作。 |
| `private void EvaluateContinuousIkCandidate( float bend, Vector2 toWrist, float toolAngle, ref float bestScore, ref float bestTheta1, ref float bestTheta2, ref float bestTheta3)` | 2811-2845 | `private` / instance | `void` | [代码事实] 实现 `EvaluateContinuousIkCandidate` 对应的局部计算、状态转换或辅助操作。 |
| `private void ComputeIkCandidateRaw(float bend, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3)` | 2847-2854 | `private` / instance | `void` | [代码事实] 实现 `ComputeIkCandidateRaw` 对应的局部计算、状态转换或辅助操作。 |
| `private void ComputeIkCandidate(float bend, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3)` | 2856-2866 | `private` / instance | `void` | [代码事实] 实现 `ComputeIkCandidate` 对应的局部计算、状态转换或辅助操作。 |
| `private void RefreshWafer()` | 2872-2880 | `private` / instance | `void` | [代码事实] 实现 `RefreshWafer` 对应的局部计算、状态转换或辅助操作。 |
| `private void RefreshUi(SegmentKind? currentKind = null)` | 2882-2918 | `private` / instance | `void` | [代码事实] 实现 `RefreshUi` 对应的局部计算、状态转换或辅助操作。 |
| `private void UpdateStationVisual()` | 2920-2941 | `private` / instance | `void` | [代码事实] 根据当前运行数据刷新缓存、晶圆或 UI 状态。 |
| `private float CurrentEndEffectorSpeed()` | 2947-2950 | `private` / instance | `float` | [代码事实] 实现 `CurrentEndEffectorSpeed` 对应的局部计算、状态转换或辅助操作。 |
| `private float CurrentMotionRampDuration()` | 2952-2955 | `private` / instance | `float` | [代码事实] 实现 `CurrentMotionRampDuration` 对应的局部计算、状态转换或辅助操作。 |
| `private float CurrentTransitionTrimDistance()` | 2957-2960 | `private` / instance | `float` | [代码事实] 实现 `CurrentTransitionTrimDistance` 对应的局部计算、状态转换或辅助操作。 |
| `private float MinInlineStraightDistance()` | 2962-2967 | `private` / instance | `float` | [代码事实] 实现 `MinInlineStraightDistance` 对应的局部计算、状态转换或辅助操作。 |
| `private float CurrentBezierHandleRatio()` | 2969-2972 | `private` / instance | `float` | [代码事实] 实现 `CurrentBezierHandleRatio` 对应的局部计算、状态转换或辅助操作。 |
| `private float MaxEndReach()` | 2974-2978 | `private` / instance | `float` | [代码事实] 实现 `MaxEndReach` 对应的局部计算、状态转换或辅助操作。 |
| `private float MaxRetractRadius()` | 2980-2984 | `private` / instance | `float` | [代码事实] 实现 `MaxRetractRadius` 对应的局部计算、状态转换或辅助操作。 |
| `private float SmoothRadialTargetRadius(float reachableRadius, float requestedRadius)` | 2986-3001 | `private` / instance | `float` | [代码事实] 实现 `SmoothRadialTargetRadius` 对应的局部计算、状态转换或辅助操作。 |
| `private Vector2 ToolLocalOffset()` | 3003-3010 | `private` / instance | `Vector2` | [代码事实] 在坐标、角度或表示形式之间转换。 |
| `private Vector2 PickupGlobalPosition()` | 3012-3019 | `private` / instance | `Vector2` | [代码事实] 实现 `PickupGlobalPosition` 对应的局部计算、状态转换或辅助操作。 |
| `private Vector2 ComputeEndEffectorPosition(float j2, float j3, float j4, Vector2 basePos)` | 3021-3027 | `private` / instance | `Vector2` | [代码事实] 实现 `ComputeEndEffectorPosition` 对应的局部计算、状态转换或辅助操作。 |
| `private float FindRadialExtensionParameter( float homeJ2, float homeJ3, float homeJ4, Vector2 radialDir, float targetRadius, Vector2 basePos)` | 3029-3059 | `private` / instance | `float` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| `private static Vector2 SideDirection(StationSide side)` | 3065-3076 | `private` / static | `Vector2` | [代码事实] 实现 `SideDirection` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 SideTangent(StationSide side)` | 3078-3082 | `private` / static | `Vector2` | [代码事实] 实现 `SideTangent` 对应的局部计算、状态转换或辅助操作。 |
| `private static string SideName(StationSide side)` | 3084-3094 | `private` / static | `string` | [代码事实] 实现 `SideName` 对应的局部计算、状态转换或辅助操作。 |
| `private static Color SegmentColor(SegmentKind kind)` | 3096-3105 | `private` / static | `Color` | [代码事实] 实现 `SegmentColor` 对应的局部计算、状态转换或辅助操作。 |
| `private static Color WithAlpha(Color color, float alpha)` | 3107-3110 | `private` / static | `Color` | [代码事实] 实现 `WithAlpha` 对应的局部计算、状态转换或辅助操作。 |
| `private static string SegmentName(SegmentKind kind)` | 3112-3121 | `private` / static | `string` | [代码事实] 实现 `SegmentName` 对应的局部计算、状态转换或辅助操作。 |
| `private Vector2 SegmentPosition(PathSegment segment, float t)` | 3123-3145 | `private` / instance | `Vector2` | [代码事实] 实现 `SegmentPosition` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 QuinticBezier( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)` | 3147-3166 | `private` / static | `Vector2` | [代码事实] 实现 `QuinticBezier` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 QuinticBezierDerivative( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)` | 3168-3187 | `private` / static | `Vector2` | [代码事实] 实现 `QuinticBezierDerivative` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 QuinticBezierSecondDerivative( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)` | 3189-3205 | `private` / static | `Vector2` | [代码事实] 实现 `QuinticBezierSecondDerivative` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 AngleToVector(float angle)` | 3207-3210 | `private` / static | `Vector2` | [代码事实] 实现 `AngleToVector` 对应的局部计算、状态转换或辅助操作。 |
| `private static float ToDegrees(float radians)` | 3212-3215 | `private` / static | `float` | [代码事实] 在坐标、角度或表示形式之间转换。 |
| `private static string FormatVector(Vector2 v)` | 3217-3220 | `private` / static | `string` | [代码事实] 实现 `FormatVector` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 Rotate(Vector2 v, float angle)` | 3222-3228 | `private` / static | `Vector2` | [代码事实] 实现 `Rotate` 对应的局部计算、状态转换或辅助操作。 |
| `private static float Cross(Vector2 a, Vector2 b)` | 3230-3233 | `private` / static | `float` | [代码事实] 实现 `Cross` 对应的局部计算、状态转换或辅助操作。 |
| `private static int PhysicalBendSign(float bend)` | 3235-3243 | `private` / static | `int` | [代码事实] 实现 `PhysicalBendSign` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 SafeNormalize(Vector2 v, Vector2 fallback)` | 3245-3248 | `private` / static | `Vector2` | [代码事实] 实现 `SafeNormalize` 对应的局部计算、状态转换或辅助操作。 |
| `private static float QuinticSmoothStep(float t)` | 3250-3255 | `private` / static | `float` | [代码事实] 实现 `QuinticSmoothStep` 对应的局部计算、状态转换或辅助操作。 |
| `private static float WrapAngle(float angle)` | 3257-3263 | `private` / static | `float` | [代码事实] 实现 `WrapAngle` 对应的局部计算、状态转换或辅助操作。 |
| `private static float UnwrapNear(float reference, float angle)` | 3265-3268 | `private` / static | `float` | [代码事实] 实现 `UnwrapNear` 对应的局部计算、状态转换或辅助操作。 |
| `private static float AngleDelta(float from, float to)` | 3270-3273 | `private` / static | `float` | [代码事实] 实现 `AngleDelta` 对应的局部计算、状态转换或辅助操作。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-4 | `using Godot; / using System; / …` | [代码事实] 引入本块所需命名空间。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 5-13 | `public partial class ProceduralTransferController : Node2D / #region 01 导出参数：机器人节点、工位几何、运动时序和 UI 绑定` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 14-16 | `[ExportGroup("Robot")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 17-17 | `[Export] public Node2D BaseOrigin;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 18-18 | `[Export] public Node2D Joint2;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 19-19 | `[Export] public Node2D Joint3;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 20-20 | `[Export] public Node2D Joint4;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 21-21 | `[Export] public Node2D EndEffector;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 22-22 | `[Export] public Sprite2D Wafer;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 23-24 | `[Export] public Sprite2D StationVisual;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 25-27 | `[ExportGroup("Geometry")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 28-28 | `[Export] public float Link1Length = 168f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 29-29 | `[Export] public float Link2Length = 168f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 30-30 | `[Export] public float ToolLength = 220f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 31-31 | `[Export] public float HomeRadius = 180f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 32-32 | `[Export] public float RadialExtendDistance = 150f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 33-33 | `[Export] public float CenterLineTolerance = 8f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 34-34 | `[Export] public float StationMouthInset = 32f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 35-38 | `[Export] public float StationVisualRotationOffsetDeg = 90f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 39-40 | `[Export] public Vector2 PickupLocalOffset = new(69f, 0f);` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 41-42 | `[ExportGroup("Motion")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 43-43 | `[Export] public float EndEffectorSpeedPxPerSecond = 500f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 44-44 | `[Export] public float MotionRampDuration = 0.08f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 45-45 | `[Export] public float DwellDuration = 0.35f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 46-46 | `[Export] public float TransitionTrimDistance = 72f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 47-47 | `[Export] public float MinimumInlineSafetyLength = 96f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 48-48 | `[Export] public float BezierHandleRatio = 0.42f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 49-50 | `[Export] public float WristSingularityMargin = 72f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 51-52 | `[ExportGroup("Inline Planner")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 53-53 | `[Export] public InlinePlannerMode InlinePlanner = InlinePlannerMode.TangentIntersectionOptimized;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 54-54 | `[Export] public bool FallbackToLegacyOnPlannerFailure = true;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 55-56 | `[Export] public bool DebugDrawInlinePlanner;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 57-58 | `[Export] public TransitionOrientationMode OptimizedTransitionOrientation = TransitionOrientationMode.FollowPathTangent;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 59-59 | `[Export] public float PlannerAngleSearchRangeDeg = 20f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 60-60 | `[Export] public float PlannerCoarseAngleStepDeg = 4f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 61-62 | `[Export] public float PlannerFineAngleStepDeg = 0.5f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 63-63 | `[Export] public float PlannerMinimumTrimDistance = 24f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 64-65 | `[Export] public float PlannerTrimStep = 12f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 66-66 | `[Export] public float PlannerMinimumIkReachMargin = 4f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 67-67 | `[Export] public float PlannerMaximumJointStepDeg = 6f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 68-69 | `[Export] public float PlannerMaximumCurvature = 0.035f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 70-70 | `[Export] public float PlannerTotalLengthWeight = 1f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 71-71 | `[Export] public float PlannerTransitionLengthWeight = 0.7f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 72-72 | `[Export] public float PlannerCurvatureWeight = 5f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 73-73 | `[Export] public float PlannerCurvatureVariationWeight = 2f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 74-74 | `[Export] public float PlannerAngleDeviationWeight = 0.35f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 75-75 | `[Export] public float PlannerJointTravelWeight = 0.12f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 76-76 | `[Export] public float PlannerJointStepWeight = 0.35f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 77-77 | `[Export] public float PlannerReachMarginWeight = 0.2f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 78-79 | `[Export] public float PlannerInlineExcessWeight = 0.1f;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 80-81 | `[ExportGroup("UI")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 82-82 | `[Export] public HSlider StationSideSlider;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 83-83 | `[Export] public HSlider AxisDistanceSlider;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 84-84 | `[Export] public HSlider LateralOffsetSlider;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 85-85 | `[Export] public HSlider InlineStrokeSlider;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 86-86 | `[Export] public HSlider RetractRadiusSlider;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 87-87 | `[Export] public HSlider MotionSpeedSlider;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 88-88 | `[Export] public Label StationSideLabel;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 89-89 | `[Export] public Label AxisDistanceLabel;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 90-90 | `[Export] public Label LateralOffsetLabel;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 91-91 | `[Export] public Label InlineStrokeLabel;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 92-92 | `[Export] public Label RetractRadiusLabel;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 93-93 | `[Export] public Label MotionSpeedLabel;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 94-94 | `[Export] public Label ModeLabel;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 95-95 | `[Export] public Label PhaseLabel;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 96-96 | `[Export] public Button RunButton;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 97-97 | `[Export] public Button CenterLineButton;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 98-98 | `[Export] public Button PresetButton;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 99-99 | `[Export] public CheckButton AutoLoopButton;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 100-105 | `[Export] public Button ResetButton; / #endregion / …` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 106-115 | `private enum RunState / Idle, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 116-125 | `private enum SegmentKind / Centered, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 126-131 | `private enum SegmentCurveKind / Linear, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 132-137 | `public enum InlinePlannerMode / Legacy, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 138-143 | `public enum TransitionOrientationMode / LegacySmoothStep, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 144-152 | `private enum StationSide / Right = 0, / …` | [代码事实] 声明类型或离散状态域；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 153-156 | `private readonly struct PathSegment` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 157-157 | `public readonly Vector2 A;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 158-158 | `public readonly Vector2 B;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 159-159 | `public readonly Vector2 Control1;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 160-160 | `public readonly Vector2 Control2;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 161-161 | `public readonly Vector2 Control3;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 162-162 | `public readonly Vector2 Control4;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 163-163 | `public readonly float AngleA;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 164-164 | `public readonly float AngleB;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 165-165 | `public readonly SegmentKind Kind;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 166-166 | `public readonly SegmentCurveKind CurveKind;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 167-167 | `public readonly bool HasJointPose;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 168-168 | `public readonly float J2A;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 169-169 | `public readonly float J3A;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 170-170 | `public readonly float J4A;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 171-171 | `public readonly float J2B;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 172-172 | `public readonly float J3B;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 173-174 | `public readonly float J4B;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 259-261 | `private readonly struct PoseSample` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 262-262 | `public readonly Vector2 Position;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 263-263 | `public readonly float Angle;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 264-264 | `public readonly SegmentKind Kind;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 265-265 | `public readonly bool HasJointPose;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 266-266 | `public readonly float J2;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 267-267 | `public readonly float J3;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 268-269 | `public readonly float J4;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 293-296 | `private readonly struct StationPreset` | [代码事实] 声明类型或离散状态域。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 297-297 | `public readonly StationSide Side;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 298-298 | `public readonly float AxisDistance;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 299-299 | `public readonly float LateralOffset;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 300-301 | `public readonly float InlineStroke;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 311-312 | `private readonly struct G2TransitionMetrics` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 313-313 | `public readonly float Score;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 314-314 | `public readonly float Length;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 315-315 | `public readonly float MaximumCurvature;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 316-316 | `public readonly float CurvatureVariation;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 317-318 | `public readonly int InflectionCount;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 334-335 | `private readonly struct JointPose` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 336-336 | `public readonly float J2;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 337-337 | `public readonly float J3;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 338-339 | `public readonly float J4;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 348-349 | `private sealed class InlineJunctionPlan` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 350-350 | `public Vector2 Home;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 351-351 | `public Vector2 RadialDirection;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 352-352 | `public Vector2 Intersection;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 353-353 | `public Vector2 RadialEnd;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 354-354 | `public Vector2 InlineStart;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 355-355 | `public Vector2 Control1;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 356-356 | `public Vector2 Control2;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 357-357 | `public Vector2 Control3;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 358-358 | `public Vector2 Control4;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 359-359 | `public JointPose HomeJoints;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 360-360 | `public JointPose RadialEndJoints;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 361-361 | `public float HomeToolAngle;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 362-362 | `public float InlineAngle;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 363-363 | `public int BendSign;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 364-364 | `public float Score;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 365-365 | `public float TotalLength;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 366-366 | `public float TransitionLength;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 367-367 | `public float MaximumCurvature;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 368-368 | `public float CurvatureVariation;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 369-369 | `public int InflectionCount;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 370-370 | `public float MinimumIkReachMargin;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 371-371 | `public float MaximumJointStep;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 372-372 | `public float JointTravel;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 373-373 | `public float InlineLength;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 374-374 | `public float RadialAngleDeviation;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 375-375 | `public float RadialTrim;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 376-376 | `public float InlineTrim;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 377-377 | `public bool UsesPathTangent;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 378-384 | `public string SelectionNote = string.Empty; / #endregion / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 385-385 | `private readonly List<PathSegment> _segments = new();` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 386-386 | `private readonly List<float> _segmentLengths = new();` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 387-388 | `private readonly List<float[]> _segmentArcLengthTables = new();` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 389-397 | `private readonly StationPreset[] _presets = / new(StationSide.Right, 500f, -160f, 145f), / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 398-399 | `private RunState _state = RunState.Idle;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 400-400 | `private StationSide _stationSide = StationSide.Right;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 401-401 | `private float _axisDistance = 500f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 402-402 | `private float _lateralOffset = -160f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 403-404 | `private float _inlineStroke = 180f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 405-405 | `private Vector2 _targetOffset;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 406-406 | `private Vector2 _targetGlobal;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 407-407 | `private Vector2 _inlineStartGlobal;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 408-410 | `private Vector2 _radialEndGlobal;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 411-411 | `private Vector2 _motionDir = Vector2.Right;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 412-412 | `private Vector2 _sideTangent = Vector2.Down;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 413-413 | `private float _totalDuration = 1f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 414-414 | `private float _totalPathLength = 1f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 415-415 | `private ArcLengthMotionProfile _motionProfile;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 416-417 | `private float _stateTime;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 418-418 | `private float _j2;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 419-419 | `private float _j3;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 420-421 | `private float _j4;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 422-422 | `private int _preferredBendSign = 1;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 423-424 | `private bool _isCentered;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 425-425 | `private bool _carryingWafer;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 426-426 | `private bool _placing;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 427-427 | `private int _presetIndex;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 428-429 | `private float _autoLoopDelay;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 430-430 | `private InlineJunctionPlan _selectedInlinePlan;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 431-431 | `private InlineJunctionPlan _runnerUpInlinePlan;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 432-432 | `private Vector2 _legacyRadialDirection = Vector2.Right;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 433-433 | `private bool _plannerUsedLegacyFallback;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 434-434 | `private string _plannerFallbackReason = string.Empty;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 435-440 | `private bool _transitionUsesPathTangent; / #endregion / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 708-711 | `#endregion / #region 05 UI 与工位参数：滑条配置、按钮事件、预设、鼠标选点和参数约束` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 956-959 | `#endregion / #region 06 路径规划：根据工位偏移生成径向、过渡、直排或对心路径` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2619-2622 | `#endregion / #region 07 路径采样与执行：按状态机时间采样末端轨迹并写回关节` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2735-2738 | `#endregion / #region 09 运动学求解：连续 IK、多解选择、折叠方向保持和候选解评分` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2868-2871 | `#endregion / #region 10 晶圆跟随、UI 文案与工位图像对齐` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2943-2946 | `#endregion / #region 11 几何与径向辅助：可达半径、工具偏移、末端位置和径向伸缩搜索` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 3061-3064 | `#endregion / #region 12 通用工具：工位方向、颜色、名称、向量、角度与插值函数` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 3275-3276 | `#endregion` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public PathSegment(Vector2 a, Vector2 b, float angleA, float angleB, SegmentKind kind)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PathSegment` |
| 行号 | `ProceduralTransferController.cs:L175-L194` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `Vector2 a`<br>`Vector2 b`<br>`float angleA`<br>`float angleB`<br>`SegmentKind kind` |
| 主要作用 | [代码事实] 实现 `PathSegment` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `A, B, Control1, Control2, Control3, Control4, AngleA, AngleB, Kind, CurveKind, HasJointPose, J2A, J3A, J4A, J2B, J3B, J4B` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 175-186 | `public PathSegment(Vector2 a, Vector2 b, float angleA, float angleB, SegmentKind kind) / A = a; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 187-194 | `HasJointPose = false; / J2A = 0f; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public PathSegment( Vector2 a, Vector2 b, float angleA, float angleB, SegmentKind kind, float j2A, float j3A, float j4A, float j2B, float j3B, float j4B)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PathSegment` |
| 行号 | `ProceduralTransferController.cs:L196-L226` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `Vector2 a`<br>`Vector2 b`<br>`float angleA`<br>`float angleB`<br>`SegmentKind kind`<br>`float j2A`<br>`float j3A`<br>`float j4A`<br>`float j2B`<br>`float j3B`<br>`float j4B` |
| 主要作用 | [代码事实] 实现 `PathSegment` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `A, B, Control1, Control2, Control3, Control4, AngleA, AngleB, Kind, CurveKind, HasJointPose, J2A, J3A, J4A, J2B, J3B, J4B` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 196-207 | `public PathSegment( / Vector2 a, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 208-219 | `A = a; / B = b; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 220-226 | `J2A = j2A; / J3A = j3A; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public PathSegment( Vector2 a, Vector2 control1, Vector2 control2, Vector2 control3, Vector2 control4, Vector2 b, float angleA, float angleB, SegmentKind kind)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PathSegment` |
| 行号 | `ProceduralTransferController.cs:L228-L256` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `Vector2 a`<br>`Vector2 control1`<br>`Vector2 control2`<br>`Vector2 control3`<br>`Vector2 control4`<br>`Vector2 b`<br>`float angleA`<br>`float angleB`<br>`SegmentKind kind` |
| 主要作用 | [代码事实] 实现 `PathSegment` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `A, B, Control1, Control2, Control3, Control4, AngleA, AngleB, Kind, CurveKind, HasJointPose, J2A, J3A, J4A, J2B, J3B, J4B` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 228-239 | `public PathSegment( / Vector2 a, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 240-251 | `B = b; / Control1 = control1; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 252-256 | `J4A = 0f; / J2B = 0f; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public PoseSample(Vector2 position, float angle, SegmentKind kind)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PoseSample` |
| 行号 | `ProceduralTransferController.cs:L270-L279` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `Vector2 position`<br>`float angle`<br>`SegmentKind kind` |
| 主要作用 | [代码事实] 实现 `PoseSample` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Position, Angle, Kind, HasJointPose, J2, J3, J4` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 270-279 | `public PoseSample(Vector2 position, float angle, SegmentKind kind) / Position = position; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public PoseSample(Vector2 position, float angle, SegmentKind kind, float j2, float j3, float j4)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PoseSample` |
| 行号 | `ProceduralTransferController.cs:L281-L290` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `Vector2 position`<br>`float angle`<br>`SegmentKind kind`<br>`float j2`<br>`float j3`<br>`float j4` |
| 主要作用 | [代码事实] 实现 `PoseSample` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Position, Angle, Kind, HasJointPose, J2, J3, J4` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 281-290 | `public PoseSample(Vector2 position, float angle, SegmentKind kind, float j2, float j3, float j4) / Position = position; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public StationPreset(StationSide side, float axisDistance, float lateralOffset, float inlineStroke)`

| 项目 | 内容 |
|---|---|
| 方法名 | `StationPreset` |
| 行号 | `ProceduralTransferController.cs:L302-L308` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `StationSide side`<br>`float axisDistance`<br>`float lateralOffset`<br>`float inlineStroke` |
| 主要作用 | [代码事实] 实现 `StationPreset` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Side, AxisDistance, LateralOffset, InlineStroke` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 302-308 | `public StationPreset(StationSide side, float axisDistance, float lateralOffset, float inlineStroke) / Side = side; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public G2TransitionMetrics( float score, float length, float maximumCurvature, float curvatureVariation, int inflectionCount)`

| 项目 | 内容 |
|---|---|
| 方法名 | `G2TransitionMetrics` |
| 行号 | `ProceduralTransferController.cs:L319-L331` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `float score`<br>`float length`<br>`float maximumCurvature`<br>`float curvatureVariation`<br>`int inflectionCount` |
| 主要作用 | [代码事实] 实现 `G2TransitionMetrics` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Score, Length, MaximumCurvature, CurvatureVariation, InflectionCount` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 319-330 | `public G2TransitionMetrics( / float score, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 331-331 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public JointPose(float j2, float j3, float j4)`

| 项目 | 内容 |
|---|---|
| 方法名 | `JointPose` |
| 行号 | `ProceduralTransferController.cs:L340-L345` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `float j2`<br>`float j3`<br>`float j4` |
| 主要作用 | [代码事实] 实现 `JointPose` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `J2, J3, J4` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 340-345 | `public JointPose(float j2, float j3, float j4) / J2 = j2; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public override void _Ready()`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Ready` |
| 行号 | `ProceduralTransferController.cs:L441-L462` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_j2, _j3, _j4` |
| 调用的方法 | [代码事实] `GD.PrintErr, ConfigureSliders, WireUi, ApplyPreset, ApplyHomePose, RefreshWafer, RefreshUi, QueueRedraw` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 441-447 | `public override void _Ready() / if (BaseOrigin == null \|\| Joint2 == null \|\| Joint3 == null \|\| Joint4 == null \|\| EndEffector == null) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 449-452 | `_j2 = Joint2.Rotation; / _j3 = Joint3.Rotation; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 454-462 | `ConfigureSliders(); / WireUi(); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public override void _Process(double delta)`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Process` |
| 行号 | `ProceduralTransferController.cs:L464-L536` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `double delta` |
| 主要作用 | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_autoLoopDelay, _stateTime, _state, _carryingWafer` |
| 调用的方法 | [代码事实] `StartCycle, Mathf.Clamp, SamplePath, ApplyPose, RefreshWafer, RefreshUi, ApplyHomePose, QueueRedraw` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 464-466 | `public override void _Process(double delta) / float dt = (float)delta;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 468-476 | `if (_state == RunState.Idle) / if (AutoLoopButton != null && AutoLoopButton.ButtonPressed) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 478-481 | `return; / _stateTime += dt;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 483-488 | `if (_state == RunState.Extend) / float t = Mathf.Clamp(_stateTime / _totalDuration, 0f, 1f); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 490-501 | `if (t >= 1f) / _state = RunState.Dwell; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 502-505 | `PoseSample pose = SamplePath(1f); / ApplyPose(pose); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 507-518 | `if (_stateTime >= DwellDuration) / _state = RunState.Retract; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 519-530 | `PoseSample pose = SamplePath(pathT); / ApplyPose(pose); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 531-536 | `RefreshWafer(); / QueueRedraw();` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public override void _Input(InputEvent e)`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Input` |
| 行号 | `ProceduralTransferController.cs:L538-L554` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `InputEvent e` |
| 主要作用 | [代码事实] 接收场景输入并转换为工位或控制操作。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `GetViewport().GetMousePosition, GetViewport, SetStationFromOffset` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 538-547 | `public override void _Input(InputEvent e) / if (e is not InputEventMouseButton mouse \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 549-551 | `Vector2 click = GetViewport().GetMousePosition(); / if (click.X < 390f) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 553-554 | `SetStationFromOffset(click - BaseOrigin.GlobalPosition);` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `public override void _Draw()`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Draw` |
| 行号 | `ProceduralTransferController.cs:L556-L604` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 依据当前状态绘制路径、进度或诊断图形。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `prev, i, step` |
| 调用的方法 | [代码事实] `ToLocal, MaxEndReach, DrawLine, DrawArc, DrawCircle, WithAlpha, SegmentColor, SegmentPosition, DrawInlinePlannerDebug` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 556-559 | `public override void _Draw() / if (BaseOrigin == null \|\| _segments.Count == 0) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 561-567 | `Vector2 basePos = ToLocal(BaseOrigin.GlobalPosition); / float maxReach = MaxEndReach(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 569-575 | `Vector2 target = ToLocal(_targetGlobal); / Vector2 inlineStart = ToLocal(_inlineStartGlobal); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 577-581 | `DrawLine(rowA, rowB, new Color(0.9f, 0.95f, 1f, 0.2f), 2f); / DrawLine(inlineStart, target, new Color(0.3f, 0.7f, 1f, 0.95f), 7f); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 583-594 | `for (int i = 0; i < _segments.Count; i++) / PathSegment segment = _segments[i]; / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 595-597 | `prev = cur;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 599-604 | `DrawCircle(ToLocal(_radialEndGlobal), 5f, new Color(0.22f, 0.9f, 0.55f, 0.95f)); / DrawCircle(inlineStart, 5f, new Color(1f, 0.8f, 0.25f, 0.95f)); / …` | [代码事实] 检查条件并选择失败或分支路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private void DrawInlinePlannerDebug(Vector2 baseLocal)`

| 项目 | 内容 |
|---|---|
| 方法名 | `DrawInlinePlannerDebug` |
| 行号 | `ProceduralTransferController.cs:L606-L677` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `Vector2 baseLocal` |
| 主要作用 | [代码事实] 把当前几何或状态绘制到 Canvas。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `ToLocal, CurrentTransitionTrimDistance, DrawLine, MaxEndReach, DrawPlannerBezier, DrawString, DrawCircle, DrawPlannerArrow` |
| 被谁调用 | [代码事实] `ProceduralTransferController._Draw@L556` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 606-617 | `private void DrawInlinePlannerDebug(Vector2 baseLocal) / Color stationAxisColor = new(0.72f, 0.78f, 0.86f, 0.65f); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 618-620 | `baseLocal + _legacyRadialDirection * MaxEndReach(), / legacyColor, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 622-630 | `if (_runnerUpInlinePlan != null) / DrawLine( / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 632-643 | `if (_selectedInlinePlan == null) / string fallbackText = _plannerUsedLegacyFallback / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 644-646 | `legacyColor); / return;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 648-659 | `InlineJunctionPlan plan = _selectedInlinePlan; / Vector2 intersection = ToLocal(plan.Intersection); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 660-671 | `ThemeDB.FallbackFont, / intersection + new Vector2(8f, -8f), / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 672-677 | `$"inf={plan.InflectionCount}", / HorizontalAlignment.Left, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void DrawPlannerBezier(InlineJunctionPlan plan, Color color, float width)`

| 项目 | 内容 |
|---|---|
| 方法名 | `DrawPlannerBezier` |
| 行号 | `ProceduralTransferController.cs:L679-L697` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `InlineJunctionPlan plan`<br>`Color color`<br>`float width` |
| 主要作用 | [代码事实] 把当前几何或状态绘制到 Canvas。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `previous, i` |
| 调用的方法 | [代码事实] `ToLocal, QuinticBezier, DrawLine` |
| 被谁调用 | [代码事实] `ProceduralTransferController.DrawInlinePlannerDebug@L606` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 679-690 | `private void DrawPlannerBezier(InlineJunctionPlan plan, Color color, float width) / const int steps = 40; / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 691-697 | `plan.Control4, / plan.InlineStart, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void DrawPlannerArrow(Vector2 origin, Vector2 direction, Color color)`

| 项目 | 内容 |
|---|---|
| 方法名 | `DrawPlannerArrow` |
| 行号 | `ProceduralTransferController.cs:L699-L706` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `Vector2 origin`<br>`Vector2 direction`<br>`Color color` |
| 主要作用 | [代码事实] 把当前几何或状态绘制到 Canvas。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `direction` |
| 调用的方法 | [代码事实] `SafeNormalize, DrawLine, Rotate` |
| 被谁调用 | [代码事实] `ProceduralTransferController.DrawInlinePlannerDebug@L606` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 699-706 | `private void DrawPlannerArrow(Vector2 origin, Vector2 direction, Color color) / direction = SafeNormalize(direction, Vector2.Right); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void ConfigureSliders()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ConfigureSliders` |
| 行号 | `ProceduralTransferController.cs:L712-L758` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `ConfigureSliders` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `StationSideSlider.MinValue, StationSideSlider.MaxValue, StationSideSlider.Step, StationSideSlider.Rounded, AxisDistanceSlider.MinValue, AxisDistanceSlider.MaxValue, AxisDistanceSlider.Step, LateralOffsetSlider.MinValue, LateralOffsetSlider.MaxValue, LateralOffsetSlider.Step, InlineStrokeSlider.MinValue, InlineStrokeSlider.MaxValue, InlineStrokeSlider.Step, RetractRadiusSlider.MinValue, RetractRadiusSlider.MaxValue, RetractRadiusSlider.Step, MotionSpeedSlider.MinValue, MotionSpeedSlider.MaxValue, MotionSpeedSlider.Step, MotionSpeedSlider.Value` |
| 调用的方法 | [代码事实] `Mathf.Max, MaxRetractRadius` |
| 被谁调用 | [代码事实] `ProceduralTransferController._Ready@L441` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 712-721 | `private void ConfigureSliders() / if (StationSideSlider != null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 723-728 | `if (AxisDistanceSlider != null) / AxisDistanceSlider.MinValue = 350; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 730-735 | `if (LateralOffsetSlider != null) / LateralOffsetSlider.MinValue = -220; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 737-742 | `if (InlineStrokeSlider != null) / InlineStrokeSlider.MinValue = Mathf.Max(80f, MinimumInlineSafetyLength); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 744-749 | `if (RetractRadiusSlider != null) / RetractRadiusSlider.MinValue = 130; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 751-758 | `if (MotionSpeedSlider != null) / MotionSpeedSlider.MinValue = 100; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void WireUi()`

| 项目 | 内容 |
|---|---|
| 方法名 | `WireUi` |
| 行号 | `ProceduralTransferController.cs:L760-L783` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `WireUi` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `StationSideSlider.ValueChanged, AxisDistanceSlider.ValueChanged, LateralOffsetSlider.ValueChanged, InlineStrokeSlider.ValueChanged, RetractRadiusSlider.ValueChanged, MotionSpeedSlider.ValueChanged, RunButton.Pressed, CenterLineButton.Pressed, PresetButton.Pressed, ResetButton.Pressed` |
| 调用的方法 | [代码事实] `OnStationControlsChanged` |
| 被谁调用 | [代码事实] `ProceduralTransferController._Ready@L441` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 760-771 | `private void WireUi() / if (StationSideSlider != null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 772-783 | `RetractRadiusSlider.ValueChanged += _ => OnStationControlsChanged(); / if (MotionSpeedSlider != null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void OnStationControlsChanged()`

| 项目 | 内容 |
|---|---|
| 方法名 | `OnStationControlsChanged` |
| 行号 | `ProceduralTransferController.cs:L785-L811` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 响应 Signal、按钮或状态变化回调并更新控制状态。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_stationSide, _axisDistance, _lateralOffset, _inlineStroke, HomeRadius, EndEffectorSpeedPxPerSecond` |
| 调用的方法 | [代码事实] `Math.Clamp, Mathf.RoundToInt, ClampStationParameters, SyncStationSliders, BuildPath, ApplyHomePose, RefreshWafer, RefreshUi, QueueRedraw` |
| 被谁调用 | [代码事实] `ProceduralTransferController.WireUi@L760` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 785-788 | `private void OnStationControlsChanged() / if (_state != RunState.Idle) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 790-801 | `_stationSide = (StationSide)Math.Clamp( / Mathf.RoundToInt(StationSideSlider != null ? (float)StationSideSlider.Value : (float)_stationSide), / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 802-811 | `: EndEffectorSpeedPxPerSecond; / ClampStationParameters(); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private void StartCycle()`

| 项目 | 内容 |
|---|---|
| 方法名 | `StartCycle` |
| 行号 | `ProceduralTransferController.cs:L813-L828` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `StartCycle` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_placing, _state, _stateTime, _autoLoopDelay` |
| 调用的方法 | [代码事实] `BuildPath, ApplyHomePose, RefreshWafer, RefreshUi` |
| 被谁调用 | [代码事实] `ProceduralTransferController._Process@L464` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 813-816 | `private void StartCycle() / if (_state != RunState.Idle \|\| _segments.Count == 0) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 818-828 | `BuildPath(); / ApplyHomePose(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void ResetToHome()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ResetToHome` |
| 行号 | `ProceduralTransferController.cs:L830-L844` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 恢复该对象管理的状态与缓存到确定初值。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_state, _stateTime, _carryingWafer, _placing, _autoLoopDelay, AutoLoopButton.ButtonPressed` |
| 调用的方法 | [代码事实] `BuildPath, ApplyHomePose, RefreshWafer, RefreshUi, QueueRedraw` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 830-841 | `private void ResetToHome() / _state = RunState.Idle; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 842-844 | `RefreshUi(); / QueueRedraw();` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void MoveToCenterLine()`

| 项目 | 内容 |
|---|---|
| 方法名 | `MoveToCenterLine` |
| 行号 | `ProceduralTransferController.cs:L846-L860` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `MoveToCenterLine` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_lateralOffset` |
| 调用的方法 | [代码事实] `ClampStationParameters, SyncStationSliders, BuildPath, ApplyHomePose, RefreshWafer, RefreshUi, QueueRedraw` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 846-849 | `private void MoveToCenterLine() / if (_state != RunState.Idle) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 851-860 | `_lateralOffset = 0f; / ClampStationParameters(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private void NextPreset()`

| 项目 | 内容 |
|---|---|
| 方法名 | `NextPreset` |
| 行号 | `ProceduralTransferController.cs:L862-L869` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `NextPreset` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_presetIndex` |
| 调用的方法 | [代码事实] `ApplyPreset` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 862-865 | `private void NextPreset() / if (_state != RunState.Idle) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 867-869 | `_presetIndex = (_presetIndex + 1) % _presets.Length; / ApplyPreset(_presetIndex);` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void ApplyPreset(int index)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyPreset` |
| 行号 | `ProceduralTransferController.cs:L871-L887` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `int index` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `_presetIndex, _stationSide, _axisDistance, _lateralOffset, _inlineStroke` |
| 调用的方法 | [代码事实] `Math.Clamp, ClampStationParameters, SyncStationSliders, BuildPath, ApplyHomePose, RefreshWafer, RefreshUi, QueueRedraw` |
| 被谁调用 | [代码事实] `ProceduralTransferController._Ready@L441, ProceduralTransferController.NextPreset@L862` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 871-878 | `private void ApplyPreset(int index) / _presetIndex = Math.Clamp(index, 0, _presets.Length - 1); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 880-887 | `ClampStationParameters(); / SyncStationSliders(); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private void SetStationFromOffset(Vector2 offset)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SetStationFromOffset` |
| 行号 | `ProceduralTransferController.cs:L889-L912` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `Vector2 offset` |
| 主要作用 | [代码事实] 更新配置或运行状态，并同步必要的派生显示/缓存。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `_stationSide, _axisDistance, _lateralOffset` |
| 调用的方法 | [代码事实] `Mathf.Abs, ClampStationParameters, SyncStationSliders, BuildPath, ApplyHomePose, RefreshWafer, RefreshUi, QueueRedraw` |
| 被谁调用 | [代码事实] `ProceduralTransferController._Input@L538` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 889-900 | `private void SetStationFromOffset(Vector2 offset) / if (Mathf.Abs(offset.X) >= Mathf.Abs(offset.Y)) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 901-903 | `_axisDistance = Mathf.Abs(offset.Y); / _lateralOffset = offset.X;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 905-912 | `ClampStationParameters(); / SyncStationSliders(); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private void ClampStationParameters()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ClampStationParameters` |
| 行号 | `ProceduralTransferController.cs:L914-L934` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `ClampStationParameters` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `HomeRadius, _axisDistance, _lateralOffset, _inlineStroke, TransitionTrimDistance, MinimumInlineSafetyLength, BezierHandleRatio, WristSingularityMargin, EndEffectorSpeedPxPerSecond, MotionRampDuration` |
| 调用的方法 | [代码事实] `Mathf.Clamp, MaxRetractRadius, MaxEndReach, Mathf.Sqrt, Mathf.Max, Mathf.Min` |
| 被谁调用 | [代码事实] `ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.MoveToCenterLine@L846, ProceduralTransferController.ApplyPreset@L871, ProceduralTransferController.SetStationFromOffset@L889` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 914-922 | `private void ClampStationParameters() / HomeRadius = Mathf.Clamp(HomeRadius, 130f, MaxRetractRadius()); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 924-934 | `float minInlineStroke = Mathf.Max(80f, MinimumInlineSafetyLength); / float maxStroke = Mathf.Max(minInlineStroke, _axisDistance - HomeRadius - 45f); …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private void SyncStationSliders()`

| 项目 | 内容 |
|---|---|
| 方法名 | `SyncStationSliders` |
| 行号 | `ProceduralTransferController.cs:L936-L954` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `SyncStationSliders` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `RetractRadiusSlider.MaxValue` |
| 调用的方法 | [代码事实] `StationSideSlider.SetValueNoSignal, AxisDistanceSlider.SetValueNoSignal, LateralOffsetSlider.SetValueNoSignal, InlineStrokeSlider.SetValueNoSignal, MaxRetractRadius, RetractRadiusSlider.SetValueNoSignal, MotionSpeedSlider.SetValueNoSignal` |
| 被谁调用 | [代码事实] `ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.MoveToCenterLine@L846, ProceduralTransferController.ApplyPreset@L871, ProceduralTransferController.SetStationFromOffset@L889` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 936-947 | `private void SyncStationSliders() / if (StationSideSlider != null) / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 948-954 | `RetractRadiusSlider.MaxValue = MaxRetractRadius(); / RetractRadiusSlider.SetValueNoSignal(HomeRadius); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void BuildPath()`

| 项目 | 内容 |
|---|---|
| 方法名 | `BuildPath` |
| 行号 | `ProceduralTransferController.cs:L960-L1078` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_selectedInlinePlan, _runnerUpInlinePlan, _plannerUsedLegacyFallback, _plannerFallbackReason, _transitionUsesPathTangent, _motionDir, _sideTangent, _targetOffset, _targetGlobal, _inlineStartGlobal, _isCentered, _legacyRadialDirection, _radialEndGlobal, _totalDuration` |
| 调用的方法 | [代码事实] `_segments.Clear, SideDirection, SideTangent, Mathf.Abs, SafeNormalize, UpdateBendPreference, _motionDir.Angle, SelectBendPreferenceForHome, AngleToVector, SolveIk, (_targetGlobal - basePos).Length, FindRadialExtensionParameter, ComputeEndEffectorPosition, _segments.Add, PreferredBendSignForStation, TryPlanOptimizedInlineJunction, CommitOptimizedOffsetPath, PrintSelectedPlannerDiagnostics, GD.PushWarning, SideName, BuildLegacyOffsetPath, GD.PrintErr, BuildPlannerFailureHoldPath, RebuildPathLengthCache, ArcLengthMotionProfile.TryCreate, CurrentEndEffectorSpeed, CurrentMotionRampDuration, UpdateStationVisual` |
| 被谁调用 | [代码事实] `ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.StartCycle@L813, ProceduralTransferController.ResetToHome@L830, ProceduralTransferController.MoveToCenterLine@L846, ProceduralTransferController.ApplyPreset@L871, ProceduralTransferController.SetStationFromOffset@L889` |
| 失败处理 | [代码事实] 会输出 Godot 错误/警告。 |
| 机械含义 | [代码事实] 把 TCP/腕点目标转换为 Joint2、Joint3、Joint4；分支与角度连续性决定机械臂折叠方向是否稳定。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 960-967 | `private void BuildPath() / _segments.Clear(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 969-980 | `Vector2 basePos = BaseOrigin.GlobalPosition; / _motionDir = SideDirection(_stationSide); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 981-989 | `: SafeNormalize(_targetOffset, _motionDir); / if (_isCentered) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 991-993 | `SolveIk(home, AngleToVector(inlineAngle), true, out float homeJ2, out float homeJ3, out float homeJ4); / float homeToolAngle = homeJ2 + homeJ3 + home…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 995-1000 | `float targetRadius = (_targetGlobal - basePos).Length(); / float s = FindRadialExtensionParameter(homeJ2, homeJ3, homeJ4, radialDir, targetRadius, ba…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1002-1013 | `_segments.Add(new PathSegment( / home, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1014-1025 | `else if (InlinePlanner == InlinePlannerMode.TangentIntersectionOptimized) / Vector2 rawInlineStartGlobal = _inlineStartGlobal; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1026-1037 | `out string failureReason)) / _selectedInlinePlan = selected; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1038-1049 | `_plannerUsedLegacyFallback = true; / GD.PushWarning( / …` | [代码事实] 发布可追踪的错误/警告；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1050-1058 | `$"reason={failureReason}"); / BuildPlannerFailureHoldPath(basePos); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1060-1071 | `RebuildPathLengthCache(); / if (!ArcLengthMotionProfile.TryCreate( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1072-1075 | `else / _totalDuration = _motionProfile.Duration;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1077-1078 | `UpdateStationVisual();` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void BuildLegacyOffsetPath(Vector2 basePos, Vector2 rawInlineStartGlobal)`

| 项目 | 内容 |
|---|---|
| 方法名 | `BuildLegacyOffsetPath` |
| 行号 | `ProceduralTransferController.cs:L1080-L1146` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `Vector2 basePos`<br>`Vector2 rawInlineStartGlobal` |
| 主要作用 | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_inlineStartGlobal, _radialEndGlobal` |
| 调用的方法 | [代码事实] `UpdateBendPreference, radialDir.Angle, _motionDir.Angle, SelectBendPreferenceForHome, AngleToVector, SolveIk, inlineStartOffset.Length, inlineStartOffset.Dot, Mathf.Max, Mathf.Clamp, Mathf.Min, CurrentTransitionTrimDistance, SmoothRadialTargetRadius, MinInlineStraightDistance, FindRadialExtensionParameter, ComputeEndEffectorPosition, _segments.Add, SafeNormalize, BuildG2BezierControls` |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildPath@L960` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把 TCP/腕点目标转换为 Joint2、Joint3、Joint4；分支与角度连续性决定机械臂折叠方向是否稳定。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1080-1087 | `private void BuildLegacyOffsetPath(Vector2 basePos, Vector2 rawInlineStartGlobal) / UpdateBendPreference(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1089-1100 | `SolveIk(home, AngleToVector(radialAngle), true, out float homeJ2, out float homeJ3, out float homeJ4); / float homeToolAngle = homeJ2 + homeJ3 + home…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 1102-1106 | `float s = FindRadialExtensionParameter(homeJ2, homeJ3, homeJ4, radialDir, trimmedRadialRadius, basePos); / float radialEndJ2 = homeJ2 + s; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1108-1119 | `_segments.Add(new PathSegment( / home, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1120-1131 | `Vector2 radialTangent = SafeNormalize(_radialEndGlobal - home, radialDir); / BuildG2BezierControls( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1132-1143 | `control1, / control2, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1144-1146 | `inlineAngle, / SegmentKind.Inline));` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void CommitOptimizedOffsetPath(InlineJunctionPlan plan)`

| 项目 | 内容 |
|---|---|
| 方法名 | `CommitOptimizedOffsetPath` |
| 行号 | `ProceduralTransferController.cs:L1148-L1183` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `InlineJunctionPlan plan` |
| 主要作用 | [代码事实] 实现 `CommitOptimizedOffsetPath` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_preferredBendSign, _radialEndGlobal, _inlineStartGlobal, _transitionUsesPathTangent` |
| 调用的方法 | [代码事实] `_segments.Add` |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildPath@L960` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1148-1153 | `private void CommitOptimizedOffsetPath(InlineJunctionPlan plan) / _preferredBendSign = plan.BendSign; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1155-1166 | `_segments.Add(new PathSegment( / plan.Home, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1167-1178 | `_segments.Add(new PathSegment( / plan.RadialEnd, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1179-1183 | `_targetGlobal, / plan.InlineAngle, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private void BuildPlannerFailureHoldPath(Vector2 basePos)`

| 项目 | 内容 |
|---|---|
| 方法名 | `BuildPlannerFailureHoldPath` |
| 行号 | `ProceduralTransferController.cs:L1185-L1207` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `Vector2 basePos` |
| 主要作用 | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_radialEndGlobal, _inlineStartGlobal` |
| 调用的方法 | [代码事实] `UpdateBendPreference, SelectBendPreferenceForHome, SolveIk, _segments.Add` |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildPath@L960` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把 TCP/腕点目标转换为 Joint2、Joint3、Joint4；分支与角度连续性决定机械臂折叠方向是否稳定。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1185-1196 | `private void BuildPlannerFailureHoldPath(Vector2 basePos) / UpdateBendPreference(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1197-1207 | `home, / toolAngle, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private bool TryPlanOptimizedInlineJunction( Vector2 basePos, Vector2 rawInlineStartGlobal, Vector2 legacyRadialDirection, int preferredBendSign, out InlineJunctionPlan selected, out InlineJunctionPlan runnerUp, out string failureReason)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryPlanOptimizedInlineJunction` |
| 行号 | `ProceduralTransferController.cs:L1209-L1331` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `Vector2 basePos`<br>`Vector2 rawInlineStartGlobal`<br>`Vector2 legacyRadialDirection`<br>`int preferredBendSign`<br>`out InlineJunctionPlan selected`<br>`out InlineJunctionPlan runnerUp`<br>`out string failureReason` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `selected, runnerUp, failureReason, selected.SelectionNote` |
| 调用的方法 | [代码事实] `SafeNormalize, naturalDirection.Angle, Mathf.DegToRad, Mathf.Clamp, BuildPlannerAngleCandidates, legacyRadialDirection.Angle, SearchInlinePlannerCandidates, SummarizePlannerRejections, selected.RadialDirection.Angle, GD.PushWarning, SideName` |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildPath@L960` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败；[代码事实] 会输出 Godot 错误/警告。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1209-1220 | `private bool TryPlanOptimizedInlineJunction( / Vector2 basePos, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1221-1223 | `Dictionary<string, int> rejectionCounts = new(); / int evaluatedCount = 0; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1225-1233 | `Vector2 naturalDirection = SafeNormalize(rawInlineStartGlobal - basePos, legacyRadialDirection); / float searchCenterAngle = naturalDirection.Angle()…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 1235-1246 | `SearchInlinePlannerCandidates( / basePos, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1247-1258 | `rejectionCounts, / ref evaluatedCount, / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1259-1266 | `null, / "C-shaped asymmetric trim", / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1268-1279 | `bool requiredInflection = selected == null; / if (requiredInflection) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1280-1286 | `"single inflection required after all C-shaped candidates failed", / ref selected, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1288-1294 | `if (selected == null) / failureReason = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1296-1307 | `float fineStep = Mathf.DegToRad(Mathf.Clamp(PlannerFineAngleStepDeg, 0.25f, 1f)); / List<float> fineAngles = BuildPlannerAngleCandidates( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 1308-1319 | `fineAngles, / true, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1321-1328 | `if (selected.InflectionCount > 0) / selected.SelectionNote = / …` | [代码事实] 检查条件并选择失败或分支路径；发布可追踪的错误/警告；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1330-1331 | `return true;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private void SearchInlinePlannerCandidates( Vector2 basePos, Vector2 naturalDirection, int preferredBendSign, List<float> angles, bool allowAsymmetricTrim, int maximumInflectionCount, InlineJunctionPlan trimSeed, string selectionNote, ref InlineJunctionPlan best, ref InlineJunctionPlan runnerUp, Dictionary<string, int> rejectionCounts, ref int evaluatedCount, ref int acceptedCount)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SearchInlinePlannerCandidates` |
| 行号 | `ProceduralTransferController.cs:L1333-L1446` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `Vector2 basePos`<br>`Vector2 naturalDirection`<br>`int preferredBendSign`<br>`List<float> angles`<br>`bool allowAsymmetricTrim`<br>`int maximumInflectionCount`<br>`InlineJunctionPlan trimSeed`<br>`string selectionNote`<br>`ref InlineJunctionPlan best`<br>`ref InlineJunctionPlan runnerUp`<br>`Dictionary<string, int> rejectionCounts`<br>`ref int evaluatedCount`<br>`ref int acceptedCount` |
| 主要作用 | [代码事实] 实现 `SearchInlinePlannerCandidates` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `radialTrims, inlineTrims, evaluatedCount, acceptedCount` |
| 调用的方法 | [代码事实] `Mathf.Clamp, CurrentTransitionTrimDistance, MinInlineStraightDistance, AngleToVector, radialDirection.Dot, IncrementPlannerRejection, TryIntersectPlanningLines, Mathf.Min, BuildPlannerTrimCandidates, BuildLocalPlannerTrimCandidates, Mathf.Abs, TryEvaluateInlineJunctionCandidate, ConsiderInlinePlannerCandidate` |
| 被谁调用 | [代码事实] `ProceduralTransferController.TryPlanOptimizedInlineJunction@L1209` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1333-1344 | `private void SearchInlinePlannerCandidates( / Vector2 basePos, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1345-1354 | `ref int evaluatedCount, / ref int acceptedCount) / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 1356-1363 | `foreach (float angle in angles) / Vector2 radialDirection = AngleToVector(angle); / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1365-1376 | `if (!TryIntersectPlanningLines( / basePos, / …` | [代码事实] 检查条件并选择失败或分支路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1377-1388 | `float maximumRadialTrim = Mathf.Min( / CurrentTransitionTrimDistance(), / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1389-1400 | `float minimumInlineTrim = maximumInlineTrim >= minimumTrim / ? minimumTrim / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1401-1410 | `minimumTrim, / maximumRadialTrim, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1412-1419 | `foreach (float radialTrim in radialTrims) / foreach (float inlineTrim in inlineTrims) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1421-1432 | `evaluatedCount++; / if (!TryEvaluateInlineJunctionCandidate( / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1433-1439 | `selectionNote, / out InlineJunctionPlan candidate, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1441-1446 | `acceptedCount++; / ConsiderInlinePlannerCandidate(candidate, ref best, ref runnerUp);` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private bool TryEvaluateInlineJunctionCandidate( Vector2 basePos, Vector2 naturalDirection, Vector2 radialDirection, Vector2 intersection, float intersectionRadialDistance, float stationOutsideDistance, float radialTrim, float inlineTrim, int preferredBendSign, int maximumInflectionCount, string selectionNote, out InlineJunctionPlan plan, out string rejectionReason)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryEvaluateInlineJunctionCandidate` |
| 行号 | `ProceduralTransferController.cs:L1448-L1594` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `Vector2 basePos`<br>`Vector2 naturalDirection`<br>`Vector2 radialDirection`<br>`Vector2 intersection`<br>`float intersectionRadialDistance`<br>`float stationOutsideDistance`<br>`float radialTrim`<br>`float inlineTrim`<br>`int preferredBendSign`<br>`int maximumInflectionCount`<br>`string selectionNote`<br>`out InlineJunctionPlan plan`<br>`out string rejectionReason` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `plan, rejectionReason, Home, RadialDirection, Intersection, RadialEnd, InlineStart, Control1, Control2, Control3, Control4, HomeJoints, RadialEndJoints, HomeToolAngle, InlineAngle, BendSign, TransitionLength, MaximumCurvature, CurvatureVariation, InflectionCount, InlineLength, RadialAngleDeviation, RadialTrim, InlineTrim, UsesPathTangent, SelectionNote, candidate.TotalLength, candidate.Score` |
| 调用的方法 | [代码事实] `radialDirection.Angle, _motionDir.Angle, TrySelectHomeJointPose, FindOptimizedRadialExtensionParameter, ComputeEndEffectorPosition, (radialEnd - basePos).Dot, Mathf.Abs, Cross, (_targetGlobal - inlineStart).Dot, MinInlineStraightDistance, SafeNormalize, TryBuildG2BezierControls, Mathf.Max, ValidateTransitionMonotonicity, EstimateRadialJointPathLength, AngleDelta, naturalDirection.Angle, ValidateInlineJunctionKinematics, ScoreInlineJunctionCandidate` |
| 被谁调用 | [代码事实] `ProceduralTransferController.SearchInlinePlannerCandidates@L1333` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1448-1459 | `private bool TryEvaluateInlineJunctionCandidate( / Vector2 basePos, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1460-1467 | `out InlineJunctionPlan plan, / out string rejectionReason) / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1469-1478 | `if (!TrySelectHomeJointPose( / home, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1480-1485 | `float requestedRadialRadius = intersectionRadialDistance - radialTrim; / if (requestedRadialRadius <= HomeRadius + 34.9f) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1487-1498 | `float radialParameter = FindOptimizedRadialExtensionParameter( / homeJoints.J2, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1499-1510 | `radialEndJoints.J2, / radialEndJoints.J3, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1511-1517 | `float inlineLength = (_targetGlobal - inlineStart).Dot(_motionDir); / float inlineLateralError = Mathf.Abs(Cross(_targetGlobal - inlineStart, _motion…` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 1519-1530 | `Vector2 radialTangent = SafeNormalize(radialEnd - home, radialDirection); / if (!TryBuildG2BezierControls( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1531-1537 | `out G2TransitionMetrics curveMetrics)) / rejectionReason = maximumInflectionCount == 0 / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 1539-1543 | `if (curveMetrics.MaximumCurvature > Mathf.Max(0.005f, PlannerMaximumCurvature)) / rejectionReason = "curvature limit"; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1545-1556 | `if (!ValidateTransitionMonotonicity( / radialEnd, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1557-1568 | `float radialLength = EstimateRadialJointPathLength(homeJoints, radialEndJoints, basePos); / InlineJunctionPlan candidate = new() / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1569-1580 | `HomeJoints = homeJoints, / RadialEndJoints = radialEndJoints, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1581-1586 | `InlineTrim = inlineTrim, / UsesPathTangent = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1588-1594 | `if (!ValidateInlineJunctionKinematics(candidate, basePos, out rejectionReason)) / return false; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private float FindOptimizedRadialExtensionParameter( float homeJ2, float homeJ3, float homeJ4, Vector2 radialDirection, float targetRadius, Vector2 basePos)`

| 项目 | 内容 |
|---|---|
| 方法名 | `FindOptimizedRadialExtensionParameter` |
| 行号 | `ProceduralTransferController.cs:L1596-L1633` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `float homeJ2`<br>`float homeJ3`<br>`float homeJ4`<br>`Vector2 radialDirection`<br>`float targetRadius`<br>`Vector2 basePos` |
| 主要作用 | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `bestError, best, i` |
| 调用的方法 | [代码事实] `FindRadialExtensionParameter, Mathf.Max, ComputeEndEffectorPosition, (pickup - basePos).Dot, Mathf.Abs` |
| 被谁调用 | [代码事实] `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1596-1607 | `private float FindOptimizedRadialExtensionParameter( / float homeJ2, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1608-1619 | `homeJ4, / radialDirection, / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1620-1631 | `homeJ2 + parameter, / homeJ3 - 2f * parameter, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1632-1633 | `return best;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool TryIntersectPlanningLines( Vector2 basePos, Vector2 radialDirection, Vector2 target, Vector2 motionDirection, out Vector2 intersection, out float radialDistance, out float stationOutsideDistance, out string failureReason)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryIntersectPlanningLines` |
| 行号 | `ProceduralTransferController.cs:L1635-L1688` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `Vector2 basePos`<br>`Vector2 radialDirection`<br>`Vector2 target`<br>`Vector2 motionDirection`<br>`out Vector2 intersection`<br>`out float radialDistance`<br>`out float stationOutsideDistance`<br>`out string failureReason` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `intersection, radialDistance, stationOutsideDistance, failureReason` |
| 调用的方法 | [代码事实] `Cross, Mathf.Sin, Mathf.DegToRad, Mathf.Abs, MaxEndReach, CurrentTransitionTrimDistance` |
| 被谁调用 | [代码事实] `ProceduralTransferController.SearchInlinePlannerCandidates@L1333` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1635-1646 | `private bool TryIntersectPlanningLines( / Vector2 basePos, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1647-1655 | `float minimumStableCross = Mathf.Sin(Mathf.DegToRad(2f)); / if (Mathf.Abs(denominator) < minimumStableCross) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1657-1660 | `Vector2 delta = target - basePos; / radialDistance = Cross(delta, stationOutsideDirection) / denominator; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1662-1666 | `if (radialDistance <= HomeRadius) / failureReason = "intersection behind radial home"; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1668-1677 | `if (stationOutsideDistance <= 0f) / failureReason = "intersection inside station"; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1679-1684 | `float maximumPlanningRadius = MaxEndReach() + CurrentTransitionTrimDistance(); / if (radialDistance > maximumPlanningRadius) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1686-1688 | `failureReason = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidateTransitionMonotonicity( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, out string failureReason)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateTransitionMonotonicity` |
| 行号 | `ProceduralTransferController.cs:L1690-L1731` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `Vector2 p0`<br>`Vector2 p1`<br>`Vector2 p2`<br>`Vector2 p3`<br>`Vector2 p4`<br>`Vector2 p5`<br>`out string failureReason` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `failureReason, previousAxisCoordinate, i` |
| 调用的方法 | [代码事实] `p5.Dot, _targetGlobal.Dot, MinInlineStraightDistance, p0.Dot, QuinticBezierDerivative, derivative.Length, derivative.Dot, QuinticBezier, point.Dot` |
| 被谁调用 | [代码事实] `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1690-1701 | `private bool ValidateTransitionMonotonicity( / Vector2 p0, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1702-1713 | `float minimumInlineLength = MinInlineStraightDistance(); / float previousAxisCoordinate = p0.Dot(_motionDir); / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1714-1725 | `Vector2 point = QuinticBezier(p0, p1, p2, p3, p4, p5, t); / float axisCoordinate = point.Dot(_motionDir); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1726-1731 | `previousAxisCoordinate = axisCoordinate; / failureReason = string.Empty; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private float ScoreInlineJunctionCandidate(InlineJunctionPlan plan)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ScoreInlineJunctionCandidate` |
| 行号 | `ProceduralTransferController.cs:L1733-L1752` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `InlineJunctionPlan plan` |
| 主要作用 | [代码事实] 实现 `ScoreInlineJunctionCandidate` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Max, Mathf.DegToRad, MinInlineStraightDistance` |
| 被谁调用 | [代码事实] `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1733-1739 | `private float ScoreInlineJunctionCandidate(InlineJunctionPlan plan) / float lengthScale = Mathf.Max(_axisDistance, 1f); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1741-1752 | `return / PlannerTotalLengthWeight * (plan.TotalLength / lengthScale) + / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static void ConsiderInlinePlannerCandidate( InlineJunctionPlan candidate, ref InlineJunctionPlan best, ref InlineJunctionPlan runnerUp)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ConsiderInlinePlannerCandidate` |
| 行号 | `ProceduralTransferController.cs:L1754-L1768` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `InlineJunctionPlan candidate`<br>`ref InlineJunctionPlan best`<br>`ref InlineJunctionPlan runnerUp` |
| 主要作用 | [代码事实] 实现 `ConsiderInlinePlannerCandidate` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `runnerUp, best` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `ProceduralTransferController.SearchInlinePlannerCandidates@L1333` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1754-1765 | `private static void ConsiderInlinePlannerCandidate( / InlineJunctionPlan candidate, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1766-1768 | `if (runnerUp == null \|\| candidate.Score < runnerUp.Score) / runnerUp = candidate;` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static List<float> BuildPlannerAngleCandidates( float centerAngle, float range, float step, float requiredAngle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `BuildPlannerAngleCandidates` |
| 行号 | `ProceduralTransferController.cs:L1770-L1784` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `List<float>` |
| 参数 | `float centerAngle`<br>`float range`<br>`float step`<br>`float requiredAngle` |
| 主要作用 | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `List<float>` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `step, i` |
| 调用的方法 | [代码事实] `Mathf.Max, Mathf.DegToRad, Mathf.CeilToInt, AddUniquePlannerAngle` |
| 被谁调用 | [代码事实] `ProceduralTransferController.TryPlanOptimizedInlineJunction@L1209` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1770-1781 | `private static List<float> BuildPlannerAngleCandidates( / float centerAngle, / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1782-1784 | `AddUniquePlannerAngle(angles, requiredAngle); / return angles;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static void AddUniquePlannerAngle(List<float> angles, float angle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `AddUniquePlannerAngle` |
| 行号 | `ProceduralTransferController.cs:L1786-L1795` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `List<float> angles`<br>`float angle` |
| 主要作用 | [代码事实] 实现 `AddUniquePlannerAngle` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Abs, AngleDelta, angles.Add` |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildPlannerAngleCandidates@L1770` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1786-1792 | `private static void AddUniquePlannerAngle(List<float> angles, float angle) / foreach (float existing in angles) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1794-1795 | `angles.Add(angle);` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static List<float> BuildPlannerTrimCandidates(float minimum, float maximum, float step)`

| 项目 | 内容 |
|---|---|
| 方法名 | `BuildPlannerTrimCandidates` |
| 行号 | `ProceduralTransferController.cs:L1797-L1806` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `List<float>` |
| 参数 | `float minimum`<br>`float maximum`<br>`float step` |
| 主要作用 | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `List<float>` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `maximum, value` |
| 调用的方法 | [代码事实] `Mathf.Max, trims.Add, Mathf.Min, Mathf.Abs` |
| 被谁调用 | [代码事实] `ProceduralTransferController.SearchInlinePlannerCandidates@L1333` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1797-1806 | `private static List<float> BuildPlannerTrimCandidates(float minimum, float maximum, float step) / List<float> trims = new(); / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static List<float> BuildLocalPlannerTrimCandidates( float minimum, float maximum, float center, float step)`

| 项目 | 内容 |
|---|---|
| 方法名 | `BuildLocalPlannerTrimCandidates` |
| 行号 | `ProceduralTransferController.cs:L1808-L1819` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `List<float>` |
| 参数 | `float minimum`<br>`float maximum`<br>`float center`<br>`float step` |
| 主要作用 | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `List<float>` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `AddUniquePlannerTrim, Mathf.Clamp` |
| 被谁调用 | [代码事实] `ProceduralTransferController.SearchInlinePlannerCandidates@L1333` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1808-1819 | `private static List<float> BuildLocalPlannerTrimCandidates( / float minimum, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private static void AddUniquePlannerTrim(List<float> trims, float value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `AddUniquePlannerTrim` |
| 行号 | `ProceduralTransferController.cs:L1821-L1830` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `List<float> trims`<br>`float value` |
| 主要作用 | [代码事实] 实现 `AddUniquePlannerTrim` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Abs, trims.Add` |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildLocalPlannerTrimCandidates@L1808` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1821-1827 | `private static void AddUniquePlannerTrim(List<float> trims, float value) / foreach (float existing in trims) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1829-1830 | `trims.Add(value);` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static void IncrementPlannerRejection(Dictionary<string, int> counts, string reason)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IncrementPlannerRejection` |
| 行号 | `ProceduralTransferController.cs:L1832-L1837` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `Dictionary<string, int> counts`<br>`string reason` |
| 主要作用 | [代码事实] 实现 `IncrementPlannerRejection` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `reason, counts[reason]` |
| 调用的方法 | [代码事实] `string.IsNullOrWhiteSpace, counts.TryGetValue` |
| 被谁调用 | [代码事实] `ProceduralTransferController.SearchInlinePlannerCandidates@L1333` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1832-1837 | `private static void IncrementPlannerRejection(Dictionary<string, int> counts, string reason) / reason = string.IsNullOrWhiteSpace(reason) ? "unspecif…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static string SummarizePlannerRejections(Dictionary<string, int> counts)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SummarizePlannerRejections` |
| 行号 | `ProceduralTransferController.cs:L1839-L1856` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `string` |
| 参数 | `Dictionary<string, int> counts` |
| 主要作用 | [代码事实] 实现 `SummarizePlannerRejections` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `summary, i` |
| 调用的方法 | [代码事实] `ordered.Sort, b.Value.CompareTo, Mathf.Min` |
| 被谁调用 | [代码事实] `ProceduralTransferController.TryPlanOptimizedInlineJunction@L1209` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1839-1842 | `private static string SummarizePlannerRejections(Dictionary<string, int> counts) / if (counts.Count == 0) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1844-1853 | `List<KeyValuePair<string, int>> ordered = new(counts); / ordered.Sort((a, b) => b.Value.CompareTo(a.Value)); / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1855-1856 | `return summary;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private int PreferredBendSignForStation()`

| 项目 | 内容 |
|---|---|
| 方法名 | `PreferredBendSignForStation` |
| 行号 | `ProceduralTransferController.cs:L1858-L1866` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `int` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `PreferredBendSignForStation` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `int` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Cross, SafeNormalize, Mathf.Abs` |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildPath@L960` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1858-1866 | `private int PreferredBendSignForStation() / float sideOfApproach = Cross(_motionDir, SafeNormalize(_targetOffset, _motionDir)); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private bool TrySelectHomeJointPose( Vector2 home, float toolAngle, int fallbackBendSign, out JointPose pose, out int selectedBendSign, out string failureReason)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TrySelectHomeJointPose` |
| 行号 | `ProceduralTransferController.cs:L1868-L1909` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `Vector2 home`<br>`float toolAngle`<br>`int fallbackBendSign`<br>`out JointPose pose`<br>`out int selectedBendSign`<br>`out string failureReason` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `pose, selectedBendSign, failureReason` |
| 调用的方法 | [代码事实] `TryEvaluateUnclampedReachability, Mathf.Max, Mathf.Abs, ComputeWrappedIkPose, ScoreHomeJointPose` |
| 被谁调用 | [代码事实] `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1868-1879 | `private bool TrySelectHomeJointPose( / Vector2 home, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1880-1889 | `toolAngle, / Mathf.Max(0.5f, PlannerMinimumIkReachMargin), / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 1891-1902 | `int currentFoldSign = Mathf.Abs(_j3) > 0.05f ? (_j3 >= 0f ? 1 : -1) : 0; / JointPose positive = ComputeWrappedIkPose(bendAbs, toWrist, toolAngle); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 1903-1905 | `pose = negative; / selectedBendSign = -1;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1907-1909 | `failureReason = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private float ScoreHomeJointPose( JointPose pose, int sign, int currentFoldSign, int fallbackBendSign)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ScoreHomeJointPose` |
| 行号 | `ProceduralTransferController.cs:L1911-L1926` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `JointPose pose`<br>`int sign`<br>`int currentFoldSign`<br>`int fallbackBendSign` |
| 主要作用 | [代码事实] 实现 `ScoreHomeJointPose` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `score` |
| 调用的方法 | [代码事实] `Mathf.Abs, AngleDelta` |
| 被谁调用 | [代码事实] `ProceduralTransferController.TrySelectHomeJointPose@L1868` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1911-1922 | `private float ScoreHomeJointPose( / JointPose pose, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1923-1926 | `else if (currentFoldSign == 0 && sign != fallbackBendSign) / score += 25f; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private JointPose ComputeWrappedIkPose(float bend, Vector2 toWrist, float toolAngle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ComputeWrappedIkPose` |
| 行号 | `ProceduralTransferController.cs:L1928-L1932` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `JointPose` |
| 参数 | `float bend`<br>`Vector2 toWrist`<br>`float toolAngle` |
| 主要作用 | [代码事实] 实现 `ComputeWrappedIkPose` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `JointPose` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `ComputeIkCandidate` |
| 被谁调用 | [代码事实] `ProceduralTransferController.TrySelectHomeJointPose@L1868` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1928-1932 | `private JointPose ComputeWrappedIkPose(float bend, Vector2 toWrist, float toolAngle) / ComputeIkCandidate(bend, toWrist, toolAngle, out float j2, out…` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |

### `private bool TryEvaluateUnclampedReachability( Vector2 pickupPosition, float toolAngle, float requiredMargin, out Vector2 toWrist, out float bendAbs, out float reachMargin, out string failureReason)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryEvaluateUnclampedReachability` |
| 行号 | `ProceduralTransferController.cs:L1934-L1979` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `Vector2 pickupPosition`<br>`float toolAngle`<br>`float requiredMargin`<br>`out Vector2 toWrist`<br>`out float bendAbs`<br>`out float reachMargin`<br>`out string failureReason` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `toWrist, reachMargin, bendAbs, failureReason` |
| 调用的方法 | [代码事实] `Rotate, ToolLocalOffset, toWrist.Length, Mathf.Abs, Mathf.Min, Mathf.Acos, Mathf.Clamp` |
| 被谁调用 | [代码事实] `ProceduralTransferController.TrySelectHomeJointPose@L1868, ProceduralTransferController.TrySolveContinuousIkWithoutMutation@L1981, ProceduralTransferController.ValidateInlineJunctionKinematics@L2044` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1934-1945 | `private bool TryEvaluateUnclampedReachability( / Vector2 pickupPosition, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 1946-1948 | `float minimumReach = Mathf.Abs(Link1Length - Link2Length); / float maximumReach = Link1Length + Link2Length; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1950-1957 | `const float numericalTolerance = 0.001f; / if (distance < minimumReach - numericalTolerance \|\| distance > maximumReach + numericalTolerance) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1959-1965 | `if (reachMargin < requiredMargin) / bendAbs = 0f; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1967-1974 | `float cosine = (distance * distance - Link1Length * Link1Length - Link2Length * Link2Length) / / (2f * Link1Length * Link2Length); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1976-1979 | `bendAbs = Mathf.Acos(Mathf.Clamp(cosine, -1f, 1f)); / failureReason = string.Empty; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private bool TrySolveContinuousIkWithoutMutation( Vector2 pickupPosition, float toolAngle, JointPose previous, int preferredBendSign, out JointPose pose, out float reachMargin, out string failureReason)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TrySolveContinuousIkWithoutMutation` |
| 行号 | `ProceduralTransferController.cs:L1981-L2042` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `Vector2 pickupPosition`<br>`float toolAngle`<br>`JointPose previous`<br>`int preferredBendSign`<br>`out JointPose pose`<br>`out float reachMargin`<br>`out string failureReason` |
| 主要作用 | [代码事实] 尝试求解运动学或约束方程，并以布尔值与错误文本报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `pose, sign, j2, j3, j4, score, bestScore, failureReason, turn` |
| 调用的方法 | [代码事实] `TryEvaluateUnclampedReachability, Mathf.Max, ComputeIkCandidateRaw, UnwrapNear, Mathf.Abs, PhysicalBendSign` |
| 被谁调用 | [代码事实] `ProceduralTransferController.ValidateInlineJunctionKinematics@L2044` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1981-1992 | `private bool TrySolveContinuousIkWithoutMutation( / Vector2 pickupPosition, / …` | [代码事实] 检查条件并选择失败或分支路径；执行逆运动学/可达性求解；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1993-2001 | `toolAngle, / Mathf.Max(0.5f, PlannerMinimumIkReachMargin), / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 2003-2014 | `float bestScore = float.PositiveInfinity; / float twoPi = Mathf.Tau; / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2015-2026 | `out float j3, / out float j4); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 2027-2032 | `continue; / bestScore = score; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2034-2038 | `if (bestScore == float.PositiveInfinity) / failureReason = "no continuous IK candidate"; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2040-2042 | `failureReason = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private bool ValidateInlineJunctionKinematics( InlineJunctionPlan plan, Vector2 basePos, out string failureReason)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateInlineJunctionKinematics` |
| 行号 | `ProceduralTransferController.cs:L2044-L2183` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `InlineJunctionPlan plan`<br>`Vector2 basePos`<br>`out string failureReason` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `failureReason, previous, toolAngle, minimumIkReachMargin, plan.MinimumIkReachMargin, plan.MaximumJointStep, plan.JointTravel, i` |
| 调用的方法 | [代码事实] `Mathf.DegToRad, Mathf.Clamp, LerpJointPose, ComputeEndEffectorPosition, TryEvaluateUnclampedReachability, AccumulateJointMetrics, PhysicalBendSign, QuinticBezier, QuinticBezierDerivative, derivative.Angle, Mathf.LerpAngle, QuinticSmoothStep, TrySolveContinuousIkWithoutMutation, Mathf.Min, plan.InlineStart.Lerp, ToDegrees` |
| 被谁调用 | [代码事实] `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2044-2055 | `private bool ValidateInlineJunctionKinematics( / InlineJunctionPlan plan, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2056-2067 | `Mathf.Clamp(PlannerMaximumJointStepDeg, 1f, 30f)); / JointPose previous = plan.HomeJoints; / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2068-2079 | `if (!TryEvaluateUnclampedReachability( / pickup, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2081-2083 | `AccumulateJointMetrics(previous, current, ref maximumJointStep, ref jointTravel); / previous = current;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2085-2096 | `int transitionBendSign = PhysicalBendSign(plan.RadialEndJoints.J3); / for (int i = 1; i <= transitionSteps; i++) / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2097-2108 | `float toolAngle; / if (plan.UsesPathTangent) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2109-2116 | `else / toolAngle = Mathf.LerpAngle( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2118-2129 | `if (!TrySolveContinuousIkWithoutMutation( / pickup, / …` | [代码事实] 检查条件并选择失败或分支路径；执行逆运动学/可达性求解；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2131-2135 | `if (PhysicalBendSign(current.J3) != transitionBendSign) / failureReason = "transition IK branch change"; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2137-2140 | `minimumIkReachMargin = Mathf.Min(minimumIkReachMargin, reachMargin); / AccumulateJointMetrics(previous, current, ref maximumJointStep, ref jointTrave…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2142-2153 | `for (int i = 1; i <= inlineSteps; i++) / float t = i / (float)inlineSteps; / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；执行逆运动学/可达性求解；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2154-2157 | `failureReason = $"inline {failureReason}"; / return false;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 2159-2163 | `if (PhysicalBendSign(current.J3) != transitionBendSign) / failureReason = "inline IK branch change"; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2165-2168 | `minimumIkReachMargin = Mathf.Min(minimumIkReachMargin, reachMargin); / AccumulateJointMetrics(previous, current, ref maximumJointStep, ref jointTrave…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2170-2176 | `if (maximumJointStep > maximumAllowedStep) / failureReason = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2178-2183 | `plan.MinimumIkReachMargin = minimumIkReachMargin; / plan.MaximumJointStep = maximumJointStep; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private float EstimateRadialJointPathLength( JointPose start, JointPose end, Vector2 basePos)`

| 项目 | 内容 |
|---|---|
| 方法名 | `EstimateRadialJointPathLength` |
| 行号 | `ProceduralTransferController.cs:L2185-L2202` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `JointPose start`<br>`JointPose end`<br>`Vector2 basePos` |
| 主要作用 | [代码事实] 实现 `EstimateRadialJointPathLength` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `length, previous, i` |
| 调用的方法 | [代码事实] `ComputeEndEffectorPosition, LerpJointPose, previous.DistanceTo` |
| 被谁调用 | [代码事实] `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2185-2196 | `private float EstimateRadialJointPathLength( / JointPose start, / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2197-2199 | `length += previous.DistanceTo(current); / previous = current;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2201-2202 | `return length;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static JointPose LerpJointPose(JointPose a, JointPose b, float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `LerpJointPose` |
| 行号 | `ProceduralTransferController.cs:L2204-L2210` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `JointPose` |
| 参数 | `JointPose a`<br>`JointPose b`<br>`float t` |
| 主要作用 | [代码事实] 实现 `LerpJointPose` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `JointPose` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Lerp` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1HomeTransfer@L2100, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L2202, ProceduralTransferController.ValidateInlineJunctionKinematics@L2044, ProceduralTransferController.EstimateRadialJointPathLength@L2185` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2204-2210 | `private static JointPose LerpJointPose(JointPose a, JointPose b, float t) / return new JointPose( / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static void AccumulateJointMetrics( JointPose previous, JointPose current, ref float maximumStep, ref float jointTravel)`

| 项目 | 内容 |
|---|---|
| 方法名 | `AccumulateJointMetrics` |
| 行号 | `ProceduralTransferController.cs:L2212-L2223` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `JointPose previous`<br>`JointPose current`<br>`ref float maximumStep`<br>`ref float jointTravel` |
| 主要作用 | [代码事实] 实现 `AccumulateJointMetrics` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `maximumStep, jointTravel` |
| 调用的方法 | [代码事实] `Mathf.Abs, Mathf.Max` |
| 被谁调用 | [代码事实] `ProceduralTransferController.ValidateInlineJunctionKinematics@L2044` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2212-2223 | `private static void AccumulateJointMetrics( / JointPose previous, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void PrintSelectedPlannerDiagnostics( InlineJunctionPlan selected, InlineJunctionPlan runnerUp)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PrintSelectedPlannerDiagnostics` |
| 行号 | `ProceduralTransferController.cs:L2225-L2260` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `InlineJunctionPlan selected`<br>`InlineJunctionPlan runnerUp` |
| 主要作用 | [代码事实] 实现 `PrintSelectedPlannerDiagnostics` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `GD.Print, SideName, ToDegrees, selected.RadialDirection.Angle, FormatVector, runnerUp.RadialDirection.Angle` |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildPath@L960` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2225-2236 | `private void PrintSelectedPlannerDiagnostics( / InlineJunctionPlan selected, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2237-2248 | `$"intersection={FormatVector(selected.Intersection)}, A={FormatVector(selected.RadialEnd)}, " + / $"B={FormatVector(selected.InlineStart)}, total={se…` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2249-2260 | `$"radialAngle={ToDegrees(runnerUp.RadialDirection.Angle()):F2}deg, " + / $"trim=({runnerUp.RadialTrim:F1},{runnerUp.InlineTrim:F1}), " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void BuildG2BezierControls( Vector2 a, Vector2 b, Vector2 tangentA, Vector2 tangentB, out Vector2 control1, out Vector2 control2, out Vector2 control3, out Vector2 control4)`

| 项目 | 内容 |
|---|---|
| 方法名 | `BuildG2BezierControls` |
| 行号 | `ProceduralTransferController.cs:L2262-L2292` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `Vector2 a`<br>`Vector2 b`<br>`Vector2 tangentA`<br>`Vector2 tangentB`<br>`out Vector2 control1`<br>`out Vector2 control2`<br>`out Vector2 control3`<br>`out Vector2 control4` |
| 主要作用 | [代码事实] 把输入几何、配置或采样数据组装为后续可使用的对象。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `TryBuildG2BezierControls, GD.PushWarning, SideName, FormatVector` |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildLegacyOffsetPath@L1080` |
| 失败处理 | [代码事实] 会输出 Godot 错误/警告。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2262-2273 | `private void BuildG2BezierControls( / Vector2 a, / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2274-2285 | `b, / tangentA, / …` | [代码事实] 发布可追踪的错误/警告。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2286-2292 | `"[BezierPlannerWarning] no regular G2 quintic transition candidate was found; " + / "using the deterministic G2 fallback. " + / …` | [代码事实] 引入本块所需命名空间；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private bool TryBuildG2BezierControls( Vector2 a, Vector2 b, Vector2 tangentA, Vector2 tangentB, int handleGridDivisions, int maximumInflectionCount, out Vector2 control1, out Vector2 control2, out Vector2 control3, out Vector2 control4, out G2TransitionMetrics metrics)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryBuildG2BezierControls` |
| 行号 | `ProceduralTransferController.cs:L2294-L2395` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `Vector2 a`<br>`Vector2 b`<br>`Vector2 tangentA`<br>`Vector2 tangentB`<br>`int handleGridDivisions`<br>`int maximumInflectionCount`<br>`out Vector2 control1`<br>`out Vector2 control2`<br>`out Vector2 control3`<br>`out Vector2 control4`<br>`out G2TransitionMetrics metrics` |
| 主要作用 | [代码事实] 在验证输入和约束后尝试构建规划对象，失败时返回原因。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `tangentA, tangentB, control1, control2, control4, control3, metrics, handleGridDivisions, bestScore, bestMetrics, startIndex, endIndex` |
| 调用的方法 | [代码事实] `chordVector.Length, SafeNormalize, Mathf.Clamp, CurrentBezierHandleRatio, Mathf.Max, Mathf.Lerp, TryScoreG2Transition, Mathf.Abs` |
| 被谁调用 | [代码事实] `ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.BuildG2BezierControls@L2262` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2294-2305 | `private bool TryBuildG2BezierControls( / Vector2 a, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2306-2317 | `Vector2 chordVector = b - a; / float chord = chordVector.Length(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2318-2329 | `control3 = b - tangentB * (preferredHandle * 2f); / metrics = default; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2330-2333 | `float minHandle = Mathf.Max(6f, chord * 0.08f); / float maxHandle = chord * 0.75f; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2335-2346 | `handleGridDivisions = Mathf.Clamp(handleGridDivisions, 4, 24); / for (int startIndex = 0; startIndex <= handleGridDivisions; startIndex++) / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2347-2351 | `endIndex / (float)handleGridDivisions); / Vector2 candidate1 = a + tangentA * startHandle; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2353-2364 | `if (!TryScoreG2Transition( / a, / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2365-2374 | `continue; / float handlePenalty = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2376-2387 | `bestScore = score; / bestMetrics = new G2TransitionMetrics( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2388-2391 | `if (bestScore == float.PositiveInfinity) / return false;` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2393-2395 | `metrics = bestMetrics; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static bool TryScoreG2Transition( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, Vector2 chordDirection, float chord, int maximumInflectionCount, out G2TransitionMetrics metrics)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryScoreG2Transition` |
| 行号 | `ProceduralTransferController.cs:L2397-L2474` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `Vector2 p0`<br>`Vector2 p1`<br>`Vector2 p2`<br>`Vector2 p3`<br>`Vector2 p4`<br>`Vector2 p5`<br>`Vector2 chordDirection`<br>`float chord`<br>`int maximumInflectionCount`<br>`out G2TransitionMetrics metrics` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `points[0], metrics, maximumCurvature, curvatureVariation, previousCurvature, previousSign, points[i], length, i, inflectionCount` |
| 调用的方法 | [代码事实] `QuinticBezierDerivative, derivative.Length, derivative.Dot, QuinticBezierSecondDerivative, Cross, Mathf.Max, Mathf.Abs, Math.Sign, QuinticBezier, points[i - 1].DistanceTo, PolylineSelfIntersects` |
| 被谁调用 | [代码事实] `ProceduralTransferController.TryBuildG2BezierControls@L2294` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2397-2408 | `private static bool TryScoreG2Transition( / Vector2 p0, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2409-2418 | `const int steps = 64; / const float speedEpsilon = 0.01f; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2420-2429 | `for (int i = 1; i <= steps; i++) / float t = i / (float)steps; / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2431-2436 | `Vector2 secondDerivative = QuinticBezierSecondDerivative(p0, p1, p2, p3, p4, p5, t); / float curvature = Cross(derivative, secondDerivative) / (speed…` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2438-2444 | `if (Mathf.Abs(curvature) > 0.00001f) / int sign = Math.Sign(curvature); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2446-2450 | `if (inflectionCount > maximumInflectionCount) / metrics = default; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2452-2454 | `points[i] = QuinticBezier(p0, p1, p2, p3, p4, p5, t); / length += points[i - 1].DistanceTo(points[i]);` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2456-2460 | `if (PolylineSelfIntersects(points)) / metrics = default; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2462-2473 | `float score = / maximumCurvature * chord * 4f + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 2474-2474 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static bool PolylineSelfIntersects(Vector2[] points)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PolylineSelfIntersects` |
| 行号 | `ProceduralTransferController.cs:L2476-L2488` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `Vector2[] points` |
| 主要作用 | [代码事实] 实现 `PolylineSelfIntersects` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `i, j` |
| 调用的方法 | [代码事实] `SegmentsIntersectStrict` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ProceduralTransferController.TryScoreG2Transition@L2397` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2476-2485 | `private static bool PolylineSelfIntersects(Vector2[] points) / for (int i = 0; i < points.Length - 1; i++) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2487-2488 | `return false;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static bool SegmentsIntersectStrict(Vector2 a, Vector2 b, Vector2 c, Vector2 d)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SegmentsIntersectStrict` |
| 行号 | `ProceduralTransferController.cs:L2490-L2498` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `Vector2 a`<br>`Vector2 b`<br>`Vector2 c`<br>`Vector2 d` |
| 主要作用 | [代码事实] 实现 `SegmentsIntersectStrict` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Cross` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation.PolylineSelfIntersects@L622, ProceduralTransferController.PolylineSelfIntersects@L2476` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2490-2498 | `private static bool SegmentsIntersectStrict(Vector2 a, Vector2 b, Vector2 c, Vector2 d) / float abC = Cross(b - a, c - a); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private void RebuildPathLengthCache()`

| 项目 | 内容 |
|---|---|
| 方法名 | `RebuildPathLengthCache` |
| 行号 | `ProceduralTransferController.cs:L2500-L2528` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `RebuildPathLengthCache` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_totalPathLength, cumulativeLengths[i], previous, i` |
| 调用的方法 | [代码事实] `_segmentLengths.Clear, _segmentArcLengthTables.Clear, SegmentPosition, previous.DistanceTo, Mathf.Max, _segmentArcLengthTables.Add, _segmentLengths.Add` |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildPath@L960, ProceduralTransferController.SamplePath@L2623` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2500-2504 | `private void RebuildPathLengthCache() / _segmentLengths.Clear(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2506-2512 | `foreach (PathSegment segment in _segments) / int steps = segment.CurveKind == SegmentCurveKind.QuinticBezier / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2514-2519 | `for (int i = 1; i <= steps; i++) / Vector2 current = SegmentPosition(segment, i / (float)steps); / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2521-2525 | `float length = Mathf.Max(cumulativeLengths[^1], 0.001f); / _segmentArcLengthTables.Add(cumulativeLengths); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2527-2528 | `_totalPathLength = Mathf.Max(_totalPathLength, 0.001f);` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private float SegmentParameterAtDistance(int segmentIndex, float distance)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SegmentParameterAtDistance` |
| 行号 | `ProceduralTransferController.cs:L2530-L2552` |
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
| 2530-2534 | `private float SegmentParameterAtDistance(int segmentIndex, float distance) / float[] table = _segmentArcLengthTables[segmentIndex]; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2536-2545 | `int low = 0; / int high = table.Length - 1; / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2547-2552 | `float intervalLength = table[high] - table[low]; / float fraction = intervalLength <= 0.000001f / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private void UpdateBendPreference()`

| 项目 | 内容 |
|---|---|
| 方法名 | `UpdateBendPreference` |
| 行号 | `ProceduralTransferController.cs:L2554-L2568` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 根据当前运行数据刷新缓存、晶圆或 UI 状态。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `_preferredBendSign` |
| 调用的方法 | [代码事实] `Cross, SafeNormalize, Mathf.Abs` |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.BuildPlannerFailureHoldPath@L1185` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2554-2563 | `private void UpdateBendPreference() / float sideOfApproach = Cross(_motionDir, SafeNormalize(_targetOffset, _motionDir)); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2565-2568 | `if (Mathf.Abs(_j3) > 0.001f) / _preferredBendSign = _j3 >= 0f ? 1 : -1;` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void SelectBendPreferenceForHome(Vector2 home, Vector2 toolDir)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SelectBendPreferenceForHome` |
| 行号 | `ProceduralTransferController.cs:L2570-L2600` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `Vector2 home`<br>`Vector2 toolDir` |
| 主要作用 | [代码事实] 实现 `SelectBendPreferenceForHome` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `toWrist, dist, _preferredBendSign` |
| 调用的方法 | [代码事实] `Mathf.Abs, toolDir.Angle, Rotate, ToolLocalOffset, toWrist.Length, toWrist.Normalized, SafeNormalize, Mathf.Acos, Mathf.Clamp, HomeBendScore` |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.BuildPlannerFailureHoldPath@L1185` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2570-2581 | `private void SelectBendPreferenceForHome(Vector2 home, Vector2 toolDir) / int fallbackSign = _preferredBendSign; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2582-2591 | `if (dist > maxReach) / toWrist = toWrist.Normalized() * maxReach; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2593-2595 | `float cosBend = (dist * dist - Link1Length * Link1Length - Link2Length * Link2Length) / / (2f * Link1Length * Link2Length); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2597-2600 | `float positiveScore = HomeBendScore(1, bendAbs, toWrist, toolAngle, currentFoldSign, fallbackSign); / float negativeScore = HomeBendScore(-1, bendAbs…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private float HomeBendScore(int sign, float bendAbs, Vector2 toWrist, float toolAngle, int currentFoldSign, int fallbackSign)`

| 项目 | 内容 |
|---|---|
| 方法名 | `HomeBendScore` |
| 行号 | `ProceduralTransferController.cs:L2602-L2617` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `int sign`<br>`float bendAbs`<br>`Vector2 toWrist`<br>`float toolAngle`<br>`int currentFoldSign`<br>`int fallbackSign` |
| 主要作用 | [代码事实] 实现 `HomeBendScore` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `score` |
| 调用的方法 | [代码事实] `ComputeIkCandidate, Mathf.Abs, AngleDelta` |
| 被谁调用 | [代码事实] `ProceduralTransferController.SelectBendPreferenceForHome@L2570` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2602-2604 | `private float HomeBendScore(int sign, float bendAbs, Vector2 toWrist, float toolAngle, int currentFoldSign, int fallbackSign) / ComputeIkCandidate(be…` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2606-2609 | `float score = / Mathf.Abs(AngleDelta(_j2, theta1)) + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2611-2614 | `if (currentFoldSign != 0 && sign != currentFoldSign) / score += 1000f; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2616-2617 | `return score;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private PoseSample SamplePath(float normalizedT)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SamplePath` |
| 行号 | `ProceduralTransferController.cs:L2623-L2651` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `PoseSample` |
| 参数 | `float normalizedT` |
| 主要作用 | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `PoseSample` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `distance, i` |
| 调用的方法 | [代码事实] `RebuildPathLengthCache, Mathf.Clamp, PathDistanceAtElapsed, Mathf.Max, SegmentParameterAtDistance, SampleSegment` |
| 被谁调用 | [代码事实] `ProceduralTransferController._Process@L464, ProceduralTransferController.ApplyHomePose@L2702, ProceduralTransferController.RefreshUi@L2882` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2623-2626 | `private PoseSample SamplePath(float normalizedT) / if (_segments.Count == 0) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2628-2632 | `if (_segmentLengths.Count != _segments.Count \|\| / _segmentArcLengthTables.Count != _segments.Count) / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2634-2645 | `float elapsed = Mathf.Clamp(normalizedT, 0f, 1f) * _totalDuration; / float distance = PathDistanceAtElapsed(elapsed); / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2646-2651 | `distance -= segmentLength; / PathSegment last = _segments[^1]; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private PoseSample SampleSegment(PathSegment segment, float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SampleSegment` |
| 行号 | `ProceduralTransferController.cs:L2653-L2695` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `PoseSample` |
| 参数 | `PathSegment segment`<br>`float t` |
| 主要作用 | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `PoseSample` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `angle` |
| 调用的方法 | [代码事实] `SegmentPosition, QuinticBezierDerivative, derivative.LengthSquared, derivative.Angle, Mathf.LerpAngle, QuinticSmoothStep, Mathf.Lerp` |
| 被谁调用 | [代码事实] `ProceduralTransferController.SamplePath@L2623` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2653-2664 | `private PoseSample SampleSegment(PathSegment segment, float t) / Vector2 position = SegmentPosition(segment, t); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2665-2676 | `segment.Control2, / segment.Control3, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2677-2680 | `? QuinticSmoothStep(t) / : t; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2682-2693 | `if (segment.HasJointPose) / return new PoseSample( / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2694-2695 | `return new PoseSample(position, angle, segment.Kind);` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private float PathDistanceAtElapsed(float elapsed)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PathDistanceAtElapsed` |
| 行号 | `ProceduralTransferController.cs:L2697-L2700` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `float elapsed` |
| 主要作用 | [代码事实] 实现 `PathDistanceAtElapsed` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `_motionProfile.DistanceAtElapsed` |
| 被谁调用 | [代码事实] `ProceduralTransferController.SamplePath@L2623` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2697-2700 | `private float PathDistanceAtElapsed(float elapsed) / return _motionProfile.DistanceAtElapsed(elapsed);` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private void ApplyHomePose()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyHomePose` |
| 行号 | `ProceduralTransferController.cs:L2702-L2709` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `ApplyPose, SamplePath` |
| 被谁调用 | [代码事实] `ProceduralTransferController._Ready@L441, ProceduralTransferController._Process@L464, ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.StartCycle@L813, ProceduralTransferController.ResetToHome@L830, ProceduralTransferController.MoveToCenterLine@L846, ProceduralTransferController.ApplyPreset@L871, ProceduralTransferController.SetStationFromOffset@L889` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2702-2705 | `private void ApplyHomePose() / if (_segments.Count == 0) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2707-2709 | `ApplyPose(SamplePath(0f), true);` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void ApplyPose(PoseSample pose, bool resetIkBranch = false)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ApplyPose` |
| 行号 | `ProceduralTransferController.cs:L2711-L2733` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `PoseSample pose`<br>`bool resetIkBranch = false` |
| 主要作用 | [代码事实] 把已计算的姿态、状态或样式写入目标对象/场景节点。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `_j2, _j3, _j4, Joint2.Rotation, Joint3.Rotation, Joint4.Rotation` |
| 调用的方法 | [代码事实] `RefreshUi, AngleToVector, SolveIk` |
| 被谁调用 | [代码事实] `ProceduralTransferController._Process@L464, ProceduralTransferController.ApplyHomePose@L2702` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把 TCP/腕点目标转换为 Joint2、Joint3、Joint4；分支与角度连续性决定机械臂折叠方向是否稳定。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2711-2722 | `private void ApplyPose(PoseSample pose, bool resetIkBranch = false) / if (pose.HasJointPose) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2723-2727 | `Vector2 dir = AngleToVector(pose.Angle); / SolveIk(pose.Position, dir, resetIkBranch, out _j2, out _j3, out _j4);` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2729-2733 | `Joint2.Rotation = _j2; / Joint3.Rotation = _j3; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void SolveIk(Vector2 targetGlobal, Vector2 toolDir, bool resetIkBranch, out float theta1, out float theta2, out float theta3)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SolveIk` |
| 行号 | `ProceduralTransferController.cs:L2739-L2779` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `Vector2 targetGlobal`<br>`Vector2 toolDir`<br>`bool resetIkBranch`<br>`out float theta1`<br>`out float theta2`<br>`out float theta3` |
| 主要作用 | [代码事实] 实现 `SolveIk` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `toWrist, dist, cosBend` |
| 调用的方法 | [代码事实] `toolDir.Angle, Rotate, ToolLocalOffset, toWrist.Length, Mathf.Abs, toWrist.Normalized, SafeNormalize, Mathf.Clamp, Mathf.Acos, ComputeIkCandidate, SolveContinuousIk` |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.BuildPlannerFailureHoldPath@L1185, ProceduralTransferController.ApplyPose@L2711` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把 TCP/腕点目标转换为 Joint2、Joint3、Joint4；分支与角度连续性决定机械臂折叠方向是否稳定。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2739-2750 | `private void SolveIk(Vector2 targetGlobal, Vector2 toolDir, bool resetIkBranch, out float theta1, out float theta2, out float theta3) / Vector2 baseP…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 2751-2762 | `if (dist > maxReach) / toWrist = toWrist.Normalized() * maxReach; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2763-2767 | `float cosBend = (dist * dist - Link1Length * Link1Length - Link2Length * Link2Length) / / (2f * Link1Length * Link2Length); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2769-2774 | `if (resetIkBranch) / ComputeIkCandidate(bendAbs * _preferredBendSign, toWrist, toolAngle, out theta1, out theta2, out theta3); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2776-2779 | `SolveContinuousIk(bendAbs, toWrist, toolAngle, out theta1, out theta2, out theta3);` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void SolveContinuousIk(float bendAbs, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SolveContinuousIk` |
| 行号 | `ProceduralTransferController.cs:L2781-L2809` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `float bendAbs`<br>`Vector2 toWrist`<br>`float toolAngle`<br>`out float theta1`<br>`out float theta2`<br>`out float theta3` |
| 主要作用 | [代码事实] 实现 `SolveContinuousIk` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `sign, theta1, theta2, theta3, turn` |
| 调用的方法 | [代码事实] `EvaluateContinuousIkCandidate` |
| 被谁调用 | [代码事实] `ProceduralTransferController.SolveIk@L2739` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2781-2787 | `private void SolveContinuousIk(float bendAbs, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3) / float bestSco…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2789-2800 | `for (int sign = -1; sign <= 1; sign += 2) / for (int turn = -2; turn <= 2; turn++) / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2801-2804 | `ref bestTheta3 / );` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2806-2809 | `theta1 = bestTheta1; / theta2 = bestTheta2; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void EvaluateContinuousIkCandidate( float bend, Vector2 toWrist, float toolAngle, ref float bestScore, ref float bestTheta1, ref float bestTheta2, ref float bestTheta3)`

| 项目 | 内容 |
|---|---|
| 方法名 | `EvaluateContinuousIkCandidate` |
| 行号 | `ProceduralTransferController.cs:L2811-L2845` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `float bend`<br>`Vector2 toWrist`<br>`float toolAngle`<br>`ref float bestScore`<br>`ref float bestTheta1`<br>`ref float bestTheta2`<br>`ref float bestTheta3` |
| 主要作用 | [代码事实] 实现 `EvaluateContinuousIkCandidate` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `theta1, theta2, theta3, score, bestScore, bestTheta1, bestTheta2, bestTheta3` |
| 调用的方法 | [代码事实] `ComputeIkCandidateRaw, UnwrapNear, Mathf.Abs, PhysicalBendSign` |
| 被谁调用 | [代码事实] `ProceduralTransferController.SolveContinuousIk@L2781` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2811-2820 | `private void EvaluateContinuousIkCandidate( / float bend, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2822-2826 | `theta1 = UnwrapNear(_j2, theta1); / theta2 = UnwrapNear(_j3, theta2); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 2828-2832 | `float score = / Mathf.Abs(theta1 - _j2) + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 2834-2836 | `if (PhysicalBendSign(bend) != _preferredBendSign) / score += 0.01f;` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2838-2845 | `if (score < bestScore) / bestScore = score; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void ComputeIkCandidateRaw(float bend, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ComputeIkCandidateRaw` |
| 行号 | `ProceduralTransferController.cs:L2847-L2854` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `float bend`<br>`Vector2 toWrist`<br>`float toolAngle`<br>`out float theta1`<br>`out float theta2`<br>`out float theta3` |
| 主要作用 | [代码事实] 实现 `ComputeIkCandidateRaw` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `theta1, theta2, theta3` |
| 调用的方法 | [代码事实] `toWrist.Angle, Mathf.Atan2, Mathf.Sin, Mathf.Cos` |
| 被谁调用 | [代码事实] `ProceduralTransferController.TrySolveContinuousIkWithoutMutation@L1981, ProceduralTransferController.EvaluateContinuousIkCandidate@L2811` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2847-2854 | `private void ComputeIkCandidateRaw(float bend, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3) / float alpha …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void ComputeIkCandidate(float bend, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ComputeIkCandidate` |
| 行号 | `ProceduralTransferController.cs:L2856-L2866` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `float bend`<br>`Vector2 toWrist`<br>`float toolAngle`<br>`out float theta1`<br>`out float theta2`<br>`out float theta3` |
| 主要作用 | [代码事实] 实现 `ComputeIkCandidate` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `theta1, theta2, theta3` |
| 调用的方法 | [代码事实] `toWrist.Angle, Mathf.Atan2, Mathf.Sin, Mathf.Cos, WrapAngle` |
| 被谁调用 | [代码事实] `ProceduralTransferController.ComputeWrappedIkPose@L1928, ProceduralTransferController.HomeBendScore@L2602, ProceduralTransferController.SolveIk@L2739` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2856-2866 | `private void ComputeIkCandidate(float bend, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3) / float alpha = t…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |

### `private void RefreshWafer()`

| 项目 | 内容 |
|---|---|
| 方法名 | `RefreshWafer` |
| 行号 | `ProceduralTransferController.cs:L2872-L2880` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `RefreshWafer` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Wafer.GlobalPosition, Wafer.Rotation` |
| 调用的方法 | [代码事实] `PickupGlobalPosition` |
| 被谁调用 | [代码事实] `TransferMaskDemoController._Process@L323, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.EnterPhase@L2645, ProceduralTransferController._Ready@L441, ProceduralTransferController._Process@L464, ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.StartCycle@L813, ProceduralTransferController.ResetToHome@L830, ProceduralTransferController.MoveToCenterLine@L846, ProceduralTransferController.ApplyPreset@L871, ProceduralTransferController.SetStationFromOffset@L889` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2872-2875 | `private void RefreshWafer() / if (Wafer == null) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2877-2880 | `Wafer.GlobalPosition = _carryingWafer ? PickupGlobalPosition() : _targetGlobal; / Wafer.Rotation = _carryingWafer && EndEffector != null ? EndEffecto…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private void RefreshUi(SegmentKind? currentKind = null)`

| 项目 | 内容 |
|---|---|
| 方法名 | `RefreshUi` |
| 行号 | `ProceduralTransferController.cs:L2882-L2918` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `SegmentKind? currentKind = null` |
| 主要作用 | [代码事实] 实现 `RefreshUi` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `StationSideLabel.Text, AxisDistanceLabel.Text, LateralOffsetLabel.Text, InlineStrokeLabel.Text, RetractRadiusLabel.Text, MotionSpeedLabel.Text, ModeLabel.Text, PhaseLabel.Text, RunButton.Text` |
| 调用的方法 | [代码事实] `SideName, CurrentEndEffectorSpeed, SegmentName, SamplePath, Mathf.Clamp` |
| 被谁调用 | [代码事实] `ProceduralTransferController._Ready@L441, ProceduralTransferController._Process@L464, ProceduralTransferController.OnStationControlsChanged@L785, ProceduralTransferController.StartCycle@L813, ProceduralTransferController.ResetToHome@L830, ProceduralTransferController.MoveToCenterLine@L846, ProceduralTransferController.ApplyPreset@L871, ProceduralTransferController.SetStationFromOffset@L889, ProceduralTransferController.ApplyPose@L2711` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2882-2893 | `private void RefreshUi(SegmentKind? currentKind = null) / if (StationSideLabel != null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2894-2900 | `if (MotionSpeedLabel != null) / MotionSpeedLabel.Text = $"End-effector speed: {CurrentEndEffectorSpeed():F0} px/s"; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2902-2913 | `if (PhaseLabel != null) / string carry = _carryingWafer ? "wafer on hand" : "wafer at station"; / …` | [代码事实] 检查条件并选择失败或分支路径；按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2914-2918 | `if (RunButton != null) / RunButton.Text = _carryingWafer ? "Run place" : "Run pick";` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void UpdateStationVisual()`

| 项目 | 内容 |
|---|---|
| 方法名 | `UpdateStationVisual` |
| 行号 | `ProceduralTransferController.cs:L2920-L2941` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 根据当前运行数据刷新缓存、晶圆或 UI 状态。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `halfDepth, StationVisual.GlobalPosition, StationVisual.GlobalRotation, StationVisual.Modulate` |
| 调用的方法 | [代码事实] `StationVisual.Texture.GetSize, Mathf.Abs, Mathf.PosMod, Mathf.Max, _motionDir.Angle, Mathf.DegToRad` |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildPath@L960` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2920-2923 | `private void UpdateStationVisual() / if (StationVisual == null) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2925-2934 | `float halfDepth = 70f; / if (StationVisual.Texture != null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 2936-2941 | `StationVisual.GlobalPosition = _targetGlobal + _motionDir * Mathf.Max(0f, halfDepth - StationMouthInset); / StationVisual.GlobalRotation = _motionDir…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private float CurrentEndEffectorSpeed()`

| 项目 | 内容 |
|---|---|
| 方法名 | `CurrentEndEffectorSpeed` |
| 行号 | `ProceduralTransferController.cs:L2947-L2950` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `CurrentEndEffectorSpeed` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Clamp` |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildPath@L960, ProceduralTransferController.RefreshUi@L2882` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2947-2950 | `private float CurrentEndEffectorSpeed() / return Mathf.Clamp(EndEffectorSpeedPxPerSecond, 100f, 1200f);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private float CurrentMotionRampDuration()`

| 项目 | 内容 |
|---|---|
| 方法名 | `CurrentMotionRampDuration` |
| 行号 | `ProceduralTransferController.cs:L2952-L2955` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `CurrentMotionRampDuration` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Clamp` |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildPath@L960` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2952-2955 | `private float CurrentMotionRampDuration() / return Mathf.Clamp(MotionRampDuration, 0.02f, 0.25f);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private float CurrentTransitionTrimDistance()`

| 项目 | 内容 |
|---|---|
| 方法名 | `CurrentTransitionTrimDistance` |
| 行号 | `ProceduralTransferController.cs:L2957-L2960` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `CurrentTransitionTrimDistance` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Clamp` |
| 被谁调用 | [代码事实] `ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.SearchInlinePlannerCandidates@L1333, ProceduralTransferController.TryIntersectPlanningLines@L1635` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2957-2960 | `private float CurrentTransitionTrimDistance() / return Mathf.Clamp(TransitionTrimDistance, 24f, 140f);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private float MinInlineStraightDistance()`

| 项目 | 内容 |
|---|---|
| 方法名 | `MinInlineStraightDistance` |
| 行号 | `ProceduralTransferController.cs:L2962-L2967` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `MinInlineStraightDistance` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Max, Mathf.Clamp` |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.SearchInlinePlannerCandidates@L1333, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.ValidateTransitionMonotonicity@L1690, ProceduralTransferController.ScoreInlineJunctionCandidate@L1733` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2962-2967 | `private float MinInlineStraightDistance() / float stationMouthClearance = StationMouthInset + 48f; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private float CurrentBezierHandleRatio()`

| 项目 | 内容 |
|---|---|
| 方法名 | `CurrentBezierHandleRatio` |
| 行号 | `ProceduralTransferController.cs:L2969-L2972` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `CurrentBezierHandleRatio` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Clamp` |
| 被谁调用 | [代码事实] `ProceduralTransferController.TryBuildG2BezierControls@L2294` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2969-2972 | `private float CurrentBezierHandleRatio() / return Mathf.Clamp(BezierHandleRatio, 0.15f, 0.75f);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private float MaxEndReach()`

| 项目 | 内容 |
|---|---|
| 方法名 | `MaxEndReach` |
| 行号 | `ProceduralTransferController.cs:L2974-L2978` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `MaxEndReach` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `ToolLocalOffset().Length, ToolLocalOffset` |
| 被谁调用 | [代码事实] `ProceduralTransferController._Draw@L556, ProceduralTransferController.DrawInlinePlannerDebug@L606, ProceduralTransferController.ClampStationParameters@L914, ProceduralTransferController.TryIntersectPlanningLines@L1635` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2974-2978 | `private float MaxEndReach() / return Link1Length + Link2Length + ToolLocalOffset().Length();` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private float MaxRetractRadius()`

| 项目 | 内容 |
|---|---|
| 方法名 | `MaxRetractRadius` |
| 行号 | `ProceduralTransferController.cs:L2980-L2984` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `MaxRetractRadius` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Max, Mathf.Min, ToolLocalOffset().Length, ToolLocalOffset` |
| 被谁调用 | [代码事实] `ProceduralTransferController.ConfigureSliders@L712, ProceduralTransferController.ClampStationParameters@L914, ProceduralTransferController.SyncStationSliders@L936` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2980-2984 | `private float MaxRetractRadius() / return Mathf.Max(150f, Mathf.Min(220f, ToolLocalOffset().Length() - 34f));` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private float SmoothRadialTargetRadius(float reachableRadius, float requestedRadius)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SmoothRadialTargetRadius` |
| 行号 | `ProceduralTransferController.cs:L2986-L3001` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `float reachableRadius`<br>`float requestedRadius` |
| 主要作用 | [代码事实] 实现 `SmoothRadialTargetRadius` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `ToolLocalOffset().Length, ToolLocalOffset, Mathf.Max, Mathf.Clamp` |
| 被谁调用 | [代码事实] `TransferStationMotionPlanner.TryBuild@L303, ProceduralTransferController.BuildLegacyOffsetPath@L1080` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 2986-2992 | `private float SmoothRadialTargetRadius(float reachableRadius, float requestedRadius) / float minRadius = HomeRadius + 35f; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 2994-2998 | `if (reachableRadius >= afterSingularity) / return Mathf.Clamp(Mathf.Max(radius, afterSingularity), minRadius, reachableRadius); / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 3000-3001 | `return radius;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private Vector2 ToolLocalOffset()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ToolLocalOffset` |
| 行号 | `ProceduralTransferController.cs:L3003-L3010` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `Vector2` |
| 参数 | 无 |
| 主要作用 | [代码事实] 在坐标、角度或表示形式之间转换。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `EndEffector.Position.LengthSquared` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferMaskDemoController.ValidateArm2ActionZeroPose@L3048, TransferMaskDemoController.TrySolvePose@L3665, TransferMaskDemoController.ComputeEndEffectorPosition@L3750, ProceduralTransferController.TryEvaluateUnclampedReachability@L1934, ProceduralTransferController.SelectBendPreferenceForHome@L2570, ProceduralTransferController.SolveIk@L2739, ProceduralTransferController.MaxEndReach@L2974, ProceduralTransferController.MaxRetractRadius@L2980, ProceduralTransferController.SmoothRadialTargetRadius@L2986, ProceduralTransferController.ComputeEndEffectorPosition@L3021` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3003-3007 | `private Vector2 ToolLocalOffset() / if (EndEffector != null && EndEffector.Position.LengthSquared() > 0.001f) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3009-3010 | `return Vector2.Right * ToolLength;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private Vector2 PickupGlobalPosition()`

| 项目 | 内容 |
|---|---|
| 方法名 | `PickupGlobalPosition` |
| 行号 | `ProceduralTransferController.cs:L3012-L3019` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `Vector2` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `PickupGlobalPosition` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Rotate` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.StopForArm2MotionError@L3083, TransferMaskDemoController.RefreshWafer@L3802, TransferMaskDemoController.BuildWristSideSnapshot@L3899, ProceduralTransferController.RefreshWafer@L2872, ProceduralTransferHeadlessSmoke._Process@L37` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3012-3015 | `private Vector2 PickupGlobalPosition() / if (EndEffector == null) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 3017-3019 | `return EndEffector.GlobalPosition + Rotate(PickupLocalOffset, EndEffector.GlobalRotation);` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private Vector2 ComputeEndEffectorPosition(float j2, float j3, float j4, Vector2 basePos)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ComputeEndEffectorPosition` |
| 行号 | `ProceduralTransferController.cs:L3021-L3027` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `Vector2` |
| 参数 | `float j2`<br>`float j3`<br>`float j4`<br>`Vector2 basePos` |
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
| 3021-3027 | `private Vector2 ComputeEndEffectorPosition(float j2, float j3, float j4, Vector2 basePos) / float toolAngle = j2 + j3 + j4; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private float FindRadialExtensionParameter( float homeJ2, float homeJ3, float homeJ4, Vector2 radialDir, float targetRadius, Vector2 basePos)`

| 项目 | 内容 |
|---|---|
| 方法名 | `FindRadialExtensionParameter` |
| 行号 | `ProceduralTransferController.cs:L3029-L3059` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `float homeJ2`<br>`float homeJ3`<br>`float homeJ4`<br>`Vector2 radialDir`<br>`float targetRadius`<br>`Vector2 basePos` |
| 主要作用 | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `bestDiff, bestS, i` |
| 调用的方法 | [代码事实] `ComputeEndEffectorPosition, (eePos - basePos).Dot, Mathf.Abs` |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.FindOptimizedRadialExtensionParameter@L1596` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3029-3036 | `private float FindRadialExtensionParameter( / float homeJ2, float homeJ3, float homeJ4, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 3038-3046 | `for (int i = 0; i < maxIter; i++) / float s = i * step; / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3048-3052 | `if (diff < bestDiff) / bestDiff = diff; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3054-3056 | `if (radialDist >= targetRadius) / break;` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3058-3059 | `return bestS;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static Vector2 SideDirection(StationSide side)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SideDirection` |
| 行号 | `ProceduralTransferController.cs:L3065-L3076` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `StationSide side` |
| 主要作用 | [代码事实] 实现 `SideDirection` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildPath@L960` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3065-3076 | `private static Vector2 SideDirection(StationSide side) / return side switch / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static Vector2 SideTangent(StationSide side)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SideTangent` |
| 行号 | `ProceduralTransferController.cs:L3078-L3082` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `StationSide side` |
| 主要作用 | [代码事实] 实现 `SideTangent` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `ProceduralTransferController.BuildPath@L960` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3078-3082 | `private static Vector2 SideTangent(StationSide side) / return side is StationSide.Right or StationSide.Left ? Vector2.Down : Vector2.Right;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static string SideName(StationSide side)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SideName` |
| 行号 | `ProceduralTransferController.cs:L3084-L3094` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `string` |
| 参数 | `StationSide side` |
| 主要作用 | [代码事实] 实现 `SideName` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ValidationRow.ToCsv@L843, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.TryPlanOptimizedInlineJunction@L1209, ProceduralTransferController.PrintSelectedPlannerDiagnostics@L2225, ProceduralTransferController.BuildG2BezierControls@L2262, ProceduralTransferController.RefreshUi@L2882` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3084-3094 | `private static string SideName(StationSide side) / return side switch / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static Color SegmentColor(SegmentKind kind)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SegmentColor` |
| 行号 | `ProceduralTransferController.cs:L3096-L3105` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Color` |
| 参数 | `SegmentKind kind` |
| 主要作用 | [代码事实] 实现 `SegmentColor` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Color` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `ProceduralTransferController._Draw@L556` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3096-3105 | `private static Color SegmentColor(SegmentKind kind) / return kind switch / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static Color WithAlpha(Color color, float alpha)`

| 项目 | 内容 |
|---|---|
| 方法名 | `WithAlpha` |
| 行号 | `ProceduralTransferController.cs:L3107-L3110` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Color` |
| 参数 | `Color color`<br>`float alpha` |
| 主要作用 | [代码事实] 实现 `WithAlpha` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Color` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `ProceduralTransferController._Draw@L556` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3107-3110 | `private static Color WithAlpha(Color color, float alpha) / return new Color(color.R, color.G, color.B, alpha);` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static string SegmentName(SegmentKind kind)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SegmentName` |
| 行号 | `ProceduralTransferController.cs:L3112-L3121` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `string` |
| 参数 | `SegmentKind kind` |
| 主要作用 | [代码事实] 实现 `SegmentName` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `ProceduralTransferController.RefreshUi@L2882` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3112-3121 | `private static string SegmentName(SegmentKind kind) / return kind switch / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private Vector2 SegmentPosition(PathSegment segment, float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SegmentPosition` |
| 行号 | `ProceduralTransferController.cs:L3123-L3145` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `Vector2` |
| 参数 | `PathSegment segment`<br>`float t` |
| 主要作用 | [代码事实] 实现 `SegmentPosition` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `t` |
| 调用的方法 | [代码事实] `Mathf.Clamp, ComputeEndEffectorPosition, Mathf.Lerp, QuinticBezier, segment.A.Lerp` |
| 被谁调用 | [代码事实] `ProceduralTransferController._Draw@L556, ProceduralTransferController.RebuildPathLengthCache@L2500, ProceduralTransferController.SampleSegment@L2653` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3123-3134 | `private Vector2 SegmentPosition(PathSegment segment, float t) / t = Mathf.Clamp(t, 0f, 1f); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 3135-3145 | `return segment.CurveKind == SegmentCurveKind.QuinticBezier / ? QuinticBezier( / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static Vector2 QuinticBezier( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `QuinticBezier` |
| 行号 | `ProceduralTransferController.cs:L3147-L3166` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `Vector2 p0`<br>`Vector2 p1`<br>`Vector2 p2`<br>`Vector2 p3`<br>`Vector2 p4`<br>`Vector2 p5`<br>`float t` |
| 主要作用 | [代码事实] 实现 `QuinticBezier` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `t` |
| 调用的方法 | [代码事实] `Mathf.Clamp` |
| 被谁调用 | [代码事实] `ProceduralTransferController.DrawPlannerBezier@L679, ProceduralTransferController.ValidateTransitionMonotonicity@L1690, ProceduralTransferController.ValidateInlineJunctionKinematics@L2044, ProceduralTransferController.TryScoreG2Transition@L2397, ProceduralTransferController.SegmentPosition@L3123` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3147-3158 | `private static Vector2 QuinticBezier( / Vector2 p0, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 3159-3166 | `float t2 = t * t; / return p0 * (u2 * u2 * u) + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static Vector2 QuinticBezierDerivative( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `QuinticBezierDerivative` |
| 行号 | `ProceduralTransferController.cs:L3168-L3187` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `Vector2 p0`<br>`Vector2 p1`<br>`Vector2 p2`<br>`Vector2 p3`<br>`Vector2 p4`<br>`Vector2 p5`<br>`float t` |
| 主要作用 | [代码事实] 实现 `QuinticBezierDerivative` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `t` |
| 调用的方法 | [代码事实] `Mathf.Clamp` |
| 被谁调用 | [代码事实] `ProceduralTransferController.ValidateTransitionMonotonicity@L1690, ProceduralTransferController.ValidateInlineJunctionKinematics@L2044, ProceduralTransferController.TryScoreG2Transition@L2397, ProceduralTransferController.SampleSegment@L2653` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3168-3179 | `private static Vector2 QuinticBezierDerivative( / Vector2 p0, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 3180-3187 | `float t2 = t * t; / return 5f * ( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static Vector2 QuinticBezierSecondDerivative( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `QuinticBezierSecondDerivative` |
| 行号 | `ProceduralTransferController.cs:L3189-L3205` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `Vector2 p0`<br>`Vector2 p1`<br>`Vector2 p2`<br>`Vector2 p3`<br>`Vector2 p4`<br>`Vector2 p5`<br>`float t` |
| 主要作用 | [代码事实] 实现 `QuinticBezierSecondDerivative` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `t` |
| 调用的方法 | [代码事实] `Mathf.Clamp` |
| 被谁调用 | [代码事实] `ProceduralTransferController.TryScoreG2Transition@L2397` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3189-3200 | `private static Vector2 QuinticBezierSecondDerivative( / Vector2 p0, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 3201-3205 | `(p2 - p1 * 2f + p0) * (u * u * u) + / (p3 - p2 * 2f + p1) * (3f * u * u * t) + / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static Vector2 AngleToVector(float angle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `AngleToVector` |
| 行号 | `ProceduralTransferController.cs:L3207-L3210` |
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
| 3207-3210 | `private static Vector2 AngleToVector(float angle) / return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static float ToDegrees(float radians)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ToDegrees` |
| 行号 | `ProceduralTransferController.cs:L3212-L3215` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `float radians` |
| 主要作用 | [代码事实] 在坐标、角度或表示形式之间转换。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `ProceduralTransferController.ValidateInlineJunctionKinematics@L2044, ProceduralTransferController.PrintSelectedPlannerDiagnostics@L2225` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3212-3215 | `private static float ToDegrees(float radians) / return radians * 180f / Mathf.Pi;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static string FormatVector(Vector2 v)`

| 项目 | 内容 |
|---|---|
| 方法名 | `FormatVector` |
| 行号 | `ProceduralTransferController.cs:L3217-L3220` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `string` |
| 参数 | `Vector2 v` |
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
| 3217-3220 | `private static string FormatVector(Vector2 v) / return $"({v.X:F1}, {v.Y:F1})";` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static Vector2 Rotate(Vector2 v, float angle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Rotate` |
| 行号 | `ProceduralTransferController.cs:L3222-L3228` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `Vector2 v`<br>`float angle` |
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
| 3222-3228 | `private static Vector2 Rotate(Vector2 v, float angle) / float cos = Mathf.Cos(angle); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static float Cross(Vector2 a, Vector2 b)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Cross` |
| 行号 | `ProceduralTransferController.cs:L3230-L3233` |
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
| 3230-3233 | `private static float Cross(Vector2 a, Vector2 b) / return a.X * b.Y - a.Y * b.X;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static int PhysicalBendSign(float bend)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PhysicalBendSign` |
| 行号 | `ProceduralTransferController.cs:L3235-L3243` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `int` |
| 参数 | `float bend` |
| 主要作用 | [代码事实] 实现 `PhysicalBendSign` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `int` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Sin, Mathf.Abs` |
| 被谁调用 | [代码事实] `TransferActionZeroConstraint.TryValidate@L33, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ApplyArm2PolarPose@L2818, TransferMaskDemoController.TryBuildArm1CanonicalActionZeroPose@L3484, TransferMaskDemoController.PrintArm1ActionZeroPlan@L4004, TransferStationMotionPlanner.TryBuild@L303, ProceduralTransferController.TrySolveContinuousIkWithoutMutation@L1981, ProceduralTransferController.ValidateInlineJunctionKinematics@L2044, ProceduralTransferController.EvaluateContinuousIkCandidate@L2811, PlanarArmKinematics.Solve@L203` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3235-3240 | `private static int PhysicalBendSign(float bend) / float sine = Mathf.Sin(bend); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 3242-3243 | `return bend >= 0f ? 1 : -1;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static Vector2 SafeNormalize(Vector2 v, Vector2 fallback)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SafeNormalize` |
| 行号 | `ProceduralTransferController.cs:L3245-L3248` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `Vector2 v`<br>`Vector2 fallback` |
| 主要作用 | [代码事实] 实现 `SafeNormalize` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `v.LengthSquared, fallback.Normalized, v.Normalized` |
| 被谁调用 | [代码事实] `TransferStationMotionPlanner.TryBuild@L303, TransferStationMotionPlanner.BuildBezierControls@L652, ProceduralTransferController.DrawPlannerArrow@L699, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.TryPlanOptimizedInlineJunction@L1209, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.PreferredBendSignForStation@L1858, ProceduralTransferController.TryBuildG2BezierControls@L2294, ProceduralTransferController.UpdateBendPreference@L2554, ProceduralTransferController.SelectBendPreferenceForHome@L2570, ProceduralTransferController.SolveIk@L2739, PlanarArmKinematics.Solve@L203` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 3245-3248 | `private static Vector2 SafeNormalize(Vector2 v, Vector2 fallback) / return v.LengthSquared() < 0.000001f ? fallback.Normalized() : v.Normalized();` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static float QuinticSmoothStep(float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `QuinticSmoothStep` |
| 行号 | `ProceduralTransferController.cs:L3250-L3255` |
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
| 3250-3255 | `private static float QuinticSmoothStep(float t) / t = Mathf.Clamp(t, 0f, 1f); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private static float WrapAngle(float angle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `WrapAngle` |
| 行号 | `ProceduralTransferController.cs:L3257-L3263` |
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
| 3257-3263 | `private static float WrapAngle(float angle) / while (angle <= -Mathf.Pi) angle += Mathf.Tau; / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |

### `private static float UnwrapNear(float reference, float angle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `UnwrapNear` |
| 行号 | `ProceduralTransferController.cs:L3265-L3268` |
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
| 3265-3268 | `private static float UnwrapNear(float reference, float angle) / return reference + AngleDelta(reference, angle);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |

### `private static float AngleDelta(float from, float to)`

| 项目 | 内容 |
|---|---|
| 方法名 | `AngleDelta` |
| 行号 | `ProceduralTransferController.cs:L3270-L3273` |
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
| 3270-3273 | `private static float AngleDelta(float from, float to) / return WrapAngle(to - from);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |

## 10. 运行时调用流程

[代码事实] 场景树调用 `_Ready()`、`_Process()`、`_Input()`、`_Draw()`；这些入口再调用文件内的规划、采样、校验或显示方法。

## 11. 机械或数学含义

[数学解释] 优化路径用五次 Bézier 满足径向端和直排端的位置、切线及零曲率边界，再以累计弧长反查参数以获得近似恒定 TCP 速度。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [场景事实] `[Export]` 只让值可序列化/可在 Inspector 配置，不保证 NodePath 指向的节点存在或类型正确。
- [数学解释] IK 有解不等于运动连续；还必须约束肘部分支、角度 wrap/unwrap、奇异区和相邻样本步长。
- [数学解释] 曲线参数 `t` 等步长通常不对应等距离；弧长表用于把速度意图映射到真实路径距离。
- [场景事实] `GlobalPosition` 受父节点 Transform 影响；Marker 绑定错误会让数学正确但视觉位置错误。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
