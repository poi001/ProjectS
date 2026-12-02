using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 선택형 창(UISelectionWindow) 안에서 고를 수 있는 칸 하나의 공통 부모. (물건 칸 UIItemCell, 상점 줄 ShopItemRow)
//  - 칸 전체가 버튼이다. 누르면(마우스 클릭, 또는 창이 보내는 확정 입력) Clicked를 알린다. 무엇을 할지는 창이 정한다.
//  - 마우스를 올리면 그 칸을 선택 상태로 바꿔, 키보드 선택과 마우스 강조가 한 칸에만 보이게 한다.
//  - 선택되어 있는 동안 선택 테두리(Selected Frame)를 켠다. 방향키로 옮길 때 지금 어느 칸인지 알 수 있게 한다.
//  - PlayPunch로 칸을 한 번 튕길 수 있다. (장착·구매가 됐다는 확인 연출, DOTween, 일시정지 중에도 재생되도록 실제 시간)
// 버튼은 이 컴포넌트와 같은 오브젝트에 둔다. (선택 알림 OnSelect / OnDeselect는 선택된 오브젝트에만 온다)
// 자식 클래스는 OnEnable / OnDisable을 오버라이드할 때 base를 호출한다.
public abstract class UISelectableCell : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IDeselectHandler
{
    [Header("칸")]
    [Tooltip("칸 전체를 덮는 버튼입니다. 이 컴포넌트와 같은 오브젝트에 둡니다. 강조 색은 이 버튼의 Color Tint로 정합니다.")]
    [SerializeField] private Button _button;
    [Tooltip("이 칸이 선택되어 있는 동안에만 켜 두는 테두리 오브젝트입니다. 비워 두면 버튼의 색 변화로만 표시합니다.")]
    [SerializeField] private GameObject _selectedFrame;

    [Header("확인 연출")]
    [Tooltip("PlayPunch로 튕길 때 커지는 정도입니다. 원래 크기(1)에 더해지는 배율입니다. (0이면 튕기지 않음)")]
    [SerializeField, Min(0f)] private float _punchScale = 0.12f;
    [Tooltip("튕김이 끝나 원래 크기로 돌아올 때까지 걸리는 시간입니다. (단위: 초, 실제 시간)")]
    [SerializeField, Min(0f)] private float _punchDuration = 0.2f;

    private Tween _punchTween;

    // 이 칸을 눌렀을 때 알린다. 인자는 이 칸이다.
    public event Action<UISelectableCell> Clicked;

    public Button Button => _button;

    protected virtual void OnEnable()
    {
        if (_button != null)
        {
            _button.onClick.AddListener(OnButtonClicked);
        }

        EventSystem eventSystem = EventSystem.current;
        SetSelectedFrameVisible(eventSystem != null && eventSystem.currentSelectedGameObject == gameObject);
    }

    protected virtual void OnDisable()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }

        // 창이 닫혀 칸이 꺼질 때 트윈이 남지 않게 하고, 다음에 열릴 때 커진 채로 나오지 않게 한다.
        KillPunchTween();
        SetSelectedFrameVisible(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_button != null && _button.interactable && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(gameObject);
        }
    }

    public void OnSelect(BaseEventData eventData)
    {
        SetSelectedFrameVisible(true);
    }

    public void OnDeselect(BaseEventData eventData)
    {
        SetSelectedFrameVisible(false);
    }

    // 칸을 한 번 튕긴다. 이미 튕기는 중이면 처음부터 다시 튕긴다.
    public void PlayPunch()
    {
        KillPunchTween();

        if (_punchScale <= 0f || _punchDuration <= 0f || !isActiveAndEnabled)
        {
            return;
        }

        _punchTween = transform.DOPunchScale(Vector3.one * _punchScale, _punchDuration, 6).SetUpdate(true).SetLink(gameObject);
    }

    private void OnButtonClicked()
    {
        Clicked?.Invoke(this);
    }

    private void KillPunchTween()
    {
        if (_punchTween != null)
        {
            _punchTween.Kill();
            _punchTween = null;
        }

        transform.localScale = Vector3.one;
    }

    private void SetSelectedFrameVisible(bool isVisible)
    {
        if (_selectedFrame != null && _selectedFrame.activeSelf != isVisible)
        {
            _selectedFrame.SetActive(isVisible);
        }
    }
}
