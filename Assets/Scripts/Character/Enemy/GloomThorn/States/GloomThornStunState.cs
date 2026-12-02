using UnityEngine;

// 스턴(기절). 정해진 시간(GloomThorn의 Stun Duration) 동안 그 자리에 멈춰 있다.
// 스턴하는 동안 머리 위에 기절 VFX(GloomThorn.StunVfxPrefab, 공용 StatusVfx_Stun)를 띄운다. 스턴이 끝나면 Idle로 돌아간다.
// 발동 조건은 아직 정해지지 않았다. (GloomThorn.ChangeToStun)
// 애니메이션: Stun(Bush_Monster-Hit 0 ~ 3, 반복)
public class GloomThornStunState : GloomThornState
{
    private float _enterTime;

    public GloomThornStunState(GloomThorn owner, StateMachine<Enemy> stateMachine)
        : base(owner, stateMachine)
    {
    }

    public override void Enter()
    {
        _enterTime = Time.time;
        gloomThorn.Movement.SetVelocityX(0f);
        gloomThorn.Animation.Play(GloomThornAnimation.Stun);
        gloomThorn.ShowStatusVfx(gloomThorn.StunVfxPrefab);
    }

    // 스턴이 중간에 끊기는 경우(플레이어 사망, GloomThorn 사망 등)에도 VFX를 끈다.
    public override void Exit()
    {
        gloomThorn.HideStatusVfx(gloomThorn.StunVfxPrefab);
    }

    public override void LogicUpdate()
    {
        if (Time.time - _enterTime >= gloomThorn.StunDuration)
        {
            gloomThorn.ChangeToRest();
        }
    }

    public override void PhysicsUpdate()
    {
        gloomThorn.Movement.SetVelocityX(0f);
    }
}
