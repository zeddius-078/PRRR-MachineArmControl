using Godot;
using System.Globalization;
using System.Text.RegularExpressions;
using Xunit;

public sealed class SceneAssemblyContractTests
{
    [Theory]
    [InlineData("PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn")]
    [InlineData("PRRR_Arm/BezierTransition/bezier_transition_demo.tscn")]
    [InlineData("PRRR_Arm/DualForkTransfer_demo/dual_fork_transfer_demo.tscn")]
    public void StandardDemoSceneNodesMatchStandardRobotProfile(string relativePath)
    {
        string scene = File.ReadAllText(RepoPath(relativePath));
        Vector2 joint3 = NodePosition(scene, "Joint3", "PRRRAnimation/BasePlate/ArmAssembly/Joint2");
        Vector2 joint4 = NodePosition(scene, "Joint4", "PRRRAnimation/BasePlate/ArmAssembly/Joint2/Joint3");
        Vector2 endEffector = NodePosition(scene, "EndEffector", "PRRRAnimation/BasePlate/ArmAssembly/Joint2/Joint3/Joint4");

        PlanarSceneGeometryValidation validation = PlanarArmKinematics.ValidateSceneGeometry(
            RobotProfiles.StandardWaferGeometry(),
            joint3,
            joint4,
            endEffector,
            new Vector2(RobotProfiles.StandardPickupOffset, 0f));

        Assert.True(validation.IsValid, $"{relativePath}: {validation}");
    }

    [Theory]
    [InlineData("PRRR_Arm/TransWafer_demo/trans_wafer_demo.tscn", "Arm1")]
    [InlineData("PRRR_Arm/TransWafer_demo/trans_wafer_demo.tscn", "Arm2")]
    [InlineData("PRRR_Arm/MovingBaseTransfer_demo/moving_base_transfer_demo.tscn", "Arm1")]
    [InlineData("PRRR_Arm/MovingBaseTransfer_demo/moving_base_transfer_demo.tscn", "Arm2")]
    public void CompactDemoSceneNodesMatchCompactRobotProfile(string relativePath, string arm)
    {
        string scene = File.ReadAllText(RepoPath(relativePath));
        string prefix = $"{arm}/BasePlate/ArmAssembly";
        Vector2 joint3 = NodePosition(scene, "Joint3", $"{prefix}/Joint2");
        Vector2 joint4 = NodePosition(scene, "Joint4", $"{prefix}/Joint2/Joint3");
        Vector2 endEffector = NodePosition(scene, "EndEffector", $"{prefix}/Joint2/Joint3/Joint4");

        PlanarSceneGeometryValidation validation = PlanarArmKinematics.ValidateSceneGeometry(
            RobotProfiles.CompactWaferGeometry(),
            joint3,
            joint4,
            endEffector,
            new Vector2(RobotProfiles.CompactPickupOffset, 0f));

        Assert.True(validation.IsValid, $"{relativePath}/{arm}: {validation}");
    }

    private static Vector2 NodePosition(string scene, string name, string parent)
    {
        string header = $"[node name=\"{name}\" type=\"Node2D\" parent=\"{parent}\"]";
        int start = scene.IndexOf(header, StringComparison.Ordinal);
        Assert.True(start >= 0, $"Node header not found: {header}");
        int nextNode = scene.IndexOf("\n[node ", start + header.Length, StringComparison.Ordinal);
        string block = nextNode >= 0 ? scene[start..nextNode] : scene[start..];
        Match position = Regex.Match(
            block,
            @"position\s*=\s*Vector2\(([-+0-9.eE]+),\s*([-+0-9.eE]+)\)");
        if (!position.Success)
            return Vector2.Zero;
        return new Vector2(Parse(position.Groups[1].Value), Parse(position.Groups[2].Value));
    }

    private static float Parse(string value) =>
        float.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);

    private static string RepoPath(string relativePath)
    {
        DirectoryInfo? current = new(AppContext.BaseDirectory);
        while (current != null && !File.Exists(Path.Combine(current.FullName, "project.godot")))
            current = current.Parent;
        Assert.NotNull(current);
        return Path.Combine(current!.FullName, relativePath.Replace('/', Path.DirectorySeparatorChar));
    }
}
