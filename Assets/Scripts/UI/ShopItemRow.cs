using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 상점 창 목록의 줄 하나. 왼쪽부터 아이콘, 이름, 종류, 가격을 보여 준다. 고르고 누르는 부분은 부모 UISelectableCell이 맡는다.
// 상점 창(ShopWindow)이 Setup으로 물건을 채우고 Clicked를 받아 구매를 처리한다. 이 줄은 표시만 한다.
// 이미 가진 물건은 흐리게 하고 가격 자리에 "구매함" 문구를 보여 준다.
public class ShopItemRow : UISelectableCell
{
    [Header("참조")]
    [Tooltip("물건 아이콘 이미지입니다. 물건에 아이콘이 없으면 이 이미지의 색(회색)으로만 보입니다.")]
    [SerializeField] private Image _iconImage;
    [Tooltip("물건 이름 글자입니다.")]
    [SerializeField] private TMP_Text _nameText;
    [Tooltip("물건 종류 글자입니다. (룬, 물약 등 ShopItemSO의 Type Label)")]
    [SerializeField] private TMP_Text _typeText;
    [Tooltip("가격 글자입니다. 이미 가진 물건이면 아래 문구로 바뀝니다.")]
    [SerializeField] private TMP_Text _priceText;
    [Tooltip("이미 가진 물건을 흐리게 할 때 투명도를 바꿀 CanvasGroup입니다. 줄의 내용을 담은 오브젝트에 둡니다. 비워 두면 흐리게 하지 않습니다.")]
    [SerializeField] private CanvasGroup _contentGroup;

    [Header("구매한 물건")]
    [Tooltip("이미 가진 물건의 가격 자리에 표시할 문구입니다.")]
    [SerializeField] private string _ownedText = "구매함";
    [Tooltip("이미 가진 물건의 투명도입니다. (0 = 보이지 않음, 1 = 그대로)")]
    [SerializeField, Range(0f, 1f)] private float _ownedAlpha = 0.45f;

    // 이 줄에 채운 물건
    public ShopItemSO Item { get; private set; }

    // 물건 정보로 줄을 채운다. isOwned: 플레이어가 이미 가지고 있어 더 살 수 없는지 여부
    public void Setup(ShopItemSO item, bool isOwned)
    {
        Item = item;

        if (_iconImage != null)
        {
            _iconImage.sprite = item.Icon;
        }

        if (_nameText != null)
        {
            _nameText.text = item.DisplayName;
        }

        if (_typeText != null)
        {
            _typeText.text = item.TypeLabel;
        }

        SetOwned(isOwned);
    }

    // 가진 물건인지에 맞춰 가격 글자와 흐림을 바꾼다. (구매 직후 다시 부른다)
    public void SetOwned(bool isOwned)
    {
        if (_priceText != null && Item != null)
        {
            _priceText.text = isOwned ? _ownedText : Item.Price.ToString();
        }

        if (_contentGroup != null)
        {
            _contentGroup.alpha = isOwned ? _ownedAlpha : 1f;
        }
    }
}
