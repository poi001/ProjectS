using System;
using UnityEngine;

// 룬의 갈래(공격·방어·보조)를 화면에 표시할 때 쓰는 글자와 색 묶음. 룬 선택 패널(RuneChoicePanel)과 룬 창(RuneInventoryWindow)이 함께 쓴다.
// 인스펙터에 한 묶음으로 노출해, 갈래 표시가 필요한 UI마다 같은 필드와 switch문을 다시 적지 않게 한다.
[Serializable]
public class RuneCategoryStyle
{
    [Tooltip("공격 룬의 갈래 문구입니다.")]
    [SerializeField] private string _attackLabel = "ATTACK";
    [Tooltip("공격 룬의 갈래 표시 색입니다. (빨강 계열)")]
    [SerializeField] private Color _attackColor = new Color(0.75f, 0.2f, 0.2f, 1f);
    [Tooltip("방어 룬의 갈래 문구입니다.")]
    [SerializeField] private string _defenseLabel = "DEFENSE";
    [Tooltip("방어 룬의 갈래 표시 색입니다. (파랑 계열)")]
    [SerializeField] private Color _defenseColor = new Color(0.2f, 0.4f, 0.8f, 1f);
    [Tooltip("보조 룬의 갈래 문구입니다.")]
    [SerializeField] private string _supportLabel = "SUPPORT";
    [Tooltip("보조 룬의 갈래 표시 색입니다. (초록 계열)")]
    [SerializeField] private Color _supportColor = new Color(0.2f, 0.6f, 0.3f, 1f);

    public string GetLabel(RuneCategory category)
    {
        switch (category)
        {
            case RuneCategory.Defense:
                return _defenseLabel;
            case RuneCategory.Support:
                return _supportLabel;
            default:
                return _attackLabel;
        }
    }

    public Color GetColor(RuneCategory category)
    {
        switch (category)
        {
            case RuneCategory.Defense:
                return _defenseColor;
            case RuneCategory.Support:
                return _supportColor;
            default:
                return _attackColor;
        }
    }
}
