using UnityEngine;

namespace _02._Script.ObjectPooling
{
    [CreateAssetMenu(fileName = "PoolItemSO", menuName = "Pool/PoolItem", order = 0)]
    public class PoolItemSO : ScriptableObject
    {
        [HideInInspector] public string itemName;
        public GameObject prefab;
        public int initCount;

        private void OnValidate()
        {
            if (prefab != null && !prefab.TryGetComponent(out IPoolable _))
            {
                Debug.LogError($"Poolable component not found on {prefab.name}");
                prefab = null;
            }
        }
    }
}