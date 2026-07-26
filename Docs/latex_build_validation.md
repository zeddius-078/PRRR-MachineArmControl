# 机械臂论文 LaTeX 构建与验证报告

日期：2026-07-26
修订主题：PRRR 构型、坐标系、Godot 映射与正运动学图解

## 1. 构建环境

| 项目 | 结果 |
|---|---|
| 文档入口 | `Docs/02_核心Demo算法/程序化机械臂动画生成算法论文/main.tex` |
| 文档类 | `ctexbook` |
| XeLaTeX | MiKTeX-XeTeX 4.16（MiKTeX 25.12） |
| Biber | 2.21 |
| 构建方式 | 显式 `XeLaTeX → Biber → XeLaTeX × 2`，图示校正后再执行 XeLaTeX × 2 |
| 中间目录 | `.godot/paper-prrr-coordinate-build/` |
| 发布 PDF | `output/pdf/程序化机械臂动画生成算法研究.pdf` |

`latexmk` 仍可作为推荐入口；本次沿用已经验证稳定的显式四步构建，不修改全局
MiKTeX 配置。

## 2. PDF 结果

| 项目 | 本次结果 |
|---|---|
| 编译退出码 | 0 |
| 页数 | 94 |
| 页面尺寸 | A4，595.28 × 841.89 pt |
| 文件大小 | 768,500 bytes |
| PDF 版本 | 1.7 |
| SHA-256 | `E400965446074A1BC9F6A489E11DFA040CCB935141C64E57D2E51F75D86FFA65` |
| 基线 PDF SHA-256 | `FC934E15C4FDC023B50DBAAFEC5CE25C90431191AAE461F28A4B5BBCB3B42A82` |
| 基线页数 | 89 |

页数增加来自构型证明、多坐标系、Godot 映射、齐次变换和腕点推导的增量内容，
不是整章重写。

## 3. LaTeX 日志检查

必须修复项均为 0：

| 检查项 | 数量 |
|---|---:|
| Overfull hbox/vbox | 0 |
| 未解析引用 | 0 |
| 未解析引文 | 0 |
| 重复标签 | 0 |
| 缺失图片/输入文件 | 0 |
| Missing character | 0 |
| Undefined control sequence | 0 |
| LaTeX/宏包致命错误 | 0 |
| 待重跑引用或 Biber 提示 | 0 |

可接受提示：

| 提示 | 数量 | 分类与原因 |
|---|---:|---|
| Underfull box | 18 | 可接受；章节末页、浮动体和短表格造成留白，未发生裁切 |
| longtable infinite glue shrinkage | 4 | 既有长表分页提示；对应页面视觉检查正常 |
| ctex 请求较新 LaTeX release | 5 | 本机 ctex 与 LaTeX 内核版本不完全同步；不影响当前 PDF |

MiKTeX 另提示尚未执行发行版全局更新检查。该提示属于本机环境维护，本任务没有自动
修改用户的 TeX 安装。

## 4. PDF 视觉验证

使用工作区 Poppler 以 100 DPI 将最终 94 页全部渲染为 PNG：

```text
.godot/paper-prrr-coordinate-all-render/page-01.png
...
.godot/paper-prrr-coordinate-all-render/page-94.png
```

并生成 5 张联系表：

```text
contact-01-20.png
contact-21-40.png
contact-41-60.png
contact-61-80.png
contact-81-94.png
```

重点放大检查：

- PRRR 结构族、P 锁定基础模式和单轴 P 激活工程模式；
- 世界、基座、关节、工具、TCP 与工位坐标系总体图；
- 机械数学空间到 Canvas、Camera2D、Viewport、窗口和设备像素的映射；
- 单步二维齐次变换和完整 PRRR 变换链；
- 正运动学向量逐段叠加；
- TCP、工具偏移与 Joint4 腕点关系。

视觉校正包括：

1. 把 P 锁定符号与 Dock 标注分离；
2. 重新布置坐标系总图的基座、导轨、工具和工位标签；
3. 为重叠风险较高的向量与关节角标签增加留白；
4. 调整正运动学向量图中总位置向量和分段向量的标注位置。

最终未发现页面裁切、图文遮挡、乱码、表格越界、不可读字号或断开的图号引用。

## 5. .NET 与 Godot C# 回归

### 5.1 .NET

本次命令：

```text
dotnet test Tests/PRRR-Arm.Tests/PRRR-Arm.Tests.csproj --no-restore --verbosity minimal
```

结果：96/96 通过，失败 0，跳过 0。存在 1 条既有 `CS0436` 测试生成代码类型冲突警告，
不影响测试结果。

### 5.2 Godot 4.5 Mono headless

| 场景 | 参数 | 本次退出码 | 结果 |
|---|---|---:|---|
| ProceduralTransfer | 默认 headless | 0 | 通过 |
| TransferMask | 固定 60 FPS | 0 | 通过 |
| TransferMask Legacy | 默认 headless | 0 | 通过 |
| TransferMask | 固定 240 FPS | 未重跑 | 保留此前 watchdog 未通过边界，不把它写成已验收 |

本次三个成功场景没有产生标准输出，退出码及空日志保存在：

```text
.godot/paper-prrr-coordinate-validation/
```

本任务未修改任何 Godot C#、场景、Marker、Resource、路由或测试。

## 6. 未通过项与解释边界

此前 240 FPS smoke 曾在 `ContinuousRestart`，更早一次曾在
`GlobalDefaultReturn` 触发 watchdog。该现象说明 240 FPS 自动验收仍不稳定，但不足以
单独证明机械几何或运动学错误。本文继续将其列为“待诊断”，不宣称：

- 240 FPS 多循环已通过；
- 轨迹已经满足工业级实时约束；
- 已完成真机验证；
- MU 已标定为毫米；
- DPI 或显示像素等于机械长度。

## 7. 发布结论

本次 LaTeX/PDF 增量修订通过：构建退出码为 0、引用闭合、无 Overfull、无缺字、全页
渲染检查完成；96 项 .NET 测试和三个既有可通过的 headless 场景保持通过。发布 PDF 可
作为当前代码事实及已知验证边界的技术文档。
