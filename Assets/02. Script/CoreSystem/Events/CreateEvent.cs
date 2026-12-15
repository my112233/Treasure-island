using _02._Script.ObjectPooling;
using GGMLib.EventChannelSystem;
using UnityEngine;

namespace _02._Script.CoreSystem.Events
{
    public static class CreateEvent
    {
        public static readonly ShowPoolingEffect ShowPoolingEffect = new ShowPoolingEffect();
        public static readonly EnemyDropCoin EnemyDropCoin = new EnemyDropCoin();
        public static readonly PoolableBullet PoolableBullet = new PoolableBullet();
    }

    public class ShowPoolingEffect : GameEvent
    {
        public PoolItemSO ItemData { get; private set; }
        public Vector2 Position { get; private set; }
        public Quaternion Rotation { get; private set; }
        public SpriteRenderer SourceRenderer { get; private set; }

        public ShowPoolingEffect InitData(PoolItemSO itemData, Vector2 position, Quaternion rotation, SpriteRenderer sourceRenderer = null)
        {
            ItemData = itemData;
            Position = position;
            Rotation = rotation;
            SourceRenderer = sourceRenderer;
            return this;
        }
    }

    public class EnemyDropCoin : GameEvent
    {
        public PoolItemSO ItemData { get; private set; }
        public Vector2 Position { get; private set; }
        public Quaternion Rotation { get; private set; }

        public EnemyDropCoin InitData(PoolItemSO itemData, Vector2 position, Quaternion rotation)
        {
            ItemData = itemData;
            Position = position;
            Rotation = rotation;
            return this;
        }
    }

    public class PoolableBullet : GameEvent
    {
        public PoolItemSO ItemData { get; private set; }
        public Vector2 Position { get; private set; }
        public float Angle { get; private set; }
        public bool IsFlip;

        public PoolableBullet InitData(PoolItemSO itemData, Vector2 position, float angle, bool isFlip)
        {
            ItemData = itemData;
            Position = position;
            Angle = angle;
            IsFlip = isFlip;
            return this;
        }
    }
}