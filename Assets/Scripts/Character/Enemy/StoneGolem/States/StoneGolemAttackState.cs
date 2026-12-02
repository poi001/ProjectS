// 공격. 제자리에서 주먹으로 바닥을 치는 모션을 재생한다. 지금은 모션만 있고 피해가 없다. (판정은 기획이 정해지면 넣는다)
// 애니메이션: Attack(gollux_attack_A 0 ~ 16, 한 번 재생)
public class StoneGolemAttackState : StoneGolemStrikeStateBase
{
    public StoneGolemAttackState(StoneGolem owner, StateMachine<Enemy> stateMachine)
        : base(owner, stateMachine)
    {
    }

    protected override int AnimationHash => StoneGolemAnimation.Attack;
}
