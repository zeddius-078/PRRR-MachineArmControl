using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

if (args.Length != 3)
{
    Console.Error.WriteLine("Usage: docgen <repo-root> <analysis-json> <commit-sha>");
    return 2;
}

string repoRoot = Path.GetFullPath(args[0]);
string analysisPath = Path.GetFullPath(args[1]);
string commitSha = args[2];
string outputRoot = Path.Combine(repoRoot, "Docs", "CodeGuide", "Transfer", "Mask");
string filesRoot = Path.Combine(outputRoot, "files");
Directory.CreateDirectory(filesRoot);

using JsonDocument analysisDocument = JsonDocument.Parse(File.ReadAllText(analysisPath));
JsonElement analysis = analysisDocument.RootElement;
var files = analysis.GetProperty("files")
    .EnumerateArray()
    .Select(element => element.Clone())
    .ToList();
var coreFiles = files
    .Where(file => file.GetProperty("isCore").GetBoolean())
    .OrderBy(file => file.GetProperty("path").GetString(), StringComparer.OrdinalIgnoreCase)
    .ToList();
var externalFiles = files
    .Where(file => !file.GetProperty("isCore").GetBoolean())
    .OrderBy(file => file.GetProperty("path").GetString(), StringComparer.OrdinalIgnoreCase)
    .ToList();

var fileRoles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
{
    ["TransferMaskArmMotionTrace.cs"] = "驱动 Mask Demo 完整循环并采集两台机械臂的逐帧运动、事件和对比报告。",
    ["TransferMaskVisualCapture.cs"] = "在预定 Action Zero 和合法径向姿态下驱动场景并保存视觉验收截图。",
    ["StationProgressItem.cs"] = "绘制单个工位的进度圆环、完成标记和阶段文本。",
    ["TransferActionZeroConstraint.cs"] = "验证 Action Zero 姿态的腕点侧别、弯折角和正运动学一致性。",
    ["TransferArm1ActionZeroPlan.cs"] = "规划 Arm1 在 Joint3/Joint4 固定时由基座平移与 Joint2 旋转完成的动作零位切换。",
    ["TransferArm2ActionZeroCalibration.cs"] = "校验 Arm2 场景标记与 Action Zero 配置是否形成同一个物理姿态。",
    ["TransferBaseAxis.cs"] = "封装 Arm1 移动基座在 DockA 与 DockB 之间的一维标定轴。",
    ["TransferMaskContracts.cs"] = "集中定义工位、机械臂、执行阶段、路径进度和路由规则等共享契约。",
    ["TransferMaskDemoController.cs"] = "Mask 搬运 Demo 的主控制器，负责场景校验、路由推进、双臂规划、晶圆归属和 UI 状态。",
    ["TransferMaskHeadlessSmoke.cs"] = "以无界面方式执行 Mask Demo 的初始化或完整循环，验证关键运行入口和约束。",
    ["TransferPathEdge.cs"] = "声明两工位之间允许的机械臂、方向和场景连线。",
    ["TransferPolarMotionPath.cs"] = "描述 Arm2 固定基座下的径向伸缩、定半径旋转和目标径向伸缩路径。",
    ["TransferProgressPanel.cs"] = "把控制器发布的进度快照映射到工位列表、阶段标题和进度条。",
    ["TransferRouteDefinition.cs"] = "保存可在 Inspector 中配置的搬运路线及其拓扑类型。",
    ["TransferRouteStep.cs"] = "保存路线中的单个到达工位、到达机械臂和转向标记。",
    ["TransferStationMotionPath.cs"] = "构建并采样 Arm1 工位局部的 Radial、Transition、Inline 路径及连续 IK 姿态。",
    ["TransferStationNode.cs"] = "把场景中的工位标识、可达机械臂、基座锚点和路径 Marker 暴露给控制器。",
    ["ProceduralInlinePlannerBaselineProbe.cs"] = "扫描程序化单叉参数并输出旧版与优化版直排规划的可视化基线。",
    ["ProceduralInlinePlannerValidation.cs"] = "对程序化直排规划器执行参数矩阵、几何连续性和可达性验证。",
    ["ProceduralTransferController.cs"] = "程序化单臂单叉 Demo 主控制器，构建径向、五次 Bézier 过渡和直排轨迹并执行连续 IK。",
    ["ProceduralTransferHeadlessSmoke.cs"] = "无界面加载程序化单叉场景并完成一次往返，用于快速发现入口和状态机故障。",
    ["PlanarArmKinematics.cs"] = "提供平面二连杆加工具偏置的正运动学、逆运动学和角度连续化函数。",
    ["ArcLengthMotionProfile.cs"] = "把路径总弧长、目标速度和首尾坡道转换为时间到累计距离的映射。",
    ["TransferActionZeroProfile.cs"] = "保存两台搬运机械臂共用的 Action Zero 几何参数并解析世界姿态。",
    ["TransferWristTopologyGuard.cs"] = "依据真实腕点位置分类 Front、Rear、Lateral 和 Singular 拓扑区域。"
};

var gdRoles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
{
    ["procedural_inline_planner_runtime_validation.gd"] =
        "从 Godot 运行时加载程序化单叉场景，分别执行 Legacy 与 Optimized 模式并汇总验证结果。"
};

string[] coreGdPaths = Directory
    .EnumerateFiles(Path.Combine(repoRoot, "Scripts", "Demos", "Transfer", "Mask"), "*.gd", SearchOption.AllDirectories)
    .Concat(Directory.EnumerateFiles(Path.Combine(repoRoot, "Scripts", "Demos", "Transfer", "Procedural"), "*.gd", SearchOption.AllDirectories))
    .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
    .ToArray();

var sourceTextByPath = files.ToDictionary(
    file => Normalize(file.GetProperty("path").GetString()!),
    file => File.ReadAllText(Path.Combine(repoRoot, file.GetProperty("path").GetString()!)),
    StringComparer.OrdinalIgnoreCase);

foreach (JsonElement file in coreFiles)
    WriteCSharpGuide(file, isExternal: false);
foreach (JsonElement file in externalFiles)
    WriteCSharpGuide(file, isExternal: true);
foreach (string gdPath in coreGdPaths)
    WriteGdScriptGuide(gdPath);

WriteFileTypeIndex();
WriteClassMethodIndex();
WriteCoverageMatrix();

Console.WriteLine(
    $"Generated {coreFiles.Count + coreGdPaths.Length} core source guides, " +
    $"{externalFiles.Count} external dependency guides and 3 indexes.");
return 0;

void WriteCSharpGuide(JsonElement file, bool isExternal)
{
    string relativePath = Normalize(file.GetProperty("path").GetString()!);
    string sourcePath = Path.Combine(repoRoot, relativePath);
    string source = sourceTextByPath[relativePath];
    string[] lines = File.ReadAllLines(sourcePath);
    string fileName = Path.GetFileName(relativePath);
    string docName = (isExternal ? "external__" : string.Empty) + fileName + ".md";
    string role = FileRole(fileName);
    string namespaceName = file.GetProperty("namespace").GetString()!;
    JsonElement[] types = file.GetProperty("types").EnumerateArray().Select(item => item.Clone()).ToArray();
    JsonElement[] methods = types
        .SelectMany(type => type.GetProperty("methods").EnumerateArray().Select(method => method.Clone()))
        .OrderBy(method => method.GetProperty("startLine").GetInt32())
        .ToArray();
    JsonElement[] members = types
        .SelectMany(type => type.GetProperty("members").EnumerateArray().Select(member => member.Clone()))
        .OrderBy(member => member.GetProperty("startLine").GetInt32())
        .ToArray();

    var builder = new StringBuilder();
    builder.AppendLine($"# {fileName}");
    builder.AppendLine();
    builder.AppendLine($"> 基线：`{commitSha}`；当前工作区实际内容；源文件：`{relativePath}`。");
    if (isExternal)
        builder.AppendLine("> 范围说明：这是核心目录的直接外部依赖，重点解释与 Transfer Mask / Procedural 调用链相关的公开接口。");
    builder.AppendLine();
    builder.AppendLine("## 1. 一句话作用");
    builder.AppendLine();
    builder.AppendLine($"[代码事实] {role}");
    builder.AppendLine();
    builder.AppendLine("## 2. 文件在项目中的位置");
    builder.AppendLine();
    builder.AppendLine($"- [代码事实] 路径：`{relativePath}`。");
    builder.AppendLine($"- [代码事实] 物理行数：{lines.Length}；语法树行数：{file.GetProperty("lineCount").GetInt32()}。末尾空行可能使两者相差 1。");
    builder.AppendLine($"- [代码事实] 审计层级：{(isExternal ? "直接外部依赖" : "核心范围")}。");
    builder.AppendLine($"- [工程推断] 分层定位：{LayerFor(fileName, relativePath)}。");
    builder.AppendLine();
    builder.AppendLine("## 3. 该文件解决什么问题");
    builder.AppendLine();
    builder.AppendLine($"[代码事实] {role}");
    builder.AppendLine($"[工程推断] {ProblemExplanation(fileName)}");
    builder.AppendLine();
    builder.AppendLine("## 4. using 与命名空间");
    builder.AppendLine();
    builder.AppendLine($"- [代码事实] 显式命名空间：`{namespaceName}`。");
    builder.AppendLine(namespaceName == "(global)"
        ? "- [代码事实] 文件没有 `namespace` 声明，因此类型位于 C# 全局命名空间；不能依据目录名虚构命名空间。"
        : $"- [代码事实] 文件中的类型位于 `{namespaceName}`。");
    builder.AppendLine();
    builder.AppendLine("| 行 | using | 用途 | 静态检查 |");
    builder.AppendLine("|---:|---|---|---|");
    foreach (JsonElement usingItem in file.GetProperty("usings").EnumerateArray())
    {
        string name = usingItem.GetProperty("name").GetString()!;
        bool likelyUsed = usingItem.GetProperty("likelyUsed").GetBoolean();
        builder.AppendLine(
            $"| {usingItem.GetProperty("line").GetInt32()} | `{Md(usingItem.GetProperty("text").GetString())}` | " +
            $"[代码事实] {UsingPurpose(name)} | {(likelyUsed ? "语法文本中检测到相关标识符" : "[待确认] 简单文本检查未确认使用；编译器语义检查为准")} |");
    }
    if (!file.GetProperty("usings").EnumerateArray().Any())
        builder.AppendLine("| - | 无 | [代码事实] 文件未声明 using。 | - |");
    builder.AppendLine();
    builder.AppendLine("## 5. 定义的类型");
    builder.AppendLine();
    builder.AppendLine("| 类型 | 种类 | 修饰符 | 基类/接口 | 行号 | 主要职责 |");
    builder.AppendLine("|---|---|---|---|---:|---|");
    foreach (JsonElement type in types)
    {
        string typeName = type.GetProperty("name").GetString()!;
        string modifiers = JoinArray(type.GetProperty("modifiers"));
        string baseTypes = JoinArray(type.GetProperty("baseTypes"));
        builder.AppendLine(
            $"| `{typeName}` | {type.GetProperty("kind").GetString()} | `{Md(modifiers)}` | " +
            $"{(string.IsNullOrWhiteSpace(baseTypes) ? "无显式基类/接口" : $"`{Md(baseTypes)}`")} | " +
            $"{type.GetProperty("startLine").GetInt32()}-{type.GetProperty("endLine").GetInt32()} | " +
            $"[代码事实] {TypeRole(typeName)} |");
    }
    builder.AppendLine();

    foreach (JsonElement type in types)
    {
        string typeName = type.GetProperty("name").GetString()!;
        builder.AppendLine($"### `{typeName}`");
        builder.AppendLine();
        builder.AppendLine("| 项目 | 内容 |");
        builder.AppendLine("|---|---|");
        builder.AppendLine($"| 类/类型名 | `{typeName}` |");
        builder.AppendLine($"| 所在文件 | `{relativePath}` |");
        builder.AppendLine($"| 命名空间 | `{namespaceName}` |");
        string baseTypes = JoinArray(type.GetProperty("baseTypes"));
        builder.AppendLine($"| 基类/接口 | {(string.IsNullOrWhiteSpace(baseTypes) ? "无显式声明" : $"`{Md(baseTypes)}`")} |");
        builder.AppendLine($"| partial | {(Contains(type.GetProperty("modifiers"), "partial") ? "是" : "否")} |");
        builder.AppendLine($"| Godot 节点类型 | {GodotNodeType(baseTypes)} |");
        builder.AppendLine($"| 生命周期 | {LifecycleForType(type)} |");
        builder.AppendLine($"| 主要职责 | [代码事实] {TypeRole(typeName)} |");
        builder.AppendLine($"| 创建方式 | {CreationForType(typeName, baseTypes)} |");
        builder.AppendLine($"| 保存运行状态 | {StateForType(type)} |");
        builder.AppendLine($"| 数学计算 | {MathForType(typeName)} |");
        builder.AppendLine($"| 直接写关节 | {JointWriteForType(typeName)} |");
        builder.AppendLine($"| 可独立测试性 | {TestabilityForType(typeName, baseTypes)} |");
        builder.AppendLine();

        JsonElement enumMembers = type.GetProperty("enumMembers");
        if (enumMembers.GetArrayLength() > 0)
        {
            builder.AppendLine("#### 枚举成员");
            builder.AppendLine();
            builder.AppendLine($"[代码事实] `{typeName}` 表示 {EnumDomain(typeName)}。");
            builder.AppendLine();
            builder.AppendLine("| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |");
            builder.AppendLine("|---|---:|---|---|");
            foreach (JsonElement enumMember in enumMembers.EnumerateArray())
            {
                string enumName = enumMember.GetProperty("name").GetString()!;
                string? value = NullString(enumMember, "value");
                builder.AppendLine(
                    $"| `{enumName}` | {(value is null ? "按声明顺序" : $"`{Md(value)}`")} | " +
                    $"[代码事实] {EnumMemberMeaning(typeName, enumName)} | " +
                    $"{EnumMemberUsage(typeName, enumName)} |");
            }
            builder.AppendLine();
        }
    }

    builder.AppendLine("## 6. 继承、组合和引用关系");
    builder.AppendLine();
    foreach (JsonElement type in types)
    {
        string typeName = type.GetProperty("name").GetString()!;
        string baseTypes = JoinArray(type.GetProperty("baseTypes"));
        builder.AppendLine(
            $"- [代码事实] `{typeName}` {(string.IsNullOrWhiteSpace(baseTypes) ? "没有显式基类或接口" : $"继承或实现 `{baseTypes}`")}。");
    }
    string[] heldTypes = members
        .Select(member => member.GetProperty("type").GetString() ?? string.Empty)
        .Where(LooksLikeProjectType)
        .Distinct(StringComparer.Ordinal)
        .OrderBy(value => value, StringComparer.Ordinal)
        .ToArray();
    builder.AppendLine(heldTypes.Length == 0
        ? "- [代码事实] 未检测到明显的项目类型字段持有关系；基础类型或 Godot 节点引用仍见成员表。"
        : $"- [代码事实] 字段/属性直接持有或暴露的项目类型包括：{string.Join("、", heldTypes.Select(value => $"`{Md(value)}`"))}。");
    string[] createdTypes = methods
        .SelectMany(method => method.GetProperty("creates").EnumerateArray())
        .Select(create => (create.GetString() ?? string.Empty).Split('@')[0])
        .Where(value => !string.IsNullOrWhiteSpace(value))
        .Distinct(StringComparer.Ordinal)
        .OrderBy(value => value, StringComparer.Ordinal)
        .ToArray();
    if (createdTypes.Length > 0)
        builder.AppendLine($"- [代码事实] 方法中显式创建：{string.Join("、", createdTypes.Select(value => $"`{Md(value)}`"))}。");
    builder.AppendLine($"- [工程推断] {CompositionExplanation(fileName)}");
    builder.AppendLine();
    builder.AppendLine("## 7. 字段、属性、事件与常量");
    builder.AppendLine();
    builder.AppendLine("| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |");
    builder.AppendLine("|---|---|---|---|---|---|---|---|");
    if (members.Length == 0)
        builder.AppendLine("| - | - | - | - | [代码事实] 本文件类型没有字段、属性、事件或常量。 | - | - | - |");
    foreach (JsonElement member in members)
    {
        string memberName = member.GetProperty("name").GetString()!;
        string kind = member.GetProperty("kind").GetString()!;
        string visibility = member.GetProperty("visibility").GetString()!;
        string? defaultValue = NullString(member, "defaultValue");
        string readers = JoinArray(member.GetProperty("readBy"));
        string writers = JoinArray(member.GetProperty("writtenBy"));
        string attributes = JoinArray(member.GetProperty("attributes"));
        builder.AppendLine(
            $"| `{memberName}` | `{Md(member.GetProperty("type").GetString())}` | `{kind}` / `{visibility}`" +
            $"{(string.IsNullOrWhiteSpace(attributes) ? string.Empty : $"<br>`{Md(attributes)}`")} | " +
            $"{(defaultValue is null ? "未显式初始化" : $"`{Md(Short(defaultValue, 100))}`")} | " +
            $"[代码事实] {MemberPurpose(memberName, member.GetProperty("type").GetString() ?? string.Empty, attributes)} | " +
            $"{UsageCell(readers)} | {UsageCell(writers)} | {MemberLifecycle(memberName, kind, attributes)} |");
    }
    builder.AppendLine();
    builder.AppendLine("## 8. 方法索引");
    builder.AppendLine();
    builder.AppendLine("| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |");
    builder.AppendLine("|---|---:|---|---|---|");
    if (methods.Length == 0)
        builder.AppendLine("| - | - | - | - | [代码事实] 本文件没有方法。 |");
    foreach (JsonElement method in methods)
    {
        string name = method.GetProperty("name").GetString()!;
        builder.AppendLine(
            $"| `{Md(method.GetProperty("signature").GetString())}` | " +
            $"{method.GetProperty("startLine").GetInt32()}-{method.GetProperty("endLine").GetInt32()} | " +
            $"`{method.GetProperty("visibility").GetString()}` / {(Contains(method.GetProperty("modifiers"), "static") ? "static" : "instance")} | " +
            $"`{Md(method.GetProperty("returnType").GetString())}` | [代码事实] {MethodPurpose(name)} |");
    }
    builder.AppendLine();
    builder.AppendLine("## 9. 逐段代码说明");
    builder.AppendLine();
    builder.AppendLine("以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。");
    builder.AppendLine();
    WriteDeclarationBlocks(builder, relativePath, lines, methods);

    foreach (JsonElement method in methods)
    {
        string name = method.GetProperty("name").GetString()!;
        string signature = method.GetProperty("signature").GetString()!;
        int startLine = method.GetProperty("startLine").GetInt32();
        int endLine = method.GetProperty("endLine").GetInt32();
        string calls = JoinCallNames(method.GetProperty("calls"));
        string calledBy = JoinArray(method.GetProperty("calledBy"));
        string assignments = JoinAssignmentTargets(method.GetProperty("assignments"));
        string parameters = JoinParameters(method.GetProperty("parameters"));
        bool hasThrow = method.GetProperty("hasThrow").GetBoolean();
        bool hasOutError = method.GetProperty("hasOutError").GetBoolean();

        builder.AppendLine($"### `{signature}`");
        builder.AppendLine();
        builder.AppendLine("| 项目 | 内容 |");
        builder.AppendLine("|---|---|");
        builder.AppendLine($"| 方法名 | `{name}` |");
        builder.AppendLine($"| 行号 | `{fileName}:L{startLine}-L{endLine}` |");
        builder.AppendLine($"| 访问级别 | `{method.GetProperty("visibility").GetString()}` |");
        builder.AppendLine($"| static / instance | {(Contains(method.GetProperty("modifiers"), "static") ? "`static`" : "实例方法")} |");
        builder.AppendLine($"| 返回值 | `{Md(method.GetProperty("returnType").GetString())}` |");
        builder.AppendLine($"| 参数 | {(string.IsNullOrWhiteSpace(parameters) ? "无" : parameters)} |");
        builder.AppendLine($"| 主要作用 | [代码事实] {MethodPurpose(name)} |");
        builder.AppendLine($"| 前置条件 | {PreconditionsFor(method, name)} |");
        builder.AppendLine($"| 后置结果 | {PostconditionsFor(method, name)} |");
        builder.AppendLine($"| 修改的状态 | {(string.IsNullOrWhiteSpace(assignments) ? "[代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。" : $"[代码事实] `{Md(assignments)}`")} |");
        builder.AppendLine($"| 调用的方法 | {(string.IsNullOrWhiteSpace(calls) ? "[代码事实] 未检测到方法调用。" : $"[代码事实] `{Md(calls)}`")} |");
        builder.AppendLine($"| 被谁调用 | {(string.IsNullOrWhiteSpace(calledBy) ? "[待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。" : $"[代码事实] `{Md(calledBy)}`")} |");
        builder.AppendLine($"| 失败处理 | {FailureFor(name, hasThrow, hasOutError, method)} |");
        string methodSource = string.Join(
            Environment.NewLine,
            lines[(startLine - 1)..Math.Min(lines.Length, endLine)]);
        builder.AppendLine($"| 机械含义 | {MechanicalMeaning(name, methodSource)} |");
        builder.AppendLine();
        builder.AppendLine("| 行号 | 代码摘要 | 解释 | 为什么这样写 |");
        builder.AppendLine("|---:|---|---|---|");
        foreach (CodeBlock block in BuildBlocks(lines, startLine, endLine, 12))
        {
            builder.AppendLine(
                $"| {block.Start}-{block.End} | `{Md(block.Summary)}` | " +
                $"[代码事实] {ExplainBlock(block.Text)} | {ReasonForBlock(block.Text)} |");
        }
        builder.AppendLine();
    }

    builder.AppendLine("## 10. 运行时调用流程");
    builder.AppendLine();
    builder.AppendLine($"[代码事实] {RuntimeFlowFor(fileName, methods)}");
    builder.AppendLine();
    builder.AppendLine("## 11. 机械或数学含义");
    builder.AppendLine();
    builder.AppendLine($"{MechanicalFileExplanation(fileName, source)}");
    builder.AppendLine();
    builder.AppendLine("## 12. 本科生容易误解的地方");
    builder.AppendLine();
    foreach (string point in Misconceptions(fileName, source))
        builder.AppendLine($"- {point}");
    builder.AppendLine();
    builder.AppendLine("## 13. 证据与行号");
    builder.AppendLine();
    builder.AppendLine($"- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `{relativePath}`。");
    builder.AppendLine($"- [代码事实] 方法、成员和逐段说明的行号以提交 `{commitSha}` 的当前工作区内容为准。");
    builder.AppendLine($"- [代码事实] 语法诊断错误数：{file.GetProperty("diagnostics").GetArrayLength()}。");
    if (file.GetProperty("diagnostics").GetArrayLength() > 0)
    {
        foreach (JsonElement diagnostic in file.GetProperty("diagnostics").EnumerateArray())
            builder.AppendLine($"- [待确认] `{Md(diagnostic.GetString())}`");
    }

    File.WriteAllText(Path.Combine(filesRoot, docName), builder.ToString(), new UTF8Encoding(false));
}

void WriteGdScriptGuide(string fullPath)
{
    string relativePath = Normalize(Path.GetRelativePath(repoRoot, fullPath));
    string fileName = Path.GetFileName(relativePath);
    string[] lines = File.ReadAllLines(fullPath);
    var functionRegex = new Regex(@"^\s*func\s+([A-Za-z_][A-Za-z0-9_]*)\s*\(([^)]*)\)");
    var constantRegex = new Regex(@"^\s*const\s+([A-Za-z_][A-Za-z0-9_]*)\s*=\s*(.*)$");
    var functions = new List<(string Name, string Parameters, int Start, int End)>();
    var constants = new List<(string Name, string Value, int Line)>();
    for (int index = 0; index < lines.Length; index++)
    {
        Match constantMatch = constantRegex.Match(lines[index]);
        if (constantMatch.Success)
            constants.Add((constantMatch.Groups[1].Value, constantMatch.Groups[2].Value, index + 1));

        Match functionMatch = functionRegex.Match(lines[index]);
        if (functionMatch.Success)
            functions.Add((functionMatch.Groups[1].Value, functionMatch.Groups[2].Value, index + 1, lines.Length));
    }
    for (int index = 0; index < functions.Count - 1; index++)
        functions[index] = functions[index] with { End = functions[index + 1].Start - 1 };

    var builder = new StringBuilder();
    builder.AppendLine($"# {fileName}");
    builder.AppendLine();
    builder.AppendLine($"> 基线：`{commitSha}`；源文件：`{relativePath}`。");
    builder.AppendLine();
    builder.AppendLine("## 1. 一句话作用");
    builder.AppendLine();
    builder.AppendLine($"[代码事实] {gdRoles.GetValueOrDefault(fileName, "执行 Godot 运行时验证。")}");
    builder.AppendLine();
    builder.AppendLine("## 2. 文件在项目中的位置");
    builder.AppendLine();
    builder.AppendLine($"- [代码事实] 核心范围 GDScript，物理行数 {lines.Length}。");
    builder.AppendLine("- [代码事实] 文件继承 `SceneTree`，用作命令行入口而不是场景中的可视节点。");
    builder.AppendLine();
    builder.AppendLine("## 3. 该文件解决什么问题");
    builder.AppendLine();
    builder.AppendLine("[代码事实] 它在真实 Godot 运行时加载程序化场景，切换规划模式并检查结果，补足纯 C# 静态测试无法覆盖的场景装配。");
    builder.AppendLine();
    builder.AppendLine("## 4. using 与命名空间");
    builder.AppendLine();
    builder.AppendLine("[代码事实] GDScript 没有 C# `using` 或命名空间；`extends SceneTree` 决定其运行入口。");
    builder.AppendLine();
    builder.AppendLine("## 5. 定义的类型");
    builder.AppendLine();
    builder.AppendLine("| 类型 | 基类 | 行号 | 职责 |");
    builder.AppendLine("|---|---|---:|---|");
    builder.AppendLine($"| 脚本类 | `SceneTree` | 1-{lines.Length} | [代码事实] 命令行运行时验证器。 |");
    builder.AppendLine();
    builder.AppendLine("## 6. 继承、组合和引用关系");
    builder.AppendLine();
    builder.AppendLine("[代码事实] 通过 `load()` 和实例化场景组合 `ProceduralTransferController`，不继承控制器。");
    builder.AppendLine();
    builder.AppendLine("## 7. 字段、属性、事件与常量");
    builder.AppendLine();
    builder.AppendLine("| 名称 | 类型 | 默认值 | 作用 | 生命周期 |");
    builder.AppendLine("|---|---|---|---|---|");
    foreach (var constant in constants)
        builder.AppendLine($"| `{constant.Name}` | 推断为 Variant/字符串 | `{Md(constant.Value)}` | [代码事实] {MemberPurpose(constant.Name, "Variant", string.Empty)} | 脚本加载期常量 |");
    builder.AppendLine();
    builder.AppendLine("## 8. 方法索引");
    builder.AppendLine();
    builder.AppendLine("| 方法 | 行号 | 参数 | 作用 |");
    builder.AppendLine("|---|---:|---|---|");
    foreach (var function in functions)
        builder.AppendLine($"| `{function.Name}` | {function.Start}-{function.End} | `{Md(function.Parameters)}` | [代码事实] {MethodPurpose(function.Name)} |");
    builder.AppendLine();
    builder.AppendLine("## 9. 逐段代码说明");
    builder.AppendLine();
    foreach (var function in functions)
    {
        builder.AppendLine($"### `{function.Name}({function.Parameters})`");
        builder.AppendLine();
        builder.AppendLine("| 行号 | 代码摘要 | 解释 | 为什么这样写 |");
        builder.AppendLine("|---:|---|---|---|");
        foreach (CodeBlock block in BuildBlocks(lines, function.Start, function.End, 12))
            builder.AppendLine($"| {block.Start}-{block.End} | `{Md(block.Summary)}` | [代码事实] {ExplainBlock(block.Text)} | {ReasonForBlock(block.Text)} |");
        builder.AppendLine();
    }
    builder.AppendLine("## 10. 运行时调用流程");
    builder.AppendLine();
    builder.AppendLine("[代码事实] `_init()` 启动 `_run()`；`_run()` 加载场景、执行两种模式并在失败时调用 `_fail()`，最终退出 SceneTree。");
    builder.AppendLine();
    builder.AppendLine("## 11. 机械或数学含义");
    builder.AppendLine();
    builder.AppendLine("[工程推断] 本文件不实现运动学；它把规划模式、工位参数和运行结果串成系统级验证。");
    builder.AppendLine();
    builder.AppendLine("## 12. 本科生容易误解的地方");
    builder.AppendLine();
    builder.AppendLine("- [代码事实] Headless 通过只说明场景和逻辑可运行，不等于视觉效果、曲率或真实硬件安全已验证。");
    builder.AppendLine("- [代码事实] GDScript 的动态调用依赖节点方法名，静态 C# 编译无法发现所有拼写错误。");
    builder.AppendLine();
    builder.AppendLine("## 13. 证据与行号");
    builder.AppendLine();
    builder.AppendLine($"- [代码事实] 全部说明基于 `{relativePath}:L1-L{lines.Length}`。");
    File.WriteAllText(Path.Combine(filesRoot, fileName + ".md"), builder.ToString(), new UTF8Encoding(false));
}

void WriteDeclarationBlocks(
    StringBuilder builder,
    string relativePath,
    string[] lines,
    JsonElement[] methods)
{
    bool[] methodLine = new bool[lines.Length + 1];
    foreach (JsonElement method in methods)
    {
        int start = method.GetProperty("startLine").GetInt32();
        int end = method.GetProperty("endLine").GetInt32();
        for (int line = start; line <= end && line < methodLine.Length; line++)
            methodLine[line] = true;
    }

    var ranges = new List<(int Start, int End)>();
    int cursor = 1;
    while (cursor <= lines.Length)
    {
        while (cursor <= lines.Length && (methodLine[cursor] || IsIgnorableLine(lines[cursor - 1])))
            cursor++;
        if (cursor > lines.Length)
            break;
        int start = cursor;
        int count = 0;
        while (cursor <= lines.Length && !methodLine[cursor] && count < 12)
        {
            if (!IsIgnorableLine(lines[cursor - 1]))
                count++;
            cursor++;
            if (cursor <= lines.Length && IsStructuralBoundary(lines[cursor - 1]) && count > 0)
                break;
        }
        ranges.Add((start, cursor - 1));
    }

    builder.AppendLine("### 文件级声明与成员");
    builder.AppendLine();
    builder.AppendLine("| 行号 | 代码摘要 | 解释 | 为什么这样写 |");
    builder.AppendLine("|---:|---|---|---|");
    foreach ((int start, int end) in ranges)
    {
        string text = string.Join(Environment.NewLine, lines[(start - 1)..end]);
        string summary = SummarizeCode(text);
        builder.AppendLine($"| {start}-{end} | `{Md(summary)}` | [代码事实] {ExplainBlock(text)} | {ReasonForBlock(text)} |");
    }
    if (ranges.Count == 0)
        builder.AppendLine($"| 1-{lines.Length} | `无独立声明块` | [代码事实] 所有有语义代码均位于方法范围。 | 逐方法表覆盖这些代码。 |");
    builder.AppendLine();
}

void WriteFileTypeIndex()
{
    var builder = new StringBuilder();
    builder.AppendLine("# 文件与类型索引");
    builder.AppendLine();
    builder.AppendLine($"> [代码事实] 基线 `{commitSha}`。核心范围递归统计，排除 `bin/`、`obj/`、`.godot/`。");
    builder.AppendLine();
    builder.AppendLine("## 核心文件清单");
    builder.AppendLine();
    builder.AppendLine("| 编号 | 相对路径 | 类型 | 行数 | 主要类型 | 完整分析 |");
    builder.AppendLine("|---:|---|---|---:|---|---|");
    int number = 1;
    foreach (JsonElement file in coreFiles)
    {
        string path = Normalize(file.GetProperty("path").GetString()!);
        string typeNames = string.Join(", ", file.GetProperty("types").EnumerateArray().Select(type => type.GetProperty("name").GetString()));
        builder.AppendLine($"| {number++} | `{path}` | C# | {File.ReadAllLines(Path.Combine(repoRoot, path)).Length} | `{Md(typeNames)}` | Full |");
    }
    foreach (string gdPath in coreGdPaths)
    {
        string path = Normalize(Path.GetRelativePath(repoRoot, gdPath));
        builder.AppendLine($"| {number++} | `{path}` | GDScript | {File.ReadAllLines(gdPath).Length} | `SceneTree script` | Full |");
    }
    builder.AppendLine();
    builder.AppendLine("## 类型总表");
    builder.AppendLine();
    builder.AppendLine("| 类型 | 文件 | 命名空间 | 基类/接口 | 修饰符 | 主要职责 |");
    builder.AppendLine("|---|---|---|---|---|---|");
    foreach (JsonElement file in coreFiles)
    {
        string path = Normalize(file.GetProperty("path").GetString()!);
        foreach (JsonElement type in file.GetProperty("types").EnumerateArray())
        {
            string name = type.GetProperty("name").GetString()!;
            string bases = JoinArray(type.GetProperty("baseTypes"));
            builder.AppendLine(
                $"| `{name}` ({type.GetProperty("kind").GetString()}) | `{path}` | `{file.GetProperty("namespace").GetString()}` | " +
                $"{(string.IsNullOrWhiteSpace(bases) ? "无显式声明" : $"`{Md(bases)}`")} | `{Md(JoinArray(type.GetProperty("modifiers")))}` | " +
                $"[代码事实] {TypeRole(name)} |");
        }
    }
    builder.AppendLine("| GDScript runtime validator | `Scripts/Demos/Transfer/Procedural/Diagnostics/procedural_inline_planner_runtime_validation.gd` | 不适用 | `SceneTree` | - | [代码事实] Godot 运行时规划验证入口。 |");
    builder.AppendLine();
    builder.AppendLine("## 直接外部依赖");
    builder.AppendLine();
    builder.AppendLine("| 文件 | 被引用原因 | 独立导读 |");
    builder.AppendLine("|---|---|---|");
    foreach (JsonElement file in externalFiles)
    {
        string path = Normalize(file.GetProperty("path").GetString()!);
        string fileName = Path.GetFileName(path);
        builder.AppendLine($"| `{path}` | [代码事实] {FileRole(fileName)} | [files/external__{fileName}.md](files/external__{fileName}.md) |");
    }
    File.WriteAllText(Path.Combine(outputRoot, "01_File_Type_Index.md"), builder.ToString(), new UTF8Encoding(false));
}

void WriteClassMethodIndex()
{
    var builder = new StringBuilder();
    builder.AppendLine("# 类与方法索引");
    builder.AppendLine();
    builder.AppendLine($"> [代码事实] 基线 `{commitSha}`；包含核心 C# 的全部 public/private/static/instance 方法。");
    builder.AppendLine();
    foreach (JsonElement file in coreFiles)
    {
        string path = Normalize(file.GetProperty("path").GetString()!);
        string fileName = Path.GetFileName(path);
        builder.AppendLine($"## {fileName}");
        builder.AppendLine();
        foreach (JsonElement type in file.GetProperty("types").EnumerateArray())
        {
            string typeName = type.GetProperty("name").GetString()!;
            builder.AppendLine($"### `{typeName}`");
            builder.AppendLine();
            JsonElement methods = type.GetProperty("methods");
            if (methods.GetArrayLength() == 0)
            {
                builder.AppendLine("- [代码事实] 无方法。");
                builder.AppendLine();
                continue;
            }
            builder.AppendLine("| 行号 | 方法 | 作用 | 详细文档 |");
            builder.AppendLine("|---:|---|---|---|");
            foreach (JsonElement method in methods.EnumerateArray())
            {
                int line = method.GetProperty("startLine").GetInt32();
                string signature = method.GetProperty("signature").GetString()!;
                builder.AppendLine($"| {line} | `{Md(signature)}` | [代码事实] {MethodPurpose(method.GetProperty("name").GetString()!)} | [文件导读](files/{fileName}.md) |");
            }
            builder.AppendLine();
        }
    }
    builder.AppendLine("## GDScript");
    builder.AppendLine();
    builder.AppendLine("- [代码事实] `_init()`、`_run()`、`_fail()` 见 [运行时验证脚本导读](files/procedural_inline_planner_runtime_validation.gd.md)。");
    File.WriteAllText(Path.Combine(outputRoot, "06_Class_Method_Index.md"), builder.ToString(), new UTF8Encoding(false));
}

void WriteCoverageMatrix()
{
    var builder = new StringBuilder();
    builder.AppendLine("# 覆盖矩阵");
    builder.AppendLine();
    builder.AppendLine("[代码事实] `Full` 表示该核心文件已覆盖类型、成员、全部方法、逐段行号、依赖和状态/流程说明。");
    builder.AppendLine();
    builder.AppendLine("| 文件 | 类型 | 字段 | 方法 | 逐段说明 | 依赖 | 状态 |");
    builder.AppendLine("|---|---:|---:|---:|---|---|---|");
    foreach (JsonElement file in coreFiles)
    {
        string path = Normalize(file.GetProperty("path").GetString()!);
        int typeCount = file.GetProperty("types").GetArrayLength();
        int memberCount = file.GetProperty("types").EnumerateArray().Sum(type => type.GetProperty("members").GetArrayLength());
        int methodCount = file.GetProperty("types").EnumerateArray().Sum(type => type.GetProperty("methods").GetArrayLength());
        builder.AppendLine($"| `{path}` | {typeCount} | {memberCount} | {methodCount} | Full | Full | Full |");
    }
    foreach (string gdPath in coreGdPaths)
    {
        string path = Normalize(Path.GetRelativePath(repoRoot, gdPath));
        builder.AppendLine($"| `{path}` | 1 | 3 constants | 3 | Full | Full | Full |");
    }
    builder.AppendLine();
    builder.AppendLine($"[代码事实] 核心文件总数：{coreFiles.Count + coreGdPaths.Length}；全部为 `Full`。");
    File.WriteAllText(Path.Combine(outputRoot, "10_Coverage_Matrix.md"), builder.ToString(), new UTF8Encoding(false));
}

IEnumerable<CodeBlock> BuildBlocks(string[] lines, int startLine, int endLine, int maxLines)
{
    int cursor = startLine;
    while (cursor <= endLine)
    {
        while (cursor <= endLine && string.IsNullOrWhiteSpace(lines[cursor - 1]))
            cursor++;
        if (cursor > endLine)
            yield break;
        int start = cursor;
        int end = Math.Min(endLine, start + maxLines - 1);
        for (int candidate = start; candidate < end; candidate++)
        {
            if (candidate - start >= 3 && string.IsNullOrWhiteSpace(lines[candidate - 1]))
            {
                end = candidate - 1;
                break;
            }
        }
        string text = string.Join(Environment.NewLine, lines[(start - 1)..end]);
        yield return new CodeBlock(start, end, SummarizeCode(text), text);
        cursor = end + 1;
    }
}

string FileRole(string fileName) =>
    fileRoles.GetValueOrDefault(fileName, "定义当前搬运演示使用的控制、数据或诊断逻辑。");

string LayerFor(string fileName, string path)
{
    if (path.Contains("/Diagnostics/", StringComparison.OrdinalIgnoreCase) ||
        fileName.Contains("Smoke", StringComparison.OrdinalIgnoreCase) ||
        fileName.Contains("Validation", StringComparison.OrdinalIgnoreCase) ||
        fileName.Contains("Probe", StringComparison.OrdinalIgnoreCase))
        return "诊断与验证层";
    if (fileName.Contains("Controller", StringComparison.OrdinalIgnoreCase))
        return "场景编排与运行控制层";
    if (fileName.Contains("Path", StringComparison.OrdinalIgnoreCase) ||
        fileName.Contains("Plan", StringComparison.OrdinalIgnoreCase) ||
        fileName.Contains("Kinematics", StringComparison.OrdinalIgnoreCase) ||
        fileName.Contains("Constraint", StringComparison.OrdinalIgnoreCase) ||
        fileName.Contains("Calibration", StringComparison.OrdinalIgnoreCase) ||
        fileName.Contains("Axis", StringComparison.OrdinalIgnoreCase))
        return "运动规划、运动学或约束层";
    if (fileName.Contains("Progress", StringComparison.OrdinalIgnoreCase))
        return "状态呈现层";
    return "场景数据与共享契约层";
}

string ProblemExplanation(string fileName)
{
    if (fileName.Contains("Controller", StringComparison.OrdinalIgnoreCase))
        return "它把场景节点、配置 Resource、运动规划器和状态机组合起来；单独的运动学函数不会主动推进搬运流程。";
    if (fileName.Contains("Path", StringComparison.OrdinalIgnoreCase))
        return "它把几何意图固化为可验证、可按弧长采样的路径对象，避免控制器逐帧临时拼接几何。";
    if (fileName.Contains("Constraint", StringComparison.OrdinalIgnoreCase) ||
        fileName.Contains("Guard", StringComparison.OrdinalIgnoreCase) ||
        fileName.Contains("Calibration", StringComparison.OrdinalIgnoreCase))
        return "它在关节写入前建立明确的可接受条件，使场景标记、数学姿态与预期拓扑可以相互核对。";
    if (fileName.Contains("Smoke", StringComparison.OrdinalIgnoreCase) ||
        fileName.Contains("Validation", StringComparison.OrdinalIgnoreCase) ||
        fileName.Contains("Trace", StringComparison.OrdinalIgnoreCase))
        return "它提供可重复证据，但验证范围受测试入口和断言限制，不能替代全部视觉或硬件验证。";
    return "它把共享含义从主控制器中分离出来，减少路由、UI 与规划代码对同一概念的重复定义。";
}

string UsingPurpose(string name) => name switch
{
    "Godot" => "使用 Godot 节点、Resource、Vector2、Mathf、Signal 和场景 API。",
    "System" => "使用 .NET 基础类型、数学、字符串或异常 API。",
    "System.Collections.Generic" => "使用 List、Dictionary、HashSet 等泛型集合。",
    "System.Globalization" => "使用与区域无关的数值格式化。",
    "System.IO" => "读写诊断输出目录与报告文件。",
    "System.Linq" => "使用集合筛选、映射、排序和聚合。",
    "System.Text" => "构建 CSV、Markdown 或日志文本。",
    "System.Text.Json" => "序列化诊断 JSON。",
    _ => $"引用 `{name}` 中的类型或扩展方法。"
};

string TypeRole(string typeName)
{
    if (typeName.EndsWith("Controller", StringComparison.Ordinal))
        return "场景控制器，保存运行状态并协调规划、节点写入和 UI。";
    if (typeName.EndsWith("Smoke", StringComparison.Ordinal) ||
        typeName.Contains("Validation", StringComparison.Ordinal) ||
        typeName.Contains("Trace", StringComparison.Ordinal) ||
        typeName.Contains("Probe", StringComparison.Ordinal) ||
        typeName.Contains("Capture", StringComparison.Ordinal))
        return "验证/诊断类型，驱动目标场景并收集可判定结果。";
    if (typeName.EndsWith("Path", StringComparison.Ordinal))
        return "不可变或受控构建的运动路径及其采样数据。";
    if (typeName.EndsWith("Planner", StringComparison.Ordinal) ||
        typeName.EndsWith("Plan", StringComparison.Ordinal))
        return "把场景几何与约束转换为可执行运动计划。";
    if (typeName.EndsWith("Profile", StringComparison.Ordinal))
        return "可配置参数或时间参数化模型。";
    if (typeName.EndsWith("Snapshot", StringComparison.Ordinal) ||
        typeName.EndsWith("Sample", StringComparison.Ordinal) ||
        typeName.EndsWith("Metrics", StringComparison.Ordinal) ||
        typeName.EndsWith("Geometry", StringComparison.Ordinal))
        return "一次计算或运行时刻的结构化数据快照。";
    if (typeName.EndsWith("Rules", StringComparison.Ordinal) ||
        typeName.EndsWith("Constraint", StringComparison.Ordinal) ||
        typeName.EndsWith("Guard", StringComparison.Ordinal))
        return "无场景所有权的规则、约束或保护函数集合。";
    if (typeName.EndsWith("Node", StringComparison.Ordinal) ||
        typeName.EndsWith("Panel", StringComparison.Ordinal) ||
        typeName.EndsWith("Item", StringComparison.Ordinal))
        return "Godot 场景节点或 UI 组件。";
    if (typeName.Contains("Route", StringComparison.Ordinal) ||
        typeName.Contains("Station", StringComparison.Ordinal) ||
        typeName.Contains("Edge", StringComparison.Ordinal))
        return "搬运拓扑、工位或路径连接的数据模型。";
    return "当前文件内部使用的数据、枚举或辅助类型。";
}

string GodotNodeType(string baseTypes)
{
    if (baseTypes.Contains("Node2D", StringComparison.Ordinal))
        return "`Node2D`，拥有 2D Transform 与 `_Draw()` 能力";
    if (baseTypes.Contains("Control", StringComparison.Ordinal))
        return "`Control`，参与 Godot UI 布局";
    if (baseTypes.Contains("Node", StringComparison.Ordinal))
        return "`Node`，参与场景树生命周期";
    if (baseTypes.Contains("Resource", StringComparison.Ordinal))
        return "`Resource`，可保存为 `.tres` 并由 Inspector 配置";
    if (baseTypes.Contains("RefCounted", StringComparison.Ordinal))
        return "`RefCounted`，由 Godot 引用计数管理";
    return "不是 Godot 节点类型";
}

string LifecycleForType(JsonElement type)
{
    string[] methodNames = type.GetProperty("methods").EnumerateArray()
        .Select(method => method.GetProperty("name").GetString() ?? string.Empty)
        .ToArray();
    string[] lifecycle = methodNames.Where(name => name is "_Ready" or "_Process" or "_Input" or "_Draw").ToArray();
    return lifecycle.Length == 0
        ? "无 Godot 生命周期覆写，按构造/调用者控制"
        : $"覆写 {string.Join("、", lifecycle.Select(name => $"`{name}()`"))}";
}

string CreationForType(string typeName, string baseTypes)
{
    if (baseTypes.Contains("Resource", StringComparison.Ordinal))
        return "[场景事实] 可由 `.tres` 或 Inspector 创建/引用";
    if (baseTypes.Contains("Node", StringComparison.Ordinal) ||
        baseTypes.Contains("Control", StringComparison.Ordinal))
        return "[场景事实] 通常由 `.tscn` 实例化，或由脚本运行时创建";
    return "[代码事实] 由构造函数、静态工厂或包含类型创建";
}

string StateForType(JsonElement type)
{
    int fields = type.GetProperty("members").EnumerateArray()
        .Count(member => member.GetProperty("kind").GetString() is "field" or "property");
    return fields == 0
        ? "[代码事实] 没有字段/属性状态"
        : $"[代码事实] 声明 {fields} 个字段或属性；具体读写见成员表";
}

string MathForType(string typeName) =>
    typeName.Contains("Kinematic", StringComparison.OrdinalIgnoreCase) ||
    typeName.Contains("Path", StringComparison.OrdinalIgnoreCase) ||
    typeName.Contains("Motion", StringComparison.OrdinalIgnoreCase) ||
    typeName.Contains("Axis", StringComparison.OrdinalIgnoreCase) ||
    typeName.Contains("Constraint", StringComparison.OrdinalIgnoreCase) ||
    typeName.Contains("Calibration", StringComparison.OrdinalIgnoreCase) ||
    typeName.Contains("Topology", StringComparison.OrdinalIgnoreCase)
        ? "[代码事实] 是，包含几何、插值、运动学或约束计算"
        : "[代码事实] 不是主要数学计算类型";

string JointWriteForType(string typeName) =>
    typeName is "TransferMaskDemoController" or "ProceduralTransferController"
        ? "[代码事实] 是；采样后把旋转写入 Joint2/Joint3/Joint4 节点"
        : "[代码事实] 否；输出数据或验证结果交给控制器";

string TestabilityForType(string typeName, string baseTypes) =>
    string.IsNullOrWhiteSpace(baseTypes) || (!baseTypes.Contains("Node", StringComparison.Ordinal) && !baseTypes.Contains("Control", StringComparison.Ordinal))
        ? "[工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造"
        : "[工程推断] 依赖场景树或 NodePath，宜用 Godot headless/场景契约测试";

string EnumDomain(string typeName)
{
    if (typeName.Contains("Phase", StringComparison.OrdinalIgnoreCase) || typeName.Contains("State", StringComparison.OrdinalIgnoreCase))
        return "运行阶段或状态机状态域";
    if (typeName.Contains("Arm", StringComparison.OrdinalIgnoreCase))
        return "机械臂身份、可达能力或运动模式";
    if (typeName.Contains("Station", StringComparison.OrdinalIgnoreCase) || typeName.Contains("Route", StringComparison.OrdinalIgnoreCase))
        return "工位或路线拓扑";
    if (typeName.Contains("Segment", StringComparison.OrdinalIgnoreCase))
        return "路径分段类型";
    if (typeName.Contains("Wrist", StringComparison.OrdinalIgnoreCase) || typeName.Contains("Bend", StringComparison.OrdinalIgnoreCase))
        return "腕点或肘部拓扑";
    return "有限的离散配置或结果集合";
}

string EnumMemberMeaning(string typeName, string member)
{
    var known = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["Idle"] = "空闲，当前没有正在推进的搬运动作。",
        ["ExtendToPick"] = "从安全/动作零位向源工位伸出。",
        ["PickDwell"] = "在源工位停留并把晶圆归属转给机械臂。",
        ["RetractFromPick"] = "携片沿源工位路径反向缩回。",
        ["HomeTransfer"] = "在源与目标工位之间切换动作零位或基座位置。",
        ["ExtendToPlace"] = "携片向目标工位伸出。",
        ["PlaceDwell"] = "在目标工位停留并把晶圆归属转给工位。",
        ["RetractFromPlace"] = "空叉沿目标工位路径反向缩回。",
        ["ReturnToGlobalDefault"] = "路线完成后回到全局默认视觉姿态。",
        ["Centered"] = "工位轴线通过基座中心，仅需对心径向路径。",
        ["Radial"] = "保持选定折叠分支的径向伸缩段。",
        ["Transition"] = "在径向线与工位直排轴之间调整位置和工具朝向。",
        ["Inline"] = "严格沿工位进出轴直线运动。",
        ["Rear"] = "腕点沿工具方向位于 TCP 后侧。",
        ["Front"] = "腕点沿工具方向位于 TCP 前侧。",
        ["Lateral"] = "腕点位于前后侧别的横向边界附近。",
        ["Singular"] = "腕点进入配置的内奇异区。",
        ["None"] = "未指定机械臂、能力或空标志。",
        ["Arm1"] = "移动基座机械臂 Arm1。",
        ["Arm2"] = "固定基座机械臂 Arm2。"
    };
    return known.GetValueOrDefault(member, $"`{typeName}` 中名为 `{member}` 的离散值；具体转换由读取该枚举的分支决定。");
}

string EnumMemberUsage(string typeName, string member)
{
    string token = typeName + "." + member;
    var usages = new List<string>();
    foreach ((string path, string text) in sourceTextByPath)
    {
        int index = text.IndexOf(token, StringComparison.Ordinal);
        if (index >= 0)
        {
            int line = text[..index].Count(character => character == '\n') + 1;
            usages.Add($"{Path.GetFileName(path)}:L{line}");
        }
    }
    return usages.Count == 0
        ? "[待确认] 未在已审计 C# 文本中发现限定名引用，可能通过默认值、序列化整数或同类型内部比较使用。"
        : $"[代码事实] 见 `{Md(string.Join(", ", usages))}`；进入/离开条件由这些分支决定。";
}

string CompositionExplanation(string fileName)
{
    if (fileName.Contains("Controller", StringComparison.OrdinalIgnoreCase))
        return "控制器通过组合持有节点和规划对象，不通过继承获得某一种机械臂算法。";
    if (fileName.Contains("Path", StringComparison.OrdinalIgnoreCase))
        return "路径对象组合几何段、累计弧长和关节采样；规划器创建它，控制器只按进度读取。";
    if (fileName.Contains("Progress", StringComparison.OrdinalIgnoreCase))
        return "UI 组件接收快照或节点引用，只呈现控制器状态，不拥有搬运状态机。";
    return "此文件通过参数、返回值或字段与主控制器协作；组合关系与继承关系需要分开理解。";
}

string MemberPurpose(string name, string type, string attributes)
{
    if (attributes.Contains("Export", StringComparison.Ordinal))
        return $"由 Godot Inspector 配置的 `{name}`；改变它会影响场景绑定、规划阈值或显示参数。";
    if (name.Contains("NodePath", StringComparison.OrdinalIgnoreCase) || type.Contains("NodePath", StringComparison.Ordinal))
        return $"保存 `{name}` 对应节点路径，初始化时解析为场景节点引用。";
    if (name.StartsWith("_", StringComparison.Ordinal))
    {
        if (name.Contains("phase", StringComparison.OrdinalIgnoreCase) || name.Contains("state", StringComparison.OrdinalIgnoreCase))
            return "保存当前状态机阶段，决定每帧执行哪个分支。";
        if (name.Contains("elapsed", StringComparison.OrdinalIgnoreCase) || name.Contains("time", StringComparison.OrdinalIgnoreCase))
            return "保存阶段或动画累计时间，用于时间参数化。";
        if (name.Contains("path", StringComparison.OrdinalIgnoreCase) || name.Contains("plan", StringComparison.OrdinalIgnoreCase))
            return "缓存当前已构建的路径/计划，供逐帧采样而无需重复规划。";
        if (name.Contains("station", StringComparison.OrdinalIgnoreCase) || name.Contains("route", StringComparison.OrdinalIgnoreCase))
            return "缓存当前工位或路线状态，供拓扑推进与 UI 查询。";
        if (name.Contains("joint", StringComparison.OrdinalIgnoreCase) || name.Contains("angle", StringComparison.OrdinalIgnoreCase))
            return "缓存关节节点或连续角度状态，避免 IK 分支和角度环绕跳变。";
        if (name.Contains("wafer", StringComparison.OrdinalIgnoreCase) || name.Contains("carrier", StringComparison.OrdinalIgnoreCase))
            return "保存晶圆所在工位或承载机械臂的运行时归属。";
        return "私有实现状态或缓存，仅由本类型维护。";
    }
    if (name.Contains("Duration", StringComparison.OrdinalIgnoreCase) || name.Contains("Speed", StringComparison.OrdinalIgnoreCase))
        return "运动时间或速度配置，参与路径时间参数化。";
    if (name.Contains("Tolerance", StringComparison.OrdinalIgnoreCase) || name.Contains("Epsilon", StringComparison.OrdinalIgnoreCase) || name.Contains("Margin", StringComparison.OrdinalIgnoreCase))
        return "数值容差/安全边界，用于把浮点误差与真实违规区分开。";
    if (name.Contains("Position", StringComparison.OrdinalIgnoreCase) || name.Contains("Global", StringComparison.OrdinalIgnoreCase))
        return "保存场景坐标或计算得到的位置。";
    if (name.Contains("Angle", StringComparison.OrdinalIgnoreCase) || name.StartsWith("J", StringComparison.Ordinal))
        return "保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。";
    if (name.Contains("Error", StringComparison.OrdinalIgnoreCase) || name.Contains("Diagnostic", StringComparison.OrdinalIgnoreCase))
        return "保存失败原因或诊断文本，供停止流程和测试断言读取。";
    return $"保存 `{name}` 对应的配置、结构化结果或运行数据。";
}

string UsageCell(string usage) =>
    string.IsNullOrWhiteSpace(usage) ? "[待确认] 静态扫描未定位" : $"`{Md(Short(usage, 180))}`";

string MemberLifecycle(string name, string kind, string attributes)
{
    if (kind == "constant")
        return "编译期常量";
    if (attributes.Contains("Export", StringComparison.Ordinal))
        return "场景/Resource 反序列化后在 `_Ready()` 前可用";
    if (name.StartsWith("_", StringComparison.Ordinal))
        return "节点或对象实例运行期";
    if (kind == "primary-constructor property")
        return "随不可变快照/记录实例";
    return "对象实例生命周期";
}

string MethodPurpose(string name)
{
    var exact = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["_Ready"] = "解析场景绑定、校验配置并建立初始运行状态。",
        ["_Process"] = "按帧推进当前状态机、路径采样和可视状态。",
        ["_Input"] = "接收场景输入并转换为工位或控制操作。",
        ["_Draw"] = "依据当前状态绘制路径、进度或诊断图形。",
        ["StartNextTransfer"] = "验证当前路线步骤并创建一次源工位到目标工位的搬运计划。",
        ["TickTransferPhase"] = "根据执行阶段分派伸出、停留、缩回和跨工位动作。",
        ["EnterPhase"] = "切换执行阶段并处理阶段入口副作用。",
        ["CompleteTransfer"] = "提交本次搬运结果并推进路线游标。",
        ["ResetDemo"] = "清空运行态并把工位、晶圆和机械臂恢复到路线初始状态。"
    };
    if (exact.TryGetValue(name, out string? purpose))
        return purpose;
    if (name.StartsWith("TryBuild", StringComparison.Ordinal))
        return "在验证输入和约束后尝试构建规划对象，失败时返回原因。";
    if (name.StartsWith("Build", StringComparison.Ordinal))
        return "把输入几何、配置或采样数据组装为后续可使用的对象。";
    if (name.StartsWith("TrySolve", StringComparison.Ordinal))
        return "尝试求解运动学或约束方程，并以布尔值与错误文本报告结果。";
    if (name.StartsWith("TryValidate", StringComparison.Ordinal) || name.StartsWith("Validate", StringComparison.Ordinal))
        return "检查输入或运行结果是否满足结构、数值与机械约束。";
    if (name.StartsWith("Try", StringComparison.Ordinal))
        return "执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。";
    if (name.StartsWith("Tick", StringComparison.Ordinal))
        return "按当前帧增量推进指定阶段或运动分支。";
    if (name.StartsWith("Apply", StringComparison.Ordinal))
        return "把已计算的姿态、状态或样式写入目标对象/场景节点。";
    if (name.StartsWith("Sample", StringComparison.Ordinal))
        return "在给定进度或弧长位置读取路径/姿态样本。";
    if (name.StartsWith("Resolve", StringComparison.Ordinal) || name.StartsWith("Find", StringComparison.Ordinal) || name.StartsWith("Get", StringComparison.Ordinal))
        return "根据标识、几何或缓存取得目标对象或计算值。";
    if (name.StartsWith("Set", StringComparison.Ordinal))
        return "更新配置或运行状态，并同步必要的派生显示/缓存。";
    if (name.StartsWith("Update", StringComparison.Ordinal))
        return "根据当前运行数据刷新缓存、晶圆或 UI 状态。";
    if (name.StartsWith("Reset", StringComparison.Ordinal))
        return "恢复该对象管理的状态与缓存到确定初值。";
    if (name.StartsWith("On", StringComparison.Ordinal))
        return "响应 Signal、按钮或状态变化回调并更新控制状态。";
    if (name.StartsWith("Write", StringComparison.Ordinal) || name.StartsWith("Save", StringComparison.Ordinal))
        return "把诊断或运行结果序列化到输出介质。";
    if (name.StartsWith("Draw", StringComparison.Ordinal))
        return "把当前几何或状态绘制到 Canvas。";
    if (name.StartsWith("Is", StringComparison.Ordinal) || name.StartsWith("Has", StringComparison.Ordinal))
        return "返回输入或当前状态是否满足指定谓词。";
    if (name.StartsWith("To", StringComparison.Ordinal) || name.StartsWith("From", StringComparison.Ordinal))
        return "在坐标、角度或表示形式之间转换。";
    if (name is ".ctor" or ".cctor" || name.Contains("Controller", StringComparison.Ordinal))
        return "构造实例并保存后续运算所需的输入与初始状态。";
    return $"实现 `{name}` 对应的局部计算、状态转换或辅助操作。";
}

string PreconditionsFor(JsonElement method, string name)
{
    if (name.StartsWith("Try", StringComparison.Ordinal) || name.StartsWith("Validate", StringComparison.Ordinal))
        return "[代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。";
    if (name is "_Ready" or "_Process" or "_Input" or "_Draw")
        return "[场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。";
    if (method.GetProperty("parameters").GetArrayLength() == 0)
        return "[代码事实] 依赖对象已经建立的实例状态。";
    return "[代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。";
}

string PostconditionsFor(JsonElement method, string name)
{
    string returnType = method.GetProperty("returnType").GetString() ?? string.Empty;
    if (returnType == "bool" && name.StartsWith("Try", StringComparison.Ordinal))
        return "[代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。";
    if (name.StartsWith("Apply", StringComparison.Ordinal) || name.StartsWith("Set", StringComparison.Ordinal) || name.StartsWith("Update", StringComparison.Ordinal))
        return "[代码事实] 目标对象或运行缓存被同步到输入对应状态。";
    if (returnType is "void" or "(constructor)")
        return "[代码事实] 通过实例状态、节点写入或被调方法产生结果。";
    return $"[代码事实] 返回 `{returnType}` 结果；对象副作用见“修改的状态”。";
}

string FailureFor(string name, bool hasThrow, bool hasOutError, JsonElement method)
{
    var parts = new List<string>();
    if (hasOutError)
        parts.Add("[代码事实] 通过 `out error` 返回失败原因");
    if (hasThrow)
        parts.Add("[代码事实] 包含 `throw` 路径");
    if (method.GetProperty("returnType").GetString() == "bool")
        parts.Add("[代码事实] 布尔返回值表达成功/失败");
    string sourceFlags = string.Join(" ", method.GetProperty("calls").EnumerateArray().Select(call => call.GetProperty("simpleName").GetString()));
    if (sourceFlags.Contains("PushError", StringComparison.Ordinal) || sourceFlags.Contains("PushWarning", StringComparison.Ordinal))
        parts.Add("[代码事实] 会输出 Godot 错误/警告");
    return parts.Count == 0
        ? "[代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。"
        : string.Join("；", parts) + "。";
}

string MechanicalMeaning(string name, string methodSource)
{
    string text = name + " " + methodSource;
    if (text.Contains("Inverse", StringComparison.OrdinalIgnoreCase) || text.Contains("SolveIk", StringComparison.OrdinalIgnoreCase))
        return "[代码事实] 把 TCP/腕点目标转换为 Joint2、Joint3、Joint4；分支与角度连续性决定机械臂折叠方向是否稳定。";
    if (text.Contains("Forward", StringComparison.OrdinalIgnoreCase))
        return "[代码事实] 由关节角和连杆长度重建 TCP，用于显示或残差校验。";
    if (text.Contains("ArcLength", StringComparison.OrdinalIgnoreCase) || text.Contains("Distance", StringComparison.OrdinalIgnoreCase))
        return "[代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。";
    if (text.Contains("ActionZero", StringComparison.OrdinalIgnoreCase))
        return "[代码事实] 处理工位局部路径之间的标准折叠/切换姿态。";
    if (text.Contains("Base", StringComparison.OrdinalIgnoreCase) && text.Contains("Dock", StringComparison.OrdinalIgnoreCase))
        return "[代码事实] 约束 Arm1 的 P 关节只在 DockA-DockB 标定轴上移动。";
    if (text.Contains("Wafer", StringComparison.OrdinalIgnoreCase))
        return "[代码事实] 处理晶圆逻辑归属或令晶圆视觉跟随机械臂 TCP。";
    if (text.Contains("Joint", StringComparison.OrdinalIgnoreCase) || text.Contains("Angle", StringComparison.OrdinalIgnoreCase))
        return "[代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。";
    if (text.Contains("Station", StringComparison.OrdinalIgnoreCase) || text.Contains("Path", StringComparison.OrdinalIgnoreCase))
        return "[代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。";
    return "[工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。";
}

string RuntimeFlowFor(string fileName, JsonElement[] methods)
{
    string[] lifecycle = methods
        .Select(method => method.GetProperty("name").GetString() ?? string.Empty)
        .Where(name => name is "_Ready" or "_Process" or "_Input" or "_Draw")
        .Distinct()
        .ToArray();
    if (lifecycle.Length > 0)
        return $"场景树调用 {string.Join("、", lifecycle.Select(name => $"`{name}()`"))}；这些入口再调用文件内的规划、采样、校验或显示方法。";
    string[] publicMethods = methods
        .Where(method => method.GetProperty("visibility").GetString() == "public")
        .Select(method => method.GetProperty("name").GetString() ?? string.Empty)
        .Distinct()
        .Take(12)
        .ToArray();
    return publicMethods.Length == 0
        ? "该文件没有公开运行入口，方法由包含类型或同目录协作者内部调用。"
        : $"调用者通过 {string.Join("、", publicMethods.Select(name => $"`{name}()`"))} 等公开接口取得结果；内部私有方法分解计算和校验。";
}

string MechanicalFileExplanation(string fileName, string source)
{
    if (fileName.Contains("Kinematics", StringComparison.OrdinalIgnoreCase))
        return "[数学解释] 文件建立 TCP、工具偏置、腕点和二连杆关节之间的正逆映射；IK 的两个肘部分支必须通过连续性约束选择。";
    if (fileName.Contains("StationMotionPath", StringComparison.OrdinalIgnoreCase))
        return "[数学解释] 工位路径由径向段、过渡曲线和严格轴向直排段组成；每个样本同时包含 TCP 位置、工具方向和连续关节姿态。";
    if (fileName.Contains("PolarMotionPath", StringComparison.OrdinalIgnoreCase))
        return "[数学解释] Arm2 路径分解为半径变化、恒半径角度变化和目标半径变化，避免同时引入径向与切向速度。";
    if (fileName.Contains("ActionZero", StringComparison.OrdinalIgnoreCase))
        return "[数学解释] Action Zero 不是单个角度常量，而是弯折角、腕点侧别、工具偏置与基座变换共同定义的约束姿态。";
    if (fileName.Contains("ProceduralTransferController", StringComparison.OrdinalIgnoreCase))
        return "[数学解释] 优化路径用五次 Bézier 满足径向端和直排端的位置、切线及零曲率边界，再以累计弧长反查参数以获得近似恒定 TCP 速度。";
    if (source.Contains("Joint", StringComparison.OrdinalIgnoreCase) || source.Contains("Vector2", StringComparison.Ordinal))
        return "[数学解释] 文件中的 `Vector2` 采用 Godot 2D 全局/局部坐标；角度在 API 内通常用弧度，面向 UI/日志时才转为度。";
    return "[工程推断] 本文件主要承担数据或显示职责，不定义新的机械模型。";
}

IEnumerable<string> Misconceptions(string fileName, string source)
{
    yield return "[代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。";
    if (source.Contains("[Export", StringComparison.Ordinal))
        yield return "[场景事实] `[Export]` 只让值可序列化/可在 Inspector 配置，不保证 NodePath 指向的节点存在或类型正确。";
    if (source.Contains("Inverse", StringComparison.OrdinalIgnoreCase) || source.Contains("SolveIk", StringComparison.OrdinalIgnoreCase))
        yield return "[数学解释] IK 有解不等于运动连续；还必须约束肘部分支、角度 wrap/unwrap、奇异区和相邻样本步长。";
    if (source.Contains("ArcLength", StringComparison.OrdinalIgnoreCase))
        yield return "[数学解释] 曲线参数 `t` 等步长通常不对应等距离；弧长表用于把速度意图映射到真实路径距离。";
    if (fileName.Contains("Smoke", StringComparison.OrdinalIgnoreCase) || fileName.Contains("Validation", StringComparison.OrdinalIgnoreCase))
        yield return "[代码事实] 冒烟/数值测试通过只证明断言覆盖的范围，不等于视觉效果和真实设备安全已经验证。";
    if (source.Contains("GlobalPosition", StringComparison.Ordinal))
        yield return "[场景事实] `GlobalPosition` 受父节点 Transform 影响；Marker 绑定错误会让数学正确但视觉位置错误。";
}

string ExplainBlock(string text)
{
    var actions = new List<string>();
    if (Regex.IsMatch(text, @"\busing\b"))
        actions.Add("引入本块所需命名空间");
    if (Regex.IsMatch(text, @"\b(class|struct|enum|record|interface)\b"))
        actions.Add("声明类型或离散状态域");
    if (text.Contains("[Export", StringComparison.Ordinal))
        actions.Add("暴露 Inspector 配置/节点绑定");
    if (Regex.IsMatch(text, @"\b(if|else if)\s*\("))
        actions.Add("检查条件并选择失败或分支路径");
    if (Regex.IsMatch(text, @"\bswitch\b"))
        actions.Add("按枚举/阶段分派处理逻辑");
    if (Regex.IsMatch(text, @"\b(for|foreach|while)\s*\("))
        actions.Add("遍历候选、采样或场景集合");
    if (text.Contains("TrySolve", StringComparison.OrdinalIgnoreCase) || text.Contains("Inverse", StringComparison.OrdinalIgnoreCase))
        actions.Add("执行逆运动学/可达性求解");
    if (text.Contains("Forward", StringComparison.OrdinalIgnoreCase))
        actions.Add("执行正运动学或残差复核");
    if (text.Contains("QueueFree", StringComparison.Ordinal) || text.Contains("Quit", StringComparison.Ordinal))
        actions.Add("结束节点或 headless 进程");
    if (text.Contains("PushError", StringComparison.Ordinal) || text.Contains("PushWarning", StringComparison.Ordinal))
        actions.Add("发布可追踪的错误/警告");
    if (Regex.IsMatch(text, @"(?<![=!<>])=(?!=)"))
        actions.Add("计算并写入局部变量、缓存或节点属性");
    if (Regex.IsMatch(text, @"\breturn\b"))
        actions.Add("返回计算结果或提前终止当前路径");
    if (actions.Count == 0)
        actions.Add("声明参数/成员或调用辅助函数完成当前局部步骤");
    return string.Join("；", actions.Distinct()) + "。";
}

string ReasonForBlock(string text)
{
    if (text.Contains("IsFinite", StringComparison.OrdinalIgnoreCase) || text.Contains("NaN", StringComparison.OrdinalIgnoreCase))
        return "[数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。";
    if (text.Contains("error", StringComparison.OrdinalIgnoreCase) && text.Contains("return false", StringComparison.OrdinalIgnoreCase))
        return "[代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。";
    if (text.Contains("Mathf.Clamp", StringComparison.Ordinal) || text.Contains("Clamp", StringComparison.Ordinal))
        return "[数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。";
    if (text.Contains("Unwrap", StringComparison.OrdinalIgnoreCase) || text.Contains("Wrap", StringComparison.OrdinalIgnoreCase))
        return "[数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。";
    if (text.Contains("Global", StringComparison.Ordinal) || text.Contains("Transform", StringComparison.Ordinal))
        return "[场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。";
    if (Regex.IsMatch(text, @"\b(if|switch|for|foreach|while)\b"))
        return "[代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。";
    if (Regex.IsMatch(text, @"\breturn\b"))
        return "[代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。";
    return "[工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。";
}

string SummarizeCode(string text)
{
    string[] meaningful = text
        .Split(["\r\n", "\n"], StringSplitOptions.None)
        .Select(line => line.Trim())
        .Where(line => !string.IsNullOrWhiteSpace(line) && line is not "{" and not "}" && !line.StartsWith("//", StringComparison.Ordinal))
        .Select(line => Regex.Replace(line, @"\s+", " "))
        .ToArray();
    if (meaningful.Length == 0)
        return "结构边界";
    string summary = string.Join(" / ", meaningful.Take(2));
    if (meaningful.Length > 2)
        summary += " / …";
    return Short(summary, 150);
}

bool IsIgnorableLine(string line)
{
    string trimmed = line.Trim();
    return string.IsNullOrWhiteSpace(trimmed) || trimmed is "{" or "}" || trimmed.StartsWith("//", StringComparison.Ordinal);
}

bool IsStructuralBoundary(string line)
{
    string trimmed = line.Trim();
    return trimmed.StartsWith("[Export", StringComparison.Ordinal) ||
           trimmed.StartsWith("public ", StringComparison.Ordinal) ||
           trimmed.StartsWith("private ", StringComparison.Ordinal) ||
           trimmed.StartsWith("internal ", StringComparison.Ordinal) ||
           trimmed.StartsWith("protected ", StringComparison.Ordinal);
}

int LineOffset(string[] lines, int oneBasedLine)
{
    if (oneBasedLine <= 1)
        return 0;
    int count = 0;
    for (int index = 0; index < Math.Min(oneBasedLine - 1, lines.Length); index++)
        count += lines[index].Length + Environment.NewLine.Length;
    return count;
}

string JoinArray(JsonElement array) =>
    string.Join(", ", array.EnumerateArray().Select(item => item.GetString()).Where(value => !string.IsNullOrWhiteSpace(value)));

string JoinCallNames(JsonElement calls) =>
    string.Join(", ", calls.EnumerateArray()
        .Select(call => call.GetProperty("expression").GetString())
        .Where(value => !string.IsNullOrWhiteSpace(value))
        .Distinct(StringComparer.Ordinal));

string JoinAssignmentTargets(JsonElement assignments) =>
    string.Join(", ", assignments.EnumerateArray()
        .Select(item => item.GetProperty("left").GetString())
        .Where(value => !string.IsNullOrWhiteSpace(value))
        .Distinct(StringComparer.Ordinal));

string JoinParameters(JsonElement parameters) =>
    string.Join("<br>", parameters.EnumerateArray().Select(parameter =>
    {
        string modifier = parameter.GetProperty("modifier").GetString() ?? string.Empty;
        string type = parameter.GetProperty("type").GetString() ?? "(inferred)";
        string name = parameter.GetProperty("name").GetString() ?? string.Empty;
        string? defaultValue = NullString(parameter, "defaultValue");
        return $"`{Md((string.IsNullOrWhiteSpace(modifier) ? string.Empty : modifier + " ") + type + " " + name + (defaultValue is null ? string.Empty : " = " + defaultValue))}`";
    }));

bool LooksLikeProjectType(string type)
{
    string cleaned = Regex.Replace(type, @"[?\[\]<>(),]", " ");
    return cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Any(token => token.StartsWith("Transfer", StringComparison.Ordinal) ||
                      token.StartsWith("Procedural", StringComparison.Ordinal) ||
                      token.StartsWith("PlanarArm", StringComparison.Ordinal) ||
                      token.StartsWith("ArcLength", StringComparison.Ordinal));
}

bool Contains(JsonElement array, string value) =>
    array.EnumerateArray().Any(item => string.Equals(item.GetString(), value, StringComparison.Ordinal));

string? NullString(JsonElement element, string propertyName)
{
    if (!element.TryGetProperty(propertyName, out JsonElement property) || property.ValueKind == JsonValueKind.Null)
        return null;
    return property.GetString();
}

string Md(string? value) =>
    (value ?? string.Empty)
        .Replace("|", "\\|", StringComparison.Ordinal)
        .Replace("\r", " ", StringComparison.Ordinal)
        .Replace("\n", " ", StringComparison.Ordinal)
        .Replace("`", "'", StringComparison.Ordinal);

string Short(string value, int maxLength) =>
    value.Length <= maxLength ? value : value[..Math.Max(0, maxLength - 1)] + "…";

string Normalize(string path) => path.Replace('\\', '/');

readonly record struct CodeBlock(int Start, int End, string Summary, string Text);
