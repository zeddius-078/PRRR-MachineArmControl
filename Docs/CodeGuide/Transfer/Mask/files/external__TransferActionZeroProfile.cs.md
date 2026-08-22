# TransferActionZeroProfile.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/ActionZero/TransferActionZeroProfile.cs`。
> 范围说明：这是核心目录的直接外部依赖，重点解释与 Transfer Mask / Procedural 调用链相关的公开接口。

## 1. 一句话作用

[代码事实] 保存两台搬运机械臂共用的 Action Zero 几何参数并解析世界姿态。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/ActionZero/TransferActionZeroProfile.cs`。
- [代码事实] 物理行数：350；语法树行数：351。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：直接外部依赖。
- [工程推断] 分层定位：场景数据与共享契约层。

## 3. 该文件解决什么问题

[代码事实] 保存两台搬运机械臂共用的 Action Zero 几何参数并解析世界姿态。
[工程推断] 它把共享含义从主控制器中分离出来，减少路由、UI 与规划代码对同一概念的重复定义。

## 4. using 与命名空间

- [代码事实] 显式命名空间：`(global)`。
- [代码事实] 文件没有 `namespace` 声明，因此类型位于 C# 全局命名空间；不能依据目录名虚构命名空间。

| 行 | using | 用途 | 静态检查 |
|---:|---|---|---|
| 1 | `using Godot;` | [代码事实] 使用 Godot 节点、Resource、Vector2、Mathf、Signal 和场景 API。 | 语法文本中检测到相关标识符 |

## 5. 定义的类型

| 类型 | 种类 | 修饰符 | 基类/接口 | 行号 | 主要职责 |
|---|---|---|---|---:|---|
| `TransferActionZeroProfile` | class | `public, partial` | `Resource` | 3-75 | [代码事实] 可配置参数或时间参数化模型。 |
| `TransferActionZeroProfileValue` | record struct | `public, readonly` | 无显式基类/接口 | 77-86 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferActionZeroCompatibilityOverride` | record struct | `public, readonly` | 无显式基类/接口 | 88-99 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferActionZeroProfileFingerprint` | record struct | `public, readonly` | 无显式基类/接口 | 101-133 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferActionZeroSolution` | struct | `public, readonly` | 无显式基类/接口 | 135-179 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferActionZeroResolver` | class | `public, static` | 无显式基类/接口 | 181-350 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |

### `TransferActionZeroProfile`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferActionZeroProfile` |
| 所在文件 | `Scripts/Demos/Transfer/ActionZero/TransferActionZeroProfile.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | `Resource` |
| partial | 是 |
| Godot 节点类型 | `Resource`，可保存为 `.tres` 并由 Inspector 配置 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 可配置参数或时间参数化模型。 |
| 创建方式 | [场景事实] 可由 `.tres` 或 Inspector 创建/引用 |
| 保存运行状态 | [代码事实] 声明 9 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `TransferActionZeroProfileValue`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferActionZeroProfileValue` |
| 所在文件 | `Scripts/Demos/Transfer/ActionZero/TransferActionZeroProfile.cs` |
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

### `TransferActionZeroCompatibilityOverride`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferActionZeroCompatibilityOverride` |
| 所在文件 | `Scripts/Demos/Transfer/ActionZero/TransferActionZeroProfile.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 1 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `TransferActionZeroProfileFingerprint`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferActionZeroProfileFingerprint` |
| 所在文件 | `Scripts/Demos/Transfer/ActionZero/TransferActionZeroProfile.cs` |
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

### `TransferActionZeroSolution`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferActionZeroSolution` |
| 所在文件 | `Scripts/Demos/Transfer/ActionZero/TransferActionZeroProfile.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 13 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `TransferActionZeroResolver`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferActionZeroResolver` |
| 所在文件 | `Scripts/Demos/Transfer/ActionZero/TransferActionZeroProfile.cs` |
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

## 6. 继承、组合和引用关系

- [代码事实] `TransferActionZeroProfile` 继承或实现 `Resource`。
- [代码事实] `TransferActionZeroProfileValue` 没有显式基类或接口。
- [代码事实] `TransferActionZeroCompatibilityOverride` 没有显式基类或接口。
- [代码事实] `TransferActionZeroProfileFingerprint` 没有显式基类或接口。
- [代码事实] `TransferActionZeroSolution` 没有显式基类或接口。
- [代码事实] `TransferActionZeroResolver` 没有显式基类或接口。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`PlanarArmGeometry`、`TransferActionZeroCompatibilityOverride`、`TransferActionZeroWristSide`。
- [代码事实] 方法中显式创建：`TransferActionZeroProfileFingerprint`、`TransferActionZeroProfileValue`、`TransferActionZeroSolution`。
- [工程推断] 此文件通过参数、返回值或字段与主控制器协作；组合关系与继承关系需要分开理解。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `Link1Length` | `float` | `property` / `public`<br>`[ExportGroup("Geometry")], [Export(PropertyHint.Range, "0.001,10000,0.001")]` | `101f` | [代码事实] 由 Godot Inspector 配置的 `Link1Length`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Link2Length` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.001,10000,0.001")]` | `101f` | [代码事实] 由 Godot Inspector 配置的 `Link2Length`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ToolLocalOffset` | `Vector2` | `property` / `public`<br>`[Export]` | `new(157f, 0f)` | [代码事实] 由 Godot Inspector 配置的 `ToolLocalOffset`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ReachEpsilon` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0,100,0.001")]` | `0.5f` | [代码事实] 由 Godot Inspector 配置的 `ReachEpsilon`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `BendSign` | `int` | `property` / `public`<br>`[ExportGroup("Action zero")], [Export(PropertyHint.Range, "-1,1,2")]` | `-1` | [代码事实] 由 Godot Inspector 配置的 `BendSign`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroSolution.TransferActi…` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `TargetBendDegrees` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "1,179,0.1")]` | `150f` | [代码事实] 由 Godot Inspector 配置的 `TargetBendDegrees`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `DefaultWristSide` | `TransferActionZeroWristSide` | `property` / `public`<br>`[Export]` | `TransferActionZeroWristSide.Rear` | [代码事实] 由 Godot Inspector 配置的 `DefaultWristSide`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `LocalToolDirection` | `Vector2` | `property` / `public`<br>`[Export]` | `Vector2.Right` | [代码事实] 由 Godot Inspector 配置的 `LocalToolDirection`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroSolution.TransferActi…` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `WristSingularityMargin` | `float` | `property` / `public`<br>`[Export(PropertyHint.Range, "0.001,100,0.001")]` | `0.5f` | [代码事实] 由 Godot Inspector 配置的 `WristSingularityMargin`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroSolution.TransferActi…` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Link1Length` | `float` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `Link1Length` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L…` | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `Link2Length` | `float` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `Link2Length` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L…` | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `ToolLocalOffset` | `Vector2` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `ToolLocalOffset` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L…` | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `ReachEpsilon` | `float` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L…` | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `BendSign` | `int` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `BendSign` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroSolution.TransferActi…` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 随不可变快照/记录实例 |
| `TargetBendDegrees` | `float` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `TargetBendDegrees` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L…` | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `DefaultWristSide` | `TransferActionZeroWristSide` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `DefaultWristSide` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L…` | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `LocalToolDirection` | `Vector2` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `LocalToolDirection` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroSolution.TransferActi…` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 随不可变快照/记录实例 |
| `WristSingularityMargin` | `float` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroSolution.TransferActi…` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 随不可变快照/记录实例 |
| `UseTargetBendOverride` | `bool` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `UseTargetBendOverride` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroResolver.TryResolve@L187` | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `TargetBendDegrees` | `float` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `TargetBendDegrees` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L…` | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `UseWristSideOverride` | `bool` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `UseWristSideOverride` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroResolver.TryResolve@L187` | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `WristSide` | `TransferActionZeroWristSide` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `WristSide` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroSolution.TransferActionZeroSolution@L151, TransferActionZeroResolver.TryResolve@L187` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 随不可变快照/记录实例 |
| `None` | `TransferActionZeroCompatibilityOverride` | `property` / `public` | `new(         false,         0f,         false,         TransferActionZeroWristSide.Rear)` | [代码事实] 保存 `None` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Link1Length` | `float` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `Link1Length` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L…` | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `Link2Length` | `float` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `Link2Length` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L…` | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `ToolLocalOffset` | `Vector2` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `ToolLocalOffset` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L…` | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `ReachEpsilon` | `float` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L…` | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `BendSign` | `int` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `BendSign` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroSolution.TransferActi…` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 随不可变快照/记录实例 |
| `TargetBendDegrees` | `float` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `TargetBendDegrees` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L…` | [待确认] 静态扫描未定位 | 随不可变快照/记录实例 |
| `WristSide` | `TransferActionZeroWristSide` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `WristSide` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroSolution.TransferActionZeroSolution@L151, TransferActionZeroResolver.TryResolve@L187` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 随不可变快照/记录实例 |
| `LocalToolDirection` | `Vector2` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 保存 `LocalToolDirection` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroSolution.TransferActi…` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 随不可变快照/记录实例 |
| `WristSingularityMargin` | `float` | `primary-constructor property` / `public` | 未显式初始化 | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroSolution.TransferActi…` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 随不可变快照/记录实例 |
| `Geometry` | `PlanarArmGeometry` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Geometry` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 对象实例生命周期 |
| `BendSign` | `int` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `BendSign` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroSolution.TransferActi…` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 对象实例生命周期 |
| `TargetBendRadians` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `TargetBendRadians` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 对象实例生命周期 |
| `WristSide` | `TransferActionZeroWristSide` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `WristSide` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroSolution.TransferActionZeroSolution@L151, TransferActionZeroResolver.TryResolve@L187` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 对象实例生命周期 |
| `WristSideSign` | `int` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `WristSideSign` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 对象实例生命周期 |
| `LocalToolDirection` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `LocalToolDirection` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroSolution.TransferActi…` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 对象实例生命周期 |
| `LocalWrist` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `LocalWrist` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 对象实例生命周期 |
| `LocalTcp` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `LocalTcp` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 对象实例生命周期 |
| `LocalJointPose` | `PlanarJointPose` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `LocalJointPose` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 对象实例生命周期 |
| `WristDistance` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `WristDistance` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 对象实例生命周期 |
| `SignedWristDistance` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `SignedWristDistance` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 对象实例生命周期 |
| `TcpRadius` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `TcpRadius` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 对象实例生命周期 |
| `WristSingularityMargin` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferActionZeroProfile.ToValue@L48, TransferActionZeroProfile.CaptureFingerprint@L62, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroSolution.TransferActi…` | `TransferActionZeroSolution.TransferActionZeroSolution@L151` | 对象实例生命周期 |
| `DirectionEpsilonSquared` | `float` | `constant` / `private` | `0.0000001f` | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferActionZeroResolver.TryResolve@L187` | [待确认] 静态扫描未定位 | 编译期常量 |
| `ResidualTolerance` | `float` | `constant` / `private` | `0.001f` | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferActionZeroResolver.TryResolve@L187` | [待确认] 静态扫描未定位 | 编译期常量 |
| `BendToleranceRadians` | `float` | `constant` / `private` | `0.0002f` | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferActionZeroResolver.TryResolve@L187` | [待确认] 静态扫描未定位 | 编译期常量 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public bool TryResolve( TransferActionZeroCompatibilityOverride compatibility, out TransferActionZeroSolution solution, out string error)` | 36-46 | `public` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `public TransferActionZeroProfileValue ToValue()` | 48-60 | `public` / instance | `TransferActionZeroProfileValue` | [代码事实] 在坐标、角度或表示形式之间转换。 |
| `public TransferActionZeroProfileFingerprint CaptureFingerprint()` | 62-74 | `public` / instance | `TransferActionZeroProfileFingerprint` | [代码事实] 实现 `CaptureFingerprint` 对应的局部计算、状态转换或辅助操作。 |
| `public bool Matches( TransferActionZeroProfile profile, float tolerance = 0.0001f)` | 112-132 | `public` / instance | `bool` | [代码事实] 实现 `Matches` 对应的局部计算、状态转换或辅助操作。 |
| `public TransferActionZeroSolution( PlanarArmGeometry geometry, int bendSign, float targetBendRadians, TransferActionZeroWristSide wristSide, Vector2 localToolDirection, Vector2 localWrist, Vector2 localTcp, PlanarJointPose localJointPose, float wristDistance, float tcpRadius, float wristSingularityMargin)` | 151-178 | `public` / instance | `(constructor)` | [代码事实] 实现 `TransferActionZeroSolution` 对应的局部计算、状态转换或辅助操作。 |
| `public static bool TryResolve( TransferActionZeroProfileValue profile, TransferActionZeroCompatibilityOverride compatibility, out TransferActionZeroSolution solution, out string error)` | 187-339 | `public` / static | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private static bool IsFinitePositive(float value)` | 341-344 | `private` / static | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| `private static bool IsFinite(Vector2 value)` | 346-349 | `private` / static | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-3 | `using Godot; / [GlobalClass]` | [代码事实] 引入本块所需命名空间。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 4-5 | `public partial class TransferActionZeroProfile : Resource` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 6-6 | `[ExportGroup("Geometry")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 7-7 | `[Export(PropertyHint.Range, "0.001,10000,0.001")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 8-9 | `public float Link1Length { get; set; } = 101f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 10-10 | `[Export(PropertyHint.Range, "0.001,10000,0.001")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 11-12 | `public float Link2Length { get; set; } = 101f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 13-13 | `[Export]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 14-15 | `public Vector2 ToolLocalOffset { get; set; } = new(157f, 0f);` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 16-16 | `[Export(PropertyHint.Range, "0,100,0.001")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 17-18 | `public float ReachEpsilon { get; set; } = 0.5f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 19-19 | `[ExportGroup("Action zero")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 20-20 | `[Export(PropertyHint.Range, "-1,1,2")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 21-22 | `public int BendSign { get; set; } = -1;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 23-23 | `[Export(PropertyHint.Range, "1,179,0.1")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 24-25 | `public float TargetBendDegrees { get; set; } = 150f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 26-26 | `[Export]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 27-29 | `public TransferActionZeroWristSide DefaultWristSide { get; set; } = / TransferActionZeroWristSide.Rear;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 30-30 | `[Export]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 31-32 | `public Vector2 LocalToolDirection { get; set; } = Vector2.Right;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 33-33 | `[Export(PropertyHint.Range, "0.001,100,0.001")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 34-35 | `public float WristSingularityMargin { get; set; } = 0.5f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 77-87 | `public readonly record struct TransferActionZeroProfileValue( / float Link1Length, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 88-93 | `public readonly record struct TransferActionZeroCompatibilityOverride( / bool UseTargetBendOverride, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 94-100 | `public static TransferActionZeroCompatibilityOverride None => new( / false, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 101-111 | `public readonly record struct TransferActionZeroProfileFingerprint( / float Link1Length, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 135-136 | `public readonly struct TransferActionZeroSolution` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 137-137 | `public PlanarArmGeometry Geometry { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 138-138 | `public int BendSign { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 139-139 | `public float TargetBendRadians { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 140-140 | `public TransferActionZeroWristSide WristSide { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 141-141 | `public int WristSideSign { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 142-142 | `public Vector2 LocalToolDirection { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 143-143 | `public Vector2 LocalWrist { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 144-144 | `public Vector2 LocalTcp { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 145-145 | `public PlanarJointPose LocalJointPose { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 146-146 | `public float WristDistance { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 147-147 | `public float SignedWristDistance { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 148-148 | `public float TcpRadius { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 149-150 | `public float WristSingularityMargin { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 181-182 | `public static class TransferActionZeroResolver` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 183-183 | `private const float DirectionEpsilonSquared = 0.0000001f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 184-184 | `private const float ResidualTolerance = 0.001f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 185-186 | `private const float BendToleranceRadians = 0.0002f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public bool TryResolve( TransferActionZeroCompatibilityOverride compatibility, out TransferActionZeroSolution solution, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryResolve` |
| 行号 | `TransferActionZeroProfile.cs:L36-L46` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferActionZeroCompatibilityOverride compatibility`<br>`out TransferActionZeroSolution solution`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `TransferActionZeroResolver.TryResolve, ToValue` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateConfiguration@L675, TransferActionZeroProfile.TryResolve@L36` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 36-46 | `public bool TryResolve( / TransferActionZeroCompatibilityOverride compatibility, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public TransferActionZeroProfileValue ToValue()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ToValue` |
| 行号 | `TransferActionZeroProfile.cs:L48-L60` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `TransferActionZeroProfileValue` |
| 参数 | 无 |
| 主要作用 | [代码事实] 在坐标、角度或表示形式之间转换。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `TransferActionZeroProfileValue` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferActionZeroProfile.TryResolve@L36` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 48-59 | `public TransferActionZeroProfileValue ToValue() / return new TransferActionZeroProfileValue( / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 60-60 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public TransferActionZeroProfileFingerprint CaptureFingerprint()`

| 项目 | 内容 |
|---|---|
| 方法名 | `CaptureFingerprint` |
| 行号 | `TransferActionZeroProfile.cs:L62-L74` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `TransferActionZeroProfileFingerprint` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `CaptureFingerprint` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `TransferActionZeroProfileFingerprint` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateConfiguration@L675` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 62-73 | `public TransferActionZeroProfileFingerprint CaptureFingerprint() / return new TransferActionZeroProfileFingerprint( / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 74-74 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public bool Matches( TransferActionZeroProfile profile, float tolerance = 0.0001f)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Matches` |
| 行号 | `TransferActionZeroProfile.cs:L112-L132` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferActionZeroProfile profile`<br>`float tolerance = 0.0001f` |
| 主要作用 | [代码事实] 实现 `Matches` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Max, Mathf.Abs, ToolLocalOffset.DistanceTo, LocalToolDirection.DistanceTo` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateActionZeroProfileUnchanged@L612, TransferMaskDemoController.ApplyArm2PolarPose@L2818` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 112-117 | `public bool Matches( / TransferActionZeroProfile profile, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 119-130 | `float safeTolerance = Mathf.Max(tolerance, 0f); / return Mathf.Abs(Link1Length - profile.Link1Length) <= safeTolerance && / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 131-132 | `profile.WristSingularityMargin) <= safeTolerance;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public TransferActionZeroSolution( PlanarArmGeometry geometry, int bendSign, float targetBendRadians, TransferActionZeroWristSide wristSide, Vector2 localToolDirection, Vector2 localWrist, Vector2 localTcp, PlanarJointPose localJointPose, float wristDistance, float tcpRadius, float wristSingularityMargin)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TransferActionZeroSolution` |
| 行号 | `TransferActionZeroProfile.cs:L151-L178` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `PlanarArmGeometry geometry`<br>`int bendSign`<br>`float targetBendRadians`<br>`TransferActionZeroWristSide wristSide`<br>`Vector2 localToolDirection`<br>`Vector2 localWrist`<br>`Vector2 localTcp`<br>`PlanarJointPose localJointPose`<br>`float wristDistance`<br>`float tcpRadius`<br>`float wristSingularityMargin` |
| 主要作用 | [代码事实] 实现 `TransferActionZeroSolution` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Geometry, BendSign, TargetBendRadians, WristSide, WristSideSign, LocalToolDirection, LocalWrist, LocalTcp, LocalJointPose, WristDistance, SignedWristDistance, TcpRadius, WristSingularityMargin` |
| 调用的方法 | [代码事实] `localWrist.Dot` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 151-162 | `public TransferActionZeroSolution( / PlanarArmGeometry geometry, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 163-174 | `Geometry = geometry; / BendSign = bendSign; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 175-178 | `localWrist.Dot(localToolDirection); / TcpRadius = tcpRadius; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public static bool TryResolve( TransferActionZeroProfileValue profile, TransferActionZeroCompatibilityOverride compatibility, out TransferActionZeroSolution solution, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryResolve` |
| 行号 | `TransferActionZeroProfile.cs:L187-L339` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `TransferActionZeroProfileValue profile`<br>`TransferActionZeroCompatibilityOverride compatibility`<br>`out TransferActionZeroSolution solution`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `solution, error` |
| 调用的方法 | [代码事实] `IsFinitePositive, IsFinite, float.IsFinite, profile.LocalToolDirection.LengthSquared, profile.LocalToolDirection.Normalized, Mathf.DegToRad, Mathf.Cos, Mathf.Sqrt, Mathf.Max, Mathf.Abs, toolDirection.Angle, PlanarArmKinematics.Rotate, PlanarArmKinematics.Solve, PlanarArmKinematics.WrapAngle, Mathf.RadToDeg, PlanarArmKinematics.WristPosition, PlanarArmKinematics.Forward, actualWrist.DistanceTo, actualTcp.DistanceTo, localTcp.Length` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateConfiguration@L675, TransferActionZeroProfile.TryResolve@L36` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 由关节角和连杆长度重建 TCP，用于显示或残差校验。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 187-198 | `public static bool TryResolve( / TransferActionZeroProfileValue profile, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 199-210 | `? compatibility.WristSide / : profile.DefaultWristSide; / …` | [代码事实] 检查条件并选择失败或分支路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 211-222 | `wristSide is not ( / TransferActionZeroWristSide.Rear or / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 223-234 | `PlanarArmGeometry geometry = new( / profile.Link1Length, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 235-246 | `Vector2 toolDirection = profile.LocalToolDirection.Normalized(); / float targetBendRadians = Mathf.DegToRad(targetBendDegrees); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 247-256 | `if (!float.IsFinite(wristDistance) \|\| / wristDistance - innerReach <= profile.WristSingularityMargin) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 258-269 | `int wristSideSign = (int)wristSide; / float signedWristDistance = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 270-281 | `geometry, / localTcp, / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 282-290 | `result.PhysicalBendSign != profile.BendSign) / error = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 292-303 | `PlanarJointPose localPose = new( / PlanarArmKinematics.WrapAngle(result.Pose.Theta1), / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 304-306 | `$"target={targetBendDegrees:F4}deg."; / return false;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 308-319 | `Vector2 actualWrist = PlanarArmKinematics.WristPosition( / geometry, / …` | [代码事实] 检查条件并选择失败或分支路径；执行正运动学或残差复核；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 320-323 | `"[ActionZeroProfileMismatch] Resolved local pose disagrees with " + / "the derived wrist or TCP."; / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 325-336 | `solution = new TransferActionZeroSolution( / geometry, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 337-339 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static bool IsFinitePositive(float value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsFinitePositive` |
| 行号 | `TransferActionZeroProfile.cs:L341-L344` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `float value` |
| 主要作用 | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `float.IsFinite` |
| 被谁调用 | [代码事实] `TransferActionZeroResolver.TryResolve@L187` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 341-344 | `private static bool IsFinitePositive(float value) / return float.IsFinite(value) && value > 0f;` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

### `private static bool IsFinite(Vector2 value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsFinite` |
| 行号 | `TransferActionZeroProfile.cs:L346-L349` |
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
| 346-349 | `private static bool IsFinite(Vector2 value) / return float.IsFinite(value.X) && float.IsFinite(value.Y);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

## 10. 运行时调用流程

[代码事实] 调用者通过 `TryResolve()`、`ToValue()`、`CaptureFingerprint()`、`Matches()`、`TransferActionZeroSolution()` 等公开接口取得结果；内部私有方法分解计算和校验。

## 11. 机械或数学含义

[数学解释] Action Zero 不是单个角度常量，而是弯折角、腕点侧别、工具偏置与基座变换共同定义的约束姿态。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [场景事实] `[Export]` 只让值可序列化/可在 Inspector 配置，不保证 NodePath 指向的节点存在或类型正确。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/ActionZero/TransferActionZeroProfile.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
