# TransferMaskArmMotionTrace.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Mask/Diagnostics/ArmMotionTrace/TransferMaskArmMotionTrace.cs`。

## 1. 一句话作用

[代码事实] 驱动 Mask Demo 完整循环并采集两台机械臂的逐帧运动、事件和对比报告。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Mask/Diagnostics/ArmMotionTrace/TransferMaskArmMotionTrace.cs`。
- [代码事实] 物理行数：1259；语法树行数：1260。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：诊断与验证层。

## 3. 该文件解决什么问题

[代码事实] 驱动 Mask Demo 完整循环并采集两台机械臂的逐帧运动、事件和对比报告。
[工程推断] 它提供可重复证据，但验证范围受测试入口和断言限制，不能替代全部视觉或硬件验证。

## 4. using 与命名空间

- [代码事实] 显式命名空间：`(global)`。
- [代码事实] 文件没有 `namespace` 声明，因此类型位于 C# 全局命名空间；不能依据目录名虚构命名空间。

| 行 | using | 用途 | 静态检查 |
|---:|---|---|---|
| 1 | `using Godot;` | [代码事实] 使用 Godot 节点、Resource、Vector2、Mathf、Signal 和场景 API。 | 语法文本中检测到相关标识符 |
| 2 | `using System;` | [代码事实] 使用 .NET 基础类型、数学、字符串或异常 API。 | 语法文本中检测到相关标识符 |
| 3 | `using System.Collections.Generic;` | [代码事实] 使用 List、Dictionary、HashSet 等泛型集合。 | 语法文本中检测到相关标识符 |
| 4 | `using System.Globalization;` | [代码事实] 使用与区域无关的数值格式化。 | 语法文本中检测到相关标识符 |
| 5 | `using System.IO;` | [代码事实] 读写诊断输出目录与报告文件。 | 语法文本中检测到相关标识符 |
| 6 | `using System.Text;` | [代码事实] 构建 CSV、Markdown 或日志文本。 | 语法文本中检测到相关标识符 |
| 7 | `using System.Text.Json;` | [代码事实] 序列化诊断 JSON。 | 语法文本中检测到相关标识符 |

## 5. 定义的类型

| 类型 | 种类 | 修饰符 | 基类/接口 | 行号 | 主要职责 |
|---|---|---|---|---:|---|
| `TransferMaskArmMotionTrace` | class | `public, partial` | `Node` | 16-1259 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| `ArmFrame` | class | `private, sealed` | 无显式基类/接口 | 1044-1083 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `ArmAggregate` | class | `private, sealed` | 无显式基类/接口 | 1085-1234 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TraceEvent` | class | `private, sealed` | 无显式基类/接口 | 1236-1258 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |

### `TransferMaskArmMotionTrace`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferMaskArmMotionTrace` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/Diagnostics/ArmMotionTrace/TransferMaskArmMotionTrace.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | `Node` |
| partial | 是 |
| Godot 节点类型 | `Node`，参与场景树生命周期 |
| 生命周期 | 覆写 `_Ready()`、`_Process()` |
| 主要职责 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| 创建方式 | [场景事实] 通常由 `.tscn` 实例化，或由脚本运行时创建 |
| 保存运行状态 | [代码事实] 声明 21 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 是，包含几何、插值、运动学或约束计算 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 依赖场景树或 NodePath，宜用 Godot headless/场景契约测试 |

### `ArmFrame`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `ArmFrame` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/Diagnostics/ArmMotionTrace/TransferMaskArmMotionTrace.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 37 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `ArmAggregate`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `ArmAggregate` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/Diagnostics/ArmMotionTrace/TransferMaskArmMotionTrace.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 27 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `TraceEvent`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TraceEvent` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/Diagnostics/ArmMotionTrace/TransferMaskArmMotionTrace.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 20 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

## 6. 继承、组合和引用关系

- [代码事实] `TransferMaskArmMotionTrace` 继承或实现 `Node`。
- [代码事实] `ArmFrame` 没有显式基类或接口。
- [代码事实] `ArmAggregate` 没有显式基类或接口。
- [代码事实] `TraceEvent` 没有显式基类或接口。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`Dictionary<TransferWristTopologyRegion, int>`、`TransferArmId`、`TransferMaskDemoController`、`TransferProgressSnapshot`、`TransferWristTopologyRegion`。
- [代码事实] 方法中显式创建：`JsonSerializerOptions`、`StreamWriter`、`UTF8Encoding`。
- [工程推断] 此文件通过参数、返回值或字段与主控制器协作；组合关系与继承关系需要分开理解。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `MovementEpsilon` | `float` | `constant` / `private` | `0.0001f` | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 编译期常量 |
| `ReportDirectory` | `string` | `property` / `public`<br>`[Export(PropertyHint.Dir)]` | `"res://output/arm_motion_trace/latest"` | [代码事实] 由 Godot Inspector 配置的 `ReportDirectory`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskArmMotionTrace.BeginTrace@L132` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `WatchdogFrames` | `int` | `property` / `public`<br>`[Export(PropertyHint.Range, "1000,240000,1000")]` | `120000` | [代码事实] 由 Godot Inspector 配置的 `WatchdogFrames`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskArmMotionTrace._Process@L74` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `QuitWhenComplete` | `bool` | `property` / `public`<br>`[Export]` | `true` | [代码事实] 由 Godot Inspector 配置的 `QuitWhenComplete`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskArmMotionTrace.Finish@L607` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `_controller` | `TransferMaskDemoController` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskArmMotionTrace._Ready@L49, TransferMaskArmMotionTrace._ExitTree@L66, TransferMaskArmMotionTrace._Process@L74, TransferMaskArmMotionTrace.BeginTrace@L132, TransferMaskA…` | `TransferMaskArmMotionTrace._Ready@L49` | 节点或对象实例运行期 |
| `_snapshot` | `TransferProgressSnapshot` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskArmMotionTrace._Process@L74, TransferMaskArmMotionTrace.DriveFullCycle@L186, TransferMaskArmMotionTrace.OnProgressChanged@L334, TransferMaskArmMotionTrace.AddEvent@L34…` | `TransferMaskArmMotionTrace.OnProgressChanged@L334` | 节点或对象实例运行期 |
| `_csv` | `StreamWriter` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskArmMotionTrace._ExitTree@L66, TransferMaskArmMotionTrace._Process@L74, TransferMaskArmMotionTrace.BeginTrace@L132, TransferMaskArmMotionTrace.WriteCsvHeader@L414, Tran…` | `TransferMaskArmMotionTrace._ExitTree@L66, TransferMaskArmMotionTrace.BeginTrace@L132, TransferMaskArmMotionTrace.Finish@L607` | 节点或对象实例运行期 |
| `_events` | `List<TraceEvent>` | `field` / `private` | `new()` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.WriteEvents@L640` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_arm1` | `ArmAggregate` | `field` / `private` | `new("Arm1")` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskArmMotionTrace._Process@L74, TransferMaskArmMotionTrace.WriteAnalysis@L684` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_arm2` | `ArmAggregate` | `field` / `private` | `new("Arm2")` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskArmMotionTrace._Process@L74, TransferMaskArmMotionTrace.WriteAnalysis@L684` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_previousArm1` | `ArmFrame` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskArmMotionTrace._Process@L74` | `TransferMaskArmMotionTrace._Process@L74` | 节点或对象实例运行期 |
| `_previousArm2` | `ArmFrame` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskArmMotionTrace._Process@L74` | `TransferMaskArmMotionTrace._Process@L74` | 节点或对象实例运行期 |
| `_hasPrevious` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskArmMotionTrace._Process@L74` | `TransferMaskArmMotionTrace._Process@L74` | 节点或对象实例运行期 |
| `_started` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskArmMotionTrace._Process@L74, TransferMaskArmMotionTrace.BeginTrace@L132, TransferMaskArmMotionTrace.OnProgressChanged@L334` | `TransferMaskArmMotionTrace.BeginTrace@L132` | 节点或对象实例运行期 |
| `_finished` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskArmMotionTrace._Process@L74, TransferMaskArmMotionTrace.BeginTrace@L132, TransferMaskArmMotionTrace.Finish@L607` | `TransferMaskArmMotionTrace.Finish@L607` | 节点或对象实例运行期 |
| `_frame` | `int` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskArmMotionTrace._Process@L74, TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.WriteCsvRow@L462, TransferMaskArmMotionTrace.Finish@L607, TransferMas…` | `TransferMaskArmMotionTrace._Process@L74` | 节点或对象实例运行期 |
| `_elapsed` | `double` | `field` / `private` | 未显式初始化 | [代码事实] 保存阶段或动画累计时间，用于时间参数化。 | `TransferMaskArmMotionTrace._Process@L74, TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.WriteCsvRow@L462, TransferMaskArmMotionTrace.Finish@L607, TransferMas…` | `TransferMaskArmMotionTrace._Process@L74` | 节点或对象实例运行期 |
| `_lastCompletedStep` | `int` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskArmMotionTrace.BeginTrace@L132, TransferMaskArmMotionTrace.DriveFullCycle@L186` | `TransferMaskArmMotionTrace.BeginTrace@L132, TransferMaskArmMotionTrace.DriveFullCycle@L186` | 节点或对象实例运行期 |
| `_routeIndex` | `int` | `field` / `private` | `-1` | [代码事实] 缓存当前工位或路线状态，供拓扑推进与 UI 查询。 | `TransferMaskArmMotionTrace.BeginTrace@L132` | `TransferMaskArmMotionTrace.BeginTrace@L132` | 节点或对象实例运行期 |
| `_lastEventKey` | `string` | `field` / `private` | `string.Empty` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskArmMotionTrace.OnProgressChanged@L334` | `TransferMaskArmMotionTrace.OnProgressChanged@L334` | 节点或对象实例运行期 |
| `_absoluteReportDirectory` | `string` | `field` / `private` | `string.Empty` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskArmMotionTrace.BeginTrace@L132, TransferMaskArmMotionTrace.Finish@L607, TransferMaskArmMotionTrace.WriteEvents@L640, TransferMaskArmMotionTrace.WriteMetadata@L654, Tra…` | `TransferMaskArmMotionTrace.BeginTrace@L132` | 节点或对象实例运行期 |
| `_startedAt` | `DateTimeOffset` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskArmMotionTrace.BeginTrace@L132, TransferMaskArmMotionTrace.WriteMetadata@L654` | `TransferMaskArmMotionTrace.BeginTrace@L132` | 节点或对象实例运行期 |
| `Arm` | `TransferArmId` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Arm` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `BaseMover` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `BaseMover` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498, ArmAggregate.Observe@L1133` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `BaseOrigin` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `BaseOrigin` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `BaseVelocity` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `BaseVelocity` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498, ArmAggregate.Observe@L1133` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `Joint2Position` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `Joint3Position` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `Joint4Position` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `J2` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498, ArmAggregate.Observe@L1133` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `J3` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498, ArmAggregate.Observe@L1133` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `J4` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498, ArmAggregate.Observe@L1133` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `J2Wrapped` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `J3Wrapped` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `J4Wrapped` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `J2Velocity` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `J3Velocity` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `J4Velocity` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `BendMagnitude` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `BendMagnitude` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498, ArmAggregate.Observe@L1133` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `Link1Measured` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Link1Measured` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `Link2Measured` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Link2Measured` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `EndEffector` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `EndEffector` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `ToolAngle` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `ToolAngularVelocity` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `ToolAngularVelocity` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `Tcp` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Tcp` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.WriteCsvRow@L462, TransferMaskArmMotionTrace.AppendArm@L498, ArmAggregate.Observe@L1133` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `TcpVelocity` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `TcpVelocity` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498, ArmAggregate.Observe@L1133` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `Wrist` | `Vector2` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Wrist` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `WristDistance` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `WristDistance` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498, ArmAggregate.Observe@L1133` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `SignedWristDistance` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `SignedWristDistance` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498, ArmAggregate.Observe@L1133` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `TopologyValid` | `bool` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `TopologyValid` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `TopologyError` | `string` | `field` / `public` | `string.Empty` | [代码事实] 保存失败原因或诊断文本，供停止流程和测试断言读取。 | `TransferMaskArmMotionTrace.CaptureArm@L207` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `TopologyRegion` | `TransferWristTopologyRegion` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `TopologyRegion` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498, ArmAggregate.Observe@L1133` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `WristJointResidual` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `WristJointResidual` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `RadialDistance` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `RadialDistance` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `PolarAngle` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `RadialVelocity` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `RadialVelocity` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `TangentialVelocity` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `TangentialVelocity` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `RadialStep` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `RadialStep` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498, ArmAggregate.Observe@L1133` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `TangentialStep` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `TangentialStep` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.AppendArm@L498, ArmAggregate.Observe@L1133` | `TransferMaskArmMotionTrace.CaptureArm@L207` | 对象实例生命周期 |
| `_regionFrames` | `Dictionary<TransferWristTopologyRegion, int>` | `field` / `private` | `new()` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ArmAggregate.ArmAggregate@L1123, ArmAggregate.Observe@L1133, ArmAggregate.RegionFrames@L1228` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `_previous` | `ArmFrame` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 节点或对象实例运行期 |
| `_previousCommanded` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 节点或对象实例运行期 |
| `Name` | `string` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Name` 对应的配置、结构化结果或运行数据。 | `ArmAggregate.ArmAggregate@L1123` | `ArmAggregate.ArmAggregate@L1123` | 对象实例生命周期 |
| `Frames` | `int` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Frames` 对应的配置、结构化结果或运行数据。 | `ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `CommandedFrames` | `int` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `CommandedFrames` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `BaseTravel` | `double` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `BaseTravel` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `TcpTravel` | `double` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `TcpTravel` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `J2TravelDegrees` | `double` | `property` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `J3TravelDegrees` | `double` | `property` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `J4TravelDegrees` | `double` | `property` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `InactiveJointTravelDegrees` | `double` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `InactiveJointTravelDegrees` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `InactiveBaseTravel` | `double` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `InactiveBaseTravel` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `MaxJointStepDegrees` | `double` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `MaxJointStepDegrees` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `MaxRawJointStepDegrees` | `double` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `MaxRawJointStepDegrees` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `MaxTcpSpeed` | `double` | `property` / `public` | 未显式初始化 | [代码事实] 运动时间或速度配置，参与路径时间参数化。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `MaxBaseSpeed` | `double` | `property` / `public` | 未显式初始化 | [代码事实] 运动时间或速度配置，参与路径时间参数化。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `MinBend` | `double` | `property` / `public` | `double.PositiveInfinity` | [代码事实] 保存 `MinBend` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `MaxBend` | `double` | `property` / `public` | `double.NegativeInfinity` | [代码事实] 保存 `MaxBend` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `MinWristDistance` | `double` | `property` / `public` | `double.PositiveInfinity` | [代码事实] 保存 `MinWristDistance` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `MaxWristDistance` | `double` | `property` / `public` | `double.NegativeInfinity` | [代码事实] 保存 `MaxWristDistance` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `MinSignedWristDistance` | `double` | `property` / `public` | `double.PositiveInfinity` | [代码事实] 保存 `MinSignedWristDistance` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `MaxSignedWristDistance` | `double` | `property` / `public` | `double.NegativeInfinity` | [代码事实] 保存 `MaxSignedWristDistance` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `SimultaneousPolarFrames` | `int` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `SimultaneousPolarFrames` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `TopologyTransitions` | `int` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `TopologyTransitions` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `TopologyCrossings` | `int` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `TopologyCrossings` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.WriteAnalysis@L684, ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 对象实例生命周期 |
| `_lastDefinedTopologySide` | `int` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ArmAggregate.Observe@L1133` | `ArmAggregate.Observe@L1133` | 节点或对象实例运行期 |
| `Event` | `string` | `property` / `public` | `string.Empty` | [代码事实] 保存 `Event` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.AddEvent@L349` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `Frame` | `int` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Frame` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.AddEvent@L349` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `TimeSeconds` | `double` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `TimeSeconds` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.AddEvent@L349` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `Route` | `string` | `property` / `public` | `string.Empty` | [代码事实] 保存 `Route` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.DriveFullCycle@L186, TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.SourceStation@L388, TransferMaskArmMotionTrace.TargetStepIndex…` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `SourceStepIndex` | `int` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `SourceStepIndex` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.AddEvent@L349` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `SourceStation` | `string` | `property` / `public` | `string.Empty` | [代码事实] 保存 `SourceStation` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.WriteCsvRow@L462` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `TargetStepIndex` | `int` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `TargetStepIndex` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.TargetStation@L406, TransferMaskArmMotionTrace.WriteCsvRow@L462` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `TargetStation` | `string` | `property` / `public` | `string.Empty` | [代码事实] 保存 `TargetStation` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.WriteCsvRow@L462` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `PathPhase` | `string` | `property` / `public` | `string.Empty` | [代码事实] 保存 `PathPhase` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.OnProgressChanged@L334, TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.WriteCsvRow@L462` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `ExecutionPhase` | `string` | `property` / `public` | `string.Empty` | [代码事实] 保存 `ExecutionPhase` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace._Process@L74, TransferMaskArmMotionTrace.DriveFullCycle@L186, TransferMaskArmMotionTrace.OnProgressChanged@L334, TransferMaskArmMotionTrace.AddEvent@L34…` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `ActiveArm` | `string` | `property` / `public` | `string.Empty` | [代码事实] 保存 `ActiveArm` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace._Process@L74, TransferMaskArmMotionTrace.OnProgressChanged@L334, TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.WriteCsvRow@L462` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `ArrivalProgress` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `ArrivalProgress` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.WriteCsvRow@L462` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `IsPaused` | `bool` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `IsPaused` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.OnProgressChanged@L334, TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.WriteCsvRow@L462` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `Diagnostic` | `string` | `property` / `public` | `string.Empty` | [代码事实] 保存失败原因或诊断文本，供停止流程和测试断言读取。 | `TransferMaskArmMotionTrace.AddEvent@L349` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `Arm1J2Degrees` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Arm1J2Degrees` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.AddEvent@L349` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `Arm1J3Degrees` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Arm1J3Degrees` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.AddEvent@L349` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `Arm1J4Degrees` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Arm1J4Degrees` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.AddEvent@L349` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `Arm2J2Degrees` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Arm2J2Degrees` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.AddEvent@L349` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `Arm2J3Degrees` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Arm2J3Degrees` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.AddEvent@L349` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |
| `Arm2J4Degrees` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Arm2J4Degrees` 对应的配置、结构化结果或运行数据。 | `TransferMaskArmMotionTrace.AddEvent@L349` | `TransferMaskArmMotionTrace.AddEvent@L349` | 对象实例生命周期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public override void _Ready()` | 49-64 | `public` / instance | `void` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| `public override void _ExitTree()` | 66-72 | `public` / instance | `void` | [代码事实] 实现 `_ExitTree` 对应的局部计算、状态转换或辅助操作。 |
| `public override void _Process(double delta)` | 74-130 | `public` / instance | `void` | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 |
| `private void BeginTrace()` | 132-173 | `private` / instance | `void` | [代码事实] 实现 `BeginTrace` 对应的局部计算、状态转换或辅助操作。 |
| `private int FindRoute(TransferRouteKind kind)` | 175-184 | `private` / instance | `int` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| `private void DriveFullCycle()` | 186-205 | `private` / instance | `void` | [代码事实] 实现 `DriveFullCycle` 对应的局部计算、状态转换或辅助操作。 |
| `private ArmFrame CaptureArm( TransferArmId arm, Node2D baseMover, Node2D baseOrigin, Node2D joint2, Node2D joint3, Node2D joint4, Node2D endEffector, ArmFrame previous, float dt)` | 207-332 | `private` / instance | `ArmFrame` | [代码事实] 实现 `CaptureArm` 对应的局部计算、状态转换或辅助操作。 |
| `private void OnProgressChanged(TransferProgressSnapshot snapshot)` | 334-347 | `private` / instance | `void` | [代码事实] 响应 Signal、按钮或状态变化回调并更新控制状态。 |
| `private void AddEvent(string eventType)` | 349-386 | `private` / instance | `void` | [代码事实] 实现 `AddEvent` 对应的局部计算、状态转换或辅助操作。 |
| `private string SourceStation()` | 388-396 | `private` / instance | `string` | [代码事实] 实现 `SourceStation` 对应的局部计算、状态转换或辅助操作。 |
| `private int TargetStepIndex()` | 398-404 | `private` / instance | `int` | [代码事实] 实现 `TargetStepIndex` 对应的局部计算、状态转换或辅助操作。 |
| `private string TargetStation()` | 406-412 | `private` / instance | `string` | [代码事实] 实现 `TargetStation` 对应的局部计算、状态转换或辅助操作。 |
| `private void WriteCsvHeader()` | 414-427 | `private` / instance | `void` | [代码事实] 把诊断或运行结果序列化到输出介质。 |
| `private static void AppendArmHeader(StringBuilder line, string prefix)` | 429-460 | `private` / static | `void` | [代码事实] 实现 `AppendArmHeader` 对应的局部计算、状态转换或辅助操作。 |
| `private void WriteCsvRow(ArmFrame arm1, ArmFrame arm2, float dt)` | 462-496 | `private` / instance | `void` | [代码事实] 把诊断或运行结果序列化到输出介质。 |
| `private void AppendArm( StringBuilder line, ArmFrame arm, bool commanded)` | 498-558 | `private` / instance | `void` | [代码事实] 实现 `AppendArm` 对应的局部计算、状态转换或辅助操作。 |
| `private static int SideSign(TransferWristTopologyRegion region)` | 560-568 | `private` / static | `int` | [代码事实] 实现 `SideSign` 对应的局部计算、状态转换或辅助操作。 |
| `private static void Add( StringBuilder line, string value)` | 570-579 | `private` / static | `void` | [代码事实] 实现 `Add` 对应的局部计算、状态转换或辅助操作。 |
| `private static void Add(StringBuilder line, bool value)` | 581-584 | `private` / static | `void` | [代码事实] 实现 `Add` 对应的局部计算、状态转换或辅助操作。 |
| `private static void Add(StringBuilder line, int value)` | 586-589 | `private` / static | `void` | [代码事实] 实现 `Add` 对应的局部计算、状态转换或辅助操作。 |
| `private static void Add(StringBuilder line, double value)` | 591-596 | `private` / static | `void` | [代码事实] 实现 `Add` 对应的局部计算、状态转换或辅助操作。 |
| `private static void Add(StringBuilder line, float value)` | 598-605 | `private` / static | `void` | [代码事实] 实现 `Add` 对应的局部计算、状态转换或辅助操作。 |
| `private void Finish(bool success, string message)` | 607-638 | `private` / instance | `void` | [代码事实] 实现 `Finish` 对应的局部计算、状态转换或辅助操作。 |
| `private void WriteEvents()` | 640-652 | `private` / instance | `void` | [代码事实] 把诊断或运行结果序列化到输出介质。 |
| `private void WriteMetadata(bool success, string message)` | 654-682 | `private` / instance | `void` | [代码事实] 把诊断或运行结果序列化到输出介质。 |
| `private void WriteAnalysis(bool success, string message)` | 684-1007 | `private` / instance | `void` | [代码事实] 把诊断或运行结果序列化到输出介质。 |
| `private static void AddMetric( StringBuilder report, string name, double arm1, double arm2, string unit)` | 1009-1019 | `private` / static | `void` | [代码事实] 实现 `AddMetric` 对应的局部计算、状态转换或辅助操作。 |
| `private static void AddRangeMetric( StringBuilder report, string name, double arm1Min, double arm1Max, double arm2Min, double arm2Max, string unit)` | 1021-1035 | `private` / static | `void` | [代码事实] 实现 `AddRangeMetric` 对应的局部计算、状态转换或辅助操作。 |
| `private static string F(double value)` | 1037-1042 | `private` / static | `string` | [代码事实] 实现 `F` 对应的局部计算、状态转换或辅助操作。 |
| `public ArmAggregate(string name)` | 1123-1131 | `public` / instance | `(constructor)` | [代码事实] 实现 `ArmAggregate` 对应的局部计算、状态转换或辅助操作。 |
| `public void Observe( ArmFrame sample, bool commanded, float dt)` | 1133-1226 | `public` / instance | `void` | [代码事实] 实现 `Observe` 对应的局部计算、状态转换或辅助操作。 |
| `public int RegionFrames(TransferWristTopologyRegion region)` | 1228-1233 | `public` / instance | `int` | [代码事实] 实现 `RegionFrames` 对应的局部计算、状态转换或辅助操作。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-12 | `using Godot; / using System; / …` | [代码事实] 引入本块所需命名空间。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 16-17 | `public partial class TransferMaskArmMotionTrace : Node` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 18-19 | `private const float MovementEpsilon = 0.0001f;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 20-20 | `[Export(PropertyHint.Dir)]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 21-23 | `public string ReportDirectory { get; set; } = / "res://output/arm_motion_trace/latest";` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 24-24 | `[Export(PropertyHint.Range, "1000,240000,1000")]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 25-26 | `public int WatchdogFrames { get; set; } = 120000;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 27-27 | `[Export]` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 28-29 | `public bool QuitWhenComplete { get; set; } = true;` | [代码事实] 结束节点或 headless 进程；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 30-30 | `private TransferMaskDemoController _controller;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 31-31 | `private TransferProgressSnapshot _snapshot;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 32-32 | `private StreamWriter _csv;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 33-33 | `private readonly List<TraceEvent> _events = new();` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 34-34 | `private readonly ArmAggregate _arm1 = new("Arm1");` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 35-35 | `private readonly ArmAggregate _arm2 = new("Arm2");` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 36-36 | `private ArmFrame _previousArm1;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 37-37 | `private ArmFrame _previousArm2;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 38-38 | `private bool _hasPrevious;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 39-39 | `private bool _started;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 40-40 | `private bool _finished;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 41-41 | `private int _frame;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 42-42 | `private double _elapsed;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 43-43 | `private int _lastCompletedStep;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 44-44 | `private int _routeIndex = -1;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 45-45 | `private string _lastEventKey = string.Empty;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 46-46 | `private string _absoluteReportDirectory = string.Empty;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 47-48 | `private DateTimeOffset _startedAt;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1044-1045 | `private sealed class ArmFrame` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1046-1046 | `public TransferArmId Arm;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1047-1047 | `public Vector2 BaseMover;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1048-1048 | `public Vector2 BaseOrigin;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1049-1049 | `public Vector2 BaseVelocity;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1050-1050 | `public Vector2 Joint2Position;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1051-1051 | `public Vector2 Joint3Position;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1052-1052 | `public Vector2 Joint4Position;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1053-1053 | `public float J2;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1054-1054 | `public float J3;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1055-1055 | `public float J4;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1056-1056 | `public float J2Wrapped;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 1057-1057 | `public float J3Wrapped;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 1058-1058 | `public float J4Wrapped;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 1059-1059 | `public float J2Velocity;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1060-1060 | `public float J3Velocity;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1061-1061 | `public float J4Velocity;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1062-1062 | `public float BendMagnitude;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1063-1063 | `public float Link1Measured;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1064-1064 | `public float Link2Measured;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1065-1065 | `public Vector2 EndEffector;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1066-1066 | `public float ToolAngle;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1067-1067 | `public float ToolAngularVelocity;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1068-1068 | `public Vector2 Tcp;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1069-1069 | `public Vector2 TcpVelocity;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1070-1070 | `public Vector2 Wrist;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1071-1071 | `public float WristDistance;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1072-1072 | `public float SignedWristDistance;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1073-1073 | `public bool TopologyValid;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1074-1074 | `public string TopologyError = string.Empty;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1075-1075 | `public TransferWristTopologyRegion TopologyRegion;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1076-1076 | `public float WristJointResidual;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1077-1077 | `public float RadialDistance;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1078-1078 | `public float PolarAngle;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1079-1079 | `public float RadialVelocity;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1080-1080 | `public float TangentialVelocity;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1081-1081 | `public float RadialStep;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1082-1084 | `public float TangentialStep;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1085-1086 | `private sealed class ArmAggregate` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1087-1088 | `private readonly Dictionary<TransferWristTopologyRegion, int> / _regionFrames = new();` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1089-1089 | `private ArmFrame _previous;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1090-1091 | `private bool _previousCommanded;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1092-1092 | `public string Name { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1093-1093 | `public int Frames { get; private set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1094-1094 | `public int CommandedFrames { get; private set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1095-1095 | `public double BaseTravel { get; private set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1096-1096 | `public double TcpTravel { get; private set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1097-1097 | `public double J2TravelDegrees { get; private set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1098-1098 | `public double J3TravelDegrees { get; private set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1099-1099 | `public double J4TravelDegrees { get; private set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1100-1100 | `public double InactiveJointTravelDegrees { get; private set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1101-1101 | `public double InactiveBaseTravel { get; private set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1102-1102 | `public double MaxJointStepDegrees { get; private set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1103-1103 | `public double MaxRawJointStepDegrees { get; private set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1104-1104 | `public double MaxTcpSpeed { get; private set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1105-1105 | `public double MaxBaseSpeed { get; private set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1106-1107 | `public double MinBend { get; private set; } = / double.PositiveInfinity;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1108-1109 | `public double MaxBend { get; private set; } = / double.NegativeInfinity;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1110-1111 | `public double MinWristDistance { get; private set; } = / double.PositiveInfinity;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1112-1113 | `public double MaxWristDistance { get; private set; } = / double.NegativeInfinity;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1114-1115 | `public double MinSignedWristDistance { get; private set; } = / double.PositiveInfinity;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1116-1117 | `public double MaxSignedWristDistance { get; private set; } = / double.NegativeInfinity;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1118-1118 | `public int SimultaneousPolarFrames { get; private set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1119-1119 | `public int TopologyTransitions { get; private set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1120-1120 | `public int TopologyCrossings { get; private set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1121-1122 | `private int _lastDefinedTopologySide;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1236-1237 | `private sealed class TraceEvent` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1238-1238 | `public string Event { get; set; } = string.Empty;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1239-1239 | `public int Frame { get; set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1240-1240 | `public double TimeSeconds { get; set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1241-1241 | `public string Route { get; set; } = string.Empty;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1242-1242 | `public int SourceStepIndex { get; set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1243-1243 | `public string SourceStation { get; set; } = string.Empty;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1244-1244 | `public int TargetStepIndex { get; set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1245-1245 | `public string TargetStation { get; set; } = string.Empty;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1246-1246 | `public string PathPhase { get; set; } = string.Empty;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1247-1247 | `public string ExecutionPhase { get; set; } = string.Empty;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1248-1248 | `public string ActiveArm { get; set; } = string.Empty;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1249-1249 | `public float ArrivalProgress { get; set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1250-1250 | `public bool IsPaused { get; set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1251-1251 | `public string Diagnostic { get; set; } = string.Empty;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1252-1252 | `public float Arm1J2Degrees { get; set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1253-1253 | `public float Arm1J3Degrees { get; set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1254-1254 | `public float Arm1J4Degrees { get; set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1255-1255 | `public float Arm2J2Degrees { get; set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1256-1256 | `public float Arm2J3Degrees { get; set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1257-1259 | `public float Arm2J4Degrees { get; set; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public override void _Ready()`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Ready` |
| 行号 | `TransferMaskArmMotionTrace.cs:L49-L64` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `ProcessPriority, _controller, _controller.ProgressChanged` |
| 调用的方法 | [代码事实] `GetNodeOrNull<TransferMaskDemoController>, Finish, CallDeferred, nameof` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 49-60 | `public override void _Ready() / ProcessPriority = 100; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 62-64 | `_controller.ProgressChanged += OnProgressChanged; / CallDeferred(nameof(BeginTrace));` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public override void _ExitTree()`

| 项目 | 内容 |
|---|---|
| 方法名 | `_ExitTree` |
| 行号 | `TransferMaskArmMotionTrace.cs:L66-L72` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `_ExitTree` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_controller.ProgressChanged, _csv` |
| 调用的方法 | [代码事实] `.Dispose` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 66-72 | `public override void _ExitTree() / if (_controller != null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `public override void _Process(double delta)`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Process` |
| 行号 | `TransferMaskArmMotionTrace.cs:L74-L130` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `double delta` |
| 主要作用 | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_elapsed, _previousArm1, _previousArm2, _hasPrevious, _frame` |
| 调用的方法 | [代码事实] `Finish, Mathf.Max, CaptureArm, _arm1.Observe, _arm2.Observe, WriteCsvRow, _csv.Flush, DriveFullCycle` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 74-77 | `public override void _Process(double delta) / if (!_started \|\| _finished \|\| _snapshot == null) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 79-90 | `_frame++; / _elapsed += delta; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 91-102 | `float dt = Mathf.Max((float)delta, 0.000001f); / ArmFrame arm1 = CaptureArm( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 103-111 | `TransferArmId.Arm2, / _controller.Arm2BaseOrigin, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 113-124 | `bool arm1Commanded = / _snapshot.ActiveArm == TransferArmId.Arm1 \|\| / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 126-130 | `if (_frame % 60 == 0) / _csv.Flush(); / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void BeginTrace()`

| 项目 | 内容 |
|---|---|
| 方法名 | `BeginTrace` |
| 行号 | `TransferMaskArmMotionTrace.cs:L132-L173` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `BeginTrace` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_absoluteReportDirectory, _csv, _routeIndex, _startedAt, _lastCompletedStep, _started` |
| 调用的方法 | [代码事实] `ProjectSettings.GlobalizePath, Directory.CreateDirectory, Path.Combine, WriteCsvHeader, Finish, FindRoute, _controller.SetContinuousEnabled, _controller.SelectRoute, _controller.ResetDemo, AddEvent, _controller.RunNext` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 132-135 | `private void BeginTrace() / if (_controller == null \|\| _finished) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 137-148 | `try / _absoluteReportDirectory = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 149-156 | `catch (Exception exception) / Finish( / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 158-163 | `_routeIndex = FindRoute(TransferRouteKind.InboundReturnCycle); / if (_routeIndex < 0) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 165-173 | `_startedAt = DateTimeOffset.Now; / _controller.SetContinuousEnabled(false); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private int FindRoute(TransferRouteKind kind)`

| 项目 | 内容 |
|---|---|
| 方法名 | `FindRoute` |
| 行号 | `TransferMaskArmMotionTrace.cs:L175-L184` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `int` |
| 参数 | `TransferRouteKind kind` |
| 主要作用 | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `int` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `i` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.BeginTrace@L132` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 175-181 | `private int FindRoute(TransferRouteKind kind) / for (int i = 0; i < _controller.Routes.Count; i++) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 183-184 | `return -1;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private void DriveFullCycle()`

| 项目 | 内容 |
|---|---|
| 方法名 | `DriveFullCycle` |
| 行号 | `TransferMaskArmMotionTrace.cs:L186-L205` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `DriveFullCycle` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_lastCompletedStep` |
| 调用的方法 | [代码事实] `AddEvent, Finish, _controller.RunNext` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace._Process@L74` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 186-189 | `private void DriveFullCycle() / if (_snapshot.ExecutionPhase != TransferExecutionPhase.Idle) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 191-193 | `int completedStep = _snapshot.CurrentSourceStepIndex; / if (completedStep <= _lastCompletedStep) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 195-202 | `_lastCompletedStep = completedStep; / int finalStep = _snapshot.Route.Steps.Count - 1; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 204-205 | `_controller.RunNext();` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private ArmFrame CaptureArm( TransferArmId arm, Node2D baseMover, Node2D baseOrigin, Node2D joint2, Node2D joint3, Node2D joint4, Node2D endEffector, ArmFrame previous, float dt)`

| 项目 | 内容 |
|---|---|
| 方法名 | `CaptureArm` |
| 行号 | `TransferMaskArmMotionTrace.cs:L207-L332` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `ArmFrame` |
| 参数 | `TransferArmId arm`<br>`Node2D baseMover`<br>`Node2D baseOrigin`<br>`Node2D joint2`<br>`Node2D joint3`<br>`Node2D joint4`<br>`Node2D endEffector`<br>`ArmFrame previous`<br>`float dt` |
| 主要作用 | [代码事实] 实现 `CaptureArm` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `ArmFrame` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `Arm, BaseMover, BaseOrigin, Joint2Position, Joint3Position, Joint4Position, J2, J3, J4, EndEffector, ToolAngle, sample.J2Wrapped, sample.J3Wrapped, sample.J4Wrapped, sample.BendMagnitude, sample.Link1Measured, sample.Link2Measured, sample.Tcp, sample.TopologyValid, sample.Wrist, sample.WristDistance, sample.SignedWristDistance, sample.TopologyRegion, sample.WristJointResidual, sample.TopologyError, sample.RadialDistance, sample.PolarAngle, sample.BaseVelocity, sample.TcpVelocity, sample.J2Velocity, sample.J3Velocity, sample.J4Velocity, sample.ToolAngularVelocity, sample.RadialVelocity, sample.TangentialVelocity, sample.RadialStep, sample.TangentialStep` |
| 调用的方法 | [代码事实] `PlanarArmKinematics.WrapAngle, Mathf.Abs, sample.Joint2Position.DistanceTo, sample.Joint3Position.DistanceTo, _controller.PickupLocalOffset.Rotated, Vector2.FromAngle, TransferWristTopologyGuard.TryEvaluate, Mathf.Max, topology.WristGlobal.DistanceTo, sample.Wrist.DistanceTo, (sample.Wrist - sample.BaseOrigin).Dot, polarOffset.Length, polarOffset.LengthSquared, polarOffset.Angle, Mathf.AngleDifference, Mathf.Min` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace._Process@L74` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 207-218 | `private ArmFrame CaptureArm( / TransferArmId arm, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 219-230 | `Arm = arm, / BaseMover = baseMover.GlobalPosition, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 231-242 | `}; / sample.J2Wrapped = PlanarArmKinematics.WrapAngle(sample.J2); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 243-254 | `endEffector.GlobalRotation); / Vector2 toolDirection = Vector2.FromAngle(sample.ToolAngle); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 255-266 | `sample.BaseOrigin, / sample.Tcp, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 267-278 | `topology.SignedWristDistance; / sample.TopologyRegion = topology.Region; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 279-284 | `sample.SignedWristDistance = / (sample.Wrist - sample.BaseOrigin).Dot(toolDirection); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 286-291 | `Vector2 polarOffset = sample.Tcp - sample.BaseOrigin; / sample.RadialDistance = polarOffset.Length(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 293-304 | `if (previous != null) / sample.BaseVelocity = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 305-316 | `Mathf.AngleDifference( / previous.ToolAngle, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 317-328 | `sample.PolarAngle) / dt; / sample.RadialStep = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 329-332 | `return sample;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private void OnProgressChanged(TransferProgressSnapshot snapshot)`

| 项目 | 内容 |
|---|---|
| 方法名 | `OnProgressChanged` |
| 行号 | `TransferMaskArmMotionTrace.cs:L334-L347` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `TransferProgressSnapshot snapshot` |
| 主要作用 | [代码事实] 响应 Signal、按钮或状态变化回调并更新控制状态。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_snapshot, _lastEventKey` |
| 调用的方法 | [代码事实] `AddEvent` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 334-342 | `private void OnProgressChanged(TransferProgressSnapshot snapshot) / _snapshot = snapshot; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 344-347 | `_lastEventKey = key; / if (_started) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void AddEvent(string eventType)`

| 项目 | 内容 |
|---|---|
| 方法名 | `AddEvent` |
| 行号 | `TransferMaskArmMotionTrace.cs:L349-L386` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `string eventType` |
| 主要作用 | [代码事实] 实现 `AddEvent` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Event, Frame, TimeSeconds, Route, SourceStepIndex, SourceStation, TargetStepIndex, TargetStation, PathPhase, ExecutionPhase, ActiveArm, ArrivalProgress, IsPaused, Diagnostic, Arm1J2Degrees, Arm1J3Degrees, Arm1J4Degrees, Arm2J2Degrees, Arm2J3Degrees, Arm2J4Degrees` |
| 调用的方法 | [代码事实] `SourceStation, TargetStepIndex, TargetStation, _snapshot.PathPhase.ToString, _snapshot.ExecutionPhase.ToString, _snapshot.ActiveArm.ToString, Mathf.RadToDeg, _events.Add` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.BeginTrace@L132, TransferMaskArmMotionTrace.DriveFullCycle@L186, TransferMaskArmMotionTrace.OnProgressChanged@L334` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 349-352 | `private void AddEvent(string eventType) / if (_snapshot == null) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 354-365 | `TraceEvent traceEvent = new() / Event = eventType, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 366-377 | `ExecutionPhase = / _snapshot.ExecutionPhase.ToString(), / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 378-386 | `Arm2J2Degrees = / Mathf.RadToDeg(_controller.Arm2Joint2.Rotation), / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private string SourceStation()`

| 项目 | 内容 |
|---|---|
| 方法名 | `SourceStation` |
| 行号 | `TransferMaskArmMotionTrace.cs:L388-L396` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `string` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `SourceStation` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `_snapshot.Route.Steps[index].Station.ToString` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.WriteCsvRow@L462` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 388-396 | `private string SourceStation() / if (_snapshot?.Route?.Steps == null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private int TargetStepIndex()`

| 项目 | 内容 |
|---|---|
| 方法名 | `TargetStepIndex` |
| 行号 | `TransferMaskArmMotionTrace.cs:L398-L404` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `int` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `TargetStepIndex` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `int` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.TargetStation@L406, TransferMaskArmMotionTrace.WriteCsvRow@L462` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 398-404 | `private int TargetStepIndex() / if (_snapshot?.Route?.Steps == null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private string TargetStation()`

| 项目 | 内容 |
|---|---|
| 方法名 | `TargetStation` |
| 行号 | `TransferMaskArmMotionTrace.cs:L406-L412` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `string` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `TargetStation` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `TargetStepIndex, _snapshot.Route.Steps[index].Station.ToString` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.WriteCsvRow@L462` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 406-412 | `private string TargetStation() / int index = TargetStepIndex(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private void WriteCsvHeader()`

| 项目 | 内容 |
|---|---|
| 方法名 | `WriteCsvHeader` |
| 行号 | `TransferMaskArmMotionTrace.cs:L414-L427` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 把诊断或运行结果序列化到输出介质。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `line.Append, AppendArmHeader, _csv.WriteLine` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.BeginTrace@L132` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 414-425 | `private void WriteCsvHeader() / StringBuilder line = new(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 426-427 | `_csv.WriteLine(line);` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static void AppendArmHeader(StringBuilder line, string prefix)`

| 项目 | 内容 |
|---|---|
| 方法名 | `AppendArmHeader` |
| 行号 | `TransferMaskArmMotionTrace.cs:L429-L460` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `StringBuilder line`<br>`string prefix` |
| 主要作用 | [代码事实] 实现 `AppendArmHeader` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `line.Append(',').Append(prefix).Append('_').Append, line.Append(',').Append(prefix).Append, line.Append(',').Append, line.Append` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.WriteCsvHeader@L414` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 429-440 | `private static void AppendArmHeader(StringBuilder line, string prefix) / string[] fields = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 441-452 | `"bend_magnitude_deg", / "joint2_x", "joint2_y", "joint3_x", "joint3_y", / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 453-460 | `"radial_distance", "polar_angle_deg", / "radial_velocity", "tangential_velocity", / …` | [代码事实] 遍历候选、采样或场景集合。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void WriteCsvRow(ArmFrame arm1, ArmFrame arm2, float dt)`

| 项目 | 内容 |
|---|---|
| 方法名 | `WriteCsvRow` |
| 行号 | `TransferMaskArmMotionTrace.cs:L462-L496` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `ArmFrame arm1`<br>`ArmFrame arm2`<br>`float dt` |
| 主要作用 | [代码事实] 把诊断或运行结果序列化到输出介质。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Add, SourceStation, TargetStepIndex, TargetStation, _snapshot.PathPhase.ToString, _snapshot.ExecutionPhase.ToString, _snapshot.ActiveArm.ToString, Mathf.RadToDeg, wafer.DistanceTo, AppendArm, _csv.WriteLine` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace._Process@L74` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 462-473 | `private void WriteCsvRow(ArmFrame arm1, ArmFrame arm2, float dt) / Vector2 wafer = _controller.Wafer.GlobalPosition; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 474-485 | `Add(line, _snapshot.PathPhase.ToString()); / Add(line, _snapshot.ExecutionPhase.ToString()); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 486-496 | `line, / arm1, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private void AppendArm( StringBuilder line, ArmFrame arm, bool commanded)`

| 项目 | 内容 |
|---|---|
| 方法名 | `AppendArm` |
| 行号 | `TransferMaskArmMotionTrace.cs:L498-L558` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `StringBuilder line`<br>`ArmFrame arm`<br>`bool commanded` |
| 主要作用 | [代码事实] 实现 `AppendArm` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Add, arm.BaseVelocity.Length, Mathf.RadToDeg, arm.TcpVelocity.Length, SideSign, arm.TopologyRegion.ToString` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.WriteCsvRow@L462` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 498-509 | `private void AppendArm( / StringBuilder line, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 510-521 | `Add(line, arm.BaseVelocity.Length()); / Add(line, Mathf.RadToDeg(arm.J2)); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 522-533 | `Add(line, arm.Joint2Position.Y); / Add(line, arm.Joint3Position.X); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 534-545 | `Add(line, arm.Tcp.Y); / Add(line, arm.TcpVelocity.X); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 546-557 | `Add(line, arm.RadialDistance); / Add(line, Mathf.RadToDeg(arm.PolarAngle)); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 558-558 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static int SideSign(TransferWristTopologyRegion region)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SideSign` |
| 行号 | `TransferMaskArmMotionTrace.cs:L560-L568` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `int` |
| 参数 | `TransferWristTopologyRegion region` |
| 主要作用 | [代码事实] 实现 `SideSign` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `int` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.AppendArm@L498, TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 560-568 | `private static int SideSign(TransferWristTopologyRegion region) / return region switch / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static void Add( StringBuilder line, string value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Add` |
| 行号 | `TransferMaskArmMotionTrace.cs:L570-L579` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `StringBuilder line`<br>`string value` |
| 主要作用 | [代码事实] 实现 `Add` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `line.Append, line.Append('"')             .Append((value ?? string.Empty).Replace("\"", "\"\""))             .Append, line.Append('"')             .Append, (value ?? string.Empty).Replace` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.WriteCsvRow@L462, TransferMaskArmMotionTrace.AppendArm@L498, TransferMaskArmMotionTrace.Add@L581, TransferMaskArmMotionTrace.Add@L586, TransferMaskArmMotionTrace.Add@L591, TransferMaskArmMotionTrace.Add@L598, TransferMaskDemoController.DiscoverSceneData@L651, TransferMaskDemoController.InitializeProgressStates@L2715, TransferProgressPanel.RebuildItems@L133, TransferRouteDefinition.TryValidate@L11, TransferRouteDefinition.ToValues@L54, TransferStationMotionPath.TransferStationMotionPath@L101, TransferStationMotionPlanner.TryBuild@L303, ProceduralInlinePlannerValidation._Ready@L43, ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.ValidateModeSwitchReproducibility@L430, ProceduralInlinePlannerValidation.ValidateOrientationModes@L468, ProceduralInlinePlannerValidation.ValidateProblemStationImprovement@L517, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.BuildPlannerFailureHoldPath@L1185, ProceduralTransferController.AddUniquePlannerAngle@L1786, ProceduralTransferController.BuildPlannerTrimCandidates@L1797, ProceduralTransferController.AddUniquePlannerTrim@L1821, ProceduralTransferController.RebuildPathLengthCache@L2500` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 570-579 | `private static void Add( / StringBuilder line, / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static void Add(StringBuilder line, bool value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Add` |
| 行号 | `TransferMaskArmMotionTrace.cs:L581-L584` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `StringBuilder line`<br>`bool value` |
| 主要作用 | [代码事实] 实现 `Add` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Add` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.WriteCsvRow@L462, TransferMaskArmMotionTrace.AppendArm@L498, TransferMaskArmMotionTrace.Add@L581, TransferMaskArmMotionTrace.Add@L586, TransferMaskArmMotionTrace.Add@L591, TransferMaskArmMotionTrace.Add@L598, TransferMaskDemoController.DiscoverSceneData@L651, TransferMaskDemoController.InitializeProgressStates@L2715, TransferProgressPanel.RebuildItems@L133, TransferRouteDefinition.TryValidate@L11, TransferRouteDefinition.ToValues@L54, TransferStationMotionPath.TransferStationMotionPath@L101, TransferStationMotionPlanner.TryBuild@L303, ProceduralInlinePlannerValidation._Ready@L43, ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.ValidateModeSwitchReproducibility@L430, ProceduralInlinePlannerValidation.ValidateOrientationModes@L468, ProceduralInlinePlannerValidation.ValidateProblemStationImprovement@L517, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.BuildPlannerFailureHoldPath@L1185, ProceduralTransferController.AddUniquePlannerAngle@L1786, ProceduralTransferController.BuildPlannerTrimCandidates@L1797, ProceduralTransferController.AddUniquePlannerTrim@L1821, ProceduralTransferController.RebuildPathLengthCache@L2500` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 581-584 | `private static void Add(StringBuilder line, bool value) / Add(line, value ? "true" : "false");` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static void Add(StringBuilder line, int value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Add` |
| 行号 | `TransferMaskArmMotionTrace.cs:L586-L589` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `StringBuilder line`<br>`int value` |
| 主要作用 | [代码事实] 实现 `Add` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Add, value.ToString` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.WriteCsvRow@L462, TransferMaskArmMotionTrace.AppendArm@L498, TransferMaskArmMotionTrace.Add@L581, TransferMaskArmMotionTrace.Add@L586, TransferMaskArmMotionTrace.Add@L591, TransferMaskArmMotionTrace.Add@L598, TransferMaskDemoController.DiscoverSceneData@L651, TransferMaskDemoController.InitializeProgressStates@L2715, TransferProgressPanel.RebuildItems@L133, TransferRouteDefinition.TryValidate@L11, TransferRouteDefinition.ToValues@L54, TransferStationMotionPath.TransferStationMotionPath@L101, TransferStationMotionPlanner.TryBuild@L303, ProceduralInlinePlannerValidation._Ready@L43, ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.ValidateModeSwitchReproducibility@L430, ProceduralInlinePlannerValidation.ValidateOrientationModes@L468, ProceduralInlinePlannerValidation.ValidateProblemStationImprovement@L517, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.BuildPlannerFailureHoldPath@L1185, ProceduralTransferController.AddUniquePlannerAngle@L1786, ProceduralTransferController.BuildPlannerTrimCandidates@L1797, ProceduralTransferController.AddUniquePlannerTrim@L1821, ProceduralTransferController.RebuildPathLengthCache@L2500` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 586-589 | `private static void Add(StringBuilder line, int value) / Add(line, value.ToString(CultureInfo.InvariantCulture));` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static void Add(StringBuilder line, double value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Add` |
| 行号 | `TransferMaskArmMotionTrace.cs:L591-L596` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `StringBuilder line`<br>`double value` |
| 主要作用 | [代码事实] 实现 `Add` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Add, value.ToString` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.WriteCsvRow@L462, TransferMaskArmMotionTrace.AppendArm@L498, TransferMaskArmMotionTrace.Add@L581, TransferMaskArmMotionTrace.Add@L586, TransferMaskArmMotionTrace.Add@L591, TransferMaskArmMotionTrace.Add@L598, TransferMaskDemoController.DiscoverSceneData@L651, TransferMaskDemoController.InitializeProgressStates@L2715, TransferProgressPanel.RebuildItems@L133, TransferRouteDefinition.TryValidate@L11, TransferRouteDefinition.ToValues@L54, TransferStationMotionPath.TransferStationMotionPath@L101, TransferStationMotionPlanner.TryBuild@L303, ProceduralInlinePlannerValidation._Ready@L43, ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.ValidateModeSwitchReproducibility@L430, ProceduralInlinePlannerValidation.ValidateOrientationModes@L468, ProceduralInlinePlannerValidation.ValidateProblemStationImprovement@L517, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.BuildPlannerFailureHoldPath@L1185, ProceduralTransferController.AddUniquePlannerAngle@L1786, ProceduralTransferController.BuildPlannerTrimCandidates@L1797, ProceduralTransferController.AddUniquePlannerTrim@L1821, ProceduralTransferController.RebuildPathLengthCache@L2500` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 591-596 | `private static void Add(StringBuilder line, double value) / Add( / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static void Add(StringBuilder line, float value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Add` |
| 行号 | `TransferMaskArmMotionTrace.cs:L598-L605` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `StringBuilder line`<br>`float value` |
| 主要作用 | [代码事实] 实现 `Add` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Add, float.IsFinite, value.ToString` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.AddEvent@L349, TransferMaskArmMotionTrace.WriteCsvRow@L462, TransferMaskArmMotionTrace.AppendArm@L498, TransferMaskArmMotionTrace.Add@L581, TransferMaskArmMotionTrace.Add@L586, TransferMaskArmMotionTrace.Add@L591, TransferMaskArmMotionTrace.Add@L598, TransferMaskDemoController.DiscoverSceneData@L651, TransferMaskDemoController.InitializeProgressStates@L2715, TransferProgressPanel.RebuildItems@L133, TransferRouteDefinition.TryValidate@L11, TransferRouteDefinition.ToValues@L54, TransferStationMotionPath.TransferStationMotionPath@L101, TransferStationMotionPlanner.TryBuild@L303, ProceduralInlinePlannerValidation._Ready@L43, ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.ValidateModeSwitchReproducibility@L430, ProceduralInlinePlannerValidation.ValidateOrientationModes@L468, ProceduralInlinePlannerValidation.ValidateProblemStationImprovement@L517, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.BuildLegacyOffsetPath@L1080, ProceduralTransferController.CommitOptimizedOffsetPath@L1148, ProceduralTransferController.BuildPlannerFailureHoldPath@L1185, ProceduralTransferController.AddUniquePlannerAngle@L1786, ProceduralTransferController.BuildPlannerTrimCandidates@L1797, ProceduralTransferController.AddUniquePlannerTrim@L1821, ProceduralTransferController.RebuildPathLengthCache@L2500` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 598-605 | `private static void Add(StringBuilder line, float value) / Add( / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

### `private void Finish(bool success, string message)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Finish` |
| 行号 | `TransferMaskArmMotionTrace.cs:L607-L638` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `bool success`<br>`string message` |
| 主要作用 | [代码事实] 实现 `Finish` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_finished, _csv, success, message` |
| 调用的方法 | [代码事实] `.Flush, .Dispose, string.IsNullOrEmpty, WriteEvents, WriteMetadata, WriteAnalysis, GD.Print, GetTree().Quit, GetTree` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace._Ready@L49, TransferMaskArmMotionTrace._Process@L74, TransferMaskArmMotionTrace.BeginTrace@L132, TransferMaskArmMotionTrace.DriveFullCycle@L186` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 607-611 | `private void Finish(bool success, string message) / if (_finished) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 613-624 | `try / _csv?.Flush(); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 625-629 | `catch (Exception exception) / success = false; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 631-638 | `string prefix = success ? "PASS" : "FAIL"; / GD.Print( / …` | [代码事实] 检查条件并选择失败或分支路径；结束节点或 headless 进程；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void WriteEvents()`

| 项目 | 内容 |
|---|---|
| 方法名 | `WriteEvents` |
| 行号 | `TransferMaskArmMotionTrace.cs:L640-L652` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 把诊断或运行结果序列化到输出介质。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `WriteIndented` |
| 调用的方法 | [代码事实] `File.WriteAllText, Path.Combine, JsonSerializer.Serialize` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.Finish@L607` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 640-651 | `private void WriteEvents() / JsonSerializerOptions options = new() / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 652-652 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void WriteMetadata(bool success, string message)`

| 项目 | 内容 |
|---|---|
| 方法名 | `WriteMetadata` |
| 行号 | `TransferMaskArmMotionTrace.cs:L654-L682` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `bool success`<br>`string message` |
| 主要作用 | [代码事实] 把诊断或运行结果序列化到输出介质。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `WriteIndented` |
| 调用的方法 | [代码事实] `.RouteKind.ToString, File.WriteAllText, Path.Combine, JsonSerializer.Serialize` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.Finish@L607` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 654-665 | `private void WriteMetadata(bool success, string message) / var metadata = new / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 666-677 | `_snapshot?.Route?.RouteKind.ToString() ?? string.Empty, / sourceScene = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 678-682 | `JsonSerializer.Serialize( / metadata, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void WriteAnalysis(bool success, string message)`

| 项目 | 内容 |
|---|---|
| 方法名 | `WriteAnalysis` |
| 行号 | `TransferMaskArmMotionTrace.cs:L684-L1007` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `bool success`<br>`string message` |
| 主要作用 | [代码事实] 把诊断或运行结果序列化到输出介质。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `report.AppendLine, report.Append("- 结果：")             .Append(success ? "通过" : "失败")             .Append("。")             .AppendLine, report.Append("- 结果：")             .Append(success ? "通过" : "失败")             .Append, report.Append("- 结果：")             .Append, report.Append, report.Append("- 说明：").Append(message).AppendLine, report.Append("- 说明：").Append, report.Append("- 路线：")             .Append(_snapshot?.Route?.DisplayName ?? string.Empty)             .AppendLine, report.Append("- 路线：")             .Append, report.Append("- 采样：")             .Append(_frame)             .Append(" 帧，仿真时间 ")             .Append(_elapsed.ToString("F3", CultureInfo.InvariantCulture))             .AppendLine, report.Append("- 采样：")             .Append(_frame)             .Append(" 帧，仿真时间 ")             .Append, report.Append("- 采样：")             .Append(_frame)             .Append, report.Append("- 采样：")             .Append, _elapsed.ToString, report.Append("\| 基座职责 \| A—B 轴移动 \| 腔室中心固定 \|")             .AppendLine, report.Append("\| Action Zero TargetBend \| ")             .Append(F(_controller.Arm1ActionZeroTargetBendDegrees))             .Append("° \| ")             .Append(F(_controller.Arm2ActionZeroTargetBendDegrees))             .AppendLine, report.Append("\| Action Zero TargetBend \| ")             .Append(F(_controller.Arm1ActionZeroTargetBendDegrees))             .Append("° \| ")             .Append, report.Append("\| Action Zero TargetBend \| ")             .Append(F(_controller.Arm1ActionZeroTargetBendDegrees))             .Append, report.Append("\| Action Zero TargetBend \| ")             .Append, F, report.Append("\| BendSign \| ")             .Append(_controller.Arm1ActionZeroBendSign)             .Append(" \| ")             .Append(_controller.Arm2ActionZeroBendSign)             .AppendLine, report.Append("\| BendSign \| ")             .Append(_controller.Arm1ActionZeroBendSign)             .Append(" \| ")             .Append, report.Append("\| BendSign \| ")             .Append(_controller.Arm1ActionZeroBendSign)             .Append, report.Append("\| BendSign \| ")             .Append, report.Append("\| 期望 WristSide \| ")             .Append(_controller.Arm1ActionZeroExpectedWristSide)             .Append(" \| ")             .Append(_controller.Arm2ActionZeroExpectedWristSide)             .AppendLine, report.Append("\| 期望 WristSide \| ")             .Append(_controller.Arm1ActionZeroExpectedWristSide)             .Append(" \| ")             .Append, report.Append("\| 期望 WristSide \| ")             .Append(_controller.Arm1ActionZeroExpectedWristSide)             .Append, report.Append("\| 期望 WristSide \| ")             .Append, report.Append("\| Action Zero 带符号腕点距离 \| ")             .Append(F(_controller.Arm1ActionZeroSignedWristDistance))             .Append(" px \| ")             .Append(F(_controller.Arm2ActionZeroSignedWristDistance))             .AppendLine, report.Append("\| Action Zero 带符号腕点距离 \| ")             .Append(F(_controller.Arm1ActionZeroSignedWristDistance))             .Append(" px \| ")             .Append, report.Append("\| Action Zero 带符号腕点距离 \| ")             .Append(F(_controller.Arm1ActionZeroSignedWristDistance))             .Append, report.Append("\| Action Zero 带符号腕点距离 \| ")             .Append, report.Append("\| 基准连杆 L1 / L2 \| ")             .Append(F(_controller.Link1Length))             .Append(" / ")             .Append(F(_controller.Link2Length))             .Append(" px \| ")             .Append(F(_controller.Link1Length))             .Append(" / ")             .Append(F(_controller.Link2Length))             .AppendLine, report.Append("\| 基准连杆 L1 / L2 \| ")             .Append(F(_controller.Link1Length))             .Append(" / ")             .Append(F(_controller.Link2Length))             .Append(" px \| ")             .Append(F(_controller.Link1Length))             .Append(" / ")             .Append, report.Append("\| 基准连杆 L1 / L2 \| ")             .Append(F(_controller.Link1Length))             .Append(" / ")             .Append(F(_controller.Link2Length))             .Append(" px \| ")             .Append(F(_controller.Link1Length))             .Append, report.Append("\| 基准连杆 L1 / L2 \| ")             .Append(F(_controller.Link1Length))             .Append(" / ")             .Append(F(_controller.Link2Length))             .Append(" px \| ")             .Append, report.Append("\| 基准连杆 L1 / L2 \| ")             .Append(F(_controller.Link1Length))             .Append(" / ")             .Append(F(_controller.Link2Length))             .Append, report.Append("\| 基准连杆 L1 / L2 \| ")             .Append(F(_controller.Link1Length))             .Append(" / ")             .Append, report.Append("\| 基准连杆 L1 / L2 \| ")             .Append(F(_controller.Link1Length))             .Append, report.Append("\| 基准连杆 L1 / L2 \| ")             .Append, AddMetric, AddRangeMetric, Mathf.RadToDeg, Enum.GetValues<TransferWristTopologyRegion>, report.Append("\| ").Append(region).Append(" \| ")                 .Append(_arm1.RegionFrames(region))                 .Append(" \| ")                 .Append(_arm2.RegionFrames(region))                 .AppendLine, report.Append("\| ").Append(region).Append(" \| ")                 .Append(_arm1.RegionFrames(region))                 .Append(" \| ")                 .Append, report.Append("\| ").Append(region).Append(" \| ")                 .Append(_arm1.RegionFrames(region))                 .Append, report.Append("\| ").Append(region).Append(" \| ")                 .Append, report.Append("\| ").Append(region).Append, report.Append("\| ").Append, _arm1.RegionFrames, _arm2.RegionFrames, report.Append("- Arm1 基座累计移动 ")             .Append(F(_arm1.BaseTravel))             .Append(" px；Arm2 为 ")             .Append(F(_arm2.BaseTravel))             .AppendLine, report.Append("- Arm1 基座累计移动 ")             .Append(F(_arm1.BaseTravel))             .Append(" px；Arm2 为 ")             .Append, report.Append("- Arm1 基座累计移动 ")             .Append(F(_arm1.BaseTravel))             .Append, report.Append("- Arm1 基座累计移动 ")             .Append, report.Append("- Arm1 / Arm2 的 Action Zero 分别为 ")             .Append(F(_controller.Arm1ActionZeroTargetBendDegrees))             .Append("° ")             .Append(_controller.Arm1ActionZeroExpectedWristSide)             .Append(" 与 ")             .Append(F(_controller.Arm2ActionZeroTargetBendDegrees))             .Append("° ")             .Append(_controller.Arm2ActionZeroExpectedWristSide)             .AppendLine, report.Append("- Arm1 / Arm2 的 Action Zero 分别为 ")             .Append(F(_controller.Arm1ActionZeroTargetBendDegrees))             .Append("° ")             .Append(_controller.Arm1ActionZeroExpectedWristSide)             .Append(" 与 ")             .Append(F(_controller.Arm2ActionZeroTargetBendDegrees))             .Append("° ")             .Append, report.Append("- Arm1 / Arm2 的 Action Zero 分别为 ")             .Append(F(_controller.Arm1ActionZeroTargetBendDegrees))             .Append("° ")             .Append(_controller.Arm1ActionZeroExpectedWristSide)             .Append(" 与 ")             .Append(F(_controller.Arm2ActionZeroTargetBendDegrees))             .Append, report.Append("- Arm1 / Arm2 的 Action Zero 分别为 ")             .Append(F(_controller.Arm1ActionZeroTargetBendDegrees))             .Append("° ")             .Append(_controller.Arm1ActionZeroExpectedWristSide)             .Append(" 与 ")             .Append, report.Append("- Arm1 / Arm2 的 Action Zero 分别为 ")             .Append(F(_controller.Arm1ActionZeroTargetBendDegrees))             .Append("° ")             .Append(_controller.Arm1ActionZeroExpectedWristSide)             .Append, report.Append("- Arm1 / Arm2 的 Action Zero 分别为 ")             .Append(F(_controller.Arm1ActionZeroTargetBendDegrees))             .Append("° ")             .Append, report.Append("- Arm1 / Arm2 的 Action Zero 分别为 ")             .Append(F(_controller.Arm1ActionZeroTargetBendDegrees))             .Append, report.Append("- Arm1 / Arm2 的 Action Zero 分别为 ")             .Append, report.Append("- Arm2 径向与切向同帧超过阈值的采样为 ")             .Append(_arm2.SimultaneousPolarFrames)             .AppendLine, report.Append("- Arm2 径向与切向同帧超过阈值的采样为 ")             .Append, report.Append("- 非命令期累计关节漂移：Arm1 ")             .Append(F(_arm1.InactiveJointTravelDegrees))             .Append("°，Arm2 ")             .Append(F(_arm2.InactiveJointTravelDegrees))             .AppendLine, report.Append("- 非命令期累计关节漂移：Arm1 ")             .Append(F(_arm1.InactiveJointTravelDegrees))             .Append("°，Arm2 ")             .Append, report.Append("- 非命令期累计关节漂移：Arm1 ")             .Append(F(_arm1.InactiveJointTravelDegrees))             .Append, report.Append("- 非命令期累计关节漂移：Arm1 ")             .Append, report.Append("- Arm1 与 Arm2 的 TCP 路径长度分别为 ")             .Append(F(_arm1.TcpTravel))             .Append(" px 和 ")             .Append(F(_arm2.TcpTravel))             .AppendLine, report.Append("- Arm1 与 Arm2 的 TCP 路径长度分别为 ")             .Append(F(_arm1.TcpTravel))             .Append(" px 和 ")             .Append, report.Append("- Arm1 与 Arm2 的 TCP 路径长度分别为 ")             .Append(F(_arm1.TcpTravel))             .Append, report.Append("- Arm1 与 Arm2 的 TCP 路径长度分别为 ")             .Append, report.Append("- Arm1 最小腕点距离为 ")             .Append(F(_arm1.MinWristDistance))             .Append(" px，Singular 标记 ")             .Append(_arm1.RegionFrames(                 TransferWristTopologyRegion.Singular))             .Append(" 帧，Front 标记 ")             .Append(_arm1.RegionFrames(                 TransferWristTopologyRegion.Front))             .AppendLine, report.Append("- Arm1 最小腕点距离为 ")             .Append(F(_arm1.MinWristDistance))             .Append(" px，Singular 标记 ")             .Append(_arm1.RegionFrames(                 TransferWristTopologyRegion.Singular))             .Append(" 帧，Front 标记 ")             .Append, report.Append("- Arm1 最小腕点距离为 ")             .Append(F(_arm1.MinWristDistance))             .Append(" px，Singular 标记 ")             .Append(_arm1.RegionFrames(                 TransferWristTopologyRegion.Singular))             .Append, report.Append("- Arm1 最小腕点距离为 ")             .Append(F(_arm1.MinWristDistance))             .Append(" px，Singular 标记 ")             .Append, report.Append("- Arm1 最小腕点距离为 ")             .Append(F(_arm1.MinWristDistance))             .Append, report.Append("- Arm1 最小腕点距离为 ")             .Append, report.Append("- Arm2 最小腕点距离为 ")             .Append(F(_arm2.MinWristDistance))             .Append(" px，Singular/Lateral 合计 ")             .Append(                 _arm2.RegionFrames(                     TransferWristTopologyRegion.Singular) +                 _arm2.RegionFrames(                     TransferWristTopologyRegion.Lateral))             .Append, report.Append("- Arm2 最小腕点距离为 ")             .Append(F(_arm2.MinWristDistance))             .Append(" px，Singular/Lateral 合计 ")             .Append, report.Append("- Arm2 最小腕点距离为 ")             .Append(F(_arm2.MinWristDistance))             .Append, report.Append("- Arm2 最小腕点距离为 ")             .Append, report.Append("本轮按计划主动完成 ")                 .Append(_arm2.TopologyCrossings)                 .AppendLine, report.Append("本轮按计划主动完成 ")                 .Append, report.Append("- Arm1 最大单帧关节步长 ")             .Append(F(_arm1.MaxJointStepDegrees))             .Append("°，Arm2 为 ")             .Append(F(_arm2.MaxJointStepDegrees))             .AppendLine, report.Append("- Arm1 最大单帧关节步长 ")             .Append(F(_arm1.MaxJointStepDegrees))             .Append("°，Arm2 为 ")             .Append, report.Append("- Arm1 最大单帧关节步长 ")             .Append(F(_arm1.MaxJointStepDegrees))             .Append, report.Append("- Arm1 最大单帧关节步长 ")             .Append, report.Append("- Arm1 的径向/切向同帧计数来自其 " +                           "Radial/Transition/Inline 混合路径，仅作比较；")             .AppendLine, File.WriteAllText, Path.Combine, report.ToString` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.Finish@L607` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 684-695 | `private void WriteAnalysis(bool success, string message) / StringBuilder report = new(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 696-707 | `report.Append("- 路线：") / .Append(_snapshot?.Route?.DisplayName ?? string.Empty) / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 708-710 | `"- 探针只读取生产节点，并通过既有公开命令驱动路线；" + / "没有写入基座、关节、Mask 或状态机属性。"); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 712-723 | `report.AppendLine("## 数学口径"); / report.AppendLine(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 724-728 | `report.AppendLine(); / report.AppendLine( / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 730-741 | `report.AppendLine("## 配置语义对比"); / report.AppendLine(); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 742-753 | `report.Append("\| BendSign \| ") / .Append(_controller.Arm1ActionZeroBendSign) / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 754-765 | `.Append(" px \| ") / .Append(F(_controller.Arm2ActionZeroSignedWristDistance)) / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 766-777 | `report.AppendLine(); / report.AppendLine("## 实测汇总"); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 778-789 | `AddMetric( / report, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 790-801 | `AddMetric( / report, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 802-813 | `AddMetric( / report, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 814-825 | `AddMetric( / report, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 826-837 | `AddMetric( / report, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 838-849 | `Mathf.RadToDeg(_arm2.MaxBend), / "°"); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 850-861 | `"带符号腕点距离范围", / _arm1.MinSignedWristDistance, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 862-873 | `AddMetric( / report, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 874-885 | `AddMetric( / report, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 886-897 | `report.AppendLine(); / report.AppendLine("## 腕点拓扑分布"); / …` | [代码事实] 遍历候选、采样或场景集合。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 898-901 | `.Append(_arm2.RegionFrames(region)) / .AppendLine(" \|"); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 903-914 | `report.AppendLine("## 自动差异分析"); / report.AppendLine(); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 915-926 | `.Append(" 与 ") / .Append(F(_controller.Arm2ActionZeroTargetBendDegrees)) / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 927-938 | `.Append("°，Arm2 ") / .Append(F(_arm2.InactiveJointTravelDegrees)) / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 940-951 | `report.AppendLine("## 风险标记"); / report.AppendLine(); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 952-963 | `"并发生 Rear/Front 拓扑变化；这是后续运动学审计的高优先级风险，" + / "本跟踪任务不修改该路径。"); / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 964-975 | `report.Append("本轮按计划主动完成 ") / .Append(_arm2.TopologyCrossings) / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 976-987 | `report.Append("- Arm1 最大单帧关节步长 ") / .Append(F(_arm1.MaxJointStepDegrees)) / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 988-999 | `report.AppendLine(); / report.AppendLine("## 文件解释"); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1001-1007 | `File.WriteAllText( / Path.Combine( / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static void AddMetric( StringBuilder report, string name, double arm1, double arm2, string unit)`

| 项目 | 内容 |
|---|---|
| 方法名 | `AddMetric` |
| 行号 | `TransferMaskArmMotionTrace.cs:L1009-L1019` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `StringBuilder report`<br>`string name`<br>`double arm1`<br>`double arm2`<br>`string unit` |
| 主要作用 | [代码事实] 实现 `AddMetric` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `report.Append("\| ").Append(name).Append(" \| ")             .Append(F(arm1)).Append(unit).Append(" \| ")             .Append(F(arm2)).Append(unit).AppendLine, report.Append("\| ").Append(name).Append(" \| ")             .Append(F(arm1)).Append(unit).Append(" \| ")             .Append(F(arm2)).Append, report.Append("\| ").Append(name).Append(" \| ")             .Append(F(arm1)).Append(unit).Append(" \| ")             .Append, report.Append("\| ").Append(name).Append(" \| ")             .Append(F(arm1)).Append(unit).Append, report.Append("\| ").Append(name).Append(" \| ")             .Append(F(arm1)).Append, report.Append("\| ").Append(name).Append(" \| ")             .Append, report.Append("\| ").Append(name).Append, report.Append("\| ").Append, report.Append, F` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.WriteAnalysis@L684` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1009-1019 | `private static void AddMetric( / StringBuilder report, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static void AddRangeMetric( StringBuilder report, string name, double arm1Min, double arm1Max, double arm2Min, double arm2Max, string unit)`

| 项目 | 内容 |
|---|---|
| 方法名 | `AddRangeMetric` |
| 行号 | `TransferMaskArmMotionTrace.cs:L1021-L1035` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `StringBuilder report`<br>`string name`<br>`double arm1Min`<br>`double arm1Max`<br>`double arm2Min`<br>`double arm2Max`<br>`string unit` |
| 主要作用 | [代码事实] 实现 `AddRangeMetric` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `report.Append("\| ").Append(name).Append(" \| ")             .Append(F(arm1Min)).Append("～").Append(F(arm1Max))             .Append(unit).Append(" \| ")             .Append(F(arm2Min)).Append("～").Append(F(arm2Max))             .Append(unit).AppendLine, report.Append("\| ").Append(name).Append(" \| ")             .Append(F(arm1Min)).Append("～").Append(F(arm1Max))             .Append(unit).Append(" \| ")             .Append(F(arm2Min)).Append("～").Append(F(arm2Max))             .Append, report.Append("\| ").Append(name).Append(" \| ")             .Append(F(arm1Min)).Append("～").Append(F(arm1Max))             .Append(unit).Append(" \| ")             .Append(F(arm2Min)).Append("～").Append, report.Append("\| ").Append(name).Append(" \| ")             .Append(F(arm1Min)).Append("～").Append(F(arm1Max))             .Append(unit).Append(" \| ")             .Append(F(arm2Min)).Append, report.Append("\| ").Append(name).Append(" \| ")             .Append(F(arm1Min)).Append("～").Append(F(arm1Max))             .Append(unit).Append(" \| ")             .Append, report.Append("\| ").Append(name).Append(" \| ")             .Append(F(arm1Min)).Append("～").Append(F(arm1Max))             .Append(unit).Append, report.Append("\| ").Append(name).Append(" \| ")             .Append(F(arm1Min)).Append("～").Append(F(arm1Max))             .Append, report.Append("\| ").Append(name).Append(" \| ")             .Append(F(arm1Min)).Append("～").Append, report.Append("\| ").Append(name).Append(" \| ")             .Append(F(arm1Min)).Append, report.Append("\| ").Append(name).Append(" \| ")             .Append, report.Append("\| ").Append(name).Append, report.Append("\| ").Append, report.Append, F` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.WriteAnalysis@L684` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1021-1032 | `private static void AddRangeMetric( / StringBuilder report, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1033-1035 | `.Append(F(arm2Min)).Append("～").Append(F(arm2Max)) / .Append(unit).AppendLine(" \|");` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static string F(double value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `F` |
| 行号 | `TransferMaskArmMotionTrace.cs:L1037-L1042` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `string` |
| 参数 | `double value` |
| 主要作用 | [代码事实] 实现 `F` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `double.IsFinite, value.ToString` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.WriteAnalysis@L684, TransferMaskArmMotionTrace.AddMetric@L1009, TransferMaskArmMotionTrace.AddRangeMetric@L1021` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1037-1042 | `private static string F(double value) / return double.IsFinite(value) / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

### `public ArmAggregate(string name)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ArmAggregate` |
| 行号 | `TransferMaskArmMotionTrace.cs:L1123-L1131` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `string name` |
| 主要作用 | [代码事实] 实现 `ArmAggregate` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Name, _regionFrames[region]` |
| 调用的方法 | [代码事实] `Enum.GetValues<TransferWristTopologyRegion>` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1123-1131 | `public ArmAggregate(string name) / Name = name; / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `public void Observe( ArmFrame sample, bool commanded, float dt)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Observe` |
| 行号 | `TransferMaskArmMotionTrace.cs:L1133-L1226` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `ArmFrame sample`<br>`bool commanded`<br>`float dt` |
| 主要作用 | [代码事实] 实现 `Observe` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_lastDefinedTopologySide, MinBend, MaxBend, MinWristDistance, MaxWristDistance, MinSignedWristDistance, MaxSignedWristDistance, MaxTcpSpeed, MaxBaseSpeed, BaseTravel, TcpTravel, J2TravelDegrees, J3TravelDegrees, J4TravelDegrees, MaxJointStepDegrees, MaxRawJointStepDegrees, InactiveBaseTravel, InactiveJointTravelDegrees, _previous, _previousCommanded, Frames, CommandedFrames, _regionFrames[sample.TopologyRegion], TopologyCrossings, SimultaneousPolarFrames, TopologyTransitions` |
| 调用的方法 | [代码事实] `Math.Min, Math.Max, sample.TcpVelocity.Length, sample.BaseVelocity.Length, sample.BaseMover.DistanceTo, sample.Tcp.DistanceTo, Mathf.RadToDeg, Mathf.Abs, Mathf.AngleDifference` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace._Process@L74` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1133-1144 | `public void Observe( / ArmFrame sample, / …` | [代码事实] 检查条件并选择失败或分支路径；按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1145-1154 | `TransferWristTopologyRegion.Front => 1, / _ => 0 / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1156-1167 | `_lastDefinedTopologySide = topologySide; / MinBend = Math.Min(MinBend, sample.BendMagnitude); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1168-1179 | `MaxSignedWristDistance = / Math.Max( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1180-1191 | `if (_previous != null) / double baseStep = / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1192-1203 | `Mathf.AngleDifference(_previous.J4, sample.J4))); / double rawJ2Step = Mathf.RadToDeg(Mathf.Abs( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 1204-1215 | `MaxJointStepDegrees = / Math.Max( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1216-1222 | `if (!commanded && !_previousCommanded) / InactiveBaseTravel += baseStep; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 1224-1226 | `_previous = sample; / _previousCommanded = commanded;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public int RegionFrames(TransferWristTopologyRegion region)`

| 项目 | 内容 |
|---|---|
| 方法名 | `RegionFrames` |
| 行号 | `TransferMaskArmMotionTrace.cs:L1228-L1233` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `int` |
| 参数 | `TransferWristTopologyRegion region` |
| 主要作用 | [代码事实] 实现 `RegionFrames` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `int` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `_regionFrames.TryGetValue` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.WriteAnalysis@L684` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1228-1233 | `public int RegionFrames(TransferWristTopologyRegion region) / return _regionFrames.TryGetValue(region, out int frames) / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

## 10. 运行时调用流程

[代码事实] 场景树调用 `_Ready()`、`_Process()`；这些入口再调用文件内的规划、采样、校验或显示方法。

## 11. 机械或数学含义

[数学解释] 文件中的 `Vector2` 采用 Godot 2D 全局/局部坐标；角度在 API 内通常用弧度，面向 UI/日志时才转为度。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [场景事实] `[Export]` 只让值可序列化/可在 Inspector 配置，不保证 NodePath 指向的节点存在或类型正确。
- [场景事实] `GlobalPosition` 受父节点 Transform 影响；Marker 绑定错误会让数学正确但视觉位置错误。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Mask/Diagnostics/ArmMotionTrace/TransferMaskArmMotionTrace.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
