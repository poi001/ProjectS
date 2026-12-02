using UnityEngine;

// 상점에서 파는 룬. (GDD 11.4) 이름·아이콘·설명은 룬 데이터의 것을 그대로 보여 준다.
// 사면 플레이어 정보의 소지 룬에 들어간다. 장착은 룬 창에서 따로 한다. 이미 가진 룬은 다시 살 수 없다. (같은 룬은 하나만 소지)
[CreateAssetMenu(fileName = "ShopItem_Rune", menuName = "SO/Shop/Rune Item")]
public class RuneShopItemSO : ShopItemSO
{
    [Header("룬")]
    [Tooltip("파는 룬입니다. 액티브 룬과 패시브 룬 모두 넣을 수 있습니다.")]
    [SerializeField] private RuneDataSO _rune;

    public RuneDataSO Rune => _rune;
    public override string DisplayName => _rune != null ? _rune.DisplayName : string.Empty;
    public override Sprite Icon => _rune != null ? _rune.Icon : null;
    public override string Description => _rune != null ? _rune.Description : string.Empty;

    // 룬이 비어 있는 물건은 팔 것이 없으므로 가진 것으로 쳐서 사지 못하게 한다.
    public override bool IsOwned(PlayerProfile profile)
    {
        return _rune == null || profile.HasRune(_rune);
    }

    public override void Grant(PlayerProfile profile)
    {
        profile.AddRune(_rune);
    }
}
