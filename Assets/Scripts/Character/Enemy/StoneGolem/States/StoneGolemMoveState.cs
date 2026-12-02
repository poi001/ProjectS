using UnityEngine;

// 이동. 좌우 벽 중 더 먼 쪽 끝까지 고정된 속도(Move Speed)로 걸어간다. 피해는 없다.
// 한쪽 끝에 서 있으면 반대쪽 끝으로 간다. (StoneGolem.GetMoveDirection) 걷는 동안에는 가는 방향을 본다.
// 벽에 닿으면 돌아서서 필드 안쪽(걸어온 쪽)을 보고 Idle로 쉬어간다. 예: 오른쪽 끝에 도착하면 왼쪽을 본다.
// 벽에 닿지 못하는 예외 상황에서는 Move Max Duration이 지나면 같은 방식으로 끝낸다.
// 애니메이션: Move(gollux_move 0 ~ 7, 반복)
public class StoneGolemMoveState : StoneGolemState
{
    // 이번 이동에서 걸어가는 방향. 시작할 때 정하고 끝날 때까지 바뀌지 않는다. (오른쪽 1, 왼쪽 -1)
    private float _direction;
    private float _enterTime;

    public StoneGolemMoveState(StoneGolem owner, StateMachine<Enemy> stateMachine)
        : base(owner, stateMachine)
    {
    }

    public override void Enter()
    {
        _enterTime = Time.time;
        _direction = golem.GetMoveDirection();
        golem.Animation.UpdateFacing(_direction);
        golem.Animation.Play(StoneGolemAnimation.Move);
    }

    public override void Exit()
    {
        golem.Movement.SetVelocityX(0f);
    }

    public override void PhysicsUpdate()
    {
        bool isTimeOver = Time.time - _enterTime >= golem.MoveMaxDuration;

        if (golem.Movement.IsBlocked(_direction) || isTimeOver)
        {
            golem.Movement.SetVelocityX(0f);
            golem.Animation.UpdateFacing(-_direction);
            golem.ChangeToRest();
            return;
        }

        golem.Movement.SetVelocityX(_direction * golem.MoveSpeed);
    }
}
