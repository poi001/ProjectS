using UnityEngine;

// 탄막 기믹. 패턴 게이지가 꽉 찬 채로 Idle이나 플라이에 있으면 들어온다. (Mossback.TryStartBarrage)
// 세 단계로 진행한다.
//  1. 가운데로 이동: 대기 높이를 유지한 채 화면 가로 가운데까지 일정한 속도(BarrageMoveSpeed)로 이동한다.
//  2. 준비자세: 플레이어 쪽을 보고 준비자세(ShotStart 애니메이션)를 한 번 재생한다. 탄막이 시작된다는 전조다.
//  3. 탄막: 게이지가 GaugeDrainDuration에 걸쳐 0%까지 줄어드는 동안, BarrageFireInterval마다 아래쪽 부채꼴로 여러 갈래의 발사체를 쏟아낸다.
//     부채꼴 전체가 좌우로 천천히 흔들려(Mossback.GetBarrageSweepAngle) 갈래 사이의 안전한 틈이 계속 움직인다. (Mossback.FireBarrageVolley)
//     게이지가 0%가 되면 쏘기를 멈추고 그 자리에서 Idle로 쉰다. 이미 쏜 발사체는 벽·땅에 닿을 때까지 날아간다.
// 이동과 준비자세 동안에는 게이지가 줄지 않고 발사체도 나오지 않는다. 몸에 닿아도 피해는 없다.
// 애니메이션: Fly(이동) → ShotStart(준비자세) → Barrage(Enemy3-AttackSmashLoop 시트, 반복)
public class MossbackBarrageState : MossbackState
{
    private enum Step
    {
        MoveToCenter,
        Ready,
        Firing,
    }

    // 가운데에 도착했다고 보는 남은 거리 (단위: 월드 거리)
    private const float ArriveDistance = 0.001f;

    private Step _step;
    // 탄막을 쏘기 시작한 시각. 부채꼴이 흔들리는 각도를 정하는 기준이다.
    private float _fireStartTime;
    private float _nextFireTime;

    public MossbackBarrageState(Mossback owner, StateMachine<Enemy> stateMachine)
        : base(owner, stateMachine)
    {
    }

    public override void Enter()
    {
        _step = Step.MoveToCenter;

        mossback.Movement.SetVelocity(Vector2.zero);
        mossback.Animation.UpdateFacing(mossback.FieldCenterX - mossback.Movement.Position.x);
        mossback.Animation.Play(MossbackAnimation.Fly);
    }

    // 기믹이 중간에 끊기는 경우(플레이어 사망, Mossback 사망 등)에도 그 자리에 멈춘다. 이미 쏜 발사체는 그대로 날아간다.
    public override void Exit()
    {
        mossback.Movement.SetVelocity(Vector2.zero);
    }

    public override void LogicUpdate()
    {
        if (_step == Step.Ready)
        {
            if (mossback.Animation.IsFinished(MossbackAnimation.ShotStart))
            {
                _step = Step.Firing;
                _fireStartTime = Time.time;
                _nextFireTime = Time.time;
                mossback.Animation.Play(MossbackAnimation.Barrage);
            }

            return;
        }

        if (_step != Step.Firing)
        {
            return;
        }

        if (Time.time >= _nextFireTime)
        {
            _nextFireTime += mossback.BarrageFireInterval;
            mossback.FireBarrageVolley(mossback.GetBarrageSweepAngle(Time.time - _fireStartTime));
        }

        if (mossback.DrainGauge(Time.deltaTime))
        {
            mossback.ChangeToIdle(mossback.BarrageIdleDuration);
        }
    }

    public override void PhysicsUpdate()
    {
        if (_step != Step.MoveToCenter)
        {
            mossback.Movement.SetVelocity(Vector2.zero);
            return;
        }

        float positionX = mossback.Movement.Position.x;

        if (Mathf.Abs(mossback.FieldCenterX - positionX) <= ArriveDistance)
        {
            StartReady();
            return;
        }

        // 한 스텝 뒤에 있어야 할 자리를 향해 속도를 정하므로 가운데를 지나치지 않고 정확히 멈춘다.
        float nextX = Mathf.MoveTowards(positionX, mossback.FieldCenterX, mossback.BarrageMoveSpeed * Time.fixedDeltaTime);
        mossback.Movement.SetVelocity(new Vector2((nextX - positionX) / Time.fixedDeltaTime, 0f));
    }

    // 가운데에 도착: 멈춰서 플레이어 쪽을 보고 준비자세를 재생한다.
    private void StartReady()
    {
        _step = Step.Ready;
        mossback.Movement.SetVelocity(Vector2.zero);

        if (!mossback.IsTargetDead)
        {
            mossback.FaceTarget();
        }

        mossback.Animation.Play(MossbackAnimation.ShotStart);
    }
}
