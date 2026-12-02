// 공격(쪼기). 제자리에서 부리를 앞으로 내밀어 쫀다. 부리가 나와 있는 구간에 앞쪽 범위로 판정이 나간다.
// 시작할 때 플레이어 방향을 한 번만 정하고, 끝날 때까지 그 방향을 바라본다. 애니메이션이 끝나면 Idle로 쉬어간다.
// 판정 구간(Attack Hit Start Time ~ Attack Hit End Time)에서는 매 물리 프레임 판정을 내며, 같은 대상은 한 번만 맞는다.
// 애니메이션: Attack(pengu_attack_peck 0 ~ 10, 한 번 재생)
public class PenguAttackState : PenguState
{
    // 시작할 때 정한 방향. 끝날 때까지 바뀌지 않는다. (오른쪽 1, 왼쪽 -1)
    private float _direction;
    // 이번 공격의 판정 구간에 이미 들어갔는지. 처음 들어갈 때 맞은 대상 기록을 비운다.
    private bool _hasHitStarted;

    public PenguAttackState(Pengu owner, StateMachine<Enemy> stateMachine)
        : base(owner, stateMachine)
    {
    }

    public override void Enter()
    {
        _hasHitStarted = false;
        _direction = pengu.IsTargetDead ? pengu.Animation.FacingDirection : pengu.DirectionToTarget;
        pengu.Animation.UpdateFacing(_direction);
        pengu.Movement.SetVelocityX(0f);
        pengu.Animation.Play(PenguAnimation.Attack);
    }

    public override void LogicUpdate()
    {
        if (pengu.Animation.IsFinished(PenguAnimation.Attack))
        {
            pengu.ChangeToRest();
        }
    }

    public override void PhysicsUpdate()
    {
        pengu.Movement.SetVelocityX(0f);

        float normalizedTime = pengu.Animation.GetNormalizedTime(PenguAnimation.Attack);

        if (normalizedTime < pengu.AttackHitStartTime || normalizedTime >= pengu.AttackHitEndTime)
        {
            return;
        }

        if (!_hasHitStarted)
        {
            _hasHitStarted = true;
            pengu.HitChecker.ResetHitTargets();
        }

        pengu.HitChecker.Hit(pengu.AttackHitbox, pengu.AttackDamage, _direction);
    }
}
