# StationProgressItem.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Mask/StationProgressItem.cs`。

## 1. 一句话作用

[代码事实] 绘制单个工位的进度圆环、完成标记和阶段文本。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Mask/StationProgressItem.cs`。
- [代码事实] 物理行数：102；语法树行数：103。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：状态呈现层。

## 3. 该文件解决什么问题

[代码事实] 绘制单个工位的进度圆环、完成标记和阶段文本。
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
| `StationProgressItem` | class | `public, partial` | `Control` | 3-102 | [代码事实] Godot 场景节点或 UI 组件。 |

### `StationProgressItem`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `StationProgressItem` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/StationProgressItem.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | `Control` |
| partial | 是 |
| Godot 节点类型 | `Control`，参与 Godot UI 布局 |
| 生命周期 | 覆写 `_Draw()` |
| 主要职责 | [代码事实] Godot 场景节点或 UI 组件。 |
| 创建方式 | [场景事实] 通常由 `.tscn` 实例化，或由脚本运行时创建 |
| 保存运行状态 | [代码事实] 声明 6 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 依赖场景树或 NodePath，宜用 Godot headless/场景契约测试 |

## 6. 继承、组合和引用关系

- [代码事实] `StationProgressItem` 继承或实现 `Control`。
- [代码事实] 未检测到明显的项目类型字段持有关系；基础类型或 Godot 节点引用仍见成员表。
- [代码事实] 方法中显式创建：`Vector2`。
- [工程推断] UI 组件接收快照或节点引用，只呈现控制器状态，不拥有搬运状态机。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `ThemeType` | `StringName` | `field` / `private` | `"StationProgressItem"` | [代码事实] 保存 `ThemeType` 对应的配置、结构化结果或运行数据。 | `StationProgressItem._Draw@L35, StationProgressItem.DrawCheck@L74` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `StationLabel` | `Label` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `StationLabel`；改变它会影响场景绑定、规划阈值或显示参数。 | `StationProgressItem.SetData@L15` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PhaseLabel` | `Label` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `PhaseLabel`；改变它会影响场景绑定、规划阈值或显示参数。 | `StationProgressItem.SetData@L15` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `StateLabel` | `Label` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `StateLabel`；改变它会影响场景绑定、规划阈值或显示参数。 | `StationProgressItem.SetData@L15` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `_state` | `StationProgressState` | `field` / `private` | 未显式初始化 | [代码事实] 保存当前状态机阶段，决定每帧执行哪个分支。 | `StationProgressItem.SetData@L15, StationProgressItem._Draw@L35` | `StationProgressItem.SetData@L15` | 节点或对象实例运行期 |
| `_progress` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `StationProgressItem.SetData@L15, StationProgressItem._Draw@L35` | `StationProgressItem.SetData@L15` | 节点或对象实例运行期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public void SetData( int stepIndex, TransferStationId station, TransferPathPhase phase, StationProgressState state, float progress)` | 15-33 | `public` / instance | `void` | [代码事实] 更新配置或运行状态，并同步必要的派生显示/缓存。 |
| `public override void _Draw()` | 35-72 | `public` / instance | `void` | [代码事实] 依据当前状态绘制路径、进度或诊断图形。 |
| `private void DrawCheck(Vector2 center, float radius, Color color)` | 74-86 | `private` / instance | `void` | [代码事实] 把当前几何或状态绘制到 Canvas。 |
| `private static string PhaseName(TransferPathPhase phase)` | 88-93 | `private` / static | `string` | [代码事实] 实现 `PhaseName` 对应的局部计算、状态转换或辅助操作。 |
| `private static string StateName(StationProgressState state)` | 95-101 | `private` / static | `string` | [代码事实] 实现 `StateName` 对应的局部计算、状态转换或辅助操作。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-3 | `using Godot; / [GlobalClass]` | [代码事实] 引入本块所需命名空间。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 4-5 | `public partial class StationProgressItem : Control` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 6-7 | `private static readonly StringName ThemeType = "StationProgressItem";` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 8-8 | `[Export] public Label StationLabel { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 9-9 | `[Export] public Label PhaseLabel { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 10-11 | `[Export] public Label StateLabel { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 12-12 | `private StationProgressState _state;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 13-14 | `private float _progress;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public void SetData( int stepIndex, TransferStationId station, TransferPathPhase phase, StationProgressState state, float progress)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SetData` |
| 行号 | `StationProgressItem.cs:L15-L33` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `int stepIndex`<br>`TransferStationId station`<br>`TransferPathPhase phase`<br>`StationProgressState state`<br>`float progress` |
| 主要作用 | [代码事实] 更新配置或运行状态，并同步必要的派生显示/缓存。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `_state, _progress, StationLabel.Text, PhaseLabel.Text, StateLabel.Text` |
| 调用的方法 | [代码事实] `Mathf.Clamp, PhaseName, StateName, QueueRedraw` |
| 被谁调用 | [代码事实] `TransferProgressPanel.OnProgressChanged@L90` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 15-23 | `public void SetData( / int stepIndex, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 25-30 | `if (StationLabel != null) / StationLabel.Text = $"{stepIndex + 1:D2} {station}"; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 32-33 | `QueueRedraw();` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public override void _Draw()`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Draw` |
| 行号 | `StationProgressItem.cs:L35-L72` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 依据当前状态绘制路径、进度或诊断图形。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `GetThemeConstant, Mathf.Max, Mathf.DegToRad, GetThemeColor, DrawArc, DrawCircle, DrawCheck` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 35-43 | `public override void _Draw() / float centerX = GetThemeConstant("indicator_center_x", ThemeType); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 45-48 | `Color neutral = GetThemeColor("neutral_color", ThemeType); / Color active = GetThemeColor("in_progress_color", ThemeType); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 50-55 | `switch (_state) / case StationProgressState.InProgress: / …` | [代码事实] 按枚举/阶段分派处理逻辑。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 57-66 | `case StationProgressState.Completed: / case StationProgressState.Dwelling: / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 68-72 | `default: / DrawArc(center, radius, 0f, Mathf.Tau, arcPoints, neutral, width, true); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void DrawCheck(Vector2 center, float radius, Color color)`

| 项目 | 内容 |
|---|---|
| 方法名 | `DrawCheck` |
| 行号 | `StationProgressItem.cs:L74-L86` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `Vector2 center`<br>`float radius`<br>`Color color` |
| 主要作用 | [代码事实] 把当前几何或状态绘制到 Canvas。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `GetThemeConstant, DrawLine` |
| 被谁调用 | [代码事实] `StationProgressItem._Draw@L35` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 74-85 | `private void DrawCheck(Vector2 center, float radius, Color color) / float spanPercent = GetThemeConstant("check_span_percent", ThemeType); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 86-86 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static string PhaseName(TransferPathPhase phase)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PhaseName` |
| 行号 | `StationProgressItem.cs:L88-L93` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `string` |
| 参数 | `TransferPathPhase phase` |
| 主要作用 | [代码事实] 实现 `PhaseName` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `StationProgressItem.SetData@L15` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 88-93 | `private static string PhaseName(TransferPathPhase phase) => phase switch / TransferPathPhase.Inbound => "Inbound", / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static string StateName(StationProgressState state)`

| 项目 | 内容 |
|---|---|
| 方法名 | `StateName` |
| 行号 | `StationProgressItem.cs:L95-L101` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `string` |
| 参数 | `StationProgressState state` |
| 主要作用 | [代码事实] 实现 `StateName` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `StationProgressItem.SetData@L15` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 95-101 | `private static string StateName(StationProgressState state) => state switch / StationProgressState.InProgress => "Transferring", / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

## 10. 运行时调用流程

[代码事实] 场景树调用 `_Draw()`；这些入口再调用文件内的规划、采样、校验或显示方法。

## 11. 机械或数学含义

[数学解释] 文件中的 `Vector2` 采用 Godot 2D 全局/局部坐标；角度在 API 内通常用弧度，面向 UI/日志时才转为度。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [场景事实] `[Export]` 只让值可序列化/可在 Inspector 配置，不保证 NodePath 指向的节点存在或类型正确。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Mask/StationProgressItem.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
