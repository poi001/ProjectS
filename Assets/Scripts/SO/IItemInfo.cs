using UnityEngine;

// 화면에 보여 줄 수 있는 물건(룬, 상점 물건 등)이 공통으로 내주는 정보. 이름·아이콘·설명만 약속한다.
// 물건을 보여 주기만 하는 UI(칸 UIItemCell, 상세 정보 UIItemDetailPanel, 상점 줄 ShopItemRow)는 이 타입으로 받아 물건의 종류를 가리지 않는다.
// 부모 클래스가 아니라 인터페이스인 이유: 룬 데이터(RuneDataSO)와 상점 물건(ShopItemSO)은 서로 다른 계층이고, 같은 표시 정보만 약속하면 되기 때문이다.
public interface IItemInfo
{
    // 화면에 표시하는 이름
    string DisplayName { get; }
    // 아이콘. 없으면 null이며 UI가 회색 사각형으로 표시한다.
    Sprite Icon { get; }
    // 설명창에 표시하는 설명
    string Description { get; }
}
