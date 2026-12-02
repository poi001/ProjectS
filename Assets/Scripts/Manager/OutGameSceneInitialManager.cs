using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 아웃게임 씬(마을, 갈림길 등 전투 씬 밖의 씬)의 시작 흐름을 담당한다. 아웃게임 씬에만 존재한다. (GDD 11장)
// 순서: 다른 매니저 준비 대기 → 플레이어 생성 → Init → 카메라가 플레이어를 따라가게 연결
// 플레이어는 전투 씬과 같은 프리팹을 같은 방식(CharacterSpawner, ICharacterLifecycle)으로 소환한다. 할 수 있는 동작도 전투와 같다.
// 얻은 동작·장착한 룬 같은 플레이어 정보(PlayerProfile)는 씬이 바뀌어도 유지되므로 여기서 따로 넘겨주지 않는다.
// 보스가 없으므로 전투 준비 신호(BattleReadyEvent)는 보내지 않는다. 준비가 끝났는지는 IsReady로 확인한다.
public class OutGameSceneInitialManager : MonoBehaviour
{
    [Header("플레이어")]
    [Tooltip("소환할 플레이어 프리팹입니다. 전투 씬과 같은 프리팹(Assets/Prefabs/Player/Player.prefab)을 연결합니다.")]
    [SerializeField] private Player _playerPrefab;

    [Tooltip("플레이어를 소환할 위치입니다. 씬에 둔 스폰 포인트 오브젝트를 연결합니다.")]
    [SerializeField] private Transform _playerSpawnPoint;

    [Header("골드 (테스트용, 임시)")]
    [Tooltip("플레이를 시작할 때 한 번만 주는 골드입니다. 골드를 얻는 방법이 생기기 전까지 상점을 시험하는 데 씁니다. 씬을 옮겨 다시 와도 더 주지 않습니다. (단위: 골드)")]
    [SerializeField, Min(0)] private int _testStartingGold;

    [Header("카메라")]
    [Tooltip("소환한 플레이어를 따라갈 카메라입니다. 비워 두면 카메라를 연결하지 않습니다. (한 화면짜리 고정 카메라 씬)")]
    [SerializeField] private FollowCamera _followCamera;

    // 씬 준비(플레이어 소환)가 끝났는지 여부
    public bool IsReady { get; private set; }

    private void Start()
    {
        InitializeSceneAsync(destroyCancellationToken).Forget();
    }

    private async UniTaskVoid InitializeSceneAsync(CancellationToken cancellationToken)
    {
        // 같은 프레임에 실행되는 다른 매니저의 Start(PoolManager 프리웜 등)가 모두 끝난 뒤 진행한다.
        await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);

        if (!CharacterSpawner.HasInstance)
        {
            Debug.LogError("[OutGameSceneInitialManager] CharacterSpawner가 없어 플레이어를 소환할 수 없습니다.", this);
            return;
        }

        if (!ValidateSettings())
        {
            return;
        }

        PlayerProfile.Current.GrantStartingGold(_testStartingGold);
        CharacterSpawner spawner = CharacterSpawner.Instance;
        Player player = spawner.Create(_playerPrefab, _playerSpawnPoint.position);

        spawner.SetContext(new BattleContext(player));

        // Init에 실패하면 원인은 플레이어가 에러로 알린다.
        if (!spawner.Initialize(player))
        {
            return;
        }

        if (_followCamera != null)
        {
            _followCamera.SetTarget(player.transform, true);
        }

        IsReady = true;
    }

    private bool ValidateSettings()
    {
        bool isValid = true;

        if (_playerPrefab == null)
        {
            Debug.LogError("[OutGameSceneInitialManager] 소환할 플레이어 프리팹이 지정되지 않았습니다.", this);
            isValid = false;
        }

        if (_playerSpawnPoint == null)
        {
            Debug.LogError("[OutGameSceneInitialManager] 플레이어의 소환 위치가 지정되지 않았습니다. 씬의 스폰 포인트를 연결해야 합니다.", this);
            isValid = false;
        }

        return isValid;
    }
}
