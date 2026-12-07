using _02._Script.Enemy;
using GGMLib.EventChannelSystem;
using UnityEngine;

public class Yanghyeonu : AbstractEnemy
{
    [Header("Checker")]
    [SerializeField] private Transform _checkerTrm;
    [SerializeField] private Vector2 _checkerSize;
    [SerializeField] private LayerMask _enemyLayer;
    [SerializeField] private LayerMask _groundLayer;
    [Header("Throw")]
    [SerializeField] private float throwPower = 12f;
    [SerializeField, Range(0f, 60f)] private float throwAngle = 20f;
    [Header("EventChannel")]
    [SerializeField] private GameEventChannelSO _uiChannel;
    private bool isDeading = false;

    protected override void Start()
    {
        base.Start();
    }

    private void Update()
    {
        if (IsThrowing == false || isDeading == true || IsDead == true) return;

        if (CheckGrond())
        {
            ChangeDeath(Vector2.up);
            isDeading = true;
            return;
        }

        CheckEnemy();
    }

    public override void Throw()
    {
        base.Throw();
        _rigid.linearVelocity = Vector2.zero;
        _rigid.angularVelocity = 0f;

        float facing = Mathf.Sign(-transform.right.x);

        float rad = throwAngle * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Cos(rad) * facing, Mathf.Sin(rad));

        _rigid.AddForce(dir * throwPower * _rigid.mass, ForceMode2D.Impulse);
    }

    public override void Respawn(Transform spawnTrm)
    {
        base.Respawn(spawnTrm);
        isDeading = false;
    }

    public override void Death()
    {
        base.Death();
        CollectiblesUI evt = UIEvent.OnCollectiblesUI.InitData(4);
        _uiChannel.RaiseEvent(evt);
    }

    bool CheckGrond()
    {
        Collider2D collider = Physics2D.OverlapBox(_checkerTrm.position, _checkerSize, 0, _groundLayer);
        return collider;
    }

    void CheckEnemy()
    {
        Collider2D collider = Physics2D.OverlapBox(_checkerTrm.position, _checkerSize, 0, _enemyLayer);

        if (collider != null && collider.TryGetComponent<IKillable>(out IKillable killable) && killable.IsDead == false)
        {
            SFXManager.Instance.SFXPlay(SFXTypes.Hit);
            killable.ChangeDeath(GetHitDirection(collider));
        }
    }

    Vector2 GetHitDirection(Collider2D target)
    {
        float dx = target.bounds.center.x - transform.position.x;

        if (Mathf.Abs(dx) < 0.01f)
            dx = _rigid.linearVelocity.x;

        float sideX = dx >= 0f ? 1f : -1f;
        return new Vector2(sideX, 0.5f);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(_checkerTrm.position, _checkerSize);
    }
}
