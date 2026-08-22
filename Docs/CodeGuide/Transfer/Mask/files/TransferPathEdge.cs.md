# TransferPathEdge.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Mask/TransferPathEdge.cs`。

## 1. 一句话作用

[代码事实] 声明两工位之间允许的机械臂、方向和场景连线。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Mask/TransferPathEdge.cs`。
- [代码事实] 物理行数：57；语法树行数：58。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：运动规划、运动学或约束层。

## 3. 该文件解决什么问题

[代码事实] 声明两工位之间允许的机械臂、方向和场景连线。
[工程推断] 它把几何意图固化为可验证、可按弧长采样的路径对象，避免控制器逐帧临时拼接几何。

## 4. using 与命名空间

- [代码事实] 显式命名空间：`(global)`。
- [代码事实] 文件没有 `namespace` 声明，因此类型位于 C# 全局命名空间；不能依据目录名虚构命名空间。

| 行 | using | 用途 | 静态检查 |
|---:|---|---|---|
| 1 | `using Godot;` | [代码事实] 使用 Godot 节点、Resource、Vector2、Mathf、Signal 和场景 API。 | 语法文本中检测到相关标识符 |

## 5. 定义的类型

| 类型 | 种类 | 修饰符 | 基类/接口 | 行号 | 主要职责 |
|---|---|---|---|---:|---|
| `TransferPathEdge` | class | `public, partial` | `Path2D` | 3-57 | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |

### `TransferPathEdge`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferPathEdge` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferPathEdge.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | `Path2D` |
| partial | 是 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 5 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 是，包含几何、插值、运动学或约束计算 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

## 6. 继承、组合和引用关系

- [代码事实] `TransferPathEdge` 继承或实现 `Path2D`。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`TransferArmId`、`TransferStationId`。
- [工程推断] 路径对象组合几何段、累计弧长和关节采样；规划器创建它，控制器只按进度读取。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `FromStation` | `TransferStationId` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `FromStation`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferPathEdge.TryMatch@L11` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ToStation` | `TransferStationId` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `ToStation`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferPathEdge.TryMatch@L11` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ExecutingArm` | `TransferArmId` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `ExecutingArm`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferPathEdge.TryMatch@L11` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `Bidirectional` | `bool` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Bidirectional`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferPathEdge.TryMatch@L11` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `BakedLength` | `float` | `property` / `public` | `Curve?.GetBakedLength() ?? 0f` | [代码事实] 保存 `BakedLength` 对应的配置、结构化结果或运行数据。 | `TransferPathEdge.SampleGlobal@L30, TransferPathEdge.TangentGlobal@L42` | [待确认] 静态扫描未定位 | 对象实例生命周期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public bool TryMatch( TransferStationId from, TransferStationId to, TransferArmId arm, out bool reverse)` | 11-26 | `public` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `public Vector2 SampleGlobal(float normalizedT, bool reverse)` | 30-40 | `public` / instance | `Vector2` | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| `public Vector2 TangentGlobal(float normalizedT, bool reverse, float sampleDistance)` | 42-56 | `public` / instance | `Vector2` | [代码事实] 实现 `TangentGlobal` 对应的局部计算、状态转换或辅助操作。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-3 | `using Godot; / [GlobalClass]` | [代码事实] 引入本块所需命名空间。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 4-5 | `public partial class TransferPathEdge : Path2D` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 6-6 | `[Export] public TransferStationId FromStation { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 7-7 | `[Export] public TransferStationId ToStation { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 8-8 | `[Export] public TransferArmId ExecutingArm { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 9-10 | `[Export] public bool Bidirectional { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 28-29 | `public float BakedLength => Curve?.GetBakedLength() ?? 0f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public bool TryMatch( TransferStationId from, TransferStationId to, TransferArmId arm, out bool reverse)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryMatch` |
| 行号 | `TransferPathEdge.cs:L11-L26` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferStationId from`<br>`TransferStationId to`<br>`TransferArmId arm`<br>`out bool reverse` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `TransferPathEdgeRules.TryMatch` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.FindEdge@L2725, TransferPathEdge.TryMatch@L11` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 11-22 | `public bool TryMatch( / TransferStationId from, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 23-26 | `to, / arm, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public Vector2 SampleGlobal(float normalizedT, bool reverse)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SampleGlobal` |
| 行号 | `TransferPathEdge.cs:L30-L40` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `Vector2` |
| 参数 | `float normalizedT`<br>`bool reverse` |
| 主要作用 | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `t` |
| 调用的方法 | [代码事实] `Mathf.Clamp, ToGlobal, Curve.SampleBaked` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateRouteLeg@L964, TransferMaskDemoController.ValidatePathSamples@L1524, TransferMaskDemoController.ApplyEdgePose@L3100, TransferPathEdge.TangentGlobal@L42` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 30-33 | `public Vector2 SampleGlobal(float normalizedT, bool reverse) / if (Curve == null) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 35-37 | `float t = Mathf.Clamp(normalizedT, 0f, 1f); / if (reverse) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 39-40 | `return ToGlobal(Curve.SampleBaked(BakedLength * t, true));` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `public Vector2 TangentGlobal(float normalizedT, bool reverse, float sampleDistance)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TangentGlobal` |
| 行号 | `TransferPathEdge.cs:L42-L56` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `Vector2` |
| 参数 | `float normalizedT`<br>`bool reverse`<br>`float sampleDistance` |
| 主要作用 | [代码事实] 实现 `TangentGlobal` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Clamp, SampleGlobal, tangent.LengthSquared, tangent.Normalized` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidatePathSamples@L1524, TransferMaskDemoController.ValidateArm2RadialTangents@L1619, TransferMaskDemoController.ApplyEdgePose@L3100` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 42-46 | `public Vector2 TangentGlobal(float normalizedT, bool reverse, float sampleDistance) / float length = BakedLength; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 48-53 | `float offset = Mathf.Clamp(sampleDistance / length, 0.0001f, 0.25f); / float before = Mathf.Clamp(normalizedT - offset, 0f, 1f); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 55-56 | `return tangent.Normalized();` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

## 10. 运行时调用流程

[代码事实] 调用者通过 `TryMatch()`、`SampleGlobal()`、`TangentGlobal()` 等公开接口取得结果；内部私有方法分解计算和校验。

## 11. 机械或数学含义

[数学解释] 文件中的 `Vector2` 采用 Godot 2D 全局/局部坐标；角度在 API 内通常用弧度，面向 UI/日志时才转为度。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [场景事实] `[Export]` 只让值可序列化/可在 Inspector 配置，不保证 NodePath 指向的节点存在或类型正确。
- [场景事实] `GlobalPosition` 受父节点 Transform 影响；Marker 绑定错误会让数学正确但视觉位置错误。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Mask/TransferPathEdge.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
