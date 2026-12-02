using UnityEngine;

// 슬라이딩. 시작할 때 플레이어가 있는 쪽으로 배를 깔고 빠르게 미끄러진다. (Sliding Speed)
//  - 방향은 시작할 때 한 번만 정하고, 플레이어가 반대쪽으로 넘어가도 바꾸지 않는다.
//  - 벽에 부딪히면 반대쪽으로 튕겨 계속 미끄러진다. Sliding Wall Hit Count번째로 부딪히면 멈추고 필드 안쪽을 본 뒤 Idle로 쉬어간다.
//  - 미끄러지는 동안 플레이어가 몸에 닿으면 피해를 입는다. 같은 대상은 벽에 한 번 부딪히기 전까지 한 번만 맞고,
//    벽에 튕겨 방향이 바뀌면 맞은 대상 기록을 비워 다시 맞을 수 있다. (플레이어와는 서로 관통한다)
//  - 슬라이딩 중에 플레이어에게 피해를 입으면 Pengu가 이 상태를 끊고 피격(Hurt) 상태로 바꾼다. (Pengu.OnDamaged)
// 미끄러지는 동안 중력을 끄고 가로로만 움직인다. 중력이 켜져 있으면 바닥 마찰 때문에 정한 속도보다 느려진다. (Knight 슬라이딩과 같다)
// 벽에 닿지 못하는 예외 상황에서는 Sliding Max Duration이 지나면 같은 방식으로 끝낸다.
// 애니메이션: Sliding(pengu_slide 0 ~ 4, 반복)
public class PenguSlidingState : PenguState
{
    // 지금 미끄러지는 방향 (오른쪽 1, 왼쪽 -1). 벽에 부딪힐 때만 뒤집힌다.
    private float _direction;
    private float _enterTime;
    // 이번 슬라이딩에서 벽에 부딪힌 횟수
    private int _wallHitCount;

    public PenguSlidingState(Pengu owner, StateMachine<Enemy> stateMachine)
        : base(owner, stateMachine)
    {
    }

    public override void Enter()
    {
        _enterTime = Time.time;
        _wallHitCount = 0;
        _direction = pengu.IsTargetDead ? pengu.Animation.FacingDirection : pengu.DirectionToTarget;

        pengu.HitChecker.ResetHitTargets();
        pengu.Movement.SetGravityEnabled(false);
        pengu.Animation.UpdateFacing(_direction);
        pengu.Animation.Play(PenguAnimation.Sliding);
    }

    // 슬라이딩이 중간에 끊기는 경우(피격, 플레이어 사망, Pengu 사망 등)에도 그 자리에 멈추고 중력을 되돌린다.
    public override void Exit()
    {
        pengu.Movement.SetGravityEnabled(true);
        pengu.Movement.SetVelocity(Vector2.zero);
    }

    public override void PhysicsUpdate()
    {
        if (Time.time - _enterTime >= pengu.SlidingMaxDuration)
        {
            Finish();
            return;
        }

        if (pengu.IsSlidingBlocked(_direction))
        {
            _wallHitCount++;

            if (_wallHitCount >= pengu.SlidingWallHitCount)
            {
                // 벽 앞에 붙어 있는 플레이어도 맞도록 멈춘 자리에서 몸 판정을 한 번 더 낸다.
                HitBody();
                Finish();
                return;
            }

            // 튕기는 순간의 판정은 아래의 한 번뿐이다. 기록을 비우기 전에 또 판정을 내면 같은 물리 스텝에 두 번 맞아,
            // 첫 타격을 블로킹으로 막은 플레이어가 곧바로 두 번째 타격을 맞는다.
            _direction = -_direction;
            pengu.Animation.UpdateFacing(_direction);
            pengu.HitChecker.ResetHitTargets();
        }

        pengu.Movement.SetVelocity(new Vector2(_direction * pengu.SlidingSpeed, 0f));
        HitBody();
    }

    // 몸에 닿은 플레이어에게 피해를 준다. 맞은 대상은 기록되므로 벽에 튕기기 전까지 다시 맞지 않는다.
    private void HitBody()
    {
        pengu.HitChecker.Hit(pengu.SlidingBodyHitbox, pengu.SlidingDamage, _direction);
    }

    // 슬라이딩을 끝낸다. 멈추고 필드 안쪽(미끄러져 온 쪽)을 본 뒤 Idle로 쉬어간다.
    private void Finish()
    {
        pengu.Movement.SetVelocity(Vector2.zero);
        pengu.Animation.UpdateFacing(-_direction);
        pengu.ChangeToRest();
    }
}
