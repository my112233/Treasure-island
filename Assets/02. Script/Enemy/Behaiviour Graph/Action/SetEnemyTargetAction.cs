using _02._Script.Enemy;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetEnemyTarget", story: "[Enemy] set [TargetGameObject]", category: "Set", id: "d19c1c42ea4edce6b3d143f1676563bd")]
public partial class SetEnemyTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
    [SerializeReference] public BlackboardVariable<GameObject> TargetGameObject;

    protected override Status OnStart()
    {
        if (Enemy.Value == null || !Enemy.Value.TryGetComponent(out IAttackable attackable))
            return Status.Failure;

        TargetGameObject.Value = attackable.Target;
        return Status.Success;
    }
}

