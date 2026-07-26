# Godot 坐标映射图审计与设计方案

## 1. 审计结论

当前项目不能简单写成“一个 Godot 坐标单位始终等于一个物理像素”。准确结论是：

- 【当前配置事实】项目设计视口为 `1920 × 1080`，窗口无边框。
- 【当前配置事实】`project.godot` 没有显式写入 Stretch Mode、Stretch Aspect、Content Scale 或 DPI 标定项。
- 【引擎默认】按 Godot 4.5 默认设置，未覆盖的 `display/window/stretch/mode` 为 `disabled`；在没有 Camera2D 和其他 Canvas 变换时，一个 Canvas 逻辑单位与窗口像素在数值上可一一对应。
- 【当前场景事实】`ProceduralTransferDemo` 没有 Camera2D；`TransferMaskDemo` 声明了一个 Camera2D，位置为 `(800, 500)`，没有序列化自定义 Zoom、Rotation 或平滑参数。
- 【当前场景事实】未发现显式 SubViewport / Viewport 节点；根 `Window` 本身是根 Viewport。
- 【工程边界】Camera、Viewport、窗口缩放和操作系统 DPI 只改变观察与显示，不进入连杆长度、逆运动学或 TCP 残差计算。

## 2. 实际项目设置

| 设置项 | 当前值或状态 | 证据 | 论文处理 |
|---|---|---|---|
| Godot 版本 | 4.5，C# / Mono | `project.godot` | 写为当前工程事实 |
| 设计视口宽度 | 1920 | `window/size/viewport_width` | 定义逻辑设计宽度 |
| 设计视口高度 | 1080 | `window/size/viewport_height` | 定义逻辑设计高度 |
| Borderless | true | `window/size/borderless` | 只影响窗口装饰，不进入运动学 |
| Stretch Mode | 未显式配置 | `project.godot` | 按 Godot 4.5 默认 `disabled` 说明，并注明版本前提 |
| Stretch Aspect | 未显式配置 | `project.godot` | Stretch disabled 时不形成有效缩放策略 |
| Content Scale | 未显式配置 | `project.godot` | 不写成项目已启用功能 |
| DPI 标定 | 无项目级机械标定 | 配置与代码审计 | 不把 DPI 等同于 MU/mm 换算 |
| Procedural Camera2D | 无 | `procedural_transfer_demo.tscn` | 相机层按恒等变换处理 |
| TransferMask Camera2D | 有，位置 `(800,500)` | `transfer_mask_demo.tscn` | 进入 Canvas 到 Viewport 的观察变换 |
| 显式 SubViewport | 未发现 | 场景检索 | 不画成当前必经的额外渲染目标 |
| CanvasLayer | 场景 UI 使用 | 场景节点 | 说明 UI 可绕开世界 Camera 的同一变换链 |

## 3. 坐标链路

第二阶段应把机械模型和渲染管线拆成两条相接但职责不同的链：

```text
机械链：
ΣW → ΣB → Σ2 → Σ3 → Σ4 → ΣT → ΣTCP

渲染链：
Node2D local → ΣC (Canvas) → Camera2D / CanvasTransform
→ ΣV (Viewport) → Window Stretch → ΣD (设备像素 / OS DPI)
```

机械链用于求姿态、可达性和 TCP；渲染链只决定这些结果如何出现在窗口中。

## 4. 拟采用的映射公式

### 4.1 Node2D 局部坐标到 Canvas

Node2D 父子层级产生局部到 Canvas 的齐次变换：

\[
\widetilde{\mathbf p}_{C}
=
{}^{C}\mathbf T_N
\widetilde{\mathbf p}_{N}.
\]

其中 \({}^{C}\mathbf T_N\) 是沿父节点链累乘得到的 `GlobalTransform`。`ToGlobal()` 和 `ToLocal()` 分别执行相应方向的坐标转换。

### 4.2 Godot Canvas 到机械基座坐标

Godot 2D 的 \(y\) 轴向下，而本文机械数学坐标的 \(y\) 轴向上。对基础基座朝向与 Canvas \(x\) 轴一致的场景，可写为

\[
{}^{B}\mathbf p
=
\mathbf F
\left(
{}^{C}\mathbf p
-
{}^{C}\mathbf p_B
\right),
\qquad
\mathbf F
=
\begin{bmatrix}
1 & 0\\
0 & -1
\end{bmatrix}.
\]

对应角度关系为

\[
q_i^{B}=-q_i^{C}.
\]

该式解决的是“方向约定转换”，不是像素缩放。若未来基座本身相对机械世界存在安装角，还需在 \(\mathbf F\) 外增加标定旋转矩阵。

### 4.3 Canvas 到 Viewport

Camera2D 或手动 Canvas 变换产生

\[
\widetilde{\mathbf p}_{V}
=
{}^{V}\mathbf T_C
\widetilde{\mathbf p}_{C}.
\]

`ProceduralTransferDemo` 没有 Camera2D，可在当前场景语境中把 \({}^{V}\mathbf T_C\) 视为默认观察变换。`TransferMaskDemo` 具有 Camera2D，必须把其位置和未来可能的 Zoom、Rotation 视为观察参数，而不能回写为连杆长度。

### 4.4 Viewport 到窗口与设备像素

采用统一表达：

\[
\widetilde{\mathbf p}_{D}
=
\mathcal D_{\mathrm{OS}}
\left(
{}^{D}\mathbf S_V
\widetilde{\mathbf p}_{V}
\right).
\]

其中 \({}^{D}\mathbf S_V\) 表示 Viewport 到窗口内容区域的缩放，\(\mathcal D_{\mathrm{OS}}\) 表示操作系统和显示设备的最终映射。当前 Stretch Mode 未显式覆盖且按 4.5 默认为 disabled，因此在默认窗口状态下 \({}^{D}\mathbf S_V\) 可按单位比例解释；但物理显示像素、系统缩放和高 DPI 行为不能由当前运动学代码推断。

## 5. 映射总图设计

- 图题：`机械数学坐标到 Godot 画布、视口与设备像素的映射`
- 标签：`\label{fig:godot-coordinate-pipeline}`
- 建议插入位置：第二章“Godot 到数学映射”小节。
- 生成方式：TikZ 分层流程图与一个小型画布示意，不使用截图或生成式图片。

### 5.1 六层结构

1. **机械世界层**：显示 \(\Sigma_W\)、基座、TCP 和 MU；
2. **Node2D / Canvas 层**：显示父子变换、Canvas 原点和 \(y\) 向下；
3. **Camera2D 层**：显示观察窗口、平移和缩放只改变视图；
4. **Viewport 层**：显示根 Window 的逻辑渲染矩形；
5. **Window Stretch 层**：标注当前项目未显式启用，默认 disabled；
6. **Physical Display / DPI 层**：显示物理显示输出，并加注“非运动学长度标定”。

### 5.2 图中分支

图中从 Canvas 层增加一条 CanvasLayer UI 分支，说明 UI 控件可以使用独立 CanvasLayer 变换，不应把其屏幕位置作为机械 TCP 坐标。

### 5.3 颜色约定

- 蓝色：机械数学空间；
- 橙色：Godot 逻辑渲染空间；
- 灰色：窗口与操作系统；
- 红色虚线：只影响显示、不反馈运动学。

## 6. 本科生术语解释

| 术语 | 机械直观解释 | 当前项目中的作用 |
|---|---|---|
| World | 设备和工位共用的场地坐标 | 统一描述基座和工位位置 |
| Canvas | Godot 绘制二维节点的逻辑平面 | Node2D 的全局位置最终落在这里 |
| Viewport | 从画布取得并渲染的一块观察区域 | 根 Window 是根 Viewport |
| Camera2D | 在画布上移动或缩放“观察框” | TransferMask 使用；不改变真实连杆长度 |
| Window Stretch | 将逻辑画面适配到窗口内容区 | 当前未显式配置，按 4.5 默认 disabled |
| DPI | 屏幕物理密度及系统缩放相关概念 | 不等于 Godot 世界坐标比例，也不提供 MU 到 mm 的换算 |

## 7. 当前不适用或未启用的通用概念

- 当前没有证据表明项目使用多层 SubViewport 渲染机械臂；
- 当前没有项目级 MU 到毫米的标定矩阵；
- 当前没有显式 Stretch Mode、整数缩放或 Aspect 策略；
- 当前没有可据以声称所有显示器上“一 MU 等于一个物理像素”的数据；
- Procedural 场景不经过自定义 Camera2D；TransferMask 场景则不能忽略 Camera2D；
- CanvasLayer UI 的坐标不能直接代替机械世界或 TCP 坐标。

## 8. 正文修订建议

第二阶段应扩写当前 `chapters/02_model_and_frames.tex` 的 Godot 映射小节：

1. 保留经典数学坐标与 Godot \(y\) 向下的反射关系；
2. 把旧式“model-to-screen”改为“机械基座—Canvas—Viewport—设备输出”多级映射；
3. 明确 `ToLocal()` / `ToGlobal()` 解决 Node2D 层级坐标转换；
4. 明确 Camera2D 和 Window Stretch 不进入运动学；
5. 给出当前项目配置表，避免把引擎通用功能写成项目已启用功能；
6. 将 MU 与显示像素数值相等限定在默认 1:1 观察和缩放条件下。

## 9. 官方资料候选

第二阶段若补充参考文献，优先使用 Godot 4.5 官方文档：

- `2D coordinate systems and 2D transforms`：坐标层级和 Canvas 变换；
- `Node2D`：局部/全局 Transform、`ToLocal()`、`ToGlobal()`；
- `Camera2D`：Camera 对 Viewport CanvasTransform 的作用；
- `Multiple resolutions`：设计尺寸、Stretch Mode 和默认 disabled；
- `ProjectSettings`：`display/window/stretch/mode` 的版本化默认值。

正式写入 `.bib` 前需记录标题、官方 URL、文档版本和访问日期，不引用搜索结果页。

## 10. 第二阶段验证

- 重新读取 `project.godot`，确认未在修订期间增加 Stretch 配置；
- 检查两场景的 Camera2D 和 CanvasLayer 节点；
- 图中不得把 DPI 画成机械坐标比例因子；
- 公式下标与多坐标系总体图一致；
- 在 PDF 中检查流程图文字不小于正文可读尺度；
- 复核“当前默认”与“引擎可选能力”的措辞边界。
