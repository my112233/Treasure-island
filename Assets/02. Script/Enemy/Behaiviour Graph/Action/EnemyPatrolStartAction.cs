using _02._Script.Enemy;
using System;
using _02._Script.Enemy.Module;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "EnemyPatrolStart", story: "[Enemy] Patrol Start", category: "Move", id: "49823945b18ed8f14a9894da07d6b021")]
public partial class EnemyPatrolStartAction : Action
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
        
        _patrolModule.SetPatrolCondition(true);
        return Status.Success;
    }
}

