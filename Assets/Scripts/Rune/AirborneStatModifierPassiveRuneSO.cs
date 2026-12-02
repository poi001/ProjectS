using System.Collections.Generic;
using UnityEngine;

// 공중 스탯 보정 패시브 룬의 정의 데이터. 플레이어가 공중에 있는 동안에만 스탯에 % 보정을 건다.
// 전투 중 동작은 AirborneStatModifierPassiveRune이 맡는다. (쓰는 룬: 비상)
[CreateAssetMenu(fileName = "Rune_AirborneStatModifier", menuName = "SO/Rune/Passive/Airborne Stat Modifier")]
public class AirborneStatModifierPassiveRuneSO : PassiveRuneDataSO
{
    [Header("공중 스탯 보정")]
    [Tooltip("플레이어가 공중에 있는 동안(땅에 닿아 있지 않은 동안: 점프, 낙하, 벽타기 포함) 스탯에 거는 보정입니다. 땅에 닿으면 바로 걷힙니다.\n여러 스탯을 함께 넣을 수 있습니다. 비워 두면 아무 효과가 없습니다.")]
    [SerializeField] private PlayerStatModifier[] _modifiers = new PlayerStatModifier[0];

    public IReadOnlyList<PlayerStatModifier> Modifiers => _modifiers;

    public override PassiveRune CreateRune()
    {
        return new AirborneStatModifierPassiveRune(this);
    }
}
