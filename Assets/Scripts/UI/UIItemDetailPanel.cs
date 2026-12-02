using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 고른 물건의 상세 정보를 보여 주는 패널. 룬 창과 상점 창이 함께 쓴다. (UIItemDetailPanel.prefab)
// 위에서부터 아이콘, 이름, 태그(갈래·종류), 추가 정보(재사용 대기시간·가격 등), 설명, 조작 안내(공격키로 무엇을 하는지)다.
// 물건은 IItemInfo로 받으므로 종류를 가리지 않는다. 태그·추가 정보·조작 안내의 문구는 창이 정해서 넘긴다.
public class UIItemDetailPanel : MonoBehaviour
{
    [Header("참조")]
    [Tooltip("물건이 있을 때만 켜 두는 내용 묶음입니다. 고른 칸이 비어 있으면 끕니다.")]
    [SerializeField] private GameObject _contentRoot;
    [Tooltip("물건 아이콘 이미지입니다. 물건에 아이콘이 없으면 이 이미지의 색(회색)으로만 보입니다.")]
    [SerializeField] private Image _iconImage;
    [Tooltip("물건 이름 글자입니다.")]
    [SerializeField] private TMP_Text _nameText;
    [Tooltip("태그의 배경 이미지입니다. 태그 문구가 비어 있으면 숨깁니다. 색은 창이 넘긴 색으로 바뀝니다.")]
    [SerializeField] private Image _tagBackground;
    [Tooltip("태그의 글자입니다. (룬의 갈래, 상점 물건의 종류 등)")]
    [SerializeField] private TMP_Text _tagText;
    [Tooltip("추가 정보 글자입니다. (룬의 종류와 재사용 대기시간·소모 기력, 상점 물건의 가격 등)")]
    [SerializeField] private TMP_Text _infoText;
    [Tooltip("물건 설명 글자입니다.")]
    [SerializeField] private TMP_Text _descriptionText;
    [Tooltip("조작 안내 글자입니다. (공격키로 장착 / 해제 / 구매 등)")]
    [SerializeField] private TMP_Text _actionText;

    // 물건의 상세 정보를 보여 준다. item이 null이면 Clear와 같다.
    // tagLabel이 비어 있으면 태그를 숨긴다. info와 action은 비어 있어도 된다.
    public void Show(IItemInfo item, string tagLabel, Color tagColor, string info, string action)
    {
        if (item == null)
        {
            Clear();
            return;
        }

        SetContentVisible(true);

        if (_iconImage != null)
        {
            _iconImage.sprite = item.Icon;
        }

        SetText(_nameText, item.DisplayName);
        SetText(_descriptionText, item.Description);
        SetText(_infoText, info);
        SetText(_actionText, action);
        SetText(_tagText, tagLabel);

        if (_tagBackground != null)
        {
            _tagBackground.gameObject.SetActive(!string.IsNullOrEmpty(tagLabel));
            _tagBackground.color = tagColor;
        }
    }

    // 조작 안내 글자만 바꾼다. (구매 직후처럼 물건은 그대로이고 할 수 있는 일만 바뀔 때)
    public void SetAction(string action)
    {
        SetText(_actionText, action);
    }

    // 아무것도 고르지 않은 상태(빈 칸)로 만든다.
    public void Clear()
    {
        SetContentVisible(false);
    }

    private void SetContentVisible(bool isVisible)
    {
        if (_contentRoot != null && _contentRoot.activeSelf != isVisible)
        {
            _contentRoot.SetActive(isVisible);
        }
    }

    private static void SetText(TMP_Text text, string value)
    {
        if (text != null)
        {
            text.text = value ?? string.Empty;
        }
    }
}
