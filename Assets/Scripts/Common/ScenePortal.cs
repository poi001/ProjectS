using UnityEngine;
using UnityEngine.SceneManagement;

// 다른 씬으로 넘어가는 포탈. 플레이어가 포탈에 겹쳐 있는 동안 상호작용 키(위 방향키)를 누르면 Target Scene Name의 씬을 연다. (GDD 11.1)
//  - 겹침 감지, 키 입력, 안내 표시(Prompt)는 부모 PlayerInteractable이 맡는다. (Interactable 레이어의 트리거 콜라이더, 입력이 잠긴 동안에는 넘어가지 않음)
//  - 넘어갈 씬은 Build Settings에 등록되어 있어야 한다. 넘어간 뒤 플레이어가 서는 자리는 그 씬의 스폰 포인트가 정한다.
//  - 화면 전환 연출은 아직 없다. (기획 미정, GDD 9장)
public class ScenePortal : PlayerInteractable
{
    [Header("이동")]
    [Tooltip("이 포탈을 타면 열리는 씬의 이름입니다. (예: CrossroadsScene) Build Settings에 등록된 씬이어야 합니다.")]
    [SerializeField] private string _targetSceneName;

    // 씬을 여는 중인지 여부. 한 번 넘어가기 시작하면 다시 받지 않는다.
    private bool _isLoading;

    protected override bool CanInteract => !_isLoading;

    protected override void Awake()
    {
        base.Awake();

        if (string.IsNullOrEmpty(_targetSceneName))
        {
            Debug.LogWarning($"{name}: 포탈이 넘어갈 씬(Target Scene Name)이 지정되지 않았습니다.", this);
        }
    }

    // 포탈을 탄다. 넘어갈 씬을 열 수 없으면 에러를 남기고 그대로 있는다.
    protected override void Interact(Player player)
    {
        if (string.IsNullOrEmpty(_targetSceneName))
        {
            Debug.LogError($"{name}: 포탈이 넘어갈 씬(Target Scene Name)이 지정되지 않아 이동할 수 없습니다.", this);
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(_targetSceneName))
        {
            Debug.LogError($"{name}: '{_targetSceneName}' 씬을 열 수 없습니다. 씬 이름이 맞는지, Build Settings에 등록되어 있는지 확인해야 합니다.", this);
            return;
        }

        _isLoading = true;
        SetPromptVisible(false);
        SceneManager.LoadScene(_targetSceneName);
    }
}
