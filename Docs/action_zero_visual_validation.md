# Action Zero 实际画面验证

## 1. 生产 TransferMaskDemo

| 截图 | 观察结论 |
|---|---|
| [Arm1 Action Zero](../output/action_zero_visual/transfer_mask/transfer_mask_arm1_action_zero.png) | Arm1 保持 Rear/150°；F01 初始 Mask、基座和工位 UI 正常 |
| [Arm2 Action Zero](../output/action_zero_visual/transfer_mask/transfer_mask_arm2_action_zero.png) | Arm2 保持 Front/170°；世界 TCP 与原 Marker 一致 |
| [Arm2 合法径向关键帧](../output/action_zero_visual/transfer_mask/transfer_mask_arm2_legal_radial.png) | `ExtendToPick` 中暂停取样；径向伸出和腔室基座旋转没有同时发生 |

实际检查结果：

- 两个顶层 `Joint2Sprite` 继续隐藏，重复中心圆点未恢复；
- 底层 `ArmAssemblySprite`、Joint3 和 Joint4 轴点仍显示；
- Mask 在 S 系列工位保持工位方向；
- Arm1 基座仍受 A—B 约束；
- Arm2 Action Zero 未被强制改为 Rear；
- 没有第二个控制器写生产机械臂节点。

Arm1 和 Arm2 的 Action Zero 截图刻意来自同一个稳定初始帧，因此两张 PNG 像素一致；文件名分别对应需要检查的机械臂，不代表重复运行产生了不同状态。

## 2. 独立 Action Zero Lab

| 截图 | 解析结果 |
|---|---|
| [Front / 150°](../output/action_zero_lab/rendered/lab_front_150.png) | \((75^\circ,-150^\circ,75^\circ)\)，\(R_{\mathrm{TCP}}=209.281\) px |
| [Front / 170°](../output/action_zero_lab/rendered/lab_front_170.png) | \((85^\circ,-170^\circ,85^\circ)\)，\(R_{\mathrm{TCP}}=174.605\) px |
| [Rear / 150°](../output/action_zero_lab/rendered/lab_rear_150.png) | \((-105^\circ,-150^\circ,-105^\circ)\)，\(R_{\mathrm{TCP}}=104.719\) px |
| [Rear / 170°](../output/action_zero_lab/rendered/lab_rear_170.png) | \((-95^\circ,-170^\circ,-95^\circ)\)，\(R_{\mathrm{TCP}}=139.395\) px |
| [Singular 拦截](../output/action_zero_lab/rendered/lab_singular_intercept.png) | \(W=B\)、\(\lvert\beta\rvert=180^\circ\)，Joint2 方向不唯一，明确阻断 |

Lab 五张图为 1920×1080，生产三张图为 1600×1000，均为真实 Vulkan 渲染。

Lab 图例：

- 绿色：真实腕点；
- 紫色：TCP；
- 红色：奇异边界或会穿越奇异区的纯径向路径；
- 蓝色：非零腕点半径绕行候选。

## 3. 拓扑切换实验结论

固定工具方向的纯径向 Front→Rear 路径必然经过：

\[
\mathbf W=\mathbf B,\qquad
\lvert\beta\rvert=180^\circ
\]

此时 Joint2 方向不唯一，因此不可直接接入生产。

Lab 中的顺时针和逆时针腕点圆弧在 \(170^\circ\) 时保持：

\[
\min d_w \approx 17.605\ \mathrm{px} > 0.5\ \mathrm{px}
\]

180 个样本下最大单关节步长约 \(1^\circ\)。这只证明二维运动学连续；设备腔体、连杆宽度、线缆和工位包络尚未进入碰撞模型，所以两种候选均未回写生产路径。

## 4. 可复现命令

Lab 实际渲染：

```powershell
& $Godot --path . --resolution 1920x1080 `
  res://PRRR_Arm/ActionZeroTopologyLab/action_zero_topology_lab.tscn `
  -- --lab-capture-dir=<absolute-output-directory>
```

生产实际渲染：

```powershell
& $Godot --path . --resolution 1600x1000 `
  res://Tests/Visual/ActionZero/transfer_mask_visual_capture.tscn `
  -- --transfer-mask-capture-dir=<absolute-output-directory>
```

截图辅助控制器只读生产进度并触发 Pause 以稳定关键帧；它不修改路径、关节求解、Profile 或工位配置。
