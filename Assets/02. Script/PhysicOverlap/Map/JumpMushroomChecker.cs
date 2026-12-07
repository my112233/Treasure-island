using _02._Script.Player;
using System;
using UnityEngine;

public class JumpMushroomChecker : AbstractChecker
{
    public event Action<PlayerController> OnCheckPlayer;

    protected override void Checking()
    {
        Collider2D col = Physics2D.OverlapBox(CheckerTrm.position, CheckerSize, 0, TargetLayer);

        if (col != null && col.TryGetComponent(out PlayerController player))
        {
            PlayerInAirAction airAction = player.GetModule<PlayerInAirAction>();
            if (airAction.IsDownAttack == false) return;
            OnCheckPlayer?.Invoke(player);
        }
    }

    private void OnDrawGizmos()
    {
        if (CheckerTrm == null) return;
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(CheckerTrm.position, CheckerSize);
    }
}
