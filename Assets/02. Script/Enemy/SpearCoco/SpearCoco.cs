using _02._Script.AgentModule;
using _02._Script.AgentModule.Render;
using _02._Script.Enemy;
using _02._Script.Enemy.Module;
using Unity.VisualScripting;
using UnityEngine;

public class SpearCoco : AbstractEnemy
{
    [Header("Checker")]
    [SerializeField] private Transform _checkerTrm;
    [SerializeField] private Vector2 _checkerSize;
    [SerializeField] private LayerMask _playerLayer;
    [Header("PlayerHitChecker")]
    [SerializeField] private AbstractChecker upChecker;
    [SerializeField] private AbstractChecker sideChecker;
    private EnemyPatrolModule patrolModule;
    private IRenderer _agentRenderer;
    private AgentTrigger _trigger;
    private bool isDeading = false;
    private bool isSide = false;



    protected override void Start()
    {
        base.Start();
        upChecker.StartCheck();
        patrolModule = GetModule<EnemyPatrolModule>();
        _agentRenderer = GetModule<IRenderer>();
        _trigger = GetModule<AgentTrigger>();
    }

    private void Update()
    {
        if (IsThrowing == false || isDeading == true || IsDead == true) return;
    }

    private void FixedUpdate()
    {
        if (CheckPlayer() && isSide == false)
        {
            isSide = true;
            Change();
        }
    }

    bool CheckPlayer()
    {
        Collider2D collider = Physics2D.OverlapBox(_checkerTrm.position, _checkerSize, 0, _playerLayer);
        return collider;
    }

    public override void ChangeCatchState(Transform catchedEnemyTrm)
    {
        upChecker.StopCheck();
        sideChecker.StopCheck();
        base.ChangeCatchState(catchedEnemyTrm);
    }

    public override void Death()
    {
        upChecker.StopCheck();
        sideChecker.StopCheck();
        base.Death();
    }

    public override void Throw()
    {
        base.Throw();
        _rigid.linearVelocity = Vector2.zero;
        _rigid.angularVelocity = 0f;

        float facing = Mathf.Sign(-transform.right.x);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(_checkerTrm.position, _checkerSize);
    }

    private void Change()
    {
        upChecker.StopCheck();
        patrolModule.SetPatrolCondition(false);

        _agentRenderer.PlayClipToString("Change", 0.01f, 0);
        _trigger.OnAnimationEnd += EndChange;
    }

    private void EndChange()
    {
        _trigger.OnAnimationEnd -= EndChange;
        sideChecker.StartCheck();
        _agentRenderer.PlayClipToString("Walk2", 0.01f, 0);
        patrolModule.SetPatrolCondition(true);
    }
}
