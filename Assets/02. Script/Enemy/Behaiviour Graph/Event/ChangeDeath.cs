using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/ChangeDeath")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "ChangeDeath", message: "Change Death", category: "Events", id: "63baa353d11a2d0144e23ade3f0fc760")]
public sealed partial class ChangeDeath : EventChannel { }

