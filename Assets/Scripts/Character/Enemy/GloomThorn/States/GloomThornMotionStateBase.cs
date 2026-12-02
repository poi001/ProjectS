// 공격·스킬 공통 베이스. 제자리에서 애니메이션을 한 번 재생하고, 끝나면 Idle로 돌아간다.
// 시작할 때 플레이어 쪽을 한 번 바라보고, 끝날 때까지 그 방향을 유지한다.
// 무엇이 어떻게 맞는지는 아직 정해지지 않아 지금은 모션만 재생하며 피해가 없다.
// 자식 클래스는 재생할 애니메이션만 정한다.
public abstract class GloomThornMotionStateBase : GloomThornState
{
    protected GloomThornMotionStateBase(GloomThorn owner, StateMachine<Enemy> stateMachine)
        : base(owner, stateMachine)
    {
    }

    protected abstract int AnimationHash { get; }

    public override void Enter()
    {
        if (!gloomThorn.IsTargetDead)
        {
            gloomThorn.FaceTarget();
        }

        gloomThorn.Movement.SetVelocityX(0f);
        gloomThorn.Animation.Play(AnimationHash);
    }

    public override void LogicUpdate()
    {
        if (gloomThorn.Animation.IsFinished(AnimationHash))
        {
            gloomThorn.ChangeToRest();
        }
    }

    public override void PhysicsUpdate()
    {
        gloomThorn.Movement.SetVelocityX(0f);
    }
}
