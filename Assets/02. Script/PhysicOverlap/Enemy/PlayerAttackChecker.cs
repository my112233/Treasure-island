using _02._Script.CoreSystem.Events;
using _02._Script.ObjectPooling;
using _02._Script.Player;
using GGMLib.EventChannelSystem;
using UnityEngine;

public class PlayerAttackChecker : AbstractChecker
{
    [SerializeField] private GameEventChannelSO _createChannel;
    [SerializeField] private PoolItemSO hitEffect;

    protected override void Checking()
    {
        Collider2D playerCol = Physics2D.OverlapBox(CheckerTrm.position, CheckerSize, 0f, TargetLayer);

        if (playerCol != null && playerCol.TryGetComponent(out PlayerController player))
        {
            PlayerHitModule hitModule = player.GetModule<PlayerHitModule>();
            if (hitModule == null || hitModule.IsHitting == true || hitModule.IsInvincibility) return;
            ShowPoolingEffect evt = CreateEvent.ShowPoolingEffect.InitData(hitEffect,
                GetBoundaryValue(playerCol), playerCol.transform.rotation);
            _createChannel.RaiseEvent(evt);
            hitModule.Hit();
        }

        if (playerCol != null && playerCol.TryGetComponent(out ITransformation t))
        {
            PlayerHitModule hitModule = playerCol.gameObject.GetComponentInChildren<PlayerHitModule>();
            if (hitModule == null || hitModule.IsHitting == true || hitModule.IsInvincibility) return;
            ShowPoolingEffect evt = CreateEvent.ShowPoolingEffect.InitData(hitEffect,
                GetBoundaryValue(playerCol), playerCol.transform.rotation);
            _createChannel.RaiseEvent(evt);
            hitModule.Hit();
        }
    }

    Vector2 GetBoundaryValue(Collider2D playerCol)
    {
        Vector2 checkerBoundaryMin = (Vector2)CheckerTrm.position - CheckerSize / 2;
        Vector2 checkerBoundaryMax = (Vector2)CheckerTrm.position + CheckerSize / 2;
        Vector2 playerColMin = playerCol.bounds.min;
        Vector2 playerColMax = playerCol.bounds.max;

        Vector2 boundaryPosMin = Vector2.Max(checkerBoundaryMin, playerColMin);
        Vector2 boundaryPosMax = Vector2.Min(checkerBoundaryMax, playerColMax);

        Vector2 pos = (boundaryPosMin + boundaryPosMax) / 2;
        return pos;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.purple;
        Gizmos.DrawWireCube(CheckerTrm.position, CheckerSize);
    }
}
