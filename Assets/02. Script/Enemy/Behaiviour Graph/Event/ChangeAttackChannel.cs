using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/ChangeAttackChannel")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "ChangeAttackChannel", message: "Change Attack", category: "Events", id: "d993f4261e809db01acf499dfdc3634a")]
public sealed partial class ChangeAttackChannel : EventChannel { }

