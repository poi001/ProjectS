// 스킬. 부리에서 광선을 쏘는 모션을 재생한다. 지금은 모션만 있고 피해가 없다. (PenguMotionStateBase)
// 애니메이션: Skill(pengu_attack_ray 0 ~ 13, 한 번 재생)
public class PenguSkillState : PenguMotionStateBase
{
    public PenguSkillState(Pengu owner, StateMachine<Enemy> stateMachine)
        : base(owner, stateMachine)
    {
    }

    protected override int AnimationHash => PenguAnimation.Skill;
}
