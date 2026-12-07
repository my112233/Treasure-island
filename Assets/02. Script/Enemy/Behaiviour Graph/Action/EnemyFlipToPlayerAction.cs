using _02._Script.Enemy;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using _02._Script.Enemy.Module;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "EnemyFlipToPlayer", story: "[Enemy] Flip to [player]", category: "Move", id: "c6d73d15cdc26cab4e01413df381401c")]
public partial class EnemyFlipToPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
    [SerializeReference] public BlackboardVariable<GameObject> Player;

    protected override Status OnStart()
    {
        if (Enemy.Value == null || Player.Value == null)
            return Status.Failure;

        EnemyPatrolModule enemyPatrol = Enemy.Value.GetModule<EnemyPatrolModule>();
        if (enemyPatrol == null)
            return Status.Failure;

        Vector3 dir = Player.Value.transform.position - Enemy.Value.transform.position;
        enemyPatrol.SetSelfMoveDirection(Mathf.Sign(dir.x));
        return Status.Success;
    }
}

