# LaTeX 论文构建说明

## 1. 构建目标

本目录的入口文件为 `main.tex`，最终发布文件为：

```text
output/pdf/程序化机械臂动画生成算法研究.pdf
```

论文采用 `ctexbook + XeLaTeX + biblatex/biber`。请从本目录执行命令，所有图片和章节均使用
相对路径。

## 2. 推荐环境

- Windows：MiKTeX 25.12（本次验证环境）或同等更新版本；
- Linux：TeX Live 2024 或更新版本；
- 编译引擎：XeLaTeX；
- 文献工具：Biber；
- 自动构建：latexmk（推荐，但不是必需）。

MiKTeX 首次构建时可按发行版提示安装缺失宏包。不要把本机字体文件或绝对路径写入论文。

## 3. 推荐构建

```powershell
latexmk -xelatex -interaction=nonstopmode -halt-on-error -file-line-error main.tex
```

如果本机 `latexmk -v` 或构建命令长时间没有返回，可直接使用显式四步构建：

```powershell
xelatex -interaction=nonstopmode -halt-on-error -file-line-error main.tex
biber main
xelatex -interaction=nonstopmode -halt-on-error -file-line-error main.tex
xelatex -interaction=nonstopmode -halt-on-error -file-line-error main.tex
```

完成后将 `main.pdf` 复制为
`output/pdf/程序化机械臂动画生成算法研究.pdf`。自动化验证可把中间文件放在仓库的
`.godot/` 忽略目录，但发布 PDF 必须回写到上述输出目录。

## 4. 清理

latexmk 可用时：

```powershell
latexmk -C main.tex
```

显式清理只删除 LaTeX 生成文件，不删除 `.tex`、`.bib`、TikZ 源文件和最终发布 PDF：

```powershell
Remove-Item main.aux,main.bbl,main.bcf,main.blg,main.fdb_latexmk,
  main.fls,main.loa,main.lof,main.log,main.lot,main.out,main.run.xml,
  main.toc,main.xdv -ErrorAction SilentlyContinue
```

## 5. 字体策略

`ctexbook` 负责中文字体配置，项目不提交商业字体。发行版应优先使用其可获得的默认中文
字体；缺字时允许使用 Fandol 系列作为回退。若本机出现缺字警告，应先更新 TeX 发行版和
字体映射，不要在 `main.tex` 中写入仅本机存在的字体路径。

## 6. Linux 构建

在包含 XeLaTeX、Biber 和所需宏包的 TeX Live 环境中：

```bash
latexmk -xelatex -interaction=nonstopmode -halt-on-error -file-line-error main.tex
```

如果无 latexmk，执行 `xelatex → biber → xelatex → xelatex`。路径区分大小写，必须保留
仓库中 `Docs`、`PRRR_Arm` 等实际名称。

## 7. 常见问题

- `File ... not found`：确认从本目录运行，且没有移动 `PRRR_Arm/TransferMaskDemo` 的布局图。
- `Citation ... undefined`：确认已经运行 Biber，并再运行两次 XeLaTeX。
- `Rerun to get cross-references right`：再运行一次 XeLaTeX。
- 中文缺字或字体替换：更新 MiKTeX/TeX Live；检查日志中的缺失字形，不提交字体文件。
- `latexmk` 阻塞：停止该进程，使用显式四步构建；不要自动修改全局 MiKTeX 配置。
- TikZ 图超宽：优先在正文用 `\resizebox{\textwidth}{!}{...}`，不要缩小整篇正文字号。

