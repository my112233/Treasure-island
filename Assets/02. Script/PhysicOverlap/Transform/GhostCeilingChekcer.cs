using _02._Script.Enemy;
using System;
using UnityEngine;

public class GhostCeilingChekcer : AbstractChecker
{
    [SerializeField] private float _ceilingAngle = 135f;
    [SerializeField] private float _skin = 0.05f;
    [SerializeField] private float _shrink = 0.9f;

    public event Action OnCollisionCeiling;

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
        Vector2 dir = Vector2.up;
        float dist = Mathf.Max(0f, vel.y) * Time.fixedDeltaTime + _skin;

        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(TargetLayer);

        int count = Physics2D.BoxCast(CheckerTrm.position, CheckerSize * _shrink, 0f,
                                      dir, filter, _hits, dist);

        for (int i = 0; i < count; i++)
        {
            RaycastHit2D hit = _hits[i];
            if (hit.collider.gameObject == _owner || hit.collider.TryGetComponent(out PlatformEffector2D p)) continue;

            float angle = Vector2.Angle(hit.normal, Vector2.up);
            if (angle > _ceilingAngle)
            {
                OnEvent();
                OnCollisionCeiling?.Invoke();
                return;
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (CheckerTrm == null) return;
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(CheckerTrm.position, CheckerSize * _shrink);
    }
}
