// 콤보 피해 패시브 룬. 지상 콤보의 정한 단계가 때릴 때마다 그 타격의 피해에 % 보정을 더한다.
// 스탯에 거는 보정이 아니라 타격 직전 알림(Player.AttackHitPreparing)에서 그 타격에만 더한다.
// 쓰는 룬: 마무리(3타 피해 50% 증가)
public class ComboDamagePassiveRune : PassiveRune
{
    private readonly ComboDamagePassiveRuneSO _data;

    public ComboDamagePassiveRune(ComboDamagePassiveRuneSO data)
        : base(data)
    {
        _data = data;
    }

    protected override void OnActivated()
    {
        Owner.AttackHitPreparing += OnAttackHitPreparing;
    }

    protected override void OnDeactivated()
    {
        Owner.AttackHitPreparing -= OnAttackHitPreparing;
    }

    private void OnAttackHitPreparing(ref PlayerAttackHitContext context)
    {
        if (!context.Step.IsAir && context.Step.ComboIndex == _data.ComboNumber - 1)
        {
            context.DamagePercentBonus += _data.DamagePercent;
        }
    }
}
