# 编译与测试结果

> 历史验证说明（2026-08-22）：本文的 142/142 和 headless 结果只适用于 2026-07-30 基线。当前实测为 153/156 通过，3 项为主场景/GDScript 契约漂移；TransferMask 240 FPS `ContinuousRestart` watchdog 仍失败。不要用本文替代当前审计基线。

> 验证日期：2026-07-30  
> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；验证对象为审计结束时的最终工作区  
> Godot：`4.5.stable.mono.official.876b29033`  
> .NET SDK：`10.0.300`

## 1. 结论

[代码事实] 项目编译、142 项单元测试、三个 Mask headless 场景、Procedural headless 场景和运行时验证脚本均以退出码 `0` 完成。

[代码事实] `ProceduralInlinePlannerValidation` 场景同样以退出码 `0` 完成，但输出 3 条规划器告警。告警属于当前优化器允许的“单次平滑拐点”或回退路径，不应被误写为“全参数无告警”。

[工程推断] 当前证据足以说明本次文档审计没有破坏编译和既有关键运行入口；它不能替代视觉验收、全参数运动连续性扫描或真实设备验证。

## 2. 命令与结果

| 检查 | 命令摘要 | 结果 | 证据含义 |
|---|---|---|---|
| 项目编译 | `dotnet build .\PRRR-Arm.csproj --no-restore` | PASS，`0 warning / 0 error` | 主项目可编译 |
| 单元测试 | `dotnet test .\Tests\PRRR-Arm.Tests\PRRR-Arm.Tests.csproj --no-restore` | PASS，`142/142` | 现有纯逻辑和约束测试全部通过 |
| Mask 初始化 | `--scene res://Tests/Headless/TransferMask/transfer_mask_headless_smoke.tscn` | PASS，exit `0` | 主场景可加载并完成初始化断言 |
| Mask 完整循环 | `--scene res://Tests/Headless/TransferMask/transfer_mask_one_cycle_headless_smoke.tscn` | PASS，exit `0` | 当前路线可完成一次闭环 |
| Mask Legacy | `--scene res://Tests/Headless/TransferMask/transfer_mask_legacy_headless_smoke.tscn` | PASS，exit `0` | Legacy 兼容入口仍可运行 |
| Procedural 往返 | `--scene res://Tests/Headless/ProceduralTransfer/procedural_transfer_headless_smoke.tscn` | PASS，exit `0` | 单叉场景可完成代表性往返 |
| 运行时脚本 | `--script res://Scripts/Demos/Transfer/Procedural/Diagnostics/procedural_inline_planner_runtime_validation.gd` | PASS，exit `0` | GDScript 驱动的规划器运行时检查通过 |
| 规划器扫描场景 | `--scene res://Tests/ProceduralInlinePlanner/procedural_inline_planner_validation.tscn` | PASS，exit `0`，3 warnings | Legacy / Optimized 扫描完成，并保留告警证据 |

## 3. 编译警告说明

[代码事实] 最终工作区重新执行 `dotnet build` 和 `dotnet test` 均未输出编译警告。主项目为 `0 warning / 0 error`，测试为 `142/142`。

## 4. 规划器告警说明

[代码事实] `ProceduralInlinePlannerValidation` 输出：

- `offset=-160`：C-shaped 搜索失败后接受一次平滑拐点。
- `axis=500, offset=9, inline=145`：优化器没有可行候选，回退到兼容路径。
- `offset=220`：C-shaped 搜索失败后接受一次平滑拐点。

[数学解释] 在径向切线、工位直排方向和安全长度共同约束下，某些几何不能同时满足“无曲率反号”和“短过渡”。当前优化器允许一次连续的曲率反号，并在候选不可行时回退，因此告警不等于关节姿态跳变。

[待确认] 若后续要求规划器扫描全程零告警，需要单独定义哪些 offset/axis/inline 组合必须由优化器直接求解，以及回退是否被产品要求禁止。

## 5. 文档覆盖验证

[代码事实] 自动核对结果：

- Roslyn 分析覆盖 `22` 个 C# 核心文件。
- GDScript 导读覆盖 `3/3` 个函数。
- `23/23` 个核心文件均有独立文档。
- `28` 个逐文件文档包含 `23` 个核心文件和 `5` 个直接外部依赖。
- C# 类型、方法行号与文档标题核对为 `0` 个缺失。
- 文件级逻辑块最大跨度不超过 `12` 个物理行。
- 未发现文档行号超出对应源文件总行数。
- 正式输出共 `43` 份 Markdown，其中 `28` 份逐文件导读；相对链接检查为 `0` 个断链。
- 对 `23` 个核心源文件和 `5` 个直接依赖建立前后 SHA-256 快照，最终差异为 `0`。
- 临时语法/文档生成器未保留在正式输出目录。

## 6. Figma 验证

[场景事实] 已在 `AnimationDesign` 页面新增 [`Transfer Code Guide / Mask + Procedural`](https://www.figma.com/design/3KRD95EGoM5i88JiPGfXP4/AnimationDesigner?node-id=340-63) Section。

[代码事实] Section 包含 `9` 个 `1500 × 900` 画板，已执行整区截图检查；未发现画板重叠、文字越界或内容被裁切。详细映射见 `12_Figma_Visualization_Index.md`。

## 7. 环境边界

- [代码事实] `dotnet --version` 正常返回 `10.0.300`。
- [代码事实] 当前机器的 `dotnet --info` 能输出 SDK/Host 信息，但在 workload 信息阶段因 `Microsoft.DotNet.Cli.Installer.Windows.InstallerBase` 异常返回非零。
- [工程推断] 该 `dotnet --info` 环境问题没有阻止本项目 build/test，不应与项目编译结果混为一谈。
- [代码事实] Headless 测试不能确认像素级遮挡、穿模、动画观感或真实设备伺服安全。
