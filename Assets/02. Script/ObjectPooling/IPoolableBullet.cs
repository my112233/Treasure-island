using _02._Script.ObjectPooling;
using UnityEngine;

public interface IPoolableBullet : IPoolable
{
    public void Show(Vector3 position, float angle, bool isFlip);
}
