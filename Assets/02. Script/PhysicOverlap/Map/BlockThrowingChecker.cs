using _02._Script.Enemy;
using System;
using UnityEngine;

public class BlockThrowingChecker : AbstractChecker
{
    [SerializeField] private float _wallAngle = 45f;
    [SerializeField] private float _skin = 0.05f;
    [SerializeField] private float _shrink = 0.9f;
    [SerializeField] private LayerMask enemyLayer;

    public event Action<CanBreakBlock> OnCollisionBlock;

    private Rigidbody2D _rigid;
    private readonly RaycastHit2D[] _hits = new RaycastHit2D[8];

    public override void InitializeOwner(GameObject owner)
    {
        _owner = owner;
        _rigid = _owner.GetComponent<Rigidbody2D>();
    }

    protected override void Checking()
    {
        Vector2 vel = _rigid != null ? _rigid.linearVelocity : Vector2.zero;
        Vector2 dir = vel.sqrMagnitude > 0.0001f ? vel.normalized : (Vector2)CheckerTrm.right;
        float dist = vel.magnitude * Time.fixedDeltaTime + _skin;

        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(TargetLayer | enemyLayer);

        int count = Physics2D.BoxCast(CheckerTrm.position, CheckerSize * _shrink, 0f,
                                      dir, filter, _hits, dist);

        for (int i = 0; i < count; i++)
        {
            RaycastHit2D hit = _hits[i];
            if (hit.collider.gameObject == _owner) continue;

            if (hit.collider.TryGetComponent(out CanBreakBlock block))
            {
                OnCollisionBlock?.Invoke(block);
                return;
            }
            if (hit.collider.TryGetComponent(out AbstractEnemy enemy) && enemy.IsCatched == false)
            {
                enemy.ChangeDeath(GetHitDirection(hit.collider));
                return;
            }

            float angle = Vector2.Angle(hit.normal, Vector2.up);
            if (angle > _wallAngle && angle < 180f - _wallAngle)
            {
                OnEvent();
                return;
            }
        }
    }

    Vector2 GetHitDirection(Collider2D target)
    {
        float dx = target.bounds.center.x - _owner.transform.position.x;

        if (Mathf.Abs(dx) < 0.01f)
            dx = _rigid.linearVelocity.x;

        float sideX = dx >= 0f ? 1f : -1f;
        return new Vector2(sideX, 0.5f);
    }

    private void OnDrawGizmos()
    {
        if (CheckerTrm == null) return;
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(CheckerTrm.position, CheckerSize * _shrink);
    }
}
