using UnityEngine;

// 기력 누적 버프 패시브 룬. 기력을 소모하면 소모량을 누적하고, 누적량에 비례한 % 보정을 스탯에 건다. (최댓값까지)
// 기력을 소모할 때마다 유지 시간이 처음부터 다시 시작되고, 시간이 끝나면 누적과 보정이 모두 사라진다.
// 벽에 매달려 있는 동안처럼 프레임마다 조금씩 소모하는 경우에도 스탯을 매번 다시 계산하지 않도록 보정은 1% 단위로 내려서 건다.
// 쓰는 룬: 기력 가속(기력 소모 시 4초 동안 누적 소모량만큼 공격속도 증가, 최대 50%)
public class StaminaMomentumPassiveRune : PassiveRune
{
    // 보정을 1% 단위로 내릴 때 float 오차를 흡수하는 값
    private const float FloorEpsilon = 0.001f;

    private readonly StaminaMomentumPassiveRuneSO _data;
    // 보정을 건 스탯. 걷을 때는 걸었던 그 스탯에서 걷는다.
    private PlayerStats _stats;
    // 버프가 유지되는 동안 누적된 기력 소모량
    private float _accumulatedStamina;
    // 지금 스탯에 걸어 둔 보정 (단위: %)
    private float _appliedPercent;
    // 버프가 끝나는 시각 (Time.time)
    private float _expireTime;

    public StaminaMomentumPassiveRune(StaminaMomentumPassiveRuneSO data)
        : base(data)
    {
        _data = data;
    }

    protected override void OnActivated()
    {
        _stats = Owner.Stats;
        _accumulatedStamina = 0f;
        _appliedPercent = 0f;

        if (_stats == null)
        {
            Debug.LogWarning("[StaminaMomentumPassiveRune] 플레이어의 스탯이 아직 없어 룬을 발동하지 못했습니다. 룬은 플레이어의 Init이 끝난 뒤에 Init해야 합니다.", Owner);
            return;
        }

        Owner.StaminaConsumed += OnStaminaConsumed;
    }

    protected override void OnTick(float deltaTime)
    {
        if (_accumulatedStamina > 0f && Time.time >= _expireTime)
        {
            _accumulatedStamina = 0f;
            ApplyPercent(0f);
        }
    }

    protected override void OnDeactivated()
    {
        Owner.StaminaConsumed -= OnStaminaConsumed;

        if (_stats == null)
        {
            return;
        }

        _stats.RemoveModifiers(this);
        _stats = null;
        _accumulatedStamina = 0f;
        _appliedPercent = 0f;
    }

    private void OnStaminaConsumed(float amount)
    {
        // 유지 시간이 이미 끝났는데 이번 프레임의 OnTick보다 소모가 먼저 온 경우, 끝난 누적 위에 더하지 않는다.
        if (Time.time >= _expireTime)
        {
            _accumulatedStamina = 0f;
        }

        _accumulatedStamina += amount;
        _expireTime = Time.time + _data.Duration;

        float percent = Mathf.Min(_data.MaxPercent, _accumulatedStamina * _data.PercentPerStamina);
        // 최댓값에 닿았으면 그 값 그대로, 아니면 1% 단위로 내린다.
        // 프레임마다 조금씩 더한 합이 float 오차로 정수에 살짝 못 미치는 경우(29.99999)를 위해 아주 작은 값을 더한 뒤 내린다.
        ApplyPercent(percent >= _data.MaxPercent ? _data.MaxPercent : Mathf.Floor(percent + FloorEpsilon));
    }

    // 걸어 둔 보정과 값이 다를 때만 다시 건다.
    private void ApplyPercent(float percent)
    {
        if (Mathf.Approximately(percent, _appliedPercent))
        {
            return;
        }

        _appliedPercent = percent;
        _stats.SetModifier(_data.StatType, percent, this);
    }
}
