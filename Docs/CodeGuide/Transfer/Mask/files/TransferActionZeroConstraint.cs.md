# TransferActionZeroConstraint.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Mask/TransferActionZeroConstraint.cs`。

## 1. 一句话作用

[代码事实] 验证 Action Zero 姿态的腕点侧别、弯折角和正运动学一致性。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Mask/TransferActionZeroConstraint.cs`。
- [代码事实] 物理行数：197；语法树行数：198。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：运动规划、运动学或约束层。

## 3. 该文件解决什么问题

[代码事实] 验证 Action Zero 姿态的腕点侧别、弯折角和正运动学一致性。
[工程推断] 它在关节写入前建立明确的可接受条件，使场景标记、数学姿态与预期拓扑可以相互核对。

## 4. using 与命名空间

- [代码事实] 显式命名空间：`(global)`。
- [代码事实] 文件没有 `namespace` 声明，因此类型位于 C# 全局命名空间；不能依据目录名虚构命名空间。

| 行 | using | 用途 | 静态检查 |
|---:|---|---|---|
| 1 | `using Godot;` | [代码事实] 使用 Godot 节点、Resource、Vector2、Mathf、Signal 和场景 API。 | 语法文本中检测到相关标识符 |

## 5. 定义的类型

| 类型 | 种类 | 修饰符 | 基类/接口 | 行号 | 主要职责 |
|---|---|---|---|---:|---|
| `TransferActionZeroMetrics` | struct | `internal, readonly` | 无显式基类/接口 | 3-27 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `TransferActionZeroConstraint` | class | `internal, static` | 无显式基类/接口 | 29-197 | [代码事实] 无场景所有权的规则、约束或保护函数集合。 |

### `TransferActionZeroMetrics`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferActionZeroMetrics` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferActionZeroConstraint.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 6 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `TransferActionZeroConstraint`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferActionZeroConstraint` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferActionZeroConstraint.cs` |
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

## 6. 继承、组合和引用关系

- [代码事实] `TransferActionZeroMetrics` 没有显式基类或接口。
- [代码事实] `TransferActionZeroConstraint` 没有显式基类或接口。
- [代码事实] 未检测到明显的项目类型字段持有关系；基础类型或 Godot 节点引用仍见成员表。
- [代码事实] 方法中显式创建：`TransferActionZeroMetrics`。
- [工程推断] 此文件通过参数、返回值或字段与主控制器协作；组合关系与继承关系需要分开理解。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `WristGlobal` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferActionZeroMetrics.TransferActionZeroMetrics@L12` | `TransferActionZeroMetrics.TransferActionZeroMetrics@L12` | 对象实例生命周期 |
| `SignedWristDistance` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `SignedWristDistance` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroMetrics.TransferActionZeroMetrics@L12` | `TransferActionZeroMetrics.TransferActionZeroMetrics@L12` | 对象实例生命周期 |
| `WristRadius` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `WristRadius` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroMetrics.TransferActionZeroMetrics@L12` | `TransferActionZeroMetrics.TransferActionZeroMetrics@L12` | 对象实例生命周期 |
| `RadialResidual` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `RadialResidual` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroMetrics.TransferActionZeroMetrics@L12` | `TransferActionZeroMetrics.TransferActionZeroMetrics@L12` | 对象实例生命周期 |
| `GeometricBendRadians` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `GeometricBendRadians` 对应的配置、结构化结果或运行数据。 | `TransferActionZeroMetrics.TransferActionZeroMetrics@L12` | `TransferActionZeroMetrics.TransferActionZeroMetrics@L12` | 对象实例生命周期 |
| `JointBendRadians` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferActionZeroMetrics.TransferActionZeroMetrics@L12` | `TransferActionZeroMetrics.TransferActionZeroMetrics@L12` | 对象实例生命周期 |
| `GeometryEpsilon` | `float` | `constant` / `private` | `0.0001f` | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferActionZeroConstraint.TryValidate@L33` | [待确认] 静态扫描未定位 | 编译期常量 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public TransferActionZeroMetrics( Vector2 wristGlobal, float signedWristDistance, float wristRadius, float radialResidual, float geometricBendRadians, float jointBendRadians)` | 12-26 | `public` / instance | `(constructor)` | [代码事实] 实现 `TransferActionZeroMetrics` 对应的局部计算、状态转换或辅助操作。 |
| `public static bool TryValidate( PlanarArmGeometry geometry, Vector2 baseGlobal, Vector2 tcpGlobal, Vector2 toolDirection, float joint3, int expectedBendSign, float targetBendRadians, float bendToleranceRadians, TransferActionZeroWristSide expectedWristSide, float wristSideMargin, float radialTolerance, out TransferActionZeroMetrics metrics, out string error)` | 33-186 | `public` / static | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private static float Cross(Vector2 a, Vector2 b)` | 188-191 | `private` / static | `float` | [代码事实] 实现 `Cross` 对应的局部计算、状态转换或辅助操作。 |
| `private static bool IsFinite(Vector2 value)` | 193-196 | `private` / static | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-2 | `using Godot;` | [代码事实] 引入本块所需命名空间。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 3-4 | `internal readonly struct TransferActionZeroMetrics` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 5-5 | `public Vector2 WristGlobal { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 6-6 | `public float SignedWristDistance { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 7-7 | `public float WristRadius { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 8-8 | `public float RadialResidual { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 9-9 | `public float GeometricBendRadians { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 10-11 | `public float JointBendRadians { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 29-30 | `internal static class TransferActionZeroConstraint` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 31-32 | `private const float GeometryEpsilon = 0.0001f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public TransferActionZeroMetrics( Vector2 wristGlobal, float signedWristDistance, float wristRadius, float radialResidual, float geometricBendRadians, float jointBendRadians)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TransferActionZeroMetrics` |
| 行号 | `TransferActionZeroConstraint.cs:L12-L26` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `Vector2 wristGlobal`<br>`float signedWristDistance`<br>`float wristRadius`<br>`float radialResidual`<br>`float geometricBendRadians`<br>`float jointBendRadians` |
| 主要作用 | [代码事实] 实现 `TransferActionZeroMetrics` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `WristGlobal, SignedWristDistance, WristRadius, RadialResidual, GeometricBendRadians, JointBendRadians` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 12-23 | `public TransferActionZeroMetrics( / Vector2 wristGlobal, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 24-26 | `GeometricBendRadians = geometricBendRadians; / JointBendRadians = jointBendRadians;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public static bool TryValidate( PlanarArmGeometry geometry, Vector2 baseGlobal, Vector2 tcpGlobal, Vector2 toolDirection, float joint3, int expectedBendSign, float targetBendRadians, float bendToleranceRadians, TransferActionZeroWristSide expectedWristSide, float wristSideMargin, float radialTolerance, out TransferActionZeroMetrics metrics, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryValidate` |
| 行号 | `TransferActionZeroConstraint.cs:L33-L186` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `PlanarArmGeometry geometry`<br>`Vector2 baseGlobal`<br>`Vector2 tcpGlobal`<br>`Vector2 toolDirection`<br>`float joint3`<br>`int expectedBendSign`<br>`float targetBendRadians`<br>`float bendToleranceRadians`<br>`TransferActionZeroWristSide expectedWristSide`<br>`float wristSideMargin`<br>`float radialTolerance`<br>`out TransferActionZeroMetrics metrics`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `metrics, error` |
| 调用的方法 | [代码事实] `IsFinite, float.IsFinite, toolDirection.LengthSquared, toolDirection.Normalized, PlanarArmKinematics.Rotate, unitDirection.Angle, wristOffset.Length, wristOffset.Dot, Mathf.Abs, Cross, Mathf.Acos, Mathf.Clamp, PlanarArmKinematics.WrapAngle, PlanarArmKinematics.PhysicalBendSign, Mathf.RadToDeg` |
| 被谁调用 | [代码事实] `TransferArm2ActionZeroCalibration.TryCreate@L30, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.ValidateArm2ActionZeroPose@L3048, TransferMaskDemoController.TryBuildArm1StationPath@L3350, TransferMaskHeadlessSmoke.ValidateInitialArm2ActionZero@L611, TransferMaskHeadlessSmoke.ValidateIdleArm1ActionZero@L734, TransferRouteDefinition.TryValidate@L11` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 33-44 | `public static bool TryValidate( / PlanarArmGeometry geometry, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 45-56 | `out TransferActionZeroMetrics metrics, / out string error) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 57-61 | `!float.IsFinite(radialTolerance)) / error = "Action-zero constraint contains invalid or non-finite data."; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 63-67 | `if (expectedBendSign is not (-1 or 1)) / error = "Action-zero bend sign must be -1 or 1."; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 69-75 | `if (expectedWristSide is not ( / TransferActionZeroWristSide.Rear or / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 77-85 | `if (targetBendRadians <= 0f \|\| / targetBendRadians >= Mathf.Pi \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 87-92 | `if (toolDirection.LengthSquared() <= / GeometryEpsilon * GeometryEpsilon) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 94-105 | `Vector2 unitDirection = toolDirection.Normalized(); / Vector2 wristGlobal = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 106-113 | `float cosBend = / (wristRadius * wristRadius - / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 115-121 | `metrics = new TransferActionZeroMetrics( / wristGlobal, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 123-132 | `float sideValue = / signedWristDistance * (int)expectedWristSide; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 134-140 | `if (radialResidual > radialTolerance) / error = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 142-150 | `int actualBendSign = / PlanarArmKinematics.PhysicalBendSign(physicalBend); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 152-163 | `float bendMagnitude = Mathf.Abs(physicalBend); / if (Mathf.Abs(bendMagnitude - targetBendRadians) > / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 164-172 | `if (Mathf.Abs(geometricBend - targetBendRadians) > / bendToleranceRadians) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 174-182 | `if (Mathf.Abs(geometricBend - bendMagnitude) > / bendToleranceRadians) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 184-186 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static float Cross(Vector2 a, Vector2 b)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Cross` |
| 行号 | `TransferActionZeroConstraint.cs:L188-L191` |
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
| 188-191 | `private static float Cross(Vector2 a, Vector2 b) / return a.X * b.Y - a.Y * b.X;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static bool IsFinite(Vector2 value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsFinite` |
| 行号 | `TransferActionZeroConstraint.cs:L193-L196` |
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
| 193-196 | `private static bool IsFinite(Vector2 value) / return float.IsFinite(value.X) && float.IsFinite(value.Y);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

## 10. 运行时调用流程

[代码事实] 调用者通过 `TransferActionZeroMetrics()`、`TryValidate()` 等公开接口取得结果；内部私有方法分解计算和校验。

## 11. 机械或数学含义

[数学解释] Action Zero 不是单个角度常量，而是弯折角、腕点侧别、工具偏置与基座变换共同定义的约束姿态。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Mask/TransferActionZeroConstraint.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
