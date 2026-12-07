using _02._Script.AgentModule.Render;
using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/AnimationChannel")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "AnimationChannel", message: "Play [AnimationClip]", category: "Events", id: "541b5436eaa8e7354d3ea5c2ccf6173e")]
public sealed partial class AnimationChannel : EventChannel<AnimParamSO> { }

