// 리워드 결석을 주워 동작을 얻었을 때 EventBus로 발행하는 이벤트. BattleResultManager가 동작을 해금한 뒤에 발행한다.
// 구독자: RewardAcquiredWindow(획득 창을 연다)
// 발행마다 생성되므로 GC 할당이 없도록 struct로 정의한다.
public struct AbilityRewardAcquiredEvent
{
    // 얻은 동작 보상. (해금된 동작, 획득 창의 아이콘·설명) 보스 데이터에 비어 있었다면 null이다.
    public AbilityRewardDataSO Reward;
    // 그 동작이 쓰는 기력. 주운 플레이어의 실제 값이다. (Player.GetAbilityStaminaCost)
    public float StaminaCost;
    // 기력을 한 번에 쓰지 않고 1초에 걸쳐 쓰는 동작이면 true다. (벽타기) 이때 StaminaCost는 1초에 쓰는 양이다.
    public bool IsStaminaCostPerSecond;

    public AbilityRewardAcquiredEvent(AbilityRewardDataSO reward, float staminaCost, bool isStaminaCostPerSecond)
    {
        Reward = reward;
        StaminaCost = staminaCost;
        IsStaminaCostPerSecond = isStaminaCostPerSecond;
    }
}
