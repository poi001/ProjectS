using UnityEngine;
using UnityEngine.UI;

// UI Image의 스프라이트를 일정 간격으로 넘겨 반복 재생한다. (선택된 칸의 움직이는 꺾쇠 커서 등)
// 월드의 스프라이트 FX용 Flipbook과 달리 Image에 쓰고, 창이 게임을 멈춘 동안에도(timeScale 0) 보이도록 실제 시간으로 재생한다.
// 켜질 때마다 첫 프레임부터 다시 재생한다. 프레임은 시트에서 자른 스프라이트를 재생 순서대로 넣는다.
[RequireComponent(typeof(Image))]
public class UISpriteAnimation : MonoBehaviour
{
    [Tooltip("재생할 스프라이트입니다. 재생 순서대로 넣습니다.")]
    [SerializeField] private Sprite[] _frames = new Sprite[0];
    [Tooltip("1초에 넘기는 프레임 수입니다. 실제 시간 기준이라 일시정지 중에도 재생됩니다.")]
    [SerializeField, Min(0.1f)] private float _framesPerSecond = 8f;

    private Image _image;
    private float _elapsedTime;
    private int _currentFrame = -1;

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    private void OnEnable()
    {
        _elapsedTime = 0f;
        _currentFrame = -1;
        ApplyFrame(0);
    }

    private void Update()
    {
        if (_frames.Length <= 1)
        {
            return;
        }

        _elapsedTime += Time.unscaledDeltaTime;
        ApplyFrame((int)(_elapsedTime * _framesPerSecond) % _frames.Length);
    }

    // 프레임이 바뀔 때만 스프라이트를 넣는다. (같은 프레임이면 Image를 다시 그리게 하지 않는다)
    private void ApplyFrame(int frame)
    {
        if (frame == _currentFrame || frame >= _frames.Length)
        {
            return;
        }

        _currentFrame = frame;
        _image.sprite = _frames[frame];
    }
}
