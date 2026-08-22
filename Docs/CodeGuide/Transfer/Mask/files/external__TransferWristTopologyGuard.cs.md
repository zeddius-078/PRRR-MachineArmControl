# TransferWristTopologyGuard.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/ActionZero/TransferWristTopologyGuard.cs`。
> 范围说明：这是核心目录的直接外部依赖，重点解释与 Transfer Mask / Procedural 调用链相关的公开接口。

## 1. 一句话作用

[代码事实] 依据真实腕点位置分类 Front、Rear、Lateral 和 Singular 拓扑区域。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/ActionZero/TransferWristTopologyGuard.cs`。
- [代码事实] 物理行数：179；语法树行数：180。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：直接外部依赖。
- [工程推断] 分层定位：场景数据与共享契约层。

## 3. 该文件解决什么问题

[代码事实] 依据真实腕点位置分类 Front、Rear、Lateral 和 Singular 拓扑区域。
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
| `TransferWristTopologyRegion` | enum | `public` | 无显式基类/接口 | 3-9 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferWristTopologyMetrics` | struct | `public, readonly` | 无显式基类/接口 | 11-38 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `TransferWristTopologyGuard` | class | `public, static` | 无显式基类/接口 | 45-179 | [代码事实] 无场景所有权的规则、约束或保护函数集合。 |

### `TransferWristTopologyRegion`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferWristTopologyRegion` |
| 所在文件 | `Scripts/Demos/Transfer/ActionZero/TransferWristTopologyGuard.cs` |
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

[代码事实] `TransferWristTopologyRegion` 表示 腕点或肘部拓扑。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `Rear` | 按声明顺序 | [代码事实] 腕点沿工具方向位于 TCP 后侧。 | [代码事实] 见 `TransferMaskArmMotionTrace.cs:L564, TransferArm2FoldedHomeMotion.cs:L368, TransferMaskDemoController.cs:L1193, TransferWristTopologyGuard.cs:L110, TransferJointSpaceRadialPath.cs:L274`；进入/离开条件由这些分支决定。 |
| `Lateral` | 按声明顺序 | [代码事实] 腕点位于前后侧别的横向边界附近。 | [代码事实] 见 `TransferMaskArmMotionTrace.cs:L961, TransferMaskDemoController.cs:L3910, TransferWristTopologyGuard.cs:L104`；进入/离开条件由这些分支决定。 |
| `Front` | 按声明顺序 | [代码事实] 腕点沿工具方向位于 TCP 前侧。 | [代码事实] 见 `TransferMaskArmMotionTrace.cs:L565, TransferArm2FoldedHomeMotion.cs:L367, TransferMaskDemoController.cs:L1267, TransferWristTopologyGuard.cs:L109, TransferJointSpaceRadialPath.cs:L268`；进入/离开条件由这些分支决定。 |
| `Singular` | 按声明顺序 | [代码事实] 腕点进入配置的内奇异区。 | [代码事实] 见 `TransferMaskArmMotionTrace.cs:L282, TransferMaskVisualCapture.cs:L136, TransferArm2FoldedHomeMotion.cs:L365, TransferProgressPanel.cs:L172, TransferWristTopologyGuard.cs:L100, TransferJointSpaceRadialPath.cs:L145`；进入/离开条件由这些分支决定。 |

### `TransferWristTopologyMetrics`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferWristTopologyMetrics` |
| 所在文件 | `Scripts/Demos/Transfer/ActionZero/TransferWristTopologyGuard.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 7 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 是，包含几何、插值、运动学或约束计算 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `TransferWristTopologyGuard`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferWristTopologyGuard` |
| 所在文件 | `Scripts/Demos/Transfer/ActionZero/TransferWristTopologyGuard.cs` |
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

- [代码事实] `TransferWristTopologyRegion` 没有显式基类或接口。
- [代码事实] `TransferWristTopologyMetrics` 没有显式基类或接口。
- [代码事实] `TransferWristTopologyGuard` 没有显式基类或接口。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`TransferWristTopologyRegion`。
- [代码事实] 方法中显式创建：`TransferWristTopologyMetrics`。
- [工程推断] 此文件通过参数、返回值或字段与主控制器协作；组合关系与继承关系需要分开理解。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `TcpGlobal` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferWristTopologyMetrics.TransferWristTopologyMetrics@L21` | `TransferWristTopologyMetrics.TransferWristTopologyMetrics@L21` | 对象实例生命周期 |
| `ToolDirection` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `ToolDirection` 对应的配置、结构化结果或运行数据。 | `TransferWristTopologyMetrics.TransferWristTopologyMetrics@L21` | `TransferWristTopologyMetrics.TransferWristTopologyMetrics@L21` | 对象实例生命周期 |
| `WristGlobal` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferWristTopologyMetrics.TransferWristTopologyMetrics@L21` | `TransferWristTopologyMetrics.TransferWristTopologyMetrics@L21` | 对象实例生命周期 |
| `WristFromBase` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `WristFromBase` 对应的配置、结构化结果或运行数据。 | `TransferWristTopologyMetrics.TransferWristTopologyMetrics@L21` | `TransferWristTopologyMetrics.TransferWristTopologyMetrics@L21` | 对象实例生命周期 |
| `WristDistance` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `WristDistance` 对应的配置、结构化结果或运行数据。 | `TransferWristTopologyMetrics.TransferWristTopologyMetrics@L21, TransferWristTopologyGuard.TryRequireSide@L125` | `TransferWristTopologyMetrics.TransferWristTopologyMetrics@L21` | 对象实例生命周期 |
| `SignedWristDistance` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `SignedWristDistance` 对应的配置、结构化结果或运行数据。 | `TransferWristTopologyMetrics.TransferWristTopologyMetrics@L21, TransferWristTopologyGuard.TryRequireSide@L125` | `TransferWristTopologyMetrics.TransferWristTopologyMetrics@L21` | 对象实例生命周期 |
| `Region` | `TransferWristTopologyRegion` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Region` 对应的配置、结构化结果或运行数据。 | `TransferWristTopologyMetrics.TransferWristTopologyMetrics@L21, TransferWristTopologyGuard.TryRequireSide@L125` | `TransferWristTopologyMetrics.TransferWristTopologyMetrics@L21` | 对象实例生命周期 |
| `DirectionEpsilonSquared` | `float` | `constant` / `private` | `0.0000001f` | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `TransferWristTopologyGuard.TryEvaluate@L49` | [待确认] 静态扫描未定位 | 编译期常量 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public TransferWristTopologyMetrics( Vector2 tcpGlobal, Vector2 toolDirection, Vector2 wristGlobal, Vector2 wristFromBase, float wristDistance, float signedWristDistance, TransferWristTopologyRegion region)` | 21-37 | `public` / instance | `(constructor)` | [代码事实] 实现 `TransferWristTopologyMetrics` 对应的局部计算、状态转换或辅助操作。 |
| `public static bool TryEvaluate( PlanarArmGeometry geometry, Vector2 baseGlobal, Vector2 tcpGlobal, Vector2 toolDirection, float singularityMargin, float lateralEpsilon, out TransferWristTopologyMetrics metrics, out string error)` | 49-123 | `public` / static | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `public static bool TryRequireSide( TransferWristTopologyMetrics metrics, TransferActionZeroWristSide expectedSide, out string error)` | 125-173 | `public` / static | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `private static bool IsFinite(Vector2 value)` | 175-178 | `private` / static | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-2 | `using Godot;` | [代码事实] 引入本块所需命名空间。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 3-10 | `public enum TransferWristTopologyRegion / Rear, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 11-12 | `public readonly struct TransferWristTopologyMetrics` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 13-13 | `public Vector2 TcpGlobal { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 14-14 | `public Vector2 ToolDirection { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 15-15 | `public Vector2 WristGlobal { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 16-16 | `public Vector2 WristFromBase { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 17-17 | `public float WristDistance { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 18-18 | `public float SignedWristDistance { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 19-20 | `public TransferWristTopologyRegion Region { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 45-46 | `public static class TransferWristTopologyGuard` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 47-48 | `private const float DirectionEpsilonSquared = 0.0000001f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public TransferWristTopologyMetrics( Vector2 tcpGlobal, Vector2 toolDirection, Vector2 wristGlobal, Vector2 wristFromBase, float wristDistance, float signedWristDistance, TransferWristTopologyRegion region)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TransferWristTopologyMetrics` |
| 行号 | `TransferWristTopologyGuard.cs:L21-L37` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `Vector2 tcpGlobal`<br>`Vector2 toolDirection`<br>`Vector2 wristGlobal`<br>`Vector2 wristFromBase`<br>`float wristDistance`<br>`float signedWristDistance`<br>`TransferWristTopologyRegion region` |
| 主要作用 | [代码事实] 实现 `TransferWristTopologyMetrics` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `TcpGlobal, ToolDirection, WristGlobal, WristFromBase, WristDistance, SignedWristDistance, Region` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 21-32 | `public TransferWristTopologyMetrics( / Vector2 tcpGlobal, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 33-37 | `WristFromBase = wristFromBase; / WristDistance = wristDistance; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public static bool TryEvaluate( PlanarArmGeometry geometry, Vector2 baseGlobal, Vector2 tcpGlobal, Vector2 toolDirection, float singularityMargin, float lateralEpsilon, out TransferWristTopologyMetrics metrics, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryEvaluate` |
| 行号 | `TransferWristTopologyGuard.cs:L49-L123` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `PlanarArmGeometry geometry`<br>`Vector2 baseGlobal`<br>`Vector2 tcpGlobal`<br>`Vector2 toolDirection`<br>`float singularityMargin`<br>`float lateralEpsilon`<br>`out TransferWristTopologyMetrics metrics`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `metrics, error, region` |
| 调用的方法 | [代码事实] `IsFinite, toolDirection.LengthSquared, float.IsFinite, toolDirection.Normalized, direction.Angle, PlanarArmKinematics.Rotate, wristFromBase.Length, wristFromBase.Dot, Mathf.Abs` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskDemoController.TryValidateArm2WristTopology@L2990, TransferMaskDemoController.BuildWristSideSnapshot@L3899` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 49-60 | `public static bool TryEvaluate( / PlanarArmGeometry geometry, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 61-72 | `!IsFinite(baseGlobal) \|\| / !IsFinite(tcpGlobal) \|\| / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 73-84 | `Vector2 direction = toolDirection.Normalized(); / float toolAngle = direction.Angle(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 85-93 | `if (!IsFinite(wristGlobal) \|\| / !float.IsFinite(wristDistance) \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 95-106 | `float innerReach = Mathf.Abs( / geometry.Link1Length - geometry.Link2Length); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 107-111 | `region = signedWristDistance > 0f / ? TransferWristTopologyRegion.Front / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 113-123 | `metrics = new TransferWristTopologyMetrics( / tcpGlobal, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `public static bool TryRequireSide( TransferWristTopologyMetrics metrics, TransferActionZeroWristSide expectedSide, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryRequireSide` |
| 行号 | `TransferWristTopologyGuard.cs:L125-L173` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `TransferWristTopologyMetrics metrics`<br>`TransferActionZeroWristSide expectedSide`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `error` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskDemoController.TryValidateArm2WristTopology@L2990` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 125-136 | `public static bool TryRequireSide( / TransferWristTopologyMetrics metrics, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 137-146 | `if (metrics.Region == TransferWristTopologyRegion.Singular) / error = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 148-155 | `if (metrics.Region == TransferWristTopologyRegion.Lateral) / error = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 157-168 | `TransferWristTopologyRegion expectedRegion = / expectedSide == TransferActionZeroWristSide.Front / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 169-173 | `error = string.Empty; / return true;` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static bool IsFinite(Vector2 value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsFinite` |
| 行号 | `TransferWristTopologyGuard.cs:L175-L178` |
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
| 175-178 | `private static bool IsFinite(Vector2 value) / return float.IsFinite(value.X) && float.IsFinite(value.Y);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

## 10. 运行时调用流程

[代码事实] 调用者通过 `TransferWristTopologyMetrics()`、`TryEvaluate()`、`TryRequireSide()` 等公开接口取得结果；内部私有方法分解计算和校验。

## 11. 机械或数学含义

[数学解释] 文件中的 `Vector2` 采用 Godot 2D 全局/局部坐标；角度在 API 内通常用弧度，面向 UI/日志时才转为度。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/ActionZero/TransferWristTopologyGuard.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
