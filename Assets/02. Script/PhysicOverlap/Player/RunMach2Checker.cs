using _02._Script.CoreSystem.Events;
using _02._Script.Enemy;
using _02._Script.ObjectPooling;
using GGMLib.EventChannelSystem;
using Unity.Cinemachine;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class RunMach2Checker : AbstractChecker
{
    [SerializeField] private LayerMask canBreakBlockLayer;
    [SerializeField] private GameEventChannelSO createChannel;
    [SerializeField] private PoolItemSO hitEffect;
    private Rigidbody2D _rigid;
    private CinemachineImpulseSource source;

    public override void InitializeOwner(GameObject owner)
    {
        base.InitializeOwner(owner);
        _rigid = _owner.GetComponent<Rigidbody2D>();
        source = GetComponent<CinemachineImpulseSource>();
    }

    protected override void Checking()
    {
        Collider2D enemyCol = Physics2D.OverlapBox(CheckerTrm.position, CheckerSize, 0f, TargetLayer);
        Collider2D[] blocks = Physics2D.OverlapBoxAll(CheckerTrm.position, CheckerSize, 0f, canBreakBlockLayer);

        if (enemyCol != null && enemyCol.TryGetComponent(out AbstractEnemy enemy) && enemy.IsCatched == false)
        {
            ShowPoolingEffect evt = CreateEvent.ShowPoolingEffect.InitData(
                hitEffect, enemy.transform.position, enemy.transform.rotation);
            createChannel.RaiseEvent(evt);
            source.GenerateImpulse();
            SFXManager.Instance.SFXPlay(SFXTypes.Hit);
            enemy.ChangeDeath(GetHitDirection(enemyCol));
        }
        foreach (Collider2D block in blocks)
        {
            if (block.TryGetComponent(out CanBreakBlock canBreakBlock) && canBreakBlock.IsCanNotBreak == false)
            {
                canBreakBlock.BlockBreak();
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
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(CheckerTrm.position, CheckerSize);
    }
}
