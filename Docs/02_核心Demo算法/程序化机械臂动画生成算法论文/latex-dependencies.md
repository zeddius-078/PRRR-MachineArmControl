# LaTeX 依赖清单

| 类型 | 依赖 | 版本/来源 | 用途 | 必需/可选 |
|---|---|---|---|---|
| TeX 发行版 | MiKTeX / TeX Live | 已验证 MiKTeX 25.12；推荐 TeX Live 2024+ | 提供引擎、宏包和字体映射 | 必需 |
| 编译引擎 | XeLaTeX | TeX 发行版 | Unicode 中文与 OpenType 字体 | 必需 |
| 自动构建 | latexmk | TeX 发行版 | 自动重复编译和调用 Biber | 推荐 |
| 参考文献 | Biber | TeX 发行版 | 处理 `biblatex` 数据 | 必需 |
| 中文与文档类 | `ctexbook` | `ctex` | 中文标题、目录、字号和默认字体 | 必需 |
| 页面布局 | `geometry`、`fancyhdr`、`setspace` | TeX 发行版 | 页边距、页眉页脚、行距 | 必需 |
| 数学 | `amsmath`、`amssymb`、`mathtools`、`bm`、`amsthm` | TeX 发行版 | 公式、黑体向量、定理环境 | 必需 |
| 单位 | `siunitx` | TeX 发行版 | MU、秒、弧度和 SI 单位 | 必需 |
| 表格 | `booktabs`、`longtable`、`tabularx`、`array` | TeX 发行版 | 跨页表格和自适应列宽 | 必需 |
| 图形 | `graphicx`、`xcolor` | TeX 发行版 | PNG、缩放和颜色 | 必需 |
| 矢量图 | `tikz` | TeX 发行版 | 论文内可追踪工程示意图 | 必需 |
| 算法 | `algorithm2e` | TeX 发行版 | 算法环境和算法目录 | 必需 |
| 代码 | `listings` | TeX 发行版 | C# 关键片段 | 必需 |
| 列表 | `enumitem` | TeX 发行版 | 自定义编号与间距 | 必需 |
| 引文辅助 | `csquotes` | TeX 发行版 | 配合 `biblatex` 的引文处理 | 必需 |
| 参考文献 | `biblatex` | TeX 发行版 | `numeric-comp` 文献样式 | 必需 |
| 超链接 | `hyperref`、`cleveref` | TeX 发行版 | PDF 书签和智能交叉引用 | 必需 |
| 外部图片生成 | Python / Graphviz / pgfplots | 未使用 | 本轮所有新示意图均为 TikZ | 不需要 |
| 第二套代码高亮 | `minted` / Pygments | 未使用 | 避免与 `listings` 重复 | 不需要 |
| 旧表格宏包 | `makecell`、`multirow` | 已移除 | 正文无调用 | 不需要 |

构建不依赖 GDScript、Godot 编辑器或 C# 编译器；Godot/.NET 只用于验证论文所引用的项目
事实。官方 EFEM/FOUP 页面通过 `references.bib` 的 URL 引用，不是离线构建依赖。

