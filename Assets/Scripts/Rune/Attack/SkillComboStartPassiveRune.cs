using UnityEngine;

// 스킬 후 콤보 시작 패시브 룬. 스킬을 시전하면 장전되고, 그 뒤 처음 시작하는 지상 콤보를 정한 단계부터 시작하게 한 뒤 풀린다.
// 시간 제한은 없다. 장전된 채로 스킬을 다시 써도 한 번만 적용된다. 공중 공격으로는 풀리지 않는다.
// 쓰는 룬: 마검(스킬 사용 후 다음 기본 공격을 2타부터 시작)
public class SkillComboStartPassiveRune : PassiveRune
{
    private readonly SkillComboStartPassiveRuneSO _data;
    // 스킬을 쓴 뒤 아직 지상 콤보를 시작하지 않았는지 여부
    private bool _isArmed;

    public SkillComboStartPassiveRune(SkillComboStartPassiveRuneSO data)
        : base(data)
    {
        _data = data;
    }

    protected override void OnActivated()
    {
        _isArmed = false;
        Owner.SkillCast += OnSkillCast;
        Owner.GroundComboStarting += OnGroundComboStarting;
    }

    protected override void OnDeactivated()
    {
        Owner.SkillCast -= OnSkillCast;
        Owner.GroundComboStarting -= OnGroundComboStarting;
        _isArmed = false;
    }

    private void OnSkillCast()
    {
        _isArmed = true;
    }

    private void OnGroundComboStarting(ref int startComboIndex)
    {
        if (!_isArmed)
        {
            return;
        }

        _isArmed = false;
        // 다른 효과가 이미 더 뒤 단계로 정해 두었다면 그대로 둔다.
        startComboIndex = Mathf.Max(startComboIndex, _data.StartComboNumber - 1);
    }
}
