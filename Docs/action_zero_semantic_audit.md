# Action Zero 参数语义审计

## 结论

当前 TransferMaskDemo 已经能够分别校验 `BendSign`、`TargetBend` 和
`WristSide`，但尚未形成单一配置源：

- `BendSign` 同时存在于 Arm1、Arm2 Controller 字段和 Arm1 工位数据；
- `TargetBend` 与 `WristSide` 分别保存在两套机械臂字段中；
- Action Zero Marker、目标角和局部关节姿态仍是多份相互校验的输入；
- `ReverseBend` 等命名仍把折弯程度和腕点拓扑混在一起；
- Arm2 极坐标路径只校验径向/旋转互锁，未逐样本校验腕点拓扑。

因此本轮需要建立共享 `TransferActionZeroProfile`，并把 Marker 降级为
迁移期间的只读兼容参考。

## 当前生产基线

两臂共用同一机械结构：

| 参数 | 数值 |
|---|---:|
| Link1 | 101 px |
| Link2 | 101 px |
| Joint4 到承片点偏移 | 157 px |
| Reach epsilon | 0.5 px |

当前 Action Zero：

| 机械臂 | BendSign | TargetBend | WristSide | 局部 J2/J3/J4 | TCP 半径 |
|---|---:|---:|---|---|---:|
| Arm1 | -1 | 150° | Rear | (-105°, -150°, -105°) | 104.7186 px |
| Arm2 | -1 | 170° | Front | (85°, -170°, 85°) | 174.6055 px |

Arm2 Action Zero Marker 为 `(1174.6055, 293)`，本轮迁移不得改变。

Arm1 工位 Action Zero 是规范局部姿态绕基座旋转。J3/J4 始终保持
`-150°/-105°`，仅 J2 随工位方向改变。

## 数学事实

真实腕点为：

\[
\mathbf W=\mathbf P_{\mathrm{TCP}}-\mathbf R(\phi)\mathbf t
\]

腕点距离及轴向投影为：

\[
d_w=\|\mathbf W-\mathbf B\|,\qquad
s_w=(\mathbf W-\mathbf B)\cdot\mathbf e_\phi
\]

对当前等长双连杆：

\[
d_w=2L\cos\left(\frac{|\beta|}{2}\right)
\]

解析值：

| \|β\| | 腕点距离 | Rear TCP 半径 | Front TCP 半径 |
|---:|---:|---:|---:|
| 150° | 52.2814 px | 104.7186 px | 209.2814 px |
| 170° | 17.6055 px | 139.3945 px | 174.6055 px |

所以 Arm1 Rear 从 150° 增大到 170°时 TCP 向外移动；Arm2 Front
则向内回缩。只比较 `|β|` 不能判断“回缩”方向。

## Arm2 当前路径

全部 S 工位 TCP 半径均大于工具偏移 157 px，最小为 S09 的约
219.914 px。当前 Arm2 从 174.6055 px 的 Front Action Zero 到所有
S 工位均保持 Front。

若把生产 Action Zero 直接改为 Rear，纯径向路径必然经过
`R_TCP=157 px`，此时 `W=B`，属于真实腕点零半径奇异位。

## 基线验证

- `dotnet build PRRR-Arm.sln --no-restore`：通过；
- 单元测试：99/99 通过；
- Godot Mono 60 FPS、10 自动循环：通过；
- Arm1 J3=-150°，Arm2 J3=-170°；
- 最大单帧关节步长 11.54°，最大基座步长 1.64 px。

240 FPS 十循环当前会触发现有按帧计数 watchdog，属于基线测试预算
问题，不作为本轮功能回归。
