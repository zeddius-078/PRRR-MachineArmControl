# LaTeX 构建说明

## 构建基线

- 文档入口：`main.tex`
- 文档类：`ctexbook`
- 编译引擎：XeLaTeX
- 参考文献：`biblatex` + Biber
- 推荐 TeX 发行版：MiKTeX 25.12 或包含等价宏包的 TeX Live
- 本机实测：MiKTeX-XeTeX 4.16、Biber 2.21

论文只引用仓库相对路径，不依赖本机 Godot、知识库或字体文件的绝对路径。

## Windows 可复现构建

在本论文目录执行：

```powershell
New-Item -ItemType Directory -Force _latex_build | Out-Null
xelatex -interaction=nonstopmode -halt-on-error -file-line-error -output-directory=_latex_build main.tex
biber --input-directory _latex_build --output-directory _latex_build main
xelatex -interaction=nonstopmode -halt-on-error -file-line-error -output-directory=_latex_build main.tex
xelatex -interaction=nonstopmode -halt-on-error -file-line-error -output-directory=_latex_build main.tex
```

发布 PDF：

```powershell
New-Item -ItemType Directory -Force ../../../output/pdf | Out-Null
Copy-Item _latex_build/main.pdf ../../../output/pdf/TransferMask双机械臂程序化传输算法研究.pdf -Force
```

清理中间文件：

```powershell
Remove-Item -LiteralPath _latex_build -Recurse -Force
```

删除前应先确认解析后的目录确实位于本论文目录内。发布 PDF 不随中间目录删除。

## latexmk 状态

本机 `latexmk` 由 MiKTeX 提供，但当前缺少 Perl 脚本引擎，因此不能作为已验证入口。安装 Perl 后可尝试：

```powershell
latexmk -xelatex -interaction=nonstopmode -halt-on-error -file-line-error main.tex
```

在该依赖补齐前，以显式四步构建为准；不自动修改全局 MiKTeX 安装。

## 字体与常见问题

- 中文字体使用 `ctex` 的 Windows 回退方案，不提交商业字体文件。
- 若 Linux 环境缺少中文字体，安装发行版提供的 Fandol 字体，并让 `ctex` 自动选择。
- 若 Biber 报找不到 `references.bib`，确认命令从论文根目录执行，并保留 `--input-directory`/`--output-directory`。
- MiKTeX 当前存在“ctex 请求的 LaTeX release 晚于内核”的环境提示；本轮输出可构建，但建议在独立维护窗口统一更新 MiKTeX，而不是在论文构建过程中自动升级。

## 构建后检查

检查 `_latex_build/main.log`：未解析引用、未解析引文、重复标签、缺图、Overfull、Missing character 和宏包错误应为 0。随后应把全部 PDF 页面渲染为图片并逐页检查，不能只依据退出码判定排版通过。
