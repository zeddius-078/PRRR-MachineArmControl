# LaTeX 构建说明

## 构建基线

- 文档入口：`main.tex`
- 文档类：`ctexbook`
- 编译引擎：XeLaTeX
- 参考文献：`biblatex` + Biber
- 推荐 TeX 发行版：MiKTeX 25.12 或包含等价宏包的 TeX Live
- 输出：`output/pdf/RTheta径向机械臂程序化搬运算法研究.pdf`

论文只引用工程内相对路径，不依赖 Godot 工程或知识库的绝对路径。

## Windows 四步构建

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
Copy-Item _latex_build/main.pdf ../../../output/pdf/RTheta径向机械臂程序化搬运算法研究.pdf -Force
```

## 字体与构建边界

正文显式使用 SimSun 和 Times New Roman，标题使用 SimHei。若非 Windows 环境缺少这些字体，应在独立兼容分支中声明可用替代字体，并把替代结果记录为人工复核；不要提交商业字体文件。

如果本机 `latexmk` 缺少 Perl，以显式四步构建为准。构建后必须检查未定义引用、引文、重复标签、缺图、Overfull、Missing character 和宏包错误，并把 PDF 全页渲染为 PNG 检查。
