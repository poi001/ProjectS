using System.Collections.Generic;
using UnityEngine;

// 발동형 스탯 버프(TriggeredStatBuffPassiveRuneSO)가 발동하는 계기.
public enum RuneBuffTrigger
{
    // 기력을 소모했을 때 (벽에 매달려 있는 동안에는 계속 소모하므로 계속 발동한다)
    StaminaConsumed,
    // 기본 공격의 한 타를 시작했을 때 (지상·공중, 맞혔는지와 관계없이 휘두를 때마다)
    BasicAttack
}

// 발동형 스탯 버프 패시브 룬의 정의 데이터. 정한 계기가 일어나면 일정 시간 동안 스탯에 % 보정을 건다. 중첩할 수 있다.
// 전투 중 동작은 TriggeredStatBuffPassiveRune이 맡는다. (쓰는 룬: 연소, 광란)
[CreateAssetMenu(fileName = "Rune_TriggeredStatBuff", menuName = "SO/Rune/Passive/Triggered Stat Buff")]
public class TriggeredStatBuffPassiveRuneSO : PassiveRuneDataSO
{
    [Header("발동형 스탯 버프")]
    [Tooltip("버프가 발동하는 계기입니다.\nStamina Consumed: 기력을 소모했을 때\nBasic Attack: 기본 공격의 한 타를 시작했을 때 (지상·공중, 맞혔는지와 관계없음)")]
    [SerializeField] private RuneBuffTrigger _trigger;

    [Tooltip("버프가 유지되는 시간입니다. 유지되는 동안 다시 발동하면 이 시간이 처음부터 다시 시작됩니다. 시간이 끝나면 쌓인 중첩이 모두 사라집니다. (단위: 초, 게임 시간)")]
    [SerializeField, Min(0f)] private float _duration = 3f;

    [Tooltip("쌓을 수 있는 최대 중첩 수입니다. 발동할 때마다 1씩 쌓입니다. 1이면 중첩하지 않고 유지 시간만 다시 시작됩니다.")]
    [SerializeField, Min(1)] private int _maxStacks = 1;

    [Tooltip("중첩 1개마다 스탯에 거는 보정입니다. 중첩이 쌓이면 그만큼 곱해집니다. (4%에 3중첩이면 12%)\n여러 스탯을 함께 넣을 수 있습니다. 비워 두면 아무 효과가 없습니다.")]
    [SerializeField] private PlayerStatModifier[] _modifiers = new PlayerStatModifier[0];

    public RuneBuffTrigger Trigger => _trigger;
    public float Duration => _duration;
    public int MaxStacks => _maxStacks;
    public IReadOnlyList<PlayerStatModifier> Modifiers => _modifiers;

    public override PassiveRune CreateRune()
    {
        return new TriggeredStatBuffPassiveRune(this);
    }
}
