using System.Collections.Generic;
using UnityEngine;

// 상점 하나가 파는 물건 목록. (GDD 11.4) 상점 NPC(ShopNpc)에 연결하면 그 NPC와 상호작용할 때 상점 창이 이 목록으로 열린다.
// 물건은 종류를 가리지 않고 섞어 넣을 수 있다. (룬, 물약 등 ShopItemSO를 상속한 모든 물건)
// NPC와 판매 목록은 늘어나거나 바뀔 수 있으므로 코드에 고정하지 않고 이 에셋으로 둔다. (GDD 7장)
[CreateAssetMenu(fileName = "Shop_", menuName = "SO/Shop/Catalog")]
public class ShopCatalogSO : ScriptableObject
{
    [Tooltip("상점 창 위쪽에 표시하는 상점 이름입니다.")]
    [SerializeField] private string _shopName;

    [Tooltip("이 상점이 파는 물건입니다. 넣은 순서대로 위에서부터 나옵니다. 비어 있는 칸은 건너뜁니다.")]
    [SerializeField] private ShopItemSO[] _items = new ShopItemSO[0];

    public string ShopName => _shopName;
    public IReadOnlyList<ShopItemSO> Items => _items;
}
