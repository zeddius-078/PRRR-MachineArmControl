# TransferRouteStep.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Mask/TransferRouteStep.cs`。

## 1. 一句话作用

[代码事实] 保存路线中的单个到达工位、到达机械臂和转向标记。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Mask/TransferRouteStep.cs`。
- [代码事实] 物理行数：9；语法树行数：10。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：场景数据与共享契约层。

## 3. 该文件解决什么问题

[代码事实] 保存路线中的单个到达工位、到达机械臂和转向标记。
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
| `TransferRouteStep` | class | `public, partial` | `Resource` | 3-9 | [代码事实] 搬运拓扑、工位或路径连接的数据模型。 |

### `TransferRouteStep`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferRouteStep` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferRouteStep.cs` |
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

- [代码事实] `TransferRouteStep` 继承或实现 `Resource`。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`TransferArmId`、`TransferStationId`、`TransferStepMarker`。
- [工程推断] 此文件通过参数、返回值或字段与主控制器协作；组合关系与继承关系需要分开理解。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `Station` | `TransferStationId` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Station`；改变它会影响场景绑定、规划阈值或显示参数。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `ArrivalArm` | `TransferArmId` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `ArrivalArm`；改变它会影响场景绑定、规划阈值或显示参数。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `PhaseMarker` | `TransferStepMarker` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `PhaseMarker`；改变它会影响场景绑定、规划阈值或显示参数。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| - | - | - | - | [代码事实] 本文件没有方法。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-3 | `using Godot; / [GlobalClass]` | [代码事实] 引入本块所需命名空间。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 4-5 | `public partial class TransferRouteStep : Resource` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 6-6 | `[Export] public TransferStationId Station { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 7-7 | `[Export] public TransferArmId ArrivalArm { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 8-9 | `[Export] public TransferStepMarker PhaseMarker { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

## 10. 运行时调用流程

[代码事实] 该文件没有公开运行入口，方法由包含类型或同目录协作者内部调用。

## 11. 机械或数学含义

[工程推断] 本文件主要承担数据或显示职责，不定义新的机械模型。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [场景事实] `[Export]` 只让值可序列化/可在 Inspector 配置，不保证 NodePath 指向的节点存在或类型正确。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Mask/TransferRouteStep.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
