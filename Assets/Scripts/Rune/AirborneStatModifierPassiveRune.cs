using UnityEngine;

// 공중 스탯 보정 패시브 룬. 플레이어가 공중에 있는 동안에만 정의 데이터(AirborneStatModifierPassiveRuneSO)의 % 보정을 건다.
// 공중 여부는 프레임마다 확인하고(땅에 닿아 있지 않으면 공중), 바뀐 순간에만 보정을 걸거나 걷는다.
// 쓰는 룬: 비상(공격력·공격속도·치명타확률)
public class AirborneStatModifierPassiveRune : PassiveRune
{
    private readonly AirborneStatModifierPassiveRuneSO _data;
    // 보정을 건 스탯. 걷을 때는 걸었던 그 스탯에서 걷는다.
    private PlayerStats _stats;
    // 지금 보정이 걸려 있는지 여부
    private bool _isApplied;

    public AirborneStatModifierPassiveRune(AirborneStatModifierPassiveRuneSO data)
        : base(data)
    {
        _data = data;
    }

    protected override void OnActivated()
    {
        _stats = Owner.Stats;
        _isApplied = false;

        if (_stats == null)
        {
            Debug.LogWarning("[AirborneStatModifierPassiveRune] 플레이어의 스탯이 아직 없어 룬을 발동하지 못했습니다. 룬은 플레이어의 Init이 끝난 뒤에 Init해야 합니다.", Owner);
            return;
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
        _stats = null;
        _isApplied = false;
    }

    private void Refresh()
    {
        if (_stats == null)
        {
            return;
        }

        bool isAirborne = !Owner.Movement.IsGrounded;

        if (isAirborne == _isApplied)
        {
            return;
        }

        _isApplied = isAirborne;

        if (isAirborne)
        {
            _stats.AddModifiers(_data.Modifiers, 1f, this);
        }
        else
        {
            _stats.RemoveModifiers(this);
        }
    }
}
