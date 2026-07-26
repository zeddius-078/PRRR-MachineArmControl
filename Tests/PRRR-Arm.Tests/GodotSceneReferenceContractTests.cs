using System.Text.RegularExpressions;
using Godot;
using Xunit;

public sealed class GodotSceneReferenceContractTests
{
    [Fact]
    public void AllSceneScriptExternalResourcesResolveAndMatchUidSidecars()
    {
        string root = RepoRoot();
        string[] resourceFiles = Directory
            .EnumerateFiles(root, "*", SearchOption.AllDirectories)
            .Where(path =>
                !IsGeneratedPath(root, path) &&
                (path.EndsWith(".tscn", StringComparison.OrdinalIgnoreCase) ||
                 path.EndsWith(".tres", StringComparison.OrdinalIgnoreCase)))
            .ToArray();

        Assert.NotEmpty(resourceFiles);

        foreach (string resourceFile in resourceFiles)
        {
            string resourcePath = ProjectRelativePath(root, resourceFile);
            string resourceText = File.ReadAllText(resourceFile);
            MatchCollection externalResources = Regex.Matches(
                resourceText,
                @"\[ext_resource(?<attributes>[^\]]*)\]");

            foreach (Match externalResource in externalResources)
            {
                string attributes = externalResource.Groups["attributes"].Value;
                if (!Regex.IsMatch(attributes, "(?:^|\\s)type=\"Script\"(?:\\s|$)"))
                    continue;

                Match pathMatch = Regex.Match(attributes, "(?:^|\\s)path=\"res://(?<path>[^\"]+\\.cs)\"");
                Assert.True(pathMatch.Success, $"Script ext_resource has no C# path: {resourcePath}");

                string scriptPath = pathMatch.Groups["path"].Value;
                string scriptFile = RepoPath(scriptPath);
                Assert.True(File.Exists(scriptFile), $"Missing script referenced by {resourcePath}: {scriptPath}");

                string uidSidecar = scriptFile + ".uid";
                Assert.True(File.Exists(uidSidecar), $"Missing script UID sidecar for {resourcePath}: {scriptPath}.uid");

                Match uidMatch = Regex.Match(attributes, "(?:^|\\s)uid=\"(?<uid>uid://[^\"]+)\"");
                if (uidMatch.Success)
                {
                    string sidecarUid = File.ReadAllText(uidSidecar).Trim();
                    Assert.Equal(uidMatch.Groups["uid"].Value, sidecarUid);
                }
            }
        }
    }

    [Fact]
    public void AllGdScriptLoadAndPreloadPathsResolve()
    {
        string root = RepoRoot();
        string[] gdScripts = Directory
            .EnumerateFiles(root, "*.gd", SearchOption.AllDirectories)
            .Where(path => !IsGeneratedPath(root, path))
            .ToArray();

        Assert.NotEmpty(gdScripts);

        foreach (string gdScript in gdScripts)
        {
            string scriptPath = ProjectRelativePath(root, gdScript);
            string scriptText = File.ReadAllText(gdScript);
            MatchCollection resourceLoads = Regex.Matches(
                scriptText,
                @"\b(?:load|preload)\s*\(\s*[\""'](?<path>res://[^\""']+)[\""']\s*\)");

            foreach (Match resourceLoad in resourceLoads)
            {
                string resourcePath = resourceLoad.Groups["path"].Value;
                string relativePath = resourcePath["res://".Length..];
                Assert.True(
                    File.Exists(RepoPath(relativePath)),
                    $"Missing resource loaded by {scriptPath}: {resourcePath}");
            }
        }
    }

    [Fact]
    public void ProjectAutoloadScriptReferencesResolve()
    {
        string project = File.ReadAllText(RepoPath("project.godot"));
        MatchCollection matches = Regex.Matches(
            project,
            "(?m)^(RobotData|MotionMathTools|FkController|IkController)=\"\\*res://([^\"]+)\"$");

        Assert.Equal(4, matches.Count);
        foreach (Match match in matches)
            Assert.True(File.Exists(RepoPath(match.Groups[2].Value)), $"Missing Autoload script: {match.Groups[2].Value}");
    }

    [Fact]
    public void MainScenePathAndControllerAttachmentResolve()
    {
        string project = File.ReadAllText(RepoPath("project.godot"));
        Match mainScene = Regex.Match(project, "(?m)^run/main_scene=\"([^\"]+)\"$");
        Assert.True(mainScene.Success, "project.godot does not declare run/main_scene.");
        Assert.Equal("res://PRRR_Arm/BasicExploration/main_ui.tscn", mainScene.Groups[1].Value);

        string scene = File.ReadAllText(RepoPath("PRRR_Arm/BasicExploration/main_ui.tscn"));
        Assert.Contains("uid=\"uid://vpm6imr1kjks\"", scene);
        AssertSceneScriptAttached(scene, "Scripts/App/Main/PRRR_Arm_Control.cs");
    }

    [Theory]
    [InlineData("PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn", "Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs")]
    [InlineData("PRRR_Arm/BezierTransition/bezier_transition_demo.tscn", "Scripts/Demos/Transfer/Bezier/BezierTransitionController.cs")]
    [InlineData("PRRR_Arm/DualForkTransfer_demo/dual_fork_transfer_demo.tscn", "Scripts/Demos/Transfer/DualFork/DualForkTransferController.cs")]
    [InlineData("PRRR_Arm/TransWafer_demo/trans_wafer_demo.tscn", "Scripts/Demos/Transfer/MultiArm/TransWaferDemoController.cs")]
    [InlineData("PRRR_Arm/MovingBaseTransfer_demo/moving_base_transfer_demo.tscn", "Scripts/Demos/Transfer/MovingBase/MovingBaseTransferController.cs")]
    public void CoreDemoControllerReferencesResolveAndAreAttached(string scenePath, string scriptPath)
    {
        string scene = File.ReadAllText(RepoPath(scenePath));

        Assert.True(File.Exists(RepoPath(scriptPath)), $"Missing controller script: {scriptPath}");
        AssertSceneScriptAttached(scene, scriptPath);
    }

    [Fact]
    public void SamplesRobotMirrorControllerCanBeReferencedAsTextureRect()
    {
        string scene = File.ReadAllText(RepoPath("PRRR_Arm/BasicExploration/Samples_robot.tscn"));

        AssertSceneScriptAttached(scene, "Scripts/Demos/Legacy/DoubleArmController.cs");
        Assert.Contains("[node name=\"Joint5\" type=\"TextureRect\"", scene);
        Assert.True(
            typeof(TextureRect).IsAssignableFrom(typeof(DoubleArmController)),
            "Samples_robot.tscn assigns Joint5 to TextureRect exports while Joint5 has DoubleArmController attached.");
    }

    [Fact]
    public void BasicExplorationScenesAreGroupedAndRootHasNoLooseScenes()
    {
        string[] expectedScenes =
        [
            "PRRR_Arm/BasicExploration/main_ui.tscn",
            "PRRR_Arm/BasicExploration/simple_ui.tscn",
            "PRRR_Arm/BasicExploration/simple_EndControl.tscn",
            "PRRR_Arm/BasicExploration/Samples_robot.tscn",
            "PRRR_Arm/BasicExploration/Director_EndControl.tscn",
            "PRRR_Arm/BasicExploration/CombineAnimation_EndControl.tscn",
        ];

        foreach (string scenePath in expectedScenes)
            Assert.True(File.Exists(RepoPath(scenePath)), $"Missing basic exploration scene: {scenePath}");

        string[] looseScenes = Directory.EnumerateFiles(RepoPath("PRRR_Arm"), "*.tscn", SearchOption.TopDirectoryOnly)
            .Select(path => ProjectRelativePath(RepoRoot(), path))
            .ToArray();
        Assert.Empty(looseScenes);
    }

    private static void AssertSceneScriptAttached(string scene, string scriptPath)
    {
        Match extResource = Regex.Match(
            scene,
            "\\[ext_resource type=\"Script\"[^\\]]*path=\"res://" + Regex.Escape(scriptPath) +
            "\"[^\\]]*id=\"([^\"]+)\"\\]");
        Assert.True(extResource.Success, $"Scene does not declare script resource: {scriptPath}");
        Assert.Contains($"script = ExtResource(\"{extResource.Groups[1].Value}\")", scene);
    }

    private static string RepoPath(string relativePath)
    {
        return Path.Combine(RepoRoot(), relativePath.Replace('/', Path.DirectorySeparatorChar));
    }

    private static string RepoRoot()
    {
        DirectoryInfo? current = new(AppContext.BaseDirectory);
        while (current != null && !File.Exists(Path.Combine(current.FullName, "project.godot")))
            current = current.Parent;
        Assert.NotNull(current);
        return current!.FullName;
    }

    private static bool IsGeneratedPath(string root, string path)
    {
        string[] segments = Path.GetRelativePath(root, path)
            .Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        return segments.Any(segment => segment is ".godot" or "bin" or "obj");
    }

    private static string ProjectRelativePath(string root, string path) =>
        Path.GetRelativePath(root, path).Replace(Path.DirectorySeparatorChar, '/');
}
