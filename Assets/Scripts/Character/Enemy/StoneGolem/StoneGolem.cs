using UnityEngine;

// StoneGolem(스톤골렘) 보스. 1페이즈만 있는 지상형 보스다.
// 흐름: Idle → (체력에 따른 확률) 공격(Attack) / 스킬(Skill) / 이동(Move) / 힐(Heal) → Idle → (반복)
//  - 패턴 선택: Idle이 끝나면 먼저 힐을 할지 정한다. 힐 확률은 현재 체력에 비례해 체력 100%일 때 0%, Heal Max Chance Health Ratio(25%) 이하일 때 Heal Max Chance(25%)다.
//    힐이 아니면 공격·스킬·이동 중 하나를 같은 확률로 고른다.
//  - 공격·스킬: 제자리에서 내려치는 모션만 재생한다. 무엇이 나가고 어떻게 맞는지는 아직 정해지지 않아 피해가 없다.
//  - 이동: 좌우 벽 중 더 먼 쪽 끝까지 고정된 속도로 걸어가고, 도착하면 돌아서서 필드 안쪽을 본다. 피해는 없다.
//  - 힐: 제자리에서 힐 모션을 재생하고, 몸이 번쩍이는 시점에 최대 체력의 일정 비율을 회복한다.
//  - 스턴: 정해진 시간 동안 그 자리에 멈추고 머리 위에 공용 기절 VFX를 띄운다.
// 스턴의 발동 조건은 미정이라 패턴에 연결하지 않았다. 조건이 정해지면 ChangeToStun을 그 조건에서 호출한다.
// 플레이 중에는 컴포넌트 컨텍스트 메뉴 "Heal (플레이 중)", "Stun (플레이 중)"으로 힐과 스턴을 바로 확인할 수 있다.
public class StoneGolem : Enemy
{
    // 이동할 방향을 정할 때 좌우 벽을 찾는 최대 거리 (단위: 월드 거리)
    private const float WallSearchDistance = 100f;
    // 힐이 아닐 때 같은 확률로 고르는 패턴(공격, 스킬, 이동)의 수
    private const int NormalPatternCount = 3;

    [Header("패턴")]
    [Tooltip("패턴 하나가 끝난 뒤 다음 패턴을 시전하기 전까지 Idle로 쉬는 시간입니다. 플레이어가 정비하거나 공격할 수 있는 시간입니다. 전투 시작 때의 Idle 시간은 '시작' 항목의 Start Idle Duration에서 따로 정합니다. (단위: 초)")]
    [SerializeField, Min(0f)] private float _patternInterval = 2f;

    [Header("이동")]
    [Tooltip("이동 상태에서 반대쪽 끝으로 걷는 속도입니다. 기획이 정해지기 전의 임시값입니다. (단위: 월드 거리/초)")]
    [SerializeField, Min(0.1f)] private float _moveSpeed = 5f;
    [Tooltip("이동이 벽에 닿지 못하는 예외 상황에서 이동을 끝내는 최대 시간입니다. (단위: 초)")]
    [SerializeField, Min(0.1f)] private float _moveMaxDuration = 10f;

    [Header("힐")]
    [Tooltip("Idle이 끝났을 때 힐을 고를 확률의 최댓값입니다. 현재 체력이 Heal Max Chance Health Ratio 이하일 때 이 확률이 되고, 체력이 100%일 때는 0입니다. 그 사이는 체력에 비례합니다. 힐을 고르지 않으면 공격·스킬·이동 중 하나를 같은 확률로 고릅니다. (0~1, 0.25 = 25%)")]
    [SerializeField, Range(0f, 1f)] private float _healMaxChance = 0.25f;
    [Tooltip("힐 확률이 최댓값(Heal Max Chance)에 닿는 체력 비율입니다. 현재 체력이 최대 체력의 이 비율 이하이면 힐 확률이 최댓값으로 고정됩니다. (0~1, 0.25 = 체력 25%)")]
    [SerializeField, Range(0f, 0.99f)] private float _healMaxChanceHealthRatio = 0.25f;
    [Tooltip("힐 한 번에 회복하는 양입니다. 최대 체력에 대한 비율이며 0.2 = 최대 체력의 20%입니다. 기획이 정해지기 전의 임시값입니다. (0~1)")]
    [SerializeField, Range(0f, 1f)] private float _healRatio = 0.2f;
    [Tooltip("힐 모션에서 체력이 회복되는 시점입니다. 애니메이션 진행도(0~1) 기준이며, 몸이 밝게 번쩍이는 그림(gollux_healing 19번)에 맞춘 값입니다.\n클립의 프레임 시간을 바꾸면 함께 맞춰야 합니다.")]
    [SerializeField, Range(0.01f, 1f)] private float _healTime = 0.76f;

    [Header("스턴")]
    [Tooltip("스턴에 걸려 멈춰 있는 시간입니다. 기획이 정해지기 전의 임시값입니다. (단위: 초)")]
    [SerializeField, Min(0f)] private float _stunDuration = 3f;
    [Tooltip("스턴하는 동안 머리 위(StatusVfxDisplay의 Anchor)에 띄울 VFX 프리팹입니다. 모든 보스가 함께 쓰는 Assets/Prefabs/FX/StatusVfx_Stun을 연결합니다. 반복 재생되는 Flipbook과 Manual 반환 PooledObject를 가진 프리팹을 씁니다.\n비워 두면 VFX 없이 스턴합니다.")]
    [SerializeField] private GameObject _stunVfxPrefab;

    public StoneGolemMoveState MoveState { get; private set; }
    public StoneGolemAttackState AttackState { get; private set; }
    public StoneGolemSkillState SkillState { get; private set; }
    public StoneGolemHealState HealState { get; private set; }
    public StoneGolemStunState StunState { get; private set; }

    public float MoveSpeed => _moveSpeed;
    public float MoveMaxDuration => _moveMaxDuration;
    public float HealAmount => Vital.MaxHealth * _healRatio;
    public float HealTime => _healTime;
    public float StunDuration => _stunDuration;
    public GameObject StunVfxPrefab => _stunVfxPrefab;

    protected override bool OnInit(BattleContext context)
    {
        if (!base.OnInit(context))
        {
            return false;
        }

        if (_stunVfxPrefab != null)
        {
            if (StatusVfx == null)
            {
                Debug.LogWarning("StoneGolem 루트에 StatusVfxDisplay가 없어 스턴 VFX를 띄우지 않습니다.", this);
            }
            else if (PoolManager.HasInstance)
            {
                // 첫 스턴 때 생성 비용으로 끊기지 않도록 미리 하나 만들어 둔다.
                PoolManager.Instance.Prewarm(_stunVfxPrefab, 1);
            }
        }

        return true;
    }

    protected override void CreateStates()
    {
        base.CreateStates();
        MoveState = new StoneGolemMoveState(this, stateMachine);
        AttackState = new StoneGolemAttackState(this, stateMachine);
        SkillState = new StoneGolemSkillState(this, stateMachine);
        HealState = new StoneGolemHealState(this, stateMachine);
        StunState = new StoneGolemStunState(this, stateMachine);
    }

    // Idle 시간이 끝났을 때 호출된다. (플레이어가 죽어 있는 동안에는 호출되지 않는다)
    // 먼저 체력에 따른 확률로 힐을 할지 정하고, 힐이 아니면 공격·스킬·이동 중 하나를 같은 확률로 고른다.
    public override void ChangeToNextPattern()
    {
        if (Random.value < GetHealChance())
        {
            stateMachine.ChangeState(HealState);
            return;
        }

        int patternIndex = Random.Range(0, NormalPatternCount);

        if (patternIndex == 0)
        {
            stateMachine.ChangeState(AttackState);
        }
        else if (patternIndex == 1)
        {
            stateMachine.ChangeState(SkillState);
        }
        else
        {
            stateMachine.ChangeState(MoveState);
        }
    }

    // 지금 체력에서 Idle 뒤에 힐을 고를 확률(0~1). 체력 100%일 때 0, Heal Max Chance Health Ratio 이하일 때 Heal Max Chance이고 그 사이는 체력에 비례한다.
    public float GetHealChance()
    {
        float healthRatio = Vital.MaxHealth > 0f ? Vital.CurrentHealth / Vital.MaxHealth : 1f;
        return _healMaxChance * Mathf.InverseLerp(1f, _healMaxChanceHealthRatio, healthRatio);
    }

    // 이동 상태가 걸어갈 방향(오른쪽 1, 왼쪽 -1). 좌우 벽 중 더 먼 쪽이다.
    // 한쪽 끝에 서 있으면 반대쪽 끝으로 가고, 필드 가운데쯤에서 시작했다면 더 멀리 있는 끝으로 간다. 거리가 같으면 오른쪽이다.
    public float GetMoveDirection()
    {
        Vector2 origin = BodyCollider.bounds.center;
        float rightDistance = Movement.GetFreeDistanceToWall(origin, 1f, WallSearchDistance);
        float leftDistance = Movement.GetFreeDistanceToWall(origin, -1f, WallSearchDistance);
        return rightDistance >= leftDistance ? 1f : -1f;
    }

    // 패턴이 끝난 뒤 Idle로 쉬어간다. (Pattern Interval)
    public void ChangeToRest()
    {
        ChangeToIdle(_patternInterval);
    }

    // 힐 상태로 바꾼다. 바꿨으면 true를 반환한다. 죽었거나 페이즈 전환 중이면 아무것도 하지 않는다. (컨텍스트 메뉴 확인용)
    public bool ChangeToHeal()
    {
        if (!IsInitialized || Vital.IsDead || IsPhaseTransitioning)
        {
            return false;
        }

        stateMachine.ChangeState(HealState);
        return true;
    }

    // 스턴 조건이 정해지면 그 조건을 확인하는 쪽에서 호출한다. 스턴 상태로 바꿨으면 true를 반환한다.
    // 죽었거나 페이즈 전환 중이면 아무것도 하지 않는다.
    public bool ChangeToStun()
    {
        if (!IsInitialized || Vital.IsDead || IsPhaseTransitioning)
        {
            return false;
        }

        stateMachine.ChangeState(StunState);
        return true;
    }

    [ContextMenu("Heal (플레이 중)")]
    private void PreviewHeal()
    {
        ChangeToHeal();
    }

    [ContextMenu("Stun (플레이 중)")]
    private void PreviewStun()
    {
        ChangeToStun();
    }
}
