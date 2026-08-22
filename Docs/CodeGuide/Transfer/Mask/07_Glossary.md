# 术语表

| 术语 | 当前项目中的准确含义 |
|---|---|
| Action Zero | 由共享 Profile 定义的标准折叠/切换姿态；包含目标弯折角、腕点侧别、工具方向与工具偏置，不等于所有关节角为零 |
| Arm1 | EFEM 侧机械臂；基座可沿 DockA-DockB 标定轴平移 |
| Arm2 | Chamber 侧机械臂；基座固定，工位动作保持 Front，默认跨工位时采用 Front→Rear FoldThrough、Rear 区 J2-only rotation、Rear→Front 展开 |
| Arc length | 沿路径曲线实际累计的距离，单位为场景 px |
| BendSign | 由 \(\sin(\theta_2)\) 判定的物理肘部折叠分支 |
| Cache / 缓存 | 从场景或规划结果保存的运行时值，避免每帧重复发现节点或重新构建路径 |
| Composition / 组合 | 一个对象持有或调用另一个对象，例如控制器持有路径；不是继承关系 |
| Continuous | 路线空闲后自动开始下一段/下一轮的运行开关 |
| DockA / DockB | Arm1 移动基座轴的两个场景标定端点 |
| Dwell | 到达源/目标工位后的短暂停留阶段，用于提交取片或放片归属 |
| Easing | 时间到速度/距离的非线性映射；本项目弧长 Profile 在整条路径首尾使用半余弦坡道 |
| EndEffector | Joint4 下的末端执行器场景节点；其节点原点不一定就是 TCP |
| Event / 事件 | 发布状态变化的回调机制；`ProgressChanged` 把快照从控制器送到 UI |
| Exact IK | 不移动目标点、残差在容差内的逆运动学结果 |
| Export | Godot C# 属性，使字段/属性可由 `.tscn`/`.tres` 序列化和 Inspector 配置 |
| FK | Forward Kinematics，正运动学；从基座和关节角计算腕点/TCP |
| FoldThrough | 按 `1:-2:1` 关节耦合穿过腕点 Singular，在 Front/Rear 拓扑间受控切换的关节空间径向动作 |
| GlobalPosition | 节点考虑父级 Transform 后的全局 2D 位置 |
| Headless smoke | 无界面快速运行场景与基本流程的测试；不等同于视觉或真实硬件验收 |
| Home | 工位局部路径的收回/安全起点；应结合具体 Marker 或 Action Zero 语义阅读 |
| HomeTransfer | 从源工位动作零位切换到目标工位动作零位的状态机阶段 |
| IK | Inverse Kinematics，逆运动学；从 TCP、工具方向和基座求关节角 |
| Inline | 靠近工位时严格沿工位轴直进直出的路径段 |
| Inbound / Return | 完整路线到 S07 转向点之前/之后的逻辑方向 |
| Instance method | 依赖具体对象状态的方法，与不依赖实例的 `static` 方法相对 |
| Joint limit | 关节角允许区间；求解器可检查，具体执行是否启用以调用点为准 |
| Joint-space radial | 直接在关节空间生成径向耦合路径；TCP/腕点由 FK 派生，不在运行时逐点做 IK |
| Joint2/3/4 | Godot 场景中的三个旋转节点，对应数学变量 \(\theta_1,\theta_2,\theta_3\) |
| Lifecycle | Godot 调用节点方法的时机，例如 `_Ready()`、`_Process()`、`_Input()`、`_Draw()` |
| Marker2D | 场景中的无视觉 2D 标定点，用于 TCP、方向、基座锚点或直排起点 |
| NodePath | 序列化的场景节点路径；脚本通过它解析到具体节点引用 |
| P joint | Prismatic joint，移动关节；当前为 Arm1 基座轴 |
| Partial | C# 类型可由多个生成/手写部分组成；Godot Source Generator 要求脚本节点常用 `partial` |
| Path phase | 路线语义上的 Inbound/Return，不是局部几何 Radial/Transition/Inline |
| PRRR | 一个 P 移动关节加三个 R 旋转关节的构型 |
| Projected IK | 把不可达目标投影到可达环后的结果；Mask 执行链要求关键姿态为 Exact |
| Radial | TCP 沿基座径向方向伸缩的路径段 |
| R joint | Revolute joint，旋转关节 |
| Reachable annulus | 二连杆腕点的环形可达域，半径约在 \(|L_1-L_2|\) 与 \(L_1+L_2\) 之间 |
| Residual | 求解后 FK 位置与目标位置的距离误差 |
| Resource | Godot 可序列化配置对象；路线和 Action Zero Profile 保存为 `.tres` |
| Route | 一串工位步骤、到达机械臂和可选转向标记 |
| Scene binding | `.tscn` 将 Export 属性连接到节点或 Resource 的关系 |
| Side effect / 副作用 | 方法除返回值外对对象字段、节点 Transform、文件或状态机的修改 |
| Signal | Godot 原生事件机制；本项目也使用普通 C# 事件 |
| Singularity | 机构自由度退化或雅可比病态区域，小位移可能需要大角度变化 |
| Snapshot | 某一时刻的只读状态数据；`TransferProgressSnapshot` 用于 UI |
| State machine | 由有限阶段及转换条件组成的流程控制模型 |
| Static method | 不依赖类型实例的函数，常用于规则和数学计算 |
| TCP | Tool Center Point，工位/晶圆需要对准的实际工具参考点 |
| Tool angle | \(\theta_1+\theta_2+\theta_3\)，工具在全局坐标中的方向 |
| ToolLocalOffset | 工具局部坐标中从 Joint4 腕点到 TCP 的向量 |
| Transition | 在 Radial 与 Inline 之间平滑改变 TCP 轨迹和工具方向的路径段 |
| Turnaround | Full route 在 S07 的唯一入站/返回分界标记 |
| Unwrap | 选择最接近参考角的等价多圈角表示，以维持帧间连续 |
| Wafer carrier | 当前承载晶圆的机械臂；`None` 表示晶圆在工位 |
| Wrist | 二连杆末端 Joint4 的几何点，尚未加工具偏置 |
| WristSide | 腕点沿工具方向相对基座/TCP 的 Front 或 Rear 拓扑区域 |
| Wrap | 把角度折回 \((-\pi,\pi]\) 的标准表示 |
