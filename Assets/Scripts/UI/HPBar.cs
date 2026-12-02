using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// 체력바 UI. 연결된 캐릭터(CharacterVital)의 HealthChanged·ShieldChanged를 구독해 자동으로 갱신한다.
// 대상은 인스펙터에서 지정하거나, 실행 중 Bind로 바꾼다. (보스가 런타임에 생성되는 경우 등)
// 대상 없이 SetHealth / SetHealthImmediate를 직접 호출해 써도 된다.
// 채움 바는 즉시 바뀌고, 지연 바는 잠시 기다렸다가 천천히 따라 줄어들어 방금 받은 피해량을 보여 준다.
// 실드 칸은 채움 바 끝에 이어서 실드 양만큼 그린다. (즉시 바뀌며 지연 연출은 없다, GDD 6.7)
// 체력 + 실드가 최대 체력을 넘으면 바 전체를 (체력 + 실드) 기준으로 줄여 그려, 실드 칸이 바 밖으로 나가지 않게 한다.
// 채움 비율을 Image에 넣는 방식은 UIFill을 따른다. (스프라이트가 없어도 동작한다)
public class HPBar : MonoBehaviour
{
    [Header("대상")]
    [Tooltip("체력을 표시할 캐릭터의 CharacterVital입니다. 비워 두면 자동 갱신하지 않으며, 실행 중에는 Bind로 바꿀 수 있습니다.")]
    [SerializeField] private CharacterVital _target;

    [Header("참조")]
    [Tooltip("현재 체력 비율만큼 즉시 채워지는 바 이미지입니다.")]
    [SerializeField] private Image _fillImage;

    [Tooltip("피해를 받으면 잠시 뒤 천천히 줄어드는 지연(잔상) 바 이미지입니다. 채움 바보다 뒤(위쪽 형제)에 둡니다.")]
    [SerializeField] private Image _delayImage;

    [Tooltip("실드 양을 채움 바 끝에 이어서 보여 주는 칸 이미지입니다. 채움 바보다 앞(아래쪽 형제)에 두고, Image Type은 Simple로 둡니다. (RectTransform의 가로 앵커로 위치와 길이를 정합니다)\n비워 두면 실드를 표시하지 않습니다.")]
    [SerializeField] private Image _shieldImage;

    [Header("지연 바 연출")]
    [Tooltip("피해를 받은 뒤 지연 바가 줄어들기 시작할 때까지 기다리는 시간입니다. 기다리는 중에 또 맞으면 처음부터 다시 기다립니다. (단위: 초)")]
    [SerializeField, Min(0f)] private float _drainDelay = 0.4f;

    [Tooltip("지연 바가 현재 체력 위치까지 줄어드는 데 걸리는 시간입니다. (단위: 초)")]
    [SerializeField, Min(0f)] private float _drainDuration = 0.5f;

    [Tooltip("지연 바가 줄어들 때 사용하는 보간 곡선입니다.")]
    [SerializeField] private Ease _drainEase = Ease.OutQuad;

    // 지연 바는 비율이 아니라 체력 값으로 들고 있다. 실드가 생기거나 사라져 바 전체가 나타내는 양(_barScale)만 바뀔 때
    // 비율로 들고 있으면 체력이 그대로인데도 줄어든 것처럼 보이기 때문이다.
    private float _currentHealth = 1f;
    private float _delayHealth = 1f;
    private float _barScale = 1f;
    private float _fillRatio = 1f;
    private Tween _drainTween;

    public float FillRatio => _fillRatio;

    private void Awake()
    {
        ApplyRatio(_fillImage, _fillRatio);
        ApplyDelay();
        ApplyShieldRatio(_fillRatio, 0f);
    }

    private void OnEnable()
    {
        SubscribeTarget();
    }

    private void OnDisable()
    {
        UnsubscribeTarget();

        // 비활성화 중에는 연출을 이어가지 않고 지연 바를 현재 체력에 맞춘다.
        _drainTween?.Kill();
        SetDelayHealth(_currentHealth);
    }

    // 표시할 캐릭터를 바꾼다. 바꾸는 즉시 연출 없이 새 대상의 체력으로 맞춘다. null이면 연결만 끊는다.
    public void Bind(CharacterVital target)
    {
        if (_target == target)
        {
            return;
        }

        if (isActiveAndEnabled)
        {
            UnsubscribeTarget();
        }

        _target = target;

        if (isActiveAndEnabled)
        {
            SubscribeTarget();
        }
    }

    // 체력과 실드를 갱신한다. 체력이 줄어들면 지연 바 연출을 재생하고, 늘어나면 두 바를 바로 맞춘다. 실드 칸은 바로 맞춘다.
    // 체력은 그대로이고 실드만 바뀌었다면 지연 바 연출을 새로 시작하지 않는다. (진행 중이던 연출은 이어 간다)
    public void SetHealth(float currentHealth, float maxHealth, float shield = 0f)
    {
        bool isDropping = currentHealth < _currentHealth;
        bool isRising = currentHealth > _currentHealth;
        ApplyBar(currentHealth, maxHealth, shield);

        // 체력이 오를 때는 줄어들던 지연 바도 바로 맞춘다. (페이즈 전환 충전처럼 매 프레임 오를 때 트윈을 다시 만들지 않는다)
        if (isRising || _delayHealth <= currentHealth || !isActiveAndEnabled)
        {
            _drainTween?.Kill();
            SetDelayHealth(currentHealth);
            return;
        }

        if (!isDropping)
        {
            // 실드만 바뀌어 바의 기준이 달라졌다. 지연 바를 새 기준으로 다시 그리기만 한다.
            ApplyDelay();
            return;
        }

        _drainTween?.Kill();
        _drainTween = DOTween.To(GetDelayHealth, SetDelayHealth, currentHealth, _drainDuration)
            .SetDelay(_drainDelay)
            .SetEase(_drainEase)
            .SetLink(gameObject);
    }

    // 연출 없이 두 바를 즉시 맞춘다. (전투 시작 시 초기화 등)
    public void SetHealthImmediate(float currentHealth, float maxHealth, float shield = 0f)
    {
        _drainTween?.Kill();
        ApplyBar(currentHealth, maxHealth, shield);
        SetDelayHealth(currentHealth);
    }

    // 채움 바와 실드 칸을 그린다. 지연 바는 그리지 않는다.
    private void ApplyBar(float currentHealth, float maxHealth, float shield)
    {
        _currentHealth = currentHealth;
        _barScale = GetBarScale(currentHealth, maxHealth, shield);
        _fillRatio = CalculateRatio(currentHealth, _barScale);
        ApplyRatio(_fillImage, _fillRatio);
        ApplyShieldRatio(_fillRatio, CalculateRatio(shield, _barScale));
    }

    // 구독과 동시에 현재 체력으로 맞춘다. 대상이 아직 초기화 전이면(최대 체력 0) 빈 바로 두었다가, 초기화 시 HealthChanged로 채워진다.
    private void SubscribeTarget()
    {
        if (_target == null)
        {
            return;
        }

        _target.HealthChanged += OnTargetHealthChanged;
        _target.ShieldChanged += OnTargetHealthChanged;
        SetHealthImmediate(_target.CurrentHealth, _target.MaxHealth, _target.Shield);
    }

    private void UnsubscribeTarget()
    {
        if (_target == null)
        {
            return;
        }

        _target.HealthChanged -= OnTargetHealthChanged;
        _target.ShieldChanged -= OnTargetHealthChanged;
    }

    private void OnTargetHealthChanged()
    {
        SetHealth(_target.CurrentHealth, _target.MaxHealth, _target.Shield);
    }

    // 바 전체 길이가 나타내는 양. 보통은 최대 체력이고, 체력 + 실드가 최대 체력을 넘으면 그 합이다.
    private static float GetBarScale(float currentHealth, float maxHealth, float shield)
    {
        return Mathf.Max(maxHealth, currentHealth + Mathf.Max(0f, shield));
    }

    private static float CalculateRatio(float value, float scale)
    {
        if (scale <= 0f)
        {
            return 0f;
        }

        return Mathf.Clamp01(value / scale);
    }

    // 실드 칸을 채움 바 끝(startRatio)부터 shieldRatio만큼 그린다. 실드가 없으면 숨긴다.
    private void ApplyShieldRatio(float startRatio, float shieldRatio)
    {
        if (_shieldImage == null)
        {
            return;
        }

        bool hasShield = shieldRatio > 0f;

        if (_shieldImage.enabled != hasShield)
        {
            _shieldImage.enabled = hasShield;
        }

        if (!hasShield)
        {
            return;
        }

        RectTransform rectTransform = _shieldImage.rectTransform;
        Vector2 anchorMin = rectTransform.anchorMin;
        Vector2 anchorMax = rectTransform.anchorMax;
        anchorMin.x = startRatio;
        anchorMax.x = Mathf.Min(1f, startRatio + shieldRatio);
        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;
    }

    private float GetDelayHealth()
    {
        return _delayHealth;
    }

    private void SetDelayHealth(float health)
    {
        _delayHealth = health;
        ApplyDelay();
    }

    private void ApplyDelay()
    {
        ApplyRatio(_delayImage, CalculateRatio(_delayHealth, _barScale));
    }

    private static void ApplyRatio(Image image, float ratio)
    {
        UIFill.SetHorizontal(image, ratio);
    }
}
