# Wafer 机械臂运动动画演示

当前仓库没有可归档的视频、GIF 或帧序列。此目录先登记可运行演示入口、建议分镜和录制验收；完成录制后，将视频放入 `videos/`、封面放入 `covers/`，并在本文件补上相对链接、日期、版本和参数预设。

## 演示清单

| Demo | 运行场景 | 必录镜头 | 关键验收 |
| --- | --- | --- | --- |
| 基础 PRRR | `PRRR_Arm/BasicExploration/main_ui.tscn` | 手动关节与末端位置控制 | FK 数值与视觉姿态一致。 |
| 程序化单叉 | `PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn` | 中心工位、偏置工位、自动循环 | 三段轨迹、取放片切换、原路回退。 |
| Bezier 过渡 | `PRRR_Arm/BezierTransition/bezier_transition_demo.tscn` | Bezier 参数前后对比 | 过渡无折角、无 IK 翻臂。 |
| 双叉 | `PRRR_Arm/DualForkTransfer_demo/dual_fork_transfer_demo.tscn` | 取片、叉切换、放片 | 非活动叉净空、工位口无侵入。 |
| 双臂搬运 | `PRRR_Arm/TransWafer_demo/trans_wafer_demo.tscn` | 完整路由循环 | Wafer 唯一归属、节拍连续。 |
| 移动基座 | `PRRR_Arm/MovingBaseTransfer_demo/moving_base_transfer_demo.tscn` | Arm2 基座移动与右侧工位 | 基座 Y 与末端轨迹同步。 |

## 录制规范

1. 录制前使用 Reset，并在画面中保留控制面板、工位、机械臂与轨迹预览。
2. 每个视频从空闲 Home 姿态开始，至少覆盖一次完整取放和回程；建议 1920×1080、30 fps、H.264 MP4。
3. 文件名：`YYYYMMDD_demo名_参数预设_版本.mp4`，例如 `20260711_dual-fork_offset-160_v1.mp4`。
4. 视频旁新增同名 `.md`，记录场景、提交版本、UI 参数、是否出现速度/避障告警、验收结论。

## 推荐分镜

```mermaid
flowchart LR
    A[Home 姿态 2 秒] --> B[显示参数/轨迹]
    B --> C[伸出并对准工位]
    C --> D[取片或放片停留]
    D --> E[回程/切换]
    E --> F[Home 姿态 2 秒]
```
