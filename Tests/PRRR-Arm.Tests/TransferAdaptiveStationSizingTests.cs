using Godot;
using Xunit;

public sealed class TransferAdaptiveStationSizingTests
{
    [Fact]
    public void F01AndF02FitToEightyPixelsWithoutMovingCenters()
    {
        Vector2 f01 = new(1000f, 892f);
        Vector2 f02 = new(1088f, 892f);

        Assert.True(TransferAdaptiveStationSizing.TryFitPair(
            f01,
            0f,
            120f,
            f02,
            0f,
            120f,
            80f,
            8f,
            out TransferStationPairFit fit));

        Assert.InRange(fit.FirstSize, 79.99f, 80.01f);
        Assert.InRange(fit.SecondSize, 79.99f, 80.01f);
        Assert.True(fit.WasReduced);
        Assert.Equal(new Vector2(1000f, 892f), f01);
        Assert.Equal(new Vector2(1088f, 892f), f02);
    }

    [Fact]
    public void DistantStationsKeepRequestedOneHundredTwentyPixels()
    {
        Assert.True(TransferAdaptiveStationSizing.TryFitPair(
            Vector2.Zero,
            Mathf.DegToRad(30f),
            120f,
            new Vector2(240f, 0f),
            Mathf.DegToRad(-30f),
            120f,
            80f,
            8f,
            out TransferStationPairFit fit));

        Assert.Equal(120f, fit.FirstSize);
        Assert.Equal(120f, fit.SecondSize);
        Assert.False(fit.WasReduced);
    }

    [Fact]
    public void ImpossibleMinimumEnvelopeIsRejected()
    {
        Assert.False(TransferAdaptiveStationSizing.TryFitPair(
            Vector2.Zero,
            0f,
            120f,
            new Vector2(70f, 0f),
            0f,
            120f,
            80f,
            8f,
            out _));
    }

    [Fact]
    public void RotatedSquaresUseOrientedBoundsRatherThanCenterDistanceOnly()
    {
        TransferStationVisualFootprint first = new(
            Vector2.Zero,
            Mathf.DegToRad(45f),
            120f);
        TransferStationVisualFootprint second = new(
            new Vector2(130f, 0f),
            Mathf.DegToRad(-45f),
            120f);

        Assert.True(TransferAdaptiveStationSizing.OverlapsWithGap(
            first,
            second,
            8f));
        Assert.True(TransferAdaptiveStationSizing.TryFitPair(
            first.Center,
            first.RotationRadians,
            first.Size,
            second.Center,
            second.RotationRadians,
            second.Size,
            80f,
            8f,
            out TransferStationPairFit fit));
        Assert.True(fit.FirstSize < 120f);
        Assert.True(fit.SecondSize < 120f);
    }

    [Fact]
    public void AdaptiveSceneInstancesProductionDemoWithoutEditingItsMotionData()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskAdaptiveDemo/transfer_mask_adaptive_station_demo.tscn"));
        string productionScene = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn"));

        Assert.Contains(
            "res://PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn",
            scene);
        Assert.Contains("RequestedStationSize = 120.0", scene);
        Assert.Contains("MinimumStationSize = 80.0", scene);
        Assert.Contains("MaximumStationSize = 120.0", scene);
        Assert.Contains("MinimumVisualGap = 8.0", scene);
        Assert.Contains("ContinuousEnabled = false", scene);
        Assert.DoesNotContain("type=\"Path2D\"", scene);
        Assert.DoesNotContain("Routes =", scene);

        Assert.Equal(
            8,
            System.Text.RegularExpressions.Regex.Matches(
                productionScene,
                "type=\"Path2D\" parent=\"TransferPaths\"").Count);
    }

    [Fact]
    public void ParameterPanelCatalogUsesTheFourApprovedChangeClasses()
    {
        Assert.Equal(
            new[]
            {
                TransferParameterChangeClass.VisualOnly,
                TransferParameterChangeClass.RequiresIdleRebuild,
                TransferParameterChangeClass.RequiresSceneReload,
                TransferParameterChangeClass.DerivedReadOnly
            },
            Enum.GetValues<TransferParameterChangeClass>());
        Assert.Equal(
            "即时视觉",
            TransferParameterChangeClass.VisualOnly.ToDisplayText());
        Assert.Equal(
            "空闲重建",
            TransferParameterChangeClass.RequiresIdleRebuild.ToDisplayText());
        Assert.Equal(
            "重启/重载",
            TransferParameterChangeClass.RequiresSceneReload.ToDisplayText());
        Assert.Equal(
            "派生只读",
            TransferParameterChangeClass.DerivedReadOnly.ToDisplayText());
    }

    [Fact]
    public void ParameterPanelIsReadOnlyAndLivesOnlyInAdaptiveScene()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskAdaptiveDemo/transfer_mask_adaptive_station_demo.tscn"));
        string productionScene = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn"));
        string panel = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/Adaptive/TransferAdaptiveParameterPanel.cs"));
        string catalog = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/Adaptive/TransferParameterCatalogBuilder.cs"));

        Assert.Contains("ParameterPanelButton", scene);
        Assert.Contains("ParameterPanelLayer", scene);
        Assert.Contains("ModalRoot", scene);
        Assert.Contains("CategoryTree", scene);
        Assert.Contains("ParameterGrid", scene);
        Assert.Contains("mouse_filter = 0", scene);
        Assert.DoesNotContain("ParameterPanelLayer", productionScene);
        Assert.DoesNotContain("SetRequestedSize(", panel);
        Assert.DoesNotContain("RunNext(", panel);
        Assert.DoesNotContain("ResetDemo(", panel);
        Assert.DoesNotContain("SetContinuousEnabled(", panel);
        Assert.DoesNotContain("System.Reflection", catalog);
    }

    [Fact]
    public void ParameterCatalogExplicitlyIncludesDisplayStationsAndRiskRules()
    {
        string catalog = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/Adaptive/TransferParameterCatalogBuilder.cs"));

        Assert.Contains("DisplayStationsRoot", catalog);
        Assert.Contains("仅显示层", catalog);
        Assert.Contains("StationPositionImpact", catalog);
        Assert.Contains("TCP目标 / Mask放置点", catalog);
        Assert.Contains("placementUsesVisual", catalog);
        Assert.Contains("RequiresSceneReload", catalog);
        Assert.Contains("TransferAdaptiveStationSizing.OverlapsWithGap", catalog);
        Assert.Contains("TransferProgressSnapshot", catalog);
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
