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
                     "Front / 150°",
                     "Front / 170°",
                     "Rear / 150°",
                     "Rear / 170°",
                     "singular intercept"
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
