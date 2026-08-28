using System.Text.RegularExpressions;
using Xunit;

public sealed class TransferMaskDemoContractTests
{
    [Fact]
    public void FullCycleUsesExplicitS07TurnaroundAndPreservesRepeatedOccurrences()
    {
        TransferRouteStepValue[] steps =
        [
            Step(TransferStationId.F01, TransferArmId.None),
            Step(TransferStationId.EA, TransferArmId.Arm1),
            Step(TransferStationId.EB, TransferArmId.Arm1),
            Step(TransferStationId.S03, TransferArmId.Arm1),
            Step(TransferStationId.S08, TransferArmId.Arm2),
            Step(TransferStationId.S07, TransferArmId.Arm2, TransferStepMarker.Turnaround),
            Step(TransferStationId.S06, TransferArmId.Arm2),
            Step(TransferStationId.S03, TransferArmId.Arm2),
            Step(TransferStationId.F01, TransferArmId.Arm1)
        ];

        Assert.True(
            TransferMaskRouteRules.TryValidate(
                "full",
                TransferRouteKind.InboundReturnCycle,
                steps,
                out string error),
            error);
        Assert.Equal(5, TransferMaskRouteRules.FindTurnaroundStepIndex(steps));
        Assert.Equal(
            TransferPathPhase.Inbound,
            TransferMaskRouteRules.PhaseForTargetStep(
                TransferRouteKind.InboundReturnCycle,
                steps,
                5));
        Assert.Equal(
            TransferPathPhase.Return,
            TransferMaskRouteRules.PhaseForTargetStep(
                TransferRouteKind.InboundReturnCycle,
                steps,
                6));
        Assert.Equal(TransferStationId.S03, steps[3].Station);
        Assert.Equal(TransferStationId.S03, steps[7].Station);
        Assert.Equal(TransferStationId.F01, steps[0].Station);
        Assert.Equal(TransferStationId.F01, steps[8].Station);
    }

    [Fact]
    public void ShuttleDoesNotRequireF01OrS07()
    {
        TransferRouteStepValue[] steps =
        [
            Step(TransferStationId.EA, TransferArmId.None),
            Step(TransferStationId.EB, TransferArmId.Arm1),
            Step(TransferStationId.EA, TransferArmId.Arm1)
        ];

        Assert.True(
            TransferMaskRouteRules.TryValidate(
                "shuttle",
                TransferRouteKind.Shuttle,
                steps,
                out string error),
            error);
        Assert.Equal(
            TransferPathPhase.None,
            TransferMaskRouteRules.PhaseForTargetStep(
                TransferRouteKind.Shuttle,
                steps,
                1));
    }

    [Theory]
    [InlineData(false, true, false, "start at F01")]
    [InlineData(true, false, false, "return to F01")]
    [InlineData(true, true, true, "exactly one Turnaround")]
    public void InboundReturnRouteRejectsMissingBoundaryContracts(
        bool startsAtF01,
        bool returnsToF01,
        bool duplicateTurnaround,
        string expectedError)
    {
        TransferRouteStepValue[] steps =
        [
            Step(startsAtF01 ? TransferStationId.F01 : TransferStationId.EA, TransferArmId.None),
            Step(TransferStationId.S07, TransferArmId.Arm2, TransferStepMarker.Turnaround),
            Step(
                duplicateTurnaround ? TransferStationId.S07 : TransferStationId.S06,
                TransferArmId.Arm2,
                duplicateTurnaround ? TransferStepMarker.Turnaround : TransferStepMarker.None),
            Step(returnsToF01 ? TransferStationId.F01 : TransferStationId.EA, TransferArmId.Arm1)
        ];

        Assert.False(TransferMaskRouteRules.TryValidate(
            "invalid",
            TransferRouteKind.InboundReturnCycle,
            steps,
            out string error));
        Assert.Contains(expectedError, error);
    }

    [Fact]
    public void TurnaroundMarkerMustBelongToS07Occurrence()
    {
        TransferRouteStepValue[] steps =
        [
            Step(TransferStationId.F01, TransferArmId.None),
            Step(TransferStationId.S08, TransferArmId.Arm2, TransferStepMarker.Turnaround),
            Step(TransferStationId.F01, TransferArmId.Arm1)
        ];

        Assert.False(TransferMaskRouteRules.TryValidate(
            "wrong marker",
            TransferRouteKind.InboundReturnCycle,
            steps,
            out string error));
        Assert.Contains("must be S07", error);
    }

    [Fact]
    public void InboundReturnRouteRejectsMissingS07Boundary()
    {
        TransferRouteStepValue[] steps =
        [
            Step(TransferStationId.F01, TransferArmId.None),
            Step(TransferStationId.S08, TransferArmId.Arm2),
            Step(TransferStationId.S06, TransferArmId.Arm2),
            Step(TransferStationId.F01, TransferArmId.Arm1)
        ];

        Assert.False(TransferMaskRouteRules.TryValidate(
            "missing S07",
            TransferRouteKind.InboundReturnCycle,
            steps,
            out string error));
        Assert.Contains("exactly one Turnaround", error);
    }

    [Fact]
    public void MultipleS07OccurrencesUseOnlyTheExplicitTurnaroundOccurrence()
    {
        TransferRouteStepValue[] steps =
        [
            Step(TransferStationId.F01, TransferArmId.None),
            Step(TransferStationId.S07, TransferArmId.Arm2),
            Step(TransferStationId.S08, TransferArmId.Arm2),
            Step(TransferStationId.S07, TransferArmId.Arm2, TransferStepMarker.Turnaround),
            Step(TransferStationId.S06, TransferArmId.Arm2),
            Step(TransferStationId.F01, TransferArmId.Arm1)
        ];

        Assert.True(TransferMaskRouteRules.TryValidate(
            "repeated S07",
            TransferRouteKind.InboundReturnCycle,
            steps,
            out string error),
            error);
        Assert.Equal(3, TransferMaskRouteRules.FindTurnaroundStepIndex(steps));
        Assert.Equal(
            TransferPathPhase.Inbound,
            TransferMaskRouteRules.PhaseForTargetStep(
                TransferRouteKind.InboundReturnCycle,
                steps,
                3));
        Assert.Equal(
            TransferPathPhase.Return,
            TransferMaskRouteRules.PhaseForTargetStep(
                TransferRouteKind.InboundReturnCycle,
                steps,
                4));
    }

    [Fact]
    public void S03CapabilitySupportsTheExplicitTwoArmHandoff()
    {
        TransferArmCapability capabilities =
            TransferArmCapability.Arm1 | TransferArmCapability.Arm2;

        Assert.True(TransferArmCapabilityRules.Supports(capabilities, TransferArmId.Arm1));
        Assert.True(TransferArmCapabilityRules.Supports(capabilities, TransferArmId.Arm2));
        Assert.False(TransferArmCapabilityRules.Supports(capabilities, TransferArmId.None));
    }

    [Fact]
    public void BidirectionalPathEdgeMatchesEAEBInBothDirections()
    {
        Assert.True(TransferPathEdgeRules.TryMatch(
            TransferStationId.EA,
            TransferStationId.EB,
            TransferArmId.Arm1,
            true,
            TransferStationId.EA,
            TransferStationId.EB,
            TransferArmId.Arm1,
            out bool forwardReverse));
        Assert.False(forwardReverse);

        Assert.True(TransferPathEdgeRules.TryMatch(
            TransferStationId.EA,
            TransferStationId.EB,
            TransferArmId.Arm1,
            true,
            TransferStationId.EB,
            TransferStationId.EA,
            TransferArmId.Arm1,
            out bool backwardReverse));
        Assert.True(backwardReverse);
    }

    [Fact]
    public void SceneDeclaresAllStationsAndExactlyEightConfiguredPathEdges()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn"));

        string[] stations =
        [
            "F01", "F02", "EA", "EB",
            "S03", "S04", "S05", "S06", "S07", "S08", "S09"
        ];
        foreach (string station in stations)
            Assert.Contains($"[node name=\"{station}\" type=\"Node2D\" parent=\"Stations\"", scene);

        MatchCollection pathEdges = Regex.Matches(
            scene,
            "\\[node name=\"[^\"]+\" type=\"Path2D\" parent=\"TransferPaths\"\\]");
        Assert.Equal(8, pathEdges.Count);
        Assert.Contains("Bidirectional = true", scene);
        Assert.DoesNotContain("AnimationPlayer", scene);
        Assert.DoesNotContain("Tween", scene);
        Assert.DoesNotContain(".gd\"", scene);
    }

    [Fact]
    public void S10AndS11AreDisplayOnlyLayerViewsAndDoNotChangeTransferData()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn"));
        string contracts = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs"));

        Assert.Contains(
            "[node name=\"S10\" type=\"Node2D\" parent=\"StationLayerVisuals\"]",
            scene);
        Assert.Contains(
            "[node name=\"S11\" type=\"Node2D\" parent=\"StationLayerVisuals\"]",
            scene);
        Assert.DoesNotContain(
            "[node name=\"S10\" type=\"Node2D\" parent=\"Stations\"",
            scene);
        Assert.DoesNotContain(
            "[node name=\"S11\" type=\"Node2D\" parent=\"Stations\"",
            scene);
        Assert.DoesNotContain("S10,", contracts);
        Assert.DoesNotContain("S11,", contracts);

        MatchCollection pathEdges = Regex.Matches(
            scene,
            "\\[node name=\"[^\"]+\" type=\"Path2D\" parent=\"TransferPaths\"\\]");
        Assert.Equal(8, pathEdges.Count);

        Vector2Value s06 = NodePosition(NodeBlock(scene, "S06", "Stations"));
        Vector2Value s10 = NodePosition(NodeBlock(scene, "S10", "StationLayerVisuals"));
        Vector2Value s04 = NodePosition(NodeBlock(scene, "S04", "Stations"));
        Vector2Value s11 = NodePosition(NodeBlock(scene, "S11", "StationLayerVisuals"));
        AssertClose(s10, s06);
        AssertClose(s11, s04);
    }

    [Fact]
    public void LayerTabsUseControllerDrivenWaferVisibilityWithoutTweenTiming()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn"));
        string switcher = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferStationLayerSwitcher.cs"));
        string controller = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs"));

        Assert.Contains("StationLayerSwitchers/S06S10", scene);
        Assert.Contains("StationLayerSwitchers/S04S11", scene);
        Assert.Contains("theme_type_variation = &\"StationLayerTabButton\"", scene);
        Assert.Contains("public override void _Process(double delta)", switcher);
        Assert.DoesNotContain("Tween", switcher);
        Assert.DoesNotContain("Timer", switcher);
        Assert.Contains("Controller.ProgressChanged += OnProgressChanged", switcher);
        Assert.Contains("public TransferArmId WaferCarrier => _waferCarrier;", controller);
        Assert.Contains("public TransferStationId WaferStation => _waferStation;", controller);

        Assert.True(TransferStationLayerSwitcher.ShouldHideParkedWafer(
            true,
            TransferStationId.S06,
            TransferStationId.S06,
            TransferArmId.None));
        Assert.False(TransferStationLayerSwitcher.ShouldHideParkedWafer(
            false,
            TransferStationId.S06,
            TransferStationId.S06,
            TransferArmId.None));
        Assert.False(TransferStationLayerSwitcher.ShouldHideParkedWafer(
            true,
            TransferStationId.S06,
            TransferStationId.S06,
            TransferArmId.Arm2));
        Assert.False(TransferStationLayerSwitcher.ShouldHideParkedWafer(
            true,
            TransferStationId.S04,
            TransferStationId.S06,
            TransferArmId.None));
    }

    [Fact]
    public void SerializedFullRouteMatchesTheApprovedStepAndArmSequence()
    {
        string routeText = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskDemo/Routes/full_transfer_cycle.tres"));

        int[] stations = StepValues(routeText, "Station");
        int[] arms = StepValues(routeText, "ArrivalArm");
        int[] markers = StepValues(routeText, "PhaseMarker");

        Assert.Equal(
            [
                (int)TransferStationId.F01,
                (int)TransferStationId.EA,
                (int)TransferStationId.EB,
                (int)TransferStationId.S03,
                (int)TransferStationId.S08,
                (int)TransferStationId.S07,
                (int)TransferStationId.S06,
                (int)TransferStationId.S03,
                (int)TransferStationId.F01
            ],
            stations);
        Assert.Equal([0, 1, 1, 1, 2, 2, 2, 2, 1], arms);
        Assert.Equal([0, 0, 0, 0, 0, 1, 0, 0, 0], markers);
    }

    [Fact]
    public void ParkedMaskUsesEachStationsConfiguredPlacementOrientation()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn"));
        foreach (string station in new[]
                 {
                     "F01", "F02", "EA", "EB",
                     "S03", "S04", "S05", "S06", "S07", "S08", "S09"
                 })
        {
            string block = NodeBlock(scene, station, "Stations");
            Assert.Contains("PlacementOrientation = NodePath(\"Visual\")", block);
        }

        string controller = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs"));
        Assert.Contains(
            "Wafer.GlobalRotation = station.PlacementGlobalRotation;",
            controller);
        Assert.DoesNotContain("Wafer.GlobalRotation = 0f;", controller);
    }

    [Fact]
    public void CentralJointCapIsHiddenWithoutRemovingStructuralJointMarkers()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn"));

        foreach (string arm in new[] { "Arm1", "Arm2" })
        {
            string armAssembly =
                $"Equipment/{arm}/BasePlate/ArmAssembly";
            Assert.Contains(
                "visible = false",
                AnyNodeBlock(
                    scene,
                    "Joint2Sprite",
                    $"{armAssembly}/Joint2"));
            Assert.DoesNotContain(
                "visible = false",
                AnyNodeBlock(scene, "ArmAssemblySprite", armAssembly));
            Assert.DoesNotContain(
                "visible = false",
                AnyNodeBlock(
                    scene,
                    "Joint3Sprite",
                    $"{armAssembly}/Joint2/Joint3"));
            Assert.DoesNotContain(
                "visible = false",
                AnyNodeBlock(
                    scene,
                    "Joint4Sprite",
                    $"{armAssembly}/Joint2/Joint3/Joint4"));
        }
    }

    [Fact]
    public void SceneUsesOneProductionNinetyPercentRearActionZeroProfileForBothArms()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn"));
        string controller = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs"));
        string profile = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskDemo/transfer_action_zero_profile_90.tres"));

        string root = RootNodeBlock(scene, "TransferMaskDemo");
        Assert.Contains(
            "ActionZeroProfile = ExtResource(\"24_action_profile\")",
            root);
        Assert.Contains(
            "res://PRRR_Arm/TransferMaskDemo/transfer_action_zero_profile_90.tres",
            scene);
        Assert.Contains("PickupLocalOffset = Vector2(36.9, 0)", root);
        Assert.DoesNotContain(
            "Arm2UseCompatibilityTargetBendOverride",
            root);
        Assert.DoesNotContain(
            "Arm2UseCompatibilityWristSideOverride",
            root);
        Assert.DoesNotContain(
            "Arm2UseCompatibilityTargetBendOverride",
            controller);
        Assert.DoesNotContain(
            "Arm2CompatibilityTargetBendDegrees",
            controller);
        Assert.DoesNotContain(
            "Arm2UseCompatibilityWristSideOverride",
            controller);
        Assert.DoesNotContain(
            "Arm2CompatibilityWristSide",
            controller);
        Assert.Contains(
            "ActionZeroBendToleranceDegrees { get; set; } = 0.1f",
            controller);
        Assert.DoesNotContain("MinimumActionZeroBendDegrees", root);
        Assert.Contains("Link1Length = 90.9", profile);
        Assert.Contains("Link2Length = 90.9", profile);
        Assert.Contains("ToolLocalOffset = Vector2(141.3, 0)", profile);
        Assert.Contains("BendSign = -1", profile);
        Assert.Contains("TargetBendDegrees = 150.0", profile);
        Assert.Contains("DefaultWristSide = -1", profile);
        Assert.Contains(
            "Arm2ActionZeroTcp = NodePath(\"Calibration/Arm2ActionZeroTcp\")",
            root);

        Vector2Value arm1Base = NodePosition(
            AnyNodeBlock(scene, "DockA", "Calibration/Arm1BaseAxis"));
        Vector2Value arm1ActionZero = NodePosition(
            AnyNodeBlock(scene, "Tcp", "Calibration/Arm1ActionZeroReference"));
        Vector2Value arm1Direction = NodePosition(
            AnyNodeBlock(scene, "ToolDirection", "Calibration/Arm1ActionZeroReference"));
        Vector2Value arm2Base = NodePosition(
            NodeBlock(scene, "Arm2", "Equipment"));
        Vector2Value arm2ActionZero = NodePosition(
            AnyNodeBlock(scene, "Arm2ActionZeroTcp", "Calibration"));

        const double link1 = 90.9d;
        const double link2 = 90.9d;
        const double toolOffset = 141.3d;
        double arm1Bend = BendDegrees(
            arm1Base.DistanceTo(arm1ActionZero),
            link1,
            link2,
            toolOffset);
        double arm2Bend = BendDegrees(
            arm2Base.DistanceTo(arm2ActionZero),
            link1,
            link2,
            toolOffset);

        Assert.InRange(arm1Bend, 149.99d, 150.01d);
        Assert.InRange(arm2Bend, 149.99d, 150.01d);
        Assert.True(
            arm1Base.DistanceTo(arm1ActionZero) - toolOffset < 0d,
            "Arm1 action-zero wrist must remain behind its tool direction.");
        Assert.True(
            arm2Base.DistanceTo(arm2ActionZero) - toolOffset < 0d,
            "Arm2 action-zero wrist must use the same Rear topology as Arm1.");
        AssertClose(arm1ActionZero, new Vector2Value(1094.2467d, 724d));
        AssertClose(arm1Direction, new Vector2Value(1112.2467d, 724d));
        AssertClose(arm2ActionZero, new Vector2Value(1094.2467d, 293d));
        AssertClose(
            NodePosition(AnyNodeBlock(scene, "Arm1HomeTcp", "Stations/EA")),
            new Vector2Value(126.3795d, 36.1084d));
        AssertClose(
            NodePosition(AnyNodeBlock(scene, "Arm1HomeTcp", "Stations/EB")),
            new Vector2Value(212.7622d, -44.6451d));
        AssertClose(
            NodePosition(AnyNodeBlock(scene, "Arm1HomeTcp", "Stations/F01")),
            new Vector2Value(0d, -73.7533d));
        AssertClose(
            NodePosition(AnyNodeBlock(scene, "Arm1HomeTcp", "Stations/F02")),
            new Vector2Value(0d, -72.7533d));
        AssertClose(
            NodePosition(AnyNodeBlock(scene, "Arm1HomeTcp", "Stations/S03")),
            new Vector2Value(0d, 97.7533d));
        Assert.Contains("[Export] public Marker2D Arm2ActionZeroTcp", controller);
        Assert.Contains("_arm2ActionZeroSolution.BendSign", controller);
        Assert.DoesNotContain(
            "[Export] public int Arm2ActionZeroBendSign",
            controller);
        Assert.DoesNotContain(
            "Arm2SafeRotationRadius { get; set; } = 200f",
            controller);
    }

    [Fact]
    public void ProductionArmVisualsUseIndependentNinetyPercentRasterCopies()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn"));

        foreach (string path in new[]
                 {
                     "Base_90.png", "Joint_90.png", "Arm1_90.png",
                     "Arm2_90.png", "Arm3_90.png", "EndEffector_90.png"
                 })
        {
            Assert.Contains(
                $"res://PRRR_Arm/TransferMaskDemo/Arm90/{path}",
                scene);
        }

        Assert.Equal((101, 101), PngSize("PRRR_Arm/TransferMaskDemo/Arm90/Base_90.png"));
        Assert.Equal((14, 14), PngSize("PRRR_Arm/TransferMaskDemo/Arm90/Joint_90.png"));
        Assert.Equal((130, 40), PngSize("PRRR_Arm/TransferMaskDemo/Arm90/Arm1_90.png"));
        Assert.Equal((130, 40), PngSize("PRRR_Arm/TransferMaskDemo/Arm90/Arm2_90.png"));
        Assert.Equal((130, 40), PngSize("PRRR_Arm/TransferMaskDemo/Arm90/Arm3_90.png"));
        Assert.Equal((97, 34), PngSize("PRRR_Arm/TransferMaskDemo/Arm90/EndEffector_90.png"));

        foreach (string armRoot in new[]
                 {
                     "Equipment/Arm1/BasePlate/ArmAssembly/Joint2",
                     "Equipment/Arm2/BasePlate/ArmAssembly/Joint2"
                 })
        {
            AssertClose(
                NodePosition(AnyNodeBlock(scene, "Joint3", armRoot)),
                new Vector2Value(90.9d, 0d));
            AssertClose(
                NodePosition(AnyNodeBlock(scene, "Joint4", $"{armRoot}/Joint3")),
                new Vector2Value(90.9d, 0d));
            AssertClose(
                NodePosition(AnyNodeBlock(scene, "EndEffector", $"{armRoot}/Joint3/Joint4")),
                new Vector2Value(104.4d, 0d));
        }
    }

    [Fact]
    public void ProductionStationsUseFigmaEightyPixelVisualsWithoutFoupOverlap()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn"));
        Assert.Contains(
            "res://PRRR_Arm/TransferMaskDemo/07_Station_80_Neutral.png",
            scene);
        Assert.Equal(
            (80, 80),
            PngSize("PRRR_Arm/TransferMaskDemo/07_Station_80_Neutral.png"));

        Vector2Value f01 = NodePosition(NodeBlock(scene, "F01", "Stations"));
        Vector2Value f02 = NodePosition(NodeBlock(scene, "F02", "Stations"));
        Assert.True(
            f01.DistanceTo(f02) >= 80d,
            $"F01/F02 center distance {f01.DistanceTo(f02):F3}px is smaller " +
            "than the 80px station visual extent.");
    }

    [Fact]
    public void SceneUsesOneVerticalCenterlineAndUntransformedPathEdges()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn"));
        string controller = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs"));

        Vector2Value arm1 = NodePosition(NodeBlock(scene, "Arm1", "Equipment"));
        Vector2Value arm2 = NodePosition(NodeBlock(scene, "Arm2", "Equipment"));
        Vector2Value dockA = NodePosition(
            AnyNodeBlock(scene, "DockA", "Calibration/Arm1BaseAxis"));
        Vector2Value f01 = NodePosition(NodeBlock(scene, "F01", "Stations"));
        Vector2Value s03 = NodePosition(NodeBlock(scene, "S03", "Stations"));
        Vector2Value s07 = NodePosition(NodeBlock(scene, "S07", "Stations"));

        foreach (Vector2Value point in new[] { arm1, arm2, dockA, f01, s03, s07 })
            Assert.InRange(point.X, 999.9d, 1000.1d);

        foreach (string edge in new[]
                 {
                     "F01_EA", "EA_EB", "EB_S03", "S03_F01",
                     "S03_S08", "S08_S07", "S07_S06", "S06_S03"
                 })
        {
            Assert.DoesNotContain(
                "position =",
                AnyNodeBlock(scene, edge, "TransferPaths"));
        }

        Assert.Contains(
            "CenterlineAlignmentTolerance { get; set; } = 0.1f",
            controller);
        Assert.Contains("ValidateCenterlineAlignment", controller);
        Assert.Contains("Vector2(1000, 892)", scene);
        Assert.Contains("Vector2(1000, 532)", scene);
        Assert.Contains("Vector2(1000, 71)", scene);
    }

    [Fact]
    public void ProductionArm2UsesSharedStationPlannerAndJ2OnlyHomeTransfer()
    {
        string controller = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs"));
        int start = controller.IndexOf(
            "private void TickTransferPhase()",
            StringComparison.Ordinal);
        int end = controller.IndexOf(
            "private bool TryPrepareArm1TransferMotion",
            start,
            StringComparison.Ordinal);
        Assert.True(start >= 0 && end > start);
        string activePhaseFlow = controller[start..end];

        Assert.Contains("TickArm2StationMotion(", activePhaseFlow);
        Assert.Contains("TickArm2ActionZeroTransfer();", activePhaseFlow);
        Assert.Contains("ApplyArm2StationPathSample(", activePhaseFlow);
        Assert.DoesNotContain("TickArm2PolarMotion(", activePhaseFlow);
        Assert.DoesNotContain("TickArm2FoldedHomeTransfer(", activePhaseFlow);
        Assert.Contains(
            "StationEndEffectorSpeedPxPerSecond { get; set; } = 110f",
            controller);
        Assert.Contains(
            "StationMotionRampDuration { get; set; } = 0.08f",
            controller);
        Assert.Contains("TransferArm1ActionZeroPlan.TryCreateFixedBase(", controller);
    }

    [Fact]
    public void ProductionSnapshotPublishesSignedWristSideToThePanel()
    {
        string contracts = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferMaskContracts.cs"));
        string controller = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs"));
        string panel = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferProgressPanel.cs"));

        Assert.Contains("TransferWristSideSnapshot", contracts);
        Assert.Contains("Arm1WristSide", contracts);
        Assert.Contains("Arm2WristSide", contracts);
        Assert.Contains("BuildWristSideSnapshot(", controller);
        Assert.Contains("metrics.SignedWristDistance", controller);
        Assert.Contains("σ_w=", panel);
        Assert.Contains("s_w=", panel);
        Assert.Contains("奇异位标记", panel);
    }

    private static TransferRouteStepValue Step(
        TransferStationId station,
        TransferArmId arm,
        TransferStepMarker marker = TransferStepMarker.None)
    {
        return new TransferRouteStepValue(station, arm, marker);
    }

    private static string NodeBlock(
        string scene,
        string nodeName,
        string parent)
    {
        string header =
            $"[node name=\"{nodeName}\" type=\"Node2D\" parent=\"{parent}\"";
        int start = scene.IndexOf(header, StringComparison.Ordinal);
        Assert.True(start >= 0, $"Missing scene node {parent}/{nodeName}.");
        int end = scene.IndexOf(
            "\n[node ",
            start + header.Length,
            StringComparison.Ordinal);
        return end >= 0 ? scene[start..end] : scene[start..];
    }

    private static string RootNodeBlock(string scene, string nodeName)
    {
        string header = $"[node name=\"{nodeName}\" type=\"Node2D\"";
        int start = scene.IndexOf(header, StringComparison.Ordinal);
        Assert.True(start >= 0, $"Missing root scene node {nodeName}.");
        int end = scene.IndexOf(
            "\n[node ",
            start + header.Length,
            StringComparison.Ordinal);
        return end >= 0 ? scene[start..end] : scene[start..];
    }

    private static string AnyNodeBlock(
        string scene,
        string nodeName,
        string parent)
    {
        string header = $"[node name=\"{nodeName}\"";
        int search = 0;
        while (true)
        {
            int start = scene.IndexOf(header, search, StringComparison.Ordinal);
            Assert.True(start >= 0, $"Missing scene node {parent}/{nodeName}.");
            int headerEnd = scene.IndexOf(']', start);
            Assert.True(headerEnd >= 0, $"Malformed scene node {parent}/{nodeName}.");
            string declaration = scene[start..(headerEnd + 1)];
            if (declaration.Contains(
                    $"parent=\"{parent}\"",
                    StringComparison.Ordinal))
            {
                int end = scene.IndexOf(
                    "\n[node ",
                    headerEnd,
                    StringComparison.Ordinal);
                return end >= 0 ? scene[start..end] : scene[start..];
            }
            search = headerEnd + 1;
        }
    }

    private static int[] StepValues(string text, string property)
    {
        return Regex.Matches(
                text,
                "(?ms)^\\[sub_resource type=\"Resource\" id=\"Resource_full_(\\d+)\"\\]" +
                "(.*?)(?=^\\[)")
            .Cast<Match>()
            .OrderBy(match => int.Parse(match.Groups[1].Value))
            .Select(match =>
            {
                Match value = Regex.Match(
                    match.Groups[2].Value,
                    $"(?m)^{Regex.Escape(property)} = (\\d+)$");
                return value.Success ? int.Parse(value.Groups[1].Value) : 0;
            })
            .ToArray();
    }

    private static Vector2Value NodePosition(string nodeBlock)
    {
        Match match = Regex.Match(
            nodeBlock,
            "(?m)^position = Vector2\\((?<x>-?[0-9.]+), (?<y>-?[0-9.]+)\\)$");
        Assert.True(match.Success, "Scene node has no explicit Vector2 position.");
        return new Vector2Value(
            double.Parse(match.Groups["x"].Value),
            double.Parse(match.Groups["y"].Value));
    }

    private static double BendDegrees(
        double tcpRadius,
        double link1,
        double link2,
        double toolOffset)
    {
        double wristRadius = Math.Abs(tcpRadius - toolOffset);
        double cosBend =
            (wristRadius * wristRadius - link1 * link1 - link2 * link2) /
            (2d * link1 * link2);
        return Math.Acos(Math.Clamp(cosBend, -1d, 1d)) * 180d / Math.PI;
    }

    private static (int Width, int Height) PngSize(string relativePath)
    {
        byte[] bytes = File.ReadAllBytes(RepoPath(relativePath));
        Assert.True(bytes.Length >= 24, $"PNG is truncated: {relativePath}");
        Assert.Equal(0x89, bytes[0]);
        Assert.Equal((byte)'P', bytes[1]);
        Assert.Equal((byte)'N', bytes[2]);
        Assert.Equal((byte)'G', bytes[3]);
        int width =
            (bytes[16] << 24) |
            (bytes[17] << 16) |
            (bytes[18] << 8) |
            bytes[19];
        int height =
            (bytes[20] << 24) |
            (bytes[21] << 16) |
            (bytes[22] << 8) |
            bytes[23];
        return (width, height);
    }

    private static void AssertClose(
        Vector2Value actual,
        Vector2Value expected,
        double tolerance = 0.001d)
    {
        Assert.InRange(actual.X, expected.X - tolerance, expected.X + tolerance);
        Assert.InRange(actual.Y, expected.Y - tolerance, expected.Y + tolerance);
    }

    private readonly record struct Vector2Value(double X, double Y)
    {
        public double DistanceTo(Vector2Value other)
        {
            double x = other.X - X;
            double y = other.Y - Y;
            return Math.Sqrt(x * x + y * y);
        }
    }

    private static string RepoPath(string relativePath)
    {
        DirectoryInfo? current = new(AppContext.BaseDirectory);
        while (current != null && !File.Exists(Path.Combine(current.FullName, "project.godot")))
            current = current.Parent;
        Assert.NotNull(current);
        return Path.Combine(
            current!.FullName,
            relativePath.Replace('/', Path.DirectorySeparatorChar));
    }
}
