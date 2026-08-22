# TransferStationNode.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Mask/TransferStationNode.cs`。

## 1. 一句话作用

[代码事实] 把场景中的工位标识、可达机械臂、基座锚点和路径 Marker 暴露给控制器。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Mask/TransferStationNode.cs`。
- [代码事实] 物理行数：31；语法树行数：32。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：场景数据与共享契约层。

## 3. 该文件解决什么问题

[代码事实] 把场景中的工位标识、可达机械臂、基座锚点和路径 Marker 暴露给控制器。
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
| `TransferStationNode` | class | `public, partial` | `Node2D` | 3-31 | [代码事实] Godot 场景节点或 UI 组件。 |

### `TransferStationNode`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferStationNode` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferStationNode.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | `Node2D` |
| partial | 是 |
| Godot 节点类型 | `Node2D`，拥有 2D Transform 与 `_Draw()` 能力 |
| 生命周期 | 覆写 `_Ready()` |
| 主要职责 | [代码事实] Godot 场景节点或 UI 组件。 |
| 创建方式 | [场景事实] 通常由 `.tscn` 实例化，或由脚本运行时创建 |
| 保存运行状态 | [代码事实] 声明 9 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 依赖场景树或 NodePath，宜用 Godot headless/场景契约测试 |

## 6. 继承、组合和引用关系

- [代码事实] `TransferStationNode` 继承或实现 `Node2D`。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`TransferArmCapability`、`TransferStationId`。
- [工程推断] 此文件通过参数、返回值或字段与主控制器协作；组合关系与继承关系需要分开理解。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `StationId` | `TransferStationId` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `StationId`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferStationNode._Ready@L16` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `AccessibleArms` | `TransferArmCapability` | `property` / `public`<br>`[Export(PropertyHint.Flags, "Arm1,Arm2")]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `AccessibleArms`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferStationNode.Supports@L22` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Visual` | `Sprite2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Visual`；改变它会影响场景绑定、规划阈值或显示参数。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlacementOrientation` | `Node2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `PlacementOrientation`；改变它会影响场景绑定、规划阈值或显示参数。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `NameLabel` | `Label` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `NameLabel`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferStationNode._Ready@L16` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1BaseAnchor` | `Marker2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1BaseAnchor`；改变它会影响场景绑定、规划阈值或显示参数。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1HomeTcp` | `Marker2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1HomeTcp`；改变它会影响场景绑定、规划阈值或显示参数。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Arm1InlineStart` | `Marker2D` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Arm1InlineStart`；改变它会影响场景绑定、规划阈值或显示参数。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PlacementGlobalRotation` | `float` | `property` / `public` | `PlacementOrientation?.GlobalRotation ??         Visual?.GlobalRotation ??         GlobalRotation` | [代码事实] 保存场景坐标或计算得到的位置。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 对象实例生命周期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public override void _Ready()` | 16-20 | `public` / instance | `void` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| `public bool Supports(TransferArmId arm)` | 22-25 | `public` / instance | `bool` | [代码事实] 实现 `Supports` 对应的局部计算、状态转换或辅助操作。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-3 | `using Godot; / [GlobalClass]` | [代码事实] 引入本块所需命名空间。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 4-5 | `public partial class TransferStationNode : Node2D` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 6-6 | `[Export] public TransferStationId StationId { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 7-7 | `[Export(PropertyHint.Flags, "Arm1,Arm2")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 8-8 | `public TransferArmCapability AccessibleArms { get; set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 9-9 | `[Export] public Sprite2D Visual { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 10-10 | `[Export] public Node2D PlacementOrientation { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 11-11 | `[Export] public Label NameLabel { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 12-12 | `[Export] public Marker2D Arm1BaseAnchor { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 13-13 | `[Export] public Marker2D Arm1HomeTcp { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 14-15 | `[Export] public Marker2D Arm1InlineStart { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 27-31 | `public float PlacementGlobalRotation => / PlacementOrientation?.GlobalRotation ?? / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `public override void _Ready()`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Ready` |
| 行号 | `TransferStationNode.cs:L16-L20` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `NameLabel.Text` |
| 调用的方法 | [代码事实] `StationId.ToString` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 16-20 | `public override void _Ready() / if (NameLabel != null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `public bool Supports(TransferArmId arm)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Supports` |
| 行号 | `TransferStationNode.cs:L22-L25` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferArmId arm` |
| 主要作用 | [代码事实] 实现 `Supports` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `TransferArmCapabilityRules.Supports` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.ValidateRouteLeg@L964, TransferMaskHeadlessSmoke.ValidateIdleArm1ActionZero@L734, TransferStationNode.Supports@L22` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 22-25 | `public bool Supports(TransferArmId arm) / return TransferArmCapabilityRules.Supports(AccessibleArms, arm);` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

## 10. 运行时调用流程

[代码事实] 场景树调用 `_Ready()`；这些入口再调用文件内的规划、采样、校验或显示方法。

## 11. 机械或数学含义

[工程推断] 本文件主要承担数据或显示职责，不定义新的机械模型。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [场景事实] `[Export]` 只让值可序列化/可在 Inspector 配置，不保证 NodePath 指向的节点存在或类型正确。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Mask/TransferStationNode.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
