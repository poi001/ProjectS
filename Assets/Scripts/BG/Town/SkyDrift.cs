using UnityEngine;

// 하늘에 떠 있는 배경 그림(구름, 새)을 가로로 흘려 보낸다. 마을 배경의 묶음 오브젝트(Clouds, Birds)에 붙인다.
//  - 이 오브젝트의 자식을 모두 같은 방향으로 옮긴다. 자식마다 속도를 조금씩 다르게 해서 한 덩어리로 움직여 보이지 않게 한다.
//  - 자식이 범위의 끝(Right X)을 완전히 지나가면 반대편 끝(Left X) 바깥으로 되돌려 다시 흘러 들어오게 한다.
//    범위는 맵보다 조금 넓게 잡아, 되돌아가는 순간이 화면에 보이지 않게 한다.
//  - 게임 시간으로 움직이므로 일시정지(창이 열린 동안)에는 함께 멈춘다.
// 자식은 시작할 때 한 번만 모은다. 플레이 중에 자식을 더하거나 빼지 않는다.
public class SkyDrift : MonoBehaviour
{
    [Header("이동")]
    [Tooltip("자식들이 가로로 움직이는 속도입니다. 양수면 왼쪽에서 오른쪽으로, 음수면 오른쪽에서 왼쪽으로 움직입니다. (단위: 월드 거리/초)")]
    [SerializeField] private float _speed = 0.3f;

    [Tooltip("자식마다 속도를 다르게 하는 정도입니다. 0이면 모두 같은 속도이고, 0.3이면 자식마다 속도의 70%~130% 사이에서 무작위로 정해집니다. (0~1)")]
    [SerializeField, Range(0f, 1f)] private float _speedVariation = 0.3f;

    [Header("범위")]
    [Tooltip("흘러가는 범위의 왼쪽 끝 x 위치입니다. 맵의 왼쪽 끝보다 바깥으로 잡습니다. (단위: 월드 거리)")]
    [SerializeField] private float _leftX = -29f;

    [Tooltip("흘러가는 범위의 오른쪽 끝 x 위치입니다. 맵의 오른쪽 끝보다 바깥으로 잡습니다. (단위: 월드 거리)")]
    [SerializeField] private float _rightX = 29f;

    private Transform[] _children;
    // 자식마다 정해진 속도. (단위: 월드 거리/초)
    private float[] _speeds;
    // 자식 그림의 가로 절반 폭. 그림이 범위 끝을 완전히 지나갔는지 판단하는 데 쓴다.
    private float[] _halfWidths;

    private void Awake()
    {
        int childCount = transform.childCount;
        _children = new Transform[childCount];
        _speeds = new float[childCount];
        _halfWidths = new float[childCount];

        for (int i = 0; i < childCount; i++)
        {
            Transform child = transform.GetChild(i);
            _children[i] = child;
            _speeds[i] = _speed * Random.Range(1f - _speedVariation, 1f + _speedVariation);
            _halfWidths[i] = child.TryGetComponent(out SpriteRenderer spriteRenderer) ? spriteRenderer.bounds.extents.x : 0f;
        }

        if (_leftX >= _rightX)
        {
            Debug.LogWarning($"{name}: SkyDrift의 Left X가 Right X보다 크거나 같아 움직이지 않습니다.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        for (int i = 0; i < _children.Length; i++)
        {
            Transform child = _children[i];
            Vector3 position = child.position;
            float halfWidth = _halfWidths[i];
            position.x += _speeds[i] * deltaTime;

            // 범위 끝을 완전히 지나가면 반대편 끝 바깥에서 다시 들어오게 한다.
            if (position.x - halfWidth > _rightX)
            {
                position.x = _leftX - halfWidth;
            }
            else if (position.x + halfWidth < _leftX)
            {
                position.x = _rightX + halfWidth;
            }

            child.position = position;
        }
    }

#if UNITY_EDITOR
    // 선택했을 때 흘러가는 범위의 양 끝을 세로선으로 보여 준다.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        float y = transform.position.y;
        Gizmos.DrawLine(new Vector3(_leftX, y - 10f, 0f), new Vector3(_leftX, y + 10f, 0f));
        Gizmos.DrawLine(new Vector3(_rightX, y - 10f, 0f), new Vector3(_rightX, y + 10f, 0f));
    }
#endif
}
