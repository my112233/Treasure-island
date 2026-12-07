using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/ChangeRespawn")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "ChangeRespawn", message: "On Change Respawn", category: "Events", id: "97994241ff0f88bc1e563b9d5425424f")]
public sealed partial class ChangeRespawn : EventChannel { }

