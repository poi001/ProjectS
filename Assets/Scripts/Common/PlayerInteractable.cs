using UnityEngine;

// 플레이어가 겹친 채 상호작용 키(위 방향키, PlayerInputActions의 Player/Interact)를 눌러 쓰는 물체의 공통 부모. (포탈 ScenePortal, 상점 NPC ShopNpc)
//  - 겹침은 플레이어의 피격 판정(Player 레이어 트리거)으로 감지한다. (결석 RewardStone과 같은 방식)
//    이 오브젝트는 Interactable 레이어에 두고 콜라이더는 트리거로 둔다. 대시처럼 피격 판정이 꺼진 동안에는 겹친 것으로 보지 않는다.
//  - 키 입력은 플레이어의 입력(PlayerInputHandler)에 물어본다. 그래서 일시정지·시네마틱처럼 플레이어 입력이 잠긴 동안에는 반응하지 않는다.
//  - 안내 표시(Prompt)를 연결하면 플레이어가 겹쳐 있는 동안에만 켠다.
// 자식 클래스는 상호작용했을 때 할 일을 Interact에 적고, 받지 않아야 할 때가 있으면 CanInteract를 오버라이드한다.
// Awake / OnEnable / OnDisable을 오버라이드할 때는 base를 호출한다.
[RequireComponent(typeof(Collider2D))]
public abstract class PlayerInteractable : MonoBehaviour
{
    private const string PlayerHurtboxLayerName = "Player";

    [Header("표시")]
    [Tooltip("플레이어가 겹쳐 있는 동안에만 켜 두는 안내 오브젝트입니다. (예: 위 방향키 안내 글) 비워 두면 표시하지 않습니다.")]
    [SerializeField] private GameObject _prompt;

    private int _playerHurtboxLayer;
    // 지금 겹쳐 있는 플레이어. 없으면 null이다.
    private Player _playerInside;

    // 지금 상호작용을 받을 수 있는지 여부. false인 동안에는 키를 눌러도 반응하지 않는다.
    protected virtual bool CanInteract => true;

    protected virtual void Awake()
    {
        _playerHurtboxLayer = LayerMask.NameToLayer(PlayerHurtboxLayerName);

        if (TryGetComponent(out Collider2D interactCollider) && !interactCollider.isTrigger)
        {
            Debug.LogWarning($"{name}: 상호작용 물체의 콜라이더가 트리거가 아닙니다. Is Trigger를 켜야 플레이어를 막지 않습니다.", this);
        }

        SetPromptVisible(false);
    }

    // 겹침 알림(OnTriggerEnter2D / Exit2D)은 이 컴포넌트가 꺼져 있어도 오므로, 겹쳐 있는 플레이어는 꺼진 동안에도 그대로 기억한다.
    // 그래서 플레이어가 겹쳐 있는 채로 컴포넌트를 껐다 켜도 바로 다시 쓸 수 있다. 꺼진 동안에는 안내 표시만 숨긴다.
    protected virtual void OnEnable()
    {
        SetPromptVisible(_playerInside != null);
    }

    protected virtual void OnDisable()
    {
        SetPromptVisible(false);
    }

    private void Update()
    {
        if (_playerInside == null || !CanInteract)
        {
            return;
        }

        // Init을 마치지 못한 플레이어는 입력을 받을 준비가 되어 있지 않으므로 건너뛴다.
        if (!_playerInside.IsInitialized || _playerInside.Vital.IsDead)
        {
            return;
        }

        if (!_playerInside.InputHandler.WasInteractPressedThisFrame)
        {
            return;
        }

        Interact(_playerInside);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer != _playerHurtboxLayer)
        {
            return;
        }

        Player player = other.GetComponentInParent<Player>();

        if (player == null)
        {
            return;
        }

        _playerInside = player;
        SetPromptVisible(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (_playerInside == null || other.gameObject.layer != _playerHurtboxLayer)
        {
            return;
        }

        if (other.GetComponentInParent<Player>() != _playerInside)
        {
            return;
        }

        _playerInside = null;
        SetPromptVisible(false);
    }

    // 플레이어가 겹친 채 상호작용 키를 눌렀을 때 호출된다.
    protected abstract void Interact(Player player);

    protected void SetPromptVisible(bool isVisible)
    {
        if (_prompt != null && _prompt.activeSelf != isVisible)
        {
            _prompt.SetActive(isVisible);
        }
    }
}
