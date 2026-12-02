using UnityEngine;

// 이동. 지금은 제자리에서 이동 그림만 재생하고, Move Duration이 지나면 Idle로 돌아간다.
// 어디로 어떻게 움직일지는 아직 정해지지 않아 실제로 움직이지 않는다. 바라보는 방향도 바꾸지 않는다.
// 이동 규칙이 정해지면 PhysicsUpdate에서 EnemyState.SetPatternVelocityX로 움직인다.
// 애니메이션: Move(Bush_Monster-Run 0 ~ 6, 반복)
public class GloomThornMoveState : GloomThornState
{
    private float _enterTime;

    public GloomThornMoveState(GloomThorn owner, StateMachine<Enemy> stateMachine)
        : base(owner, stateMachine)
    {
    }

    public override void Enter()
    {
        _enterTime = Time.time;
        gloomThorn.Movement.SetVelocityX(0f);
        gloomThorn.Animation.Play(GloomThornAnimation.Move);
    }

    public override void LogicUpdate()
    {
        if (Time.time - _enterTime >= gloomThorn.MoveDuration)
        {
            gloomThorn.ChangeToRest();
        }
    }

    public override void PhysicsUpdate()
    {
        gloomThorn.Movement.SetVelocityX(0f);
    }
}
