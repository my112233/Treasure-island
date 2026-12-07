using _02._Script.Enemy;
using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/StateChannel")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "StateChannel", message: "Change [State]", category: "Events", id: "e3fbb65eb000a9c4fbdb0a9495636d58")]
public sealed partial class StateChannel : EventChannel<EnemyState> { }

