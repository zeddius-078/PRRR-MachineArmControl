# 构建与验证记录

原始记录日期：2026-08-15。当前复核：2026-08-22。

> 当前工作区已经把默认入口改为 DemoShowcase，并新增合法的 GDScript smoke 场景。2026-08-22 收口复核为 153/156 通过：两个失败仍断言旧 BasicExploration 主场景，一个失败把所有 `Script` 资源限定为 C#。下表中原有的 156/156 是 2026-08-15 基线，不再代表当前工作区全绿状态。

## 代码与场景回归

| 检查 | 结果 | 证据边界 |
|---|---|---|
| `dotnet test PRRR-Arm.sln --no-restore --verbosity minimal` | 2026-08-15 为 156/156；2026-08-22 为 153/156 | 3 项当前失败属于主场景/GDScript 契约漂移；数学与场景运行结论需结合 headless 证据判断 |
| 默认 TransferMask，60 FPS headless | 退出码 0，10 自动循环 | 当前软件仿真输入 |
| 默认 TransferMask，240 FPS headless | 未通过；`ContinuousRestart` 阶段 watchdog | 明确保留的高帧率性能边界 |
| 单循环 TransferMask，60 FPS headless | 退出码 0 | 一次完整路由循环 |
| TransferMask Legacy，60 FPS headless | 退出码 0 | 仅覆盖 Arm1 `LegacyJointLerp` |
| Arm2 当前 StationMotion/ActionZeroPlan | 退出码 0 | 默认和单循环均覆盖局部跨侧、暂停/继续、J2-only 切换和全局复位 |
| S10/S11 显示层 headless | 退出码 0 | 隐藏/恢复停在 S06 的掩膜，且不创建 S10 路由步骤 |

headless 通用命令：

```powershell
& $Godot --headless --fixed-fps 60 --path . --scene `
  res://Tests/Headless/TransferMask/transfer_mask_headless_smoke.tscn
```

其余场景分别为 `transfer_mask_one_cycle_headless_smoke.tscn`、`transfer_mask_legacy_headless_smoke.tscn` 与 `transfer_station_layer_headless_smoke.tscn`。240 FPS 检查把 `--fixed-fps` 改为 `240`；本轮该项失败，不能与 60 FPS 结果合并表述。

## LaTeX 构建

- 构建链：XeLaTeX → Biber → XeLaTeX × 2
- 退出码：四步均为 0
- 2026-08-22 复核：四步仍全部退出码 0，输出 64 页；未解析引用/引文、Overfull、Missing character 均为 0，Underfull hbox/vbox 仍为 36/15
- 未解析引用/引文：0/0
- 重复标签、必需文件缺失、Overfull、Missing character：0/0/0/0
- `Underfull \\hbox` / `Underfull \\vbox`：36/15；逐页复核后均属于短行、算法或分页留白，没有遮挡、截断或超出版心
- 环境提示：MiKTeX 报告 `ctex` 与 LaTeX 内核版本建议不完全匹配，并产生权限提升提示；均未造成编译失败。`biblatex` 对可选 `numeric-comp.dbx`、`biblatex-dm.cfg` 的探测信息不属于论文资产缺失
- `latexmk`：本机缺少 Perl，未作为通过入口

## PDF 视觉检查

- 页数：64 页，A4
- SHA-256：`DE340A5B6A846C5B9283350F2270739729D54B1347716217ADCC05BDB6CA5851`
- 全页渲染：64/64 页成功
- 联系表与重点页检查：16 张四页联系表全部检查；重点复核 Arm2 中心分支、单次跨侧、J2-only HomeTransfer、八阶段状态机、验证证据表和源码哈希表，未发现文字重叠、图形截断、空白正文页或不可读标注
- 发布位置：`output/pdf/TransferMask双机械臂程序化传输算法研究.pdf`；发布文件与构建产物哈希一致

## 论文结构与合规代理检查

- 已执行 `validate_latex_thesis_compliance.py` 的机构代理检查；结果为 `WARNING`，未出现结构性失败
- 警告项需要人工确认的主要是字体、版心、表图样式以及 GB/T 7714、GB 3100/3101 的正式机构要求；本结果仅证明自动检查规则通过到相应程度，不等价于学校或机构正式审查
- 正文坚持把源码事实、数学推导、工程决策和待验证边界分开；三轮审计记录见 `docs/three_round_reader_audit.md`

## 未验证边界

未执行真机、毫米标定、实体碰撞、真空环境、驱动器速度/加速度、负载或长期稳定性测试。Godot 动画与 headless 通过不能外推为设备级运动控制验收。
