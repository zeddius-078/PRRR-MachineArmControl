using Godot;
using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

public partial class ProceduralInlinePlannerBaselineProbe : Node
{
    private const string DemoScenePath =
        "res://PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn";
    private const string OutputDirectory =
        "res://output/inline_planner";

    private static readonly BindingFlags PrivateInstance =
        BindingFlags.Instance | BindingFlags.NonPublic;

    [Export] public bool EnablePlannerDebugDraw;

    public override async void _Ready()
    {
        try
        {
            PackedScene packed = GD.Load<PackedScene>(DemoScenePath);
            if (packed == null)
                throw new InvalidOperationException($"Cannot load {DemoScenePath}.");

            ProceduralTransferController controller =
                packed.Instantiate<ProceduralTransferController>();
            controller.DebugDrawInlinePlanner = EnablePlannerDebugDraw;
            AddChild(controller);
            await ProcessFrames(3);

            ConfigureProblemStation(controller);
            await ProcessFrames(3);

            ProbeResult result = Evaluate(controller);
            SaveResult(result);
            SaveScreenshot();
            GD.Print(result.ToLogLine("[InlinePlannerBaseline]"));
            GetTree().Quit(0);
        }
        catch (Exception exception)
        {
            GD.PrintErr($"[InlinePlannerBaseline] FAIL: {exception}");
            GetTree().Quit(1);
        }
    }

    private async Task ProcessFrames(int count)
    {
        for (int i = 0; i < count; i++)
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
    }

    private static void ConfigureProblemStation(
        ProceduralTransferController controller)
    {
        controller.StationSideSlider.Value = 0;
        controller.AxisDistanceSlider.Value = 500;
        controller.LateralOffsetSlider.Value = -160;
        controller.InlineStrokeSlider.Value = 145;
        controller.RetractRadiusSlider.Value = 180;
        controller.MotionSpeedSlider.Value = 500;
    }

    internal static ProbeResult Evaluate(
        ProceduralTransferController controller)
    {
        IList segments = GetField<IList>(controller, "_segments");
        MethodInfo segmentPosition = RequireMethod(
            typeof(ProceduralTransferController),
            "SegmentPosition");
        MethodInfo sampleSegment = RequireMethod(
            typeof(ProceduralTransferController),
            "SampleSegment");
        Vector2 toolOffset = (Vector2)RequireMethod(
            typeof(ProceduralTransferController),
            "ToolLocalOffset").Invoke(controller, null);

        ProbeResult result = new()
        {
            Mode = controller.InlinePlanner.ToString(),
            Side = controller.StationSideLabel?.Text ?? "Unknown",
            AxisDistance = (float)controller.AxisDistanceSlider.Value,
            LateralOffset = (float)controller.LateralOffsetSlider.Value,
            InlineStroke = (float)controller.InlineStrokeSlider.Value,
            HomeRadius = controller.HomeRadius,
            SegmentCount = segments.Count
        };

        JointPose previousPose = default;
        bool hasPreviousPose = false;
        Vector2 actualRadialDirection = Vector2.Zero;

        foreach (object segment in segments)
        {
            Type segmentType = segment.GetType();
            string kind = RequireField(segmentType, "Kind")
                .GetValue(segment)
                .ToString();
            bool isTransition = kind == "Transition";
            float previousCurvature = 0;
            int previousCurvatureSign = 0;
            Vector2 p0 = (Vector2)RequireField(segmentType, "A")
                .GetValue(segment);
            Vector2 p1 = (Vector2)RequireField(segmentType, "Control1")
                .GetValue(segment);
            Vector2 p2 = (Vector2)RequireField(segmentType, "Control2")
                .GetValue(segment);
            Vector2 p3 = (Vector2)RequireField(segmentType, "Control3")
                .GetValue(segment);
            Vector2 p4 = (Vector2)RequireField(segmentType, "Control4")
                .GetValue(segment);
            Vector2 p5 = (Vector2)RequireField(segmentType, "B")
                .GetValue(segment);
            Vector2 previousPoint = InvokeSegmentPosition(
                controller,
                segmentPosition,
                segment,
                0);
            if (kind is "Radial" or "Centered")
                actualRadialDirection = (p5 - p0).Normalized();

            const int steps = 512;
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                Vector2 point = InvokeSegmentPosition(
                    controller,
                    segmentPosition,
                    segment,
                    t);
                object poseSample = sampleSegment.Invoke(
                    controller,
                    new[] { segment, (object)t });
                float angle = (float)RequireField(
                    poseSample.GetType(),
                    "Angle").GetValue(poseSample);

                if (i > 0)
                {
                    float stepLength = previousPoint.DistanceTo(point);
                    result.TotalPathLength += stepLength;
                    if (isTransition)
                        result.TransitionLength += stepLength;
                }

                if (isTransition && i > 0 && i < steps)
                {
                    Vector2 first = QuinticDerivative(
                        p0,
                        p1,
                        p2,
                        p3,
                        p4,
                        p5,
                        t);
                    Vector2 second = QuinticSecondDerivative(
                        p0,
                        p1,
                        p2,
                        p3,
                        p4,
                        p5,
                        t);
                    float speed = first.Length();
                    if (speed > 0.0001f)
                    {
                        float curvature =
                            Cross(first, second) /
                            (speed * speed * speed);
                        result.MaximumCurvature = Mathf.Max(
                            result.MaximumCurvature,
                            Mathf.Abs(curvature));
                        if (i > 1)
                        {
                            result.CurvatureVariation += Mathf.Abs(
                                curvature - previousCurvature);
                        }

                        if (Mathf.Abs(curvature) > 0.00005f)
                        {
                            int sign = Math.Sign(curvature);
                            if (previousCurvatureSign != 0 &&
                                sign != previousCurvatureSign)
                            {
                                result.InflectionCount++;
                            }

                            previousCurvatureSign = sign;
                        }

                        previousCurvature = curvature;
                    }
                }

                Vector2 wrist =
                    point - toolOffset.Rotated(angle);
                float wristDistance =
                    wrist.DistanceTo(controller.Joint2.GlobalPosition);
                float maximumReach =
                    controller.Link1Length + controller.Link2Length;
                float minimumReach = Mathf.Abs(
                    controller.Link1Length - controller.Link2Length);
                float reachMargin = Mathf.Min(
                    maximumReach - wristDistance,
                    wristDistance - minimumReach);
                result.MinimumReachMargin = Mathf.Min(
                    result.MinimumReachMargin,
                    reachMargin);
                if (reachMargin < 0)
                    result.UnreachableSampleCount++;

                if (TrySolveUnclamped(
                        controller,
                        point,
                        angle,
                        toolOffset,
                        hasPreviousPose ? previousPose : null,
                        out JointPose solved))
                {
                    if (hasPreviousPose)
                    {
                        float maximumStep = Mathf.Max(
                            Mathf.Abs(solved.J2 - previousPose.J2),
                            Mathf.Max(
                                Mathf.Abs(solved.J3 - previousPose.J3),
                                Mathf.Abs(solved.J4 - previousPose.J4)));
                        result.MaximumAdjacentJointDeltaDeg = Mathf.Max(
                            result.MaximumAdjacentJointDeltaDeg,
                            Mathf.RadToDeg(maximumStep));
                    }

                    previousPose = solved;
                    hasPreviousPose = true;
                }

                previousPoint = point;
            }

            if (kind == "Inline")
            {
                Vector2 a = (Vector2)RequireField(segmentType, "A")
                    .GetValue(segment);
                Vector2 b = (Vector2)RequireField(segmentType, "B")
                    .GetValue(segment);
                result.InlineLength = a.DistanceTo(b);
            }
        }

        Vector2 radialEnd = GetField<Vector2>(
            controller,
            "_radialEndGlobal");
        Vector2 inlineStart = GetField<Vector2>(
            controller,
            "_inlineStartGlobal");
        Vector2 target = GetField<Vector2>(
            controller,
            "_targetGlobal");
        Vector2 basePosition = controller.BaseOrigin.GlobalPosition;
        Vector2 legacyDirection = (target - basePosition).Normalized();
        if (actualRadialDirection.LengthSquared() < 0.001f)
            actualRadialDirection = legacyDirection;
        Vector2 inlineStartDirection =
            (inlineStart - basePosition).Normalized();
        result.RadialDirectionDeg =
            Mathf.RadToDeg(actualRadialDirection.Angle());
        result.InlineStartDirectionDeg =
            Mathf.RadToDeg(inlineStartDirection.Angle());
        result.DirectionMismatchDeg = Mathf.Abs(
            Mathf.RadToDeg(
                AngleDelta(
                    actualRadialDirection.Angle(),
                    inlineStartDirection.Angle())));
        result.TransitionChord =
            radialEnd.DistanceTo(inlineStart);
        return result;
    }

    private static bool TrySolveUnclamped(
        ProceduralTransferController controller,
        Vector2 target,
        float toolAngle,
        Vector2 toolOffset,
        JointPose? previous,
        out JointPose solution)
    {
        Vector2 wrist = target - toolOffset.Rotated(toolAngle);
        Vector2 toWrist = wrist - controller.Joint2.GlobalPosition;
        float distance = toWrist.Length();
        float l1 = controller.Link1Length;
        float l2 = controller.Link2Length;
        float minimumReach = Mathf.Abs(l1 - l2);
        float maximumReach = l1 + l2;
        if (distance < minimumReach || distance > maximumReach)
        {
            solution = default;
            return false;
        }

        float cosine = (distance * distance - l1 * l1 - l2 * l2) /
                       (2f * l1 * l2);
        float bendAbsolute = Mathf.Acos(Mathf.Clamp(cosine, -1f, 1f));
        float bestScore = float.PositiveInfinity;
        solution = default;

        for (int sign = -1; sign <= 1; sign += 2)
        {
            float bend = bendAbsolute * sign;
            float shoulder = Mathf.Atan2(toWrist.Y, toWrist.X) -
                Mathf.Atan2(
                    l2 * Mathf.Sin(bend),
                    l1 + l2 * Mathf.Cos(bend));
            float wristAngle = toolAngle - shoulder - bend;
            JointPose candidate = new(shoulder, bend, wristAngle);
            float score = previous.HasValue
                ? candidate.DistanceTo(previous.Value)
                : Mathf.Abs(bend);
            if (score >= bestScore)
                continue;

            bestScore = score;
            solution = previous.HasValue
                ? candidate.UnwrappedNear(previous.Value)
                : candidate;
        }

        return true;
    }

    private static Vector2 InvokeSegmentPosition(
        ProceduralTransferController controller,
        MethodInfo method,
        object segment,
        float t)
    {
        return (Vector2)method.Invoke(
            controller,
            new[] { segment, (object)t });
    }

    private static T GetField<T>(object instance, string name)
    {
        return (T)RequireField(instance.GetType(), name)
            .GetValue(instance);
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

    private static float AngleDelta(float from, float to)
    {
        return Mathf.Wrap(to - from, -Mathf.Pi, Mathf.Pi);
    }

    private static float Cross(Vector2 a, Vector2 b)
    {
        return a.X * b.Y - a.Y * b.X;
    }

    private static void SaveResult(ProbeResult result)
    {
        string directory = ProjectSettings.GlobalizePath(OutputDirectory);
        Directory.CreateDirectory(directory);
        string path = Path.Combine(
            directory,
            "baseline_problem_station.json");
        File.WriteAllText(path, result.ToJson(), new UTF8Encoding(false));
    }

    private void SaveScreenshot()
    {
        if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase))
        {
            GD.Print("[InlinePlannerBaseline] screenshot skipped on headless display server.");
            return;
        }

        string directory = ProjectSettings.GlobalizePath(OutputDirectory);
        Directory.CreateDirectory(directory);
        Texture2D texture = GetViewport().GetTexture();
        Image image = texture?.GetImage();
        if (image == null || image.IsEmpty())
        {
            GD.PushWarning(
                "[InlinePlannerBaseline] screenshot unavailable on the " +
                "current rendering driver.");
            return;
        }

        Error error = image.SavePng(
            Path.Combine(
                directory,
                EnablePlannerDebugDraw
                    ? "optimized_problem_station_debug.png"
                    : "baseline_problem_station.png"));
        if (error != Error.Ok)
        {
            GD.PushWarning(
                $"[InlinePlannerBaseline] screenshot failed: {error}");
        }
    }

    private readonly struct JointPose
    {
        public readonly float J2;
        public readonly float J3;
        public readonly float J4;

        public JointPose(float j2, float j3, float j4)
        {
            J2 = j2;
            J3 = j3;
            J4 = j4;
        }

        public float DistanceTo(JointPose other)
        {
            return Mathf.Abs(AngleDelta(other.J2, J2)) +
                   Mathf.Abs(AngleDelta(other.J3, J3)) +
                   Mathf.Abs(AngleDelta(other.J4, J4));
        }

        public JointPose UnwrappedNear(JointPose reference)
        {
            return new JointPose(
                reference.J2 + AngleDelta(reference.J2, J2),
                reference.J3 + AngleDelta(reference.J3, J3),
                reference.J4 + AngleDelta(reference.J4, J4));
        }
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

    internal sealed class ProbeResult
    {
        public string Mode;
        public string Side;
        public float AxisDistance;
        public float LateralOffset;
        public float InlineStroke;
        public float HomeRadius;
        public int SegmentCount;
        public float TotalPathLength;
        public float TransitionLength;
        public float TransitionChord;
        public float InlineLength;
        public float MaximumCurvature;
        public float CurvatureVariation;
        public int InflectionCount;
        public float MinimumReachMargin = float.PositiveInfinity;
        public int UnreachableSampleCount;
        public float MaximumAdjacentJointDeltaDeg;
        public float RadialDirectionDeg;
        public float InlineStartDirectionDeg;
        public float DirectionMismatchDeg;

        public string ToLogLine(string prefix)
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "{0} total={1:F2}px transition={2:F2}px " +
                "chord={3:F2}px inline={4:F2}px maxCurvature={5:F6} " +
                "curvatureVariation={6:F6} inflections={7} " +
                "minReachMargin={8:F2}px unreachableSamples={9} " +
                "maxJointStep={10:F3}deg radialAngle={11:F2}deg " +
                "inlineStartAngle={12:F2}deg mismatch={13:F2}deg",
                prefix,
                TotalPathLength,
                TransitionLength,
                TransitionChord,
                InlineLength,
                MaximumCurvature,
                CurvatureVariation,
                InflectionCount,
                MinimumReachMargin,
                UnreachableSampleCount,
                MaximumAdjacentJointDeltaDeg,
                RadialDirectionDeg,
                InlineStartDirectionDeg,
                DirectionMismatchDeg);
        }

        public string ToJson()
        {
            StringBuilder json = new();
            json.AppendLine("{");
            Append(json, "mode", Mode, true);
            Append(json, "side", Side, true);
            Append(json, "axisDistance", AxisDistance, true);
            Append(json, "lateralOffset", LateralOffset, true);
            Append(json, "inlineStroke", InlineStroke, true);
            Append(json, "homeRadius", HomeRadius, true);
            Append(json, "segmentCount", SegmentCount, true);
            Append(json, "totalPathLength", TotalPathLength, true);
            Append(json, "transitionLength", TransitionLength, true);
            Append(json, "transitionChord", TransitionChord, true);
            Append(json, "inlineLength", InlineLength, true);
            Append(json, "maximumCurvature", MaximumCurvature, true);
            Append(json, "curvatureVariation", CurvatureVariation, true);
            Append(json, "inflectionCount", InflectionCount, true);
            Append(json, "minimumReachMargin", MinimumReachMargin, true);
            Append(
                json,
                "unreachableSampleCount",
                UnreachableSampleCount,
                true);
            Append(
                json,
                "maximumAdjacentJointDeltaDeg",
                MaximumAdjacentJointDeltaDeg,
                true);
            Append(json, "radialDirectionDeg", RadialDirectionDeg, true);
            Append(
                json,
                "inlineStartDirectionDeg",
                InlineStartDirectionDeg,
                true);
            Append(
                json,
                "directionMismatchDeg",
                DirectionMismatchDeg,
                false);
            json.AppendLine("}");
            return json.ToString();
        }

        private static void Append(
            StringBuilder builder,
            string name,
            string value,
            bool comma)
        {
            builder.Append("  \"")
                .Append(name)
                .Append("\": \"")
                .Append(value.Replace("\"", "\\\""))
                .Append('"');
            builder.AppendLine(comma ? "," : "");
        }

        private static void Append(
            StringBuilder builder,
            string name,
            float value,
            bool comma)
        {
            builder.Append("  \"")
                .Append(name)
                .Append("\": ")
                .Append(value.ToString("0.######", CultureInfo.InvariantCulture));
            builder.AppendLine(comma ? "," : "");
        }

        private static void Append(
            StringBuilder builder,
            string name,
            int value,
            bool comma)
        {
            builder.Append("  \"")
                .Append(name)
                .Append("\": ")
                .Append(value.ToString(CultureInfo.InvariantCulture));
            builder.AppendLine(comma ? "," : "");
        }
    }
}
