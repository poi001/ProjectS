using UnityEngine;

// 보스를 처치해 얻는 동작(GDD 3.6) 하나의 정의 데이터. 리워드 결석을 주웠을 때 무엇이 해금되고 획득 창에 무엇을 보여 줄지 담는다.
// 동작마다 에셋을 하나씩 만들어(Assets/Data/Reward) 보스 데이터(EnemyStatsSO의 Reward Ability)에 연결한다. 같은 동작을 여러 보스가 줄 때는 같은 에셋을 함께 쓴다.
// 기력 소모량은 여기에 적지 않는다. 실제로 쓰는 값이 Player의 기력 항목에 있어, 획득 창이 열릴 때 그 값을 읽어 표시한다. (Player.GetAbilityStaminaCost)
// 에셋은 런타임에 바꾸지 않는다. 얻었는지 여부는 PlayerProfile이 가진다.
[CreateAssetMenu(fileName = "AbilityReward", menuName = "SO/Reward/Ability Reward")]
public class AbilityRewardDataSO : ScriptableObject
{
    [Tooltip("동작 보상을 구분하는 번호입니다. 다른 동작 보상과 겹치지 않게 정합니다. (1 벽타기, 2 공중 점프, 3 대시, 4 블로킹)\n지금은 코드에서 쓰는 곳이 없습니다.")]
    [SerializeField, Min(0)] private int _id;

    [Tooltip("동작 이름입니다. 지금은 획득 창에 표시하지 않고 에셋을 구분하는 데만 씁니다.")]
    [SerializeField] private string _abilityName;

    [Tooltip("리워드 결석을 주우면 해금되는 동작입니다. 벽타기(WallSlide)는 벽 점프를 포함합니다.\nNothing으로 두면 경고가 뜨고 해금되는 것이 없습니다.")]
    [SerializeField] private PlayerAbility _ability;

    [Tooltip("획득 창에 표시할 아이콘입니다. 비워 두면 회색 사각형으로 표시됩니다.")]
    [SerializeField] private Sprite _icon;

    [Tooltip("획득 창의 설명창에 표시할 글입니다.")]
    [SerializeField, TextArea(2, 5)] private string _description;

    public int Id => _id;
    public string AbilityName => _abilityName;
    public PlayerAbility Ability => _ability;
    public Sprite Icon => _icon;
    public string Description => _description;
}
