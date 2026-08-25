# LaTeX 依赖清单

| 类型 | 依赖 | 用途 | 必需/可选 |
|---|---|---|---|
| TeX 发行版 | MiKTeX 或 TeX Live | 宏包与构建环境 | 必需 |
| 编译引擎 | XeLaTeX | 中文与 OpenType 字体 | 必需 |
| 参考文献 | Biber | 处理 `biblatex` | 必需 |
| 中文 | `ctex`、`fontspec` | 章节、本地化和字体 | 必需 |
| 数学 | AMS、`mathtools`、`bm`、`amsthm` | 公式、矩阵和证明 | 必需 |
| 单位 | `siunitx` | MU 与时间单位 | 必需 |
| 表格 | `booktabs`、`longtable`、`tabularx`、`array`、`seqsplit` | 符号、映射、长标识符和哈希断行 | 必需 |
| 图形 | TikZ、`graphicx` | 可维护算法图 | 必需 |
| 算法 | `algorithm2e` | 四段伪代码 | 必需 |
| 代码 | `listings` | 命令和 C# 片段 | 必需 |
| 引用 | `biblatex`、`biblatex-gb7714-2015`、`hyperref`、`cleveref`、`csquotes`、`xurl` | GB/T 7714—2015 顺序编码参考文献、引文、自动编号及长代码标识符换行 | 必需 |
| 版式 | `geometry`、`fancyhdr`、`setspace`、`enumitem`、`needspace` | 页面、页眉、列表、标题与后续正文的同页约束 | 必需 |
| 自动构建 | `latexmk` + Perl | 单命令多轮构建 | 可选 |

本工程不使用 Python 绘图、Graphviz、PGFPlots、minted 或外部字体文件。
