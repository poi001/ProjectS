// 스킬. 제자리에서 몸을 일으켜 크게 내려치는 모션을 재생한다. 지금은 모션만 있고 피해가 없다. (판정은 기획이 정해지면 넣는다)
// 애니메이션: Skill(gollux_attack_B 0 ~ 18, 한 번 재생)
public class StoneGolemSkillState : StoneGolemStrikeStateBase
{
    public StoneGolemSkillState(StoneGolem owner, StateMachine<Enemy> stateMachine)
        : base(owner, stateMachine)
    {
    }

    protected override int AnimationHash => StoneGolemAnimation.Skill;
}
