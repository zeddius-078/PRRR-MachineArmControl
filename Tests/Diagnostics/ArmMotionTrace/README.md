# TransferMaskDemo Arm1 / Arm2 实时运动跟踪

该测试场景与
`Scripts/Demos/Transfer/Mask/Diagnostics/ArmMotionTrace/`
中的只读诊断脚本共同组成隔离工具。跟踪节点只执行以下操作：

1. 实例化正式 `transfer_mask_demo.tscn`；
2. 通过控制器已有的 `SelectRoute`、`ResetDemo`、`RunNext` 启动完整循环；
3. 在生产控制器完成每帧更新后读取两臂节点；
4. 生成逐帧 CSV、状态事件 JSON 和自动差异分析 Markdown。

它不会写入基座、Joint2/3/4、Mask、工位、路径或状态机属性。

## 运行

```powershell
& 'D:\Godot_v4.5-stable_mono_win64\Godot_v4.5-stable_mono_win64\Godot_v4.5-stable_mono_win64.exe' `
  --headless `
  --path 'F:\GodotProject\PRRR-Arm' `
  --fixed-fps 60 `
  'res://Tests/Diagnostics/ArmMotionTrace/transfer_mask_arm_motion_trace.tscn'
```

## 输出

输出目录：

```text
output/arm_motion_trace/latest/
```

| 文件 | 内容 |
|---|---|
| `arm_motion_trace.csv` | 每帧状态和两臂完整运动参数 |
| `arm_motion_events.json` | 路线步骤与状态机阶段边界 |
| `arm_motion_comparison.md` | 自动生成的 Arm1 / Arm2 差异分析 |
| `run_metadata.json` | 场景、时间、帧数和只读声明 |

CSV 同时记录：

- 路线、步骤、阶段、活动机械臂、暂停和到达进度；
- 基座位置、速度和累计位移；
- J2/J3/J4 原始角、Wrap 角、角速度和世界坐标；
- 实测连杆长度、TCP、腕点、工具角和残差；
- 腕点距离、带符号腕点距离、Front/Rear/Lateral/Singular；
- TCP 的径向、角向分量以及同帧互锁状态；
- Mask 到 Arm1/Arm2 TCP 的距离。

## 判读边界

- 本工具比较的是同一场景、同一路线下的运行表现，不把路径职责差异误判为机械结构差异。
- `inactive` 漂移只统计相邻两帧都不是状态机活动执行臂的区间，
  从而排除活动臂切换边界的归属误差；显著非零才需要进一步检查写入权。
- `radial_and_tangential_same_frame` 使用生产控制器的极坐标互锁阈值，只作为诊断，不反向控制动画。
- `Singular` 是腕点内半径风险标记，不代表测试脚本改变或阻断了生产路径。
