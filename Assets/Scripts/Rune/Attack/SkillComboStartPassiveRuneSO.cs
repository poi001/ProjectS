using UnityEngine;

// 스킬 후 콤보 시작 패시브 룬의 정의 데이터. 스킬을 쓴 뒤 처음 시작하는 지상 콤보를 정한 단계부터 시작한다.
// 전투 중 동작은 SkillComboStartPassiveRune이 맡는다. (쓰는 룬: 마검)
[CreateAssetMenu(fileName = "Rune_SkillComboStart", menuName = "SO/Rune/Passive/Attack/Skill Combo Start")]
public class SkillComboStartPassiveRuneSO : PassiveRuneDataSO
{
    [Header("스킬 후 콤보 시작")]
    [Tooltip("스킬을 쓴 뒤 처음 시작하는 지상 콤보가 시작하는 단계입니다. (2면 2타부터 시작) 플레이어의 콤보 수보다 크면 마지막 타부터 시작합니다.\n한 번 적용되면 다음 스킬을 쓸 때까지 다시 적용되지 않습니다. 공중 공격에는 적용되지 않고 소모되지도 않습니다.")]
    [SerializeField, Min(1)] private int _startComboNumber = 2;

    public int StartComboNumber => _startComboNumber;

    public override PassiveRune CreateRune()
    {
        return new SkillComboStartPassiveRune(this);
    }
}
