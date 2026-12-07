using System;
using UnityEngine;

public class AbstractChecker : MonoBehaviour, IChecker
{
    [field:SerializeField]public Transform CheckerTrm { get; private set; }

    [field: SerializeField] public Vector2 CheckerSize { get; private set; }

    [field:SerializeField] public LayerMask TargetLayer { get; private set; }

    public event Action OnChecked;

    private bool isChecking = false;
    protected GameObject _owner;

    public virtual void InitializeOwner(GameObject owner)
    {
        _owner = owner;
    }

    public void StartCheck()
    {
        isChecking = true;
    }

    public void StopCheck()
    {
        isChecking = false;
    }

    private void FixedUpdate()
    {
        if (isChecking == false) return;

        Checking();
    }

    protected virtual void Checking() { }

    protected void OnEvent()
    {
        OnChecked?.Invoke();
    }
}
