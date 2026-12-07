using _02._Script.Enemy;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "EnemyAttack", story: "[Enemy] Start Attack", category: "Attack", id: "355e6ee1020b819b4a0e36678abd37ee")]
public partial class EnemyAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;

    protected override Status OnStart()
    {
        if (Enemy.Value == null || !Enemy.Value.TryGetComponent(out IAttackable attack))
            return Status.Failure;

        attack.Attack();
        return Status.Success;
    }
}

