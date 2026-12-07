using System;
using UnityEngine;

namespace _02._Script.ObjectPooling
{
    public interface IPoolable
    {
        public event Action<IPoolable> onEffectEnd;
        PoolItemSO Item { get; set; }
        GameObject GameObject { get; }
        void ResetItem();
    }
}