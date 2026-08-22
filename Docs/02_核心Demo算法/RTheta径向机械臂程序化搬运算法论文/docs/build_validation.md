# 构建与验证记录

日期：2026-08-22。

## 代码与场景验证

| 检查 | 当前结果 | 证据边界 |
|---|---|---|
| RTheta 60 FPS headless | 通过 | 两循环、八方向、最大误差 0.0002 |
| RTheta 240 FPS headless | 通过 | 同一运行契约 |
| 全仓 `.NET` 测试 | 153/156 通过 | 3 项失败来自 DemoShowcase/主场景既有契约 |
| 真机验证 | 未执行 | 不外推设备性能 |

## LaTeX 与 PDF

- 构建链：2026-08-22 已执行 XeLaTeX → Biber → XeLaTeX × 2，四步退出码均为 0。
- 输出：`_latex_build/main.pdf`，45 页，SHA-256 `17780009A11DA2FA399A4FC87E3BC9C3AF7C80B27540E652B3BCD32CDEAFEAE5`。
- 引用：未解析引用 0，未解析引文 0，Missing character 0。
- 排版告警：Overfull hbox 32、Underfull hbox/vbox 32/8、infinite glue shrinkage 3、字体告警 4；最大可见 Overfull 来自附录源码路径，约 203.64 pt。
- 当前结论：源码可构建，但排版尚未通过发布门槛；本轮不复制到 `output/pdf`，也不宣称完成逐页视觉检查或机构合规检查。
