using UnityEngine;

// 피격. 슬라이딩 중에 플레이어에게 피해를 입으면 들어온다. (Pengu.OnDamaged)
// 그 자리에 멈춰 피격 그림을 재생하고, Hurt Duration이 지나면 Idle로 쉬어간다. 이 동안 맞아도 다시 시작하지 않는다.
// 바라보는 방향은 슬라이딩하던 방향 그대로다.
// 애니메이션: Hurt(pengu_hurt 0 ~ 3, 반복)
public class PenguHurtState : PenguState
{
    private float _enterTime;

    public PenguHurtState(Pengu owner, StateMachine<Enemy> stateMachine)
        : base(owner, stateMachine)
    {
    }

    public override void Enter()
    {
        _enterTime = Time.time;
        pengu.Movement.SetVelocityX(0f);
        pengu.Animation.Play(PenguAnimation.Hurt);
    }

    public override void LogicUpdate()
    {
        if (Time.time - _enterTime >= pengu.HurtDuration)
        {
            pengu.ChangeToRest();
        }
    }

    public override void PhysicsUpdate()
    {
        pengu.Movement.SetVelocityX(0f);
    }
}
