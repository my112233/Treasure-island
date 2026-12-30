using _02._Script.Player;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Serialization;

namespace _02._Script.CameraSystem
{
    [DefaultExecutionOrder(-100)]
    public class PlayerCameraRig : MonoBehaviour
    {
        public static PlayerCameraRig Instance { get; private set; }

        [Header("References")]
        [SerializeField] private Rigidbody2D playerRigid;
        [SerializeField] private PlayerRunModule runModule;
        [SerializeField] private CinemachineCamera cam;
        [SerializeField] private CinemachinePositionComposer composer;

        [Header("Speed Range (PlayerRunModule 값과 맞추기)")]
        [Tooltip("걷기 속도(speed). 이 속도까지는 룩어헤드 0%")]
        [SerializeField] private float walkSpeed = 4f;
        [Tooltip("maxRunSpeed. 이 속도에서 룩어헤드 100%")]
        [SerializeField] private float maxSpeed = 12f;

        [Header("Look-ahead")]
        [Tooltip("최고 속도로 달릴 때 카메라가 앞서가는 거리. 걷기/정지 중에는 0")]
        [SerializeField] private float runLeadDistance = 5f;
        [SerializeField] private float lookaheadSmoothTime = 0.35f;

        [Header("Follow")]
        [Tooltip("클수록 카메라가 뒤처져 플레이어가 화면 앞쪽으로 밀린다. 작게 유지할 것")]
        [SerializeField] private float followDampingX = 0.1f;

        [Header("Zoom (ZoomOut / ZoomIn을 직접 호출할 때만 바뀐다)")]
        [SerializeField] private float baseSize = 5f;
        [FormerlySerializedAs("maxRunSize")]
        [SerializeField] private float zoomOutSize = 6.5f;
        [SerializeField] private float zoomOutTime = 0.3f;
        [SerializeField] private float zoomInTime = 0.8f;

        private float _lookahead;
        private float _lookaheadVelocity;
        private float _zoomVelocity;
        private float _requestedSize;
        private float _zoomTime;
        private CinemachineConfiner2D _confiner;
        private bool _isStop = false;
        private float _snapEndTime = -1f;

        public bool IsZoomedOut => _requestedSize > baseSize;

        private void Awake()
        {
            if (Instance != null && Instance != this)
                Debug.LogWarning("PlayerCameraRig가 씬에 두 개 이상 있습니다.", this);
            Instance = this;

            _confiner = cam.GetComponent<CinemachineConfiner2D>();
            _requestedSize = baseSize;
            _zoomTime = zoomInTime;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void OnEnable()
        {
            _lookahead = 0f;
            _lookaheadVelocity = 0f;

            Vector3 damping = composer.Damping;
            damping.x = followDampingX;
            composer.Damping = damping;

            MoveTarget();
        }

        private void LateUpdate()
        {
            Vector2 velocity = playerRigid.linearVelocity;
            float speed01 = Mathf.InverseLerp(walkSpeed, maxSpeed, Mathf.Abs(velocity.x));

            if (_isStop == true) return;

            if (Time.time < _snapEndTime)
            {
                ApplySnap();
                return;
            }

            UpdateLookahead(speed01, velocity.x);
            UpdateZoom();
            MoveTarget();
        }

        private void UpdateLookahead(float speed01, float velocityX)
        {
            float target = runModule.IsRunning
                ? Mathf.Sign(velocityX) * runLeadDistance * speed01
                : 0f;
            _lookahead = Mathf.SmoothDamp(_lookahead, target,
                ref _lookaheadVelocity, lookaheadSmoothTime);
        }

        public void ZoomOut() => SetZoom(zoomOutSize, zoomOutTime);

        public void ZoomIn() => SetZoom(baseSize, zoomInTime);

        public void SetZoom(float size, float time)
        {
            _requestedSize = size;
            _zoomTime = time;
        }

        private void UpdateZoom()
        {
            float target = ClampToBoundary(_requestedSize);
            float current = cam.Lens.OrthographicSize;
            float next = Mathf.SmoothDamp(current, target, ref _zoomVelocity, _zoomTime);

            if (Mathf.Abs(next - target) < 0.005f)
            {
                next = target;
                _zoomVelocity = 0f;
            }
            ApplySize(next);
        }

        private void ApplySize(float size)
        {
            if (Mathf.Approximately(cam.Lens.OrthographicSize, size)) return;

            cam.Lens.OrthographicSize = size;
            if (_confiner != null)
                _confiner.InvalidateLensCache();
        }

        private float ClampToBoundary(float size)
        {
            if (_confiner == null || _confiner.BoundingShape2D == null) return size;

            Vector3 extents = _confiner.BoundingShape2D.bounds.extents;
            float aspect = cam.State.Lens.Aspect;
            if (extents.x <= 0f || extents.y <= 0f || aspect <= 0f) return size;

            float maxSize = Mathf.Min(extents.y, extents.x / aspect) * 0.99f;
            return Mathf.Min(size, maxSize);
        }

        private void MoveTarget()
        {
            transform.position = playerRigid.transform.position + Vector3.right * _lookahead;
        }

        public void SnapToPlayer(float duration)
        {
            _isStop = false;
            _snapEndTime = Time.time + duration;
            ApplySnap();
        }

        private void ApplySnap()
        {
            _lookahead = 0f;
            _lookaheadVelocity = 0f;
            _zoomVelocity = 0f;
            ApplySize(ClampToBoundary(_requestedSize));
            MoveTarget();
            cam.PreviousStateIsValid = false;
        }

        public void SetStop(bool value)
        {
            _isStop = value;
        }
    }
}