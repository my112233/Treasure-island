using _02._Script.Enemy;
using UnityEngine;

public class RunWalllChecker : AbstractChecker
{
    private Rigidbody2D _rigid;

    public override void InitializeOwner(GameObject owner)
    {
        base.InitializeOwner(owner);
        _rigid = _owner.GetComponent<Rigidbody2D>();
    }

    protected override void Checking()
    {
        Collider2D col = Physics2D.OverlapBox(CheckerTrm.position, CheckerSize, 0f, TargetLayer);

        if (col != null && !col.TryGetComponent(out PlatformEffector2D platform))
            OnEvent();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(CheckerTrm.position, CheckerSize);
    }
}
