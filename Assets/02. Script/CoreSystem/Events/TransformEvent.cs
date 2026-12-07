using _02._Script.CoreSystem.Events;
using _02._Script.ObjectPooling;
using GGMLib.EventChannelSystem;
using UnityEngine;

public static class TransformEvent
{
    public static readonly PlayerTransform OnTransformation = new PlayerTransform();
}

public class PlayerTransform : GameEvent
{
    public Vector2 Position { get; private set; }
    public TransformType TransformationType { get; private set; }

    public PlayerTransform InitData(Vector2 position, TransformType transformationType)
    {
        Position = position;
        TransformationType = transformationType;
        return this;
    }
}
