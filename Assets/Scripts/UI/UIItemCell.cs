using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 물건 하나를 담는 네모 칸. (룬 창의 장착 칸·소지 칸) 고르고 누르는 부분은 부모 UISelectableCell이 맡는다.
// 물건은 IItemInfo로 받으므로 룬이든 다른 물건이든 같은 칸에 담을 수 있다. 빈 칸으로 둘 수도 있다.
//  - 아이콘이 있으면 아이콘을, 없으면(그레이박스) 회색 사각형 위에 이름 글자를 보여 준다.
public class UIItemCell : UISelectableCell
{
    [Header("참조")]
    [Tooltip("물건 아이콘 이미지입니다. 빈 칸이면 숨깁니다. 물건에 아이콘이 없으면 이 이미지의 색(회색)으로만 보입니다.")]
    [SerializeField] private Image _iconImage;
    [Tooltip("물건 이름 글자입니다. 아이콘이 없는 물건을 구분할 수 있게 이름을 표시합니다. 아이콘이 있거나 빈 칸이면 비웁니다. 비워 두면 표시하지 않습니다.")]
    [SerializeField] private TMP_Text _nameText;

    // 이 칸에 담긴 물건. 빈 칸이면 null이다.
    public IItemInfo Item { get; private set; }
    public bool IsEmpty => Item == null;

    // 칸에 물건을 담는다. null을 넘기면 빈 칸이 된다.
    public void SetItem(IItemInfo item)
    {
        Item = item;

        if (_iconImage != null)
        {
            _iconImage.enabled = item != null;
            _iconImage.sprite = item != null ? item.Icon : null;
        }

        if (_nameText != null)
        {
            _nameText.text = item != null && item.Icon == null ? item.DisplayName : string.Empty;
        }
    }

    // 빈 칸으로 만든다.
    public void Clear()
    {
        SetItem(null);
    }
}
