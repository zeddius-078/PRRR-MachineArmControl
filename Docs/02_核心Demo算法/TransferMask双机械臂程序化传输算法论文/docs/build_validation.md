# 构建与验证记录

日期：2026-08-01。

## 代码与场景回归

| 检查 | 结果 | 证据边界 |
|---|---|---|
| `dotnet test PRRR-Arm.sln --no-restore --verbosity minimal` | 142/142 通过，0 失败，0 跳过 | C# 数学、契约与文本结构测试 |
| 默认 TransferMask，60 FPS headless | 退出码 0，10 自动循环 | 当前软件仿真输入 |
| 默认 TransferMask，240 FPS headless | 退出码 0，10 自动循环 | 单次回归通过，不等于长期性能验收 |
| 单循环 TransferMask，60 FPS headless | 退出码 0 | 一次完整路由循环 |
| TransferMask Legacy，60 FPS headless | 退出码 0 | 仅覆盖 Arm1 `LegacyJointLerp` |
| Arm2 兼容极坐标回转 | 无专用端到端场景 | 不能用上述 Legacy 结果代替 |
| OpenGL Compatibility 关键帧捕获 | 6/6 生成并逐图检查 | Action Zero、普通径向、Singular、Rear、Front 恢复 |

headless 通用命令：

```powershell
& $Godot --headless --fixed-fps 60 --path . --scene `
  res://Tests/Headless/TransferMask/transfer_mask_headless_smoke.tscn
```

其余场景分别为 `transfer_mask_one_cycle_headless_smoke.tscn` 与 `transfer_mask_legacy_headless_smoke.tscn`。240 FPS 检查把 `--fixed-fps` 改为 `240`。

## LaTeX 构建

- 构建链：XeLaTeX → Biber → XeLaTeX × 2
- 退出码：四步均为 0
- 未解析引用/引文：0
- 重复标签、缺图、Overfull、Missing character：均为 0
- 环境提示：5 条 MiKTeX/ctex LaTeX release 版本提示；归类为工具链版本提示，不是正文错误
- 可接受排版提示：Underfull hbox 24 条、Underfull vbox 13 条，来源主要为窄列表格换行和章末分页；全页检查未发现裁切或不可读内容
- `latexmk`：本机缺少 Perl，未作为通过入口

## PDF 视觉检查

- 页数：60 页，A4，PDF 1.7
- SHA-256：`568BE9F908581E7E687C5C700C97A50E46BF0DCA5630FF608D0B248D44546024`
- 全页渲染：60/60 完成（110 dpi）
- 联系表与重点页检查：6 张联系表全部检查，并复核公式、宽表、参考文献及第 6 章页眉等重点页面；未发现裁切、缺字或页眉重叠

## 未验证边界

未执行真机、毫米标定、实体碰撞、真空环境、驱动器速度/加速度、负载或长期稳定性测试。Godot 动画与 headless 通过不能外推为设备级运动控制验收。
