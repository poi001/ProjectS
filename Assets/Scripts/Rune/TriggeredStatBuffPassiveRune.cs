using UnityEngine;

// 발동형 스탯 버프 패시브 룬. 정한 계기(기력 소모, 기본 공격)가 일어나면 일정 시간 동안 스탯에 % 보정을 건다.
// 발동할 때마다 중첩이 1씩 쌓이고(최대 중첩까지) 유지 시간이 처음부터 다시 시작된다. 시간이 끝나면 중첩이 모두 사라진다.
// 쓰는 룬: 연소(기력 소모 시 공격력), 광란(기본 공격 시 치명타확률, 최대 4중첩)
public class TriggeredStatBuffPassiveRune : PassiveRune
{
    private readonly TriggeredStatBuffPassiveRuneSO _data;
    // 보정을 건 스탯. 걷을 때는 걸었던 그 스탯에서 걷는다.
    private PlayerStats _stats;
    // 지금 쌓여 있는 중첩 수. 0이면 버프가 없다.
    private int _stacks;
    // 버프가 끝나는 시각 (Time.time)
    private float _expireTime;

    public TriggeredStatBuffPassiveRune(TriggeredStatBuffPassiveRuneSO data)
        : base(data)
    {
        _data = data;
    }

    protected override void OnActivated()
    {
        _stats = Owner.Stats;
        _stacks = 0;

        if (_stats == null)
        {
            Debug.LogWarning("[TriggeredStatBuffPassiveRune] 플레이어의 스탯이 아직 없어 룬을 발동하지 못했습니다. 룬은 플레이어의 Init이 끝난 뒤에 Init해야 합니다.", Owner);
            return;
        }

        switch (_data.Trigger)
        {
            case RuneBuffTrigger.StaminaConsumed:
                Owner.StaminaConsumed += OnStaminaConsumed;
                break;
            case RuneBuffTrigger.BasicAttack:
                Owner.AttackStepStarted += OnAttackStepStarted;
                break;
        }
    }

    protected override void OnTick(float deltaTime)
    {
        if (_stacks > 0 && Time.time >= _expireTime)
        {
            _stacks = 0;
            _stats.RemoveModifiers(this);
        }
    }

    protected override void OnDeactivated()
    {
        // 구독하지 않은 알림을 풀어도 문제가 없으므로 계기와 관계없이 모두 푼다.
        Owner.StaminaConsumed -= OnStaminaConsumed;
        Owner.AttackStepStarted -= OnAttackStepStarted;

        if (_stats == null)
        {
            return;
        }

        _stats.RemoveModifiers(this);
        _stats = null;
        _stacks = 0;
    }

    private void OnStaminaConsumed(float amount)
    {
        Trigger();
    }

    private void OnAttackStepStarted(PlayerAttackStep step)
    {
        Trigger();
    }

    // 유지 시간을 다시 시작하고, 중첩이 남아 있으면 하나 더 쌓는다. 중첩 수가 바뀔 때만 보정을 다시 건다.
    private void Trigger()
    {
        // 유지 시간이 이미 끝났는데 이번 프레임의 OnTick보다 계기가 먼저 온 경우, 끝난 중첩 위에 쌓지 않는다.
        if (_stacks > 0 && Time.time >= _expireTime)
        {
            _stacks = 0;
        }

        _expireTime = Time.time + _data.Duration;

        if (_stacks >= _data.MaxStacks)
        {
            return;
        }

        _stacks++;
        _stats.SetModifiers(_data.Modifiers, _stacks, this);
    }
}
