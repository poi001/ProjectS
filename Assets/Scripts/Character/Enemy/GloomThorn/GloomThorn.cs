using UnityEngine;

// GloomThorn(글룸쏜) 보스. 1페이즈만 있는 지상형 보스이며, 지금은 상태만 준비해 둔 뼈대다.
// 패턴 흐름이 아직 정해지지 않아 Idle이 끝나도 아무 패턴도 고르지 않고 Idle을 유지한다. (ChangeToNextPattern)
// 준비된 상태: 공격(Attack) / 스킬(Skill) / 이동(Move) / 스턴(Stun). 각 상태가 끝나면 Idle로 돌아온다.
//  - 공격·스킬: 제자리에서 가시를 펼치는 모션만 재생한다. 무엇이 어떻게 맞는지는 아직 정해지지 않아 피해가 없다.
//  - 이동: 제자리에서 이동 그림만 재생한다. 어디로 어떻게 움직일지는 아직 정해지지 않아 실제로 움직이지 않는다.
//  - 스턴: 정해진 시간 동안 그 자리에 멈추고 머리 위에 공용 기절 VFX를 띄운다. 발동 조건은 아직 정해지지 않았다.
// 패턴이 정해지면 ChangeToNextPattern에서 ChangeToAttack 등을 호출해 연결한다.
// 플레이 중에는 컴포넌트 컨텍스트 메뉴 "Attack (플레이 중)" 등으로 각 상태를 바로 확인할 수 있다.
public class GloomThorn : Enemy
{
    [Header("이동")]
    [Tooltip("이동 상태가 이어지는 시간입니다. 지금은 제자리에서 이동 그림만 재생하며, 이 시간이 지나면 Idle로 돌아갑니다. 기획이 정해지기 전의 임시값입니다. (단위: 초)")]
    [SerializeField, Min(0f)] private float _moveDuration = 1f;

    [Header("스턴")]
    [Tooltip("스턴에 걸려 멈춰 있는 시간입니다. 기획이 정해지기 전의 임시값입니다. (단위: 초)")]
    [SerializeField, Min(0f)] private float _stunDuration = 3f;
    [Tooltip("스턴하는 동안 머리 위(StatusVfxDisplay의 Anchor)에 띄울 VFX 프리팹입니다. 모든 보스가 함께 쓰는 Assets/Prefabs/FX/StatusVfx_Stun을 연결합니다. 반복 재생되는 Flipbook과 Manual 반환 PooledObject를 가진 프리팹을 씁니다.\n비워 두면 VFX 없이 스턴합니다.")]
    [SerializeField] private GameObject _stunVfxPrefab;

    public GloomThornMoveState MoveState { get; private set; }
    public GloomThornAttackState AttackState { get; private set; }
    public GloomThornSkillState SkillState { get; private set; }
    public GloomThornStunState StunState { get; private set; }

    public float MoveDuration => _moveDuration;
    public float StunDuration => _stunDuration;
    public GameObject StunVfxPrefab => _stunVfxPrefab;

    // 지금 다른 상태로 바꿔도 되는지. 죽었거나 페이즈 전환 중이면 바꾸지 않는다.
    private bool CanChangePattern => IsInitialized && !Vital.IsDead && !IsPhaseTransitioning;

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
                Debug.LogWarning("GloomThorn 루트에 StatusVfxDisplay가 없어 스턴 VFX를 띄우지 않습니다.", this);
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
        MoveState = new GloomThornMoveState(this, stateMachine);
        AttackState = new GloomThornAttackState(this, stateMachine);
        SkillState = new GloomThornSkillState(this, stateMachine);
        StunState = new GloomThornStunState(this, stateMachine);
    }

    // Idle 시간이 끝났을 때 호출된다. 패턴 흐름이 아직 정해지지 않아 아무것도 고르지 않고 Idle을 유지한다.
    public override void ChangeToNextPattern()
    {
    }

    // 상태가 끝난 뒤 Idle로 돌아간다. 패턴 사이에 쉬는 시간은 아직 정해지지 않아 따로 두지 않았다.
    public void ChangeToRest()
    {
        ChangeToIdle(0f);
    }

    // 아래 ChangeTo~는 패턴이 정해지면 그 조건을 확인하는 쪽에서 호출한다. 상태를 바꿨으면 true를 반환한다.
    // 죽었거나 페이즈 전환 중이면 아무것도 하지 않는다.
    public bool ChangeToAttack()
    {
        return TryChangePattern(AttackState);
    }

    public bool ChangeToSkill()
    {
        return TryChangePattern(SkillState);
    }

    public bool ChangeToMove()
    {
        return TryChangePattern(MoveState);
    }

    public bool ChangeToStun()
    {
        return TryChangePattern(StunState);
    }

    private bool TryChangePattern(State<Enemy> state)
    {
        if (!CanChangePattern)
        {
            return false;
        }

        stateMachine.ChangeState(state);
        return true;
    }

    [ContextMenu("Attack (플레이 중)")]
    private void PreviewAttack()
    {
        ChangeToAttack();
    }

    [ContextMenu("Skill (플레이 중)")]
    private void PreviewSkill()
    {
        ChangeToSkill();
    }

    [ContextMenu("Move (플레이 중)")]
    private void PreviewMove()
    {
        ChangeToMove();
    }

    [ContextMenu("Stun (플레이 중)")]
    private void PreviewStun()
    {
        ChangeToStun();
    }
}
