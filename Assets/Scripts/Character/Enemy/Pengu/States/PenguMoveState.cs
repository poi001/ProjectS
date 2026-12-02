using UnityEngine;

// 이동. 정해진 시간(Move Duration) 동안 플레이어 쪽으로 고정된 속도(Move Speed)로 걸어간다. 피해는 없다.
// 걷는 동안 플레이어가 있는 쪽을 따라가며 그쪽을 본다. 플레이어와의 가로 거리가 Move Stop Distance 이하면 더 다가가지 않고 선다.
// 시간이 지나면 Idle을 거치지 않고 바로 다음 패턴(공격·슬라이딩·스킬·소환)을 고른다. (Pengu.ChangeToPatternAfterMove)
// 애니메이션: Move(pengu_move 0 ~ 7, 반복)
public class PenguMoveState : PenguState
{
    private float _enterTime;

    public PenguMoveState(Pengu owner, StateMachine<Enemy> stateMachine)
        : base(owner, stateMachine)
    {
    }

    public override void Enter()
    {
        _enterTime = Time.time;
        pengu.FaceTarget();
        pengu.Animation.Play(PenguAnimation.Move);
    }

    public override void Exit()
    {
        pengu.Movement.SetVelocityX(0f);
    }

    public override void LogicUpdate()
    {
        if (Time.time - _enterTime >= pengu.MoveDuration)
        {
            pengu.ChangeToPatternAfterMove();
        }
    }

    public override void PhysicsUpdate()
    {
        if (pengu.IsTargetDead || pengu.DistanceToTarget <= pengu.MoveStopDistance)
        {
            pengu.Movement.SetVelocityX(0f);
            return;
        }

        float direction = pengu.DirectionToTarget;
        pengu.Animation.UpdateFacing(direction);
        SetPatternVelocityX(direction * pengu.MoveSpeed);
    }
}
