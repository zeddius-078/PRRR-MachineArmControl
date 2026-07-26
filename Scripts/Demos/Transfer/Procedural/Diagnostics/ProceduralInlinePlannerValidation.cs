using Godot;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

public partial class ProceduralInlinePlannerValidation : Node
{
    private const string DemoScenePath =
        "res://PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn";
    private const string OutputPath =
        "res://output/inline_planner/validation_results.csv";
    private static readonly BindingFlags PrivateInstance =
        BindingFlags.Instance | BindingFlags.NonPublic;

    private readonly Scenario[] _scenarios =
    {
        new("center_right", 0, 500, 0, 180, 180),
        new("center_top", 1, 480, 0, 180, 180),
        new("center_left", 2, 480, 0, 180, 180),
        new("center_bottom", 3, 500, 0, 180, 180),
        new("problem_right_negative", 0, 500, -160, 145, 180),
        new("right_positive", 0, 500, 160, 145, 180),
        new("top_positive_preset", 1, 480, 150, 145, 180),
        new("top_negative", 1, 480, -150, 145, 180),
        new("left_negative_preset", 2, 480, -150, 145, 180),
        new("left_positive", 2, 480, 150, 145, 180),
        new("bottom_positive_preset", 3, 500, 140, 145, 180),
        new("bottom_negative", 3, 500, -140, 145, 180),
        // Target wrist margin is about 15 px: close to, but still inside, the true 336 px IK ring.
        new("near_maximum_reach", 0, 520, -190, 145, 180),
        new("minimum_inline_stroke", 0, 500, -160, 96, 180, false, true),
        new("maximum_inline_stroke", 0, 500, -160, 230, 180),
        new("near_parallel_lines", 0, 500, 9, 145, 180, true),
        new("intersection_near_home", 0, 350, 220, 230, 180),
        new("intersection_near_station", 0, 500, 220, 96, 180, false, true)
    };

    public override async void _Ready()
    {
        try
        {
            PackedScene packed = GD.Load<PackedScene>(DemoScenePath);
            if (packed == null)
                throw new InvalidOperationException($"Cannot load {DemoScenePath}.");

            ProceduralTransferController controller =
                packed.Instantiate<ProceduralTransferController>();
            AddChild(controller);
            await ProcessFrames(3);

            List<ValidationRow> rows = new();
            foreach (Scenario scenario in _scenarios)
            {
                rows.Add(EvaluateScenario(
                    controller,
                    scenario,
                    ProceduralTransferController.InlinePlannerMode.Legacy));
                rows.Add(EvaluateScenario(
                    controller,
                    scenario,
                    ProceduralTransferController.InlinePlannerMode.TangentIntersectionOptimized));
            }

            ValidateModeSwitchReproducibility(controller, rows);
            ValidateOrientationModes(controller, rows);
            ValidateProblemStationImprovement(rows);
            SaveCsv(rows);

            int failed = 0;
            foreach (ValidationRow row in rows)
            {
                if (!row.Passed)
                    failed++;
                GD.Print(row.ToLogLine());
            }

            GD.Print(
                $"[InlinePlannerValidation] COMPLETE rows={rows.Count}, failed={failed}, " +
                $"output={ProjectSettings.GlobalizePath(OutputPath)}");
            GetTree().Quit(failed == 0 ? 0 : 1);
        }
        catch (Exception exception)
        {
            GD.PrintErr($"[InlinePlannerValidation] FAIL: {exception}");
            GetTree().Quit(1);
        }
    }

    private async Task ProcessFrames(int count)
    {
        for (int i = 0; i < count; i++)
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
    }

    private static ValidationRow EvaluateScenario(
        ProceduralTransferController controller,
        Scenario scenario,
        ProceduralTransferController.InlinePlannerMode mode)
    {
        SetControllerScenario(controller, scenario, mode);
        ProceduralInlinePlannerBaselineProbe.ProbeResult probe =
            ProceduralInlinePlannerBaselineProbe.Evaluate(controller);
        probe.Mode = mode.ToString();
        probe.Side = SideName(scenario.Side);
        probe.AxisDistance = scenario.AxisDistance;
        probe.LateralOffset = scenario.Offset;
        probe.InlineStroke = scenario.InlineStroke;
        probe.HomeRadius = scenario.HomeRadius;

        BoundaryMetrics boundary = EvaluateBoundaries(controller);
        RadialMobilityMetrics radialMobility =
            EvaluateRadialDirectionalMobility(controller);
        bool usedFallback = GetField<bool>(controller, "_plannerUsedLegacyFallback");
        float plannerIkReachMargin = GetSelectedPlannerMetric(
            controller,
            "MinimumIkReachMargin");
        bool centered = Mathf.Abs(scenario.Offset) <= controller.CenterLineTolerance;
        bool expectedFallback =
            mode == ProceduralTransferController.InlinePlannerMode.TangentIntersectionOptimized &&
            scenario.ExpectOptimizedFallback;
        List<string> failures = new();

        if (probe.UnreachableSampleCount != 0)
            failures.Add($"unreachable={probe.UnreachableSampleCount}");
        if (probe.MaximumAdjacentJointDeltaDeg > 5f)
            failures.Add($"jointStep={probe.MaximumAdjacentJointDeltaDeg:F2}deg");
        if (boundary.MaximumPositionGap > 0.05f)
            failures.Add($"positionGap={boundary.MaximumPositionGap:F4}px");
        if (boundary.MaximumTangentErrorDeg > 0.05f)
            failures.Add($"tangentError={boundary.MaximumTangentErrorDeg:F4}deg");
        if (boundary.MaximumEndpointCurvature > 0.00001f)
            failures.Add($"endpointCurvature={boundary.MaximumEndpointCurvature:F7}");
        if (radialMobility.HasAnalyticRadialSegment &&
            radialMobility.MinimumDirectionalGain < 10f)
        {
            failures.Add(
                $"radialDirectionalGain={radialMobility.MinimumDirectionalGain:F2}px/rad");
        }
        if (radialMobility.HasAnalyticRadialSegment &&
            radialMobility.MaximumTangentErrorDeg > 0.05f)
        {
            failures.Add(
                $"radialTangentError={radialMobility.MaximumTangentErrorDeg:F4}deg");
        }
        if (radialMobility.HasAnalyticRadialSegment &&
            radialMobility.MaximumJointRatioError > 0.001f)
        {
            failures.Add(
                $"radialJointRatioError={radialMobility.MaximumJointRatioError:F6}");
        }
        if (boundary.SelfIntersects)
            failures.Add("selfIntersection");
        if (!boundary.MonotonicTowardStation)
            failures.Add("nonMonotonicStationMotion");
        if (!centered && probe.InlineLength < controller.MinimumInlineSafetyLength - 0.5f)
            failures.Add($"inlineLength={probe.InlineLength:F2}px");
        if (centered && probe.SegmentCount != 1)
            failures.Add($"centeredSegments={probe.SegmentCount}");
        if (!centered && probe.SegmentCount != 3)
            failures.Add($"offsetSegments={probe.SegmentCount}");
        if (mode == ProceduralTransferController.InlinePlannerMode.Legacy && usedFallback)
            failures.Add("legacyMarkedAsFallback");
        if (mode == ProceduralTransferController.InlinePlannerMode.TangentIntersectionOptimized &&
            usedFallback != expectedFallback)
        {
            failures.Add(
                expectedFallback ? "expectedFallbackMissing" : "unexpectedFallback");
        }
        if (mode == ProceduralTransferController.InlinePlannerMode.TangentIntersectionOptimized &&
            !usedFallback &&
            probe.InflectionCount > (scenario.AllowSingleInflection ? 1 : 0))
        {
            failures.Add($"optimizedInflections={probe.InflectionCount}");
        }
        if (mode == ProceduralTransferController.InlinePlannerMode.TangentIntersectionOptimized &&
            !usedFallback &&
            !centered &&
            plannerIkReachMargin < controller.PlannerMinimumIkReachMargin - 0.01f)
        {
            failures.Add($"plannerIkMargin={plannerIkReachMargin:F2}px");
        }
        if (mode == ProceduralTransferController.InlinePlannerMode.TangentIntersectionOptimized &&
            !usedFallback &&
            controller.OptimizedTransitionOrientation ==
                ProceduralTransferController.TransitionOrientationMode.FollowPathTangent &&
            boundary.MaximumToolTangentMismatchDeg > 0.05f)
        {
            failures.Add(
                $"toolTangentMismatch={boundary.MaximumToolTangentMismatchDeg:F4}deg");
        }

        return new ValidationRow(
            scenario,
            mode,
            probe,
            boundary,
            radialMobility,
            usedFallback,
            plannerIkReachMargin,
            mode == ProceduralTransferController.InlinePlannerMode.TangentIntersectionOptimized
                ? controller.OptimizedTransitionOrientation.ToString()
                : "Legacy",
            failures);
    }

    private static void SetControllerScenario(
        ProceduralTransferController controller,
        Scenario scenario,
        ProceduralTransferController.InlinePlannerMode mode)
    {
        controller.InlinePlanner = mode;
        controller.HomeRadius = scenario.HomeRadius;
        SetField(controller, "_stationSide", scenario.Side);
        SetField(controller, "_axisDistance", scenario.AxisDistance);
        SetField(controller, "_lateralOffset", scenario.Offset);
        SetField(controller, "_inlineStroke", scenario.InlineStroke);
        RequireMethod(typeof(ProceduralTransferController), "ClampStationParameters")
            .Invoke(controller, null);
        RequireMethod(typeof(ProceduralTransferController), "BuildPath")
            .Invoke(controller, null);
        RequireMethod(typeof(ProceduralTransferController), "ApplyHomePose")
            .Invoke(controller, null);
    }

    private static BoundaryMetrics EvaluateBoundaries(
        ProceduralTransferController controller)
    {
        IList segments = GetField<IList>(controller, "_segments");
        Vector2 motionDirection = GetField<Vector2>(controller, "_motionDir");
        MethodInfo sampleSegment = RequireMethod(
            typeof(ProceduralTransferController),
            "SampleSegment");
        BoundaryMetrics metrics = new()
        {
            MonotonicTowardStation = true
        };

        for (int i = 1; i < segments.Count; i++)
        {
            Vector2 previousEnd = SegmentVector(segments[i - 1], "B");
            Vector2 currentStart = SegmentVector(segments[i], "A");
            metrics.MaximumPositionGap = Mathf.Max(
                metrics.MaximumPositionGap,
                previousEnd.DistanceTo(currentStart));
        }

        for (int i = 0; i < segments.Count; i++)
        {
            object segment = segments[i];
            string kind = SegmentField(segment, "Kind").ToString();
            if (kind != "Transition")
                continue;

            Vector2 p0 = SegmentVector(segment, "A");
            Vector2 p1 = SegmentVector(segment, "Control1");
            Vector2 p2 = SegmentVector(segment, "Control2");
            Vector2 p3 = SegmentVector(segment, "Control3");
            Vector2 p4 = SegmentVector(segment, "Control4");
            Vector2 p5 = SegmentVector(segment, "B");
            Vector2 startDerivative = QuinticDerivative(p0, p1, p2, p3, p4, p5, 0f);
            Vector2 endDerivative = QuinticDerivative(p0, p1, p2, p3, p4, p5, 1f);
            Vector2 startDirection = i > 0
                ? (SegmentVector(segments[i - 1], "B") -
                   SegmentVector(segments[i - 1], "A")).Normalized()
                : startDerivative.Normalized();
            Vector2 endDirection = i + 1 < segments.Count
                ? (SegmentVector(segments[i + 1], "B") -
                   SegmentVector(segments[i + 1], "A")).Normalized()
                : endDerivative.Normalized();
            metrics.MaximumTangentErrorDeg = Mathf.Max(
                metrics.MaximumTangentErrorDeg,
                Mathf.Abs(Mathf.RadToDeg(
                    AngleDelta(startDirection.Angle(), startDerivative.Angle()))));
            metrics.MaximumTangentErrorDeg = Mathf.Max(
                metrics.MaximumTangentErrorDeg,
                Mathf.Abs(Mathf.RadToDeg(
                    AngleDelta(endDirection.Angle(), endDerivative.Angle()))));

            Vector2 startSecond = QuinticSecondDerivative(p0, p1, p2, p3, p4, p5, 0f);
            Vector2 endSecond = QuinticSecondDerivative(p0, p1, p2, p3, p4, p5, 1f);
            metrics.MaximumEndpointCurvature = Mathf.Max(
                metrics.MaximumEndpointCurvature,
                Mathf.Abs(Curvature(startDerivative, startSecond)));
            metrics.MaximumEndpointCurvature = Mathf.Max(
                metrics.MaximumEndpointCurvature,
                Mathf.Abs(Curvature(endDerivative, endSecond)));

            const int steps = 256;
            Vector2[] points = new Vector2[steps + 1];
            float previousAxis = p0.Dot(motionDirection);
            points[0] = p0;
            for (int step = 1; step <= steps; step++)
            {
                float t = step / (float)steps;
                Vector2 point = QuinticPoint(p0, p1, p2, p3, p4, p5, t);
                Vector2 derivative = QuinticDerivative(p0, p1, p2, p3, p4, p5, t);
                object poseSample = sampleSegment.Invoke(
                    controller,
                    new[] { segment, (object)t });
                float toolAngle = (float)RequireField(
                    poseSample.GetType(),
                    "Angle").GetValue(poseSample);
                metrics.MaximumToolTangentMismatchDeg = Mathf.Max(
                    metrics.MaximumToolTangentMismatchDeg,
                    Mathf.Abs(Mathf.RadToDeg(
                        AngleDelta(derivative.Angle(), toolAngle))));
                float axis = point.Dot(motionDirection);
                if (axis + 0.001f < previousAxis)
                    metrics.MonotonicTowardStation = false;
                previousAxis = axis;
                points[step] = point;
            }

            metrics.SelfIntersects |= PolylineSelfIntersects(points);
        }

        return metrics;
    }

    private static RadialMobilityMetrics EvaluateRadialDirectionalMobility(
        ProceduralTransferController controller)
    {
        IList segments = GetField<IList>(controller, "_segments");
        MethodInfo segmentPosition = RequireMethod(
            typeof(ProceduralTransferController),
            "SegmentPosition");
        RadialMobilityMetrics metrics = new()
        {
            MinimumDirectionalGain = float.PositiveInfinity
        };

        foreach (object segment in segments)
        {
            string kind = SegmentField(segment, "Kind").ToString();
            bool hasJointPose = (bool)SegmentField(segment, "HasJointPose");
            if (!hasJointPose || kind is not ("Radial" or "Centered"))
                continue;

            float j2A = (float)SegmentField(segment, "J2A");
            float j3A = (float)SegmentField(segment, "J3A");
            float j4A = (float)SegmentField(segment, "J4A");
            float j2B = (float)SegmentField(segment, "J2B");
            float j3B = (float)SegmentField(segment, "J3B");
            float j4B = (float)SegmentField(segment, "J4B");
            float radialParameterSpan = j2B - j2A;
            if (Mathf.Abs(radialParameterSpan) < 0.000001f)
                continue;

            metrics.HasAnalyticRadialSegment = true;
            float j3Ratio = (j3B - j3A) / radialParameterSpan;
            float j4Ratio = (j4B - j4A) / radialParameterSpan;
            metrics.MaximumJointRatioError = Mathf.Max(
                Mathf.Abs(j3Ratio + 2f),
                Mathf.Abs(j4Ratio - 1f));

            Vector2 start = InvokeSegmentPosition(
                controller,
                segmentPosition,
                segment,
                0f);
            Vector2 end = InvokeSegmentPosition(
                controller,
                segmentPosition,
                segment,
                1f);
            Vector2 radialDirection = (end - start).Normalized();
            const int steps = 1024;
            // 单精度FK在极小差分下会放大舍入误差；0.005仍远小于轨迹尺度，
            // 且能稳定测量解析径向直线的方向导数。
            const float differenceStep = 0.01f;
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float beforeT = Mathf.Max(0f, t - differenceStep);
                float afterT = Mathf.Min(1f, t + differenceStep);
                if (afterT - beforeT < 0.000001f)
                    continue;

                Vector2 before = InvokeSegmentPosition(
                    controller,
                    segmentPosition,
                    segment,
                    beforeT);
                Vector2 after = InvokeSegmentPosition(
                    controller,
                    segmentPosition,
                    segment,
                    afterT);
                Vector2 derivativeByT = (after - before) / (afterT - beforeT);
                Vector2 derivativeByRadialParameter =
                    derivativeByT / radialParameterSpan;
                float directionalGain = derivativeByRadialParameter.Length();
                metrics.MinimumDirectionalGain = Mathf.Min(
                    metrics.MinimumDirectionalGain,
                    directionalGain);
                if (directionalGain > 0.000001f)
                {
                    metrics.MaximumTangentErrorDeg = Mathf.Max(
                        metrics.MaximumTangentErrorDeg,
                        Mathf.Abs(Mathf.RadToDeg(AngleDelta(
                            radialDirection.Angle(),
                            derivativeByRadialParameter.Angle()))));
                }
            }

            float maximumRatio = Mathf.Max(
                1f,
                Mathf.Max(Mathf.Abs(j3Ratio), Mathf.Abs(j4Ratio)));
            metrics.MaximumJointRateAt500DegPerSecond =
                Mathf.RadToDeg(
                    maximumRatio * 500f /
                    Mathf.Max(metrics.MinimumDirectionalGain, 0.001f));
            metrics.MaximumJointRateAt1200DegPerSecond =
                Mathf.RadToDeg(
                    maximumRatio * 1200f /
                    Mathf.Max(metrics.MinimumDirectionalGain, 0.001f));
            break;
        }

        if (!metrics.HasAnalyticRadialSegment)
            metrics.MinimumDirectionalGain = float.NaN;
        return metrics;
    }

    private static void ValidateModeSwitchReproducibility(
        ProceduralTransferController controller,
        List<ValidationRow> rows)
    {
        Scenario problem = new(
            "mode_switch_problem",
            0,
            500,
            -160,
            145,
            180);
        ValidationRow firstLegacy = EvaluateScenario(
            controller,
            problem,
            ProceduralTransferController.InlinePlannerMode.Legacy);
        ValidationRow optimized = EvaluateScenario(
            controller,
            problem,
            ProceduralTransferController.InlinePlannerMode.TangentIntersectionOptimized);
        ValidationRow secondLegacy = EvaluateScenario(
            controller,
            problem,
            ProceduralTransferController.InlinePlannerMode.Legacy);
        if (Mathf.Abs(
                firstLegacy.Probe.TotalPathLength -
                secondLegacy.Probe.TotalPathLength) > 0.01f ||
            Mathf.Abs(
                firstLegacy.Probe.TransitionLength -
                secondLegacy.Probe.TransitionLength) > 0.01f)
        {
            secondLegacy.Failures.Add("legacyNotReproducibleAfterModeSwitch");
        }

        rows.Add(firstLegacy);
        rows.Add(optimized);
        rows.Add(secondLegacy);
    }

    private static void ValidateOrientationModes(
        ProceduralTransferController controller,
        List<ValidationRow> rows)
    {
        Scenario smoothScenario = new(
            "orientation_legacy_smoothstep",
            0,
            500,
            -160,
            145,
            180);
        controller.OptimizedTransitionOrientation =
            ProceduralTransferController.TransitionOrientationMode.LegacySmoothStep;
        ValidationRow smooth = EvaluateScenario(
            controller,
            smoothScenario,
            ProceduralTransferController.InlinePlannerMode.TangentIntersectionOptimized);

        Scenario tangentScenario = new(
            "orientation_follow_tangent",
            0,
            500,
            -160,
            145,
            180);
        controller.OptimizedTransitionOrientation =
            ProceduralTransferController.TransitionOrientationMode.FollowPathTangent;
        ValidationRow tangent = EvaluateScenario(
            controller,
            tangentScenario,
            ProceduralTransferController.InlinePlannerMode.TangentIntersectionOptimized);

        if (tangent.Boundary.MaximumToolTangentMismatchDeg >
            smooth.Boundary.MaximumToolTangentMismatchDeg * 0.1f)
        {
            tangent.Failures.Add("tangentOrientationDidNotReduceToolSlip");
        }
        if (tangent.Probe.UnreachableSampleCount != 0)
            tangent.Failures.Add("tangentOrientationUnreachable");
        if (tangent.Probe.MaximumAdjacentJointDeltaDeg >
            smooth.Probe.MaximumAdjacentJointDeltaDeg + 0.5f)
        {
            tangent.Failures.Add("tangentOrientationJointStepRegression");
        }

        rows.Add(smooth);
        rows.Add(tangent);
    }

    private static void ValidateProblemStationImprovement(
        List<ValidationRow> rows)
    {
        ValidationRow legacy = rows.Find(row =>
            row.Scenario.Name == "problem_right_negative" &&
            row.Mode == ProceduralTransferController.InlinePlannerMode.Legacy);
        ValidationRow optimized = rows.Find(row =>
            row.Scenario.Name == "problem_right_negative" &&
            row.Mode == ProceduralTransferController.InlinePlannerMode.TangentIntersectionOptimized);
        if (legacy == null || optimized == null)
            throw new InvalidOperationException("Problem-station comparison rows are missing.");

        if (optimized.Probe.TotalPathLength > legacy.Probe.TotalPathLength + 0.5f)
            optimized.Failures.Add("optimizedTotalPathLonger");
        if (optimized.Probe.TransitionLength >= legacy.Probe.TransitionLength)
            optimized.Failures.Add("optimizedTransitionNotShorter");
        if (optimized.Probe.MaximumCurvature >= legacy.Probe.MaximumCurvature)
            optimized.Failures.Add("optimizedCurvatureNotLower");
        if (optimized.Probe.InflectionCount >= legacy.Probe.InflectionCount)
            optimized.Failures.Add("optimizedInflectionNotReduced");
    }

    private static void SaveCsv(List<ValidationRow> rows)
    {
        string path = ProjectSettings.GlobalizePath(OutputPath);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        StringBuilder csv = new();
        csv.AppendLine(
            "scenario,mode,side,axis,offset,inline,total_path,transition,inline_length," +
            "max_curvature,curvature_variation,inflections,min_reach_margin," +
            "planner_ik_reach_margin,unreachable_samples,max_joint_step_deg,position_gap,tangent_error_deg," +
            "endpoint_curvature,tool_tangent_mismatch_deg,self_intersection,monotonic," +
            "radial_directional_gain,radial_tangent_error_deg,radial_joint_ratio_error," +
            "radial_joint_rate_500_deg_s,radial_joint_rate_1200_deg_s," +
            "orientation,fallback,passed,failures");
        foreach (ValidationRow row in rows)
            csv.AppendLine(row.ToCsv());
        File.WriteAllText(path, csv.ToString(), new UTF8Encoding(false));
    }

    private static Vector2 QuinticPoint(
        Vector2 p0,
        Vector2 p1,
        Vector2 p2,
        Vector2 p3,
        Vector2 p4,
        Vector2 p5,
        float t)
    {
        float u = 1f - t;
        float u2 = u * u;
        float t2 = t * t;
        return p0 * (u2 * u2 * u) +
               p1 * (5f * u2 * u2 * t) +
               p2 * (10f * u2 * u * t2) +
               p3 * (10f * u2 * t2 * t) +
               p4 * (5f * u * t2 * t2) +
               p5 * (t2 * t2 * t);
    }

    private static Vector2 QuinticDerivative(
        Vector2 p0,
        Vector2 p1,
        Vector2 p2,
        Vector2 p3,
        Vector2 p4,
        Vector2 p5,
        float t)
    {
        float u = 1f - t;
        float u2 = u * u;
        float t2 = t * t;
        return 5f * (
            (p1 - p0) * (u2 * u2) +
            (p2 - p1) * (4f * u2 * u * t) +
            (p3 - p2) * (6f * u2 * t2) +
            (p4 - p3) * (4f * u * t2 * t) +
            (p5 - p4) * (t2 * t2));
    }

    private static Vector2 QuinticSecondDerivative(
        Vector2 p0,
        Vector2 p1,
        Vector2 p2,
        Vector2 p3,
        Vector2 p4,
        Vector2 p5,
        float t)
    {
        float u = 1f - t;
        return 20f * (
            (p2 - p1 * 2f + p0) * (u * u * u) +
            (p3 - p2 * 2f + p1) * (3f * u * u * t) +
            (p4 - p3 * 2f + p2) * (3f * u * t * t) +
            (p5 - p4 * 2f + p3) * (t * t * t));
    }

    private static float Curvature(Vector2 derivative, Vector2 secondDerivative)
    {
        float speed = derivative.Length();
        return speed <= 0.000001f
            ? float.PositiveInfinity
            : Cross(derivative, secondDerivative) / (speed * speed * speed);
    }

    private static bool PolylineSelfIntersects(Vector2[] points)
    {
        for (int i = 0; i < points.Length - 1; i++)
        {
            for (int j = i + 2; j < points.Length - 1; j++)
            {
                if (i == 0 && j == points.Length - 2)
                    continue;
                if (SegmentsIntersectStrict(points[i], points[i + 1], points[j], points[j + 1]))
                    return true;
            }
        }

        return false;
    }

    private static bool SegmentsIntersectStrict(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
    {
        float abC = Cross(b - a, c - a);
        float abD = Cross(b - a, d - a);
        float cdA = Cross(d - c, a - c);
        float cdB = Cross(d - c, b - c);
        const float epsilon = 0.0001f;
        return abC * abD < -epsilon && cdA * cdB < -epsilon;
    }

    private static float Cross(Vector2 a, Vector2 b)
    {
        return a.X * b.Y - a.Y * b.X;
    }

    private static float AngleDelta(float from, float to)
    {
        return Mathf.Wrap(to - from, -Mathf.Pi, Mathf.Pi);
    }

    private static string SideName(int side)
    {
        return side switch
        {
            0 => "Right",
            1 => "Top",
            2 => "Left",
            3 => "Bottom",
            _ => "Unknown"
        };
    }

    private static object SegmentField(object segment, string name)
    {
        return RequireField(segment.GetType(), name).GetValue(segment);
    }

    private static Vector2 SegmentVector(object segment, string name)
    {
        return (Vector2)SegmentField(segment, name);
    }

    private static Vector2 InvokeSegmentPosition(
        ProceduralTransferController controller,
        MethodInfo method,
        object segment,
        float t)
    {
        return (Vector2)method.Invoke(controller, new[] { segment, (object)t });
    }

    private static T GetField<T>(object instance, string name)
    {
        return (T)RequireField(instance.GetType(), name).GetValue(instance);
    }

    private static float GetSelectedPlannerMetric(object controller, string name)
    {
        object selected = RequireField(controller.GetType(), "_selectedInlinePlan")
            .GetValue(controller);
        if (selected == null)
            return float.NaN;
        return (float)RequireField(selected.GetType(), name).GetValue(selected);
    }

    private static void SetField(object instance, string name, object value)
    {
        FieldInfo field = RequireField(instance.GetType(), name);
        if (field.FieldType.IsEnum && value is int enumValue)
            value = Enum.ToObject(field.FieldType, enumValue);
        field.SetValue(instance, value);
    }

    private static FieldInfo RequireField(Type type, string name)
    {
        return type.GetField(
                   name,
                   BindingFlags.Instance |
                   BindingFlags.Public |
                   BindingFlags.NonPublic) ??
               throw new MissingFieldException(type.FullName, name);
    }

    private static MethodInfo RequireMethod(Type type, string name)
    {
        return type.GetMethod(name, PrivateInstance) ??
               throw new MissingMethodException(type.FullName, name);
    }

    private readonly struct Scenario
    {
        public readonly string Name;
        public readonly int Side;
        public readonly float AxisDistance;
        public readonly float Offset;
        public readonly float InlineStroke;
        public readonly float HomeRadius;
        public readonly bool ExpectOptimizedFallback;
        public readonly bool AllowSingleInflection;

        public Scenario(
            string name,
            int side,
            float axisDistance,
            float offset,
            float inlineStroke,
            float homeRadius,
            bool expectOptimizedFallback = false,
            bool allowSingleInflection = false)
        {
            Name = name;
            Side = side;
            AxisDistance = axisDistance;
            Offset = offset;
            InlineStroke = inlineStroke;
            HomeRadius = homeRadius;
            ExpectOptimizedFallback = expectOptimizedFallback;
            AllowSingleInflection = allowSingleInflection;
        }
    }

    private struct BoundaryMetrics
    {
        public float MaximumPositionGap;
        public float MaximumTangentErrorDeg;
        public float MaximumEndpointCurvature;
        public float MaximumToolTangentMismatchDeg;
        public bool SelfIntersects;
        public bool MonotonicTowardStation;
    }

    private struct RadialMobilityMetrics
    {
        public bool HasAnalyticRadialSegment;
        public float MinimumDirectionalGain;
        public float MaximumTangentErrorDeg;
        public float MaximumJointRatioError;
        public float MaximumJointRateAt500DegPerSecond;
        public float MaximumJointRateAt1200DegPerSecond;
    }

    private sealed class ValidationRow
    {
        public readonly Scenario Scenario;
        public readonly ProceduralTransferController.InlinePlannerMode Mode;
        public readonly ProceduralInlinePlannerBaselineProbe.ProbeResult Probe;
        public readonly BoundaryMetrics Boundary;
        public readonly RadialMobilityMetrics RadialMobility;
        public readonly bool UsedFallback;
        public readonly float PlannerIkReachMargin;
        public readonly string Orientation;
        public readonly List<string> Failures;
        public bool Passed => Failures.Count == 0;

        public ValidationRow(
            Scenario scenario,
            ProceduralTransferController.InlinePlannerMode mode,
            ProceduralInlinePlannerBaselineProbe.ProbeResult probe,
            BoundaryMetrics boundary,
            RadialMobilityMetrics radialMobility,
            bool usedFallback,
            float plannerIkReachMargin,
            string orientation,
            List<string> failures)
        {
            Scenario = scenario;
            Mode = mode;
            Probe = probe;
            Boundary = boundary;
            RadialMobility = radialMobility;
            UsedFallback = usedFallback;
            PlannerIkReachMargin = plannerIkReachMargin;
            Orientation = orientation;
            Failures = failures;
        }

        public string ToLogLine()
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "[InlinePlannerValidation] scenario={0}, mode={1}, total={2:F2}, " +
                "transition={3:F2}, curvature={4:F6}, variation={5:F6}, inflections={6}, " +
                "minReach={7:F2}, plannerIkMargin={8:F2}, maxJointStep={9:F3}, " +
                "radialGain={10:F2}, radialRate500={11:F1}, " +
                "toolTangentMismatch={12:F3}, orientation={13}, fallback={14}, " +
                "pass={15}, failures={16}",
                Scenario.Name,
                Mode,
                Probe.TotalPathLength,
                Probe.TransitionLength,
                Probe.MaximumCurvature,
                Probe.CurvatureVariation,
                Probe.InflectionCount,
                Probe.MinimumReachMargin,
                PlannerIkReachMargin,
                Probe.MaximumAdjacentJointDeltaDeg,
                RadialMobility.MinimumDirectionalGain,
                RadialMobility.MaximumJointRateAt500DegPerSecond,
                Boundary.MaximumToolTangentMismatchDeg,
                Orientation,
                UsedFallback,
                Passed,
                Failures.Count == 0 ? "none" : string.Join("|", Failures));
        }

        public string ToCsv()
        {
            return string.Join(",",
                Csv(Scenario.Name),
                Csv(Mode.ToString()),
                Csv(SideName(Scenario.Side)),
                Number(Scenario.AxisDistance),
                Number(Scenario.Offset),
                Number(Scenario.InlineStroke),
                Number(Probe.TotalPathLength),
                Number(Probe.TransitionLength),
                Number(Probe.InlineLength),
                Number(Probe.MaximumCurvature),
                Number(Probe.CurvatureVariation),
                Probe.InflectionCount.ToString(CultureInfo.InvariantCulture),
                Number(Probe.MinimumReachMargin),
                Number(PlannerIkReachMargin),
                Probe.UnreachableSampleCount.ToString(CultureInfo.InvariantCulture),
                Number(Probe.MaximumAdjacentJointDeltaDeg),
                Number(Boundary.MaximumPositionGap),
                Number(Boundary.MaximumTangentErrorDeg),
                Number(Boundary.MaximumEndpointCurvature),
                Number(Boundary.MaximumToolTangentMismatchDeg),
                Boundary.SelfIntersects.ToString(),
                Boundary.MonotonicTowardStation.ToString(),
                Number(RadialMobility.MinimumDirectionalGain),
                Number(RadialMobility.MaximumTangentErrorDeg),
                Number(RadialMobility.MaximumJointRatioError),
                Number(RadialMobility.MaximumJointRateAt500DegPerSecond),
                Number(RadialMobility.MaximumJointRateAt1200DegPerSecond),
                Csv(Orientation),
                UsedFallback.ToString(),
                Passed.ToString(),
                Csv(Failures.Count == 0 ? string.Empty : string.Join("|", Failures)));
        }

        private static string Number(float value)
        {
            return value.ToString("0.######", CultureInfo.InvariantCulture);
        }

        private static string Csv(string value)
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
    }
}
