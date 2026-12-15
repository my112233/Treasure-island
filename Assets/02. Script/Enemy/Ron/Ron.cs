using _02._Script.AgentModule;
using _02._Script.Enemy.Behaiviour_Graph;
using _02._Script.Enemy;
using Unity.Behavior;
using UnityEngine;
using _02._Script.ObjectPooling;
using GGMLib.EventChannelSystem;
using _02._Script.CoreSystem.Events;

public class Ron : AbstractEnemy, IAttackable
{
    [Header("Checker")]
    [SerializeField] private Transform _checkerTrm;
    [SerializeField] private Vector2 _checkerSize;
    [SerializeField] private LayerMask _enemyLayer;
    [SerializeField] private LayerMask _groundLayer;
    [Header("Throw")]
    [SerializeField] private float throwPower = 12f;
    [Header("Attack")]
    [SerializeField] private PoolItemSO _fireball;
    [SerializeField] private Transform _firePos;
    [SerializeField] private float attackColldown;
    private PlayerChecker checker;
    private bool isDeading = false;
    private AgentTrigger _trigger;
    private float nextAttackTime;

    public bool IsAttacking { get; private set; }
    public GameObject Target { get; private set; }

    protected override void Start()
    {
        base.Start();
        _trigger = GetModule<AgentTrigger>();
        _trigger.OnAction += Attack;
        _trigger.OnAnimationEnd += EndAttack;
        checker = GetComponentInChildren<PlayerChecker>();
        checker._onCheckedPlayer += CheckedPlayer;
        checker.StartCheck();
    }

    private void Update()
    {
        if (IsThrowing == false || isDeading == true || IsDead == true) return;

        if (CheckGrond())
        {
            checker.StopCheck();
            IsAttacking = false;
            ChangeDeath(Vector2.up);
            isDeading = true;
            return;
        }

        CheckEnemy();
    }

    private void OnDisable()
    {
        checker._onCheckedPlayer -= CheckedPlayer;
        _trigger.OnAction -= Attack;
        _trigger.OnAnimationEnd -= EndAttack;
    }

    public override void Throw()
    {
        base.Throw();
        _rigid.gravityScale = 0;
        _rigid.linearVelocity = Vector2.zero;
        _rigid.angularVelocity = 0f;

        Vector2 dir = -transform.right;

        _rigid.AddForce(dir * throwPower * _rigid.mass, ForceMode2D.Impulse);
    }

    bool CheckGrond()
    {
        Collider2D collider = Physics2D.OverlapBox(_checkerTrm.position, _checkerSize, 0, _groundLayer);
        if (collider != null && collider.gameObject.TryGetComponent(out CanBreakBlock block))
        {
            block.BlockBreak();
            return false;
        }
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

    void CheckedPlayer(GameObject player)
    {
        if (Time.time >= nextAttackTime)
        {
            Target = player;
            ChangeAttackState();
        }
    }

    public void ChangeAttackState()
    {
        if (IsAttacking == true || IsDead == true) return;
        if (BtAgent.GetVariable(BtVars.ChangeAttackChannel, out BlackboardVariable<ChangeAttackChannel> ch))
            ch.Value.SendEventMessage();
        IsAttacking = true;
    }

    public void Attack()
    {
        PoolableBullet evt = CreateEvent.PoolableBullet.InitData(_fireball, _firePos.position, 0,
            transform.rotation.y == 0 ? true : false);
        createChannel.RaiseEvent(evt);
    }

    public void EndAttack()
    {
        _rigid.linearVelocityX = 0;
        IsAttacking = false;
        nextAttackTime = Time.time + attackColldown;
    }

    public override void ChangeCatchState(Transform catchedEnemyTrm)
    {
        checker.StopCheck();
        IsAttacking = false;
        base.ChangeCatchState(catchedEnemyTrm);
    }

    public override void ChangeThrowState()
    {
        checker.StopCheck();
        IsAttacking = false;
        base.ChangeThrowState();
    }

    public override void Death()
    {
        base.Death();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(_checkerTrm.position, _checkerSize);
    }
}
