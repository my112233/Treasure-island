using _02._Script.Enemy;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "EnemyDeath", story: "[Enemy] on Dead", category: "Death", id: "f5afe88c148424383a03df8418ae59a8")]
public partial class EnemyDeathAction : Action
{
    [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;

    protected override Status OnStart()
    {
        if (Enemy.Value == null)
            return Status.Failure;

        Enemy.Value.Death();
        return Status.Success;
    }
}

