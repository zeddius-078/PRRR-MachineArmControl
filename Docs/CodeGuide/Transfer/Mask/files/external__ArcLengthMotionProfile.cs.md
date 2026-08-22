# ArcLengthMotionProfile.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Core/Motion/ArcLengthMotionProfile.cs`。
> 范围说明：这是核心目录的直接外部依赖，重点解释与 Transfer Mask / Procedural 调用链相关的公开接口。

## 1. 一句话作用

[代码事实] 把路径总弧长、目标速度和首尾坡道转换为时间到累计距离的映射。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Core/Motion/ArcLengthMotionProfile.cs`。
- [代码事实] 物理行数：131；语法树行数：132。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：直接外部依赖。
- [工程推断] 分层定位：场景数据与共享契约层。

## 3. 该文件解决什么问题

[代码事实] 把路径总弧长、目标速度和首尾坡道转换为时间到累计距离的映射。
[工程推断] 它把共享含义从主控制器中分离出来，减少路由、UI 与规划代码对同一概念的重复定义。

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
| `ArcLengthMotionProfile` | struct | `public, readonly` | 无显式基类/接口 | 4-131 | [代码事实] 可配置参数或时间参数化模型。 |

### `ArcLengthMotionProfile`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `ArcLengthMotionProfile` |
| 所在文件 | `Scripts/Core/Motion/ArcLengthMotionProfile.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 可配置参数或时间参数化模型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 6 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 是，包含几何、插值、运动学或约束计算 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

## 6. 继承、组合和引用关系

- [代码事实] `ArcLengthMotionProfile` 没有显式基类或接口。
- [代码事实] 未检测到明显的项目类型字段持有关系；基础类型或 Godot 节点引用仍见成员表。
- [代码事实] 方法中显式创建：`ArcLengthMotionProfile`。
- [工程推断] 此文件通过参数、返回值或字段与主控制器协作；组合关系与继承关系需要分开理解。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `PathLength` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `PathLength` 对应的配置、结构化结果或运行数据。 | `ArcLengthMotionProfile.ArcLengthMotionProfile@L14, ArcLengthMotionProfile.DistanceAtElapsed@L73, ArcLengthMotionProfile.NormalizedDistanceAtElapsed@L112` | `ArcLengthMotionProfile.ArcLengthMotionProfile@L14` | 对象实例生命周期 |
| `CruiseSpeed` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 运动时间或速度配置，参与路径时间参数化。 | `ArcLengthMotionProfile.ArcLengthMotionProfile@L14, ArcLengthMotionProfile.DistanceAtElapsed@L73` | `ArcLengthMotionProfile.ArcLengthMotionProfile@L14` | 对象实例生命周期 |
| `RampDuration` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 运动时间或速度配置，参与路径时间参数化。 | `ArcLengthMotionProfile.ArcLengthMotionProfile@L14, ArcLengthMotionProfile.DistanceAtElapsed@L73` | `ArcLengthMotionProfile.ArcLengthMotionProfile@L14` | 对象实例生命周期 |
| `Duration` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 运动时间或速度配置，参与路径时间参数化。 | `ArcLengthMotionProfile.ArcLengthMotionProfile@L14, ArcLengthMotionProfile.DistanceAtElapsed@L73` | `ArcLengthMotionProfile.ArcLengthMotionProfile@L14` | 对象实例生命周期 |
| `_peakSpeed` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ArcLengthMotionProfile.ArcLengthMotionProfile@L14, ArcLengthMotionProfile.DistanceAtElapsed@L73` | `ArcLengthMotionProfile.ArcLengthMotionProfile@L14` | 节点或对象实例运行期 |
| `_reachesCruiseSpeed` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ArcLengthMotionProfile.ArcLengthMotionProfile@L14, ArcLengthMotionProfile.DistanceAtElapsed@L73` | `ArcLengthMotionProfile.ArcLengthMotionProfile@L14` | 节点或对象实例运行期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `private ArcLengthMotionProfile( float pathLength, float cruiseSpeed, float rampDuration)` | 14-29 | `private` / instance | `(constructor)` | [代码事实] 实现 `ArcLengthMotionProfile` 对应的局部计算、状态转换或辅助操作。 |
| `public static bool TryCreate( float pathLength, float cruiseSpeed, float rampDuration, out ArcLengthMotionProfile profile, out string error)` | 31-71 | `public` / static | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `public float DistanceAtElapsed(float elapsed)` | 73-110 | `public` / instance | `float` | [代码事实] 实现 `DistanceAtElapsed` 对应的局部计算、状态转换或辅助操作。 |
| `public float NormalizedDistanceAtElapsed(float elapsed)` | 112-118 | `public` / instance | `float` | [代码事实] 实现 `NormalizedDistanceAtElapsed` 对应的局部计算、状态转换或辅助操作。 |
| `private static float HalfCosineRampDistance( float elapsed, float peakSpeed, float rampDuration)` | 120-130 | `private` / static | `float` | [代码事实] 实现 `HalfCosineRampDistance` 对应的局部计算、状态转换或辅助操作。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-3 | `using Godot; / using System;` | [代码事实] 引入本块所需命名空间。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 4-5 | `public readonly struct ArcLengthMotionProfile` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 6-6 | `public float PathLength { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 7-7 | `public float CruiseSpeed { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 8-8 | `public float RampDuration { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 9-10 | `public float Duration { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 11-11 | `private readonly float _peakSpeed;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 12-13 | `private readonly bool _reachesCruiseSpeed;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private ArcLengthMotionProfile( float pathLength, float cruiseSpeed, float rampDuration)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ArcLengthMotionProfile` |
| 行号 | `ArcLengthMotionProfile.cs:L14-L29` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `float pathLength`<br>`float cruiseSpeed`<br>`float rampDuration` |
| 主要作用 | [代码事实] 实现 `ArcLengthMotionProfile` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `PathLength, CruiseSpeed, RampDuration, _reachesCruiseSpeed, _peakSpeed, Duration` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 14-25 | `private ArcLengthMotionProfile( / float pathLength, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 26-29 | `Duration = _reachesCruiseSpeed / ? pathLength / cruiseSpeed + rampDuration / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public static bool TryCreate( float pathLength, float cruiseSpeed, float rampDuration, out ArcLengthMotionProfile profile, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryCreate` |
| 行号 | `ArcLengthMotionProfile.cs:L31-L71` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `float pathLength`<br>`float cruiseSpeed`<br>`float rampDuration`<br>`out ArcLengthMotionProfile profile`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `profile, error` |
| 调用的方法 | [代码事实] `float.IsFinite` |
| 被谁调用 | [代码事实] `TransferArm2FoldedHomeMotion.TryCreate@L96, TransferArm2FoldedHomeMotion.TryCreate@L120, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryCreateArm2PolarMotion@L1046, TransferMaskDemoController.TryCreateArm2FoldedHomeMotion@L1092, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.TryCreateArm1StationMotionProfile@L2378, ProceduralTransferController.BuildPath@L960` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 31-42 | `public static bool TryCreate( / float pathLength, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 43-45 | `error = "Arc-length motion parameters must be finite."; / return false;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 47-51 | `if (pathLength <= 0f) / error = "Arc-length motion path must have positive length."; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 53-57 | `if (cruiseSpeed <= 0f) / error = "Arc-length motion speed must be positive."; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 59-63 | `if (rampDuration <= 0f) / error = "Arc-length motion ramp duration must be positive."; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 65-71 | `profile = new ArcLengthMotionProfile( / pathLength, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public float DistanceAtElapsed(float elapsed)`

| 项目 | 内容 |
|---|---|
| 方法名 | `DistanceAtElapsed` |
| 行号 | `ArcLengthMotionProfile.cs:L73-L110` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `float elapsed` |
| 主要作用 | [代码事实] 实现 `DistanceAtElapsed` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `elapsed` |
| 调用的方法 | [代码事实] `Mathf.Clamp, HalfCosineRampDistance` |
| 被谁调用 | [代码事实] `ProceduralTransferController.PathDistanceAtElapsed@L2697, ArcLengthMotionProfile.NormalizedDistanceAtElapsed@L112` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 73-84 | `public float DistanceAtElapsed(float elapsed) / elapsed = Mathf.Clamp(elapsed, 0f, Duration); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 85-87 | `_peakSpeed, / RampDuration);` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 89-98 | `float oneRampDistance = CruiseSpeed * RampDuration * 0.5f; / float cruiseDuration = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 100-104 | `if (elapsed <= RampDuration + cruiseDuration) / return oneRampDistance + / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 106-110 | `return PathLength - HalfCosineRampDistance( / Duration - elapsed, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public float NormalizedDistanceAtElapsed(float elapsed)`

| 项目 | 内容 |
|---|---|
| 方法名 | `NormalizedDistanceAtElapsed` |
| 行号 | `ArcLengthMotionProfile.cs:L112-L118` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `float elapsed` |
| 主要作用 | [代码事实] 实现 `NormalizedDistanceAtElapsed` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Clamp, DistanceAtElapsed` |
| 被谁调用 | [代码事实] `TransferArm2FoldedHomeMotion.SampleAtElapsed@L304, TransferMaskDemoController.TickArm1LocalMotion@L2058` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 112-118 | `public float NormalizedDistanceAtElapsed(float elapsed) / return Mathf.Clamp( / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `private static float HalfCosineRampDistance( float elapsed, float peakSpeed, float rampDuration)`

| 项目 | 内容 |
|---|---|
| 方法名 | `HalfCosineRampDistance` |
| 行号 | `ArcLengthMotionProfile.cs:L120-L130` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `float elapsed`<br>`float peakSpeed`<br>`float rampDuration` |
| 主要作用 | [代码事实] 实现 `HalfCosineRampDistance` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `elapsed` |
| 调用的方法 | [代码事实] `Mathf.Clamp, Mathf.Sin` |
| 被谁调用 | [代码事实] `ArcLengthMotionProfile.DistanceAtElapsed@L73` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 120-130 | `private static float HalfCosineRampDistance( / float elapsed, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

## 10. 运行时调用流程

[代码事实] 调用者通过 `TryCreate()`、`DistanceAtElapsed()`、`NormalizedDistanceAtElapsed()` 等公开接口取得结果；内部私有方法分解计算和校验。

## 11. 机械或数学含义

[工程推断] 本文件主要承担数据或显示职责，不定义新的机械模型。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [数学解释] 曲线参数 `t` 等步长通常不对应等距离；弧长表用于把速度意图映射到真实路径距离。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Core/Motion/ArcLengthMotionProfile.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
