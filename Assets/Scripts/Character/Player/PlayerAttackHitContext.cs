// 기본 공격의 타격 한 번에 적용할 보정. Player가 타격을 판정하기 직전에 만들어 구독자(패시브 룬 등)에게 돌린다. (Player.AttackHitPreparing)
// 구독자는 이번 타격에만 적용할 보정을 더한다. 스탯에 거는 보정(PlayerStats)과 달리 그 타격이 끝나면 사라진다.
// 타격마다 만들어지므로 GC 할당이 없도록 struct로 정의하고 ref로 넘긴다.
public struct PlayerAttackHitContext
{
    // 이 타격이 속한 공격 단계
    public readonly PlayerAttackStep Step;
    // 이번 타격의 피해에 더할 보정의 합. (단위: %) 여러 구독자의 값을 더한 뒤 한 번에 곱한다. (피해 × (1 + 합 / 100))
    public float DamagePercentBonus;
    // 이번 타격의 치명타 확률에 더할 값. (단위: %p, 치명타확률 스탯에 그대로 더한다)
    public float CritChanceBonus;

    public PlayerAttackHitContext(PlayerAttackStep step)
    {
        Step = step;
        DamagePercentBonus = 0f;
        CritChanceBonus = 0f;
    }
}

// 타격 직전 알림의 구독자. context에 이번 타격의 보정을 더한다.
public delegate void PlayerAttackHitHandler(ref PlayerAttackHitContext context);

// 지상 콤보 시작 알림의 구독자. startComboIndex(0이 1타)를 바꾸면 그 단계부터 콤보를 시작한다.
public delegate void PlayerComboStartHandler(ref int startComboIndex);
