using Xunit;

public sealed class ActionZeroTopologyLabContractTests
{
    [Fact]
    public void LabOwnsAnIndependentRigAndNeverReferencesProductionNodes()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/ActionZeroTopologyLab/action_zero_topology_lab.tscn"));
        string controller = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/ActionZeroLab/" +
            "ActionZeroTopologyLabController.cs"));

        Assert.Contains(
            "ActionZeroTopologyLabController.cs",
            scene);
        Assert.Contains(
            "Joint2 = NodePath(\"LabRig/Joint2\")",
            scene);
        Assert.Contains(
            "Joint3 = NodePath(\"LabRig/Joint2/Joint3\")",
            scene);
        Assert.Contains(
            "Joint4 = NodePath(\"LabRig/Joint2/Joint3/Joint4\")",
            scene);
        Assert.DoesNotContain("TransferMaskDemoController", scene);
        Assert.DoesNotContain("TransferMaskDemo/transfer_mask_demo.tscn", scene);
        Assert.Contains("SourceProfile.Duplicate(true)", controller);
        Assert.DoesNotContain("ResourceSaver.Save(SourceProfile", controller);
    }

    [Fact]
    public void CandidateSaveIsExplicitAndRestrictedToUserDirectory()
    {
        string controller = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/ActionZeroLab/" +
            "ActionZeroTopologyLabController.cs"));

        Assert.Contains(
            "SaveCandidateButton.Pressed += SaveCandidateProfile",
            controller);
        Assert.Contains(
            "const string directory = \"user://action_zero_lab\"",
            controller);
        Assert.Contains(
            "ResourceSaver.Save(_workingProfile, path)",
            controller);
        Assert.DoesNotContain(
            "res://PRRR_Arm/ActionZero/transfer_action_zero_profile.tres",
            controller);
    }

    [Fact]
    public void LabExposesAllApprovedTopologyComparisons()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/ActionZeroTopologyLab/action_zero_topology_lab.tscn"));
        string controller = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/ActionZeroLab/" +
            "ActionZeroTopologyLabController.cs"));

        foreach (string preset in new[]
                 {
                     "Front（腕点前侧）/ 150°",
                     "Front（腕点前侧）/ 170°",
                     "Rear（腕点后侧）/ 150°",
                     "Rear（腕点后侧）/ 170°",
                     "Singular（腕点零半径奇异位）"
                 })
        {
            Assert.Contains(preset, scene, StringComparison.OrdinalIgnoreCase);
        }

        Assert.Contains(
            "TransferActionZeroTransitionKind.PureRadial",
            controller);
        Assert.Contains(
            "TransferActionZeroTransitionKind.ClockwiseWristArc",
            controller);
        Assert.Contains(
            "TransferActionZeroTransitionKind.CounterClockwiseWristArc",
            controller);
    }

    [Fact]
    public void LabExplainsEveryParameterAndFrontRearDifferenceInChinese()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/ActionZeroTopologyLab/action_zero_topology_lab.tscn"));
        string controller = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/ActionZeroLab/" +
            "ActionZeroTopologyLabController.cs"));

        foreach (string explanation in new[]
                 {
                     "单位：长度使用 px（场景标定像素），不是英寸",
                     "折弯程度 TargetBend",
                     "折弯分支 BendSign",
                     "腕点拓扑 WristSide",
                     "第一主连杆 Link 1",
                     "第二主连杆 Link 2",
                     "工具偏移 X Tool offset X",
                     "工具偏移 Y Tool offset Y",
                     "片叉方向 Tool direction",
                     "奇异余量 Singularity margin",
                     "不等于腔室设备的碰撞安全半径"
                 })
        {
            Assert.Contains(explanation, scene);
        }

        Assert.Contains(
            "TopologyExplanationReadout = " +
            "NodePath(\"UI/TopologyExplanationPanel/Explanation\")",
            scene);
        Assert.Contains("RefreshTopologyExplanation()", controller);
        Assert.Contains("R_TCP = t + d_w", controller);
        Assert.Contains("R_TCP = t - d_w", controller);
        Assert.Contains("侧向符号 σ_w", controller);
        Assert.Contains("有符号腕点距离 s_w", controller);
        Assert.Contains("W = B + s_w · e_φ", controller);
        Assert.Contains(
            "奇异位（预留标记，本阶段略过）",
            controller);
        Assert.Contains(
            "这是腕点拓扑造成的，不是 β 没有生效",
            controller);
    }

    [Fact]
    public void LabUsesTheApprovedFullHdCanvasAndRightAlignedReadout()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/ActionZeroTopologyLab/action_zero_topology_lab.tscn"));

        Assert.Contains("offset_right = 1920.0", scene);
        Assert.Contains("offset_bottom = 1080.0", scene);
        Assert.Contains("position = Vector2(1040, 575)", scene);
        Assert.Contains(
            "[node name=\"ReadoutPanel\" type=\"ColorRect\" parent=\"UI\"]",
            scene);
        Assert.Contains("offset_left = 1560.0", scene);
        Assert.Contains("offset_right = 1900.0", scene);
    }

    private static string RepoPath(string relativePath)
    {
        DirectoryInfo? current = new(AppContext.BaseDirectory);
        while (current != null &&
               !File.Exists(Path.Combine(current.FullName, "project.godot")))
        {
            current = current.Parent;
        }

        Assert.NotNull(current);
        return Path.Combine(
            current!.FullName,
            relativePath.Replace('/', Path.DirectorySeparatorChar));
    }
}
