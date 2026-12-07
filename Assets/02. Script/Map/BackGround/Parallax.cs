using UnityEngine;

public class Parallax : MonoBehaviour
{
    [SerializeField] Transform cam;
    [Range(0f, 1f)][SerializeField] float parallaxFactor = 0.5f;

    Vector3 lastCamPos;
    bool _isThisMap = false;
    float startXOffset;

    private void Awake()
    {
        startXOffset = transform.position.x;
    }

    void Start()
    {
        if (cam == null) cam = Camera.main.transform;
        lastCamPos = cam.position;
    }

    void LateUpdate()
    {
        if (_isThisMap == false) return;
        float deltaX = cam.position.x - lastCamPos.x;
        transform.position += new Vector3(deltaX * parallaxFactor, 0f, 0f);
        lastCamPos = cam.position;
    }

    public void SetThisMap(bool value)
    {
        lastCamPos = cam.position;
        Vector2 resetPos = new Vector2( startXOffset, transform.position.y );
        transform.localPosition = resetPos;
        _isThisMap = value;
    }
}
