using _02._Script.ObjectPooling;
using System;
using System.Collections;
using UnityEngine;

public class BrokenBlockEffect : AbstractMonoPoolable, IPoolableEffect
{
    private ParticleSystem _ps;

    private void Awake()
    {
        _ps = GetComponent<ParticleSystem>();

        var main = _ps.main;
        main.stopAction = ParticleSystemStopAction.Callback;
    }

    public void Show(Vector3 position, Quaternion rotation)
    {
        transform.position = position;
        transform.rotation = rotation;
        _ps.Play();
    }

    private void OnParticleSystemStopped()
    {
        OnEffectEndEvent();
    }
}
