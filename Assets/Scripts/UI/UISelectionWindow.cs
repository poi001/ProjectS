using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 여러 칸(버튼) 중 하나를 골라 조작하는 창의 공통 부모. (룬 선택 창, 룬 창, 상점 창) UIWindow에 아래를 더한다.
// 마우스 없이도(방향키 + 공격키, 추후 패드) 조작할 수 있게 하는 부분을 여기에 모아 둔다.
//  - 선택 유지: 창이 열린 동안 칸 하나가 항상 선택되어 있게 한다. 마우스로 빈 곳을 눌러 선택이 풀리면 마지막 칸으로 되돌린다.
//    방향키 이동은 EventSystem의 UI 입력(Navigate)이 맡고, 선택이 바뀌면 OnSelectionChanged로 알린다.
//  - 확정: Confirm Action(기본은 플레이어의 공격 입력)을 누르면 선택된 칸의 버튼에 Submit을 보낸다. 버튼의 onClick이 불리므로 마우스 클릭과 같은 길로 처리된다.
//    Enter는 쓰지 않는다. (EventSystem의 Submit 입력을 비워 둔다)
//  - 취소: Cancel Action(기본은 플레이어의 점프 입력)이나 ESC를 누르면 OnCancelRequested가 불린다. 기본 동작은 창 닫기다.
//    닫을 수 없는 창(룬 선택 창)은 Cancel Action을 비우고 Closes On Escape를 끈다.
//  - 등장 연출: 열릴 때 Pop Root가 작게 시작해 아주 짧은 시간에 원래 크기로 커진다. (DOTween)
//    창이 게임을 멈춘 동안에도 재생되도록 실제 시간(SetUpdate(true))으로 보간한다.
// 입력은 키가 아니라 Input Action으로 받으므로 키 바인딩을 바꾸면 함께 바뀐다.
// 자식 클래스는 Update / OnOpened / OnClosed를 오버라이드할 때 base를 호출한다.
public abstract class UISelectionWindow : UIWindow
{
    [Header("확정·취소 입력")]
    [Tooltip("선택된 칸을 확정하는 입력입니다. 기본은 플레이어의 공격 입력(PlayerInputActions의 Player/Attack)입니다.\n비워 두면 키보드로는 확정할 수 없고 마우스 클릭으로만 확정합니다.")]
    [SerializeField] private InputActionReference _confirmAction;
    [Tooltip("창을 닫는(취소) 입력입니다. 기본은 플레이어의 점프 입력(PlayerInputActions의 Player/Jump)입니다.\n비워 두면 이 입력으로는 닫히지 않습니다. (고르지 않고는 닫을 수 없는 창)")]
    [SerializeField] private InputActionReference _cancelAction;
    [Tooltip("켜면 ESC 키로도 창을 닫습니다.")]
    [SerializeField] private bool _closesOnEscape;
    [Tooltip("창이 열린 뒤 이 시간 동안은 확정·취소 입력을 받지 않습니다. 키를 연달아 누르던 중에 창이 떠서 바로 확정되거나 닫히는 것을 막습니다. 마우스 클릭에는 적용하지 않습니다. 실제 시간 기준입니다. (단위: 초)")]
    [SerializeField, Min(0f)] private float _confirmInputDelay = 0.3f;

    [Header("등장 연출")]
    [Tooltip("창이 열릴 때 화면 중앙에서 작게 시작해 원래 크기로 커지는 오브젝트입니다. 창의 내용을 담은 Content/Window를 연결합니다. (어두운 배경 Dim은 넣지 않습니다) 비워 두면 연출 없이 바로 나옵니다.")]
    [SerializeField] private RectTransform _popRoot;
    [Tooltip("열리는 순간의 크기 배율입니다. (0 = 보이지 않을 만큼 작음, 1 = 원래 크기)")]
    [SerializeField, Range(0f, 1f)] private float _popStartScale = 0.05f;
    [Tooltip("원래 크기로 커지는 데 걸리는 시간입니다. 실제 시간 기준이라 일시정지 중에도 재생됩니다. (단위: 초)")]
    [SerializeField, Min(0f)] private float _popDuration = 0.15f;
    [Tooltip("커지는 속도 곡선입니다. OutBack으로 바꾸면 원래 크기를 살짝 넘었다가 돌아옵니다.")]
    [SerializeField] private Ease _popEase = Ease.OutCubic;

    // 지금 선택되어 있는 칸. 선택이 풀리면 여기로 되돌린다.
    private GameObject _selected;
    // 선택을 한 칸에 묶어 두었는지 여부. 묶은 동안에는 선택을 옮길 수 없고 확정·취소 입력도 받지 않는다. (LockSelection)
    private bool _isSelectionLocked;
    // 창이 열린 시각 (실제 시간). 입력 대기 시간을 세는 기준이다.
    private float _openedTime;

    // 지금 선택되어 있는 칸. 없으면 null이다.
    protected GameObject Selected => _selected;

    protected virtual void Update()
    {
        if (!IsOpen)
        {
            return;
        }

        EventSystem eventSystem = EventSystem.current;

        if (eventSystem == null)
        {
            return;
        }

        GameObject current = eventSystem.currentSelectedGameObject;

        if (_isSelectionLocked)
        {
            if (current != _selected && _selected != null)
            {
                eventSystem.SetSelectedGameObject(_selected);
            }

            return;
        }

        if (current != _selected)
        {
            if (IsSelectableTarget(current))
            {
                _selected = current;
                OnSelectionChanged(current);
            }
            else if (IsSelectableTarget(_selected))
            {
                eventSystem.SetSelectedGameObject(_selected);
            }
        }
        else if (_selected != null && !IsSelectableTarget(_selected))
        {
            // 선택된 칸이 꺼졌으면(칸 수가 줄어드는 등) 켜져 있는 첫 칸으로 옮겨, 꺼진 칸에 묶여 방향키와 확정이 멈추지 않게 한다.
            // 칸이 꺼졌을 때만 오는 드문 경로라 여기서 칸을 찾는다. (매 프레임 찾지 않는다)
            Selectable fallback = GetComponentInChildren<Selectable>();
            Select(fallback != null ? fallback.gameObject : null);
        }

        if (Time.unscaledTime - _openedTime < _confirmInputDelay)
        {
            return;
        }

        if (UIInputActions.WasPressedThisFrame(_confirmAction))
        {
            SubmitSelected(eventSystem);
        }
        else if (WasCancelPressed())
        {
            OnCancelRequested();
        }
    }

    // 칸을 코드로 선택한다. (창을 열 때의 첫 선택 등) 선택이 바뀌면 OnSelectionChanged가 불린다.
    protected void Select(GameObject target)
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(target);
        }

        if (_selected == target)
        {
            return;
        }

        _selected = target;
        OnSelectionChanged(target);
    }

    // 선택을 한 칸에 묶는다. 창이 닫힐 때 풀린다. (확정 연출이 끝날 때까지 다른 칸으로 옮기지 못하게 할 때 쓴다)
    protected void LockSelection(GameObject target)
    {
        _isSelectionLocked = true;

        if (target != null)
        {
            Select(target);
        }
    }

    // 선택이 바뀌었을 때 호출된다. (방향키 이동, 마우스를 올림, 코드로 선택) 상세 정보 갱신 등은 여기에 덧붙인다.
    protected virtual void OnSelectionChanged(GameObject selected)
    {
    }

    // 취소 입력을 받았을 때 호출된다. 기본 동작은 창 닫기다.
    protected virtual void OnCancelRequested()
    {
        Close();
    }

    // 선택할 수 있는 칸인지 여부. 기본은 이 창 아래에서 켜져 있는 오브젝트다.
    protected virtual bool IsSelectableTarget(GameObject target)
    {
        return target != null && target.activeInHierarchy && target.transform.IsChildOf(transform);
    }

    protected override void OnOpened()
    {
        _openedTime = Time.unscaledTime;
        // 에셋의 액션은 기본으로 꺼져 있으므로 창이 열려 있는 동안만 켠다.
        UIInputActions.Acquire(_confirmAction);
        UIInputActions.Acquire(_cancelAction);

        if (_popRoot == null)
        {
            return;
        }

        _popRoot.DOKill();
        _popRoot.localScale = Vector3.one * _popStartScale;
        _popRoot.DOScale(1f, _popDuration).SetEase(_popEase).SetUpdate(true).SetLink(gameObject);
    }

    protected override void OnClosed()
    {
        _selected = null;
        _isSelectionLocked = false;
        UIInputActions.Release(_confirmAction);
        UIInputActions.Release(_cancelAction);

        if (_popRoot != null)
        {
            _popRoot.DOKill();
            _popRoot.localScale = Vector3.one;
        }

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    private bool WasCancelPressed()
    {
        if (UIInputActions.WasPressedThisFrame(_cancelAction))
        {
            return true;
        }

        Keyboard keyboard = Keyboard.current;
        return _closesOnEscape && keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
    }

    // 선택된 칸의 버튼에 확정(Submit)을 보낸다. 버튼이 눌린 색으로 바뀌고 onClick이 불린다.
    // 확정 입력을 눌렀을 때만 호출되므로 이벤트 데이터를 그때 만든다.
    private void SubmitSelected(EventSystem eventSystem)
    {
        if (IsSelectableTarget(_selected))
        {
            ExecuteEvents.Execute(_selected, new BaseEventData(eventSystem), ExecuteEvents.submitHandler);
        }
    }
}
