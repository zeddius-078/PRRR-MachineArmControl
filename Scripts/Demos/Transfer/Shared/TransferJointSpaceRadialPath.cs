using Godot;
using System;

public enum TransferJointSpaceRadialTravelDirection
{
    Shortest = 0,
    Positive = 1,
    Negative = -1
}

public readonly struct TransferJointSpaceRadialSettings
{
    public float EqualLinkTolerance { get; }
    public float AlignmentToleranceRadians { get; }
    public float PositionTolerance { get; }
    public float TargetTolerance { get; }
    public float MaxJointTravelRadians { get; }
    public int SearchSamples { get; }
    public int ValidationSamples { get; }
    public int ArcLengthSamples { get; }
    public float SingularEnterDistance { get; }
    public float SingularExitDistance { get; }
    public bool RequireTopologyCrossing { get; }
    public PlanarJointLimits JointLimits { get; }

    public TransferJointSpaceRadialSettings(
        float equalLinkTolerance,
        float alignmentToleranceRadians,
        float positionTolerance,
        float targetTolerance,
        float maxJointTravelRadians,
        int searchSamples,
        int validationSamples,
        int arcLengthSamples,
        float singularEnterDistance,
        float singularExitDistance,
        bool requireTopologyCrossing,
        PlanarJointLimits jointLimits)
    {
        EqualLinkTolerance = equalLinkTolerance;
        AlignmentToleranceRadians = alignmentToleranceRadians;
        PositionTolerance = positionTolerance;
        TargetTolerance = targetTolerance;
        MaxJointTravelRadians = maxJointTravelRadians;
        SearchSamples = searchSamples;
        ValidationSamples = validationSamples;
        ArcLengthSamples = arcLengthSamples;
        SingularEnterDistance = singularEnterDistance;
        SingularExitDistance = singularExitDistance;
        RequireTopologyCrossing = requireTopologyCrossing;
        JointLimits = jointLimits;
    }
}

public readonly struct TransferJointSpaceRadialSample
{
    public float Parameter { get; }
    public PlanarJointPose Joints { get; }
    public Vector2 WristGlobal { get; }
    public Vector2 TcpGlobal { get; }
    public float WristDistance { get; }
    public float SignedWristDistance { get; }
    public TransferWristTopologyRegion Topology { get; }

    public TransferJointSpaceRadialSample(
        float parameter,
        PlanarJointPose joints,
        Vector2 wristGlobal,
        Vector2 tcpGlobal,
        float wristDistance,
        float signedWristDistance,
        TransferWristTopologyRegion topology)
    {
        Parameter = parameter;
        Joints = joints;
        WristGlobal = wristGlobal;
        TcpGlobal = tcpGlobal;
        WristDistance = wristDistance;
        SignedWristDistance = signedWristDistance;
        Topology = topology;
    }
}

/// <summary>
/// Pure unwrapped 1:-2:1 joint-space radial path for equal-length planar
/// transfer arms. Wrist and TCP values are FK-derived outputs; this type never
/// runs IK, owns nodes, advances a state machine, or writes a joint.
/// </summary>
public sealed class TransferJointSpaceRadialPath
{
    private readonly float[] _arcLengthTable;
    private readonly TransferJointSpaceRadialSettings _settings;
    private readonly int _startSideSign;
    private readonly int _endSideSign;

    public PlanarArmGeometry Geometry { get; }
    public Vector2 BaseGlobal { get; }
    public Vector2 RadialAxis { get; }
    public Vector2 ToolDirection { get; }
    public PlanarJointPose StartJoints { get; }
    public PlanarJointPose EndJoints { get; }
    public float JointParameterEnd { get; }
    public float TotalTcpLength { get; }
    public float MaximumJointTravelRadians { get; }
    public float MinimumWristDistance { get; }
    public float SingularEnterDistance => _settings.SingularEnterDistance;
    public int TopologyCrossingCount { get; }
    public int SingularSampleCount { get; }
    public TransferWristTopologyRegion StartTopology { get; }
    public TransferWristTopologyRegion EndTopology { get; }

    internal TransferJointSpaceRadialPath(
        PlanarArmGeometry geometry,
        Vector2 baseGlobal,
        Vector2 radialAxis,
        Vector2 toolDirection,
        PlanarJointPose startJoints,
        float jointParameterEnd,
        TransferJointSpaceRadialSettings settings)
    {
        Geometry = geometry;
        BaseGlobal = baseGlobal;
        RadialAxis = radialAxis;
        ToolDirection = toolDirection;
        StartJoints = startJoints;
        JointParameterEnd = jointParameterEnd;
        EndJoints = JointsAt(1f);
        _settings = settings;
        _startSideSign = Math.Sign(
            SignedWristDistanceForJoints(StartJoints));
        _endSideSign = Math.Sign(
            SignedWristDistanceForJoints(EndJoints));

        MaximumJointTravelRadians = Mathf.Max(
            Mathf.Abs(EndJoints.Theta1 - StartJoints.Theta1),
            Mathf.Max(
                Mathf.Abs(EndJoints.Theta2 - StartJoints.Theta2),
                Mathf.Abs(EndJoints.Theta3 - StartJoints.Theta3)));

        int samples = Mathf.Max(settings.ArcLengthSamples, 32);
        _arcLengthTable = new float[samples + 1];
        TransferJointSpaceRadialSample previous = SampleByParameter(0f);
        float minimumWristDistance = previous.WristDistance;
        int singularSamples =
            previous.Topology == TransferWristTopologyRegion.Singular ? 1 : 0;
        int crossingCount = 0;
        int previousSide = SideSign(previous);
        for (int i = 1; i <= samples; i++)
        {
            TransferJointSpaceRadialSample current =
                SampleByParameter(i / (float)samples);
            _arcLengthTable[i] =
                _arcLengthTable[i - 1] +
                previous.TcpGlobal.DistanceTo(current.TcpGlobal);
            minimumWristDistance = Mathf.Min(
                minimumWristDistance,
                current.WristDistance);
            if (current.Topology == TransferWristTopologyRegion.Singular)
                singularSamples++;

            int currentSide = SideSign(current);
            if (currentSide != 0)
            {
                if (previousSide != 0 && currentSide != previousSide)
                    crossingCount++;
                previousSide = currentSide;
            }
            previous = current;
        }

        TotalTcpLength = _arcLengthTable[^1];
        MinimumWristDistance = HasOppositeEndpointSides()
            ? 0f
            : minimumWristDistance;
        TopologyCrossingCount = crossingCount;
        SingularSampleCount = singularSamples;
        StartTopology = SampleByParameter(0f).Topology;
        EndTopology = SampleByParameter(1f).Topology;
    }

    public TransferJointSpaceRadialSample SampleByParameter(float normalizedT)
    {
        float t = Mathf.Clamp(normalizedT, 0f, 1f);
        PlanarJointPose joints = JointsAt(t);
        Vector2 wrist = PlanarArmKinematics.WristPosition(
            Geometry,
            joints,
            BaseGlobal);
        Vector2 tcp = PlanarArmKinematics.Forward(
            Geometry,
            joints,
            BaseGlobal);
        Vector2 wristFromBase = wrist - BaseGlobal;
        float wristDistance = wristFromBase.Length();
        float signedWristDistance = wristFromBase.Dot(RadialAxis);
        TransferWristTopologyRegion topology =
            ClassifyTopology(
                wristDistance,
                signedWristDistance);
        return new TransferJointSpaceRadialSample(
            t,
            joints,
            wrist,
            tcp,
            wristDistance,
            signedWristDistance,
            topology);
    }

    public TransferJointSpaceRadialSample SampleByNormalizedDistance(
        float normalizedDistance)
    {
        if (TotalTcpLength <= 0.000001f)
            return SampleByParameter(Mathf.Clamp(normalizedDistance, 0f, 1f));

        float targetDistance =
            Mathf.Clamp(normalizedDistance, 0f, 1f) * TotalTcpLength;
        int low = 0;
        int high = _arcLengthTable.Length - 1;
        while (low + 1 < high)
        {
            int middle = (low + high) / 2;
            if (_arcLengthTable[middle] <= targetDistance)
                low = middle;
            else
                high = middle;
        }

        float interval = _arcLengthTable[high] - _arcLengthTable[low];
        float fraction = interval <= 0.000001f
            ? 0f
            : (targetDistance - _arcLengthTable[low]) / interval;
        float parameter =
            (low + fraction) / (_arcLengthTable.Length - 1f);
        return SampleByParameter(parameter);
    }

    private PlanarJointPose JointsAt(float t)
    {
        float s = JointParameterEnd * t;
        return new PlanarJointPose(
            StartJoints.Theta1 + s,
            StartJoints.Theta2 - 2f * s,
            StartJoints.Theta3 + s);
    }

    private float SignedWristDistanceForJoints(
        PlanarJointPose joints)
    {
        Vector2 wrist =
            PlanarArmKinematics.WristPosition(
                Geometry,
                joints,
                BaseGlobal) -
            BaseGlobal;
        return wrist.Dot(RadialAxis);
    }

    private TransferWristTopologyRegion ClassifyTopology(
        float wristDistance,
        float signedWristDistance)
    {
        if (_startSideSign > 0 && _endSideSign < 0)
        {
            if (signedWristDistance >
                _settings.SingularEnterDistance)
            {
                return TransferWristTopologyRegion.Front;
            }

            if (signedWristDistance <
                -_settings.SingularExitDistance)
            {
                return TransferWristTopologyRegion.Rear;
            }

            return TransferWristTopologyRegion.Singular;
        }

        if (_startSideSign < 0 && _endSideSign > 0)
        {
            if (signedWristDistance <
                -_settings.SingularEnterDistance)
            {
                return TransferWristTopologyRegion.Rear;
            }

            if (signedWristDistance >
                _settings.SingularExitDistance)
            {
                return TransferWristTopologyRegion.Front;
            }

            return TransferWristTopologyRegion.Singular;
        }

        return wristDistance <= _settings.SingularEnterDistance
            ? TransferWristTopologyRegion.Singular
            : signedWristDistance >= 0f
                ? TransferWristTopologyRegion.Front
                : TransferWristTopologyRegion.Rear;
    }

    private bool HasOppositeEndpointSides()
    {
        TransferJointSpaceRadialSample start = SampleByParameter(0f);
        TransferJointSpaceRadialSample end = SampleByParameter(1f);
        return Mathf.Sign(start.SignedWristDistance) !=
               Mathf.Sign(end.SignedWristDistance);
    }

    private static int SideSign(TransferJointSpaceRadialSample sample)
    {
        if (sample.Topology == TransferWristTopologyRegion.Singular)
            return 0;
        return sample.SignedWristDistance >= 0f ? 1 : -1;
    }
}

public static class TransferJointSpaceRadialPlanner
{
    private const float DirectionEpsilonSquared = 0.0000001f;

    public static bool TryCreateForTargetTcpRadius(
        PlanarArmGeometry geometry,
        Vector2 baseGlobal,
        PlanarJointPose startJoints,
        Vector2 radialAxis,
        Vector2 toolDirection,
        float targetTcpRadius,
        TransferJointSpaceRadialTravelDirection travelDirection,
        TransferJointSpaceRadialSettings settings,
        out TransferJointSpaceRadialPath path,
        out string error)
    {
        path = null;
        if (!float.IsFinite(targetTcpRadius))
        {
            error =
                "[JointSpaceRadialInvalid] Target TCP radius is not finite.";
            return false;
        }

        if (!TryValidateCommon(
                geometry,
                baseGlobal,
                startJoints,
                radialAxis,
                toolDirection,
                settings,
                out Vector2 axis,
                out Vector2 direction,
                out error))
        {
            return false;
        }

        Vector2 rotatedToolOffset = PlanarArmKinematics.Rotate(
            geometry.ToolLocalOffset,
            direction.Angle());
        float toolLateralOffset = Mathf.Abs(Cross(axis, rotatedToolOffset));
        if (toolLateralOffset > settings.PositionTolerance)
        {
            error =
                "[JointSpaceRadialInvalid] Tool offset is not collinear with " +
                $"the radial axis; lateral={toolLateralOffset:F6}.";
            return false;
        }

        float targetSignedWristDistance =
            targetTcpRadius - rotatedToolOffset.Dot(axis);
        return TryCreateValidated(
            geometry,
            baseGlobal,
            startJoints,
            axis,
            direction,
            targetSignedWristDistance,
            travelDirection,
            settings,
            out path,
            out error);
    }

    public static bool TryCreateForTargetSignedWristDistance(
        PlanarArmGeometry geometry,
        Vector2 baseGlobal,
        PlanarJointPose startJoints,
        Vector2 radialAxis,
        Vector2 toolDirection,
        float targetSignedWristDistance,
        TransferJointSpaceRadialTravelDirection travelDirection,
        TransferJointSpaceRadialSettings settings,
        out TransferJointSpaceRadialPath path,
        out string error)
    {
        path = null;
        if (!float.IsFinite(targetSignedWristDistance))
        {
            error =
                "[JointSpaceRadialInvalid] Target signed wrist distance is " +
                "not finite.";
            return false;
        }

        if (!TryValidateCommon(
                geometry,
                baseGlobal,
                startJoints,
                radialAxis,
                toolDirection,
                settings,
                out Vector2 axis,
                out Vector2 direction,
                out error))
        {
            return false;
        }

        return TryCreateValidated(
            geometry,
            baseGlobal,
            startJoints,
            axis,
            direction,
            targetSignedWristDistance,
            travelDirection,
            settings,
            out path,
            out error);
    }

    private static bool TryCreateValidated(
        PlanarArmGeometry geometry,
        Vector2 baseGlobal,
        PlanarJointPose startJoints,
        Vector2 radialAxis,
        Vector2 toolDirection,
        float targetSignedWristDistance,
        TransferJointSpaceRadialTravelDirection travelDirection,
        TransferJointSpaceRadialSettings settings,
        out TransferJointSpaceRadialPath path,
        out string error)
    {
        path = null;
        float maxTravel = settings.MaxJointTravelRadians;
        float minimumS = travelDirection switch
        {
            TransferJointSpaceRadialTravelDirection.Positive => 0f,
            TransferJointSpaceRadialTravelDirection.Negative => -maxTravel,
            _ => -maxTravel
        };
        float maximumS = travelDirection switch
        {
            TransferJointSpaceRadialTravelDirection.Positive => maxTravel,
            TransferJointSpaceRadialTravelDirection.Negative => 0f,
            _ => maxTravel
        };
        int searchSamples = Mathf.Max(settings.SearchSamples, 64);
        float bestS = 0f;
        float bestError = float.PositiveInfinity;
        int bestIndex = 0;
        for (int i = 0; i <= searchSamples; i++)
        {
            float s = Mathf.Lerp(
                minimumS,
                maximumS,
                i / (float)searchSamples);
            float candidateDistance = SignedWristDistance(
                geometry,
                baseGlobal,
                startJoints,
                radialAxis,
                s);
            float candidateError =
                Mathf.Abs(candidateDistance - targetSignedWristDistance);
            if (candidateError < bestError - 0.0000001f ||
                (Mathf.Abs(candidateError - bestError) <= 0.0000001f &&
                 Mathf.Abs(s) < Mathf.Abs(bestS)))
            {
                bestError = candidateError;
                bestS = s;
                bestIndex = i;
            }
        }

        float searchStep =
            (maximumS - minimumS) / searchSamples;
        float localMinimum = Mathf.Max(
            minimumS,
            bestS - searchStep);
        float localMaximum = Mathf.Min(
            maximumS,
            bestS + searchStep);
        for (int iteration = 0; iteration < 48; iteration++)
        {
            float oneThird =
                localMinimum + (localMaximum - localMinimum) / 3f;
            float twoThird =
                localMaximum - (localMaximum - localMinimum) / 3f;
            float oneError = Mathf.Abs(
                SignedWristDistance(
                    geometry,
                    baseGlobal,
                    startJoints,
                    radialAxis,
                    oneThird) -
                targetSignedWristDistance);
            float twoError = Mathf.Abs(
                SignedWristDistance(
                    geometry,
                    baseGlobal,
                    startJoints,
                    radialAxis,
                    twoThird) -
                targetSignedWristDistance);
            if (oneError <= twoError)
                localMaximum = twoThird;
            else
                localMinimum = oneThird;
        }
        bestS = (localMinimum + localMaximum) * 0.5f;
        bestError = Mathf.Abs(
            SignedWristDistance(
                geometry,
                baseGlobal,
                startJoints,
                radialAxis,
                bestS) -
            targetSignedWristDistance);
        if (bestError > settings.TargetTolerance)
        {
            error =
                "[JointSpaceRadialInvalid] No 1:-2:1 endpoint reaches the " +
                $"requested signed wrist distance within tolerance; target=" +
                $"{targetSignedWristDistance:F6}, error={bestError:F6}, " +
                $"bestSample={bestIndex}/{searchSamples}.";
            return false;
        }

        var candidate = new TransferJointSpaceRadialPath(
            geometry,
            baseGlobal,
            radialAxis,
            toolDirection,
            startJoints,
            bestS,
            settings);
        if (!ValidatePath(candidate, settings, out error))
            return false;

        path = candidate;
        error = string.Empty;
        return true;
    }

    private static bool TryValidateCommon(
        PlanarArmGeometry geometry,
        Vector2 baseGlobal,
        PlanarJointPose startJoints,
        Vector2 radialAxis,
        Vector2 toolDirection,
        TransferJointSpaceRadialSettings settings,
        out Vector2 axis,
        out Vector2 direction,
        out string error)
    {
        axis = Vector2.Right;
        direction = Vector2.Right;
        if (!geometry.IsValid ||
            !IsFinite(baseGlobal) ||
            !IsFinite(startJoints) ||
            !IsFinite(radialAxis) ||
            radialAxis.LengthSquared() <= DirectionEpsilonSquared ||
            !IsFinite(toolDirection) ||
            toolDirection.LengthSquared() <= DirectionEpsilonSquared)
        {
            error =
                "[JointSpaceRadialInvalid] Geometry, pose, base, axis, or " +
                "tool direction is invalid.";
            return false;
        }

        if (!float.IsFinite(settings.EqualLinkTolerance) ||
            settings.EqualLinkTolerance < 0f ||
            Mathf.Abs(geometry.Link1Length - geometry.Link2Length) >
            settings.EqualLinkTolerance)
        {
            error =
                "[JointSpaceRadialInvalid] 1:-2:1 radial motion requires " +
                $"equal links; L1={geometry.Link1Length:F6}, " +
                $"L2={geometry.Link2Length:F6}.";
            return false;
        }

        if (!float.IsFinite(settings.AlignmentToleranceRadians) ||
            settings.AlignmentToleranceRadians < 0f ||
            !float.IsFinite(settings.PositionTolerance) ||
            settings.PositionTolerance < 0f ||
            !float.IsFinite(settings.TargetTolerance) ||
            settings.TargetTolerance <= 0f ||
            !float.IsFinite(settings.MaxJointTravelRadians) ||
            settings.MaxJointTravelRadians <= 0f ||
            !float.IsFinite(settings.SingularEnterDistance) ||
            settings.SingularEnterDistance < 0f ||
            !float.IsFinite(settings.SingularExitDistance) ||
            settings.SingularExitDistance <= settings.SingularEnterDistance ||
            settings.SearchSamples < 2 ||
            settings.ValidationSamples < 2 ||
            settings.ArcLengthSamples < 2)
        {
            error =
                "[JointSpaceRadialInvalid] Planner settings are invalid; " +
                "SingularExitDistance must be greater than " +
                "SingularEnterDistance.";
            return false;
        }

        if (!settings.JointLimits.Contains(startJoints))
        {
            error =
                "[JointSpaceRadialInvalid] Start joint pose violates the " +
                "configured joint limits.";
            return false;
        }

        axis = radialAxis.Normalized();
        direction = toolDirection.Normalized();
        if (Mathf.Abs(Mathf.AngleDifference(
                axis.Angle(),
                direction.Angle())) >
            settings.AlignmentToleranceRadians)
        {
            error =
                "[JointSpaceRadialInvalid] Tool direction and radial axis " +
                "must be aligned.";
            return false;
        }

        if (Mathf.Abs(Mathf.AngleDifference(
                startJoints.ToolAngle,
                direction.Angle())) >
            settings.AlignmentToleranceRadians)
        {
            error =
                "[JointSpaceRadialInvalid] Start tool angle does not match " +
                "the requested fixed tool direction.";
            return false;
        }

        Vector2 startWrist =
            PlanarArmKinematics.WristPosition(
                geometry,
                startJoints,
                baseGlobal) -
            baseGlobal;
        float lateral = Mathf.Abs(Cross(axis, startWrist));
        if (lateral > settings.PositionTolerance)
        {
            error =
                "[JointSpaceRadialInvalid] Start wrist is not on the radial " +
                $"axis; lateral={lateral:F6}.";
            return false;
        }

        float invariantAngle =
            startJoints.Theta1 + startJoints.Theta2 * 0.5f;
        float invariantDifference = Mathf.Abs(
            Mathf.AngleDifference(
                invariantAngle,
                axis.Angle()));
        float invariantAxisError = Mathf.Min(
            invariantDifference,
            Mathf.Abs(Mathf.Pi - invariantDifference));
        if (invariantAxisError >
            settings.AlignmentToleranceRadians)
        {
            error =
                "[JointSpaceRadialInvalid] Start joint invariant " +
                "J2+J3/2 is not collinear with the radial axis.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private static bool ValidatePath(
        TransferJointSpaceRadialPath path,
        TransferJointSpaceRadialSettings settings,
        out string error)
    {
        int samples = Mathf.Max(settings.ValidationSamples, 64);
        float previousSigned =
            path.SampleByParameter(0f).SignedWristDistance;
        float targetSigned =
            path.SampleByParameter(1f).SignedWristDistance;
        float monotonicSign = Mathf.Sign(targetSigned - previousSigned);
        for (int i = 0; i <= samples; i++)
        {
            TransferJointSpaceRadialSample sample =
                path.SampleByParameter(i / (float)samples);
            if (!IsFinite(sample.Joints) ||
                !IsFinite(sample.WristGlobal) ||
                !IsFinite(sample.TcpGlobal) ||
                !float.IsFinite(sample.SignedWristDistance) ||
                !settings.JointLimits.Contains(sample.Joints))
            {
                error =
                    "[JointSpaceRadialInvalid] Non-finite or joint-limit " +
                    $"sample at {i}/{samples}.";
                return false;
            }

            if (Mathf.Abs(Mathf.AngleDifference(
                    sample.Joints.ToolAngle,
                    path.ToolDirection.Angle())) >
                settings.AlignmentToleranceRadians)
            {
                error =
                    "[JointSpaceRadialInvalid] Tool direction changed at " +
                    $"sample {i}/{samples}.";
                return false;
            }

            float lateral = Mathf.Abs(Cross(
                path.RadialAxis,
                sample.WristGlobal - path.BaseGlobal));
            if (lateral > settings.PositionTolerance)
            {
                error =
                    "[JointSpaceRadialInvalid] Wrist left the radial axis at " +
                    $"sample {i}/{samples}; lateral={lateral:F6}.";
                return false;
            }

            if (i > 0 &&
                monotonicSign != 0f &&
                (sample.SignedWristDistance - previousSigned) *
                monotonicSign < -settings.PositionTolerance)
            {
                error =
                    "[JointSpaceRadialInvalid] Signed wrist distance is not " +
                    $"monotonic at sample {i}/{samples}.";
                return false;
            }
            previousSigned = sample.SignedWristDistance;
        }

        if (settings.RequireTopologyCrossing &&
            (path.StartTopology == TransferWristTopologyRegion.Singular ||
             path.EndTopology == TransferWristTopologyRegion.Singular ||
             Mathf.Sign(path.SampleByParameter(0f).SignedWristDistance) ==
             Mathf.Sign(path.SampleByParameter(1f).SignedWristDistance) ||
             path.TopologyCrossingCount != 1))
        {
            error =
                "[PlannedFoldThroughViolation] Planned FoldThrough must have " +
                "opposite non-singular endpoint sides and exactly one " +
                $"crossing; start={path.StartTopology}, end={path.EndTopology}, " +
                $"crossings={path.TopologyCrossingCount}.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private static float SignedWristDistance(
        PlanarArmGeometry geometry,
        Vector2 baseGlobal,
        PlanarJointPose startJoints,
        Vector2 radialAxis,
        float s)
    {
        PlanarJointPose joints = new(
            startJoints.Theta1 + s,
            startJoints.Theta2 - 2f * s,
            startJoints.Theta3 + s);
        Vector2 wrist =
            PlanarArmKinematics.WristPosition(
                geometry,
                joints,
                baseGlobal) -
            baseGlobal;
        return wrist.Dot(radialAxis);
    }

    private static float Cross(Vector2 a, Vector2 b)
    {
        return a.X * b.Y - a.Y * b.X;
    }

    private static bool IsFinite(Vector2 value)
    {
        return float.IsFinite(value.X) &&
               float.IsFinite(value.Y);
    }

    private static bool IsFinite(PlanarJointPose pose)
    {
        return float.IsFinite(pose.Theta1) &&
               float.IsFinite(pose.Theta2) &&
               float.IsFinite(pose.Theta3);
    }
}
