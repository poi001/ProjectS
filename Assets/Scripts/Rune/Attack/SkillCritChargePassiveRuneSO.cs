using UnityEngine;

// 스킬 후 치명타 패시브 룬의 정의 데이터. 스킬을 쓴 뒤 처음 하는 기본 공격 한 타의 치명타 확률을 올린다.
// 전투 중 동작은 SkillCritChargePassiveRune이 맡는다. (쓰는 룬: 일격 장전)
[CreateAssetMenu(fileName = "Rune_SkillCritCharge", menuName = "SO/Rune/Passive/Attack/Skill Crit Charge")]
public class SkillCritChargePassiveRuneSO : PassiveRuneDataSO
{
    [Header("스킬 후 치명타")]
    [Tooltip("스킬을 쓴 뒤 처음 하는 기본 공격 한 타(콤보 한 단계, 지상·공중)의 치명타 확률에 더하는 값입니다. 그 타가 여러 번 때리면 모든 타격에 적용합니다.\n(단위: %p, 치명타확률 스탯에 그대로 더함. 50이면 기본 5%일 때 55%)")]
    [SerializeField] private float _critChanceBonus = 50f;

    public float CritChanceBonus => _critChanceBonus;

    public override PassiveRune CreateRune()
    {
        return new SkillCritChargePassiveRune(this);
    }
}
