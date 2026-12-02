using System.Collections.Generic;
using UnityEngine;

// 스탯 전환 패시브 룬의 정의 데이터. 원천 스탯이 보정으로 늘어난 만큼(추가된 %)에 비례해 다른 스탯을 올린다.
// 전투 중 동작은 StatConversionPassiveRune이 맡는다. (쓰는 룬: 맥동, 광전사)
// 주의: 두 스탯 전환 룬이 서로의 대상 스탯을 원천으로 삼게 만들지 않는다. (A: X → Y, B: Y → X) 함께 장착하면 서로의 보정을 읽어 값이 끝없이 커진다.
[CreateAssetMenu(fileName = "Rune_StatConversion", menuName = "SO/Rune/Passive/Stat Conversion")]
public class StatConversionPassiveRuneSO : PassiveRuneDataSO
{
    [Header("스탯 전환")]
    [Tooltip("원천 스탯입니다. 이 스탯들이 보정(룬·장비 등)으로 늘어난 %를 모두 더해 계산합니다. 스탯마다 늘어난 만큼만 세고, 줄어든 스탯은 0으로 칩니다.\n(예: 최대체력 +20%, 최대기력 +10%면 30) 대상 스탯과 같은 스탯은 넣어도 무시합니다.")]
    [SerializeField] private PlayerStatType[] _sourceStats = new PlayerStatType[0];

    [Tooltip("원천 스탯이 늘어난 1%마다 대상 스탯에 거는 보정입니다. (단위: %, 0.5면 원천이 40% 늘었을 때 대상 +20%)")]
    [SerializeField, Min(0f)] private float _ratio = 0.5f;

    [Tooltip("보정을 받는 대상 스탯입니다.")]
    [SerializeField] private PlayerStatType _targetStat = PlayerStatType.AttackSpeed;

    [Tooltip("켜면 원천 스탯이 보정으로 더 이상 늘지 않습니다. 보정의 합이 양수면 기본값 그대로이고, 합이 음수면 평소처럼 줄어듭니다. 늘지 않은 만큼은 위 비율로 대상 스탯에 그대로 반영됩니다.\n끄면 원천 스탯도 평소처럼 늘어납니다.")]
    [SerializeField] private bool _blocksSourceIncrease;

    public IReadOnlyList<PlayerStatType> SourceStats => _sourceStats;
    public float Ratio => _ratio;
    public PlayerStatType TargetStat => _targetStat;
    public bool BlocksSourceIncrease => _blocksSourceIncrease;

    public override PassiveRune CreateRune()
    {
        return new StatConversionPassiveRune(this);
    }
}
