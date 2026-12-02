// 공격. 제자리에서 가시를 펼치는 모션을 재생한다. 지금은 모션만 있고 피해가 없다. (판정은 기획이 정해지면 넣는다)
// 애니메이션: Attack(Bush_Monster-Attack 0 ~ 17, 한 번 재생)
public class GloomThornAttackState : GloomThornMotionStateBase
{
    public GloomThornAttackState(GloomThorn owner, StateMachine<Enemy> stateMachine)
        : base(owner, stateMachine)
    {
    }

    protected override int AnimationHash => GloomThornAnimation.Attack;
}
