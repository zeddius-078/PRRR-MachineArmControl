using Godot;

/// <summary>
/// PRRR 等长双连杆机构的极坐标状态。
/// Radius 和 Theta 是控制层唯一的连续运动变量，Branch 只选择固定折叠侧。
/// </summary>
public readonly struct RThetaMotionState
{
    public readonly float Radius;
    public readonly float Theta;
    public readonly int Branch;

    public RThetaMotionState(float radius, float theta, int branch)
    {
        Radius = radius;
        Theta = theta;
        Branch = branch >= 0 ? 1 : -1;
    }

    public RThetaMotionState WithRadius(float radius)
    {
        return new RThetaMotionState(radius, Theta, Branch);
    }

    public RThetaMotionState WithTheta(float theta)
    {
        return new RThetaMotionState(Radius, theta, Branch);
    }
}

/// <summary>
/// R+theta 闭式运动学的派生结果。三个关节角不是独立状态。
/// </summary>
public readonly struct RThetaJointSolution
{
    public readonly float Joint2;
    public readonly float Joint3;
    public readonly float Joint4;
    public readonly float HalfFoldAngle;
    public readonly float SignedWristRadius;

    public RThetaJointSolution(
        float joint2,
        float joint3,
        float joint4,
        float halfFoldAngle,
        float signedWristRadius)
    {
        Joint2 = joint2;
        Joint3 = joint3;
        Joint4 = joint4;
        HalfFoldAngle = halfFoldAngle;
        SignedWristRadius = signedWristRadius;
    }
}

/// <summary>
/// 纯径向 PRRR 闭式运动学。
///
/// 设两段等长主臂均为 L，Joint4 到承片点的共线距离为 T，承片点极坐标为 (R, theta)：
/// d = R - T
/// alpha = acos(d / 2L)
/// q2 = theta - sigma * alpha
/// q3 = 2 * sigma * alpha
/// q4 = -sigma * alpha
///
/// 因此 q2 + q3 + q4 = theta，且正运动学严格返回 R * u(theta)。
/// </summary>
public static class RThetaKinematics
{
    public static Vector2 Direction(float theta)
    {
        // Godot 2D 坐标：0 度向右，正角度沿屏幕坐标顺时针。
        return Vector2.FromAngle(theta);
    }

    public static Vector2 PickupOffset(float radius, float theta)
    {
        return Direction(theta) * radius;
    }

    public static float MinimumRadius(float linkLength, float toolPickupOffset)
    {
        return Mathf.Max(0f, toolPickupOffset - 2f * linkLength);
    }

    public static float MaximumRadius(float linkLength, float toolPickupOffset)
    {
        return toolPickupOffset + 2f * linkLength;
    }

    public static bool TrySolve(
        RThetaMotionState state,
        float linkLength,
        float toolPickupOffset,
        out RThetaJointSolution solution)
    {
        solution = default;
        if (linkLength <= 0.001f || toolPickupOffset < 0f || state.Radius < 0f)
            return false;

        float signedWristRadius = state.Radius - toolPickupOffset;
        float cosAlpha = signedWristRadius / (2f * linkLength);
        if (cosAlpha < -1.00001f || cosAlpha > 1.00001f)
            return false;

        float alpha = Mathf.Acos(Mathf.Clamp(cosAlpha, -1f, 1f));
        float sigma = state.Branch >= 0 ? 1f : -1f;
        float joint2 = state.Theta - sigma * alpha;
        float joint3 = 2f * sigma * alpha;
        float joint4 = -sigma * alpha;

        solution = new RThetaJointSolution(
            joint2,
            joint3,
            joint4,
            alpha,
            signedWristRadius);
        return true;
    }
}
