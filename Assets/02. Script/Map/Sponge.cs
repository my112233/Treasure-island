using _02._Script.Enemy;
using _02._Script.Enemy.Behaiviour_Graph;
using Unity.Behavior;
using UnityEngine;

public class Sponge : AbstractEnemy
{
    [Header("Checker")]
    [SerializeField] private Transform _checkerTrm;
    [SerializeField] private Vector2 _checkerSize;
    [SerializeField] private LayerMask _enemyLayer;
    [SerializeField] private LayerMask _groundLayer;
    [Header("Throw")]
    [SerializeField] private float throwPower = 12f;
    [SerializeField, Range(0f, 60f)] private float throwAngle = 20f;
    [Header("DeleteWater")]
    [SerializeField] private WaterTilemap water;
    [SerializeField] private float touchMargin = 0.05f;
    [SerializeField] private bool destroyAfterUse = true;

    protected override void Start()
    {
        base.Start();
    }

    private void Update()
    {
        if (IsThrowing == false || IsDead == true) return;

        if (CheckGrond())
        {
            ChangeDeath(Vector2.up);
            return;
        }
    }

    private void FixedUpdate()
    {
        Bounds b = _collider.bounds;
        b.Expand(touchMargin * 2f);

        if (!water.TryGetWaterCellInBounds(b, out Vector3Int cell)) return;

        water.RemoveConnectedWater(cell);

        if (destroyAfterUse) Destroy(gameObject);
        else enabled = false;
    }

    public override void ChangeThrowState()
    {
        if (BtAgent.GetVariable(BtVars.ChangeThrowChannel, out BlackboardVariable<ChangeThrow> ch))
            ch.Value.SendEventMessage();
        transform.SetParent(null);
        _rigid.linearVelocity = Vector2.zero;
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
    }

    public override void Death()
    {
        SetIsThrowing(false);
        _rigid.linearVelocity = Vector2.zero;
        if (BtAgent.GetVariable(BtVars.ChangeIdleChannel, out BlackboardVariable<ChangeIdle> ch))
            ch.Value.SendEventMessage();
    }

    bool CheckGrond()
    {
        Collider2D collider = Physics2D.OverlapBox(_checkerTrm.position, _checkerSize, 0, _groundLayer);
        return collider;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(_checkerTrm.position, _checkerSize);
    }
}
