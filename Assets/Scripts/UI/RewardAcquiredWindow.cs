using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 리워드 결석을 주워 동작을 얻었을 때 뜨는 획득 창 (임시 그레이박스, GDD 6.6). BattleUI 프리팹에 중첩해 둔다.
//  - AbilityRewardAcquiredEvent를 받으면 패널을 채우고 연다. 패널은 위에서부터 아이콘 → 기력 소모량 태그 → 설명창이다.
//  - 아이콘과 설명은 얻은 동작 보상(AbilityRewardDataSO)에서, 기력 소모량은 이벤트에 담겨 온 플레이어의 실제 값에서 가져온다.
//  - 태그의 상자 색은 기력 게이지 색과 같게 프리팹(StaminaTag의 Image)에 넣어 둔다. 기력 게이지 색을 바꾸면 이쪽도 함께 바꾼다.
//  - 액티브 룬 결석은 창 없이 바로 얻고 패시브 룬 결석은 룬 선택 창을 열므로, 이 창을 여는 것은 리워드 결석뿐이다.
//  - 닫기는 Content 아래의 UIClosePrompt가 맡는다. (Z키 또는 화면 클릭, 깜빡이는 안내 글)
//  - 열린 동안 게임을 일시정지한다. (UIWindow의 Pauses Game)
// 동작 해금은 BattleResultManager가 이 창을 열기 전에 끝낸다. 이 창은 얻은 것을 보여 주기만 한다.
public class RewardAcquiredWindow : UIWindow
{
    // 태그 문구에서 소모량이 들어갈 자리
    private const string StaminaCostPlaceholder = "{0}";

    [Header("참조")]
    [Tooltip("보상 아이콘 이미지입니다. 동작 보상에 아이콘이 없으면 이 이미지의 색(회색)으로만 보입니다.")]
    [SerializeField] private Image _iconImage;
    [Tooltip("기력 소모량 태그의 글자입니다. 아래 문구에 실제 소모량을 넣어 표시합니다.")]
    [SerializeField] private TMP_Text _staminaCostText;
    [Tooltip("보상 설명 글자입니다.")]
    [SerializeField] private TMP_Text _descriptionText;

    [Header("기력 소모량 태그")]
    [Tooltip("기력을 한 번에 쓰는 동작(대시, 공중 점프, 블로킹)의 태그 문구입니다. {0} 자리에 소모량이 들어갑니다.")]
    [SerializeField] private string _staminaCostFormat = "기력 소모량: {0}";
    [Tooltip("기력을 1초에 걸쳐 쓰는 동작(벽타기)의 태그 문구입니다. {0} 자리에 1초에 쓰는 양이 들어갑니다.")]
    [SerializeField] private string _staminaCostPerSecondFormat = "기력 소모량: 초당 {0}";

    private void OnEnable()
    {
        EventBus<AbilityRewardAcquiredEvent>.Subscribe(OnAbilityRewardAcquired);
    }

    protected override void OnDisable()
    {
        EventBus<AbilityRewardAcquiredEvent>.Unsubscribe(OnAbilityRewardAcquired);
        base.OnDisable();
    }

    // 얻은 동작 보상으로 패널을 채우고 창을 연다. 이미 열려 있으면 무시한다.
    // reward가 null이면(보스 데이터에 동작 보상이 비어 있던 경우) 아이콘과 설명이 빈 채로 열린다.
    public void Show(AbilityRewardDataSO reward, float staminaCost, bool isStaminaCostPerSecond)
    {
        if (IsOpen)
        {
            return;
        }

        if (_iconImage != null)
        {
            _iconImage.sprite = reward != null ? reward.Icon : null;
        }

        if (_staminaCostText != null)
        {
            string format = isStaminaCostPerSecond ? _staminaCostPerSecondFormat : _staminaCostFormat;
            // 인스펙터에서 문구를 잘못 적어도(자리 표시가 없거나 중괄호가 어긋나도) 예외 없이 창이 열리도록 치환으로 넣는다.
            _staminaCostText.text = format.Replace(StaminaCostPlaceholder, staminaCost.ToString("0.##"));
        }

        if (_descriptionText != null)
        {
            _descriptionText.text = reward != null ? reward.Description : string.Empty;
        }

        Open();
    }

    private void OnAbilityRewardAcquired(AbilityRewardAcquiredEvent acquiredEvent)
    {
        Show(acquiredEvent.Reward, acquiredEvent.StaminaCost, acquiredEvent.IsStaminaCostPerSecond);
    }
}
