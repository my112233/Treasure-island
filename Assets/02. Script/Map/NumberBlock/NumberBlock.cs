using UnityEngine;

public class NumberBlock : MonoBehaviour
{
    [SerializeField] private Sprite onSprite;
    [SerializeField] private Sprite offSprite;
    [SerializeField] private bool isOn;

    private SpriteRenderer spriteRenderer;
    private Collider2D col;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        SetState(isOn);
    }

    public void SetState(bool on)
    {
        isOn = on;
        spriteRenderer.sprite = isOn ? onSprite : offSprite;
        col.enabled = isOn;
    }

    public void Toggle()
    {
        SetState(!isOn);
    }
}
