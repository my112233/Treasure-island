using System;
using UnityEngine;

namespace _02._Script.ObjectPooling
{
    public class AbstractMonoPoolable : MonoBehaviour, IPoolable
    {
        [field: SerializeField] public PoolItemSO Item { get; set; }
        public GameObject GameObject => this != null ? gameObject : null;

        public event Action<IPoolable> onEffectEnd;

        public virtual void ResetItem() { }

        protected void OnEffectEndEvent()
        {
            onEffectEnd?.Invoke(this);
        }
    }
}