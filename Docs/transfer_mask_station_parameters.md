# TransferMaskDemo Arm1 工位参数

数据源：`PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn` 中的 Dock、Station、`Arm1HomeTcp`、`Arm1InlineStart` Marker。运行时代码不维护第二份工位坐标。

## 计算约定

```text
targetOffset = stationTarget - baseGlobal
motionDirection = normalize(stationTarget - inlineStart)
sideTangent = (-motionDirection.Y, motionDirection.X)
axisDistance = dot(targetOffset, motionDirection)
offsetFromAxis = dot(targetOffset, sideTangent)
inlineStroke = dot(stationTarget - inlineStart, motionDirection)
actionZeroRadius = length(homeTcp - baseGlobal)
```

`Station Side` 只按 `motionDirection` 的主方向命名；偏置计算使用真实运动方向的法向量，而不是把略有角度的 S03 强制投影到全局 X/Y 轴。这与 `TransferStationMotionPlanner` 的 `cross(motionDirection, targetOffset)` 对心判定等价。

## 修改前参数

| 工位 | Side | Axis Distance | Offset from Axis | Inline Stroke | Dock | Action Zero Radius | 是否对心 |
|---|---|---:|---:|---:|---|---:|---|
| F01 | Bottom +Y | 168.00 | 0.00 | 60.00 | A | 130.00 | 是 |
| F02 | Bottom +Y | 167.00 | 0.00 | 60.00 | B | 130.00 | 是 |
| EA | Left -X | 200.00 | +62.00 | 12.00 | A | 129.69 | 否 |
| EB | Left -X | 305.00 | -64.00 | 60.00 | B | 129.84 | 否 |
| S03 | Top -Y | 192.67 | ≈0.00 | 60.21 | A | 130.46 | 是 |

注：EA/EB 的偏置正负来自上述局部右手法向约定；若使用参考 Demo 中“Left 工位统一以 Down 为正”的 UI 约定，符号相反，但几何位置和路径不变。

## 参数来源逐项追踪

| 工位 | Base | Target | Home TCP | Inline Start | BendSign（修改前） |
|---|---|---|---|---|---:|
| F01 | Dock A (983,724) | (983,892) | (983,854) | (983,832) | +1 |
| F02 | Dock B (1088,724) | (1088,891) | (1088,854) | (1088,831) | +1 |
| EA | Dock A (983,724) | (783,662) | (859,686) | (795,662) | +1 |
| EB | Dock B (1088,724) | (783,788) | (961,751) | (843,788) | -1 |
| S03 | Dock A (983,724) | (999,532) | (994,594) | (994,592) | +1 |

## Canonical Action Zero 标定结果

场景已新增可编辑的 `Calibration/Arm1ActionZeroReference`，并以反折弯、175° 安全上限标定。对 101 px + 101 px 主臂、157 px 工具偏移：

```text
|J3| = 175°
两主臂合成腕点半径 = 2 × 101 × cos(175° / 2) ≈ 8.81 px
选择腕点位于工具方向反侧的回缩分支
Canonical Action Zero TCP Radius = 157 - 8.81 ≈ 148.19 px
Canonical J3 = -175°
Canonical J4 = -92.5°
```

每个 Home Marker 已沿其动作零位径向方向校准到同一个半径；Station、Inline Start、Target 和 Dock 坐标保持不变。

| 工位 | Side | Axis Distance | Offset from Axis | Inline Stroke | Dock | Action Zero Radius | 实测折弯 | 对心判定 |
|---|---|---:|---:|---:|---|---:|---:|---|
| F01 | Bottom +Y | 168.00 | 0.00 | 60.00 | A | 148.1888 | -175.00° | Centered |
| F02 | Bottom +Y | 167.00 | 0.00 | 60.00 | B | 148.1888 | -175.00° | Centered |
| EA | Left -X | 200.00 | +62.00 | 12.00 | A | 148.1888 | -175.00° | Radial → Transition → Inline |
| EB | Left -X | 305.00 | -64.00 | 60.00 | B | 148.1888 | -175.00° | Radial → Transition → Inline |
| S03 | Top -Y | 192.67 | ≈0.00 | 60.21 | A | 148.1888 | -175.00° | Centered（纯 Radial） |

该调整只改变局部动作的起点标定，不改变工位任务顺序、工位 Target、Dock 映射或程序化路径算法。

## 修改后动作零位状态量

下表 J2/J3/J4 均为 wrapped 物理角度。原始等价圈在每个 Arm1 工位动作完成后安全归一化，避免循环累积；视觉和 FK 不发生跳变。

| 工位 | Mover | J2 | J3 | J4 | Home TCP | Tool 方向 |
|---|---|---:|---:|---:|---|---:|
| F01 | (983,724) | -2.50° | -175.00° | -92.50° | (983,872.1889) | 90.00° |
| F02 | (1088,724) | -2.50° | -175.00° | -92.50° | (1088,872.1889) | 90.00° |
| EA | (983,724) | 104.72° | -175.00° | -92.50° | (841.4563,680.1215) | -162.78° |
| EB | (1088,724) | 75.65° | -175.00° | -92.50° | (942.9697,754.4326) | 168.15° |
| S03 | (983,724) | -177.74° | -175.00° | -92.50° | (995.3064,576.3230) | -85.24° |

