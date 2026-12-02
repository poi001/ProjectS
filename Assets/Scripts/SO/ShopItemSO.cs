using UnityEngine;

// 상점에서 파는 물건 하나의 정의 데이터의 부모. (GDD 11.4) 가격과 종류 글자를 가지고, 무엇을 주는지는 자식 클래스가 정한다.
// 상점 창(ShopWindow)은 이 타입만 알기 때문에, 새 종류의 물건(장비, 펫 등)을 팔려면 이 클래스를 상속한 SO를 만들어
// IsOwned(이미 가졌는지)와 Grant(샀을 때 플레이어 정보에 넣기)만 채우면 된다. 창과 상점 목록(ShopCatalogSO)은 고치지 않는다.
// 지금 있는 종류: 룬(RuneShopItemSO), 회복 아이템(HealItemShopItemSO, 임시).
// 에셋은 런타임에 바꾸지 않는다. 무엇을 샀는지는 플레이어 정보(PlayerProfile)가 기억한다.
public abstract class ShopItemSO : ScriptableObject, IItemInfo
{
    [Header("상점")]
    [Tooltip("가격입니다. 플레이어 정보의 골드에서 이만큼 빠집니다. (단위: 골드, 임시 재화)")]
    [SerializeField, Min(0)] private int _price;

    [Tooltip("상점 목록에 표시하는 물건의 종류 글자입니다. (예: 룬, 물약)")]
    [SerializeField] private string _typeLabel;

    public int Price => _price;
    public string TypeLabel => _typeLabel;

    public abstract string DisplayName { get; }
    public abstract Sprite Icon { get; }
    public abstract string Description { get; }

    // 이미 가지고 있어 더 살 수 없는지 여부. 상점 창이 "구매함"으로 표시하고 사지 못하게 한다.
    public abstract bool IsOwned(PlayerProfile profile);

    // 산 물건을 플레이어 정보에 넣는다. 값을 치른 뒤에 상점 창이 부른다.
    public abstract void Grant(PlayerProfile profile);
}
