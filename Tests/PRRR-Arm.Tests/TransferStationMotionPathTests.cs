using Godot;
using Xunit;

public sealed class TransferStationMotionPathTests
{
    private static readonly PlanarArmGeometry Geometry =
        new(101f, 101f, new Vector2(157f, 0f), 0.5f);

    [Fact]
    public void F01UsesCenteredRadialMotionAndReachesTheStation()
    {
        Vector2 baseGlobal = new(983f, 724f);
        PlanarJointPose park = ParkPose(baseGlobal, new Vector2(1241f, 724f), 1);

        Assert.True(TransferStationMotionPlanner.TryBuild(
            baseGlobal,
            new Vector2(983f, 892f),
            new Vector2(983f, 854f),
            new Vector2(983f, 832f),
            park,
            1,
            Settings(),
            out TransferStationMotionPath path,
            out string error), error);

        Assert.True(path.IsCentered);
        Assert.Equal(TransferMotionSegmentKind.Centered, path.Sample(0.5f).Kind);
        Assert.InRange(
            path.Sample(1f).TcpGlobal.DistanceTo(new Vector2(983f, 892f)),
            0f,
            2f);
    }

    [Fact]
    public void EAUsesRadialTransitionInlineAndBuildsFiniteArcLength()
    {
        Vector2 baseGlobal = new(983f, 724f);
        PlanarJointPose park = ParkPose(baseGlobal, new Vector2(1241f, 724f), 1);

        Assert.True(TransferStationMotionPlanner.TryBuild(
            baseGlobal,
            new Vector2(783f, 662f),
            new Vector2(859f, 686f),
            new Vector2(795f, 662f),
            park,
            1,
            Settings(),
            out TransferStationMotionPath path,
            out string error), error);

        Assert.False(path.IsCentered);
        Assert.True(path.TotalLength > 0f);
        Assert.Equal(TransferMotionSegmentKind.Radial, path.Sample(0f).Kind);
        Assert.Equal(TransferMotionSegmentKind.Inline, path.Sample(1f).Kind);
        Assert.Equal(new Vector2(783f, 662f), path.Sample(1f).TcpGlobal);
    }

    [Fact]
    public void Arm1PathPlannerDoesNotStretchTheWholePathFromAPeakJointDerivative()
    {
        string planner = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs"));
        string controller = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs"));

        Assert.DoesNotContain("1.18f", planner);
        Assert.DoesNotContain("RequiredDuration", planner);
        Assert.DoesNotContain("path.RequiredDuration", controller);
    }

    [Fact]
    public void EBUsesItsConfiguredNegativeBendWithoutInvalidSamples()
    {
        Vector2 baseGlobal = new(1088f, 724f);
        PlanarJointPose park = ParkPose(baseGlobal, new Vector2(1346f, 724f), 1);

        Assert.True(TransferStationMotionPlanner.TryBuild(
            baseGlobal,
            new Vector2(783f, 788f),
            new Vector2(961f, 751f),
            new Vector2(843f, 788f),
            park,
            -1,
            Settings(),
            out TransferStationMotionPath path,
            out string error), error);

        for (int i = 0; i <= 100; i++)
        {
            TransferStationMotionSample sample = path.Sample(i / 100f);
            Assert.True(float.IsFinite(sample.TcpGlobal.X));
            Assert.True(float.IsFinite(sample.TcpGlobal.Y));
            Assert.True(float.IsFinite(sample.ToolAngle));
        }
    }

    [Fact]
    public void S03CanonicalActionZeroBuildsOnePureRadialSegment()
    {
        Vector2 baseGlobal = new(983f, 724f);
        Vector2 target = new(999f, 532f);
        Vector2 inlineStart = new(994f, 592f);
        Vector2 motionDirection = (target - inlineStart).Normalized();
        const float actionZeroRadius = 104.71855f;
        Vector2 home = baseGlobal + motionDirection * actionZeroRadius;
        float canonicalJ3 = Mathf.DegToRad(-150f);
        float canonicalJ4 = Mathf.DegToRad(-105f);
        PlanarJointPose canonical = new(
            motionDirection.Angle() - canonicalJ3 - canonicalJ4,
            canonicalJ3,
            canonicalJ4);

        Assert.True(TransferStationMotionPlanner.TryBuild(
            baseGlobal,
            target,
            home,
            inlineStart,
            canonical,
            -1,
            Settings(),
            out TransferStationMotionPath path,
            out string error), error);

        Assert.True(path.IsCentered);
        for (int i = 0; i <= 100; i++)
        {
            TransferStationMotionSample sample = path.Sample(i / 100f);
            Assert.Equal(TransferMotionSegmentKind.Centered, sample.Kind);
            Assert.True(sample.HasJointPose);
        }

        PlanarJointPose start = path.Sample(0f).Joints;
        PlanarJointPose end = path.Sample(1f).Joints;
        float deltaJ2 = end.Theta1 - start.Theta1;
        Assert.Equal(-2f * deltaJ2, end.Theta2 - start.Theta2, 4);
        Assert.Equal(deltaJ2, end.Theta3 - start.Theta3, 4);
        Assert.InRange(path.Sample(1f).TcpGlobal.DistanceTo(target), 0f, 2f);

        string controller = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs"));
        Assert.Contains("extending ? pathT : 1f - pathT", controller);
    }

    [Fact]
    public void Arm2SharedRearActionZeroCrossesTheFoldOnceAtEveryRouteStation()
    {
        var profile = new TransferActionZeroProfileValue(
            101f,
            101f,
            new Vector2(157f, 0f),
            0.5f,
            -1,
            150f,
            TransferActionZeroWristSide.Rear,
            Vector2.Right,
            0.5f);
        Assert.True(TransferActionZeroResolver.TryResolve(
            profile,
            TransferActionZeroCompatibilityOverride.None,
            out TransferActionZeroSolution actionZero,
            out string profileError), profileError);

        Vector2 baseGlobal = new(1000f, 293f);
        Vector2[] stations =
        {
            new(1000f, 532f),
            new(1190f, 182f),
            new(1000f, 71f),
            new(808f, 181f)
        };
        foreach (Vector2 station in stations)
        {
            Vector2 direction = (station - baseGlobal).Normalized();
            float rotation = Mathf.AngleDifference(
                actionZero.LocalToolDirection.Angle(),
                direction.Angle());
            PlanarJointPose homeJoints = new(
                actionZero.LocalJointPose.Theta1 + rotation,
                actionZero.LocalJointPose.Theta2,
                actionZero.LocalJointPose.Theta3);
            Vector2 home = PlanarArmKinematics.Forward(
                actionZero.Geometry,
                homeJoints,
                baseGlobal);

            Assert.True(TransferStationMotionPlanner.TryBuild(
                baseGlobal,
                station,
                home,
                baseGlobal,
                homeJoints,
                actionZero.BendSign,
                Settings(wristSingularityMargin: 20f),
                out TransferStationMotionPath path,
                out string pathError), pathError);
            Assert.True(path.IsCentered);

            int previousSide = -1;
            int crossings = 0;
            for (int i = 0; i <= 400; i++)
            {
                TransferStationMotionSample sample = path.Sample(i / 400f);
                Assert.True(sample.HasJointPose);
                Vector2 wrist = PlanarArmKinematics.WristPosition(
                    actionZero.Geometry,
                    sample.Joints,
                    baseGlobal);
                float signed = (wrist - baseGlobal).Dot(direction);
                int side = signed < -0.5f ? -1 : signed > 0.5f ? 1 : 0;
                if (side != 0 && previousSide != 0 && side != previousSide)
                    crossings++;
                if (side != 0)
                    previousSide = side;
            }

            Assert.Equal(1, crossings);
            Assert.InRange(
                path.Sample(1f).TcpGlobal.DistanceTo(station),
                0f,
                2f);
            Assert.True(ArcLengthMotionProfile.TryCreate(
                path.TotalLength,
                110f,
                0.08f,
                out ArcLengthMotionProfile timing,
                out string timingError), timingError);
            Assert.True(timing.Duration > 0.08f);
        }
    }

    [Fact]
    public void Arm2FixedBaseHomeTransferChangesOnlyJoint2()
    {
        PlanarJointPose canonical = new(
            Mathf.DegToRad(-105f),
            Mathf.DegToRad(-150f),
            Mathf.DegToRad(-105f));
        PlanarJointPose target = new(
            canonical.Theta1 + Mathf.DegToRad(60f),
            canonical.Theta2,
            canonical.Theta3);

        Assert.True(TransferArm1ActionZeroPlan.TryCreateFixedBase(
            new Vector2(1000f, 293f),
            canonical,
            target,
            canonical,
            Mathf.DegToRad(0.1f),
            Mathf.DegToRad(90f),
            out TransferArm1ActionZeroPlan plan,
            out string error), error);
        Assert.False(plan.HasBaseTranslation);
        for (int i = 0; i <= 100; i++)
        {
            PlanarJointPose sample = plan.SampleJoints(i / 100f);
            Assert.Equal(canonical.Theta2, sample.Theta2, 6);
            Assert.Equal(canonical.Theta3, sample.Theta3, 6);
        }
    }

    [Fact]
    public void EAPathMaintainsFrameContinuityAtConfiguredTcpSpeed()
    {
        Vector2 baseGlobal = new(983f, 724f);
        PlanarJointPose park = ParkPose(
            baseGlobal,
            new Vector2(1241f, 724f),
            -1);
        Assert.True(TransferStationMotionPlanner.TryBuild(
            baseGlobal,
            new Vector2(783f, 662f),
            new Vector2(859f, 686f),
            new Vector2(795f, 662f),
            park,
            1,
            Settings(wristSingularityMargin: 20f),
            out TransferStationMotionPath path,
            out string buildError), buildError);
        Assert.True(ArcLengthMotionProfile.TryCreate(
            path.TotalLength,
            110f,
            0.08f,
            out ArcLengthMotionProfile profile,
            out string timingError), timingError);

        PlanarJointPose previous = path.HomeJoints;
        float maximumStep = 0f;
        TransferMotionSegmentKind maximumKind = default;
        Vector2 maximumTcp = Vector2.Zero;
        Vector2 previousMaximumTcp = Vector2.Zero;
        PlanarJointPose previousMaximumPose = PlanarJointPose.Zero;
        PlanarJointPose maximumPose = PlanarJointPose.Zero;
        int maximumFrame = 0;
        Vector2 previousTcp = path.Sample(0f).TcpGlobal;
        int frames = Mathf.CeilToInt(profile.Duration * 60f);
        for (int frame = 0; frame <= frames; frame++)
        {
            float elapsed = Mathf.Min(frame / 60f, profile.Duration);
            TransferStationMotionSample sample = path.Sample(
                profile.NormalizedDistanceAtElapsed(elapsed));
            PlanarJointPose pose;
            if (sample.HasJointPose)
            {
                pose = sample.Joints;
            }
            else
            {
                PlanarIkResult result = PlanarArmKinematics.Solve(
                    Geometry,
                    sample.TcpGlobal,
                    path.BaseGlobal,
                    sample.ToolAngle,
                    previous,
                    path.PreferredBendSign,
                    PlanarJointLimits.Unbounded,
                    path.MotionDirection,
                    true);
                Assert.True(result.Success);
                Assert.False(result.WasProjected);
                pose = result.Pose;
            }

            float step = Mathf.RadToDeg(Mathf.Max(
                Mathf.Abs(pose.Theta1 - previous.Theta1),
                Mathf.Max(
                    Mathf.Abs(pose.Theta2 - previous.Theta2),
                    Mathf.Abs(pose.Theta3 - previous.Theta3))));
            if (step > maximumStep)
            {
                maximumStep = step;
                maximumKind = sample.Kind;
                maximumTcp = sample.TcpGlobal;
                previousMaximumTcp = previousTcp;
                previousMaximumPose = previous;
                maximumPose = pose;
                maximumFrame = frame;
            }
            previousTcp = sample.TcpGlobal;
            previous = pose;
        }

        Assert.True(
            maximumStep <= 15f,
            $"Maximum frame step {maximumStep:F2} degrees in {maximumKind} " +
            $"at frame {maximumFrame}, TCP {previousMaximumTcp}->{maximumTcp}, " +
            $"joints ({Mathf.RadToDeg(previousMaximumPose.Theta1):F1}," +
            $"{Mathf.RadToDeg(previousMaximumPose.Theta2):F1}," +
            $"{Mathf.RadToDeg(previousMaximumPose.Theta3):F1})->" +
            $"({Mathf.RadToDeg(maximumPose.Theta1):F1}," +
            $"{Mathf.RadToDeg(maximumPose.Theta2):F1}," +
            $"{Mathf.RadToDeg(maximumPose.Theta3):F1}).");
    }

    [Fact]
    public void SceneProvidesEditableHomeAndInlineMarkersForEveryArm1Station()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn"));

        foreach (string station in new[] { "F01", "F02", "EA", "EB", "S03" })
        {
            string block = NodeBlock(scene, station, "Stations");
            Assert.Contains("Arm1HomeTcp = NodePath(\"Arm1HomeTcp\")", block);
            Assert.Contains("Arm1InlineStart = NodePath(\"Arm1InlineStart\")", block);
            Assert.DoesNotContain("Arm1BendSign", block);
            Assert.Contains(
                $"type=\"Marker2D\" parent=\"Stations/{station}\"",
                scene);
        }

        string profile = File.ReadAllText(RepoPath(
            "PRRR_Arm/ActionZero/transfer_action_zero_profile.tres"));
        Assert.Contains("BendSign = -1", profile);
    }

    [Fact]
    public void Arm1RouteValidationDoesNotRequireAPath2DEdge()
    {
        string controller = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs"));
        int methodStart = controller.IndexOf(
            "private bool ValidateRouteLeg",
            StringComparison.Ordinal);
        int methodEnd = controller.IndexOf(
            "private bool TryValidateArm2PoseEnvelope",
            methodStart,
            StringComparison.Ordinal);
        string method = controller[methodStart..methodEnd];
        int arm1Return = method.IndexOf(
            "if (arm == TransferArmId.Arm1)",
            StringComparison.Ordinal);
        int findEdge = method.IndexOf("FindEdge(", StringComparison.Ordinal);

        Assert.True(arm1Return >= 0);
        Assert.True(findEdge > arm1Return);
        Assert.Contains("return true;", method[arm1Return..findEdge]);
    }

    [Fact]
    public void InvalidOrDegenerateStationCalibrationStopsPathConstruction()
    {
        Vector2 baseGlobal = new(983f, 724f);
        PlanarJointPose park = ParkPose(baseGlobal, new Vector2(1241f, 724f), 1);

        Assert.False(TransferStationMotionPlanner.TryBuild(
            baseGlobal,
            new Vector2(783f, 662f),
            new Vector2(859f, 686f),
            new Vector2(783f, 662f),
            park,
            1,
            Settings(),
            out _,
            out string zeroDirectionError));
        Assert.Contains("non-zero", zeroDirectionError);

        Assert.False(TransferStationMotionPlanner.TryBuild(
            baseGlobal,
            new Vector2(float.NaN, 662f),
            new Vector2(859f, 686f),
            new Vector2(795f, 662f),
            park,
            1,
            Settings(),
            out _,
            out string finiteError));
        Assert.Contains("non-finite", finiteError);

        Assert.False(TransferStationMotionPlanner.TryBuild(
            baseGlobal,
            new Vector2(983f, 892f),
            new Vector2(983f, 854f),
            new Vector2(983f, 832f),
            park,
            1,
            Settings(maxRadialTravelDegrees: 1f),
            out _,
            out string radialError));
        Assert.Contains("misses", radialError);
    }

    [Fact]
    public void SceneSelectsTheDownwardFoldedParkBranch()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn"));
        Assert.Contains("Arm1ParkBendSign = -1", scene);

        Vector2 baseGlobal = new(983f, 724f);
        PlanarJointPose park = ParkPose(baseGlobal, new Vector2(1241f, 724f), -1);
        Vector2 joint3 =
            baseGlobal +
            new Vector2(Mathf.Cos(park.Theta1), Mathf.Sin(park.Theta1)) *
            Geometry.Link1Length;
        Assert.True(joint3.Y > baseGlobal.Y);
        Assert.Equal(-1, PlanarArmKinematics.PhysicalBendSign(park.Theta2));
    }

    private static TransferStationMotionSettings Settings(
        float maxRadialTravelDegrees = 85f,
        float wristSingularityMargin = 40f)
    {
        return new TransferStationMotionSettings(
            Geometry,
            8f,
            35f,
            24f,
            0.42f,
            wristSingularityMargin,
            Mathf.DegToRad(maxRadialTravelDegrees),
            2f,
            Mathf.DegToRad(170f),
            160);
    }

    private static PlanarJointPose ParkPose(
        Vector2 baseGlobal,
        Vector2 targetGlobal,
        int bendSign)
    {
        PlanarIkResult result = PlanarArmKinematics.Solve(
            Geometry,
            targetGlobal,
            baseGlobal,
            0f,
            PlanarJointPose.Zero,
            bendSign,
            PlanarJointLimits.Unbounded,
            Vector2.Right,
            true);
        Assert.True(result.Success);
        Assert.False(result.WasProjected);
        return result.Pose;
    }

    private static string NodeBlock(string scene, string nodeName, string parent)
    {
        string header =
            $"[node name=\"{nodeName}\" type=\"Node2D\" parent=\"{parent}\"";
        int start = scene.IndexOf(header, StringComparison.Ordinal);
        Assert.True(start >= 0);
        int end = scene.IndexOf("\n[node ", start + header.Length, StringComparison.Ordinal);
        return end >= 0 ? scene[start..end] : scene[start..];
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
