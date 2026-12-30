using UnityEngine;

public class RotationAttackObject : MonoBehaviour
{
    [SerializeField] private Vector3 rotationSpeed;

    private void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}
