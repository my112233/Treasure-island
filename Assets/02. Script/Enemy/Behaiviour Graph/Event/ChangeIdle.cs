using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/ChangeIdle")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "ChangeIdle", message: "Change Idle", category: "Events", id: "bbc1d4b368efdf4ae2c927fe2b98c81a")]
public sealed partial class ChangeIdle : EventChannel { }

