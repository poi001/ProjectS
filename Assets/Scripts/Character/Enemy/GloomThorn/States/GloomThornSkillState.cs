// 스킬. 공격과 같은 그림(가시를 펼치는 모션)을 재생한다. 지금은 모션만 있고 피해가 없다. (판정은 기획이 정해지면 넣는다)
// 애니메이션: Skill(Bush_Monster-Attack 0 ~ 17, 한 번 재생)
public class GloomThornSkillState : GloomThornMotionStateBase
{
    public GloomThornSkillState(GloomThorn owner, StateMachine<Enemy> stateMachine)
        : base(owner, stateMachine)
    {
    }

    protected override int AnimationHash => GloomThornAnimation.Skill;
}
