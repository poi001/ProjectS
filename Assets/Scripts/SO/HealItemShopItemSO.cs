using UnityEngine;

// 상점에서 파는 회복 아이템(물약). (GDD 3.4, 11.4) 임시 물건이다.
// 물약 데이터와 장착 시스템이 아직 없어, 사면 플레이어 정보의 "회복 아이템 장착"만 켠다. (체력 회복을 쓸 수 있게 된다)
// 물약 데이터(회복량, 종류)가 생기면 그 데이터를 가리키도록 바꾼다.
[CreateAssetMenu(fileName = "ShopItem_HealItem", menuName = "SO/Shop/Heal Item")]
public class HealItemShopItemSO : ShopItemSO
{
    [Header("회복 아이템")]
    [Tooltip("물건 이름입니다. 상점 목록과 상세 정보에 표시됩니다.")]
    [SerializeField] private string _itemName;

    [Tooltip("물건 아이콘입니다. 비워 두면 회색 사각형으로 표시됩니다.")]
    [SerializeField] private Sprite _icon;

    [Tooltip("상세 정보에 표시할 설명입니다.")]
    [SerializeField, TextArea(2, 5)] private string _description;

    public override string DisplayName => _itemName;
    public override Sprite Icon => _icon;
    public override string Description => _description;

    public override bool IsOwned(PlayerProfile profile)
    {
        return profile.IsHealItemEquipped;
    }

    public override void Grant(PlayerProfile profile)
    {
        profile.SetHealItemEquipped(true);
    }
}
