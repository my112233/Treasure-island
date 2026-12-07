using _02._Script.AgentModule;
using _02._Script.AgentModule.Render;
using _02._Script.Player;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Monster : Agent
{
    [Header("이동 설정")]
    [SerializeField] private float moveSpeed = 2f;      // 인스펙터에서 조절 가능한 이동 속도
    [SerializeField] private bool moveRight = false;      // 이동 방향 (true = 오른쪽, false = 왼쪽)

    [Header("사망 넉백 설정")]
    [SerializeField] private float knockbackHorizontalForce = 5f; // 부딪힌 반대 방향으로 날아가는 힘
    [SerializeField] private float knockbackUpForce = 6f;         // 위로 튀어오르는 힘

    [Header("컴포넌트 참조")] 
    [SerializeField] private string deadHashCode;
    private Rigidbody2D rb;
    private Collider2D col;
    private IRenderer _agentRenderer;

    private bool isDead = false;
    private int deadHash;

    protected override void InitializeComponents()
    {
        base.InitializeComponents();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        deadHash = Animator.StringToHash(deadHashCode);
        _agentRenderer = GetModule<IRenderer>();
    }

    void Update()
    {
        if (isDead) return;

        Vector2 dir = moveRight ? Vector2.right : Vector2.left;
        rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;

        if (other.TryGetComponent(out PlayerController  playerController))
        {
            IRunModule runModule = playerController.GetModule<IRunModule>();
            if (runModule == null || runModule.IsMach2 == false) return;
            // ===== 여기에 원하는 조건문을 넣으면 됨 =====
            // 예: 플레이어가 위에서 밟았는지, 특정 상태인지 등을 체크
            bool killCondition = CheckKillCondition(other);

            if (killCondition)
            {
                Die(other.transform.position);
            }
        }
    }

    /// <summary>
    /// 몬스터가 죽는 조건을 판별하는 함수.
    /// 원하는 조건으로 자유롭게 수정해서 사용하면 됨.
    /// </summary>
    private bool CheckKillCondition(Collider2D player)
    {
        // 예시: 플레이어가 몬스터보다 위에 있을 때만 죽는 조건 (밟기 판정)
        // return player.transform.position.y > transform.position.y;

        // 우선 테스트용으로 항상 true 반환
        return true;
    }

    private void Die(Vector3 hitPosition)
    {
        isDead = true;

        // 콜라이더 끄기 (더 이상 충돌 판정 없음)
        col.enabled = false;

        _agentRenderer.PlayClip(deadHash, 0, 0.01f, 0);
        
        float knockDirX = (transform.position.x - hitPosition.x) >= 0 ? 1f : -1f;

        // 기존 속도 초기화 후 넉백 힘 적용 (위로 솟았다가 포물선으로 떨어지는 효과)
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(new Vector2(knockDirX * knockbackHorizontalForce, knockbackUpForce), ForceMode2D.Impulse);

        // 참고: Rigidbody2D의 Gravity Scale이 0이 아니어야
        // 위로 튀어올랐다가 자연스럽게 포물선을 그리며 떨어짐.
        // 죽은 후에는 Update()에서 이동 로직이 멈추므로
        // 넉백 이후의 움직임은 전부 물리(중력)에 맡겨짐.

        // 완전히 사라지게 하려면 애니메이션 이벤트나 코루틴에서
        // 일정 시간 후 Destroy(gameObject) 호출하면 됨.
        // 예: Destroy(gameObject, 2f);
    }
}