using System.Collections.Generic;
using UnityEngine;

// 스탯 전환 패시브 룬. 원천 스탯이 보정으로 늘어난 %(스탯마다 늘어난 만큼만, 줄었으면 0)를 더하고 비율을 곱해 대상 스탯에 보정으로 건다.
// 다른 룬·장비가 원천 스탯의 보정을 언제 바꿀지 알 수 없으므로 프레임마다 다시 계산하고, 값이 달라졌을 때만 보정을 다시 건다.
// 원천 스탯의 증가를 막는 설정이면 발동해 있는 동안 그 스탯이 보정으로 늘지 않는다. (PlayerStats.AddIncreaseBlock)
// 쓰는 룬: 맥동(최대기력·초당기력회복력 → 공격속도), 광전사(최대체력 → 공격속도, 최대체력 증가 막음)
public class StatConversionPassiveRune : PassiveRune
{
    private readonly StatConversionPassiveRuneSO _data;
    // 보정을 건 스탯. 걷을 때는 걸었던 그 스탯에서 걷는다.
    private PlayerStats _stats;
    // 지금 대상 스탯에 걸어 둔 보정 (단위: %)
    private float _appliedPercent;

    public StatConversionPassiveRune(StatConversionPassiveRuneSO data)
        : base(data)
    {
        _data = data;
    }

    protected override void OnActivated()
    {
        _stats = Owner.Stats;
        _appliedPercent = 0f;

        if (_stats == null)
        {
            Debug.LogWarning("[StatConversionPassiveRune] 플레이어의 스탯이 아직 없어 룬을 발동하지 못했습니다. 룬은 플레이어의 Init이 끝난 뒤에 Init해야 합니다.", Owner);
            return;
        }

        if (_data.BlocksSourceIncrease)
        {
            IReadOnlyList<PlayerStatType> sourceStats = _data.SourceStats;

            for (int i = 0; i < sourceStats.Count; i++)
            {
                if (sourceStats[i] != _data.TargetStat)
                {
                    _stats.AddIncreaseBlock(sourceStats[i], this);
                }
            }
        }

        Refresh();
    }

    protected override void OnTick(float deltaTime)
    {
        Refresh();
    }

    protected override void OnDeactivated()
    {
        if (_stats == null)
        {
            return;
        }

        _stats.RemoveModifiers(this);
        _stats.RemoveIncreaseBlocks(this);
        _stats = null;
        _appliedPercent = 0f;
    }

    private void Refresh()
    {
        if (_stats == null)
        {
            return;
        }

        IReadOnlyList<PlayerStatType> sourceStats = _data.SourceStats;
        float sourcePercent = 0f;

        for (int i = 0; i < sourceStats.Count; i++)
        {
            // 대상 스탯을 원천으로 쓰면 자기가 건 보정이 다시 원천에 더해져 끝없이 커지므로 뺀다.
            if (sourceStats[i] != _data.TargetStat)
            {
                sourcePercent += Mathf.Max(0f, _stats.GetModifierPercent(sourceStats[i]));
            }
        }

        float percent = sourcePercent * _data.Ratio;

        if (Mathf.Approximately(percent, _appliedPercent))
        {
            return;
        }

        _appliedPercent = percent;
        _stats.SetModifier(_data.TargetStat, percent, this);
    }
}
