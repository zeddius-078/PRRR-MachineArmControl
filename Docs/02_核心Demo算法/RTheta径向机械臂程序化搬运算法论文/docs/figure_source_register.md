# 图示源文件登记

全部正式插图使用 TikZ，未使用生成式位图；字体、符号和颜色由 LaTeX 统一控制。

| 图示 | TikZ 源文件 | 正文位置 | 主要作用 |
|---|---|---|---|
| 源码边界 | `figures/tikz/source_boundary.tex` | 第 1 章 | 区分场景、控制、数学和测试 |
| 构型与坐标 | `configuration_coordinates.tex` | 第 2 章 | 标出 L、工具偏移、R、theta 和 TCP |
| 向量证明 | `vector_proof.tex` | 第 3 章 | 解释等长向量合成 |
| 工作空间 | `workspace_singularities.tex` | 第 4 章 | 显示可达边界和腕点过基座位置 |
| 极坐标路径 | `polar_path.tex` | 第 5 章 | 区分安全圆弧与径向线 |
| 梯形时间律 | `trapezoidal_profile.tex` | 第 6 章 | 展示加速、匀速和减速 |
| 状态机 | `state_machine.tex` | 第 6 章 | 展示五阶段和跳过旋转分支 |
| 类与数据流 | `class_data_flow.tex` | 第 8 章 | 映射输入、状态、求解、节点和测试 |
| 验证金字塔 | `validation_pyramid.tex` | 第 9 章 | 区分数学、软件和设备证据 |

每张图均有 `figure`、`\caption`、`\label` 和正文引用。修改数学符号时应直接更新 TikZ 源，不得只覆盖导出图片。
