using Godot;

[GlobalClass]
public partial class TransferActionZeroProfile : Resource
{
    [ExportGroup("Geometry")]
    [Export(PropertyHint.Range, "0.001,10000,0.001")]
    public float Link1Length { get; set; } = 101f;

    [Export(PropertyHint.Range, "0.001,10000,0.001")]
    public float Link2Length { get; set; } = 101f;

    [Export]
    public Vector2 ToolLocalOffset { get; set; } = new(157f, 0f);

    [Export(PropertyHint.Range, "0,100,0.001")]
    public float ReachEpsilon { get; set; } = 0.5f;

    [ExportGroup("Action zero")]
    [Export(PropertyHint.Range, "-1,1,2")]
    public int BendSign { get; set; } = -1;

    [Export(PropertyHint.Range, "1,179,0.1")]
    public float TargetBendDegrees { get; set; } = 150f;

    [Export]
    public TransferActionZeroWristSide DefaultWristSide { get; set; } =
        TransferActionZeroWristSide.Rear;

    [Export]
    public Vector2 LocalToolDirection { get; set; } = Vector2.Right;

    [Export(PropertyHint.Range, "0.001,100,0.001")]
    public float WristSingularityMargin { get; set; } = 0.5f;

    public bool TryResolve(
        TransferActionZeroCompatibilityOverride compatibility,
        out TransferActionZeroSolution solution,
        out string error)
    {
        return TransferActionZeroResolver.TryResolve(
            ToValue(),
            compatibility,
            out solution,
            out error);
    }

    public TransferActionZeroProfileValue ToValue()
    {
        return new TransferActionZeroProfileValue(
            Link1Length,
            Link2Length,
            ToolLocalOffset,
            ReachEpsilon,
            BendSign,
            TargetBendDegrees,
            DefaultWristSide,
            LocalToolDirection,
            WristSingularityMargin);
    }

    public TransferActionZeroProfileFingerprint CaptureFingerprint()
    {
        return new TransferActionZeroProfileFingerprint(
            Link1Length,
            Link2Length,
            ToolLocalOffset,
            ReachEpsilon,
            BendSign,
            TargetBendDegrees,
            DefaultWristSide,
            LocalToolDirection,
            WristSingularityMargin);
    }
}

public readonly record struct TransferActionZeroProfileValue(
    float Link1Length,
    float Link2Length,
    Vector2 ToolLocalOffset,
    float ReachEpsilon,
    int BendSign,
    float TargetBendDegrees,
    TransferActionZeroWristSide DefaultWristSide,
    Vector2 LocalToolDirection,
    float WristSingularityMargin);

public readonly record struct TransferActionZeroCompatibilityOverride(
    bool UseTargetBendOverride,
    float TargetBendDegrees,
    bool UseWristSideOverride,
    TransferActionZeroWristSide WristSide)
{
    public static TransferActionZeroCompatibilityOverride None => new(
        false,
        0f,
        false,
        TransferActionZeroWristSide.Rear);
}

public readonly record struct TransferActionZeroProfileFingerprint(
    float Link1Length,
    float Link2Length,
    Vector2 ToolLocalOffset,
    float ReachEpsilon,
    int BendSign,
    float TargetBendDegrees,
    TransferActionZeroWristSide WristSide,
    Vector2 LocalToolDirection,
    float WristSingularityMargin)
{
    public bool Matches(
        TransferActionZeroProfile profile,
        float tolerance = 0.0001f)
    {
        if (profile == null)
            return false;

        float safeTolerance = Mathf.Max(tolerance, 0f);
        return Mathf.Abs(Link1Length - profile.Link1Length) <= safeTolerance &&
               Mathf.Abs(Link2Length - profile.Link2Length) <= safeTolerance &&
               ToolLocalOffset.DistanceTo(profile.ToolLocalOffset) <= safeTolerance &&
               Mathf.Abs(ReachEpsilon - profile.ReachEpsilon) <= safeTolerance &&
               BendSign == profile.BendSign &&
               Mathf.Abs(TargetBendDegrees - profile.TargetBendDegrees) <=
               safeTolerance &&
               WristSide == profile.DefaultWristSide &&
               LocalToolDirection.DistanceTo(profile.LocalToolDirection) <=
               safeTolerance &&
               Mathf.Abs(WristSingularityMargin -
                         profile.WristSingularityMargin) <= safeTolerance;
    }
}

public readonly struct TransferActionZeroSolution
{
    public PlanarArmGeometry Geometry { get; }
    public int BendSign { get; }
    public float TargetBendRadians { get; }
    public TransferActionZeroWristSide WristSide { get; }
    public int WristSideSign { get; }
    public Vector2 LocalToolDirection { get; }
    public Vector2 LocalWrist { get; }
    public Vector2 LocalTcp { get; }
    public PlanarJointPose LocalJointPose { get; }
    public float WristDistance { get; }
    public float SignedWristDistance { get; }
    public float TcpRadius { get; }
    public float WristSingularityMargin { get; }

    public TransferActionZeroSolution(
        PlanarArmGeometry geometry,
        int bendSign,
        float targetBendRadians,
        TransferActionZeroWristSide wristSide,
        Vector2 localToolDirection,
        Vector2 localWrist,
        Vector2 localTcp,
        PlanarJointPose localJointPose,
        float wristDistance,
        float tcpRadius,
        float wristSingularityMargin)
    {
        Geometry = geometry;
        BendSign = bendSign;
        TargetBendRadians = targetBendRadians;
        WristSide = wristSide;
        WristSideSign = (int)wristSide;
        LocalToolDirection = localToolDirection;
        LocalWrist = localWrist;
        LocalTcp = localTcp;
        LocalJointPose = localJointPose;
        WristDistance = wristDistance;
        SignedWristDistance =
            localWrist.Dot(localToolDirection);
        TcpRadius = tcpRadius;
        WristSingularityMargin = wristSingularityMargin;
    }
}

public static class TransferActionZeroResolver
{
    private const float DirectionEpsilonSquared = 0.0000001f;
    private const float ResidualTolerance = 0.001f;
    private const float BendToleranceRadians = 0.0002f;

    public static bool TryResolve(
        TransferActionZeroProfileValue profile,
        TransferActionZeroCompatibilityOverride compatibility,
        out TransferActionZeroSolution solution,
        out string error)
    {
        solution = default;
        float targetBendDegrees = compatibility.UseTargetBendOverride
            ? compatibility.TargetBendDegrees
            : profile.TargetBendDegrees;
        TransferActionZeroWristSide wristSide =
            compatibility.UseWristSideOverride
                ? compatibility.WristSide
                : profile.DefaultWristSide;

        if (!IsFinitePositive(profile.Link1Length) ||
            !IsFinitePositive(profile.Link2Length) ||
            !IsFinite(profile.ToolLocalOffset) ||
            !float.IsFinite(profile.ReachEpsilon) ||
            profile.ReachEpsilon < 0f ||
            profile.BendSign is not (-1 or 1) ||
            !float.IsFinite(targetBendDegrees) ||
            targetBendDegrees <= 0f ||
            targetBendDegrees >= 180f ||
            wristSide is not (
                TransferActionZeroWristSide.Rear or
                TransferActionZeroWristSide.Front) ||
            !IsFinite(profile.LocalToolDirection) ||
            profile.LocalToolDirection.LengthSquared() <=
            DirectionEpsilonSquared ||
            !float.IsFinite(profile.WristSingularityMargin) ||
            profile.WristSingularityMargin < 0f)
        {
            error =
                "[ActionZeroProfileMismatch] Profile contains invalid source parameters.";
            return false;
        }

        PlanarArmGeometry geometry = new(
            profile.Link1Length,
            profile.Link2Length,
            profile.ToolLocalOffset,
            profile.ReachEpsilon);
        if (!geometry.IsValid)
        {
            error =
                "[ActionZeroProfileMismatch] Profile geometry has an invalid reachable annulus.";
            return false;
        }

        Vector2 toolDirection = profile.LocalToolDirection.Normalized();
        float targetBendRadians = Mathf.DegToRad(targetBendDegrees);
        float wristDistanceSquared =
            profile.Link1Length * profile.Link1Length +
            profile.Link2Length * profile.Link2Length +
            2f * profile.Link1Length * profile.Link2Length *
            Mathf.Cos(targetBendRadians);
        float wristDistance = Mathf.Sqrt(Mathf.Max(wristDistanceSquared, 0f));
        float innerReach = Mathf.Abs(
            profile.Link1Length - profile.Link2Length);
        if (!float.IsFinite(wristDistance) ||
            wristDistance - innerReach <= profile.WristSingularityMargin)
        {
            error =
                "[ActionZeroProfileMismatch] Target bend enters the configured " +
                $"inner singularity margin: wristDistance={wristDistance:F4}, " +
                $"innerReach={innerReach:F4}, " +
                $"margin={profile.WristSingularityMargin:F4}.";
            return false;
        }

        int wristSideSign = (int)wristSide;
        float signedWristDistance =
            wristSideSign * wristDistance;
        Vector2 localWrist =
            toolDirection * signedWristDistance;
        float toolAngle = toolDirection.Angle();
        Vector2 localTcp =
            localWrist +
            PlanarArmKinematics.Rotate(
                profile.ToolLocalOffset,
                toolAngle);
        PlanarIkResult result = PlanarArmKinematics.Solve(
            geometry,
            localTcp,
            Vector2.Zero,
            toolAngle,
            PlanarJointPose.Zero,
            profile.BendSign,
            PlanarJointLimits.Unbounded,
            toolDirection,
            true);
        if (result.Status != PlanarIkStatus.Exact ||
            result.WasProjected ||
            result.PositionResidual > ResidualTolerance ||
            result.PhysicalBendSign != profile.BendSign)
        {
            error =
                "[ActionZeroProfileMismatch] Profile did not produce an exact " +
                $"IK solution: status={result.Status}, projected={result.WasProjected}, " +
                $"residual={result.PositionResidual:F6}, " +
                $"bendSign={result.PhysicalBendSign}.";
            return false;
        }

        PlanarJointPose localPose = new(
            PlanarArmKinematics.WrapAngle(result.Pose.Theta1),
            PlanarArmKinematics.WrapAngle(result.Pose.Theta2),
            PlanarArmKinematics.WrapAngle(result.Pose.Theta3));
        float actualBend =
            Mathf.Abs(PlanarArmKinematics.WrapAngle(localPose.Theta2));
        if (Mathf.Abs(actualBend - targetBendRadians) >
            BendToleranceRadians)
        {
            error =
                "[ActionZeroProfileMismatch] Resolved Joint3 does not match " +
                $"TargetBend: actual={Mathf.RadToDeg(actualBend):F4}deg, " +
                $"target={targetBendDegrees:F4}deg.";
            return false;
        }

        Vector2 actualWrist = PlanarArmKinematics.WristPosition(
            geometry,
            localPose,
            Vector2.Zero);
        Vector2 actualTcp = PlanarArmKinematics.Forward(
            geometry,
            localPose,
            Vector2.Zero);
        if (actualWrist.DistanceTo(localWrist) > ResidualTolerance ||
            actualTcp.DistanceTo(localTcp) > ResidualTolerance)
        {
            error =
                "[ActionZeroProfileMismatch] Resolved local pose disagrees with " +
                "the derived wrist or TCP.";
            return false;
        }

        solution = new TransferActionZeroSolution(
            geometry,
            profile.BendSign,
            targetBendRadians,
            wristSide,
            toolDirection,
            localWrist,
            localTcp,
            localPose,
            wristDistance,
            localTcp.Length(),
            profile.WristSingularityMargin);
        error = string.Empty;
        return true;
    }

    private static bool IsFinitePositive(float value)
    {
        return float.IsFinite(value) && value > 0f;
    }

    private static bool IsFinite(Vector2 value)
    {
        return float.IsFinite(value.X) && float.IsFinite(value.Y);
    }
}
