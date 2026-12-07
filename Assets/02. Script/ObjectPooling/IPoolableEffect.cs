using System;
using UnityEngine;

namespace _02._Script.ObjectPooling
{
    public interface IPoolableEffect : IPoolable
    {
        public void Show(Vector3 position, Quaternion rotation);
    }
}