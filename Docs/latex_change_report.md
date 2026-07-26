# 机械臂论文 LaTeX 第二阶段变更报告

日期：2026-07-26

## 1. 更新范围

本轮以当前工作树的 Godot 4.5 Mono、C#/.NET 8 实现为代码事实源，增量刷新
`Docs/02_核心Demo算法/程序化机械臂动画生成算法论文`。未修改 Godot 控制器、场景、
Marker、Resource、路由、测试或 `project.godot`，未新增 GDScript 功能。

当前最终事实哈希：

| 对象 | SHA-256 |
|---|---|
| `ProceduralTransferController.cs` | `6B1B6D9DBCC1D28A201CAA20A9A7E48E795F542D57E7A371BBCEABC0F1F0D423` |
| `procedural_transfer_demo.tscn` | `69A2AB31FC106B61991D17A264DE0FF7C644C4A7F7AB8C00940AC5337B2045F7` |
| `TransferMaskDemoController.cs` | `78F9047E6BE68086C30828997CC1FA407A236C9A21286D4710E39EBB1513B619` |
| `transfer_mask_demo.tscn` | `A3FE41BCB28A0DC78B998D8E7896F3071B1B0BC618257E719C6814268971C76A` |

第二阶段执行期间，共享工作树中的 `transfer_mask_demo.tscn` 被另一任务更新。论文任务没有
覆盖该变化，而是重新读取当前场景，并把 Arm1 `-150°/104.7186 MU`、Arm2
`-170°/174.6055 MU` Action Zero 标定和新哈希同步进论文。

## 2. 最新单臂模型刷新

- 更新摘要和第 1 章源码基线、调用链与问题诊断。
- 把单臂 Transition 从旧版三次 Bézier 纠正为当前六控制点五次 Bézier。
- 补充径向角搜索、切线交点、裁切、C 形优先、单拐点降级、曲率/IK 硬约束和评分事实。
- 严格区分条件化 `G²` 与未经证明的参数 `C¹/C²`。
- 把旧版“仅估算段长”纠正为当前分段弧长 LUT 和距离反查。
- 把全局 cubic smoothstep 纠正为当前半余弦加速、可选匀速、半余弦减速弧长时间律。
- 明确 cubic/quintic smoothstep 只用于部分姿态或关节端点插值。
- 删除已不存在的速度/加速度诊断函数映射，将主动关节约束保留为改进方案。
- 更新采样、在线贪心连续 IK、不可达投影、反向路径和状态机边界。
- 重写符号表、全局代码映射、术语附录和事实/假设/改进索引。

## 3. 新增工程应用章节

新增 `chapters/08_mask_transfer_application.tex`，标签为
`chap:mask-transfer-application`。原结论章移动为
`chapters/09_validation_conclusion.tex`，原 `chap:conclusion` 标签不变。

新增章节包括：

1. EFEM、FOUP、工位、Arm1、Arm2、Dock、Action Zero 的工程背景；
2. 固定基座单臂与 TransferMask 工程模型对比；
3. `q_m=[s_b,q_1,q_2,q_3]^T` 移动基座正运动学；
4. Action Zero 间基座平移、Joint2 最短角和 Joint3/Joint4 固定约束；
5. Axis Distance、Offset、Inline Stroke 的数学定义和 F01/F02/EA/EB/S03 实例；
6. Arm1 移动基座三段局部路径与 Arm2 固定基座极坐标互锁；
7. 路由、状态机、软件结构和代码映射；
8. 当前实测、历史记录和待实测边界。

章节明确保留一个关键差异：最新单臂使用五次优化规划器；TransferMask Arm1 仍使用独立
三次 Bézier 规划器和 96 点 LUT。二者复用运动学内核和机械分段思想，但没有代码完全共用。

## 4. 新增图形

系统布局复用项目现有 `00_Full_Preview.png`。新增 7 个可编辑 TikZ 源文件：

- `figures/mask_single_vs_engineering.tex`
- `figures/mask_moving_base_frame.tex`
- `figures/mask_action_zero_switch.tex`
- `figures/mask_station_local_path.tex`
- `figures/mask_arm_responsibility.tex`
- `figures/mask_software_flow.tex`
- `figures/mask_station_parameters.tex`

所有图由正文引用并自动编号，不依赖 Python、Graphviz、pgfplots 或本机绝对路径。

## 5. 文献与构建

- 更新内部 C#、场景、规划器和路由资源条目的哈希。
- 新增 SEMI E101 EFEM 与 SEMI E47.1 FOUP 官方标准页面引用。
- 保留 `biblatex + biber + numeric-comp` 现有系统，没有混入第二套文献工具。
- 删除未使用的 `makecell`、`multirow`。
- 新增 `LATEX_BUILD.md` 和 `latex-dependencies.md`。
- `latexmk` 版本探测在本机阻塞，因此最终使用显式
  `XeLaTeX → Biber → XeLaTeX × 2` 构建。

用户后续提出 GB/T 7714 答疑规则；当前工程实际仍为 `numeric-comp`，不是
`biblatex-gb7714-2015`。本轮不在未经样式审计的情况下切换参考文献系统，后续可作为独立、
可回退的排版治理任务。

## 6. 文件清单

主要修改：

- `main.tex`
- `references.bib`
- `chapters/00_abstract.tex`
- `chapters/01_source_audit.tex`
- `chapters/04_path_geometry.tex`
- `chapters/05_time_parameterization.tex`
- `chapters/06_sampling_state_machine.tex`
- `chapters/07_improved_architecture.tex`
- `chapters/09_validation_conclusion.tex`
- `tables/symbols.tex`
- `tables/code_mapping.tex`
- `appendices/terminology.tex`
- `appendices/classification_index.tex`

主要新增：

- `chapters/08_mask_transfer_application.tex`
- 7 个 `figures/mask_*.tex`
- `LATEX_BUILD.md`
- `latex-dependencies.md`
- `Docs/latex_change_report.md`
- `Docs/latex_build_validation.md`
- `output/pdf/程序化机械臂动画生成算法研究.pdf`

第一阶段审计文件保留，并更新了
`Docs/paper_code_consistency_audit.md` 的当前工程场景哈希与 240 FPS 结果。

## 7. 回退

论文变更与 Godot 实现物理隔离。回退论文只需恢复该 LaTeX 工程和最终 PDF；不需要修改
任何运行代码。由于共享场景的 Action Zero 更新来自另一任务，本轮不提供也不执行场景回退。

