# 机械臂论文 LaTeX 构建与验证报告

日期：2026-07-26

## 1. 构建环境

| 项目 | 结果 |
|---|---|
| 文档入口 | `Docs/02_核心Demo算法/程序化机械臂动画生成算法论文/main.tex` |
| 文档类 | `ctexbook` |
| XeLaTeX | MiKTeX-XeTeX 4.16（MiKTeX 25.12） |
| Biber | 2.21 |
| 构建方式 | 显式 `XeLaTeX → Biber → XeLaTeX × 2` |
| 中间目录 | `.godot/latex-refresh/` |
| 发布 PDF | `output/pdf/程序化机械臂动画生成算法研究.pdf` |

`latexmk` 已安装，但版本探测在本机发生阻塞；未修改全局 MiKTeX 配置。

## 2. PDF 结果

| 项目 | 结果 |
|---|---|
| 编译退出码 | 0 |
| 页数 | 89 |
| 页面尺寸 | A4，595.28 × 841.89 pt |
| 文件大小 | 705,743 bytes |
| 加密 | 否 |
| PDF 版本 | 1.7 |
| SHA-256 | `FC934E15C4FDC023B50DBAAFEC5CE25C90431191AAE461F28A4B5BBCB3B42A82` |
| 书签顶层项 | 25 |
| 无文本页 | 0 |

文本抽取确认论文标题、第 8 章标题、Action Zero、`174.6055` 和“参考文献”均存在。

## 3. LaTeX 日志检查

必须修复项均为 0：

| 检查项 | 数量 |
|---|---:|
| Overfull hbox/vbox | 0 |
| 未解析引用 | 0 |
| 未解析引文 | 0 |
| 重复标签 | 0 |
| 缺失图片/文件 | 0 |
| Missing character | 0 |
| LaTeX/宏包致命错误 | 0 |

可接受提示：

| 提示 | 数量 | 分类与原因 |
|---|---:|---|
| Underfull box | 16 | 可接受；章节末页、浮动体和短表格造成的留白，没有裁切 |
| longtable infinite glue shrinkage | 4 | 宏包分页提示；渲染页检查正常 |
| CJK 粗体/斜体 shape 查询失败 | 9 | 字体形状回退，未出现缺字 |
| 等宽粗体 shape 回退 | 1 | Latin Modern Mono `b/n` 回退，代码仍可读 |
| ctex 请求较新 LaTeX release | 5 | 环境版本不完全匹配；不影响本次输出，建议更新 MiKTeX |

MiKTeX 另提示发行版尚未执行全局更新检查。该问题属于构建环境维护，本轮没有自动更改用户的
MiKTeX 安装。

## 4. PDF 视觉验证

使用 Codex 工作区自带 Poppler，以 120 DPI 将全部 89 页渲染为 PNG：

```text
.godot/latex-render-20260726/final-page-01.png
...
.godot/latex-render-20260726/final-page-89.png
```

检查范围：

- 封面、摘要、英文摘要；
- 目录、插图、表格和算法目录；
- 第 1—7 章公式、表格、代码块和既有 TikZ；
- 第 8 章系统 PNG、7 幅新增 TikZ、工位参数表和验证表；
- 第 9 章结论；
- 术语附录、事实索引和参考文献。

视觉修复记录：

1. 拆分过长调用链和状态链，消除超宽公式；
2. 对 SHA-256 采用八位分组，消除参考文献超宽；
3. 移除工位参数图中与 Offset/Inline 重叠的说明块，并移动 Offset 标注；
4. 把验证表中的长 C# 状态名改为中文机械/状态语义，避免逐字母断行。

最终检查未发现页面裁切、图文重叠、乱码、表格越界、图号错误或字号不可读。

## 5. .NET 与 Godot C# 回归

### 5.1 .NET

```text
dotnet test PRRR-Arm.sln --no-restore --verbosity minimal
```

结果：96/96 通过，失败 0，跳过 0。

### 5.2 Godot 4.5 Mono headless

| 场景 | 参数 | 退出码 | 结果 |
|---|---|---:|---|
| ProceduralTransfer | 默认 headless | 0 | 通过；五次路径、LUT、状态机 smoke |
| TransferMask | 固定 60 FPS | 0 | 通过；10 自动循环，47 次 HomeTransfer |
| TransferMask | 固定 240 FPS | 1 | 失败；`ContinuousRestart` watchdog |
| TransferMask Legacy | 默认 headless | 0 | 通过；1 自动循环，11 次 HomeTransfer |

60 FPS 当前实测：

- Arm1 Action Zero Joint3：`-150.00°`；
- Arm2 Action Zero Joint3：`-170.00°`；
- 最大 HomeTransfer Joint3/Joint4 漂移：`0.0001°/0.0001°`；
- EB→S03 最大 Joint3/Joint4 漂移：`0.0001°/0.0001°`；
- 最大单帧关节步长：`11.54°`；
- 最大单帧基座步长：`1.64 px`。

完整日志位于 `.godot/latex-validation/`。

## 6. 未通过项与解释边界

240 FPS smoke 在第二阶段停于 `ContinuousRestart`，第一阶段曾停于
`GlobalDefaultReturn`。这说明当前 240 FPS 自动验收不稳定，但不足以单独证明几何路径或
运动学错误。候选原因包括：

- watchdog 使用真实墙钟而固定帧推进量不同；
- 连续重启/全局返回等待条件；
- headless 调度成本；
- 状态机完成事件未在预算内被观察到。

本论文任务不修改 Godot 运行代码来迎合测试。该问题保持“待诊断”，并在正文、验证表和
最终交付中明确披露。

## 7. 发布结论

LaTeX/PDF 刷新本身通过：可复现构建成功、引用闭合、排版无必须修复项、全页渲染检查完成。
Godot 工程回归为“3 个 headless 场景通过、240 FPS 参数化运行未通过”。因此发布 PDF 可以
作为当前代码事实与已知验证边界的技术文档，但不得把 240 FPS、多循环性能或真机能力写成
已经全面验收。

