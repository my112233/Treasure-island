using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/RespawnChannel")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "RespawnChannel", message: "On Change Respawn", category: "Events", id: "b76e0288cea94d9b8d37a8a85726022c")]
public sealed partial class RespawnChannel : EventChannel { }

