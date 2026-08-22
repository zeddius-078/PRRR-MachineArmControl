# TransferRouteDefinition.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Mask/TransferRouteDefinition.cs`。

## 1. 一句话作用

[代码事实] 保存可在 Inspector 中配置的搬运路线及其拓扑类型。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Mask/TransferRouteDefinition.cs`。
- [代码事实] 物理行数：71；语法树行数：72。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：场景数据与共享契约层。

## 3. 该文件解决什么问题

[代码事实] 保存可在 Inspector 中配置的搬运路线及其拓扑类型。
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
| `TransferRouteDefinition` | class | `public, partial` | `Resource` | 4-71 | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |

### `TransferRouteDefinition`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferRouteDefinition` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferRouteDefinition.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | `Resource` |
| partial | 是 |
| Godot 节点类型 | `Resource`，可保存为 `.tres` 并由 Inspector 配置 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| 创建方式 | [场景事实] 可由 `.tres` 或 Inspector 创建/引用 |
| 保存运行状态 | [代码事实] 声明 3 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

## 6. 继承、组合和引用关系

- [代码事实] `TransferRouteDefinition` 继承或实现 `Resource`。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`Godot.Collections.Array<TransferRouteStep>`、`TransferRouteKind`。
- [代码事实] 方法中显式创建：`TransferRouteStepValue`。
- [工程推断] 此文件通过参数、返回值或字段与主控制器协作；组合关系与继承关系需要分开理解。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `DisplayName` | `string` | `property` / `public`<br>`[Export]` | `string.Empty` | [代码事实] 由 Godot Inspector 配置的 `DisplayName`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferRouteDefinition.TryValidate@L11` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `RouteKind` | `TransferRouteKind` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `RouteKind`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferRouteDefinition.TryValidate@L11, TransferRouteDefinition.PhaseForTargetStep@L46` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Steps` | `Godot.Collections.Array<TransferRouteStep>` | `property` / `public`<br>`[Export]` | `new()` | [代码事实] 由 Godot Inspector 配置的 `Steps`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferRouteDefinition.TryValidate@L11, TransferRouteDefinition.ToValues@L54` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public bool TryValidate(out string error)` | 11-39 | `public` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `public int FindTurnaroundStepIndex()` | 41-44 | `public` / instance | `int` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| `public TransferPathPhase PhaseForTargetStep(int targetStepIndex)` | 46-52 | `public` / instance | `TransferPathPhase` | [代码事实] 实现 `PhaseForTargetStep` 对应的局部计算、状态转换或辅助操作。 |
| `private List<TransferRouteStepValue> ToValues()` | 54-70 | `private` / instance | `List<TransferRouteStepValue>` | [代码事实] 在坐标、角度或表示形式之间转换。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-4 | `using Godot; / using System.Collections.Generic; / …` | [代码事实] 引入本块所需命名空间。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 5-6 | `public partial class TransferRouteDefinition : Resource` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 7-7 | `[Export] public string DisplayName { get; set; } = string.Empty;` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 8-8 | `[Export] public TransferRouteKind RouteKind { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 9-10 | `[Export] public Godot.Collections.Array<TransferRouteStep> Steps { get; set; } = new();` | [代码事实] 暴露 Inspector 配置/节点绑定；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public bool TryValidate(out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryValidate` |
| 行号 | `TransferRouteDefinition.cs:L11-L39` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `error, i` |
| 调用的方法 | [代码事实] `values.Add, TransferMaskRouteRules.TryValidate` |
| 被谁调用 | [代码事实] `TransferArm2ActionZeroCalibration.TryCreate@L30, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.ValidateArm2ActionZeroPose@L3048, TransferMaskDemoController.TryBuildArm1StationPath@L3350, TransferMaskHeadlessSmoke.ValidateInitialArm2ActionZero@L611, TransferMaskHeadlessSmoke.ValidateIdleArm1ActionZero@L734, TransferRouteDefinition.TryValidate@L11` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 11-17 | `public bool TryValidate(out string error) / if (Steps == null \|\| Steps.Count < 2) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 19-30 | `List<TransferRouteStepValue> values = new(Steps.Count); / for (int i = 0; i < Steps.Count; i++) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 31-39 | `step.PhaseMarker)); / return TransferMaskRouteRules.TryValidate( / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public int FindTurnaroundStepIndex()`

| 项目 | 内容 |
|---|---|
| 方法名 | `FindTurnaroundStepIndex` |
| 行号 | `TransferRouteDefinition.cs:L41-L44` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `int` |
| 参数 | 无 |
| 主要作用 | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `int` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `TransferMaskRouteRules.FindTurnaroundStepIndex, ToValues` |
| 被谁调用 | [代码事实] `TransferMaskRouteRules.PhaseForTargetStep@L201, TransferRouteDefinition.FindTurnaroundStepIndex@L41` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 41-44 | `public int FindTurnaroundStepIndex() / return TransferMaskRouteRules.FindTurnaroundStepIndex(ToValues());` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public TransferPathPhase PhaseForTargetStep(int targetStepIndex)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PhaseForTargetStep` |
| 行号 | `TransferRouteDefinition.cs:L46-L52` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `TransferPathPhase` |
| 参数 | `int targetStepIndex` |
| 主要作用 | [代码事实] 实现 `PhaseForTargetStep` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `TransferPathPhase` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `TransferMaskRouteRules.PhaseForTargetStep, ToValues` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.SelectRoute@L394, TransferMaskDemoController.ResetDemo@L503, TransferMaskDemoController.StartNextTransfer@L1691, TransferMaskDemoController.ResetProgressForNextCycle@L2695, TransferProgressPanel.OnProgressChanged@L90, TransferRouteDefinition.PhaseForTargetStep@L46` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 46-52 | `public TransferPathPhase PhaseForTargetStep(int targetStepIndex) / return TransferMaskRouteRules.PhaseForTargetStep( / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private List<TransferRouteStepValue> ToValues()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ToValues` |
| 行号 | `TransferRouteDefinition.cs:L54-L70` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `List<TransferRouteStepValue>` |
| 参数 | 无 |
| 主要作用 | [代码事实] 在坐标、角度或表示形式之间转换。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `List<TransferRouteStepValue>` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `values.Add` |
| 被谁调用 | [代码事实] `TransferRouteDefinition.FindTurnaroundStepIndex@L41, TransferRouteDefinition.PhaseForTargetStep@L46` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 54-58 | `private List<TransferRouteStepValue> ToValues() / List<TransferRouteStepValue> values = new(Steps?.Count ?? 0); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 60-70 | `foreach (TransferRouteStep step in Steps) / if (step == null) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

## 10. 运行时调用流程

[代码事实] 调用者通过 `TryValidate()`、`FindTurnaroundStepIndex()`、`PhaseForTargetStep()` 等公开接口取得结果；内部私有方法分解计算和校验。

## 11. 机械或数学含义

[工程推断] 本文件主要承担数据或显示职责，不定义新的机械模型。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [场景事实] `[Export]` 只让值可序列化/可在 Inspector 配置，不保证 NodePath 指向的节点存在或类型正确。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Mask/TransferRouteDefinition.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
