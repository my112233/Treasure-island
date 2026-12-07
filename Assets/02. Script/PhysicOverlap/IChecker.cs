using _02._Script.AgentModule.ModuleSystem;
using System;
using UnityEngine;

public interface IChecker
{
    public Transform CheckerTrm { get; }
    public Vector2 CheckerSize { get; }
    public LayerMask TargetLayer { get; }
    public event Action OnChecked;
    public void StartCheck();
    public void StopCheck();
}
