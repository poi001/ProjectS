// 소환. 앞을 가리키는 모션을 재생한다. 지금은 모션만 있고 소환되는 것이 없다. (PenguMotionStateBase)
// 애니메이션: Spawn(pengu_attack_ice 0 ~ 7, 한 번 재생)
public class PenguSpawnState : PenguMotionStateBase
{
    public PenguSpawnState(Pengu owner, StateMachine<Enemy> stateMachine)
        : base(owner, stateMachine)
    {
    }

    protected override int AnimationHash => PenguAnimation.Spawn;
}
