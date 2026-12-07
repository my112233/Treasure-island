using _02._Script.ObjectPooling;
using System;
using System.Collections;
using UnityEngine;

public class AnimationEffect : AbstractMonoPoolable, IPoolableEffect
{
    public void Show(Vector3 position, Quaternion rotation)
    {
        transform.SetPositionAndRotation(position, rotation);
    }

    void EndEffect()
    {
        OnEffectEndEvent();
    }
}
