// 스킬·소환 공통 베이스. 제자리에서 애니메이션을 한 번 재생하고, 끝나면 Idle로 쉬어간다.
// 시작할 때 플레이어 쪽을 한 번 바라보고, 끝날 때까지 그 방향을 유지한다.
// 무엇이 나가고 무엇을 소환하는지는 아직 정해지지 않아 지금은 모션만 재생하며 피해가 없다.
// 자식 클래스는 재생할 애니메이션만 정한다.
public abstract class PenguMotionStateBase : PenguState
{
    protected PenguMotionStateBase(Pengu owner, StateMachine<Enemy> stateMachine)
        : base(owner, stateMachine)
    {
    }

    protected abstract int AnimationHash { get; }

    public override void Enter()
    {
        if (!pengu.IsTargetDead)
        {
            pengu.FaceTarget();
        }

        pengu.Movement.SetVelocityX(0f);
        pengu.Animation.Play(AnimationHash);
    }

    public override void LogicUpdate()
    {
        if (pengu.Animation.IsFinished(AnimationHash))
        {
            pengu.ChangeToRest();
        }
    }

    public override void PhysicsUpdate()
    {
        pengu.Movement.SetVelocityX(0f);
    }
}
