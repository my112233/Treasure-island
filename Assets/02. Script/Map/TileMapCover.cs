using _02._Script.Player;
using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileMapCover : MonoBehaviour
{
    [SerializeField] private float fadeDuration = 0.3f;
    [SerializeField] private SpriteRenderer chaild;

    private Tilemap _tilemap;
    private Coroutine _fadeRoutine;

    private void Awake()
    {
        _tilemap = GetComponent<Tilemap>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PlayerController player))
        {
            StartFade(0);
        }
        else if (collision.TryGetComponent(out ITransformation transform))
        {
            StartFade(0);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PlayerController player))
        {
            StartFade(1);
        }
        else if (collision.TryGetComponent(out ITransformation transform))
        {
            StartFade(1);
        }
    }

    private void StartFade(float targetAlpha)
    {
        if (_fadeRoutine != null)
            StopCoroutine(_fadeRoutine);

        _fadeRoutine = StartCoroutine(FadeCoroutine(targetAlpha));
    }

    private IEnumerator FadeCoroutine(float targetAlpha)
    {
        Color color = _tilemap.color;
        float speed = 1f / fadeDuration;

        while (!Mathf.Approximately(color.a, targetAlpha))
        {
            color.a = Mathf.MoveTowards(color.a, targetAlpha, speed * Time.deltaTime);
            _tilemap.color = color;
            if (chaild != null) chaild.color = color;
            yield return null;
        }

        color.a = targetAlpha;
        _tilemap.color = color;
        _fadeRoutine = null;
    }
}
