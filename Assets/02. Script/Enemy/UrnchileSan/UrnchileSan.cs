using UnityEngine;

public class UrnchileSan : MonoBehaviour
{
    [SerializeField] private PlayerAttackChecker _checker;

    private void Start()
    {
        _checker.StartCheck();
    }

    private void OnDestroy()
    {
        _checker.StopCheck();
    }
}
