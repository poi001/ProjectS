using UnityEngine;

// 스턴. 스매시로 떨어지다가 바닥에 남은 특수 투하물에 닿으면 들어온다. (MossbackSmashState → Mossback.TryStunByRemainingDrop)
// 컨텍스트 메뉴 "Stun (플레이 중)"으로도 들어올 수 있다.
// 공중에서 걸리면 중력을 켜서 바닥으로 떨어지고, 바닥에 닿으면 그 자리에 멈춘다. 이미 바닥에 있으면 바로 멈춘다. (BloodWing과 같은 방식)
// 정해진 시간(StunDuration) 동안 바닥에서 멈춰 있는다. 시간은 바닥에 닿은 순간부터 센다. 끝나면 대기 높이로 돌아가(Rise) Idle로 쉰 뒤 플라이로 넘어간다.
// 스턴 VFX(Mossback.StunVfxPrefab, 공용 StatusVfx_Stun)가 연결되어 있으면 머리 위에 띄운다.
// Mossback은 평소 중력을 끄고 떠 있으므로, 나갈 때(Exit) 중력을 다시 끄고 속도를 0으로 한다.
// 애니메이션: Stun(Enemy3-Hit 시트, 반복 없음). 앞의 세 장을 재생한 뒤 세 번째 그림에서 멈춰 있다가,
//   스턴 시간이 마지막 그림의 길이만큼 남았을 때 네 번째 그림을 재생하고 끝난다. (MossbackAnimation.StunRecoverProgress)
public class MossbackStunState : MossbackState
{
    private float _landTime;
    // 아직 바닥에 닿지 않고 떨어지는 중인지
    private bool _isFalling;
    // 스턴이 풀리는 마지막 그림을 재생하는 중인지
    private bool _isRecovering;

    public MossbackStunState(Mossback owner, StateMachine<Enemy> stateMachine)
        : base(owner, stateMachine)
    {
    }

    public override void Enter()
    {
        mossback.Movement.SetVelocity(Vector2.zero);
        mossback.Animation.Play(MossbackAnimation.Stun);
        mossback.ShowStatusVfx(mossback.StunVfxPrefab);

        // 공중이면 중력을 켜서 떨어뜨리고, 이미 바닥이면 그 자리에서 바로 멈춘다.
        _isFalling = !mossback.Movement.IsGrounded;
        _isRecovering = false;
        _landTime = Time.time;

        if (_isFalling)
        {
            mossback.Movement.SetGravityEnabled(true);
        }
    }

    // 스턴이 중간에 끊기는 경우(플레이어 사망, Mossback 사망 등)에도 VFX를 끄고, 다시 중력을 끈 채 멈춘다.
    public override void Exit()
    {
        mossback.HideStatusVfx(mossback.StunVfxPrefab);
        mossback.Movement.SetGravityEnabled(false);
        mossback.Movement.SetVelocity(Vector2.zero);
    }

    public override void LogicUpdate()
    {
        if (_isRecovering)
        {
            if (mossback.Animation.IsFinished(MossbackAnimation.Stun))
            {
                mossback.ChangeToRise(true);
            }

            return;
        }

        // 세 번째 그림에서 멈춰 둔다. (네 번째 그림으로 넘어가지 않게 한다)
        mossback.Animation.HoldBefore(MossbackAnimation.Stun, MossbackAnimation.StunRecoverProgress);

        if (_isFalling)
        {
            return;
        }

        // 마지막 그림까지 재생한 시각이 스턴이 끝나는 시각이 되도록, 그 그림의 길이만큼 먼저 재생을 시작한다.
        float recoverDuration = Mathf.Max(0f, mossback.Animation.GetRemainingTime(MossbackAnimation.Stun));

        if (Time.time - _landTime < mossback.StunDuration - recoverDuration)
        {
            return;
        }

        _isRecovering = true;
        mossback.Animation.Play(MossbackAnimation.Stun, MossbackAnimation.StunRecoverProgress);
    }

    public override void PhysicsUpdate()
    {
        if (!_isFalling)
        {
            mossback.Movement.SetVelocity(Vector2.zero);
            return;
        }

        // 가로로는 흘러가지 않고 수직으로만 떨어진다.
        mossback.Movement.SetVelocityX(0f);

        if (!mossback.Movement.IsGrounded)
        {
            return;
        }

        // 바닥에 닿았다: 멈추고 중력을 끈다. 스턴 시간은 지금부터 센다.
        _isFalling = false;
        _landTime = Time.time;
        mossback.Movement.SetGravityEnabled(false);
        mossback.Movement.SetVelocity(Vector2.zero);
    }
}
