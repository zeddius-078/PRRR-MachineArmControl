# PlanarArmKinematics.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Core/Kinematics/PlanarArmKinematics.cs`。
> 范围说明：这是核心目录的直接外部依赖，重点解释与 Transfer Mask / Procedural 调用链相关的公开接口。

## 1. 一句话作用

[代码事实] 提供平面二连杆加工具偏置的正运动学、逆运动学和角度连续化函数。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Core/Kinematics/PlanarArmKinematics.cs`。
- [代码事实] 物理行数：438；语法树行数：439。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：直接外部依赖。
- [工程推断] 分层定位：运动规划、运动学或约束层。

## 3. 该文件解决什么问题

[代码事实] 提供平面二连杆加工具偏置的正运动学、逆运动学和角度连续化函数。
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
| `PlanarArmGeometry` | struct | `public, readonly` | 无显式基类/接口 | 8-32 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `PlanarJointPose` | struct | `public, readonly` | 无显式基类/接口 | 34-49 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `PlanarJointLimits` | struct | `public, readonly` | 无显式基类/接口 | 52-102 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `PlanarIkStatus` | enum | `public` | 无显式基类/接口 | 104-110 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `PlanarIkProjectionReason` | enum | `public` | 无显式基类/接口 | 112-118 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `PlanarIkResult` | struct | `public, readonly` | 无显式基类/接口 | 120-152 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `PlanarSceneGeometryValidation` | struct | `public, readonly` | 无显式基类/接口 | 154-179 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| `PlanarArmKinematics` | class | `public, static` | 无显式基类/接口 | 185-438 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |

### `PlanarArmGeometry`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `PlanarArmGeometry` |
| 所在文件 | `Scripts/Core/Kinematics/PlanarArmKinematics.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 7 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `PlanarJointPose`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `PlanarJointPose` |
| 所在文件 | `Scripts/Core/Kinematics/PlanarArmKinematics.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 5 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `PlanarJointLimits`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `PlanarJointLimits` |
| 所在文件 | `Scripts/Core/Kinematics/PlanarArmKinematics.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 8 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `PlanarIkStatus`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `PlanarIkStatus` |
| 所在文件 | `Scripts/Core/Kinematics/PlanarArmKinematics.cs` |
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

#### 枚举成员

[代码事实] `PlanarIkStatus` 表示 有限的离散配置或结果集合。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `Exact` | 按声明顺序 | [代码事实] `PlanarIkStatus` 中名为 `Exact` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `PlanarArmKinematics.cs:L130, TransferActionZeroProfile.cs:L279`；进入/离开条件由这些分支决定。 |
| `Projected` | 按声明顺序 | [代码事实] `PlanarIkStatus` 中名为 `Projected` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `PlanarArmKinematics.cs:L130`；进入/离开条件由这些分支决定。 |
| `JointLimitViolation` | 按声明顺序 | [代码事实] `PlanarIkStatus` 中名为 `JointLimitViolation` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `PlanarArmKinematics.cs:L353`；进入/离开条件由这些分支决定。 |
| `InvalidInput` | 按声明顺序 | [代码事实] `PlanarIkStatus` 中名为 `InvalidInput` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `PlanarArmKinematics.cs:L220`；进入/离开条件由这些分支决定。 |

### `PlanarIkProjectionReason`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `PlanarIkProjectionReason` |
| 所在文件 | `Scripts/Core/Kinematics/PlanarArmKinematics.cs` |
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

#### 枚举成员

[代码事实] `PlanarIkProjectionReason` 表示 有限的离散配置或结果集合。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `None` | 按声明顺序 | [代码事实] 未指定机械臂、能力或空标志。 | [代码事实] 见 `PlanarArmKinematics.cs:L221`；进入/离开条件由这些分支决定。 |
| `OuterReach` | 按声明顺序 | [代码事实] `PlanarIkProjectionReason` 中名为 `OuterReach` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `PlanarArmKinematics.cs:L267`；进入/离开条件由这些分支决定。 |
| `InnerReach` | 按声明顺序 | [代码事实] `PlanarIkProjectionReason` 中名为 `InnerReach` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `PlanarArmKinematics.cs:L273`；进入/离开条件由这些分支决定。 |
| `DegenerateDirection` | 按声明顺序 | [代码事实] `PlanarIkProjectionReason` 中名为 `DegenerateDirection` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `PlanarArmKinematics.cs:L256`；进入/离开条件由这些分支决定。 |

### `PlanarIkResult`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `PlanarIkResult` |
| 所在文件 | `Scripts/Core/Kinematics/PlanarArmKinematics.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 10 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `PlanarSceneGeometryValidation`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `PlanarSceneGeometryValidation` |
| 所在文件 | `Scripts/Core/Kinematics/PlanarArmKinematics.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 5 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `PlanarArmKinematics`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `PlanarArmKinematics` |
| 所在文件 | `Scripts/Core/Kinematics/PlanarArmKinematics.cs` |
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

## 6. 继承、组合和引用关系

- [代码事实] `PlanarArmGeometry` 没有显式基类或接口。
- [代码事实] `PlanarJointPose` 没有显式基类或接口。
- [代码事实] `PlanarJointLimits` 没有显式基类或接口。
- [代码事实] `PlanarIkStatus` 没有显式基类或接口。
- [代码事实] `PlanarIkProjectionReason` 没有显式基类或接口。
- [代码事实] `PlanarIkResult` 没有显式基类或接口。
- [代码事实] `PlanarSceneGeometryValidation` 没有显式基类或接口。
- [代码事实] `PlanarArmKinematics` 没有显式基类或接口。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`PlanarArmGeometry`。
- [代码事实] 方法中显式创建：`PlanarIkResult`、`PlanarJointLimits`、`PlanarSceneGeometryValidation`、`Vector2`。
- [工程推断] 此文件通过参数、返回值或字段与主控制器协作；组合关系与继承关系需要分开理解。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `Link1Length` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Link1Length` 对应的配置、结构化结果或运行数据。 | `PlanarArmGeometry.PlanarArmGeometry@L15, PlanarSceneGeometryValidation.ToString@L176, PlanarArmKinematics.Forward@L190, PlanarArmKinematics.WristPosition@L197, PlanarArmKinematics…` | `PlanarArmGeometry.PlanarArmGeometry@L15` | 对象实例生命周期 |
| `Link2Length` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Link2Length` 对应的配置、结构化结果或运行数据。 | `PlanarArmGeometry.PlanarArmGeometry@L15, PlanarSceneGeometryValidation.ToString@L176, PlanarArmKinematics.Forward@L190, PlanarArmKinematics.WristPosition@L197, PlanarArmKinematics…` | `PlanarArmGeometry.PlanarArmGeometry@L15` | 对象实例生命周期 |
| `ToolLocalOffset` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `ToolLocalOffset` 对应的配置、结构化结果或运行数据。 | `PlanarArmGeometry.PlanarArmGeometry@L15, PlanarSceneGeometryValidation.ToString@L176, PlanarArmKinematics.Forward@L190, PlanarArmKinematics.Solve@L203, PlanarArmKinematics.Validat…` | `PlanarArmGeometry.PlanarArmGeometry@L15` | 对象实例生命周期 |
| `ReachEpsilon` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `PlanarArmGeometry.PlanarArmGeometry@L15, PlanarArmKinematics.ValidateSceneGeometry@L379` | `PlanarArmGeometry.PlanarArmGeometry@L15` | 对象实例生命周期 |
| `IsValid` | `bool` | `property` / `public` | `float.IsFinite(Link1Length) && Link1Length > 0f &&         float.IsFinite(Link2Length) && Link2Leng…` | [代码事实] 保存 `IsValid` 对应的配置、结构化结果或运行数据。 | `PlanarSceneGeometryValidation.PlanarSceneGeometryValidation@L162, PlanarSceneGeometryValidation.ToString@L176, PlanarArmKinematics.Solve@L203, PlanarArmKinematics.ValidateSceneGeo…` | `PlanarSceneGeometryValidation.PlanarSceneGeometryValidation@L162` | 对象实例生命周期 |
| `MinWristReach` | `float` | `property` / `public` | `Mathf.Abs(Link1Length - Link2Length) + ReachEpsilon` | [代码事实] 保存 `MinWristReach` 对应的配置、结构化结果或运行数据。 | `PlanarArmKinematics.Solve@L203` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `MaxWristReach` | `float` | `property` / `public` | `Link1Length + Link2Length - ReachEpsilon` | [代码事实] 保存 `MaxWristReach` 对应的配置、结构化结果或运行数据。 | `PlanarArmKinematics.Solve@L203` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Zero` | `PlanarJointPose` | `property` / `public` | `new(0f, 0f, 0f)` | [代码事实] 保存 `Zero` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Theta1` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Theta1` 对应的配置、结构化结果或运行数据。 | `PlanarJointPose.PlanarJointPose@L43, PlanarJointLimits.Contains@L93, PlanarArmKinematics.Forward@L190, PlanarArmKinematics.WristPosition@L197, PlanarArmKinematics.Solve@L203` | `PlanarJointPose.PlanarJointPose@L43` | 对象实例生命周期 |
| `Theta2` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Theta2` 对应的配置、结构化结果或运行数据。 | `PlanarJointPose.PlanarJointPose@L43, PlanarJointLimits.Contains@L93, PlanarArmKinematics.Forward@L190, PlanarArmKinematics.WristPosition@L197, PlanarArmKinematics.Solve@L203` | `PlanarJointPose.PlanarJointPose@L43` | 对象实例生命周期 |
| `Theta3` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Theta3` 对应的配置、结构化结果或运行数据。 | `PlanarJointPose.PlanarJointPose@L43, PlanarJointLimits.Contains@L93, PlanarArmKinematics.Solve@L203` | `PlanarJointPose.PlanarJointPose@L43` | 对象实例生命周期 |
| `ToolAngle` | `float` | `property` / `public` | `Theta1 + Theta2 + Theta3` | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `PlanarArmKinematics.Forward@L190` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Unbounded` | `PlanarJointLimits` | `property` / `public` | `new(false, 0f, 0f, 0f, 0f, 0f, 0f)` | [代码事实] 保存 `Unbounded` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `Enabled` | `bool` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Enabled` 对应的配置、结构化结果或运行数据。 | `PlanarJointLimits.PlanarJointLimits@L72, PlanarJointLimits.Contains@L93` | `PlanarJointLimits.PlanarJointLimits@L72` | 对象实例生命周期 |
| `Theta1Min` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Theta1Min` 对应的配置、结构化结果或运行数据。 | `PlanarJointLimits.PlanarJointLimits@L72, PlanarJointLimits.Contains@L93` | `PlanarJointLimits.PlanarJointLimits@L72` | 对象实例生命周期 |
| `Theta1Max` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Theta1Max` 对应的配置、结构化结果或运行数据。 | `PlanarJointLimits.PlanarJointLimits@L72, PlanarJointLimits.Contains@L93` | `PlanarJointLimits.PlanarJointLimits@L72` | 对象实例生命周期 |
| `Theta2Min` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Theta2Min` 对应的配置、结构化结果或运行数据。 | `PlanarJointLimits.PlanarJointLimits@L72, PlanarJointLimits.Contains@L93` | `PlanarJointLimits.PlanarJointLimits@L72` | 对象实例生命周期 |
| `Theta2Max` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Theta2Max` 对应的配置、结构化结果或运行数据。 | `PlanarJointLimits.PlanarJointLimits@L72, PlanarJointLimits.Contains@L93` | `PlanarJointLimits.PlanarJointLimits@L72` | 对象实例生命周期 |
| `Theta3Min` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Theta3Min` 对应的配置、结构化结果或运行数据。 | `PlanarJointLimits.PlanarJointLimits@L72, PlanarJointLimits.Contains@L93` | `PlanarJointLimits.PlanarJointLimits@L72` | 对象实例生命周期 |
| `Theta3Max` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Theta3Max` 对应的配置、结构化结果或运行数据。 | `PlanarJointLimits.PlanarJointLimits@L72, PlanarJointLimits.Contains@L93` | `PlanarJointLimits.PlanarJointLimits@L72` | 对象实例生命周期 |
| `Status` | `PlanarIkStatus` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Status` 对应的配置、结构化结果或运行数据。 | `PlanarIkResult.PlanarIkResult@L133` | `PlanarIkResult.PlanarIkResult@L133` | 对象实例生命周期 |
| `ProjectionReason` | `PlanarIkProjectionReason` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `ProjectionReason` 对应的配置、结构化结果或运行数据。 | `PlanarIkResult.PlanarIkResult@L133` | `PlanarIkResult.PlanarIkResult@L133` | 对象实例生命周期 |
| `RequestedTarget` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `RequestedTarget` 对应的配置、结构化结果或运行数据。 | `PlanarIkResult.PlanarIkResult@L133` | `PlanarIkResult.PlanarIkResult@L133` | 对象实例生命周期 |
| `EffectiveTarget` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `EffectiveTarget` 对应的配置、结构化结果或运行数据。 | `PlanarIkResult.PlanarIkResult@L133` | `PlanarIkResult.PlanarIkResult@L133` | 对象实例生命周期 |
| `Pose` | `PlanarJointPose` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Pose` 对应的配置、结构化结果或运行数据。 | `PlanarIkResult.PlanarIkResult@L133` | `PlanarIkResult.PlanarIkResult@L133` | 对象实例生命周期 |
| `ProjectionResidual` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `ProjectionResidual` 对应的配置、结构化结果或运行数据。 | `PlanarIkResult.PlanarIkResult@L133` | `PlanarIkResult.PlanarIkResult@L133` | 对象实例生命周期 |
| `PositionResidual` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `PlanarIkResult.PlanarIkResult@L133` | `PlanarIkResult.PlanarIkResult@L133` | 对象实例生命周期 |
| `PhysicalBendSign` | `int` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `PhysicalBendSign` 对应的配置、结构化结果或运行数据。 | `PlanarIkResult.PlanarIkResult@L133, PlanarArmKinematics.Solve@L203` | `PlanarIkResult.PlanarIkResult@L133` | 对象实例生命周期 |
| `Success` | `bool` | `property` / `public` | `Status is PlanarIkStatus.Exact or PlanarIkStatus.Projected` | [代码事实] 保存 `Success` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `WasProjected` | `bool` | `property` / `public` | `Status == PlanarIkStatus.Projected` | [代码事实] 保存 `WasProjected` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `IsValid` | `bool` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `IsValid` 对应的配置、结构化结果或运行数据。 | `PlanarSceneGeometryValidation.PlanarSceneGeometryValidation@L162, PlanarSceneGeometryValidation.ToString@L176, PlanarArmKinematics.Solve@L203, PlanarArmKinematics.ValidateSceneGeo…` | `PlanarSceneGeometryValidation.PlanarSceneGeometryValidation@L162` | 对象实例生命周期 |
| `MeasuredGeometry` | `PlanarArmGeometry` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `MeasuredGeometry` 对应的配置、结构化结果或运行数据。 | `PlanarSceneGeometryValidation.PlanarSceneGeometryValidation@L162, PlanarSceneGeometryValidation.ToString@L176` | `PlanarSceneGeometryValidation.PlanarSceneGeometryValidation@L162` | 对象实例生命周期 |
| `Link1Error` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存失败原因或诊断文本，供停止流程和测试断言读取。 | `PlanarSceneGeometryValidation.PlanarSceneGeometryValidation@L162, PlanarSceneGeometryValidation.ToString@L176` | `PlanarSceneGeometryValidation.PlanarSceneGeometryValidation@L162` | 对象实例生命周期 |
| `Link2Error` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存失败原因或诊断文本，供停止流程和测试断言读取。 | `PlanarSceneGeometryValidation.PlanarSceneGeometryValidation@L162, PlanarSceneGeometryValidation.ToString@L176` | `PlanarSceneGeometryValidation.PlanarSceneGeometryValidation@L162` | 对象实例生命周期 |
| `ToolOffsetError` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存失败原因或诊断文本，供停止流程和测试断言读取。 | `PlanarSceneGeometryValidation.PlanarSceneGeometryValidation@L162, PlanarSceneGeometryValidation.ToString@L176` | `PlanarSceneGeometryValidation.PlanarSceneGeometryValidation@L162` | 对象实例生命周期 |
| `ScoreTieBreak` | `float` | `constant` / `private` | `0.01f` | [代码事实] 保存 `ScoreTieBreak` 对应的配置、结构化结果或运行数据。 | `PlanarArmKinematics.Solve@L203` | [待确认] 静态扫描未定位 | 编译期常量 |
| `EquivalentTurns` | `int` | `constant` / `private` | `2` | [代码事实] 保存 `EquivalentTurns` 对应的配置、结构化结果或运行数据。 | `PlanarArmKinematics.Solve@L203` | [待确认] 静态扫描未定位 | 编译期常量 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public PlanarArmGeometry(float link1Length, float link2Length, Vector2 toolLocalOffset, float reachEpsilon = 0.5f)` | 15-21 | `public` / instance | `(constructor)` | [代码事实] 实现 `PlanarArmGeometry` 对应的局部计算、状态转换或辅助操作。 |
| `public PlanarJointPose(float theta1, float theta2, float theta3)` | 43-48 | `public` / instance | `(constructor)` | [代码事实] 实现 `PlanarJointPose` 对应的局部计算、状态转换或辅助操作。 |
| `public PlanarJointLimits( float theta1Min, float theta1Max, float theta2Min, float theta2Max, float theta3Min, float theta3Max) : this(true, theta1Min, theta1Max, theta2Min, theta2Max, theta3Min, theta3Max)` | 64-70 | `public` / instance | `(constructor)` | [代码事实] 实现 `PlanarJointLimits` 对应的局部计算、状态转换或辅助操作。 |
| `private PlanarJointLimits( bool enabled, float theta1Min, float theta1Max, float theta2Min, float theta2Max, float theta3Min, float theta3Max)` | 72-85 | `private` / instance | `(constructor)` | [代码事实] 实现 `PlanarJointLimits` 对应的局部计算、状态转换或辅助操作。 |
| `public static PlanarJointLimits Symmetric(float absoluteLimit)` | 87-91 | `public` / static | `PlanarJointLimits` | [代码事实] 实现 `Symmetric` 对应的局部计算、状态转换或辅助操作。 |
| `public bool Contains(PlanarJointPose pose, float tolerance = 0.00001f)` | 93-101 | `public` / instance | `bool` | [代码事实] 实现 `Contains` 对应的局部计算、状态转换或辅助操作。 |
| `public PlanarIkResult( PlanarIkStatus status, PlanarIkProjectionReason projectionReason, Vector2 requestedTarget, Vector2 effectiveTarget, PlanarJointPose pose, float projectionResidual, float positionResidual, int physicalBendSign)` | 133-151 | `public` / instance | `(constructor)` | [代码事实] 实现 `PlanarIkResult` 对应的局部计算、状态转换或辅助操作。 |
| `public PlanarSceneGeometryValidation( bool isValid, PlanarArmGeometry measuredGeometry, float link1Error, float link2Error, float toolOffsetError)` | 162-174 | `public` / instance | `(constructor)` | [代码事实] 实现 `PlanarSceneGeometryValidation` 对应的局部计算、状态转换或辅助操作。 |
| `public override string ToString()` | 176-178 | `public` / instance | `string` | [代码事实] 在坐标、角度或表示形式之间转换。 |
| `public static Vector2 Forward(PlanarArmGeometry geometry, PlanarJointPose pose, Vector2 basePosition)` | 190-195 | `public` / static | `Vector2` | [代码事实] 实现 `Forward` 对应的局部计算、状态转换或辅助操作。 |
| `public static Vector2 WristPosition(PlanarArmGeometry geometry, PlanarJointPose pose, Vector2 basePosition)` | 197-201 | `public` / static | `Vector2` | [代码事实] 实现 `WristPosition` 对应的局部计算、状态转换或辅助操作。 |
| `public static PlanarIkResult Solve( PlanarArmGeometry geometry, Vector2 requestedTarget, Vector2 basePosition, float toolAngle, PlanarJointPose reference, int preferredBendSign, PlanarJointLimits limits, Vector2 fallbackDirection = default, bool forcePreferredBend = false)` | 203-377 | `public` / static | `PlanarIkResult` | [代码事实] 实现 `Solve` 对应的局部计算、状态转换或辅助操作。 |
| `public static PlanarSceneGeometryValidation ValidateSceneGeometry( PlanarArmGeometry configured, Vector2 joint3LocalPosition, Vector2 joint4LocalPosition, Vector2 endEffectorLocalPosition, Vector2 pickupLocalOffset, float tolerance = 0.25f)` | 379-398 | `public` / static | `PlanarSceneGeometryValidation` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `public static Vector2 Rotate(Vector2 vector, float angle)` | 400-405 | `public` / static | `Vector2` | [代码事实] 实现 `Rotate` 对应的局部计算、状态转换或辅助操作。 |
| `public static float WrapAngle(float angle)` | 407-412 | `public` / static | `float` | [代码事实] 实现 `WrapAngle` 对应的局部计算、状态转换或辅助操作。 |
| `public static float UnwrapNear(float reference, float angle)` | 414-414 | `public` / static | `float` | [代码事实] 实现 `UnwrapNear` 对应的局部计算、状态转换或辅助操作。 |
| `public static int PhysicalBendSign(float bend)` | 416-422 | `public` / static | `int` | [代码事实] 实现 `PhysicalBendSign` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 AngleVector(float angle)` | 424-424 | `private` / static | `Vector2` | [代码事实] 实现 `AngleVector` 对应的局部计算、状态转换或辅助操作。 |
| `private static bool IsFinite(Vector2 value)` | 426-426 | `private` / static | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| `private static Vector2 SafeNormalize(Vector2 vector, Vector2 fallback)` | 428-435 | `private` / static | `Vector2` | [代码事实] 实现 `SafeNormalize` 对应的局部计算、状态转换或辅助操作。 |
| `private static int NormalizeSign(int sign)` | 437-437 | `private` / static | `int` | [代码事实] 实现 `NormalizeSign` 对应的局部计算、状态转换或辅助操作。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-7 | `using Godot; / using System;` | [代码事实] 引入本块所需命名空间。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 8-9 | `public readonly struct PlanarArmGeometry` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 10-10 | `public float Link1Length { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 11-11 | `public float Link2Length { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 12-12 | `public Vector2 ToolLocalOffset { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 13-14 | `public float ReachEpsilon { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 23-29 | `public bool IsValid => / float.IsFinite(Link1Length) && Link1Length > 0f && / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 30-30 | `public float MinWristReach => Mathf.Abs(Link1Length - Link2Length) + ReachEpsilon;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 31-33 | `public float MaxWristReach => Link1Length + Link2Length - ReachEpsilon;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 34-35 | `public readonly struct PlanarJointPose` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 36-37 | `public static PlanarJointPose Zero => new(0f, 0f, 0f);` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 38-38 | `public float Theta1 { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 39-39 | `public float Theta2 { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 40-40 | `public float Theta3 { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 41-42 | `public float ToolAngle => Theta1 + Theta2 + Theta3;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 52-53 | `public readonly struct PlanarJointLimits` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 54-55 | `public static PlanarJointLimits Unbounded => new(false, 0f, 0f, 0f, 0f, 0f, 0f);` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 56-56 | `public bool Enabled { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 57-57 | `public float Theta1Min { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 58-58 | `public float Theta1Max { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 59-59 | `public float Theta2Min { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 60-60 | `public float Theta2Max { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 61-61 | `public float Theta3Min { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 62-63 | `public float Theta3Max { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 104-111 | `public enum PlanarIkStatus / Exact, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 112-119 | `public enum PlanarIkProjectionReason / None, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 120-121 | `public readonly struct PlanarIkResult` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 122-122 | `public PlanarIkStatus Status { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 123-123 | `public PlanarIkProjectionReason ProjectionReason { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 124-124 | `public Vector2 RequestedTarget { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 125-125 | `public Vector2 EffectiveTarget { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 126-126 | `public PlanarJointPose Pose { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 127-127 | `public float ProjectionResidual { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 128-128 | `public float PositionResidual { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 129-129 | `public int PhysicalBendSign { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 130-130 | `public bool Success => Status is PlanarIkStatus.Exact or PlanarIkStatus.Projected;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 131-132 | `public bool WasProjected => Status == PlanarIkStatus.Projected;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 154-155 | `public readonly struct PlanarSceneGeometryValidation` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 156-156 | `public bool IsValid { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 157-157 | `public PlanarArmGeometry MeasuredGeometry { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 158-158 | `public float Link1Error { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 159-159 | `public float Link2Error { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 160-161 | `public float ToolOffsetError { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 185-186 | `public static class PlanarArmKinematics` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 187-187 | `private const float ScoreTieBreak = 0.01f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 188-189 | `private const int EquivalentTurns = 2;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public PlanarArmGeometry(float link1Length, float link2Length, Vector2 toolLocalOffset, float reachEpsilon = 0.5f)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PlanarArmGeometry` |
| 行号 | `PlanarArmKinematics.cs:L15-L21` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `float link1Length`<br>`float link2Length`<br>`Vector2 toolLocalOffset`<br>`float reachEpsilon = 0.5f` |
| 主要作用 | [代码事实] 实现 `PlanarArmGeometry` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Link1Length, Link2Length, ToolLocalOffset, ReachEpsilon` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 15-21 | `public PlanarArmGeometry(float link1Length, float link2Length, Vector2 toolLocalOffset, float reachEpsilon = 0.5f) / Link1Length = link1Length; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public PlanarJointPose(float theta1, float theta2, float theta3)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PlanarJointPose` |
| 行号 | `PlanarArmKinematics.cs:L43-L48` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `float theta1`<br>`float theta2`<br>`float theta3` |
| 主要作用 | [代码事实] 实现 `PlanarJointPose` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Theta1, Theta2, Theta3` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 43-48 | `public PlanarJointPose(float theta1, float theta2, float theta3) / Theta1 = theta1; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public PlanarJointLimits( float theta1Min, float theta1Max, float theta2Min, float theta2Max, float theta3Min, float theta3Max) : this(true, theta1Min, theta1Max, theta2Min, theta2Max, theta3Min, theta3Max)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PlanarJointLimits` |
| 行号 | `PlanarArmKinematics.cs:L64-L70` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `float theta1Min`<br>`float theta1Max`<br>`float theta2Min`<br>`float theta2Max`<br>`float theta3Min`<br>`float theta3Max` |
| 主要作用 | [代码事实] 实现 `PlanarJointLimits` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 64-70 | `public PlanarJointLimits( / float theta1Min, float theta1Max, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private PlanarJointLimits( bool enabled, float theta1Min, float theta1Max, float theta2Min, float theta2Max, float theta3Min, float theta3Max)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PlanarJointLimits` |
| 行号 | `PlanarArmKinematics.cs:L72-L85` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `bool enabled`<br>`float theta1Min`<br>`float theta1Max`<br>`float theta2Min`<br>`float theta2Max`<br>`float theta3Min`<br>`float theta3Max` |
| 主要作用 | [代码事实] 实现 `PlanarJointLimits` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Enabled, Theta1Min, Theta1Max, Theta2Min, Theta2Max, Theta3Min, Theta3Max` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 72-83 | `private PlanarJointLimits( / bool enabled, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 84-85 | `Theta3Max = theta3Max;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public static PlanarJointLimits Symmetric(float absoluteLimit)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Symmetric` |
| 行号 | `PlanarArmKinematics.cs:L87-L91` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `PlanarJointLimits` |
| 参数 | `float absoluteLimit` |
| 主要作用 | [代码事实] 实现 `Symmetric` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `PlanarJointLimits` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Abs` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 87-91 | `public static PlanarJointLimits Symmetric(float absoluteLimit) / float limit = Mathf.Abs(absoluteLimit); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public bool Contains(PlanarJointPose pose, float tolerance = 0.00001f)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Contains` |
| 行号 | `PlanarArmKinematics.cs:L93-L101` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `PlanarJointPose pose`<br>`float tolerance = 0.00001f` |
| 主要作用 | [代码事实] 实现 `Contains` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `ProceduralTransferHeadlessSmoke._Process@L37, PlanarArmKinematics.Solve@L203, TransferJointSpaceRadialPlanner.TryValidateCommon@L496, TransferJointSpaceRadialPlanner.ValidatePath@L627` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 93-96 | `public bool Contains(PlanarJointPose pose, float tolerance = 0.00001f) / if (!Enabled) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 98-101 | `return pose.Theta1 >= Theta1Min - tolerance && pose.Theta1 <= Theta1Max + tolerance && / pose.Theta2 >= Theta2Min - tolerance && pose.Theta2 <= Theta…` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public PlanarIkResult( PlanarIkStatus status, PlanarIkProjectionReason projectionReason, Vector2 requestedTarget, Vector2 effectiveTarget, PlanarJointPose pose, float projectionResidual, float positionResidual, int physicalBendSign)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PlanarIkResult` |
| 行号 | `PlanarArmKinematics.cs:L133-L151` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `PlanarIkStatus status`<br>`PlanarIkProjectionReason projectionReason`<br>`Vector2 requestedTarget`<br>`Vector2 effectiveTarget`<br>`PlanarJointPose pose`<br>`float projectionResidual`<br>`float positionResidual`<br>`int physicalBendSign` |
| 主要作用 | [代码事实] 实现 `PlanarIkResult` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Status, ProjectionReason, RequestedTarget, EffectiveTarget, Pose, ProjectionResidual, PositionResidual, PhysicalBendSign` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 133-144 | `public PlanarIkResult( / PlanarIkStatus status, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 145-151 | `RequestedTarget = requestedTarget; / EffectiveTarget = effectiveTarget; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public PlanarSceneGeometryValidation( bool isValid, PlanarArmGeometry measuredGeometry, float link1Error, float link2Error, float toolOffsetError)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PlanarSceneGeometryValidation` |
| 行号 | `PlanarArmKinematics.cs:L162-L174` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `bool isValid`<br>`PlanarArmGeometry measuredGeometry`<br>`float link1Error`<br>`float link2Error`<br>`float toolOffsetError` |
| 主要作用 | [代码事实] 实现 `PlanarSceneGeometryValidation` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `IsValid, MeasuredGeometry, Link1Error, Link2Error, ToolOffsetError` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 162-173 | `public PlanarSceneGeometryValidation( / bool isValid, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 174-174 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public override string ToString()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ToString` |
| 行号 | `PlanarArmKinematics.cs:L176-L178` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `string` |
| 参数 | 无 |
| 主要作用 | [代码事实] 在坐标、角度或表示形式之间转换。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.SourceStation@L388, TransferMaskArmMotionTrace.TargetStation@L406, TransferMaskArmMotionTrace.WriteCsvRow@L462, TransferMaskArmMotionTrace.AppendArm@L498, TransferMaskArmMotionTrace.Add@L586, TransferMaskArmMotionTrace.Add@L591, TransferMaskArmMotionTrace.Add@L598, TransferMaskArmMotionTrace.WriteMetadata@L654, TransferMaskArmMotionTrace.WriteAnalysis@L684, TransferMaskArmMotionTrace.F@L1037, TransferMaskDemoController.ValidateRigGeometryAgainstProfile@L590, TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferMaskDemoController.TryValidateArm2WristTopology@L2990, TransferMaskDemoController.StopForArm2MotionError@L3083, TransferMaskDemoController.TryGetArm1MoverAtStationDock@L3185, TransferMaskDemoController.TryGetArm1ParkPoseForStation@L3306, TransferMaskDemoController.TryGetArm1MoverForSample@L3564, TransferMaskDemoController.StopForArm1BaseError@L3651, TransferStationNode._Ready@L16, ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToJson@L535, ProbeResult.Append@L593, ProbeResult.Append@L606, ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325, ProceduralInlinePlannerValidation.SaveCsv@L539, ValidationRow.ToCsv@L843, ValidationRow.Number@L879` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 176-178 | `public override string ToString() => / $"valid={IsValid}, errors=(L1:{Link1Error:F3}, L2:{Link2Error:F3}, tool:{ToolOffsetError:F3}), " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public static Vector2 Forward(PlanarArmGeometry geometry, PlanarJointPose pose, Vector2 basePosition)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Forward` |
| 行号 | `PlanarArmKinematics.cs:L190-L195` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `PlanarArmGeometry geometry`<br>`PlanarJointPose pose`<br>`Vector2 basePosition` |
| 主要作用 | [代码事实] 实现 `Forward` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `AngleVector, Rotate` |
| 被谁调用 | [代码事实] `TransferArm2FoldedHomeMotion.FromPose@L346, TransferMaskDemoController.ValidateArm2FoldedHomeMotionSamples@L1141, TransferMaskDemoController.ApplyArm2FoldedHomePose@L2511, TransferMaskDemoController.TryBuildArm1StationPath@L3350, TransferMaskDemoController.TryBuildArm1CanonicalActionZeroPose@L3484, TransferStationMotionPlanner.ValidatePath@L516, PlanarArmKinematics.Solve@L203, TransferActionZeroResolver.TryResolve@L187, TransferJointSpaceRadialPath.SampleByParameter@L175` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 由关节角和连杆长度重建 TCP，用于显示或残差校验。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 190-195 | `public static Vector2 Forward(PlanarArmGeometry geometry, PlanarJointPose pose, Vector2 basePosition) / Vector2 joint3 = basePosition + AngleVector(p…` | [代码事实] 执行正运动学或残差复核；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public static Vector2 WristPosition(PlanarArmGeometry geometry, PlanarJointPose pose, Vector2 basePosition)`

| 项目 | 内容 |
|---|---|
| 方法名 | `WristPosition` |
| 行号 | `PlanarArmKinematics.cs:L197-L201` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `PlanarArmGeometry geometry`<br>`PlanarJointPose pose`<br>`Vector2 basePosition` |
| 主要作用 | [代码事实] 实现 `WristPosition` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `AngleVector` |
| 被谁调用 | [代码事实] `TransferArm2FoldedHomeMotion.FromPose@L346, TransferActionZeroResolver.TryResolve@L187, TransferJointSpaceRadialPath.SampleByParameter@L175, TransferJointSpaceRadialPlanner.TryValidateCommon@L496, TransferJointSpaceRadialPlanner.SignedWristDistance@L708` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 197-201 | `public static Vector2 WristPosition(PlanarArmGeometry geometry, PlanarJointPose pose, Vector2 basePosition) / Vector2 joint3 = basePosition + AngleVe…` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public static PlanarIkResult Solve( PlanarArmGeometry geometry, Vector2 requestedTarget, Vector2 basePosition, float toolAngle, PlanarJointPose reference, int preferredBendSign, PlanarJointLimits limits, Vector2 fallbackDirection = default, bool forcePreferredBend = false)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Solve` |
| 行号 | `PlanarArmKinematics.cs:L203-L377` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `PlanarIkResult` |
| 参数 | `PlanarArmGeometry geometry`<br>`Vector2 requestedTarget`<br>`Vector2 basePosition`<br>`float toolAngle`<br>`PlanarJointPose reference`<br>`int preferredBendSign`<br>`PlanarJointLimits limits`<br>`Vector2 fallbackDirection = default`<br>`bool forcePreferredBend = false` |
| 主要作用 | [代码事实] 实现 `Solve` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `PlanarIkResult` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `effectiveDirection, effectiveDistance, projectionReason, sign, score, foundAny, bestAnyScore, bestAny, foundWithinLimits, bestLimitedScore, bestLimited, k1, k2, k3` |
| 调用的方法 | [代码事实] `IsFinite, float.IsFinite, PhysicalBendSign, Rotate, requestedWristOffset.Length, requestedWristOffset.LengthSquared, SafeNormalize, AngleVector, Mathf.Acos, Mathf.Clamp, NormalizeSign, effectiveWristOffset.Angle, Mathf.Atan2, Mathf.Sin, Mathf.Cos, Mathf.Abs, limits.Contains, requestedTarget.DistanceTo, Forward(geometry, bestAny, basePosition).DistanceTo, Forward, Forward(geometry, bestLimited, basePosition).DistanceTo` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferMaskDemoController.TryBuildArm1Pose@L3248, TransferStationMotionPlanner.TryBuild@L303, TransferStationMotionPlanner.ValidatePath@L516, TransferActionZeroResolver.TryResolve@L187` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 由关节角和连杆长度重建 TCP，用于显示或残差校验。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 203-214 | `public static PlanarIkResult Solve( / PlanarArmGeometry geometry, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 215-226 | `!IsFinite(requestedTarget) \|\| / !IsFinite(basePosition) \|\| / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 227-238 | `PhysicalBendSign(reference.Theta2)); / Vector2 rotatedToolOffset = Rotate(geometry.ToolLocalOffset, toolAngle); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 239-244 | `requestedTarget, / reference, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 246-248 | `float effectiveDistance = requestedDistance; / Vector2 effectiveDirection; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 250-261 | `if (requestedWristOffset.LengthSquared() <= 0.0000001f) / effectiveDirection = SafeNormalize(fallbackDirection, AngleVector(toolAngle)); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 262-273 | `if (effectiveDistance > geometry.MaxWristReach) / effectiveDistance = geometry.MaxWristReach; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 274-281 | `Vector2 effectiveWristOffset = effectiveDirection * effectiveDistance; / Vector2 effectiveTarget = basePosition + effectiveWristOffset + rotatedToolO…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 283-288 | `bool foundAny = false; / bool foundWithinLimits = false; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 290-293 | `for (int sign = -1; sign <= 1; sign += 2) / if (forcePreferredBend && sign != NormalizeSign(preferredBendSign)) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 295-302 | `float bend = sign * bendAbs; / float alpha = effectiveWristOffset.Angle(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 304-315 | `for (int k1 = -EquivalentTurns; k1 <= EquivalentTurns; k1++) / for (int k2 = -EquivalentTurns; k2 <= EquivalentTurns; k2++) / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 317-325 | `if (PhysicalBendSign(candidate.Theta2) != NormalizeSign(preferredBendSign)) / score += ScoreTieBreak; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 327-334 | `if (limits.Contains(candidate) && score < bestLimitedScore) / foundWithinLimits = true; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 336-347 | `if (!foundAny) / return new PlanarIkResult( / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 349-360 | `if (!foundWithinLimits) / float unconstrainedResidual = Forward(geometry, bestAny, basePosition).DistanceTo(effectiveTarget); / …` | [代码事实] 检查条件并选择失败或分支路径；执行正运动学或残差复核；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 361-366 | `float positionResidual = Forward(geometry, bestLimited, basePosition).DistanceTo(effectiveTarget); / PlanarIkStatus status = projectionReason == Plan…` | [代码事实] 执行正运动学或残差复核；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 368-377 | `return new PlanarIkResult( / status, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public static PlanarSceneGeometryValidation ValidateSceneGeometry( PlanarArmGeometry configured, Vector2 joint3LocalPosition, Vector2 joint4LocalPosition, Vector2 endEffectorLocalPosition, Vector2 pickupLocalOffset, float tolerance = 0.25f)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateSceneGeometry` |
| 行号 | `PlanarArmKinematics.cs:L379-L398` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `PlanarSceneGeometryValidation` |
| 参数 | `PlanarArmGeometry configured`<br>`Vector2 joint3LocalPosition`<br>`Vector2 joint4LocalPosition`<br>`Vector2 endEffectorLocalPosition`<br>`Vector2 pickupLocalOffset`<br>`float tolerance = 0.25f` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 返回 `PlanarSceneGeometryValidation` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `joint3LocalPosition.Length, joint4LocalPosition.Length, Mathf.Abs, configured.ToolLocalOffset.DistanceTo` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateRigGeometryAgainstProfile@L590` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 379-390 | `public static PlanarSceneGeometryValidation ValidateSceneGeometry( / PlanarArmGeometry configured, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 391-398 | `configured.ReachEpsilon); / float link1Error = Mathf.Abs(configured.Link1Length - measured.Link1Length); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public static Vector2 Rotate(Vector2 vector, float angle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Rotate` |
| 行号 | `PlanarArmKinematics.cs:L400-L405` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `Vector2 vector`<br>`float angle` |
| 主要作用 | [代码事实] 实现 `Rotate` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Cos, Mathf.Sin` |
| 被谁调用 | [代码事实] `TransferActionZeroConstraint.TryValidate@L33, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TrySolvePose@L3665, TransferMaskDemoController.ComputeEndEffectorPosition@L3750, TransferMaskDemoController.PickupGlobalPosition@L3779, ProceduralTransferController.DrawPlannerArrow@L699, ProceduralTransferController.TryEvaluateUnclampedReachability@L1934, ProceduralTransferController.SelectBendPreferenceForHome@L2570, ProceduralTransferController.SolveIk@L2739, ProceduralTransferController.PickupGlobalPosition@L3012, ProceduralTransferController.ComputeEndEffectorPosition@L3021, PlanarArmKinematics.Forward@L190, PlanarArmKinematics.Solve@L203, TransferActionZeroResolver.TryResolve@L187, TransferWristTopologyGuard.TryEvaluate@L49, TransferJointSpaceRadialPlanner.TryCreateForTargetTcpRadius@L263` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 400-405 | `public static Vector2 Rotate(Vector2 vector, float angle) / float cos = Mathf.Cos(angle); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public static float WrapAngle(float angle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `WrapAngle` |
| 行号 | `PlanarArmKinematics.cs:L407-L412` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `float angle` |
| 主要作用 | [代码事实] 实现 `WrapAngle` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `angle` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.CaptureArm@L207, TransferActionZeroConstraint.TryValidate@L33, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryBuildArm1CanonicalActionZeroPose@L3484, TransferMaskDemoController.AngleDelta@L3994, TransferMaskDemoController.PrintArm1ActionZeroPlan@L4004, TransferMaskHeadlessSmoke.ValidateIdleArm1ActionZero@L734, ProceduralTransferController.ComputeIkCandidate@L2856, ProceduralTransferController.AngleDelta@L3270, PlanarArmKinematics.UnwrapNear@L414, TransferActionZeroResolver.TryResolve@L187` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 407-412 | `public static float WrapAngle(float angle) / while (angle <= -Mathf.Pi) angle += Mathf.Tau; / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |

### `public static float UnwrapNear(float reference, float angle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `UnwrapNear` |
| 行号 | `PlanarArmKinematics.cs:L414-L414` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `float reference`<br>`float angle` |
| 主要作用 | [代码事实] 实现 `UnwrapNear` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `WrapAngle` |
| 被谁调用 | [代码事实] `TransferArm1ActionZeroPlan.TryCreate@L51, TransferArm2FoldedHomeMotion.TryCreate@L120, TransferArm2FoldedHomeMotion.UnwrapPoseNear@L406, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferMaskDemoController.TrySolvePose@L3665, ProceduralTransferController.TrySolveContinuousIkWithoutMutation@L1981, ProceduralTransferController.EvaluateContinuousIkCandidate@L2811` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 414-414 | `public static float UnwrapNear(float reference, float angle) => reference + WrapAngle(angle - reference);` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |

### `public static int PhysicalBendSign(float bend)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PhysicalBendSign` |
| 行号 | `PlanarArmKinematics.cs:L416-L422` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `int` |
| 参数 | `float bend` |
| 主要作用 | [代码事实] 实现 `PhysicalBendSign` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `int` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Sin, Mathf.Abs` |
| 被谁调用 | [代码事实] `TransferActionZeroConstraint.TryValidate@L33, TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ApplyArm2PolarPose@L2818, TransferMaskDemoController.TryBuildArm1CanonicalActionZeroPose@L3484, TransferMaskDemoController.PrintArm1ActionZeroPlan@L4004, TransferStationMotionPlanner.TryBuild@L303, ProceduralTransferController.TrySolveContinuousIkWithoutMutation@L1981, ProceduralTransferController.ValidateInlineJunctionKinematics@L2044, ProceduralTransferController.EvaluateContinuousIkCandidate@L2811, PlanarArmKinematics.Solve@L203` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 416-422 | `public static int PhysicalBendSign(float bend) / float sine = Mathf.Sin(bend); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static Vector2 AngleVector(float angle)`

| 项目 | 内容 |
|---|---|
| 方法名 | `AngleVector` |
| 行号 | `PlanarArmKinematics.cs:L424-L424` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `float angle` |
| 主要作用 | [代码事实] 实现 `AngleVector` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Cos, Mathf.Sin` |
| 被谁调用 | [代码事实] `PlanarArmKinematics.Forward@L190, PlanarArmKinematics.WristPosition@L197, PlanarArmKinematics.Solve@L203` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 424-424 | `private static Vector2 AngleVector(float angle) => new(Mathf.Cos(angle), Mathf.Sin(angle));` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static bool IsFinite(Vector2 value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsFinite` |
| 行号 | `PlanarArmKinematics.cs:L426-L426` |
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
| 426-426 | `private static bool IsFinite(Vector2 value) => float.IsFinite(value.X) && float.IsFinite(value.Y);` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

### `private static Vector2 SafeNormalize(Vector2 vector, Vector2 fallback)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SafeNormalize` |
| 行号 | `PlanarArmKinematics.cs:L428-L435` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `Vector2 vector`<br>`Vector2 fallback` |
| 主要作用 | [代码事实] 实现 `SafeNormalize` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `vector.LengthSquared, vector.Normalized, fallback.LengthSquared, fallback.Normalized` |
| 被谁调用 | [代码事实] `TransferStationMotionPlanner.TryBuild@L303, TransferStationMotionPlanner.BuildBezierControls@L652, ProceduralTransferController.DrawPlannerArrow@L699, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.TryPlanOptimizedInlineJunction@L1209, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.PreferredBendSignForStation@L1858, ProceduralTransferController.TryBuildG2BezierControls@L2294, ProceduralTransferController.UpdateBendPreference@L2554, ProceduralTransferController.SelectBendPreferenceForHome@L2570, ProceduralTransferController.SolveIk@L2739, PlanarArmKinematics.Solve@L203` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 428-435 | `private static Vector2 SafeNormalize(Vector2 vector, Vector2 fallback) / if (vector.LengthSquared() > 0.0000001f) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static int NormalizeSign(int sign)`

| 项目 | 内容 |
|---|---|
| 方法名 | `NormalizeSign` |
| 行号 | `PlanarArmKinematics.cs:L437-L437` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `int` |
| 参数 | `int sign` |
| 主要作用 | [代码事实] 实现 `NormalizeSign` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `int` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `PlanarArmKinematics.Solve@L203` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 437-437 | `private static int NormalizeSign(int sign) => sign < 0 ? -1 : 1;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

## 10. 运行时调用流程

[代码事实] 调用者通过 `PlanarArmGeometry()`、`PlanarJointPose()`、`PlanarJointLimits()`、`Symmetric()`、`Contains()`、`PlanarIkResult()`、`PlanarSceneGeometryValidation()`、`ToString()`、`Forward()`、`WristPosition()`、`Solve()`、`ValidateSceneGeometry()` 等公开接口取得结果；内部私有方法分解计算和校验。

## 11. 机械或数学含义

[数学解释] 文件建立 TCP、工具偏置、腕点和二连杆关节之间的正逆映射；IK 的两个肘部分支必须通过连续性约束选择。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Core/Kinematics/PlanarArmKinematics.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
