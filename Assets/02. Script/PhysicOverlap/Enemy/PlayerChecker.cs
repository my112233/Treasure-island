using _02._Script.Enemy;
using _02._Script.Player;
using System;
using UnityEngine;

public class PlayerChecker : AbstractChecker
{
    [SerializeField] private bool isReturnPos;
    public event Action<GameObject> _onCheckedPlayer;

    protected override void Checking()
    {
        if (isReturnPos == true) return;
        Collider2D playerCol = Physics2D.OverlapBox(CheckerTrm.position, CheckerSize, 0f, TargetLayer);

        if (playerCol != null && playerCol.TryGetComponent(out PlayerController player))
        {
            _onCheckedPlayer?.Invoke(player.gameObject);
        }
    }

    public Transform CheckPlayerPos()
    {
        Collider2D playerCol = Physics2D.OverlapBox(CheckerTrm.position, CheckerSize, 0f, TargetLayer);

        if (playerCol != null && playerCol.TryGetComponent(out PlayerController player))
        {
            return playerCol.transform;
        }
        return null;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(CheckerTrm.position, CheckerSize);
    }
}
