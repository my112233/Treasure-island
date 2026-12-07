using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/ChangeThrow")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "ChangeThrow", message: "Change Throw", category: "Throw", id: "3ff2b10fc9070d9a3ba0a1a120cdd396")]
public sealed partial class ChangeThrow : EventChannel { }

