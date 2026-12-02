using UnityEngine;

// 대상을 가로로 따라가는 카메라. 화면보다 가로로 넓은 맵(마을, 갈림길 같은 아웃게임 씬)에서 쓴다.
// 전투 씬은 필드 전체를 한 화면에 담는 고정 카메라이므로 쓰지 않는다. (GDD 6.1)
//  - 메인 카메라의 부모(CameraRig)에 붙인다. 이 오브젝트의 x만 옮기므로, 카메라의 로컬 위치만 바꾸는 피격 흔들림과 겹치지 않는다.
//  - 세로로는 움직이지 않는다. (바닥이 평평한 맵 기준)
//  - 화면이 맵 밖을 비추지 않도록, 맵의 왼쪽·오른쪽 끝(Map Left / Map Right)에서 화면 절반 폭만큼 안쪽까지만 따라간다.
//    맵이 화면보다 좁으면 맵 가운데에 멈춰 있는다.
// 대상은 씬을 시작할 때 소환되므로, 소환한 쪽(OutGameSceneInitialManager)이 SetTarget으로 알려 준다.
public class FollowCamera : MonoBehaviour
{
    private const float DefaultAspect = 16f / 9f;

    [Header("대상")]
    [Tooltip("화면 폭을 계산하는 기준 카메라(메인 카메라)입니다. Orthographic Size와, 같은 오브젝트의 CameraAspectFitter가 있으면 그 목표 비율을 씁니다. 없으면 16:9로 계산합니다.")]
    [SerializeField] private Camera _camera;

    [Tooltip("따라갈 대상입니다. 플레이어처럼 씬 시작 때 소환되는 대상은 비워 두면 소환한 쪽이 넣어 줍니다.")]
    [SerializeField] private Transform _target;

    [Header("따라가기")]
    [Tooltip("대상의 위치까지 따라붙는 데 걸리는 대략적인 시간입니다. 0이면 지연 없이 바로 따라갑니다. (단위: 초)")]
    [SerializeField, Min(0f)] private float _smoothTime = 0.15f;

    [Header("맵 범위")]
    [Tooltip("맵 왼쪽 끝의 x 위치입니다. 화면의 왼쪽 가장자리가 이보다 왼쪽으로 가지 않습니다. (단위: 월드 거리)")]
    [SerializeField] private float _mapLeft = -26.67f;

    [Tooltip("맵 오른쪽 끝의 x 위치입니다. 화면의 오른쪽 가장자리가 이보다 오른쪽으로 가지 않습니다. (단위: 월드 거리)")]
    [SerializeField] private float _mapRight = 26.67f;

    private CameraAspectFitter _aspectFitter;
    // 따라붙는 중의 가로 속도. Mathf.SmoothDamp가 프레임 사이에 이어 쓴다.
    private float _velocityX;

    private void Awake()
    {
        if (_camera == null)
        {
            Debug.LogWarning("FollowCamera의 기준 카메라가 지정되지 않아 화면 폭을 16:9, Orthographic Size 5로 가정합니다.", this);
            return;
        }

        _camera.TryGetComponent(out _aspectFitter);
    }

    // 따라갈 대상을 정한다. snaps가 true면 따라붙는 과정 없이 그 자리로 바로 옮긴다. (씬을 시작할 때)
    public void SetTarget(Transform target, bool snaps)
    {
        _target = target;

        if (snaps && target != null)
        {
            _velocityX = 0f;
            SetPositionX(GetClampedX(target.position.x));
        }
    }

    // 대상이 움직인 뒤(Update, 물리 보간 반영 후)에 따라간다.
    private void LateUpdate()
    {
        // 일시정지 중에는 움직이지 않는다. (deltaTime이 0이면 SmoothDamp가 값을 계산하지 못한다)
        if (_target == null || Time.deltaTime <= 0f)
        {
            return;
        }

        float goalX = GetClampedX(_target.position.x);

        if (_smoothTime <= 0f)
        {
            SetPositionX(goalX);
            return;
        }

        SetPositionX(Mathf.SmoothDamp(transform.position.x, goalX, ref _velocityX, _smoothTime));
    }

    // 화면이 맵 밖을 비추지 않는 범위로 자른 카메라 중심 x.
    private float GetClampedX(float x)
    {
        float halfWidth = GetHalfViewWidth();
        float minX = _mapLeft + halfWidth;
        float maxX = _mapRight - halfWidth;

        if (minX > maxX)
        {
            return (_mapLeft + _mapRight) * 0.5f;
        }

        return Mathf.Clamp(x, minX, maxX);
    }

    private float GetHalfViewWidth()
    {
        if (_camera == null)
        {
            return 5f * DefaultAspect;
        }

        float aspect = _aspectFitter != null ? _aspectFitter.TargetAspect : DefaultAspect;
        return _camera.orthographicSize * aspect;
    }

    private void SetPositionX(float x)
    {
        Vector3 position = transform.position;
        position.x = x;
        transform.position = position;
    }

#if UNITY_EDITOR
    // 선택했을 때 맵의 왼쪽·오른쪽 끝을 세로선으로 보여 준다.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        float y = transform.position.y;
        Gizmos.DrawLine(new Vector3(_mapLeft, y - 10f, 0f), new Vector3(_mapLeft, y + 10f, 0f));
        Gizmos.DrawLine(new Vector3(_mapRight, y - 10f, 0f), new Vector3(_mapRight, y + 10f, 0f));
    }
#endif
}
