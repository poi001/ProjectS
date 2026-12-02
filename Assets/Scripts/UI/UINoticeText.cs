using DG.Tweening;
using TMPro;
using UnityEngine;

// 창 안에서 짧은 알림 글을 보여 주는 부품. (골드가 부족합니다, 칸이 가득 찼습니다 등) 룬 창과 상점 창이 함께 쓴다.
// 안 되는 일을 알릴 때는 글자를 좌우로 짧게 흔들 수 있다. (DOTween, 창이 게임을 멈춘 동안에도 재생되도록 실제 시간)
public class UINoticeText : MonoBehaviour
{
    [Header("참조")]
    [Tooltip("알림 글자입니다.")]
    [SerializeField] private TMP_Text _text;

    [Header("흔들림")]
    [Tooltip("흔들 때 좌우로 움직이는 최대 거리입니다. (단위: 캔버스 기준 픽셀)")]
    [SerializeField, Min(0f)] private float _shakeStrength = 10f;
    [Tooltip("흔들림이 이어지는 시간입니다. (단위: 초, 실제 시간)")]
    [SerializeField, Min(0f)] private float _shakeDuration = 0.25f;

    private RectTransform _rectTransform;
    private Vector2 _basePosition;
    private Tween _shakeTween;

    private void Awake()
    {
        _rectTransform = (RectTransform)transform;
        _basePosition = _rectTransform.anchoredPosition;
    }

    private void OnDisable()
    {
        KillShake();
    }

    // 알림 글을 보여 준다. shakes가 true면 글자를 한 번 흔든다.
    public void Show(string message, bool shakes)
    {
        if (_text != null)
        {
            _text.text = message ?? string.Empty;
        }

        KillShake();

        if (shakes && _shakeStrength > 0f && _shakeDuration > 0f && isActiveAndEnabled)
        {
            _shakeTween = _rectTransform.DOShakeAnchorPos(_shakeDuration, new Vector2(_shakeStrength, 0f), 20, 0f).SetUpdate(true).SetLink(gameObject);
        }
    }

    // 알림 글을 지운다.
    public void Clear()
    {
        Show(string.Empty, false);
    }

    // 흔들림을 멈추고 원래 자리로 되돌린다. Awake 전에 불려도 안전하다.
    private void KillShake()
    {
        if (_shakeTween != null)
        {
            _shakeTween.Kill();
            _shakeTween = null;
        }

        if (_rectTransform != null)
        {
            _rectTransform.anchoredPosition = _basePosition;
        }
    }
}
