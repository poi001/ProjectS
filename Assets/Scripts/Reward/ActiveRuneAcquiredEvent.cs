// 액티브 룬 결석을 주워 액티브 룬을 얻었을 때 EventBus로 발행하는 이벤트. BattleResultManager가 발행한다. (창은 뜨지 않는다, GDD 6.6)
// 발행하기 전에 BattleResultManager가 룬을 플레이어 정보의 소지 룬에 넣어 둔다. 구독자: 아직 없음. (얻었다는 알림 표시 등을 만들 때 받는다)
// 발행마다 생성되므로 GC 할당이 없도록 struct로 정의한다.
public struct ActiveRuneAcquiredEvent
{
    // 얻은 액티브 룬. 보스 데이터에 룬이 비어 있었다면 null이다.
    public ActiveRuneDataSO Rune;

    public ActiveRuneAcquiredEvent(ActiveRuneDataSO rune)
    {
        Rune = rune;
    }
}
