using UnityEngine;

// Mossback이 플라이 중에 몸 밑으로 떨어뜨리는 투하물 하나. 수직으로 일정한 속도로 떨어진다. (Enemy_GDD 10장)
// Fall로 시작한다. 떨어지는 동안 몸(원)에 닿은 플레이어는 피해를 입는다.
//  - 일반 투하물: 플레이어나 바닥에 닿으면 사라진다. (풀로 돌아간다)
//  - 남는 투하물(특수): 플라이 한 번에 하나. 플레이어에 닿아도 사라지지 않고(피해는 한 번만) 바닥까지 떨어진 뒤 그 자리에 계속 남는다.
//    남은 뒤에는 플레이어에게 피해를 주지 않는다. 스매시로 떨어지던 Mossback이 닿으면 사라지고 Mossback이 스턴에 걸린다. (Mossback.TryStunByRemainingDrop)
//    바닥에는 하나만 남는다. 새로 남는 순간 Mossback에 알려 이전에 남아 있던 것을 없앤다. (Mossback.NotifyDropLanded)
// 그림은 그레이박스(원)이며, 일반·남는 투하물의 색을 다르게 해 구분한다.
// 풀(PoolManager)에서 꺼내 쓰므로 PooledObject의 반환 방식은 Manual로 둔다. 움직임은 Kinematic Rigidbody2D로 물리 프레임에서 옮긴다.
[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class MossbackDrop : MonoBehaviour
{
    private const string PlayerLayerName = "Player";
    private const string GroundLayerName = "Ground";
    private const string WallLayerName = "Wall";
    // 한 번의 판정에서 처리할 최대 콜라이더 수
    private const int MaxOverlapCount = 4;
    // 바닥에 닿지 못하는 예외 상황에서 떨어지기를 끝내는 시간 (단위: 초)
    private const float MaxFallDuration = 10f;

    private enum Phase
    {
        Idle,
        Falling,
        Landed,
    }

    [Tooltip("투하물 그림입니다. 일반 투하물과 바닥에 남는 투하물을 색으로 구분합니다.")]
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [Tooltip("일반 투하물의 색입니다. (그레이박스)")]
    [SerializeField] private Color _normalColor = new Color(0.6f, 0.4f, 0.2f, 1f);
    [Tooltip("바닥에 남는 투하물의 색입니다. 일반 투하물과 구분되게 정합니다. (그레이박스)")]
    [SerializeField] private Color _remainingColor = new Color(0.4f, 0.8f, 1f, 1f);

    private readonly Collider2D[] _overlapResults = new Collider2D[MaxOverlapCount];
    private Rigidbody2D _rigidbody;
    private CircleCollider2D _collider;
    private PooledObject _pooledObject;
    private ContactFilter2D _playerFilter;
    private int _surfaceLayerMask;

    private Phase _phase;
    private Mossback _owner;
    private float _speed;
    private float _fallStartTime;
    private float _damage;
    private bool _remainsOnGround;
    private bool _hasHitPlayer;

    // 떨어지는 중이거나 바닥에 남아 있는지. 사라졌으면(풀로 돌아갔으면) false다.
    public bool IsActive => _phase != Phase.Idle;
    // 바닥에 남아 있는 투하물인지
    public bool IsLanded => _phase == Phase.Landed;
    // 투하물 원의 월드 반지름. (콜라이더 반지름 × 스케일)
    public float Radius => _collider.radius * Mathf.Abs(transform.lossyScale.x);

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<CircleCollider2D>();
        TryGetComponent(out _pooledObject);

        _playerFilter = new ContactFilter2D();
        _playerFilter.SetLayerMask(LayerMask.GetMask(PlayerLayerName));
        // 플레이어의 피격 판정은 트리거이므로 트리거도 조회한다.
        _playerFilter.useTriggers = true;
        _surfaceLayerMask = LayerMask.GetMask(GroundLayerName, WallLayerName);
    }

    private void OnDisable()
    {
        _phase = Phase.Idle;
        _owner = null;
    }

    // start에서 수직으로 speed(월드 거리/초)로 떨어지기 시작한다. remainsOnGround가 true면 바닥에 남는 투하물이 된다.
    // owner는 떨어뜨린 Mossback이다. 피해를 준 쪽으로 전달되고, 바닥에 남는 순간 알림을 받는다.
    public void Fall(Mossback owner, Vector2 start, float speed, float damage, bool remainsOnGround)
    {
        _owner = owner;
        _speed = speed;
        _fallStartTime = Time.time;
        _damage = damage;
        _remainsOnGround = remainsOnGround;
        _hasHitPlayer = false;
        _phase = Phase.Falling;

        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = remainsOnGround ? _remainingColor : _normalColor;
        }

        transform.position = start;
        _rigidbody.position = start;
    }

    private void FixedUpdate()
    {
        if (_phase != Phase.Falling)
        {
            return;
        }

        if (Time.time - _fallStartTime >= MaxFallDuration)
        {
            Finish();
            return;
        }

        float radius = Radius;
        Vector2 position = _rigidbody.position;
        float distance = _speed * Time.fixedDeltaTime;

        // 이번 물리 프레임에 갈 길에 바닥이 있으면 닿은 자리에서 멈춘다.
        RaycastHit2D hit = Physics2D.CircleCast(position, radius, Vector2.down, distance, _surfaceLayerMask);
        bool hasLanded = hit.collider != null;
        position = hasLanded ? hit.centroid : position + Vector2.down * distance;

        _rigidbody.MovePosition(position);

        if (TryHitPlayer(position, radius) && !_remainsOnGround)
        {
            Finish();
            return;
        }

        if (!hasLanded)
        {
            return;
        }

        if (_remainsOnGround)
        {
            Land(position);
        }
        else
        {
            Finish();
        }
    }

    // 이번 위치에서 플레이어의 피격 판정과 겹치면 피해를 준다. 닿았으면 true. (한 투하물이 플레이어를 한 번만 맞힌다)
    // 플레이어가 무적이거나 막아서 피해가 들어가지 않아도 닿은 것으로 본다. (일반 투하물은 닿으면 사라진다)
    private bool TryHitPlayer(Vector2 position, float radius)
    {
        if (_hasHitPlayer)
        {
            return false;
        }

        int overlapCount = Physics2D.OverlapCircle(position, radius, _playerFilter, _overlapResults);

        for (int i = 0; i < overlapCount; i++)
        {
            IDamageable target = _overlapResults[i].GetComponentInParent<IDamageable>();

            if (target == null)
            {
                continue;
            }

            _hasHitPlayer = true;
            GameObject instigator = _owner != null ? _owner.gameObject : null;
            target.TakeDamage(new DamageInfo(_damage, instigator, _overlapResults[i].ClosestPoint(position)));
            return true;
        }

        return false;
    }

    // 남는 투하물이 바닥에 닿았을 때: 그 자리에 멈춰 그대로 남고, 떨어뜨린 Mossback에 알린다. (이전에 남아 있던 것은 Mossback이 없앤다)
    private void Land(Vector2 position)
    {
        _phase = Phase.Landed;
        // 남아 있는 동안 Mossback이 위치를 바로 읽을 수 있게 맞춰 둔다. (MovePosition은 물리 갱신 뒤에 반영된다)
        transform.position = position;

        if (_owner != null)
        {
            _owner.NotifyDropLanded(this);
        }
    }

    // 투하물을 없앤다. (풀로 돌아간다) 일반 투하물이 플레이어나 바닥에 닿았을 때, 남은 투하물에 Mossback이 부딪혔거나 새 투하물이 남았을 때,
    // 그리고 Mossback이 죽거나 Release될 때 호출된다.
    public void Finish()
    {
        if (_phase == Phase.Idle)
        {
            return;
        }

        _phase = Phase.Idle;
        _owner = null;

        if (_pooledObject != null && _pooledObject.IsSpawned && PoolManager.HasInstance)
        {
            PoolManager.Instance.Despawn(gameObject);
            return;
        }

        gameObject.SetActive(false);
    }
}
