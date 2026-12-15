using UnityEngine;

[CreateAssetMenu(fileName = "ThrowActionSO", menuName = "SO/ThrowActionSO")]
public class ThrowActionSO : ScriptableObject
{
    [field: SerializeField] public string EnemyName { get; private set; }
}
