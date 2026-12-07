using _02._Script.Enemy;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "EnemyThrow", story: "[Enemy] on Throwing", category: "Throw", id: "f1be153060a2adb255db6664b65f0603")]
public partial class EnemyThrowAction : Action
{
    [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;

    protected override Status OnStart()
    {
        if (Enemy.Value == null)
            return Status.Failure;

        Enemy.Value.Throw();
        return Status.Success;
    }
}

