using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/ChangeCatch")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "ChangeCatch", message: "Change Catch", category: "Catch", id: "751ede9bfb8fc97df7b21723c78e6d67")]
public sealed partial class ChangeCatch : EventChannel { }

