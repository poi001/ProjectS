// 기본 공격의 한 단계. 콤보 한 타의 동작 하나를 가리킨다. (지상 1·2·3타, 공중 1·2타)
// Player가 공격 알림(AttackStepStarted, AttackHitPreparing)에 실어 보낸다. 알림마다 만들어지므로 GC 할당이 없도록 struct로 정의한다.
public readonly struct PlayerAttackStep
{
    // 콤보 단계. 0이 1타다.
    public readonly int ComboIndex;
    // 공중 공격이면 true, 지상 공격이면 false
    public readonly bool IsAir;

    public PlayerAttackStep(int comboIndex, bool isAir)
    {
        ComboIndex = comboIndex;
        IsAir = isAir;
    }
}
