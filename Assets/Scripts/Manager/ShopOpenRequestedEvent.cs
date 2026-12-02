// 상점 창을 열어 달라고 EventBus로 발행하는 이벤트. 상점 NPC(ShopNpc)가 플레이어와 상호작용했을 때 발행한다.
// 구독자: ShopWindow (창을 열고 목록을 이 상점의 물건으로 채운다)
// 발행마다 생성되므로 GC 할당이 없도록 struct로 정의한다.
public struct ShopOpenRequestedEvent
{
    // 열 상점의 판매 목록
    public ShopCatalogSO Catalog;

    public ShopOpenRequestedEvent(ShopCatalogSO catalog)
    {
        Catalog = catalog;
    }
}
