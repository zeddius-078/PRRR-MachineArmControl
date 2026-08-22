# TransferPolarMotionPath.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Mask/TransferPolarMotionPath.cs`。

## 1. 一句话作用

[代码事实] 描述 Arm2 固定基座下的径向伸缩、定半径旋转和目标径向伸缩路径。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Mask/TransferPolarMotionPath.cs`。
- [代码事实] 物理行数：221；语法树行数：222。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：运动规划、运动学或约束层。

## 3. 该文件解决什么问题

[代码事实] 描述 Arm2 固定基座下的径向伸缩、定半径旋转和目标径向伸缩路径。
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
| `TransferPolarMotionSegment` | enum | `public` | 无显式基类/接口 | 3-8 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferPolarMotionSample` | struct | `public, readonly` | 无显式基类/接口 | 10-20 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `TransferPolarMotionPath` | class | `public, sealed` | 无显式基类/接口 | 27-221 | [代码事实] 不可变或受控构建的运动路径及其采样数据。 |

### `TransferPolarMotionSegment`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferPolarMotionSegment` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferPolarMotionPath.cs` |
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

[代码事实] `TransferPolarMotionSegment` 表示 机械臂身份、可达能力或运动模式。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `SourceRadial` | 按声明顺序 | [代码事实] `TransferPolarMotionSegment` 中名为 `SourceRadial` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskDemoController.cs:L1348, TransferPolarMotionPath.cs:L129`；进入/离开条件由这些分支决定。 |
| `Rotation` | 按声明顺序 | [代码事实] `TransferPolarMotionSegment` 中名为 `Rotation` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskDemoController.cs:L1357, TransferPolarMotionPath.cs:L133`；进入/离开条件由这些分支决定。 |
| `TargetRadial` | 按声明顺序 | [代码事实] `TransferPolarMotionSegment` 中名为 `TargetRadial` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskDemoController.cs:L1350, TransferPolarMotionPath.cs:L137`；进入/离开条件由这些分支决定。 |

### `TransferPolarMotionSample`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferPolarMotionSample` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferPolarMotionPath.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 2 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 是，包含几何、插值、运动学或约束计算 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `TransferPolarMotionPath`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferPolarMotionPath` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferPolarMotionPath.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 不可变或受控构建的运动路径及其采样数据。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 9 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 是，包含几何、插值、运动学或约束计算 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

## 6. 继承、组合和引用关系

- [代码事实] `TransferPolarMotionSegment` 没有显式基类或接口。
- [代码事实] `TransferPolarMotionSample` 没有显式基类或接口。
- [代码事实] `TransferPolarMotionPath` 没有显式基类或接口。
- [代码事实] 未检测到明显的项目类型字段持有关系；基础类型或 Godot 节点引用仍见成员表。
- [代码事实] 方法中显式创建：`TransferPolarMotionPath`、`TransferPolarMotionSample`。
- [工程推断] 路径对象组合几何段、累计弧长和关节采样；规划器创建它，控制器只按进度读取。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `TcpGlobal` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferPolarMotionSample.TransferPolarMotionSample@L15` | `TransferPolarMotionSample.TransferPolarMotionSample@L15` | 对象实例生命周期 |
| `ToolDirection` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `ToolDirection` 对应的配置、结构化结果或运行数据。 | `TransferPolarMotionSample.TransferPolarMotionSample@L15` | `TransferPolarMotionSample.TransferPolarMotionSample@L15` | 对象实例生命周期 |
| `GeometryEpsilon` | `float` | `constant` / `private` | `0.0001f` | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferPolarMotionPath.TryCreate@L61, TransferPolarMotionPath.TryValidateStep@L159` | [待确认] 静态扫描未定位 | 编译期常量 |
| `BaseGlobal` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferPolarMotionPath.TransferPolarMotionPath@L41, TransferPolarMotionPath.TrySample@L111, TransferPolarMotionPath.TryValidateStep@L159` | `TransferPolarMotionPath.TransferPolarMotionPath@L41` | 对象实例生命周期 |
| `SourceGlobal` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferPolarMotionPath.TransferPolarMotionPath@L41` | `TransferPolarMotionPath.TransferPolarMotionPath@L41` | 对象实例生命周期 |
| `TargetGlobal` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferPolarMotionPath.TransferPolarMotionPath@L41` | `TransferPolarMotionPath.TransferPolarMotionPath@L41` | 对象实例生命周期 |
| `SourceRadius` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `SourceRadius` 对应的配置、结构化结果或运行数据。 | `TransferPolarMotionPath.TransferPolarMotionPath@L41, TransferPolarMotionPath.TrySample@L111` | `TransferPolarMotionPath.TransferPolarMotionPath@L41` | 对象实例生命周期 |
| `TargetRadius` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `TargetRadius` 对应的配置、结构化结果或运行数据。 | `TransferPolarMotionPath.TransferPolarMotionPath@L41, TransferPolarMotionPath.TrySample@L111` | `TransferPolarMotionPath.TransferPolarMotionPath@L41` | 对象实例生命周期 |
| `SafeRotationRadius` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `SafeRotationRadius` 对应的配置、结构化结果或运行数据。 | `TransferPolarMotionPath.TransferPolarMotionPath@L41, TransferPolarMotionPath.TrySample@L111` | `TransferPolarMotionPath.TransferPolarMotionPath@L41` | 对象实例生命周期 |
| `SourceAngle` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferPolarMotionPath.TransferPolarMotionPath@L41, TransferPolarMotionPath.TrySample@L111` | `TransferPolarMotionPath.TransferPolarMotionPath@L41` | 对象实例生命周期 |
| `TargetAngle` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferPolarMotionPath.TransferPolarMotionPath@L41, TransferPolarMotionPath.TrySample@L111` | `TransferPolarMotionPath.TransferPolarMotionPath@L41` | 对象实例生命周期 |
| `RotationAngleDelta` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferPolarMotionPath.TransferPolarMotionPath@L41, TransferPolarMotionPath.TrySample@L111` | `TransferPolarMotionPath.TransferPolarMotionPath@L41` | 对象实例生命周期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public TransferPolarMotionSample(Vector2 tcpGlobal, Vector2 toolDirection)` | 15-19 | `public` / instance | `(constructor)` | [代码事实] 实现 `TransferPolarMotionSample` 对应的局部计算、状态转换或辅助操作。 |
| `private TransferPolarMotionPath( Vector2 baseGlobal, Vector2 sourceGlobal, Vector2 targetGlobal, float safeRotationRadius)` | 41-59 | `private` / instance | `(constructor)` | [代码事实] 实现 `TransferPolarMotionPath` 对应的局部计算、状态转换或辅助操作。 |
| `public static bool TryCreate( Vector2 baseGlobal, Vector2 sourceGlobal, Vector2 targetGlobal, float safeRotationRadius, out TransferPolarMotionPath path, out string error)` | 61-109 | `public` / static | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `public bool TrySample( TransferPolarMotionSegment segment, float normalizedProgress, out TransferPolarMotionSample sample, out string error)` | 111-157 | `public` / instance | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `public bool TryValidateStep( Vector2 previousTcpGlobal, Vector2 nextTcpGlobal, TransferPolarMotionSegment segment, float tolerance, out string error)` | 159-215 | `public` / instance | `bool` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private static bool IsFinite(Vector2 value)` | 217-220 | `private` / static | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-2 | `using Godot;` | [代码事实] 引入本块所需命名空间。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 3-9 | `public enum TransferPolarMotionSegment / SourceRadial, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 10-11 | `public readonly struct TransferPolarMotionSample` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 12-12 | `public Vector2 TcpGlobal { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 13-14 | `public Vector2 ToolDirection { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 27-28 | `public sealed class TransferPolarMotionPath` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 29-30 | `private const float GeometryEpsilon = 0.0001f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 31-31 | `public Vector2 BaseGlobal { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 32-32 | `public Vector2 SourceGlobal { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 33-33 | `public Vector2 TargetGlobal { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 34-34 | `public float SourceRadius { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 35-35 | `public float TargetRadius { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 36-36 | `public float SafeRotationRadius { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 37-37 | `public float SourceAngle { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 38-38 | `public float TargetAngle { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 39-40 | `public float RotationAngleDelta { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

### `public TransferPolarMotionSample(Vector2 tcpGlobal, Vector2 toolDirection)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TransferPolarMotionSample` |
| 行号 | `TransferPolarMotionPath.cs:L15-L19` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `Vector2 tcpGlobal`<br>`Vector2 toolDirection` |
| 主要作用 | [代码事实] 实现 `TransferPolarMotionSample` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `TcpGlobal, ToolDirection` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 15-19 | `public TransferPolarMotionSample(Vector2 tcpGlobal, Vector2 toolDirection) / TcpGlobal = tcpGlobal; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private TransferPolarMotionPath( Vector2 baseGlobal, Vector2 sourceGlobal, Vector2 targetGlobal, float safeRotationRadius)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TransferPolarMotionPath` |
| 行号 | `TransferPolarMotionPath.cs:L41-L59` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `Vector2 baseGlobal`<br>`Vector2 sourceGlobal`<br>`Vector2 targetGlobal`<br>`float safeRotationRadius` |
| 主要作用 | [代码事实] 实现 `TransferPolarMotionPath` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `BaseGlobal, SourceGlobal, TargetGlobal, SourceRadius, TargetRadius, SafeRotationRadius, SourceAngle, TargetAngle, RotationAngleDelta` |
| 调用的方法 | [代码事实] `sourceGlobal.DistanceTo, targetGlobal.DistanceTo, (sourceGlobal - baseGlobal).Angle, (targetGlobal - baseGlobal).Angle, Mathf.Wrap` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 41-52 | `private TransferPolarMotionPath( / Vector2 baseGlobal, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 53-59 | `SourceAngle = (sourceGlobal - baseGlobal).Angle(); / TargetAngle = (targetGlobal - baseGlobal).Angle(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

### `public static bool TryCreate( Vector2 baseGlobal, Vector2 sourceGlobal, Vector2 targetGlobal, float safeRotationRadius, out TransferPolarMotionPath path, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryCreate` |
| 行号 | `TransferPolarMotionPath.cs:L61-L109` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `Vector2 baseGlobal`<br>`Vector2 sourceGlobal`<br>`Vector2 targetGlobal`<br>`float safeRotationRadius`<br>`out TransferPolarMotionPath path`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `path, error` |
| 调用的方法 | [代码事实] `IsFinite, float.IsFinite, sourceGlobal.DistanceTo, targetGlobal.DistanceTo, Mathf.Min` |
| 被谁调用 | [代码事实] `TransferArm2FoldedHomeMotion.TryCreate@L96, TransferArm2FoldedHomeMotion.TryCreate@L120, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryCreateArm2PolarMotion@L1046, TransferMaskDemoController.TryCreateArm2FoldedHomeMotion@L1092, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.TryCreateArm1StationMotionProfile@L2378, ProceduralTransferController.BuildPath@L960` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 61-72 | `public static bool TryCreate( / Vector2 baseGlobal, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 73-77 | `!float.IsFinite(safeRotationRadius)) / error = "Polar motion calibration contains NaN or Infinity."; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 79-85 | `float sourceRadius = sourceGlobal.DistanceTo(baseGlobal); / float targetRadius = targetGlobal.DistanceTo(baseGlobal); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 87-91 | `if (safeRotationRadius <= GeometryEpsilon) / error = "The safe rotation radius must be positive."; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 93-100 | `float stationRadius = Mathf.Min(sourceRadius, targetRadius); / if (safeRotationRadius > stationRadius + GeometryEpsilon) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 102-109 | `path = new TransferPolarMotionPath( / baseGlobal, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `public bool TrySample( TransferPolarMotionSegment segment, float normalizedProgress, out TransferPolarMotionSample sample, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TrySample` |
| 行号 | `TransferPolarMotionPath.cs:L111-L157` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `TransferPolarMotionSegment segment`<br>`float normalizedProgress`<br>`out TransferPolarMotionSample sample`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `sample, error, angle, radius` |
| 调用的方法 | [代码事实] `float.IsFinite, Mathf.Clamp, Mathf.Lerp, Vector2.FromAngle, IsFinite` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ApplyArm2PolarPose@L2818` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 111-122 | `public bool TrySample( / TransferPolarMotionSegment segment, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 124-135 | `float t = Mathf.Clamp(normalizedProgress, 0f, 1f); / float angle; / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 136-144 | `break; / case TransferPolarMotionSegment.TargetRadial: / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 146-152 | `Vector2 direction = Vector2.FromAngle(angle); / Vector2 tcpGlobal = BaseGlobal + direction * radius; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 154-157 | `sample = new TransferPolarMotionSample(tcpGlobal, direction); / error = string.Empty; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `public bool TryValidateStep( Vector2 previousTcpGlobal, Vector2 nextTcpGlobal, TransferPolarMotionSegment segment, float tolerance, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryValidateStep` |
| 行号 | `TransferPolarMotionPath.cs:L159-L215` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `Vector2 previousTcpGlobal`<br>`Vector2 nextTcpGlobal`<br>`TransferPolarMotionSegment segment`<br>`float tolerance`<br>`out string error` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `error` |
| 调用的方法 | [代码事实] `IsFinite, float.IsFinite, previous.LengthSquared, next.LengthSquared, Mathf.Abs, next.Length, previous.Length, Mathf.AngleDifference, previous.Angle, next.Angle, Mathf.Min` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ApplyArm2PolarPose@L2818` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 159-170 | `public bool TryValidateStep( / Vector2 previousTcpGlobal, / …` | [代码事实] 检查条件并选择失败或分支路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 171-173 | `error = "Polar interlock input or tolerance is invalid."; / return false;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 175-182 | `Vector2 previous = previousTcpGlobal - BaseGlobal; / Vector2 next = nextTcpGlobal - BaseGlobal; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 184-188 | `float radialStep = Mathf.Abs(next.Length() - previous.Length()); / float angularStep = Mathf.Abs(Mathf.AngleDifference( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 190-201 | `bool valid = segment switch / TransferPolarMotionSegment.SourceRadial or / …` | [代码事实] 检查条件并选择失败或分支路径；按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 202-211 | `return false; / if (radialStep > tolerance && tangentialStep > tolerance) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 213-215 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static bool IsFinite(Vector2 value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsFinite` |
| 行号 | `TransferPolarMotionPath.cs:L217-L220` |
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
| 217-220 | `private static bool IsFinite(Vector2 value) / return float.IsFinite(value.X) && float.IsFinite(value.Y);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

## 10. 运行时调用流程

[代码事实] 调用者通过 `TransferPolarMotionSample()`、`TryCreate()`、`TrySample()`、`TryValidateStep()` 等公开接口取得结果；内部私有方法分解计算和校验。

## 11. 机械或数学含义

[数学解释] Arm2 路径分解为半径变化、恒半径角度变化和目标半径变化，避免同时引入径向与切向速度。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Mask/TransferPolarMotionPath.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
