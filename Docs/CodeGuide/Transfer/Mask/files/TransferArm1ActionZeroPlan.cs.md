# TransferArm1ActionZeroPlan.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Mask/TransferArm1ActionZeroPlan.cs`。

## 1. 一句话作用

[代码事实] 规划 Arm1 在 Joint3/Joint4 固定时由基座平移与 Joint2 旋转完成的动作零位切换。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Mask/TransferArm1ActionZeroPlan.cs`。
- [代码事实] 物理行数：194；语法树行数：195。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：运动规划、运动学或约束层。

## 3. 该文件解决什么问题

[代码事实] 规划 Arm1 在 Joint3/Joint4 固定时由基座平移与 Joint2 旋转完成的动作零位切换。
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
| `TransferArm1ActionZeroPlan` | struct | `internal, readonly` | 无显式基类/接口 | 3-194 | [代码事实] 把场景几何与约束转换为可执行运动计划。 |

### `TransferArm1ActionZeroPlan`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferArm1ActionZeroPlan` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferArm1ActionZeroPlan.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 把场景几何与约束转换为可执行运动计划。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 10 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

## 6. 继承、组合和引用关系

- [代码事实] `TransferArm1ActionZeroPlan` 没有显式基类或接口。
- [代码事实] 未检测到明显的项目类型字段持有关系；基础类型或 Godot 节点引用仍见成员表。
- [代码事实] 方法中显式创建：`PlanarJointPose`、`TransferArm1ActionZeroPlan`。
- [工程推断] 此文件通过参数、返回值或字段与主控制器协作；组合关系与继承关系需要分开理解。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `SourceMover` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `SourceMover` 对应的配置、结构化结果或运行数据。 | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16, TransferArm1ActionZeroPlan.SampleMover@L37` | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16` | 对象实例生命周期 |
| `TargetMover` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `TargetMover` 对应的配置、结构化结果或运行数据。 | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16, TransferArm1ActionZeroPlan.SampleMover@L37` | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16` | 对象实例生命周期 |
| `SourceJ2` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `SourceJ2` 对应的配置、结构化结果或运行数据。 | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16, TransferArm1ActionZeroPlan.SampleJoints@L42` | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16` | 对象实例生命周期 |
| `TargetJ2` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `TargetJ2` 对应的配置、结构化结果或运行数据。 | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16, TransferArm1ActionZeroPlan.SampleJoints@L42` | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16` | 对象实例生命周期 |
| `FixedJ3` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `FixedJ3` 对应的配置、结构化结果或运行数据。 | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16, TransferArm1ActionZeroPlan.SampleJoints@L42` | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16` | 对象实例生命周期 |
| `FixedJ4` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `FixedJ4` 对应的配置、结构化结果或运行数据。 | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16, TransferArm1ActionZeroPlan.SampleJoints@L42` | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16` | 对象实例生命周期 |
| `HasBaseTranslation` | `bool` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `HasBaseTranslation` 对应的配置、结构化结果或运行数据。 | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16` | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16` | 对象实例生命周期 |
| `BaseDistance` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `BaseDistance` 对应的配置、结构化结果或运行数据。 | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16` | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16` | 对象实例生命周期 |
| `Joint2Travel` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16` | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16` | 对象实例生命周期 |
| `Duration` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 运动时间或速度配置，参与路径时间参数化。 | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16` | `TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16` | 对象实例生命周期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `private TransferArm1ActionZeroPlan( Vector2 sourceMover, Vector2 targetMover, float sourceJ2, float targetJ2, float fixedJ3, float fixedJ4, float duration)` | 16-35 | `private` / instance | `(constructor)` | [代码事实] 实现 `TransferArm1ActionZeroPlan` 对应的局部计算、状态转换或辅助操作。 |
| `public Vector2 SampleMover(float normalizedT)` | 37-40 | `public` / instance | `Vector2` | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| `public PlanarJointPose SampleJoints(float normalizedT)` | 42-49 | `public` / instance | `PlanarJointPose` | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| `public static bool TryCreate( Vector2 sourceMover, Vector2 targetMover, PlanarJointPose sourceActionZero, PlanarJointPose targetActionZero, PlanarJointPose canonicalReference, float jointTolerance, float baseAxisLength, float fullAxisDuration, float joint2Speed, out TransferArm1ActionZeroPlan plan, out string error)` | 51-173 | `public` / static | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private static bool MatchesCanonical( float value, float canonical, float tolerance)` | 175-181 | `private` / static | `bool` | [代码事实] 实现 `MatchesCanonical` 对应的局部计算、状态转换或辅助操作。 |
| `private static bool IsFinite(Vector2 value)` | 183-186 | `private` / static | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| `private static bool IsFinite(PlanarJointPose pose)` | 188-193 | `private` / static | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-2 | `using Godot;` | [代码事实] 引入本块所需命名空间。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 3-4 | `internal readonly struct TransferArm1ActionZeroPlan` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 5-5 | `public Vector2 SourceMover { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 6-6 | `public Vector2 TargetMover { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 7-7 | `public float SourceJ2 { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 8-8 | `public float TargetJ2 { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 9-9 | `public float FixedJ3 { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 10-10 | `public float FixedJ4 { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 11-11 | `public bool HasBaseTranslation { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 12-12 | `public float BaseDistance { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 13-13 | `public float Joint2Travel { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 14-15 | `public float Duration { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private TransferArm1ActionZeroPlan( Vector2 sourceMover, Vector2 targetMover, float sourceJ2, float targetJ2, float fixedJ3, float fixedJ4, float duration)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TransferArm1ActionZeroPlan` |
| 行号 | `TransferArm1ActionZeroPlan.cs:L16-L35` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `Vector2 sourceMover`<br>`Vector2 targetMover`<br>`float sourceJ2`<br>`float targetJ2`<br>`float fixedJ3`<br>`float fixedJ4`<br>`float duration` |
| 主要作用 | [代码事实] 实现 `TransferArm1ActionZeroPlan` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `SourceMover, TargetMover, SourceJ2, TargetJ2, FixedJ3, FixedJ4, BaseDistance, Joint2Travel, HasBaseTranslation, Duration` |
| 调用的方法 | [代码事实] `sourceMover.DistanceTo, Mathf.Abs` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 16-27 | `private TransferArm1ActionZeroPlan( / Vector2 sourceMover, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 28-35 | `TargetJ2 = targetJ2; / FixedJ3 = fixedJ3; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public Vector2 SampleMover(float normalizedT)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SampleMover` |
| 行号 | `TransferArm1ActionZeroPlan.cs:L37-L40` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `Vector2` |
| 参数 | `float normalizedT` |
| 主要作用 | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `SourceMover.Lerp, Mathf.Clamp` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.TickArm1ConstrainedActionZeroTransfer@L2152` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 37-40 | `public Vector2 SampleMover(float normalizedT) / return SourceMover.Lerp(TargetMover, Mathf.Clamp(normalizedT, 0f, 1f));` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `public PlanarJointPose SampleJoints(float normalizedT)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SampleJoints` |
| 行号 | `TransferArm1ActionZeroPlan.cs:L42-L49` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `PlanarJointPose` |
| 参数 | `float normalizedT` |
| 主要作用 | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `PlanarJointPose` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Clamp, Mathf.Lerp` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TickArm1ConstrainedActionZeroTransfer@L2152` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 42-49 | `public PlanarJointPose SampleJoints(float normalizedT) / float t = Mathf.Clamp(normalizedT, 0f, 1f); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |

### `public static bool TryCreate( Vector2 sourceMover, Vector2 targetMover, PlanarJointPose sourceActionZero, PlanarJointPose targetActionZero, PlanarJointPose canonicalReference, float jointTolerance, float baseAxisLength, float fullAxisDuration, float joint2Speed, out TransferArm1ActionZeroPlan plan, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryCreate` |
| 行号 | `TransferArm1ActionZeroPlan.cs:L51-L173` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `Vector2 sourceMover`<br>`Vector2 targetMover`<br>`PlanarJointPose sourceActionZero`<br>`PlanarJointPose targetActionZero`<br>`PlanarJointPose canonicalReference`<br>`float jointTolerance`<br>`float baseAxisLength`<br>`float fullAxisDuration`<br>`float joint2Speed`<br>`out TransferArm1ActionZeroPlan plan`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `plan, error` |
| 调用的方法 | [代码事实] `IsFinite, Mathf.Max, MatchesCanonical, Mathf.RadToDeg, Mathf.Abs, Mathf.AngleDifference, float.IsFinite, sourceMover.DistanceTo, PlanarArmKinematics.UnwrapNear, Mathf.Clamp` |
| 被谁调用 | [代码事实] `TransferArm2FoldedHomeMotion.TryCreate@L96, TransferArm2FoldedHomeMotion.TryCreate@L120, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryCreateArm2PolarMotion@L1046, TransferMaskDemoController.TryCreateArm2FoldedHomeMotion@L1092, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.TryCreateArm1StationMotionProfile@L2378, ProceduralTransferController.BuildPath@L960` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 51-62 | `public static bool TryCreate( / Vector2 sourceMover, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 63-74 | `plan = default; / if (!IsFinite(sourceMover) \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 75-86 | `float tolerance = Mathf.Max(jointTolerance, 0f); / if (!MatchesCanonical( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 87-96 | `if (!MatchesCanonical( / targetActionZero.Theta2, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 98-107 | `if (!MatchesCanonical( / sourceActionZero.Theta3, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 109-118 | `if (!MatchesCanonical( / targetActionZero.Theta3, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 120-124 | `if (!float.IsFinite(baseAxisLength) \|\| baseAxisLength <= 0.0001f) / error = "Arm1 base axis length must be finite and non-zero."; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 126-130 | `if (!float.IsFinite(fullAxisDuration) \|\| fullAxisDuration < 0f) / error = "Full-axis translation duration must be finite and non-negative."; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 132-136 | `if (!float.IsFinite(joint2Speed) \|\| joint2Speed <= 0f) / error = "Joint2 speed must be finite and positive."; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 138-145 | `float baseDistance = sourceMover.DistanceTo(targetMover); / if (baseDistance > baseAxisLength + 0.001f) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 147-158 | `float sourceJ2 = sourceActionZero.Theta1; / float targetJ2 = PlanarArmKinematics.UnwrapNear( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 159-161 | `Mathf.Clamp(baseDistance / baseAxisLength, 0f, 1f); / float rotationDuration = Mathf.Abs(targetJ2 - sourceJ2) / joint2Speed; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 163-173 | `plan = new TransferArm1ActionZeroPlan( / sourceMover, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static bool MatchesCanonical( float value, float canonical, float tolerance)`

| 项目 | 内容 |
|---|---|
| 方法名 | `MatchesCanonical` |
| 行号 | `TransferArm1ActionZeroPlan.cs:L175-L181` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `float value`<br>`float canonical`<br>`float tolerance` |
| 主要作用 | [代码事实] 实现 `MatchesCanonical` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Abs, Mathf.AngleDifference` |
| 被谁调用 | [代码事实] `TransferArm1ActionZeroPlan.TryCreate@L51` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 175-181 | `private static bool MatchesCanonical( / float value, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static bool IsFinite(Vector2 value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsFinite` |
| 行号 | `TransferArm1ActionZeroPlan.cs:L183-L186` |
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
| 183-186 | `private static bool IsFinite(Vector2 value) / return float.IsFinite(value.X) && float.IsFinite(value.Y);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

### `private static bool IsFinite(PlanarJointPose pose)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsFinite` |
| 行号 | `TransferArm1ActionZeroPlan.cs:L188-L193` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `PlanarJointPose pose` |
| 主要作用 | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `float.IsFinite` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.Add@L598, TransferMaskArmMotionTrace.F@L1037, TransferActionZeroConstraint.TryValidate@L33, TransferActionZeroConstraint.IsFinite@L193, TransferArm1ActionZeroPlan.TryCreate@L51, TransferArm1ActionZeroPlan.IsFinite@L183, TransferArm1ActionZeroPlan.IsFinite@L188, TransferArm2ActionZeroCalibration.TryCreate@L30, TransferArm2ActionZeroCalibration.Matches@L112, TransferArm2ActionZeroCalibration.IsFinite@L131, TransferArm2FoldedHomeMotion.TryCreate@L120, TransferArm2FoldedHomeMotion.IsFinite@L433, TransferBaseAxis.TryCreate@L28, TransferBaseAxis.MatchesCalibration@L62, TransferBaseAxis.TryResolveDock@L70, TransferBaseAxis.TryInterpolate@L97, TransferBaseAxis.TryConstrain@L137, TransferBaseAxis.IsFinite@L180, TransferMaskDemoController.ValidateArm2FoldedHomeMotionSamples@L1141, TransferMaskDemoController.ApplyArm1JointPose@L2343, TransferMaskDemoController.IsFinite@L2467, TransferMaskDemoController.IsFinite@L2474, TransferMaskDemoController.ApplyArm2FoldedHomePose@L2511, TransferMaskDemoController.ApplyEdgePose@L3100, TransferMaskDemoController.TryBuildArm1Pose@L3248, TransferMaskDemoController.TrySolvePose@L3665, TransferPolarMotionPath.TryCreate@L61, TransferPolarMotionPath.TrySample@L111, TransferPolarMotionPath.TryValidateStep@L159, TransferPolarMotionPath.IsFinite@L217, TransferStationMotionPlanner.TryBuild@L303, TransferStationMotionPlanner.ValidatePath@L516, TransferStationMotionPlanner.IsFinite@L692, TransferStationMotionPlanner.IsFinite@L697, PlanarArmKinematics.Solve@L203, PlanarArmKinematics.IsFinite@L426, ArcLengthMotionProfile.TryCreate@L31, TransferActionZeroResolver.TryResolve@L187, TransferActionZeroResolver.IsFinitePositive@L341, TransferActionZeroResolver.IsFinite@L346, TransferWristTopologyGuard.TryEvaluate@L49, TransferWristTopologyGuard.IsFinite@L175, TransferJointSpaceRadialPlanner.TryCreateForTargetTcpRadius@L263, TransferJointSpaceRadialPlanner.TryCreateForTargetSignedWristDistance@L324, TransferJointSpaceRadialPlanner.TryValidateCommon@L496, TransferJointSpaceRadialPlanner.ValidatePath@L627, TransferJointSpaceRadialPlanner.IsFinite@L733, TransferJointSpaceRadialPlanner.IsFinite@L739` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 188-193 | `private static bool IsFinite(PlanarJointPose pose) / return float.IsFinite(pose.Theta1) && / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

## 10. 运行时调用流程

[代码事实] 调用者通过 `SampleMover()`、`SampleJoints()`、`TryCreate()` 等公开接口取得结果；内部私有方法分解计算和校验。

## 11. 机械或数学含义

[数学解释] Action Zero 不是单个角度常量，而是弯折角、腕点侧别、工具偏置与基座变换共同定义的约束姿态。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Mask/TransferArm1ActionZeroPlan.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
