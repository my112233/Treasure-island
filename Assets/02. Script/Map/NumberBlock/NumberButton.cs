using _02._Script.Player;
using UnityEngine;

public class NumberButton : MonoBehaviour
{
    [SerializeField] private NumberBlock[] blocks;
    [SerializeField] private Sprite offSprite;

    private SpriteRenderer _renderer;
    private bool pressed;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (pressed) return;
        if (other.gameObject.TryGetComponent(out PlayerController player) 
            || other.gameObject.TryGetComponent(out ITransformation transform))
        {
            _renderer.sprite = offSprite;
            pressed = true;

            foreach (NumberBlock block in blocks)
            {
                block.Toggle();
            }
        }
    }
}
