using Godot;
using System;

/// <summary>
/// 单臂动画执行层。负责把已确定的关节姿态交给 Tween 播放，不决定目标工站或任务顺序。
/// </summary>
public partial class MotionExecutor : Node
{
    // 上层通过信号观察动作生命周期，避免直接操作内部 Tween。
    [Signal] public delegate void MotionStartedEventHandler(string action);
    [Signal] public delegate void PhaseChangedEventHandler(string phase);
    [Signal] public delegate void MotionPausedEventHandler();
    [Signal] public delegate void MotionResumedEventHandler();
    [Signal] public delegate void MotionCompletedEventHandler(string phase);
    [Signal] public delegate void MotionFailedEventHandler(string reason);

    // 每次只允许一个活动 Tween，起止姿态用于按进度插值三个关节角。
    private Tween _tween;
    private PlanarJointPose _startPose;
    private PlanarJointPose _targetPose;
    private SingleArmMotionPhase _phase = SingleArmMotionPhase.Idle;
    private SingleArmMotionPhase _completionPhase = SingleArmMotionPhase.Idle;
    private bool _applyTargetPoseOnFinish;

    // 参考路径使用一个全局 Tween 推进，避免在三段边界分别启动 Tween 造成停顿。
    private bool _playingPath;
    private bool _reversePath;
    private SingleArmReferencePath _path;
    private float[] _pathLengths = Array.Empty<float>();
    private float _pathTotalLength;

    public SingleArmRig Rig { get; private set; }
    public AnimationProfile Profile { get; private set; }
    public bool IsBusy { get; private set; }
    public bool IsPaused { get; private set; }
    public string LastError { get; private set; } = string.Empty;
    public SingleArmMotionPhase CurrentPhase => _phase;

    /// <summary>绑定已配置的逻辑骨架与动画设计资产，并清理旧动画状态。</summary>
    public bool Configure(SingleArmRig rig, AnimationProfile profile)
    {
        if (rig == null || !rig.IsConfigured)
            return Fail("MotionExecutor requires a configured SingleArmRig.");
        if (profile == null)
            return Fail("AnimationProfile is missing.");
        if (!profile.TryValidate(out string error))
            return Fail(error);

        KillTween();
        Rig = rig;
        Profile = profile;
        LastError = string.Empty;
        return true;
    }

    /// <summary>仅在空闲时切换动画配置，防止同一动作中途改变节奏。</summary>
    public bool SetProfile(AnimationProfile profile)
    {
        if (IsBusy)
            return Fail("Animation profile cannot change while motion is running.");
        if (profile == null)
            return Fail("AnimationProfile is missing.");
        if (!profile.TryValidate(out string error))
            return Fail(error);
        Profile = profile;
        LastError = string.Empty;
        return true;
    }

    /// <summary>先委托 Rig 求解 TCP，再使用同一姿态播放接口执行动画。</summary>
    public bool TryMoveToTcp(Vector2 targetLocal, float toolAngleRadians, SingleArmMotionPhase phase)
    {
        if (!ReadyForAction())
            return false;
        if (!Rig.TrySolveTcp(targetLocal, toolAngleRadians, out PlanarIkResult result))
            return Fail(Rig.LastError);
        return TryMoveToPose(result.Pose, phase);
    }

    /// <summary>校验目标姿态并按 Profile 计算本阶段实际运动时长。</summary>
    public bool TryMoveToPose(PlanarJointPose pose, SingleArmMotionPhase phase)
    {
        if (!ReadyForAction())
            return false;
        if (!Rig.IsPoseWithinLimits(pose))
            return Fail("Requested joint pose violates ArmDefinition limits.");

        // 时长同时受最大关节角差和 TCP 路程约束，不能快于 Profile 的速度上限。
        _startPose = Rig.CurrentPose;
        _targetPose = pose;
        float maxJointDelta = Mathf.Max(
            Mathf.Abs(_targetPose.Theta1 - _startPose.Theta1),
            Mathf.Max(
                Mathf.Abs(_targetPose.Theta2 - _startPose.Theta2),
                Mathf.Abs(_targetPose.Theta3 - _startPose.Theta3)));
        Vector2 targetTcp = PlanarArmKinematics.Forward(Rig.Geometry, _targetPose, Vector2.Zero);
        float tcpDistance = Rig.TcpLocalPosition.DistanceTo(targetTcp);
        float duration = Profile.ResolveDuration(phase, maxJointDelta, tcpDistance);

        // Tween 只插值逻辑关节角，Sprite 由 Joint 父子层级自动跟随。
        BeginAction(phase);
        _playingPath = false;
        _applyTargetPoseOnFinish = true;
        _tween = CreateTween();
        _tween.SetTrans(Profile.Transition);
        _tween.SetEase(Profile.Ease);
        _tween.TweenMethod(Callable.From<float>(ApplyProgress), 0f, 1f, duration);
        _tween.Finished += OnTweenFinished;
        return true;
    }

    /// <summary>
    /// 按整条路径的统一进度播放参考 Demo 的径向、过渡和直排阶段。
    /// reverse=true 时反向采样同一条路径，保证撤回轨迹与伸出轨迹一致。
    /// </summary>
    public bool TryMoveAlongPath(
        SingleArmReferencePath path,
        bool reverse,
        SingleArmMotionPhase completionPhase)
    {
        if (!ReadyForAction())
            return false;
        if (path.Segments == null || path.Segments.Length == 0 ||
            !float.IsFinite(path.TotalDuration) || path.TotalDuration <= 0f)
            return Fail("Reference path is empty or has an invalid duration.");

        _path = path;
        _reversePath = reverse;
        RebuildPathLengthCache();
        if (!float.IsFinite(_pathTotalLength) || _pathTotalLength <= 0.001f)
            return Fail("Reference path has no measurable TCP travel.");

        BeginAction(completionPhase);
        _playingPath = true;
        _applyTargetPoseOnFinish = false;
        if (!ApplyPathProgress(0f))
            return false;

        // 缓动只应用一次；段内位置按累计弧长分配，不在段边界重新减速。
        _tween = CreateTween();
        _tween.SetTrans(Profile.Transition);
        _tween.SetEase(Profile.Ease);
        _tween.TweenMethod(Callable.From<float>(ApplyPathProgressFromTween), 0f, 1f, path.TotalDuration);
        _tween.Finished += OnTweenFinished;
        return true;
    }

    /// <summary>执行 Pick、Place 或动作间隔等不改变姿态的纯停顿阶段。</summary>
    public bool TryDwell(SingleArmMotionPhase phase)
    {
        if (!ReadyForAction())
            return false;
        BeginAction(phase);
        _playingPath = false;
        _applyTargetPoseOnFinish = false;
        _tween = CreateTween();
        _tween.TweenInterval(Profile.DwellFor(phase));
        _tween.Finished += OnTweenFinished;
        return true;
    }

    /// <summary>暂停当前 Tween，保留当前姿态和阶段。</summary>
    public void Pause()
    {
        if (!IsBusy || IsPaused || _tween == null)
            return;
        _tween.Pause();
        IsPaused = true;
        EmitSignal(SignalName.MotionPaused);
    }

    /// <summary>从暂停位置继续当前 Tween。</summary>
    public void Resume()
    {
        if (!IsBusy || !IsPaused || _tween == null)
            return;
        _tween.Play();
        IsPaused = false;
        EmitSignal(SignalName.MotionResumed);
    }

    /// <summary>终止当前动作并立即恢复 Rig 的 Home 姿态。</summary>
    public void CancelAndReset()
    {
        KillTween();
        if (Rig != null && Rig.IsConfigured)
            Rig.ApplyPose(Rig.HomePose);
        _phase = SingleArmMotionPhase.Idle;
        EmitSignal(SignalName.PhaseChanged, _phase.ToString());
    }

    private bool ReadyForAction()
    {
        if (IsBusy)
            return Fail("MotionExecutor is already running an action.");
        if (Rig == null || !Rig.IsConfigured || Profile == null)
            return Fail("MotionExecutor is not configured.");
        return true;
    }

    private void BeginAction(SingleArmMotionPhase phase)
    {
        IsBusy = true;
        IsPaused = false;
        LastError = string.Empty;
        _phase = phase;
        _completionPhase = phase;
        EmitSignal(SignalName.MotionStarted, phase.ToString());
        EmitSignal(SignalName.PhaseChanged, phase.ToString());
    }

    // 三个关节使用相同归一化进度，保证本阶段同时到达目标姿态。
    private void ApplyProgress(float progress)
    {
        Rig.ApplyPose(new PlanarJointPose(
            Mathf.Lerp(_startPose.Theta1, _targetPose.Theta1, progress),
            Mathf.Lerp(_startPose.Theta2, _targetPose.Theta2, progress),
            Mathf.Lerp(_startPose.Theta3, _targetPose.Theta3, progress)));
    }

    private void ApplyPathProgressFromTween(float progress) => ApplyPathProgress(progress);

    /// <summary>按路径弧长定位当前段，并使用关节插值或逐帧 TCP/IK 求解执行该段。</summary>
    private bool ApplyPathProgress(float progress)
    {
        if (!_playingPath || _path.Segments == null || _path.Segments.Length == 0)
            return false;

        float normalized = Mathf.Clamp(progress, 0f, 1f);
        float distance = (_reversePath ? 1f - normalized : normalized) * _pathTotalLength;
        int segmentIndex = _path.Segments.Length - 1;
        float localT = 1f;

        for (int index = 0; index < _path.Segments.Length; index++)
        {
            float length = Mathf.Max(_pathLengths[index], 0.001f);
            if (distance <= length || index == _path.Segments.Length - 1)
            {
                segmentIndex = index;
                localT = Mathf.Clamp(distance / length, 0f, 1f);
                break;
            }
            distance -= length;
        }

        SingleArmPathSegment segment = _path.Segments[segmentIndex];
        SetPathPhase(segment.Kind);
        if (segment.HasJointPose)
        {
            Rig.ApplyPose(LerpPose(segment.PoseA, segment.PoseB, localT));
            return true;
        }

        Vector2 target = segment.A.Lerp(segment.B, localT);
        float angle = Mathf.LerpAngle(segment.AngleA, segment.AngleB, localT);
        if (!Rig.TrySolveTcp(target, angle, out PlanarIkResult result))
        {
            AbortActiveMotion($"Reference path {segment.Kind} failed: {Rig.LastError}");
            return false;
        }

        Rig.ApplyPose(result.Pose);
        return true;
    }

    private void RebuildPathLengthCache()
    {
        _pathLengths = new float[_path.Segments.Length];
        _pathTotalLength = 0f;
        for (int index = 0; index < _path.Segments.Length; index++)
        {
            float length = EstimateSegmentLength(_path.Segments[index]);
            _pathLengths[index] = length;
            _pathTotalLength += length;
        }
    }

    private float EstimateSegmentLength(SingleArmPathSegment segment)
    {
        if (!segment.HasJointPose)
            return segment.Length;

        const int samples = 24;
        float length = 0f;
        Vector2 previous = PlanarArmKinematics.Forward(Rig.Geometry, segment.PoseA, Vector2.Zero);
        for (int index = 1; index <= samples; index++)
        {
            PlanarJointPose pose = LerpPose(segment.PoseA, segment.PoseB, index / (float)samples);
            Vector2 current = PlanarArmKinematics.Forward(Rig.Geometry, pose, Vector2.Zero);
            length += previous.DistanceTo(current);
            previous = current;
        }
        return length;
    }

    private void SetPathPhase(SingleArmPathSegmentKind kind)
    {
        SingleArmMotionPhase phase = kind switch
        {
            SingleArmPathSegmentKind.Centered => SingleArmMotionPhase.Centered,
            SingleArmPathSegmentKind.Radial => SingleArmMotionPhase.Radial,
            SingleArmPathSegmentKind.Transition => SingleArmMotionPhase.Transition,
            _ => SingleArmMotionPhase.Inline
        };
        if (_phase == phase)
            return;
        _phase = phase;
        EmitSignal(SignalName.PhaseChanged, phase.ToString());
    }

    private static PlanarJointPose LerpPose(PlanarJointPose a, PlanarJointPose b, float t) => new(
        Mathf.Lerp(a.Theta1, b.Theta1, t),
        Mathf.Lerp(a.Theta2, b.Theta2, t),
        Mathf.Lerp(a.Theta3, b.Theta3, t));

    // 运动阶段显式落到目标姿态；停顿阶段不覆盖已有姿态。
    private void OnTweenFinished()
    {
        if (_playingPath && !ApplyPathProgress(1f))
            return;
        if (_applyTargetPoseOnFinish)
            Rig.ApplyPose(_targetPose);

        string completed = _completionPhase.ToString();
        _tween = null;
        IsBusy = false;
        IsPaused = false;
        _playingPath = false;
        _applyTargetPoseOnFinish = false;
        EmitSignal(SignalName.MotionCompleted, completed);
    }

    private void AbortActiveMotion(string reason)
    {
        if (_tween != null)
            _tween.Kill();
        _tween = null;
        IsBusy = false;
        IsPaused = false;
        _playingPath = false;
        _applyTargetPoseOnFinish = false;
        LastError = reason;
        EmitSignal(SignalName.MotionFailed, reason);
    }

    private void KillTween()
    {
        if (_tween != null)
            _tween.Kill();
        _tween = null;
        IsBusy = false;
        IsPaused = false;
        _playingPath = false;
        _applyTargetPoseOnFinish = false;
    }

    private bool Fail(string reason)
    {
        LastError = reason;
        EmitSignal(SignalName.MotionFailed, reason);
        return false;
    }
}
