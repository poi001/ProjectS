// 스킬 후 치명타 패시브 룬. 스킬을 시전하면 장전되고, 그 뒤 처음 시작하는 기본 공격 한 타(콤보 한 단계)의 모든 타격에 치명타 확률을 더한다.
// 그 타가 끝나고 다음 타를 시작하면 효과가 끝난다. 시간 제한은 없고, 장전된 채로 스킬을 다시 써도 한 타에만 적용된다.
// 스탯에 거는 보정이 아니라 타격 직전 알림(Player.AttackHitPreparing)에서 그 타격에만 더한다.
// 쓰는 룬: 일격 장전(스킬 사용 후 다음 기본 공격의 치명타확률 50% 증가)
public class SkillCritChargePassiveRune : PassiveRune
{
    private readonly SkillCritChargePassiveRuneSO _data;
    // 스킬을 쓴 뒤 아직 기본 공격을 시작하지 않았는지 여부
    private bool _isArmed;
    // 지금 하고 있는 타가 효과를 받는 타인지 여부
    private bool _isActive;

    public SkillCritChargePassiveRune(SkillCritChargePassiveRuneSO data)
        : base(data)
    {
        _data = data;
    }

    protected override void OnActivated()
    {
        _isArmed = false;
        _isActive = false;
        Owner.SkillCast += OnSkillCast;
        Owner.AttackStepStarted += OnAttackStepStarted;
        Owner.AttackHitPreparing += OnAttackHitPreparing;
    }

    protected override void OnDeactivated()
    {
        Owner.SkillCast -= OnSkillCast;
        Owner.AttackStepStarted -= OnAttackStepStarted;
        Owner.AttackHitPreparing -= OnAttackHitPreparing;
        _isArmed = false;
        _isActive = false;
    }

    private void OnSkillCast()
    {
        _isArmed = true;
    }

    // 새 타를 시작하면 앞 타에 주던 효과는 끝나고, 장전되어 있었다면 이 타가 효과를 받는다.
    private void OnAttackStepStarted(PlayerAttackStep step)
    {
        _isActive = _isArmed;
        _isArmed = false;
    }

    private void OnAttackHitPreparing(ref PlayerAttackHitContext context)
    {
        if (_isActive)
        {
            context.CritChanceBonus += _data.CritChanceBonus;
        }
    }
}
