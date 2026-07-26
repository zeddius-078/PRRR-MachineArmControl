# PRRR 构型、坐标系与正运动学论文修订总计划

## 1. 回溯基线

第一阶段开始时的可回溯状态：

| 项目 | 基线 |
|---|---|
| 工作区 | `F:\GodotProject\PRRR-Arm` |
| Git 分支 | `codex/baseline-2026-07-26` |
| Git Commit | `d73bfca8071a67623b55cd632772ea45075e2742` |
| 修改前 Git 状态 | clean |
| LaTeX 主入口 | `Docs/02_核心Demo算法/程序化机械臂动画生成算法论文/main.tex` |
| 文档类 | `ctexbook` |
| 构建链 | XeLaTeX → Biber → XeLaTeX × 2 |
| 发布 PDF | `output/pdf/程序化机械臂动画生成算法研究.pdf` |
| PDF SHA-256 | `FC934E15C4FDC023B50DBAAFEC5CE25C90431191AAE461F28A4B5BBCB3B42A82` |
| PDF 页数 | 89 |
| 当前构建质量 | 未解析引用 0、未解析引文 0、重复标签 0、缺图 0、Overfull 0 |
| 运行验证边界 | .NET 96/96；Procedural 默认通过；TransferMask 60 FPS 与 Legacy 通过；240 FPS watchdog 未通过 |

第一阶段只新增本计划及四份审计文档。正式 `.tex`、`.bib`、图形和 PDF 未修改。

## 2. 正文定位清单

| 定位项 | 文件 | Section / Label | 当前 PDF 页 | 原文摘要 |
|---|---|---|---:|---|
| 构型审计入口 | `chapters/01_source_audit.tex` | 构型审计段落 | 第二章之前 | 以基础 Demo 的主动变量判定 RRR |
| 第二章 | `chapters/02_model_and_frames.tex` | `chap:model-frames` | 物理页 18，正文页 6 | 机械构型、术语与坐标系 |
| 构型证明 | 同上 | `prop:rrr` | 物理页 18，正文页 6 | 原文称项目 P 无广义平移变量 |
| Godot 映射 | 同上 | 2.2.4；`eq:model-to-godot`、`eq:model-to-screen` | 物理页 19，正文页 7 | 目前只覆盖数学/Godot 反射和简单显示映射 |
| 第三章 | `chapters/03_kinematics.tex` | `chap:kinematics` | 物理页 24，正文页 12 | 正逆运动学 |
| 齐次变换 | 同上 | 3.2.1；`eq:rotation2d`、`eq:full-transform` | 物理页 24—25，正文页 12—13 | 有矩阵，无几何图 |
| 正运动学 | 同上 | 3.2.2；`eq:fk-general` | 物理页 25，正文页 13 | 固定基座最终公式 |
| 腕点 | 同上 | 3.2.3；`eq:wrist-inverse` | 物理页 25，正文页 13 | 有最终式，无图解 |
| 移动基座模型 | `chapters/08_mask_transfer_application.tex` | `eq:moving-generalized-coordinate`、`eq:moving-base-fk` | 物理页 60 起，正文页 48 起 | 已确认 Arm1 单轴、Arm2 固定 |
| 结论 | `chapters/09_validation_conclusion.tex` | 构型总结 | 后续章节 | 需要改为 P 锁定工作模式 |

## 3. 已确认的核心事实

### 3.1 基础单臂

- 场景基座固定；
- 主动节点为 Joint2、Joint3、Joint4；
- 无基座平移状态变量；
- 正运动学和 IK 使用两个主臂长度、三个转角及 Joint4 到 TCP 的工具偏移；
- 因此是 PRRR 结构族中 \(s_1\) 锁定、主动链为 RRR 的工作模式。

### 3.2 工程模型

- Arm1 基座沿 Dock A—Dock B 的水平标定轴移动；
- `TransferBaseAxis` 约束轴向、垂向误差和行程范围；
- Action Zero 切换阶段可同步改变基座位置与 Joint2，Joint3/Joint4 保持零位；
- Arm2 基座固定；
- 当前只实现一个单轴 P，不是 X/Y/Z 多轴平台。

### 3.3 Godot 显示

- 设计视口 1920×1080、Borderless；
- Stretch 未显式配置，按 Godot 4.5 默认 disabled；
- Procedural 无 Camera2D，TransferMask 有 Camera2D；
- 无显式 SubViewport；
- DPI 和窗口缩放不进入 FK/IK。

## 4. 符号迁移

第二阶段采用一次性、可检查的符号迁移：

| 当前论文 | 修订后 | 项目对象 |
|---|---|---|
| \(s_b\) | \(s_1\) | Arm1 单轴基座位移 |
| \(q_1\) | \(q_2\) | Joint2 |
| \(q_2\) | \(q_3\) | Joint3 |
| \(q_3\) | \(q_4\) | Joint4 |
| \(\Sigma_0\) | \(\Sigma_B\) | 基座 |
| \(\Sigma_1,\Sigma_2,\Sigma_3\) | \(\Sigma_2,\Sigma_3,\Sigma_4\) | Joint2/3/4 |
| \(\Sigma_P\) | \(\Sigma_{\mathrm{TCP}}\) | 承片点 |
| \(\Sigma_S\) | \(\Sigma_K\) | 工位 |

迁移必须由全文检索和公式登记表复核，禁止只修改局部导致同符号多义。

## 5. 第二阶段修改清单

| 修改项 | 文件 | Section / Label | 类型 | 原因 | 风险 | 验证 |
|---|---|---|---|---|---|---|
| 修正源码审计结论 | `chapters/01_source_audit.tex` | 构型审计段 | 局部替换 | 区分结构族与主动工作模式 | 与第二章重复 | 全文术语检索 |
| 修正构型命题 | `chapters/02_model_and_frames.tex` | `prop:rrr` | 替换/扩写 | P 锁定不等于不存在 | 旧引用语义变化 | 保留标签并检查引用 |
| 新增三模式构型图 | `figures/tikz/prrr_configuration_modes.tex` | `fig:prrr-configuration-modes` | 新增 | 可视化广义、锁定和激活 P | 子图过宽 | 局部编译和 A4 预览 |
| 统一坐标系 | `chapters/02_model_and_frames.tex` | 坐标系小节 | 扩写 | 消除 P/Screen/Station 下标冲突 | 跨章符号迁移 | 公式登记表检查 |
| 新增坐标系总图 | `figures/tikz/coordinate_system_overview.tex` | `fig:coordinate-system-overview` | 新增 | 图解机械坐标关系 | 标注密集 | 打印尺度检查 |
| 扩写 Godot 映射 | `chapters/02_model_and_frames.tex` | 2.2.4；保留现有映射标签 | 扩写 | 补齐 Canvas/Camera/Viewport/Window/DPI | 把默认能力写成项目事实 | 与 `project.godot` 再核对 |
| 新增 Godot 映射图 | `figures/tikz/godot_coordinate_pipeline.tex` | `fig:godot-coordinate-pipeline` | 新增 | 区分运动学和显示链 | 流程图字体过小 | PDF 100% 视觉检查 |
| 补齐单步齐次变换 | `chapters/03_kinematics.tex` | 3.2.1 | 扩写 | 从机械直观进入矩阵 | 公式重复 | 交叉引用检查 |
| 新增单步变换图 | `figures/tikz/se2_single_transform.tex` | `fig:se2-single-transform` | 新增 | 解释旋转和平移 | 角度方向错误 | 与坐标约定核对 |
| 新增变换链图 | `figures/tikz/prrr_transform_chain.tex` | `fig:prrr-transform-chain` | 新增 | 显示 P 到 TCP 的乘积顺序 | 矩阵顺序错误 | 符号推导复核 |
| 扩写正运动学 | `chapters/03_kinematics.tex` | `eq:fk-general` | 局部替换/推导 | 纳入可锁定 \(s_1\) 和代码对照 | q 下标全局变化 | 数值对照 `Forward()` |
| 新增向量叠加图 | `figures/tikz/fk_vector_sum.tex` | `fig:fk-vector-sum` | 新增 | 解释最终位置式 | 工具偏移起点错误 | 与场景节点核对 |
| 扩写腕点反算 | `chapters/03_kinematics.tex` | `eq:wrist-inverse` | 扩写 | 解释为何先扣除工具偏移 | TCP/EndEffector 混淆 | 与 `SolveIk()` 核对 |
| 新增腕点图 | `figures/tikz/tcp_wrist_geometry.tex` | `fig:tcp-wrist-geometry` | 新增 | 支撑 IK 直观理解 | 角度标注拥挤 | 局部预览 |
| 更新工程模型符号 | `chapters/08_mask_transfer_application.tex` | 移动基座运动学 | 局部替换 | 与 Joint2/3/4 对齐 | 公式漏改 | 全章 q 符号检索 |
| 更新结论边界 | `chapters/09_validation_conclusion.tex` | 构型总结 | 局部替换 | 不再否定 P | 夸大工程能力 | 保留 240 FPS 未通过边界 |
| 更新符号表 | `tables/symbols.tex` | 全表 | 局部更新 | 符号闭合 | 重复定义 | 自动/人工查重 |
| 更新代码映射 | `tables/code_mapping.tex` | 运动学与移动基座行 | 局部更新 | 填入实际类、函数和节点 | 路径过长导致表宽 | 编译检查 |
| 更新术语附录 | `appendices/terminology.tex` | PRRR、TCP、Canvas 等 | 局部扩写 | 本科生可读性 | 与正文重复 | 交叉引用 |
| 补官方资料 | `references.bib` | 新引用键 | 新增 | Godot 4.5 映射依据 | 元数据不完整 | 官方 URL 与访问日期核验 |
| 构建验证 | `Docs/latex_build_validation.md` | 全文 | 更新 | 记录新 PDF 证据 | 覆盖旧边界 | 保留旧结果并新增记录 |
| 图源登记 | `Docs/figure_source_register.md` | 新文件 | 新增 | 保证 TikZ 图可追踪 | 路径失配 | 文件和正文引用核对 |
| 变更记录 | `Docs/paper_revision_change_log.md` | 新文件 | 新增 | 可审计与回退 | 漏记局部改动 | 对照 Git diff |

`main.tex` 仅在新图需要现有 TikZ 库未覆盖的能力时做最小修改；优先使用已加载宏包和库，不引入 PGFPlots、Python、Graphviz 或生成式图片依赖。

## 6. 新图资产计划

第二阶段新增图均采用 TikZ：

| 图 | 源文件 | Label | 正文位置 |
|---|---|---|---|
| PRRR 三种工作模式 | `figures/tikz/prrr_configuration_modes.tex` | `fig:prrr-configuration-modes` | 第二章构型证明后 |
| 多坐标系总体图 | `figures/tikz/coordinate_system_overview.tex` | `fig:coordinate-system-overview` | 第二章坐标定义后 |
| Godot 映射管线 | `figures/tikz/godot_coordinate_pipeline.tex` | `fig:godot-coordinate-pipeline` | Godot 映射小节 |
| 单步齐次变换 | `figures/tikz/se2_single_transform.tex` | `fig:se2-single-transform` | 3.2.1 |
| PRRR 变换链 | `figures/tikz/prrr_transform_chain.tex` | `fig:prrr-transform-chain` | 3.2.1 |
| 正运动学向量叠加 | `figures/tikz/fk_vector_sum.tex` | `fig:fk-vector-sum` | 3.2.2 |
| TCP 与腕点 | `figures/tikz/tcp_wrist_geometry.tex` | `fig:tcp-wrist-geometry` | 3.2.3 |

本任务不需要 Image Generation。机械数学图使用 TikZ 可以保证轴向、公式、长度和角度标注可编辑且可验证。

## 7. 参考文献补充范围

### 7.1 已有可复用

- Siciliano 等的机器人学教材：串联机构、齐次变换和运动学基础；
- Lynch 与 Park 的现代机器人学教材：坐标系、刚体变换和运动学；
- 现有 Godot Node2D 官方文档条目。

### 7.2 本地资料候选

已对本地知识库做定向检索，候选包括：

- 朱良洪，于大泳：《晶圆搬运机器人运动学分析与仿真》，《建模与仿真》，2021，10(3)：676–683，DOI `10.12677/mos.2021.103068`。可支撑晶圆搬运机器人关节建模、齐次变换和运动学分析的一般背景。
- 唐超：《一种晶圆搬运机械手的运动学仿真研究》，《机械制造》，2014，52 卷第 597 期，文章编号 `1000-4998(2014)05-0008-04`。可支撑三转动关节晶圆搬运机械手的坐标关系与运动学背景；正式引用前仍需复核页码元数据。

`PRRRLearning.pdf` 缺少可核验作者、出版信息和文献类型，不作为外部学术文献引用。

### 7.3 Godot 官方资料候选

- Godot 4.5 `2D coordinate systems and 2D transforms`；
- Godot 4.5 `Node2D`；
- Godot 4.5 `Camera2D`；
- Godot 4.5 `Multiple resolutions`；
- Godot 4.5 `ProjectSettings`。

正式引用只用于支撑引擎坐标和显示管线事实，不用它们反向证明机械运动学。

## 8. 第二阶段回溯方案

在任何正式论文修改前：

1. 确认当前工作区除五份第一阶段文档外没有意外修改；
2. 创建指向基线 Commit 的保护分支 `baseline/paper-before-configuration-coordinate-revision`；
3. 若分支创建失败，再生成 `patches/paper-before-configuration-coordinate-revision.patch`；
4. 正式修改使用独立工作分支，优先采用 `codex/` 前缀；
5. 按“构型与符号、坐标系图、Godot 映射图、正运动学图解、参考文献、构建修复”拆分可审计提交。

回退可以通过保护分支恢复论文基线，不需要修改或回退 Godot 运行代码。

## 9. 第二阶段验证计划

### 9.1 内容验证

- PRRR 中的 P 被明确解释为结构族中的平移关节；
- 基础 Demo 写成 P 锁定，而非 P 不存在；
- Arm1 仅写成受约束的单轴 P；
- X/Y/Z 多轴仅写在未来扩展；
- Arm2 保持固定基座事实；
- 坐标、关节下标、工具偏移和腕点定义全篇一致；
- Godot 默认设置与 `project.godot` 一致；
- `ToolLocalOffset` 与公式、图、代码映射一致；
- 不改变 240 FPS watchdog 未通过的验证边界。

### 9.2 数学与代码验证

- 用 `PlanarArmKinematics.Forward()` 对照新正运动学公式；
- 用 `Solve()` / `SolveIk()` 对照腕点反算；
- 验证 \(s_1\) 锁定时退化为基础单臂；
- 验证 Arm1 基座沿轴移动时 TCP 平移关系；
- 检查所有 `q_1/q_2/q_3` 旧符号是否已按语义迁移。

### 9.3 LaTeX 与视觉验证

- XeLaTeX → Biber → XeLaTeX × 2 退出码均为 0；
- 未解析引用、引文、重复标签和缺图均为 0；
- Overfull 为 0，Underfull 和字体警告分类记录；
- 记录新 PDF 页数与 SHA-256；
- 使用 Poppler 全页渲染；
- 重点检查第二、第三和第八章；
- 检查七张新图在 A4 100% 和打印尺寸下可读。

### 9.4 运行基线复核

论文修改不改变 Godot 代码，但最终报告仍应引用或重新运行必要基线：

- `.NET` 测试；
- ProceduralTransfer 默认 headless；
- TransferMask 60 FPS；
- TransferMask Legacy；
- 240 FPS 继续保留为 watchdog 未通过项，除非另有独立运行证据。

## 10. 第一阶段停止条件

五份审计与规划文档完成后停止。未收到用户精确确认“同意执行第二阶段”前，不执行以下操作：

- 不修改正式 `.tex`；
- 不新增正式 TikZ 图片；
- 不修改 `.bib`；
- 不编译或替换发布 PDF；
- 不修改 Godot 运行代码；
- 不自动创建第二阶段提交。
