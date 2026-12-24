using _02._Script.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace _02._Script.CameraSystem
{
    /// <summary>
    /// 플레이어와 분리된 빈 오브젝트(CameraTarget)에 붙인다.
    /// 이 오브젝트가 "플레이어 위치 + 룩어헤드"로 움직이고, 시네머신은 이 오브젝트를 따라간다.
    /// 주의: 플레이어의 자식으로 두면 안 된다(플레이어가 회전할 때 같이 뒤집힌다).
    /// </summary>
    [DefaultExecutionOrder(-100)] // CinemachineBrain보다 먼저 위치를 갱신
    public class PlayerCameraRig : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Rigidbody2D playerRigid;
        [SerializeField] private PlayerRunModule runModule;
        [SerializeField] private CinemachineCamera cam;
        [SerializeField] private CinemachinePositionComposer composer;

        [Header("Speed Range (PlayerRunModule 값과 맞추기)")]
        [Tooltip("걷기 속도(speed). 이 속도까지는 카메라 연출 0%")]
        [SerializeField] private float walkSpeed = 4f;
        [Tooltip("maxRunSpeed. 이 속도에서 카메라 연출 100%")]
        [SerializeField] private float maxSpeed = 12f;

        [Header("Look-ahead")]
        [Tooltip("최고 속도로 달릴 때 카메라가 앞서가는 거리. 걷기/정지 중에는 0")]
        [SerializeField] private float runLeadDistance = 5f;
        [SerializeField] private float lookaheadSmoothTime = 0.35f;

        [Header("Follow")]
        [Tooltip("클수록 카메라가 뒤처져 플레이어가 화면 앞쪽으로 밀린다. 작게 유지할 것")]
        [SerializeField] private float followDampingX = 0.1f;

        [Header("Zoom")]
        [SerializeField] private float baseSize = 5f;
        [SerializeField] private float maxRunSize = 6.5f;
        [SerializeField] private float maxFallSize = 6f;
        [Tooltip("이 낙하 속도부터 줌 아웃 시작")]
        [SerializeField] private float fallSpeedMin = 10f;
        [SerializeField] private float fallSpeedMax = 25f;
        [SerializeField] private float zoomOutTime = 0.3f;
        [SerializeField] private float zoomInTime = 0.8f;

        private float _lookahead;
        private float _lookaheadVelocity;
        private float _zoomVelocity;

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

            UpdateLookahead(speed01, velocity.x);
            UpdateZoom(speed01, velocity.y);
            MoveTarget();
        }

        // 달리는 중에만, 빠를수록 카메라가 더 앞서간다. 정지/걷기/BackJump 중에는 중앙으로 돌아온다.
        private void UpdateLookahead(float speed01, float velocityX)
        {
            float target = runModule.IsRunning
                ? Mathf.Sign(velocityX) * runLeadDistance * speed01
                : 0f;
            _lookahead = Mathf.SmoothDamp(_lookahead, target,
                ref _lookaheadVelocity, lookaheadSmoothTime);
        }

        // 2-1. 달리기와 낙하 중 더 크게 요구하는 쪽으로 줌 아웃. 빠르게 넓어지고 천천히 돌아온다.
        private void UpdateZoom(float speed01, float velocityY)
        {
            float runSize = Mathf.Lerp(baseSize, maxRunSize, speed01);
            float fallSize = Mathf.Lerp(baseSize, maxFallSize,
                Mathf.InverseLerp(fallSpeedMin, fallSpeedMax, -velocityY));
            float targetSize = Mathf.Max(runSize, fallSize);

            float current = cam.Lens.OrthographicSize;
            float smoothTime = targetSize > current ? zoomOutTime : zoomInTime;
            cam.Lens.OrthographicSize =
                Mathf.SmoothDamp(current, targetSize, ref _zoomVelocity, smoothTime);
        }

        private void MoveTarget()
        {
            // rigid.position이 아니라 보간(Interpolate)이 적용된 transform.position을 쓴다.
            transform.position = playerRigid.transform.position + Vector3.right * _lookahead;
        }

        // Scene 뷰 확인용: 플레이어에서 카메라 타겟까지 노란 선을 그린다.
        private void OnDrawGizmos()
        {
            if (playerRigid == null) return;
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(playerRigid.transform.position, transform.position);
            Gizmos.DrawWireSphere(transform.position, 0.3f);
        }
    }
}