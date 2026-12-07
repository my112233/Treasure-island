using UnityEngine;

public class TutorialDoor : MonoBehaviour
{
    [SerializeField] private Sprite openDoorSprite;
    [SerializeField] private Sprite closeDoorSprite;
    private SpriteRenderer _renderer;
    private Collider2D _collider;

    private void Start()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _collider = GetComponent<Collider2D>();
    }

    public void Open()
    {
        _renderer.sprite = openDoorSprite;
        _collider.enabled = false;
    }
}
