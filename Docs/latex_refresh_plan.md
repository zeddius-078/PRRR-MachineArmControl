# 机械臂论文 LaTeX/PDF 增量刷新计划

计划日期：2026-07-26  
状态：第一阶段完成后等待确认  
第二阶段启动口令：`同意执行第二阶段`

## 1. 执行目标

第二阶段只做两类增量：

1. 用当前实际运行的 `ProceduralTransferDemo` 刷新论文中的旧源码事实；
2. 在当前第 7 章之后增加 `TransferMaskDemo` 工程应用章。

不改变论文主题、封面结构、页眉页脚、参考文献格式或数学体系；不修改 Godot 运行代码、场景、Resource、Marker、路由和测试。

## 2. 变更总表

| 修改项 | 文件 | 位置 | 修改类型 | 原因 | 风险 | 验证方式 |
|---|---|---|---|---|---|---|
| 插入工程应用章 | `main.tex` | 第 7 章 include 后 | 章节结构 | 新章必须位于第 7/8 章之间 | 编号和引用变化 | 编译目录、书签和交叉引用 |
| 原结论章重命名 | `chapters/08_validation_conclusion.tex` → `09_validation_conclusion.tex` | 文件名/include | 文件移动 | 文件名与自动章节号一致 | include 路径遗漏 | 全文编译和 `rg` 检查旧路径 |
| 更新中英文摘要 | `chapters/00_abstract.tex` | 摘要、关键词 | 内容刷新 | 旧摘要仍写三次 Bézier/cubic 时间律 | 摘要与正文不一致 | 逐项对照源码事实 |
| 更新审计基线 | `chapters/01_source_audit.tex` | 哈希、模块、调用链 | 内容刷新 | 源码已大幅重构 | 引错旧方法 | 哈希与方法搜索 |
| 保留并校正构型 | `chapters/02_model_and_frames.tex` | 坐标、单位、代码映射 | 局部修改 | RRR 仍成立，但 MU/显示像素需澄清 | 混用 Godot 和数学角 | 公式和场景变换检查 |
| 更新 IK 事实 | `chapters/03_kinematics.tex` | 投影、连续 IK、规划期 IK | 局部修改 | 运行时投影与规划期拒绝并存 | 把投影写成失败或成功 | 对照 `SolveIk`、无副作用 IK |
| 重写当前路径模型 | `chapters/04_path_geometry.tex` | Transition、连续性、LUT | 重点刷新 | 当前已是五次 Bézier和弧长 LUT | 错称 C1/C2 | 一二阶导数和端点条件复核 |
| 增加规划器搜索 | `chapters/04_path_geometry.tex` | 新小节 | 新增内容 | 当前包含角度/裁切/评分搜索 | 逐行翻译代码 | 机械含义→数学约束→代码映射 |
| 更新时间规律 | `chapters/05_time_parameterization.tex` | 当前实现小节 | 重点刷新 | TCP 时间律已改为半余弦速度模型 | 与 quintic 姿态插值混淆 | 对照 `ArcLengthMotionProfile` 测试 |
| 保留方案比较 | `chapters/05_time_parameterization.tex` | cubic/quintic/S-curve | 重分类 | 部分仍是未来方案 | 把建议写成已实现 | 统一事实/假设/方案标记 |
| 更新路径采样 | `chapters/06_sampling_state_machine.tex` | 段定位、参数反查 | 重点刷新 | 已实现分段 LUT | 忽略数值近似误差 | LUT 端点和单调性说明 |
| 保留状态机 | `chapters/06_sampling_state_machine.tex` | Idle/Extend/Dwell/Retract | 局部刷新 | 状态仍成立，时间律变化 | wafer 事件时机写错 | 对照 `_Process` |
| 更新推荐架构 | `chapters/07_improved_architecture.tex` | 已实现/待实现矩阵 | 重点刷新 | 多项旧建议已在参考 Demo 实现 | 与 SingleArmAdaptation 混淆 | 三个实现对象分栏 |
| 新增工程应用章 | `chapters/08_mask_transfer_application.tex` | 全章 | 新增 | 解释移动基座和双臂工程策略 | 内容过度扩张 | 按批准提纲验收 |
| 刷新结论证据 | `chapters/09_validation_conclusion.tex` | 证据表、问题和结论 | 重点刷新 | 旧证据等级已变化 | 夸大工业化程度 | 日志、测试、待实测分级 |
| 更新符号表 | `tables/symbols.tex` | 全表 | 重建部分行 | 当前代码映射已过期 | 同符号多义 | 符号唯一性检查 |
| 新增移动基座符号 | `tables/symbols.tex` | \(s_b,\mathbf e_b,\mathbf r_{b/m}\) 等 | 新增 | 新章公式需要 | 与工位 Axis 混淆 | 术语表交叉检查 |
| 更新全局代码映射 | `tables/code_mapping.tex` | 全表 | 重建 | 多个方法已删除/改名 | 引用不存在的函数 | `rg` 验证每个符号 |
| 更新坐标图 | `figures/coordinate_frames.tex` | 图注/映射 | 局部修改 | 补充 Canvas→Viewport 说明 | 图中文字过密 | PDF 渲染 |
| 更新推荐数据流 | `figures/data_flow.tex` | 当前/改进状态 | 局部修改 | LUT 已实现 | 图和正文版本不一致 | 正文引用核对 |
| 保留状态机图 | `figures/state_machine.tex` | 图注和事件 | 局部修改 | 结构仍成立 | wafer 归属节点写错 | 与代码逐阶段比对 |
| 系统布局图 | 现有 PNG | 新章 8.1 | 引用现有资源 | 先系统后公式 | 被误解为硬件照片 | 明确图题 |
| 单臂/工程模型图 | `figures/mask_single_vs_engineering.tex` | 新章 8.2 | 新 TikZ | 展示扩展关系 | 信息过多 | A4 打印可读性 |
| 移动基座坐标图 | `figures/mask_moving_base_frame.tex` | 新章 8.3 | 新 TikZ | 支撑扩展 FK | 坐标方向错误 | 代入 Dock 坐标检查 |
| Action Zero 图 | `figures/mask_action_zero_switch.tex` | 新章 8.4 | 新 TikZ | 区分两层运动 | 与状态机混为一层 | 职责检查 |
| 路径分段图 | `figures/mask_station_local_path.tex` | 新章 8.6 | 新 TikZ | 对比 Arm1/Arm2 | 把三次/五次混淆 | 图注明确实现版本 |
| 双臂职责图 | `figures/mask_arm_responsibility.tex` | 新章 8.6 | 新 TikZ | 展示工位能力和 S03 | 工位权限画错 | 场景 `AccessibleArms` 对照 |
| 软件类图 | `figures/mask_software_flow.tex` | 新章 8.7 | 新 TikZ | 建立代码可追踪性 | Planner 文件位置写错 | 类型和调用检查 |
| 工位参数图 | `figures/mask_station_parameters.tex` | 新章 8.5 | 新 TikZ | 解释 Axis/Offset/Inline | 符号方向不一致 | EA/F01 数值复算 |
| 更新算法说明 | `algorithms/trajectory_planner.tex` | 规划流程 | 局部刷新 | 当前能力和建议边界变化 | 把单脚本写成独立类 | 标注当前/推荐 |
| 保留 IK 动态规划 | `algorithms/ik_dynamic_programming.tex` | 算法标题和说明 | 局部刷新 | 仍是改进方案 | 写成现有在线算法 | 明确“未实现” |
| 增加工程术语 | `appendices/terminology.tex` | 新词条 | 新增 | 本科生需要术语入口 | 软件术语缺机械解释 | 四栏式定义检查 |
| 更新事实索引 | `appendices/classification_index.tex` | 源码事实/方案索引 | 局部刷新 | 事实等级变化 | 旧索引残留 | 全文搜索 |
| 更新源码文献 | `references.bib` | 内部源码条目 | 修改/新增 | 哈希和工程来源变化 | 哈希抄错 | `Get-FileHash` 复核 |
| 增加行业来源 | `references.bib` | SEMI 条目 | 新增 | EFEM/FOUP 定义 | 引用非权威二手资料 | 使用 SEMI 官方页面 |
| 移除未用宏包 | `main.tex` | `makecell,multirow` | 清理 | 当前和新章均不使用 | 隐式使用遗漏 | 最终 `rg` + 编译 |
| 构建说明 | `LATEX_BUILD.md` | 新文件 | 新增 | 可复现构建 | 命令未经验证 | 本机按文档重建 |
| 依赖清单 | `latex-dependencies.md` | 新文件 | 新增 | 明确最低环境 | 版本承诺过度 | 区分推荐/最低/本机 |
| 变更报告 | `Docs/latex_change_report.md` | 新文件 | 新增 | 变更可追踪 | 漏记文件 | 与 git diff 对照 |
| 构建验证 | `Docs/latex_build_validation.md` | 新文件 | 新增 | 保存编译、警告和运行证据 | 伪造结果 | 只记录实际命令输出 |
| 最终 PDF | `output/pdf/程序化机械臂动画生成算法研究.pdf` | 覆盖生成 | 构建产物 | 正式交付 | 使用旧 PDF | 时间、哈希、页数核对 |

## 3. 第二阶段执行顺序

### 步骤 1：冻结第二阶段输入

重新记录：

- 单臂控制器和场景 SHA-256；
- TransferMask 控制器和场景 SHA-256；
- 当前论文目录文件清单；
- 当前正式 PDF SHA-256；
- `git status --short`。

若控制器哈希与第一阶段不同，先更新审计结论，再修改论文。

### 步骤 2：刷新单臂基础章节

按依赖顺序修改：

```text
摘要
→ 源码审计
→ 构型与坐标
→ FK/IK
→ 路径几何
→ 时间参数化
→ 采样与状态机
→ 推荐架构
```

处理规则：

- 仍成立的数学推导尽量保留；
- 旧源码事实就地替换；
- 旧“改进方案”已经实现的部分提升为“源码事实”；
- 尚未实现的关节速度/加速度/跃度主动约束继续标为“改进方案”；
- 不通过逐行翻译控制器增加篇幅。

### 步骤 3：插入工程应用章

1. 移动原结论章文件到 `09_validation_conclusion.tex`；
2. 新建 `08_mask_transfer_application.tex`；
3. 按已批准的 8.1—8.9 提纲写作；
4. 先物理、再示意图、再坐标和公式、再代码映射；
5. 所有真实工位值直接追踪到 `.tscn` Marker；
6. 所有验证数据附证据标签。

### 步骤 4：生成图表

- 复用现有系统布局 PNG；
- 新增 7 个 TikZ 源图；
- 验证表直接由 LaTeX 排版；
- 不引入 Python、Graphviz、pgfplots、minted 或 subcaption；
- 每张图都有 label、caption 和正文引用。

### 步骤 5：更新全局资产

- 符号表；
- 代码映射表；
- 算法说明；
- 术语附录；
- 事实/假设/改进索引；
- 参考文献；
- 构建和依赖文档。

### 步骤 6：代码与仿真回归

论文修改不应改变代码，但必须重新确认事实来源。

```powershell
dotnet test PRRR-Arm.sln --no-restore --verbosity minimal
```

Godot 4.5 Mono：

```powershell
& $Godot --headless --path . `
  res://Tests/Headless/ProceduralTransfer/procedural_transfer_headless_smoke.tscn

& $Godot --headless --fixed-fps 240 --path . `
  res://Tests/Headless/TransferMask/transfer_mask_headless_smoke.tscn

& $Godot --headless --fixed-fps 60 --path . `
  res://Tests/Headless/TransferMask/transfer_mask_headless_smoke.tscn

& $Godot --headless --path . `
  res://Tests/Headless/TransferMask/transfer_mask_legacy_headless_smoke.tscn
```

日志写入 `.godot/latex-validation/`，不把本机 Godot 绝对路径写入论文。

### 步骤 7：LaTeX 构建

优先：

```powershell
latexmk -xelatex -interaction=nonstopmode -halt-on-error -file-line-error main.tex
```

latexmk 阻塞或不能正确调用 Biber 时：

```powershell
xelatex -interaction=nonstopmode -halt-on-error -file-line-error main.tex
biber main
xelatex -interaction=nonstopmode -halt-on-error -file-line-error main.tex
xelatex -interaction=nonstopmode -halt-on-error -file-line-error main.tex
```

禁止自动更新全局 MiKTeX。构建失败时先记录日志，再修复论文工程。

### 步骤 8：自动检查

必须为零：

- 编译错误；
- undefined control sequence；
- unresolved citation；
- unresolved reference；
- duplicate label；
- missing file；
- bibliography 工具错误；
- Overfull hbox；
- 图片路径错误。

分类记录：

- Underfull hbox/vbox；
- 字体字形替代；
- longtable glue；
- 模板固有分页；
- MiKTeX 环境提示。

### 步骤 9：PDF 视觉检查

1. 使用 `pdfinfo` 检查页数、纸张和元数据；
2. 使用 Poppler 把全部页面渲染为 PNG；
3. 生成联系表；
4. 检查封面、摘要、目录、新第 8 章、图表密集页、结论、附录和参考文献；
5. 修复文字裁切、图中文字过小、表格超宽、公式越界、乱码、空白页异常；
6. 重新编译并重复检查。

### 步骤 10：交付

输出：

- 更新后的 LaTeX 工程；
- 新增工程应用章节和图形源；
- `LATEX_BUILD.md`；
- `latex-dependencies.md`；
- 最终 PDF；
- `Docs/latex_change_report.md`；
- `Docs/latex_build_validation.md`；
- 最终 PDF SHA-256；
- 变更文件清单和 git diff 摘要。

## 4. 关键数学约束

### 4.1 坐标约束

全论文只使用一套经典数学坐标。所有 Godot 场景数值必须经过：

\[
\mathbf p^M
=
\operatorname{diag}(1,-1)
(\mathbf p^G-\mathbf p_B^G),
\qquad
q^M=-q^G.
\]

### 4.2 符号约束

- \(q_1,q_2,q_3\) 始终表示三个旋转关节；
- Joint2/Joint3/Joint4 只作为项目节点名；
- 移动基座扩展使用 \(s_b\)；
- 工位进出轴距离使用 \(d_{\mathrm{axis}}\)；
- 不用 \(s_b\) 表示路径弧长；
- 路径弧长继续使用 \(s\)；
- 屏幕最终显示像素不作为运动学长度变量。

### 4.3 连续性约束

最新单臂五次 Transition：

- 端点位置连续；
- 非退化条件下切向对齐；
- 端点曲率为零；
- 与相邻零曲率直线达到 \(G^2\)；
- 不无条件宣称 \(C^1/C^2\)。

TransferMask Arm1 三次 Transition：

- 端点位置连续；
- 控制柄与相邻方向对齐时达到 \(G^1\)；
- 当前没有证明与最新单臂同等级的 \(G^2\)；
- 论文不能把两者合并成一个公式。

### 4.4 时间约束

- 最新单臂 TCP：半余弦弧长速度律；
- 最新单臂姿态：路径切向或 quintic smoothstep；
- TransferMask Arm1 局部路径：共享弧长速度律；
- TransferMask Action Zero：cubic smoothstep 同步基座和 Joint2；
- TransferMask Arm2：cubic smoothstep 分阶段极坐标运动；
- quintic time scaling 和 jerk-limited S-curve 继续作为改进方案。

## 5. 验收标准

### 内容

- 论文源码哈希与第二阶段输入一致；
- 构型、坐标、长度、TCP、工具偏移与当前场景一致；
- 最新单臂五次规划器和 TransferMask 三次规划器明确区分；
- Arm1/Arm2 职责和路由顺序正确；
- 工位参数至少以 F01、EA、EB、S03 可复算；
- 不把 Canvas 单位写成真实毫米；
- 不把动画仿真写成硬件实验；
- 不伪造或反推实验数据；
- 所有“已验证”都有测试或日志。

### 构建

- XeLaTeX/Biber 构建退出码 0；
- 所有引用、引文、标签和图片解析；
- 正式 PDF 从干净辅助目录重建；
- PDF 文件名和输出路径稳定；
- 构建文档不包含本机绝对路径。

### 排版

- 新第 8 章出现在正确目录位置；
- 原结论章自动编号为第 9 章；
- 9 项新图表均被正文引用；
- 无图表、代码或公式越界；
- 中文和数学字体清晰；
- PDF 书签和页码正确；
- 打印比例下图中文字可读。

### 回归

- .NET 测试全部通过；
- 单臂 headless 通过；
- TransferMask 默认 60/240 FPS 通过；
- TransferMask Legacy 通过；
- Godot 运行代码和场景没有任何论文任务引起的修改。

## 6. 风险与处理

| 风险 | 影响 | 处理 |
|---|---|---|
| 控制器在第二阶段前再次变化 | 论文再次过时 | 编辑前重新计算哈希 |
| 把 G2 写成 C2 | 数学结论错误 | 分别验证参数连续和几何连续 |
| 单臂/TransferMask 规划器混写 | 工程事实错误 | 独立公式和代码映射 |
| 工位 Axis 与基座 Axis 混淆 | 参数解释错误 | 分别命名 Motion Axis/Base Axis |
| Godot 正角与数学正角混用 | 公式符号错误 | 所有角度表标明坐标系 |
| 旧验证日志被当作新实测 | 证据失真 | 日志分级并在第二阶段重跑 |
| 当前 240 FPS TransferMask smoke 在 `GlobalDefaultReturn` 超时 | 第二阶段 60/240 FPS 验收尚未满足 | 保留失败日志；先区分 watchdog 预算、固定帧推进成本和状态机问题，不为论文强改 Godot |
| 新章图表导致超宽 | PDF 排版损坏 | 优先纵向结构、分图、逐页渲染 |
| ctex/内核版本警告 | 构建可移植性降低 | 记录匹配发行版，不自动升级系统 |
| latexmk 阻塞 | 无法自动构建 | 限时运行并执行四步回退 |
| 字体变化导致分页漂移 | 目录、图表分页变化 | 保留当前方案并记录 Fandol 回退 |

## 7. 回退方式

第二阶段所有变化集中在论文目录、`Docs/` 报告和 `output/pdf/`：

1. 保留第二阶段开始前的文件哈希；
2. 不修改 Godot 运行代码；
3. 新章和新图均为独立文件；
4. 原结论章只做可逆重命名；
5. 构建产物先生成到忽略目录；
6. 若新章导致不可接受的构建或排版问题，可撤销 `main.tex` include、新章、新图和结论章重命名，恢复原 72 页 PDF 工程。

## 8. 门控

本文件仅制定第二阶段的决策完整实施路径。第一阶段完成后必须停止。

只有用户发送：

```text
同意执行第二阶段
```

才允许修改论文正文、图形、参考文献、构建说明并生成新的正式 PDF。
