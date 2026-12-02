using UnityEngine;

// Pengu(펭구) 보스. 1페이즈만 있는 지상형 보스다.
// 흐름: Idle → (비중에 따른 확률) 이동(Move) / 스킬(Skill) / 소환(Spawn)
//  - 이동이 끝나면 Idle을 거치지 않고 바로 공격(Attack) / 슬라이딩(Sliding) / 스킬(Skill) / 소환(Spawn) 중 하나를 고른다.
//  - 공격·슬라이딩·스킬·소환·피격(Hurt)이 끝나면 Idle로 쉬어간다. (Pattern Interval)
//  - 이동: 정해진 시간 동안 플레이어 쪽으로 걸어간다. 피해는 없다.
//  - 공격: 플레이어 쪽을 보고 부리로 쫀다. 부리가 닿는 구간에 앞쪽 범위로 판정이 한 번 나간다.
//  - 슬라이딩: 플레이어가 있던 쪽으로 배를 깔고 빠르게 미끄러진다. 벽에 부딪히면 반대쪽으로 튕겨 계속 미끄러지고,
//    정해진 횟수만큼 벽에 부딪히면 끝난다. 미끄러지는 동안 몸에 닿은 플레이어는 피해를 입는다.
//    슬라이딩 중에 플레이어에게 피해를 입으면 슬라이딩이 끊기고 피격(Hurt) 상태가 된다.
//  - 스킬·소환: 모션만 재생한다. 무엇이 나가고 무엇을 소환하는지는 아직 정해지지 않아 피해가 없다.
// 피격(Hurt)은 슬라이딩 중에 맞았을 때만 들어간다. 다른 상태에서는 맞아도 패턴이 끊기지 않는다.
public class Pengu : Enemy
{
    // 슬라이딩이 벽에 닿았는지 볼 때 벽을 찾는 최대 거리 (단위: 월드 거리)
    private const float WallSearchDistance = 100f;

    [Header("패턴")]
    [Tooltip("공격·슬라이딩·스킬·소환·피격이 끝난 뒤 다음 패턴을 시전하기 전까지 Idle로 쉬는 시간입니다. 플레이어가 정비하거나 공격할 수 있는 시간입니다. 이동 뒤에는 쉬지 않고 바로 다음 패턴을 고릅니다. 전투 시작 때의 Idle 시간은 '시작' 항목의 Start Idle Duration에서 따로 정합니다. (단위: 초)")]
    [SerializeField, Min(0f)] private float _patternInterval = 2f;

    [Header("패턴 선택: Idle 다음")]
    [Tooltip("Idle이 끝났을 때 이동을 고르는 비중입니다. Idle 다음 세 비중(이동·스킬·소환)의 합에서 차지하는 비율이 확률이 됩니다. (60 / 20 / 20이면 60%) 0이면 고르지 않습니다.")]
    [SerializeField, Min(0f)] private float _idleMoveWeight = 60f;
    [Tooltip("Idle이 끝났을 때 스킬을 고르는 비중입니다. Idle 다음 세 비중의 합에서 차지하는 비율이 확률이 됩니다. 0이면 고르지 않습니다.")]
    [SerializeField, Min(0f)] private float _idleSkillWeight = 20f;
    [Tooltip("Idle이 끝났을 때 소환을 고르는 비중입니다. Idle 다음 세 비중의 합에서 차지하는 비율이 확률이 됩니다. 0이면 고르지 않습니다.")]
    [SerializeField, Min(0f)] private float _idleSpawnWeight = 20f;

    [Header("패턴 선택: 이동 다음")]
    [Tooltip("이동이 끝났을 때 공격을 고르는 비중입니다. 이동 다음 네 비중(공격·슬라이딩·스킬·소환)의 합에서 차지하는 비율이 확률이 됩니다. (30 / 30 / 20 / 20이면 30%) 0이면 고르지 않습니다.")]
    [SerializeField, Min(0f)] private float _moveAttackWeight = 30f;
    [Tooltip("이동이 끝났을 때 슬라이딩을 고르는 비중입니다. 이동 다음 네 비중의 합에서 차지하는 비율이 확률이 됩니다. 0이면 고르지 않습니다.")]
    [SerializeField, Min(0f)] private float _moveSlidingWeight = 30f;
    [Tooltip("이동이 끝났을 때 스킬을 고르는 비중입니다. 이동 다음 네 비중의 합에서 차지하는 비율이 확률이 됩니다. 0이면 고르지 않습니다.")]
    [SerializeField, Min(0f)] private float _moveSkillWeight = 20f;
    [Tooltip("이동이 끝났을 때 소환을 고르는 비중입니다. 이동 다음 네 비중의 합에서 차지하는 비율이 확률이 됩니다. 0이면 고르지 않습니다.")]
    [SerializeField, Min(0f)] private float _moveSpawnWeight = 20f;

    [Header("이동")]
    [Tooltip("이동 상태에서 플레이어 쪽으로 걷는 속도입니다. 기획이 정해지기 전의 임시값입니다. (단위: 월드 거리/초)")]
    [SerializeField, Min(0.1f)] private float _moveSpeed = 6f;
    [Tooltip("이동 상태가 이어지는 시간입니다. 이 시간이 지나면 바로 다음 패턴(공격·슬라이딩·스킬·소환)을 고릅니다. (단위: 초)")]
    [SerializeField, Min(0f)] private float _moveDuration = 1f;
    [Tooltip("이동 중 플레이어와의 가로 거리가 이 값 이하면 더 다가가지 않고 그 자리에 섭니다. 플레이어와 겹친 채 방향이 계속 뒤집히는 것을 막습니다. (단위: 월드 거리)")]
    [SerializeField, Min(0f)] private float _moveStopDistance = 0.3f;

    [Header("공격")]
    [Tooltip("공격(쪼기)의 피해량입니다. 스탯의 공격력에 곱하는 배율이며 1 = 공격력 그대로입니다. 기획이 정해지기 전의 임시값입니다.")]
    [SerializeField, Min(0f)] private float _attackDamageMultiplier = 1f;
    [Tooltip("공격 모션에서 판정이 시작되는 시점입니다. 애니메이션 진행도(0~1) 기준이며, 부리를 내미는 그림(pengu_attack_peck 3번)에 맞춘 값입니다.\n클립의 프레임 시간을 바꾸면 함께 맞춰야 합니다.")]
    [SerializeField, Range(0f, 1f)] private float _attackHitStartTime = 0.27f;
    [Tooltip("공격 모션에서 판정이 끝나는 시점입니다. 애니메이션 진행도(0~1) 기준이며, 부리를 거두기 시작하는 그림(pengu_attack_peck 6번)에 맞춘 값입니다.\n시작 시점부터 이 시점 전까지 판정이 나가며, 같은 대상은 한 번만 맞습니다.")]
    [SerializeField, Range(0f, 1f)] private float _attackHitEndTime = 0.55f;
    [Tooltip("공격(쪼기)의 판정 범위입니다. 루트 위치 기준이며 오른쪽을 볼 때의 값입니다. 부리가 앞으로 나오는 그림(pengu_attack_peck 3~5번)에서 잰 범위입니다.")]
    [SerializeField] private HitboxShape _attackHitbox = new HitboxShape(new Vector2(1.32f, -0.05f), new Vector2(1.75f, 2f));

    [Header("슬라이딩")]
    [Tooltip("슬라이딩으로 미끄러지는 속도입니다. 기획이 정해지기 전의 임시값입니다. (단위: 월드 거리/초)")]
    [SerializeField, Min(0.1f)] private float _slidingSpeed = 16f;
    [Tooltip("슬라이딩이 끝나는 벽 충돌 횟수입니다. 벽에 부딪힐 때마다 반대쪽으로 튕기며, 이 횟수째 부딪히면 멈추고 Idle로 갑니다.")]
    [SerializeField, Min(1)] private int _slidingWallHitCount = 10;
    [Tooltip("슬라이딩 중 몸에 닿은 플레이어가 입는 피해량입니다. 스탯의 공격력에 곱하는 배율이며 1 = 공격력 그대로입니다. 기획이 정해지기 전의 임시값입니다.")]
    [SerializeField, Min(0f)] private float _slidingDamageMultiplier = 1f;
    [Tooltip("슬라이딩 중의 몸 판정 범위입니다. 루트 위치 기준이며 오른쪽을 볼 때의 값입니다. 엎드린 그림(pengu_slide)의 크기에 맞춘 범위입니다.\n같은 대상은 벽에 한 번 부딪히기 전까지 한 번만 맞고, 벽에 튕겨 방향이 바뀌면 다시 맞을 수 있습니다.")]
    [SerializeField] private HitboxShape _slidingBodyHitbox = new HitboxShape(new Vector2(-0.1f, -0.55f), new Vector2(2.3f, 1f));
    [Tooltip("슬라이딩 중 몸 중심에서 벽까지의 거리가 이 값 이하면 벽에 부딪힌 것으로 봅니다. 엎드린 그림이 서 있는 몸(콜라이더)보다 길어서, 몸 중심에서 그림의 앞 끝(부리)까지의 거리에 맞춘 값입니다. (단위: 월드 거리)")]
    [SerializeField, Min(0f)] private float _slidingWallDistance = 1.16f;
    [Tooltip("슬라이딩이 벽에 닿지 못하는 예외 상황(벽이 없는 맵 등)에서 슬라이딩을 끝내는 최대 시간입니다. (단위: 초)")]
    [SerializeField, Min(0.1f)] private float _slidingMaxDuration = 30f;

    [Header("피격")]
    [Tooltip("슬라이딩 중에 맞아 피격(Hurt) 상태로 멈춰 있는 시간입니다. 이 시간이 지나면 Idle로 갑니다. 기획이 정해지기 전의 임시값입니다. (단위: 초)")]
    [SerializeField, Min(0f)] private float _hurtDuration = 1f;

    public PenguMoveState MoveState { get; private set; }
    public PenguAttackState AttackState { get; private set; }
    public PenguSkillState SkillState { get; private set; }
    public PenguSpawnState SpawnState { get; private set; }
    public PenguSlidingState SlidingState { get; private set; }
    public PenguHurtState HurtState { get; private set; }

    public float MoveSpeed => _moveSpeed;
    public float MoveDuration => _moveDuration;
    public float MoveStopDistance => _moveStopDistance;
    public float AttackDamage => Stats.AttackPower * _attackDamageMultiplier;
    public float AttackHitStartTime => _attackHitStartTime;
    public float AttackHitEndTime => _attackHitEndTime;
    public HitboxShape AttackHitbox => _attackHitbox;
    public float SlidingSpeed => _slidingSpeed;
    public int SlidingWallHitCount => _slidingWallHitCount;
    public float SlidingDamage => Stats.AttackPower * _slidingDamageMultiplier;
    public HitboxShape SlidingBodyHitbox => _slidingBodyHitbox;
    public float SlidingMaxDuration => _slidingMaxDuration;
    public float HurtDuration => _hurtDuration;

    protected override void OnInitCompleted()
    {
        base.OnInitCompleted();
        Vital.Damaged += OnDamaged;
    }

    protected override void OnRelease()
    {
        Vital.Damaged -= OnDamaged;
        base.OnRelease();
    }

    protected override void CreateStates()
    {
        base.CreateStates();
        MoveState = new PenguMoveState(this, stateMachine);
        AttackState = new PenguAttackState(this, stateMachine);
        SkillState = new PenguSkillState(this, stateMachine);
        SpawnState = new PenguSpawnState(this, stateMachine);
        SlidingState = new PenguSlidingState(this, stateMachine);
        HurtState = new PenguHurtState(this, stateMachine);
    }

    // Idle 시간이 끝났을 때 호출된다. (플레이어가 죽어 있는 동안에는 호출되지 않는다)
    // 이동·스킬·소환 중 하나를 비중에 따른 확률로 고른다. 비중이 모두 0이면 다시 Idle로 쉰다.
    public override void ChangeToNextPattern()
    {
        float totalWeight = _idleMoveWeight + _idleSkillWeight + _idleSpawnWeight;

        if (totalWeight <= 0f)
        {
            ChangeToRest();
            return;
        }

        float roll = RollWeight(totalWeight);

        if (roll < _idleMoveWeight)
        {
            stateMachine.ChangeState(MoveState);
        }
        else if (roll < _idleMoveWeight + _idleSkillWeight)
        {
            stateMachine.ChangeState(SkillState);
        }
        else
        {
            stateMachine.ChangeState(SpawnState);
        }
    }

    // 이동이 끝났을 때 이동 상태가 호출한다. Idle을 거치지 않고 바로 다음 패턴을 고른다.
    // 공격·슬라이딩·스킬·소환 중 하나를 비중에 따른 확률로 고른다. 비중이 모두 0이면 Idle로 쉰다.
    public void ChangeToPatternAfterMove()
    {
        float totalWeight = _moveAttackWeight + _moveSlidingWeight + _moveSkillWeight + _moveSpawnWeight;

        if (totalWeight <= 0f)
        {
            ChangeToRest();
            return;
        }

        float roll = RollWeight(totalWeight);

        if (roll < _moveAttackWeight)
        {
            stateMachine.ChangeState(AttackState);
        }
        else if (roll < _moveAttackWeight + _moveSlidingWeight)
        {
            stateMachine.ChangeState(SlidingState);
        }
        else if (roll < _moveAttackWeight + _moveSlidingWeight + _moveSkillWeight)
        {
            stateMachine.ChangeState(SkillState);
        }
        else
        {
            stateMachine.ChangeState(SpawnState);
        }
    }

    // 0 이상 totalWeight 미만의 무작위 값을 고른다. 비중을 앞에서부터 더해 가며 이 값보다 커지는 첫 항목이 뽑힌다.
    // Random.Range는 최댓값도 나올 수 있어, 그 값이 나오면 0으로 바꾼다. (그대로 두면 비중이 0인 마지막 항목이 뽑힐 수 있다)
    private static float RollWeight(float totalWeight)
    {
        float roll = Random.Range(0f, totalWeight);
        return roll < totalWeight ? roll : 0f;
    }

    // 패턴이 끝난 뒤 Idle로 쉬어간다. (Pattern Interval)
    public void ChangeToRest()
    {
        ChangeToIdle(_patternInterval);
    }

    // 슬라이딩이 해당 방향(오른쪽 1, 왼쪽 -1)으로 벽에 부딪혔는지 확인한다.
    // 몸 콜라이더가 지형에 막혔거나, 엎드린 그림의 앞 끝이 벽에 닿는 거리(Sliding Wall Distance) 안에 벽이 있으면 부딪힌 것이다.
    public bool IsSlidingBlocked(float direction)
    {
        if (Movement.IsBlocked(direction))
        {
            return true;
        }

        Vector2 origin = BodyCollider.bounds.center;
        return Movement.GetFreeDistanceToWall(origin, direction, WallSearchDistance) <= _slidingWallDistance;
    }

    protected override void DrawHitboxGizmos(float facingDirection)
    {
        DrawHitboxGizmo(_attackHitbox, facingDirection, "공격");
        DrawHitboxGizmo(_slidingBodyHitbox, facingDirection, "슬라이딩");
    }

    // 슬라이딩 중에 피해를 입으면 슬라이딩을 끊고 피격 상태가 된다. 다른 상태에서는 반응하지 않는다.
    // 이 피해로 체력을 모두 잃었다면(IsDead) 사망·페이즈 전환이 이어서 처리되므로 바꾸지 않는다.
    private void OnDamaged(DamageInfo damageInfo)
    {
        if (CurrentState != SlidingState || Vital.IsDead || IsPhaseTransitioning)
        {
            return;
        }

        stateMachine.ChangeState(HurtState);
    }
}
