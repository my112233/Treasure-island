using UnityEngine;
public class PopoFollow : MonoBehaviour
{
    [Header("Circle")]
    [SerializeField] private Transform circleCenter;
    [SerializeField] private float radius = 2f;
    [SerializeField, Range(0.1f, 1f)] private float stopRatio = 0.7f;

    [Header("DefaultYOffset")]
    [SerializeField] private float baseYOffset = 0.5f;
    [SerializeField] private bool lockY = false;
    [SerializeField] private float ySmoothTime = 0.2f;

    [Header("SmoothMove")]
    [SerializeField] private float smoothTime = 0.25f;
    [SerializeField] private float maxSpeed = 10f;

    [Header("LockatTarget")]
    [SerializeField] private float faceDeadZone = 0.2f;

    private bool isChasing;
    private bool isTargetOff;
    private float targetX;
    private float xVelocity;
    private float yVelocity;

    private void Start()
    {
        if (circleCenter == null)
        {
            Debug.LogWarning($"{name}: circleCenter가 비어 있습니다.", this);
            enabled = false;
            return;
        }

        targetX = transform.position.x;
    }

    private void LateUpdate()
    {
        if (isTargetOff == true) return;
        float dt = Time.deltaTime;
        if (dt <= 0f) return;

        Vector2 center = circleCenter.position;
        Vector2 pos = transform.position;
        float innerRadius = radius * stopRatio;
        float baseY = center.y + baseYOffset;

        if (lockY)
        {
            pos.y = baseY;
            yVelocity = 0f;
        }
        else
        {
            pos.y = Mathf.SmoothDamp(pos.y, baseY, ref yVelocity, ySmoothTime, maxSpeed, dt);
        }

        float dist = Vector2.Distance(pos, center);
        if (!isChasing && dist > radius)
        {
            isChasing = true;
        }

        if (isChasing)
        {
            float dx = pos.x - center.x;
            float dy = pos.y - center.y;
            float side = dx >= 0f ? 1f : -1f;
            float halfWidth = Mathf.Sqrt(Mathf.Max(innerRadius * innerRadius - dy * dy, 0f));
            targetX = center.x + side * halfWidth;

            if (dist <= innerRadius + 0.05f || Mathf.Abs(pos.x - targetX) < 0.05f)
            {
                isChasing = false;
            }
        }

        pos.x = Mathf.SmoothDamp(pos.x, targetX, ref xVelocity, smoothTime, maxSpeed, dt);
        transform.position = new Vector3(pos.x, pos.y, transform.position.z);

        FaceTowards(center.x);
    }

    private void FaceTowards(float centerX)
    {
        float dx = centerX - transform.position.x;
        if (Mathf.Abs(dx) < faceDeadZone) return;

        float yRot = dx > 0f ? 0f : 180f;
        Vector3 euler = transform.eulerAngles;
        transform.rotation = Quaternion.Euler(euler.x, yRot, euler.z);
    }

    public void TargetOff()
    {
        isTargetOff = true;
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (circleCenter == null) return;
        Vector3 center = circleCenter.position;

        UnityEditor.Handles.color = Color.cyan;
        UnityEditor.Handles.DrawWireDisc(center, Vector3.forward, radius);

        UnityEditor.Handles.color = new Color(0f, 1f, 1f, 0.3f);
        UnityEditor.Handles.DrawWireDisc(center, Vector3.forward, radius * stopRatio);

        Gizmos.color = Color.yellow;
        float y = center.y + baseYOffset;
        Gizmos.DrawLine(new Vector3(center.x - radius, y, 0f), new Vector3(center.x + radius, y, 0f));

        if (Application.isPlaying)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(new Vector3(targetX, y, 0f), 0.1f);
        }
    }
#endif
}