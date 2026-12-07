using UnityEngine;

public class EscapeDoor : MonoBehaviour
{
    [SerializeField] private Sprite openDoorSprite;
    [SerializeField] private Sprite closeDoorSprite;
    private SpriteRenderer _renderer;
    private Collider2D _collider;

    private void Start()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _collider = GetComponent<Collider2D>();
        StageManager.Instance.OnEscapeStart += Open;
    }

    private void OnDestroy()
    {
        StageManager.Instance.OnEscapeStart -= Open;
    }

    void Open()
    {
        _renderer.sprite = openDoorSprite;
        _collider.enabled = false;
    }
}
