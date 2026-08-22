# 审计范围与基线

> 快照说明（2026-08-22）：以下范围和哈希描述 2026-07-30 审计基线。当前代码范围已扩大，需在 Qt/VTK 迁移 M0 冻结参考提交后整体重新生成。

## 1. 只读边界

[代码事实] 本任务是文档审计，只允许在 `Docs/CodeGuide/Transfer/Mask/` 新增或更新导读文件。

明确排除：

- 源码 `*.cs`、`*.gd`、`*.shader`
- 场景与资源 `*.tscn`、`*.tres`、`*.res`
- `project.godot`、构建脚本和测试
- `bin/`、`obj/`、`.godot/`、`.vs/`、`TestResults/`

[代码事实] 审计开始时，工作区原有的 `PRRR_Arm/ActionZeroTopologyLab/action_zero_topology_lab.tscn` 修改不属于本任务，未覆盖、未清理。

[代码事实] 审计进行期间，工作区又出现了其他任务写入的 Arm2 FoldThrough、共享关节空间径向规划器及测试改动。本任务没有回退或改写这些文件，而是以最终工作区内容重新执行语法扫描、文档生成和验证。

## 2. Git 与工具基线

| 项目 | 值 | 证据说明 |
|---|---|---|
| Git branch | `codex/action-zero-profile-topology` | `git branch --show-current` |
| Git commit | `c018426147a37a41c68347e378edeff76e2b37d2` | `git rev-parse HEAD` |
| Git status | HEAD 之外存在未提交源码、场景、文档和测试改动 | 审计文档以最终工作区重新扫描；本任务只写 `Docs/CodeGuide/Transfer/Mask/` |
| 审计日期 | 2026-07-30 | 本地时区 Asia/Shanghai |
| Godot | `4.5.stable.mono.official.876b29033` | Godot CLI `--version` |
| .NET SDK | `10.0.300` | `dotnet --version` |

[待确认] `dotnet --info` 能输出 SDK/Host 信息，但在查询 workload 时触发 `Microsoft.DotNet.Cli.Installer.Windows.InstallerBase` 异常并返回 1；这属于本机 CLI 环境信息查询问题，不能据此推断项目编译失败。

## 3. 核心范围

递归读取：

```text
Scripts/Demos/Transfer/Mask
Scripts/Demos/Transfer/Procedural
```

[代码事实] 最终核心范围共 23 个源文件：

- C#：22 个
- GDScript：1 个
- Shader：0 个

完整文件、行数和类型见 [01_File_Type_Index.md](01_File_Type_Index.md)。

## 4. 直接外部依赖

为解释核心调用链，继续读取到以下 5 个直接依赖：

| 文件 | 审计深度 |
|---|---|
| `Scripts/Core/Kinematics/PlanarArmKinematics.cs` | 与 Mask/Procedural 相关的几何、FK、IK、角度连续化接口 |
| `Scripts/Core/Motion/ArcLengthMotionProfile.cs` | 创建、采样与持续时间计算 |
| `Scripts/Demos/Transfer/ActionZero/TransferActionZeroProfile.cs` | Action Zero 配置、求解、指纹与兼容性覆盖 |
| `Scripts/Demos/Transfer/ActionZero/TransferWristTopologyGuard.cs` | 腕点拓扑评估和侧别约束 |
| `Scripts/Demos/Transfer/Shared/TransferJointSpaceRadialPath.cs` | 关节空间径向路径、奇异区穿越、拓扑段和弧长采样 |

[工程推断] 这一级已经足以解释“场景 Marker -> 路径 -> IK -> 关节写入”的调用链，没有继续递归审计整个仓库。

## 5. 相关场景、Resource 与测试入口

已读取并用于绑定说明：

- `PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn`
- `PRRR_Arm/TransferMaskDemo/Routes/full_transfer_cycle.tres`
- `PRRR_Arm/TransferMaskDemo/Routes/ea_eb_shuttle.tres`
- `PRRR_Arm/TransferMaskDemo/UI/station_progress_item.tscn`
- `PRRR_Arm/TransferMaskDemo/UI/transfer_mask_theme.tres`
- `PRRR_Arm/TransferMaskDemo/export-manifest.json`
- `PRRR_Arm/ActionZero/transfer_action_zero_profile.tres`
- `PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn`
- `Tests/Headless/TransferMask/*.tscn`
- `Tests/Headless/ProceduralTransfer/procedural_transfer_headless_smoke.tscn`
- `Tests/Diagnostics/ArmMotionTrace/transfer_mask_arm_motion_trace.tscn`
- `Tests/ProceduralInlinePlanner/*.tscn`
- `Tests/Visual/ActionZero/transfer_mask_visual_capture.tscn`

场景节点、NodePath、Marker 和 Resource 数值见 [09_Scene_Resource_Bindings.md](09_Scene_Resource_Bindings.md)。

## 6. 静态提取方法

[代码事实] 使用 Roslyn 语法树对全部核心 C# 和直接外部依赖进行只读提取，记录：

- using、显式命名空间和语法诊断
- 类型、嵌套类型、枚举成员、基类和修饰符
- 字段、属性、事件、常量及其行号
- 全部构造函数、public/private/static/instance 方法
- 参数、返回值、调用表达式、创建对象、赋值目标和静态反向调用者

[工程推断] 静态语法扫描不能证明反射、Godot Signal 或序列化整数的全部运行时调用，因此此类结果标为 `[待确认]`，并由场景和运行测试补证。

## 7. 行号与覆盖定义

- [代码事实] 每个核心源文件有独立导读。
- [代码事实] 每个 C# 方法都有方法级表格和最多 12 个物理行的逻辑块说明。
- [代码事实] 文件级声明覆盖 using、attribute、类型、字段、属性和枚举。
- [代码事实] `Full` 只表示文档栏目覆盖完整，不表示运行测试覆盖该文件每个分支。

覆盖结果见 [10_Coverage_Matrix.md](10_Coverage_Matrix.md)。
