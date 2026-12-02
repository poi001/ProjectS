using UnityEngine;

// 기력 누적 버프 패시브 룬의 정의 데이터. 기력을 소모하면 일정 시간 동안, 그동안 누적된 기력 소모량에 비례해 스탯을 올린다.
// 전투 중 동작은 StaminaMomentumPassiveRune이 맡는다. (쓰는 룬: 기력 가속)
[CreateAssetMenu(fileName = "Rune_StaminaMomentum", menuName = "SO/Rune/Passive/Attack/Stamina Momentum")]
public class StaminaMomentumPassiveRuneSO : PassiveRuneDataSO
{
    [Header("기력 누적 버프")]
    [Tooltip("보정을 받는 스탯입니다.")]
    [SerializeField] private PlayerStatType _statType = PlayerStatType.AttackSpeed;

    [Tooltip("버프가 유지되는 시간입니다. 유지되는 동안 기력을 또 소모하면 소모량이 누적되고 이 시간이 처음부터 다시 시작됩니다. 시간이 끝나면 누적이 모두 사라집니다. (단위: 초, 게임 시간)")]
    [SerializeField, Min(0f)] private float _duration = 4f;

    [Tooltip("누적된 기력 소모량 1마다 스탯에 거는 보정입니다. (단위: %, 1이면 기력 30을 썼을 때 +30%) 보정은 1% 단위로 내려서 적용합니다.")]
    [SerializeField, Min(0f)] private float _percentPerStamina = 1f;

    [Tooltip("보정의 최댓값입니다. 누적이 더 쌓여도 이 값을 넘지 않습니다. (단위: %)")]
    [SerializeField, Min(0f)] private float _maxPercent = 50f;

    public PlayerStatType StatType => _statType;
    public float Duration => _duration;
    public float PercentPerStamina => _percentPerStamina;
    public float MaxPercent => _maxPercent;

    public override PassiveRune CreateRune()
    {
        return new StaminaMomentumPassiveRune(this);
    }
}
