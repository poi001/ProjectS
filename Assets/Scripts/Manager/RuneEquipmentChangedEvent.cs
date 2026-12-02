// 플레이어 정보(PlayerProfile)의 룬 장착이 바뀌었을 때 EventBus로 발행하는 이벤트. 룬 창(RuneInventoryWindow)이 닫히면서, 열려 있는 동안 장착을 바꿨다면 한 번 발행한다.
// 구독자: Player (바뀐 장착 정보로 룬을 다시 만들어 바로 적용한다)
// 바뀐 내용은 PlayerProfile.Current에서 읽는다. 발행마다 생성되므로 GC 할당이 없도록 struct로 정의한다.
public struct RuneEquipmentChangedEvent
{
}
