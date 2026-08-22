# TransferMaskContracts.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs`。

## 1. 一句话作用

[代码事实] 集中定义工位、机械臂、执行阶段、路径进度和路由规则等共享契约。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs`。
- [代码事实] 物理行数：315；语法树行数：316。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：场景数据与共享契约层。

## 3. 该文件解决什么问题

[代码事实] 集中定义工位、机械臂、执行阶段、路径进度和路由规则等共享契约。
[工程推断] 它把共享含义从主控制器中分离出来，减少路由、UI 与规划代码对同一概念的重复定义。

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
| `TransferArmId` | enum | `public` | 无显式基类/接口 | 5-10 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferArmCapability` | enum | `public` | 无显式基类/接口 | 12-18 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferStationId` | enum | `public` | 无显式基类/接口 | 20-33 | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| `TransferRouteKind` | enum | `public` | 无显式基类/接口 | 35-39 | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| `TransferPathPhase` | enum | `public` | 无显式基类/接口 | 41-46 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferStepMarker` | enum | `public` | 无显式基类/接口 | 48-52 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `StationProgressState` | enum | `public` | 无显式基类/接口 | 54-60 | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| `TransferExecutionPhase` | enum | `public` | 无显式基类/接口 | 62-73 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `Arm1HomeTransferMode` | enum | `public` | 无显式基类/接口 | 75-79 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferActionZeroWristSide` | enum | `public` | 无显式基类/接口 | 81-85 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferWristSideSnapshot` | record struct | `public, readonly` | 无显式基类/接口 | 87-93 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `TransferRouteStepValue` | record struct | `public, readonly` | 无显式基类/接口 | 95-98 | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| `TransferMaskRouteRules` | class | `public, static` | 无显式基类/接口 | 100-217 | [代码事实] 无场景所有权的规则、约束或保护函数集合。 |
| `TransferArmCapabilityRules` | class | `public, static` | 无显式基类/接口 | 219-234 | [代码事实] 无场景所有权的规则、约束或保护函数集合。 |
| `TransferPathEdgeRules` | class | `public, static` | 无显式基类/接口 | 236-265 | [代码事实] 无场景所有权的规则、约束或保护函数集合。 |
| `TransferProgressSnapshot` | class | `public, sealed` | 无显式基类/接口 | 267-315 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |

### `TransferArmId`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferArmId` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` |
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

[代码事实] `TransferArmId` 表示 机械臂身份、可达能力或运动模式。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `None` | 按声明顺序 | [代码事实] 未指定机械臂、能力或空标志。 | [代码事实] 见 `TransferMaskContracts.cs:L117, TransferMaskDemoController.cs:L258`；进入/离开条件由这些分支决定。 |
| `Arm1` | 按声明顺序 | [代码事实] 移动基座机械臂 Arm1。 | [代码事实] 见 `TransferMaskArmMotionTrace.cs:L93, TransferMaskContracts.cs:L227, TransferMaskDemoController.cs:L281, TransferMaskHeadlessSmoke.cs:L491`；进入/离开条件由这些分支决定。 |
| `Arm2` | 按声明顺序 | [代码事实] 固定基座机械臂 Arm2。 | [代码事实] 见 `TransferMaskArmMotionTrace.cs:L103, TransferMaskVisualCapture.cs:L99, TransferMaskContracts.cs:L228, TransferMaskDemoController.cs:L289, TransferMaskHeadlessSmoke.cs:L564`；进入/离开条件由这些分支决定。 |

### `TransferArmCapability`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferArmCapability` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` |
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

[代码事实] `TransferArmCapability` 表示 机械臂身份、可达能力或运动模式。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `None` | `0` | [代码事实] 未指定机械臂、能力或空标志。 | [代码事实] 见 `TransferMaskContracts.cs:L229`；进入/离开条件由这些分支决定。 |
| `Arm1` | `1 << 0` | [代码事实] 移动基座机械臂 Arm1。 | [代码事实] 见 `TransferMaskContracts.cs:L227`；进入/离开条件由这些分支决定。 |
| `Arm2` | `1 << 1` | [代码事实] 固定基座机械臂 Arm2。 | [代码事实] 见 `TransferMaskContracts.cs:L228`；进入/离开条件由这些分支决定。 |

### `TransferStationId`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferStationId` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` |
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

[代码事实] `TransferStationId` 表示 工位或路线拓扑。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `F01` | 按声明顺序 | [代码事实] `TransferStationId` 中名为 `F01` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskContracts.cs:L153, TransferMaskDemoController.cs:L259`；进入/离开条件由这些分支决定。 |
| `F02` | 按声明顺序 | [代码事实] `TransferStationId` 中名为 `F02` 的离散值；具体转换由读取该枚举的分支决定。 | [待确认] 未在已审计 C# 文本中发现限定名引用，可能通过默认值、序列化整数或同类型内部比较使用。 |
| `EA` | 按声明顺序 | [代码事实] `TransferStationId` 中名为 `EA` 的离散值；具体转换由读取该枚举的分支决定。 | [待确认] 未在已审计 C# 文本中发现限定名引用，可能通过默认值、序列化整数或同类型内部比较使用。 |
| `EB` | 按声明顺序 | [代码事实] `TransferStationId` 中名为 `EB` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskHeadlessSmoke.cs:L545`；进入/离开条件由这些分支决定。 |
| `S03` | 按声明顺序 | [代码事实] `TransferStationId` 中名为 `S03` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskHeadlessSmoke.cs:L547`；进入/离开条件由这些分支决定。 |
| `S04` | 按声明顺序 | [代码事实] `TransferStationId` 中名为 `S04` 的离散值；具体转换由读取该枚举的分支决定。 | [待确认] 未在已审计 C# 文本中发现限定名引用，可能通过默认值、序列化整数或同类型内部比较使用。 |
| `S05` | 按声明顺序 | [代码事实] `TransferStationId` 中名为 `S05` 的离散值；具体转换由读取该枚举的分支决定。 | [待确认] 未在已审计 C# 文本中发现限定名引用，可能通过默认值、序列化整数或同类型内部比较使用。 |
| `S06` | 按声明顺序 | [代码事实] `TransferStationId` 中名为 `S06` 的离散值；具体转换由读取该枚举的分支决定。 | [待确认] 未在已审计 C# 文本中发现限定名引用，可能通过默认值、序列化整数或同类型内部比较使用。 |
| `S07` | 按声明顺序 | [代码事实] `TransferStationId` 中名为 `S07` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskContracts.cs:L171`；进入/离开条件由这些分支决定。 |
| `S08` | 按声明顺序 | [代码事实] `TransferStationId` 中名为 `S08` 的离散值；具体转换由读取该枚举的分支决定。 | [待确认] 未在已审计 C# 文本中发现限定名引用，可能通过默认值、序列化整数或同类型内部比较使用。 |
| `S09` | 按声明顺序 | [代码事实] `TransferStationId` 中名为 `S09` 的离散值；具体转换由读取该枚举的分支决定。 | [待确认] 未在已审计 C# 文本中发现限定名引用，可能通过默认值、序列化整数或同类型内部比较使用。 |

### `TransferRouteKind`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferRouteKind` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` |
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

[代码事实] `TransferRouteKind` 表示 工位或路线拓扑。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `Shuttle` | 按声明顺序 | [代码事实] `TransferRouteKind` 中名为 `Shuttle` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskContracts.cs:L141, TransferMaskHeadlessSmoke.cs:L73`；进入/离开条件由这些分支决定。 |
| `InboundReturnCycle` | 按声明顺序 | [代码事实] `TransferRouteKind` 中名为 `InboundReturnCycle` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskArmMotionTrace.cs:L158, TransferMaskContracts.cs:L206, TransferMaskHeadlessSmoke.cs:L218`；进入/离开条件由这些分支决定。 |

### `TransferPathPhase`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferPathPhase` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` |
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

[代码事实] `TransferPathPhase` 表示 运行阶段或状态机状态域。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `None` | 按声明顺序 | [代码事实] 未指定机械臂、能力或空标志。 | [代码事实] 见 `TransferMaskContracts.cs:L207, TransferMaskDemoController.cs:L261`；进入/离开条件由这些分支决定。 |
| `Inbound` | 按声明顺序 | [代码事实] `TransferPathPhase` 中名为 `Inbound` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `StationProgressItem.cs:L90, TransferMaskContracts.cs:L214, TransferProgressPanel.cs:L154`；进入/离开条件由这些分支决定。 |
| `Return` | 按声明顺序 | [代码事实] `TransferPathPhase` 中名为 `Return` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `StationProgressItem.cs:L91, TransferMaskContracts.cs:L215, TransferProgressPanel.cs:L155`；进入/离开条件由这些分支决定。 |

### `TransferStepMarker`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferStepMarker` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` |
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

[代码事实] `TransferStepMarker` 表示 有限的离散配置或结果集合。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `None` | 按声明顺序 | [代码事实] 未指定机械臂、能力或空标志。 | [待确认] 未在已审计 C# 文本中发现限定名引用，可能通过默认值、序列化整数或同类型内部比较使用。 |
| `Turnaround` | 按声明顺序 | [代码事实] `TransferStepMarker` 中名为 `Turnaround` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskContracts.cs:L134`；进入/离开条件由这些分支决定。 |

### `StationProgressState`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `StationProgressState` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` |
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

[代码事实] `StationProgressState` 表示 运行阶段或状态机状态域。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `NotReached` | 按声明顺序 | [代码事实] `StationProgressState` 中名为 `NotReached` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskDemoController.cs:L2722`；进入/离开条件由这些分支决定。 |
| `InProgress` | 按声明顺序 | [代码事实] `StationProgressState` 中名为 `InProgress` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `StationProgressItem.cs:L52, TransferMaskDemoController.cs:L1795, TransferProgressPanel.cs:L101`；进入/离开条件由这些分支决定。 |
| `Completed` | 按声明顺序 | [代码事实] `StationProgressState` 中名为 `Completed` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `StationProgressItem.cs:L57, TransferMaskDemoController.cs:L423, TransferProgressPanel.cs:L103`；进入/离开条件由这些分支决定。 |
| `Dwelling` | 按声明顺序 | [代码事实] `StationProgressState` 中名为 `Dwelling` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `StationProgressItem.cs:L58, TransferMaskDemoController.cs:L2663, TransferProgressPanel.cs:L103`；进入/离开条件由这些分支决定。 |

### `TransferExecutionPhase`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferExecutionPhase` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` |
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

[代码事实] `TransferExecutionPhase` 表示 运行阶段或状态机状态域。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `Idle` | 按声明顺序 | [代码事实] 空闲，当前没有正在推进的搬运动作。 | [代码事实] 见 `TransferMaskArmMotionTrace.cs:L188, TransferMaskDemoController.cs:L260, TransferMaskHeadlessSmoke.cs:L186, TransferProgressPanel.cs:L120`；进入/离开条件由这些分支决定。 |
| `ExtendToPick` | 按声明顺序 | [代码事实] 从安全/动作零位向源工位伸出。 | [代码事实] 见 `TransferMaskVisualCapture.cs:L101, TransferMaskDemoController.cs:L1801, TransferMaskHeadlessSmoke.cs:L677`；进入/离开条件由这些分支决定。 |
| `PickDwell` | 按声明顺序 | [代码事实] 在源工位停留并把晶圆归属转给机械臂。 | [代码事实] 见 `TransferMaskDemoController.cs:L1832`；进入/离开条件由这些分支决定。 |
| `RetractFromPick` | 按声明顺序 | [代码事实] 携片沿源工位路径反向缩回。 | [代码事实] 见 `TransferMaskDemoController.cs:L1862`；进入/离开条件由这些分支决定。 |
| `HomeTransfer` | 按声明顺序 | [代码事实] 在源与目标工位之间切换动作零位或基座位置。 | [代码事实] 见 `TransferMaskVisualCapture.cs:L134, TransferMaskDemoController.cs:L1872, TransferMaskHeadlessSmoke.cs:L155`；进入/离开条件由这些分支决定。 |
| `ExtendToPlace` | 按声明顺序 | [代码事实] 携片向目标工位伸出。 | [代码事实] 见 `TransferMaskVisualCapture.cs:L194, TransferMaskDemoController.cs:L1898`；进入/离开条件由这些分支决定。 |
| `PlaceDwell` | 按声明顺序 | [代码事实] 在目标工位停留并把晶圆归属转给工位。 | [代码事实] 见 `TransferMaskDemoController.cs:L1908, TransferMaskHeadlessSmoke.cs:L681`；进入/离开条件由这些分支决定。 |
| `RetractFromPlace` | 按声明顺序 | [代码事实] 空叉沿目标工位路径反向缩回。 | [代码事实] 见 `TransferMaskDemoController.cs:L1937, TransferMaskHeadlessSmoke.cs:L682`；进入/离开条件由这些分支决定。 |
| `ReturnToGlobalDefault` | 按声明顺序 | [代码事实] 路线完成后回到全局默认视觉姿态。 | [代码事实] 见 `TransferMaskArmMotionTrace.cs:L116, TransferMaskDemoController.cs:L1961, TransferMaskHeadlessSmoke.cs:L285`；进入/离开条件由这些分支决定。 |

### `Arm1HomeTransferMode`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `Arm1HomeTransferMode` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` |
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

[代码事实] `Arm1HomeTransferMode` 表示 机械臂身份、可达能力或运动模式。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `LegacyJointLerp` | 按声明顺序 | [代码事实] `Arm1HomeTransferMode` 中名为 `LegacyJointLerp` 的离散值；具体转换由读取该枚举的分支决定。 | [待确认] 未在已审计 C# 文本中发现限定名引用，可能通过默认值、序列化整数或同类型内部比较使用。 |
| `ConstrainedActionZero` | 按声明顺序 | [代码事实] `Arm1HomeTransferMode` 中名为 `ConstrainedActionZero` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskDemoController.cs:L38`；进入/离开条件由这些分支决定。 |

### `TransferActionZeroWristSide`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferActionZeroWristSide` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` |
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

[代码事实] `TransferActionZeroWristSide` 表示 腕点或肘部拓扑。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `Rear` | `-1` | [代码事实] 腕点沿工具方向位于 TCP 后侧。 | [代码事实] 见 `TransferActionZeroConstraint.cs:L70, TransferActionZeroProfile.cs:L28, TransferWristTopologyGuard.cs:L131`；进入/离开条件由这些分支决定。 |
| `Front` | `1` | [代码事实] 腕点沿工具方向位于 TCP 前侧。 | [代码事实] 见 `TransferActionZeroConstraint.cs:L71, TransferArm2FoldedHomeMotion.cs:L142, TransferMaskDemoController.cs:L96, TransferActionZeroProfile.cs:L213, TransferWristTopologyGuard.cs:L132`；进入/离开条件由这些分支决定。 |

### `TransferWristSideSnapshot`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferWristSideSnapshot` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 没有字段/属性状态 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `TransferRouteStepValue`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferRouteStepValue` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` |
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

### `TransferMaskRouteRules`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferMaskRouteRules` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 无场景所有权的规则、约束或保护函数集合。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 没有字段/属性状态 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `TransferArmCapabilityRules`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferArmCapabilityRules` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 无场景所有权的规则、约束或保护函数集合。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 没有字段/属性状态 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `TransferPathEdgeRules`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferPathEdgeRules` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 无场景所有权的规则、约束或保护函数集合。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 没有字段/属性状态 |
| 数学计算 | [代码事实] 是，包含几何、插值、运动学或约束计算 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `TransferProgressSnapshot`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferProgressSnapshot` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 14 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

## 6. 继承、组合和引用关系

- [代码事实] `TransferArmId` 没有显式基类或接口。
- [代码事实] `TransferArmCapability` 没有显式基类或接口。
- [代码事实] `TransferStationId` 没有显式基类或接口。
- [代码事实] `TransferRouteKind` 没有显式基类或接口。
- [代码事实] `TransferPathPhase` 没有显式基类或接口。
- [代码事实] `TransferStepMarker` 没有显式基类或接口。
- [代码事实] `StationProgressState` 没有显式基类或接口。
- [代码事实] `TransferExecutionPhase` 没有显式基类或接口。
- [代码事实] `Arm1HomeTransferMode` 没有显式基类或接口。
- [代码事实] `TransferActionZeroWristSide` 没有显式基类或接口。
- [代码事实] `TransferWristSideSnapshot` 没有显式基类或接口。
- [代码事实] `TransferRouteStepValue` 没有显式基类或接口。
- [代码事实] `TransferMaskRouteRules` 没有显式基类或接口。
- [代码事实] `TransferArmCapabilityRules` 没有显式基类或接口。
- [代码事实] `TransferPathEdgeRules` 没有显式基类或接口。
- [代码事实] `TransferProgressSnapshot` 没有显式基类或接口。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`TransferArmId`、`TransferExecutionPhase`、`TransferPathPhase`、`TransferRouteDefinition`、`TransferStationId`、`TransferStepMarker`、`TransferWristSideSnapshot`、`TransferWristTopologyRegion`。
- [工程推断] 此文件通过参数、返回值或字段与主控制器协作；组合关系与继承关系需要分开理解。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `Arm` | `TransferArmId` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `Arm` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `IsValid` | `bool` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `IsValid` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `Region` | `TransferWristTopologyRegion` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `Region` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `SideSign` | `int` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `SideSign` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `WristDistance` | `float` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `WristDistance` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `SignedWristDistance` | `float` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `SignedWristDistance` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `Station` | `TransferStationId` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `Station` 对应的配置、结构化结果或运行数据。 | `TransferMaskRouteRules.TryValidate@L102` | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `ArrivalArm` | `TransferArmId` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `ArrivalArm` 对应的配置、结构化结果或运行数据。 | `TransferMaskRouteRules.TryValidate@L102` | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `PhaseMarker` | `TransferStepMarker` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `PhaseMarker` 对应的配置、结构化结果或运行数据。 | `TransferMaskRouteRules.TryValidate@L102, TransferMaskRouteRules.FindTurnaroundStepIndex@L187` | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `Route` | `TransferRouteDefinition` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Route` 对应的配置、结构化结果或运行数据。 | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | 对象实例生命周期 |
| `StepStates` | `IReadOnlyList<StationProgressState>` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `StepStates` 对应的配置、结构化结果或运行数据。 | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | 对象实例生命周期 |
| `CurrentSourceStepIndex` | `int` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `CurrentSourceStepIndex` 对应的配置、结构化结果或运行数据。 | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | 对象实例生命周期 |
| `ExecutionPhase` | `TransferExecutionPhase` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `ExecutionPhase` 对应的配置、结构化结果或运行数据。 | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | 对象实例生命周期 |
| `PathPhase` | `TransferPathPhase` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `PathPhase` 对应的配置、结构化结果或运行数据。 | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | 对象实例生命周期 |
| `ActiveArm` | `TransferArmId` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `ActiveArm` 对应的配置、结构化结果或运行数据。 | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | 对象实例生命周期 |
| `ArrivalProgress` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `ArrivalProgress` 对应的配置、结构化结果或运行数据。 | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | 对象实例生命周期 |
| `IsRunning` | `bool` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `IsRunning` 对应的配置、结构化结果或运行数据。 | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | 对象实例生命周期 |
| `IsPaused` | `bool` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `IsPaused` 对应的配置、结构化结果或运行数据。 | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | 对象实例生命周期 |
| `CanRun` | `bool` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `CanRun` 对应的配置、结构化结果或运行数据。 | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | 对象实例生命周期 |
| `ContinuousEnabled` | `bool` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `ContinuousEnabled` 对应的配置、结构化结果或运行数据。 | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | 对象实例生命周期 |
| `Arm1WristSide` | `TransferWristSideSnapshot` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Arm1WristSide` 对应的配置、结构化结果或运行数据。 | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | 对象实例生命周期 |
| `Arm2WristSide` | `TransferWristSideSnapshot` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Arm2WristSide` 对应的配置、结构化结果或运行数据。 | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | 对象实例生命周期 |
| `Diagnostic` | `string` | `property` / `public` | 未显式初始化 | [代码事实] 保存失败原因或诊断文本，供停止流程和测试断言读取。 | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | `TransferProgressSnapshot.TransferProgressSnapshot@L284` | 对象实例生命周期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public static bool TryValidate( string displayName, TransferRouteKind routeKind, IReadOnlyList<TransferRouteStepValue> steps, out string error)` | 102-185 | `public` / static | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `public static int FindTurnaroundStepIndex(IReadOnlyList<TransferRouteStepValue> steps)` | 187-199 | `public` / static | `int` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| `public static TransferPathPhase PhaseForTargetStep( TransferRouteKind routeKind, IReadOnlyList<TransferRouteStepValue> steps, int targetStepIndex)` | 201-216 | `public` / static | `TransferPathPhase` | [代码事实] 实现 `PhaseForTargetStep` 对应的局部计算、状态转换或辅助操作。 |
| `public static bool Supports( TransferArmCapability capabilities, TransferArmId arm)` | 221-233 | `public` / static | `bool` | [代码事实] 实现 `Supports` 对应的局部计算、状态转换或辅助操作。 |
| `public static bool TryMatch( TransferStationId configuredFrom, TransferStationId configuredTo, TransferArmId configuredArm, bool bidirectional, TransferStationId requestedFrom, TransferStationId requestedTo, TransferArmId requestedArm, out bool reverse)` | 238-264 | `public` / static | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `public TransferProgressSnapshot( TransferRouteDefinition route, IReadOnlyList<StationProgressState> stepStates, int currentSourceStepIndex, TransferExecutionPhase executionPhase, TransferPathPhase pathPhase, TransferArmId activeArm, float arrivalProgress, bool isRunning, bool isPaused, bool canRun, bool continuousEnabled, TransferWristSideSnapshot arm1WristSide, TransferWristSideSnapshot arm2WristSide, string diagnostic)` | 284-314 | `public` / instance | `(constructor)` | [代码事实] 实现 `TransferProgressSnapshot` 对应的局部计算、状态转换或辅助操作。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-4 | `using Godot; / using System; / …` | [代码事实] 引入本块所需命名空间。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 5-12 | `public enum TransferArmId / None, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 13-19 | `public enum TransferArmCapability / None = 0, / …` | [代码事实] 声明类型或离散状态域；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 20-31 | `public enum TransferStationId / F01, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 32-34 | `S09` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 35-40 | `public enum TransferRouteKind / Shuttle, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 41-47 | `public enum TransferPathPhase / None, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 48-53 | `public enum TransferStepMarker / None, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 54-61 | `public enum StationProgressState / NotReached, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 62-73 | `public enum TransferExecutionPhase / Idle, / …` | [代码事实] 声明类型或离散状态域。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 75-80 | `public enum Arm1HomeTransferMode / LegacyJointLerp, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 81-86 | `public enum TransferActionZeroWristSide / Rear = -1, / …` | [代码事实] 声明类型或离散状态域；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 87-94 | `public readonly record struct TransferWristSideSnapshot( / TransferArmId Arm, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 95-99 | `public readonly record struct TransferRouteStepValue( / TransferStationId Station, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 100-101 | `public static class TransferMaskRouteRules` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 219-220 | `public static class TransferArmCapabilityRules` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 236-237 | `public static class TransferPathEdgeRules` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 267-268 | `public sealed class TransferProgressSnapshot` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 269-269 | `public TransferRouteDefinition Route { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 270-270 | `public IReadOnlyList<StationProgressState> StepStates { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 271-271 | `public int CurrentSourceStepIndex { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 272-272 | `public TransferExecutionPhase ExecutionPhase { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 273-273 | `public TransferPathPhase PathPhase { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 274-274 | `public TransferArmId ActiveArm { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 275-275 | `public float ArrivalProgress { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 276-276 | `public bool IsRunning { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 277-277 | `public bool IsPaused { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 278-278 | `public bool CanRun { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 279-279 | `public bool ContinuousEnabled { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 280-280 | `public TransferWristSideSnapshot Arm1WristSide { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 281-281 | `public TransferWristSideSnapshot Arm2WristSide { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 282-283 | `public string Diagnostic { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public static bool TryValidate( string displayName, TransferRouteKind routeKind, IReadOnlyList<TransferRouteStepValue> steps, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryValidate` |
| 行号 | `TransferMaskContracts.cs:L102-L185` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `string displayName`<br>`TransferRouteKind routeKind`<br>`IReadOnlyList<TransferRouteStepValue> steps`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `error, turnaroundIndex, i, turnaroundCount` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferArm2ActionZeroCalibration.TryCreate@L30, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.ValidateArm2ActionZeroPose@L3048, TransferMaskDemoController.TryBuildArm1StationPath@L3350, TransferMaskHeadlessSmoke.ValidateInitialArm2ActionZero@L611, TransferMaskHeadlessSmoke.ValidateIdleArm1ActionZero@L734, TransferRouteDefinition.TryValidate@L11` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 102-113 | `public static bool TryValidate( / string displayName, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 114-121 | `for (int i = 0; i < steps.Count; i++) / TransferRouteStepValue step = steps[i]; / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 123-128 | `if (i > 0 && step.ArrivalArm == TransferArmId.None) / error = $"Route '{displayName}' step {i} must declare its executing arm."; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 130-135 | `int turnaroundCount = 0; / int turnaroundIndex = -1; / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 137-139 | `turnaroundCount++; / turnaroundIndex = i;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 141-147 | `if (routeKind == TransferRouteKind.Shuttle) / if (turnaroundCount != 0) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 149-151 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 153-157 | `if (steps[0].Station != TransferStationId.F01) / error = $"Inbound/return route '{displayName}' must start at F01."; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 159-163 | `if (steps[steps.Count - 1].Station != TransferStationId.F01) / error = $"Inbound/return route '{displayName}' must return to F01."; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 165-169 | `if (turnaroundCount != 1) / error = $"Inbound/return route '{displayName}' must declare exactly one Turnaround occurrence; found {turnaroundCount}.";…` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 171-175 | `if (steps[turnaroundIndex].Station != TransferStationId.S07) / error = $"Route '{displayName}' Turnaround occurrence must be S07, not {steps[turnarou…` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 177-181 | `if (turnaroundIndex <= 0 \|\| turnaroundIndex >= steps.Count - 1) / error = $"Route '{displayName}' Turnaround must have both an inbound leg and a retu…` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 183-185 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public static int FindTurnaroundStepIndex(IReadOnlyList<TransferRouteStepValue> steps)`

| 项目 | 内容 |
|---|---|
| 方法名 | `FindTurnaroundStepIndex` |
| 行号 | `TransferMaskContracts.cs:L187-L199` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `int` |
| 参数 | `IReadOnlyList<TransferRouteStepValue> steps` |
| 主要作用 | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `int` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `i` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskRouteRules.PhaseForTargetStep@L201, TransferRouteDefinition.FindTurnaroundStepIndex@L41` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 187-190 | `public static int FindTurnaroundStepIndex(IReadOnlyList<TransferRouteStepValue> steps) / if (steps == null) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 192-196 | `for (int i = 0; i < steps.Count; i++) / if (steps[i].PhaseMarker == TransferStepMarker.Turnaround) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 198-199 | `return -1;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public static TransferPathPhase PhaseForTargetStep( TransferRouteKind routeKind, IReadOnlyList<TransferRouteStepValue> steps, int targetStepIndex)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PhaseForTargetStep` |
| 行号 | `TransferMaskContracts.cs:L201-L216` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `TransferPathPhase` |
| 参数 | `TransferRouteKind routeKind`<br>`IReadOnlyList<TransferRouteStepValue> steps`<br>`int targetStepIndex` |
| 主要作用 | [代码事实] 实现 `PhaseForTargetStep` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `TransferPathPhase` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `FindTurnaroundStepIndex` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.ResetProgressForNextCycle@L2695, TransferProgressPanel.OnProgressChanged@L90, TransferRouteDefinition.PhaseForTargetStep@L46` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 201-207 | `public static TransferPathPhase PhaseForTargetStep( / TransferRouteKind routeKind, / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 209-211 | `int turnaroundIndex = FindTurnaroundStepIndex(steps); / if (turnaroundIndex < 0) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 213-216 | `return targetStepIndex <= turnaroundIndex / ? TransferPathPhase.Inbound / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public static bool Supports( TransferArmCapability capabilities, TransferArmId arm)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Supports` |
| 行号 | `TransferMaskContracts.cs:L221-L233` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `TransferArmCapability capabilities`<br>`TransferArmId arm` |
| 主要作用 | [代码事实] 实现 `Supports` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.ValidateRouteLeg@L964, TransferMaskHeadlessSmoke.ValidateIdleArm1ActionZero@L734, TransferStationNode.Supports@L22` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 221-232 | `public static bool Supports( / TransferArmCapability capabilities, / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 233-233 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public static bool TryMatch( TransferStationId configuredFrom, TransferStationId configuredTo, TransferArmId configuredArm, bool bidirectional, TransferStationId requestedFrom, TransferStationId requestedTo, TransferArmId requestedArm, out bool reverse)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryMatch` |
| 行号 | `TransferMaskContracts.cs:L238-L264` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `TransferStationId configuredFrom`<br>`TransferStationId configuredTo`<br>`TransferArmId configuredArm`<br>`bool bidirectional`<br>`TransferStationId requestedFrom`<br>`TransferStationId requestedTo`<br>`TransferArmId requestedArm`<br>`out bool reverse` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `reverse` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.FindEdge@L2725, TransferPathEdge.TryMatch@L11` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 238-249 | `public static bool TryMatch( / TransferStationId configuredFrom, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 250-253 | `return false; / if (configuredFrom == requestedFrom && configuredTo == requestedTo) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 255-261 | `if (bidirectional && / configuredFrom == requestedTo && / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 263-264 | `return false;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public TransferProgressSnapshot( TransferRouteDefinition route, IReadOnlyList<StationProgressState> stepStates, int currentSourceStepIndex, TransferExecutionPhase executionPhase, TransferPathPhase pathPhase, TransferArmId activeArm, float arrivalProgress, bool isRunning, bool isPaused, bool canRun, bool continuousEnabled, TransferWristSideSnapshot arm1WristSide, TransferWristSideSnapshot arm2WristSide, string diagnostic)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TransferProgressSnapshot` |
| 行号 | `TransferMaskContracts.cs:L284-L314` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `TransferRouteDefinition route`<br>`IReadOnlyList<StationProgressState> stepStates`<br>`int currentSourceStepIndex`<br>`TransferExecutionPhase executionPhase`<br>`TransferPathPhase pathPhase`<br>`TransferArmId activeArm`<br>`float arrivalProgress`<br>`bool isRunning`<br>`bool isPaused`<br>`bool canRun`<br>`bool continuousEnabled`<br>`TransferWristSideSnapshot arm1WristSide`<br>`TransferWristSideSnapshot arm2WristSide`<br>`string diagnostic` |
| 主要作用 | [代码事实] 实现 `TransferProgressSnapshot` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Route, StepStates, CurrentSourceStepIndex, ExecutionPhase, PathPhase, ActiveArm, ArrivalProgress, IsRunning, IsPaused, CanRun, ContinuousEnabled, Arm1WristSide, Arm2WristSide, Diagnostic` |
| 调用的方法 | [代码事实] `Mathf.Clamp` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 284-295 | `public TransferProgressSnapshot( / TransferRouteDefinition route, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 296-307 | `TransferWristSideSnapshot arm1WristSide, / TransferWristSideSnapshot arm2WristSide, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 308-314 | `IsPaused = isPaused; / CanRun = canRun; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

## 10. 运行时调用流程

[代码事实] 调用者通过 `TryValidate()`、`FindTurnaroundStepIndex()`、`PhaseForTargetStep()`、`Supports()`、`TryMatch()`、`TransferProgressSnapshot()` 等公开接口取得结果；内部私有方法分解计算和校验。

## 11. 机械或数学含义

[数学解释] 文件中的 `Vector2` 采用 Godot 2D 全局/局部坐标；角度在 API 内通常用弧度，面向 UI/日志时才转为度。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
