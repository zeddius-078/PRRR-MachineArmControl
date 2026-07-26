# LaTeX/PDF 工程审计

审计日期：2026-07-26  
审计阶段：第一阶段，只读审计  
工程对象：`Docs/02_核心Demo算法/程序化机械臂动画生成算法论文`

## 1. 审计结论

现有论文是一个已经可以生成正式 PDF 的 XeLaTeX 中文工程，入口、章节、参考文献、矢量图和附录均已拆分。当前工程的主要问题不是“无法编译”，而是：

1. 缺少可复现构建说明和稳定的构建入口；
2. 本机 MiKTeX 包版本存在不完全同步警告；
3. 中文字体依赖主要由 `ctexbook` 的 Windows 字体集自动决定，尚未明确记录跨平台回退策略；
4. 论文正文引用的是旧版 `ProceduralTransferController.cs`，需要在第二阶段刷新；
5. 当前 PDF 的少量 longtable、字体形状和 Underfull 警告需要分类治理，但没有发现阻断交付的排版错误。

第一阶段不修改 `.tex`、`.bib`、图片或 PDF。

## 2. 工程清单

| 项目 | 当前情况 | 文件位置 | 是否需修改 |
|---|---|---|---|
| 工程根目录 | 独立论文目录 | `Docs/02_核心Demo算法/程序化机械臂动画生成算法论文` | 否 |
| 主入口 | `main.tex` | `Docs/02_核心Demo算法/程序化机械臂动画生成算法论文/main.tex` | 是，第二阶段插入新章节 |
| 文档类 | `ctexbook`，A4，`openany`，小四号 | `main.tex` | 原则上保留 |
| 编译引擎 | XeLaTeX | 现有构建日志 `.godot/paper-latex-build/main.log` | 保留 |
| 中文支持 | `ctexbook` 自动加载 `xeCJK/fontspec`；本机选择 Windows 字体集 | `main.tex`、构建日志 | 补充字体回退说明 |
| 参考文献 | `biblatex` + `biber`，`numeric-comp` | `main.tex`、`references.bib` | 更新源码条目和工程应用来源 |
| 图形系统 | TikZ；当前正文没有 `includegraphics` | `figures/*.tex` | 保留 TikZ，新增一张现有 PNG 布局图 |
| 代码高亮 | `listings`，C# | `main.tex` | 保留 |
| 算法排版 | `algorithm2e` | `main.tex`、`algorithms/*.tex` | 保留 |
| 数学宏包 | `amsmath`、`amssymb`、`mathtools`、`bm`、`amsthm` | `main.tex` | 保留 |
| 表格系统 | `booktabs`、`longtable`、`tabularx`、`array`；`makecell/multirow` 当前未使用 | `main.tex`、`tables/*.tex` | 第二阶段移除未使用项 |
| 字体依赖 | 本机实际使用 SimSun、SimHei、KaiTi、FangSong；没有提交字体文件 | 构建日志 | 记录 Fandol 回退策略，不提交字体 |
| 外部脚本 | 无论文构建脚本，无 Python/Graphviz 图形脚本 | 工程根目录 | 补充构建文档；不引入 Python |
| PDF 输出 | 稳定文件名 | `output/pdf/程序化机械臂动画生成算法研究.pdf` | 第二阶段覆盖生成 |
| 当前构建命令 | 历史记录为 XeLaTeX 多次运行并执行 Biber；没有脚本固化 | `.godot/paper-latex-build/pass*.console.txt` | 补充 `LATEX_BUILD.md` |

## 3. 当前章节与资源结构

```text
程序化机械臂动画生成算法论文/
├─ main.tex
├─ references.bib
├─ chapters/
│  ├─ 00_abstract.tex
│  ├─ 01_source_audit.tex
│  ├─ 02_model_and_frames.tex
│  ├─ 03_kinematics.tex
│  ├─ 04_path_geometry.tex
│  ├─ 05_time_parameterization.tex
│  ├─ 06_sampling_state_machine.tex
│  ├─ 07_improved_architecture.tex
│  └─ 08_validation_conclusion.tex
├─ figures/
│  ├─ coordinate_frames.tex
│  ├─ data_flow.tex
│  └─ state_machine.tex
├─ tables/
│  ├─ symbols.tex
│  └─ code_mapping.tex
├─ algorithms/
│  ├─ ik_dynamic_programming.tex
│  └─ trajectory_planner.tex
└─ appendices/
   ├─ terminology.tex
   └─ classification_index.tex
```

当前 `main.tex` 的正文顺序是第 1 至第 8 章，随后进入附录。新增工程应用章应在 `07_improved_architecture.tex` 后插入，原结论章调整为第 9 章。章节号应完全由 LaTeX 生成，正文不得手工写死“第 8 章”。

## 4. LaTeX 依赖审计

### 4.1 实际使用或第二阶段明确需要

| 依赖 | 是否实际需要 | 用途 | 安装来源 | 可否删除 | 注意事项 |
|---|---|---|---|---|---|
| XeLaTeX | 必需 | 中文、Unicode、OpenType 字体 | TeX Live / MiKTeX | 否 | 当前唯一正式引擎 |
| `ctexbook` | 必需 | 中文文档类、章节和中文字体配置 | CTAN / TeX 发行版 | 否 | 当前本机自动选择 Windows 字体集 |
| `fontspec/xeCJK` | 间接必需 | XeLaTeX 字体与中文排版 | 由 ctex 加载 | 否 | 第二阶段文档化，不单独提交字体 |
| `amsmath` | 必需 | 对齐公式、矩阵和编号公式 | CTAN | 否 | 大量使用 |
| `amssymb` | 必需 | 数学符号 | CTAN | 否 | 已使用 |
| `mathtools` | 保留 | 数学排版补充 | CTAN | 暂不删除 | 与论文数学部分同域，保留现有配置 |
| `bm` | 必需 | 粗体向量和矩阵 | CTAN | 否 | 大量使用 `\bm` |
| `amsthm` | 必需 | 定义、命题、说明和证明 | CTAN | 否 | 已使用 |
| `siunitx` | 必需 | MU、秒、速度和加速度单位 | CTAN | 否 | 已定义 `\modelunit` |
| `booktabs` | 必需 | 论文表格横线 | CTAN | 否 | 已使用 |
| `longtable` | 必需 | 跨页符号表、代码映射表 | CTAN | 否 | 当前有 glue 警告，需要治理 |
| `tabularx` | 必需 | 页宽自适应表格 | CTAN | 否 | 已使用 |
| `array` | 必需 | 自定义列格式 | CTAN | 否 | 与 longtable/tabularx 配合 |
| `graphicx` | 第二阶段必需 | 引入现有 1600×1000 系统布局 PNG | LaTeX 基础包 | 否 | 当前未使用，新增章节后使用 |
| `xcolor` | 必需 | 事实/假设/方案颜色和 TikZ 颜色 | CTAN | 否 | 已使用 |
| `tikz` | 必需 | 坐标图、状态机、工程应用图 | PGF/CTAN | 否 | 第二阶段继续复用 |
| `algorithm2e` | 必需 | 算法环境和算法目录 | CTAN | 否 | 已有两段算法 |
| `listings` | 必需 | C# 代码片段 | CTAN | 否 | 不引入 minted |
| `enumitem` | 必需 | 列表编号和间距 | CTAN | 否 | 已使用 |
| `fancyhdr` | 必需 | 页眉页脚 | CTAN | 否 | 保持论文版式 |
| `setspace` | 必需 | 1.5 倍行距 | CTAN | 否 | 已使用 |
| `csquotes` | 保留 | `biblatex` 推荐的引号支持 | CTAN | 暂不删除 | 避免参考文献语言环境问题 |
| `biblatex` | 必需 | 参考文献数据与引用 | CTAN | 否 | 不与 natbib 混用 |
| Biber | 必需 | 处理 biblatex 数据 | TeX Live / MiKTeX | 否 | 由 latexmk 自动调用或手工调用 |
| `hyperref` | 必需 | PDF 书签和可点击引用 | CTAN | 否 | 必须在大多数宏包之后加载 |
| `cleveref` | 必需 | 统一图、表、式、算法交叉引用 | CTAN | 否 | 在 hyperref 后加载 |

### 4.2 当前未使用且不计划引入

| 依赖 | 当前情况 | 处理结论 |
|---|---|---|
| `makecell` | 全工程未发现 `\makecell` | 第二阶段从 `main.tex` 移除 |
| `multirow` | 全工程未发现 `\multirow` | 第二阶段从 `main.tex` 移除 |
| LuaLaTeX | 可执行文件存在，但不是当前工程引擎 | 不切换 |
| pdfLaTeX | 不适合当前 Unicode 中文方案 | 不使用 |
| `pgfplots` | 当前未使用；验证结果可用表格表达 | 不引入 |
| `minted` | 当前采用 listings | 不引入，避免 Python/Pygments 和 shell escape |
| `algorithmicx` | 已采用 algorithm2e | 不混用 |
| `natbib/BibTeX` | 已采用 biblatex/Biber | 不混用 |
| `subcaption` | 当前无需子图 | 不引入 |
| Graphviz | 所有新增结构图可由 TikZ 完成 | 不引入 |
| Python/Matplotlib/NumPy | 不需要生成本章图形 | 不创建 `requirements-figures.txt` |

## 5. 工具链与构建现状

### 5.1 本机事实

- XeTeX：`0.999997`，MiKTeX 产品版本 `25.12`；
- Biber、latexmk、pdfLaTeX、LuaLaTeX、BibTeX 可执行文件均存在；
- `latexmk -v` 在本轮有限时间探测中没有及时返回，不能把“已安装”等同于“当前稳定可用”；
- 历史构建日志显示 XeLaTeX 已成功生成 72 页 PDF，Biber 已生成 `.bbl`；
- 不允许为了论文构建自动更新或重装用户的全局 MiKTeX。

### 5.2 第二阶段推荐构建

在论文根目录执行：

```powershell
latexmk -xelatex -interaction=nonstopmode -halt-on-error -file-line-error main.tex
```

若 latexmk 在限定时间内阻塞，使用确定性回退：

```powershell
xelatex -interaction=nonstopmode -halt-on-error -file-line-error main.tex
biber main
xelatex -interaction=nonstopmode -halt-on-error -file-line-error main.tex
xelatex -interaction=nonstopmode -halt-on-error -file-line-error main.tex
```

正式构建产物应先进入忽略目录，例如 `.godot/paper-latex-build/`，验证后再复制到 `output/pdf/`。`.tex` 和构建说明中不得出现 `F:\...`、`C:\...` 等本机绝对路径。

## 6. 当前 PDF 与日志审计

当前 PDF：

```text
output/pdf/程序化机械臂动画生成算法研究.pdf
```

审计结果：

- 72 页，A4；
- 目录、插图目录、表格目录和算法目录存在；
- 封面、摘要、正文、附录和参考文献页可正常渲染；
- 未发现 `Undefined control sequence`；
- 未发现未解析 citation/reference；
- 未发现重复 label；
- 未发现图片缺失；
- 未发现 Overfull hbox；
- 现有联系表检查没有发现文字裁切、表格越界、黑块或中文乱码。

警告分类：

| 分类 | 当前警告 | 第二阶段处理 |
|---|---|---|
| 必须修复 | ctex 请求的 LaTeX release 晚于当前内核 | 不修改全局安装；在依赖文档中要求一致的发行版，并确认最终构建仍为退出码 0 |
| 必须修复 | 正文与最新源码事实不一致 | 刷新论文内容、哈希和代码映射 |
| 应尽量修复 | `symbols.tex`、`code_mapping.tex`、附录 longtable 的 infinite glue shrinkage | 调整列宽、断行和段落结构 |
| 可接受但需记录 | SimSun/SimHei/KaiTi 的不存在字形组合回退 | 文档化 Windows 字体和 Fandol 回退 |
| 可接受但需检查 | 若干 Underfull hbox/vbox | 逐页判断；不为消除低风险警告破坏版式 |
| 环境提示 | MiKTeX “未检查更新”、管理员权限安全提示 | 记录为本机环境提示，不写成论文错误 |

## 7. 字体策略

当前 `ctexbook` 在 Windows 上自动使用 SimSun、SimHei、KaiTi、FangSong。第二阶段遵循：

1. 不提交商业字体或系统字体文件；
2. 保持当前 Windows 构建外观为优先；
3. 在 `LATEX_BUILD.md` 中提供 TeX 发行版自带 Fandol 字体集的回退说明；
4. 最终至少验证一种本机 Windows 构建；
5. Linux 步骤标注为可选构建方法，不伪称已在当前环境验证。

## 8. 第一阶段边界

本审计只记录事实和第二阶段建议。第一阶段不执行以下操作：

- 不修改 `main.tex`；
- 不修改章节文件；
- 不修改 `references.bib`；
- 不新增或修改图片；
- 不编译新的正式 PDF；
- 不修改 Godot C#、场景、Marker、Resource 或测试。
