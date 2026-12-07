using _02._Script.Enemy;
using System;
using _02._Script.Enemy.Module;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "StopPatrol", story: "[Enemy] Stop Patrol", category: "Move", id: "179a62171ba2d2eedb7a170e6551b5e0")]
public partial class StopPatrolAction : Action
{
    [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;

    private EnemyPatrolModule  _patrolModule;
    
    protected override Status OnStart()
    {
        if (Enemy.Value == null)
            return Status.Failure;

        _patrolModule = Enemy.Value.GetModule<EnemyPatrolModule>();

        if (_patrolModule == null)
            return Status.Failure;
        
        _patrolModule.SetPatrolCondition(false);
        return Status.Success;
    }
}

