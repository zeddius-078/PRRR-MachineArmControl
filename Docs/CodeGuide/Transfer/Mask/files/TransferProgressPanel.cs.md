# TransferProgressPanel.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Mask/TransferProgressPanel.cs`。

## 1. 一句话作用

[代码事实] 把控制器发布的进度快照映射到工位列表、阶段标题和进度条。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Mask/TransferProgressPanel.cs`。
- [代码事实] 物理行数：180；语法树行数：181。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：状态呈现层。

## 3. 该文件解决什么问题

[代码事实] 把控制器发布的进度快照映射到工位列表、阶段标题和进度条。
[工程推断] 它把共享含义从主控制器中分离出来，减少路由、UI 与规划代码对同一概念的重复定义。

## 4. using 与命名空间

- [代码事实] 显式命名空间：`(global)`。
- [代码事实] 文件没有 `namespace` 声明，因此类型位于 C# 全局命名空间；不能依据目录名虚构命名空间。

| 行 | using | 用途 | 静态检查 |
|---:|---|---|---|
| 1 | `using Godot;` | [代码事实] 使用 Godot 节点、Resource、Vector2、Mathf、Signal 和场景 API。 | 语法文本中检测到相关标识符 |
| 2 | `using System.Collections.Generic;` | [代码事实] 使用 List、Dictionary、HashSet 等泛型集合。 | 语法文本中检测到相关标识符 |

## 5. 定义的类型

| 类型 | 种类 | 修饰符 | 基类/接口 | 行号 | 主要职责 |
|---|---|---|---|---:|---|
| `TransferProgressPanel` | class | `public, partial` | `Control` | 4-180 | [代码事实] Godot 场景节点或 UI 组件。 |

### `TransferProgressPanel`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferProgressPanel` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferProgressPanel.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | `Control` |
| partial | 是 |
| Godot 节点类型 | `Control`，参与 Godot UI 布局 |
| 生命周期 | 覆写 `_Ready()` |
| 主要职责 | [代码事实] Godot 场景节点或 UI 组件。 |
| 创建方式 | [场景事实] 通常由 `.tscn` 实例化，或由脚本运行时创建 |
| 保存运行状态 | [代码事实] 声明 14 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 依赖场景树或 NodePath，宜用 Godot headless/场景契约测试 |

## 6. 继承、组合和引用关系

- [代码事实] `TransferProgressPanel` 继承或实现 `Control`。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`TransferMaskDemoController`、`TransferRouteDefinition`。
- [工程推断] UI 组件接收快照或节点引用，只呈现控制器状态，不拥有搬运状态机。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `Controller` | `TransferMaskDemoController` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Controller`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferProgressPanel._Ready@L23, TransferProgressPanel._ExitTree@L38, TransferProgressPanel.ValidateBindings@L45, TransferProgressPanel.PopulateRoutes@L60, TransferProgressPanel.…` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `RouteSelector` | `OptionButton` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `RouteSelector`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferProgressPanel.ValidateBindings@L45, TransferProgressPanel.PopulateRoutes@L60, TransferProgressPanel.WireControls@L76, TransferProgressPanel.OnProgressChanged@L90` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PhaseLabel` | `Label` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `PhaseLabel`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferProgressPanel.ValidateBindings@L45, TransferProgressPanel.OnProgressChanged@L90` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ActiveArmLabel` | `Label` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `ActiveArmLabel`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferProgressPanel.ValidateBindings@L45, TransferProgressPanel.OnProgressChanged@L90` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `DiagnosticLabel` | `Label` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `DiagnosticLabel`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferProgressPanel.ValidateBindings@L45, TransferProgressPanel.OnProgressChanged@L90` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `RunNextButton` | `Button` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `RunNextButton`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferProgressPanel.ValidateBindings@L45, TransferProgressPanel.WireControls@L76, TransferProgressPanel.OnProgressChanged@L90` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PauseButton` | `Button` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `PauseButton`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferProgressPanel.ValidateBindings@L45, TransferProgressPanel.WireControls@L76, TransferProgressPanel.OnProgressChanged@L90` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ResetButton` | `Button` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `ResetButton`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferProgressPanel.ValidateBindings@L45, TransferProgressPanel.WireControls@L76` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ContinuousButton` | `CheckButton` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `ContinuousButton`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferProgressPanel.ValidateBindings@L45, TransferProgressPanel.WireControls@L76, TransferProgressPanel.OnProgressChanged@L90` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ProgressItems` | `VBoxContainer` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `ProgressItems`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferProgressPanel.ValidateBindings@L45, TransferProgressPanel.RebuildItems@L133` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ProgressItemScene` | `PackedScene` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `ProgressItemScene`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferProgressPanel.ValidateBindings@L45, TransferProgressPanel.RebuildItems@L133` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `_items` | `List<StationProgressItem>` | `field` / `private` | `new()` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferProgressPanel.OnProgressChanged@L90, TransferProgressPanel.RebuildItems@L133` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_displayedRoute` | `TransferRouteDefinition` | `field` / `private` | 未显式初始化 | [代码事实] 缓存当前工位或路线状态，供拓扑推进与 UI 查询。 | `TransferProgressPanel.OnProgressChanged@L90, TransferProgressPanel.RebuildItems@L133` | `TransferProgressPanel.RebuildItems@L133` | 节点或对象实例运行期 |
| `_subscribed` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferProgressPanel._Ready@L23, TransferProgressPanel._ExitTree@L38` | `TransferProgressPanel._Ready@L23, TransferProgressPanel._ExitTree@L38` | 节点或对象实例运行期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public override void _Ready()` | 23-36 | `public` / instance | `void` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| `public override void _ExitTree()` | 38-43 | `public` / instance | `void` | [代码事实] 实现 `_ExitTree` 对应的局部计算、状态转换或辅助操作。 |
| `private bool ValidateBindings()` | 45-58 | `private` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private void PopulateRoutes()` | 60-74 | `private` / instance | `void` | [代码事实] 实现 `PopulateRoutes` 对应的局部计算、状态转换或辅助操作。 |
| `private void WireControls()` | 76-83 | `private` / instance | `void` | [代码事实] 实现 `WireControls` 对应的局部计算、状态转换或辅助操作。 |
| `private void OnRouteSelected(long index)` | 85-88 | `private` / instance | `void` | [代码事实] 响应 Signal、按钮或状态变化回调并更新控制状态。 |
| `private void OnProgressChanged(TransferProgressSnapshot snapshot)` | 90-131 | `private` / instance | `void` | [代码事实] 响应 Signal、按钮或状态变化回调并更新控制状态。 |
| `private void RebuildItems(TransferRouteDefinition route)` | 133-150 | `private` / instance | `void` | [代码事实] 实现 `RebuildItems` 对应的局部计算、状态转换或辅助操作。 |
| `private static string PathPhaseName(TransferPathPhase phase)` | 152-157 | `private` / static | `string` | [代码事实] 实现 `PathPhaseName` 对应的局部计算、状态转换或辅助操作。 |
| `private static string FormatWristSide( TransferWristSideSnapshot snapshot)` | 159-179 | `private` / static | `string` | [代码事实] 实现 `FormatWristSide` 对应的局部计算、状态转换或辅助操作。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-4 | `using Godot; / using System.Collections.Generic; / …` | [代码事实] 引入本块所需命名空间。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 5-6 | `public partial class TransferProgressPanel : Control` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 7-7 | `[Export] public TransferMaskDemoController Controller { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 8-8 | `[Export] public OptionButton RouteSelector { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 9-9 | `[Export] public Label PhaseLabel { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 10-10 | `[Export] public Label ActiveArmLabel { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 11-11 | `[Export] public Label DiagnosticLabel { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 12-12 | `[Export] public Button RunNextButton { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 13-13 | `[Export] public Button PauseButton { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 14-14 | `[Export] public Button ResetButton { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 15-15 | `[Export] public CheckButton ContinuousButton { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 16-16 | `[Export] public VBoxContainer ProgressItems { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 17-18 | `[Export] public PackedScene ProgressItemScene { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 19-19 | `private readonly List<StationProgressItem> _items = new();` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 20-20 | `private TransferRouteDefinition _displayedRoute;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 21-22 | `private bool _subscribed;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public override void _Ready()`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Ready` |
| 行号 | `TransferProgressPanel.cs:L23-L36` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Controller.ProgressChanged, _subscribed` |
| 调用的方法 | [代码事实] `ValidateBindings, GD.PrintErr, SetProcess, PopulateRoutes, WireControls` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 23-30 | `public override void _Ready() / if (!ValidateBindings()) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 32-36 | `PopulateRoutes(); / WireControls(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public override void _ExitTree()`

| 项目 | 内容 |
|---|---|
| 方法名 | `_ExitTree` |
| 行号 | `TransferProgressPanel.cs:L38-L43` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `_ExitTree` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Controller.ProgressChanged, _subscribed` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 38-43 | `public override void _ExitTree() / if (_subscribed && Controller != null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private bool ValidateBindings()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateBindings` |
| 行号 | `TransferProgressPanel.cs:L45-L58` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | 无 |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferProgressPanel._Ready@L23` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 45-56 | `private bool ValidateBindings() / return Controller != null && / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 57-58 | `ProgressItemScene != null;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void PopulateRoutes()`

| 项目 | 内容 |
|---|---|
| 方法名 | `PopulateRoutes` |
| 行号 | `TransferProgressPanel.cs:L60-L74` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `PopulateRoutes` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `i` |
| 调用的方法 | [代码事实] `RouteSelector.Clear, RouteSelector.AddItem, RouteSelector.Select` |
| 被谁调用 | [代码事实] `TransferProgressPanel._Ready@L23` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 60-67 | `private void PopulateRoutes() / RouteSelector.Clear(); / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 69-74 | `if (Controller.SelectedRouteIndex >= 0 && / Controller.SelectedRouteIndex < RouteSelector.ItemCount) / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void WireControls()`

| 项目 | 内容 |
|---|---|
| 方法名 | `WireControls` |
| 行号 | `TransferProgressPanel.cs:L76-L83` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `WireControls` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `RouteSelector.ItemSelected, RunNextButton.Pressed, PauseButton.Pressed, ResetButton.Pressed, ContinuousButton.Toggled` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferProgressPanel._Ready@L23` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 76-83 | `private void WireControls() / RouteSelector.ItemSelected += OnRouteSelected; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void OnRouteSelected(long index)`

| 项目 | 内容 |
|---|---|
| 方法名 | `OnRouteSelected` |
| 行号 | `TransferProgressPanel.cs:L85-L88` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `long index` |
| 主要作用 | [代码事实] 响应 Signal、按钮或状态变化回调并更新控制状态。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Controller.SelectRoute` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 85-88 | `private void OnRouteSelected(long index) / Controller.SelectRoute((int)index);` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void OnProgressChanged(TransferProgressSnapshot snapshot)`

| 项目 | 内容 |
|---|---|
| 方法名 | `OnProgressChanged` |
| 行号 | `TransferProgressPanel.cs:L90-L131` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `TransferProgressSnapshot snapshot` |
| 主要作用 | [代码事实] 响应 Signal、按钮或状态变化回调并更新控制状态。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `PhaseLabel.Text, ActiveArmLabel.Text, DiagnosticLabel.Text, DiagnosticLabel.Visible, RunNextButton.Disabled, PauseButton.Disabled, PauseButton.Text, i` |
| 调用的方法 | [代码事实] `RebuildItems, _items[i].SetData, snapshot.Route.PhaseForTargetStep, PathPhaseName, FormatWristSide, string.IsNullOrWhiteSpace, ContinuousButton.SetPressedNoSignal, RouteSelector.Select` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 90-93 | `private void OnProgressChanged(TransferProgressSnapshot snapshot) / if (snapshot?.Route == null) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 95-106 | `if (_displayedRoute != snapshot.Route \|\| _items.Count != snapshot.Route.Steps.Count) / RebuildItems(snapshot.Route); / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 107-110 | `snapshot.Route.PhaseForTargetStep(i), / state, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 112-118 | `PhaseLabel.Text = $"Path: {PathPhaseName(snapshot.PathPhase)} \| Motion: {snapshot.ExecutionPhase}"; / ActiveArmLabel.Text = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 120-123 | `RunNextButton.Disabled = !snapshot.CanRun \|\| snapshot.ExecutionPhase != TransferExecutionPhase.Idle; / PauseButton.Disabled = snapshot.ExecutionPhase…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 125-131 | `int routeIndex = Controller.SelectedRouteIndex; / if (routeIndex >= 0 && routeIndex < RouteSelector.ItemCount && / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void RebuildItems(TransferRouteDefinition route)`

| 项目 | 内容 |
|---|---|
| 方法名 | `RebuildItems` |
| 行号 | `TransferProgressPanel.cs:L133-L150` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `TransferRouteDefinition route` |
| 主要作用 | [代码事实] 实现 `RebuildItems` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_displayedRoute, i` |
| 调用的方法 | [代码事实] `ProgressItems.RemoveChild, item.QueueFree, _items.Clear, ProgressItemScene.Instantiate<StationProgressItem>, ProgressItems.AddChild, _items.Add` |
| 被谁调用 | [代码事实] `TransferProgressPanel.OnProgressChanged@L90` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 133-140 | `private void RebuildItems(TransferRouteDefinition route) / foreach (StationProgressItem item in _items) / …` | [代码事实] 遍历候选、采样或场景集合；结束节点或 headless 进程。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 142-147 | `for (int i = 0; i < route.Steps.Count; i++) / StationProgressItem item = ProgressItemScene.Instantiate<StationProgressItem>(); / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 149-150 | `_displayedRoute = route;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static string PathPhaseName(TransferPathPhase phase)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PathPhaseName` |
| 行号 | `TransferProgressPanel.cs:L152-L157` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `string` |
| 参数 | `TransferPathPhase phase` |
| 主要作用 | [代码事实] 实现 `PathPhaseName` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferProgressPanel.OnProgressChanged@L90` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 152-157 | `private static string PathPhaseName(TransferPathPhase phase) => phase switch / TransferPathPhase.Inbound => "Inbound", / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static string FormatWristSide( TransferWristSideSnapshot snapshot)`

| 项目 | 内容 |
|---|---|
| 方法名 | `FormatWristSide` |
| 行号 | `TransferProgressPanel.cs:L159-L179` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `string` |
| 参数 | `TransferWristSideSnapshot snapshot` |
| 主要作用 | [代码事实] 实现 `FormatWristSide` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferProgressPanel.OnProgressChanged@L90` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 159-163 | `private static string FormatWristSide( / TransferWristSideSnapshot snapshot) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 165-176 | `string sign = snapshot.SideSign switch / < 0 => "-1", / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 177-179 | `$"s_w={snapshot.SignedWristDistance:+0.00;-0.00;0.00}px" + / marker;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

## 10. 运行时调用流程

[代码事实] 场景树调用 `_Ready()`；这些入口再调用文件内的规划、采样、校验或显示方法。

## 11. 机械或数学含义

[工程推断] 本文件主要承担数据或显示职责，不定义新的机械模型。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [场景事实] `[Export]` 只让值可序列化/可在 Inspector 配置，不保证 NodePath 指向的节点存在或类型正确。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Mask/TransferProgressPanel.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
