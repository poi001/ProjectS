using UnityEngine;

// 상점 NPC. 플레이어가 겹쳐 있는 동안 상호작용 키(위 방향키)를 누르면 연결한 상점(ShopCatalogSO)으로 상점 창을 연다. (GDD 11.4)
//  - 겹침 감지, 키 입력, 안내 표시(Prompt)는 부모 PlayerInteractable이 맡는다. (Interactable 레이어의 트리거 콜라이더)
//  - 창을 직접 알지 않고 ShopOpenRequestedEvent를 발행한다. 씬의 상점 창(ShopWindow)이 받아 연다.
//  - 무엇을 파는지는 코드에 고정하지 않고 상점 에셋(ShopCatalogSO)에 둔다. NPC마다 다른 에셋을 연결한다.
// 상점 창이 열려 있는 동안에는 게임이 일시정지되어 플레이어 입력이 잠기므로 다시 눌리지 않는다.
public class ShopNpc : PlayerInteractable
{
    [Header("상점")]
    [Tooltip("이 NPC가 여는 상점의 판매 목록입니다. 비워 두면 상호작용해도 아무 일도 없습니다.")]
    [SerializeField] private ShopCatalogSO _catalog;

    protected override void Awake()
    {
        base.Awake();

        if (_catalog == null)
        {
            Debug.LogWarning($"{name}: 상점 NPC에 판매 목록(Catalog)이 연결되지 않았습니다.", this);
        }
    }

    protected override void Interact(Player player)
    {
        if (_catalog != null)
        {
            EventBus<ShopOpenRequestedEvent>.Publish(new ShopOpenRequestedEvent(_catalog));
        }
    }
}
