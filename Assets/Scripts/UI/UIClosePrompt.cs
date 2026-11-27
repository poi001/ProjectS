using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

// "키를 누르거나 화면을 클릭하면 창이 닫힌다"는 안내 글과, 그 입력으로 창을 닫는 기능을 묶은 공용 컴포넌트.
// 닫는 방법이 "아무 데나 누르기"뿐인 창(획득 창 등)의 Content 아래에 UIClosePrompt 프리팹을 넣고 Window에 그 창을 연결해 쓴다.
//  - 안내 글: 켜져 있는 동안 CanvasGroup의 투명도를 오르내려 깜빡인다. 문구는 이 오브젝트의 글자(TextMeshPro)에서 바꾼다.
//  - 닫기: 정해 둔 입력(기본은 플레이어의 공격 입력 Player/Attack)을 누르거나 화면 아무 곳이나 왼쪽 클릭하면 CloseRequested를 알리고 연결한 창을 닫는다.
//    입력은 키가 아니라 Input Action으로 받으므로 공격 키의 바인딩을 바꾸면 닫는 키도 함께 바뀐다. (안내 글의 문구도 "공격키"로 적어 둔다)
//    창이 게임을 멈춘 동안 플레이어는 입력이 잠겨 있으므로(Player.RefreshInputLock) 창을 닫으려고 누른 공격 입력으로 공격이 나가지 않는다.
// 창의 Content가 켜질 때 함께 켜지고 꺼질 때 함께 꺼지므로, 창이 열려 있는 동안에만 입력을 받는다.
// 창이 게임을 일시정지해도 동작하도록 깜빡임과 입력 대기는 실제 시간으로 센다.
public class UIClosePrompt : MonoBehaviour
{
    [Header("닫을 창")]
    [Tooltip("입력을 받으면 닫을 창입니다. 비워 두면 닫지 않고 CloseRequested 이벤트만 알립니다.")]
    [SerializeField] private UIWindow _window;

    [Header("입력")]
    [Tooltip("누르면 창을 닫는 입력입니다. 기본은 플레이어의 공격 입력(PlayerInputActions의 Player/Attack)이며, 안내 글의 문구와 맞춥니다.\n비워 두면 키로는 닫지 않습니다.")]
    [SerializeField] private InputActionReference _closeAction;
    [Tooltip("켜면 화면 아무 곳이나 마우스 왼쪽 버튼으로 눌러도 창을 닫습니다.")]
    [SerializeField] private bool _closesOnClick = true;
    [Tooltip("창이 열린 뒤 이 시간 동안은 닫는 입력을 받지 않습니다. 창이 뜨기 직전에 누르고 있던 입력으로 바로 닫히는 것을 막습니다. 실제 시간 기준입니다. (단위: 초)")]
    [SerializeField, Min(0f)] private float _inputDelay = 0.3f;

    [Header("안내 글 깜빡임")]
    [Tooltip("안내 글의 투명도를 바꿀 CanvasGroup입니다. 이 오브젝트의 CanvasGroup을 연결합니다.")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [Tooltip("안내 글이 다 보이는 상태에서 가장 흐린 상태까지(또는 그 반대로) 한 번 바뀌는 데 걸리는 시간입니다. 실제 시간 기준입니다. (단위: 초)")]
    [SerializeField, Min(0.05f)] private float _blinkDuration = 0.8f;
    [Tooltip("깜빡일 때 가장 흐려졌을 때의 투명도입니다. 0이면 완전히 사라졌다가 나타납니다. (0~1)")]
    [SerializeField, Range(0f, 1f)] private float _minAlpha;

    private Tween _blinkTween;
    // 켜진 시각 (실제 시간). 입력 대기 시간을 세는 기준이다.
    private float _enabledTime;

    // 닫는 입력을 받았을 때 알린다. 연결한 창을 닫기 직전에 호출된다.
    public event Action CloseRequested;

    private void OnEnable()
    {
        _enabledTime = Time.unscaledTime;

        // 프로젝트의 입력 에셋에 있는 액션은 기본으로 꺼져 있으므로 창이 열려 있는 동안만 켠다.
        // (플레이어는 같은 에셋을 복사한 자기 인스턴스를 쓰므로 여기서 켜고 꺼도 플레이어 입력에는 영향이 없다)
        if (_closeAction != null && _closeAction.action != null)
        {
            _closeAction.action.Enable();
        }

        if (_canvasGroup == null)
        {
            return;
        }

        // 다 보이는 상태에서 시작해 흐려졌다 돌아오기를 반복한다.
        _canvasGroup.alpha = 1f;
        _blinkTween = _canvasGroup.DOFade(_minAlpha, _blinkDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    private void OnDisable()
    {
        if (_closeAction != null && _closeAction.action != null)
        {
            _closeAction.action.Disable();
        }

        if (_blinkTween != null)
        {
            _blinkTween.Kill();
            _blinkTween = null;
        }
    }

    private void Update()
    {
        if (Time.unscaledTime - _enabledTime < _inputDelay || !WasClosePressed())
        {
            return;
        }

        CloseRequested?.Invoke();

        if (_window != null)
        {
            _window.Close();
        }
    }

    private bool WasClosePressed()
    {
        if (_closeAction != null && _closeAction.action != null && _closeAction.action.WasPressedThisFrame())
        {
            return true;
        }

        Mouse mouse = Mouse.current;
        return _closesOnClick && mouse != null && mouse.leftButton.wasPressedThisFrame;
    }
}
