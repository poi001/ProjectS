using UnityEngine;

// 콤보 피해 패시브 룬의 정의 데이터. 지상 콤보의 정한 단계가 주는 피해를 % 만큼 올린다.
// 전투 중 동작은 ComboDamagePassiveRune이 맡는다. (쓰는 룬: 마무리)
[CreateAssetMenu(fileName = "Rune_ComboDamage", menuName = "SO/Rune/Passive/Attack/Combo Damage")]
public class ComboDamagePassiveRuneSO : PassiveRuneDataSO
{
    [Header("콤보 피해")]
    [Tooltip("피해가 오르는 지상 콤보의 단계입니다. (1이 1타, 3이 3타) 공중 콤보에는 적용하지 않습니다.")]
    [SerializeField, Min(1)] private int _comboNumber = 3;

    [Tooltip("그 단계의 타격마다 피해에 더하는 보정입니다. 한 동작에서 여러 번 때리면 타격마다 적용합니다. (단위: %, 50이면 피해 1.5배)")]
    [SerializeField] private float _damagePercent = 50f;

    public int ComboNumber => _comboNumber;
    public float DamagePercent => _damagePercent;

    public override PassiveRune CreateRune()
    {
        return new ComboDamagePassiveRune(this);
    }
}
