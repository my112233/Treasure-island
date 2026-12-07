using GGMLib.EventChannelSystem;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class RedFadeSystem : MonoBehaviour
{
    [SerializeField] private Volume volume;
    [SerializeField] private GameEventChannelSO redFadeChannel;
    private Vignette vignette;

    private void Awake()
    {
        redFadeChannel.AddListener<RedFadeOn>(HandleRedFade);
    }

    private void Start()
    {
        volume.profile.TryGet(out vignette);
        vignette.intensity.value = 0;
    }

    private void OnDisable()
    {
        redFadeChannel.RemoveListener<RedFadeOn>(HandleRedFade);
    }

    void HandleRedFade(RedFadeOn evt)
    {
        StartCoroutine(FadeCoroutine(evt.Duration));
    }

    IEnumerator FadeCoroutine(float waitTime)
    {
        float fading = 0f;
        float targetIntensity = 0.5f;
        float duration = 0.2f;

        while (fading < targetIntensity)
        {
            fading += Time.deltaTime / duration * targetIntensity;
            vignette.intensity.value = Mathf.Min(fading, targetIntensity);
            yield return null;
        }
        yield return new WaitForSeconds(waitTime);
        while (fading > 0)
        {
            fading -= Time.deltaTime / duration * targetIntensity;
            vignette.intensity.value = Mathf.Max(fading, 0f);
            yield return null;
        }
    }
}
