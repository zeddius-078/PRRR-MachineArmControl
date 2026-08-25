# LaTeX 依赖清单

| 类型 | 依赖 | 本机版本/来源 | 用途 | 必需/可选 |
|---|---|---|---|---|
| TeX 发行版 | MiKTeX | 25.12 | 宏包与 XeLaTeX 运行环境 | 必需 |
| 编译引擎 | XeLaTeX | MiKTeX-XeTeX 4.16 | 中文、OpenType 字体和 PDF 输出 | 必需 |
| 参考文献 | Biber | 2.21 | 处理 `biblatex` 数据 | 必需 |
| 中文 | `ctex` | TeX 发行版 | 中文章节、字体和本地化 | 必需 |
| 数学 | `amsmath`、`amssymb`、`mathtools`、`bm`、`amsthm` | TeX 发行版 | 公式、矩阵、粗体向量和命题 | 必需 |
| 单位 | `siunitx` | TeX 发行版 | MU、秒等单位排版 | 必需 |
| 表格 | `booktabs`、`longtable`、`tabularx`、`array` | TeX 发行版 | 参数表、映射表和跨页符号表 | 必需 |
| 矢量图 | TikZ | TeX 发行版 | 17 张可维护算法与结构图 | 必需 |
| 位图 | `graphicx` | TeX 发行版 | 引用已有设备总览 PNG | 必需 |
| 算法 | `algorithm2e` | TeX 发行版 | 三段核心伪代码 | 必需 |
| 代码 | `listings` | TeX 发行版 | C# 代码样式 | 必需 |
| 引用 | `biblatex`、`biblatex-gb7714-2015`、`hyperref`、`cleveref`、`csquotes`、`xurl` | TeX 发行版 | GB/T 7714—2015 顺序编码资料管理、链接、自动编号及长代码标识符换行 | 必需 |
| 版式 | `geometry`、`fancyhdr`、`setspace`、`enumitem` | TeX 发行版 | 页面、页眉、行距和列表 | 必需 |
| 自动构建 | `latexmk` + Perl | 本机缺 Perl | 一条命令驱动多轮构建 | 可选，当前未验证 |

本工程不使用 Python、Graphviz、PGFPlots、minted 或外部字体文件，因此不提供 `requirements-figures.txt`。
