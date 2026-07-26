# 论文图示源文件登记

日期：2026-07-26

## 1. 本次新增图示

| 图题 | Label | 可编辑源文件 | 生成方式 | 正文位置 | 最终载体 | 状态 |
|---|---|---|---|---|---|---|
| PRRR 构型及其固定基座、单轴移动基座工作模式 | `fig:prrr-configuration-modes` | `figures/tikz/prrr_configuration_modes.tex` | TikZ | 第二章构型证明 | 编译内嵌于发布 PDF | 已校验 |
| PRRR 机械臂的机械坐标系、工具坐标系与工位坐标系 | `fig:coordinate-system-overview` | `figures/tikz/coordinate_system_overview.tex` | TikZ | 第二章坐标系定义 | 编译内嵌于发布 PDF | 已校验 |
| 机械数学坐标到 Godot 画布、视口与设备像素的映射 | `fig:godot-coordinate-pipeline` | `figures/tikz/godot_coordinate_pipeline.tex` | TikZ | 第二章 Godot 映射 | 编译内嵌于发布 PDF | 已校验 |
| 二维齐次变换中旋转与平移的几何意义 | `fig:se2-single-transform` | `figures/tikz/se2_single_transform.tex` | TikZ | 第三章齐次变换 | 编译内嵌于发布 PDF | 已校验 |
| PRRR 机械臂从基座平移到 TCP 的齐次变换链 | `fig:prrr-transform-chain` | `figures/tikz/prrr_transform_chain.tex` | TikZ | 第三章齐次变换 | 编译内嵌于发布 PDF | 已校验 |
| PRRR 正运动学的向量逐段叠加 | `fig:fk-vector-sum` | `figures/tikz/fk_vector_sum.tex` | TikZ | 第三章正运动学 | 编译内嵌于发布 PDF | 已校验 |
| TCP 目标、工具偏移与 Joint4 腕点的几何关系 | `fig:tcp-wrist-geometry` | `figures/tikz/tcp_wrist_geometry.tex` | TikZ | 第三章腕点反算 | 编译内嵌于发布 PDF | 已校验 |

以上路径均相对于论文工程根目录：

```text
Docs/02_核心Demo算法/程序化机械臂动画生成算法论文/
```

## 2. 图示生成与维护规则

- 所有数学坐标轴、关节角、向量、公式符号和图中文字均由 TikZ 直接生成；
- 图中文字使用论文当前字体链，不依赖外部商业字体；
- 正文通过 `\input{figures/tikz/<name>}` 引入，不使用本机绝对路径；
- 最终图作为矢量内容嵌入 `output/pdf/程序化机械臂动画生成算法研究.pdf`；
- 本次没有 Image Generation 原图，因此不需要生成提示词登记；
- 修改符号时，应同步检查正文、`tables/symbols.tex`、`tables/code_mapping.tex`
  和本登记表。

## 3. 视觉验证证据

最终 PDF 94 页已使用 Poppler 全页渲染，联系表位于忽略目录：

```text
.godot/paper-prrr-coordinate-all-render/
```

重点页面另以 130–150 DPI 放大检查，涵盖构型图、多坐标系图、Godot 映射图、
齐次变换链、正运动学向量图和腕点图。最终未发现图文遮挡、裁切、乱码或不可读字号。
