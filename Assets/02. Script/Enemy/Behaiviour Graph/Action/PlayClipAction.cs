using _02._Script.AgentModule.Render;
using _02._Script.Enemy;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PlayClip", story: "[Enemy] Play [Clip] at [Layer] and [Position]", category: "Action/Animation", id: "8ab74e08edce130296f9c837c7e2f8da")]
public partial class PlayClipAction : Action
{
    [SerializeReference] public BlackboardVariable<AbstractEnemy> Enemy;
    [SerializeReference] public BlackboardVariable<AnimParamSO> Clip;
    [SerializeReference] public BlackboardVariable<int> Layer;
    [SerializeReference] public BlackboardVariable<float> Position;
    
    [SerializeReference] public BlackboardVariable<float> CrossDuration = new(0.2f);

    protected override Status OnStart()
    {
        if(Enemy.Value == null || Enemy.Value.AgentRenderer == null || Clip.Value == null)
            return Status.Failure;
            
        Enemy.Value.AgentRenderer.PlayClip(Clip.Value.ParamHash, 
            Position.Value, CrossDuration.Value, Layer.Value);
            
        return Status.Success;
    }
}

