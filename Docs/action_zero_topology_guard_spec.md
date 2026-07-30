# Arm2 腕点拓扑保护规格

## 拓扑区域

对每个样本计算真实腕点：

\[
\mathbf W=\mathbf P_{\mathrm{TCP}}-\mathbf R(\phi)\mathbf t
\]

并计算：

\[
d_w=\|\mathbf W-\mathbf B\|,\qquad
s_w=(\mathbf W-\mathbf B)\cdot\mathbf e_\phi
\]

区域定义：

- `Front`：`s_w > epsilon`；
- `Rear`：`s_w < -epsilon`；
- `Lateral`：`|s_w| <= epsilon` 且腕点离开内奇异区；
- `Singular`：腕点进入内奇异余量。

`Lateral` 与 `Singular` 必须分开。非共线二维绕行可能经过 Lateral
而没有经过基座；生产纯径向路径则不允许进入 Lateral。

## 生产路径要求

Arm2 的整个极坐标路径必须：

1. 保持 Action Zero 解析出的同一 WristSide；
2. 腕点距离大于奇异余量；
3. 不进入 Lateral 或 Singular；
4. 相邻样本不发生侧别翻转；
5. Exact IK，禁止投影；
6. BendSign 不变；
7. J2/J3/J4 连续，Joint4 不发生补偿跳变。

校验接入现有路径采样循环，不能建立另一条路径或另一套时间线。
路径准备阶段为主要阻断点，关节写入前使用同一求值器进行防御性
复核。

## 诊断

错误前缀：

```text
[WristTopologyViolation]
[WristSingularityGuard]
[ActionZeroProfileMismatch]
```

诊断至少包含：

- source/target station；
- segment、sample index；
- TCP、Wrist、Base、ToolDirection；
- WristDistance、SignedWristDistance；
- 期望和实际区域；
- TargetBend、ToolOffset；
- J2/J3/J4。

禁止静默投影、静默换解或静默回退。

## 验收样例

- Front→Front：允许；
- Rear→Rear：允许；
- Front→Rear：生产路径阻断；
- Rear→Front：生产路径阻断；
- 进入内奇异余量：阻断；
- Lab 二维绕行经过 Lateral 但腕点半径安全：允许实验并明确标注。
