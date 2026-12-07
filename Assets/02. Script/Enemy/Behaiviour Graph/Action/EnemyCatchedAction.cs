using _02._Script.Enemy;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "EnemyCatched", story: "[Enemy] on Catched", category: "Catch", id: "ddf97f8fbae9fe7eef98ccf269708d12")]
public partial class EnemyCatchedAction : Action
{
    [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;

    protected override Status OnStart()
    {
        if (Enemy.Value == null)
            return Status.Failure;
        
        Enemy.Value.Catch();
        return Status.Success;
    }
}

