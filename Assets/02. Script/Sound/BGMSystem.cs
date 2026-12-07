using GGMLib.EventChannelSystem;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class BGMSystem : MonoBehaviour
{
    [Header("BGM Clips")]
    public AudioClip startBGM;
    public AudioClip escapeBGM;

    [Header("Settings")]
    public float fadeDuration = 1.5f;

    [Header("Audio Mixer")]
    public AudioMixerGroup bgmMixerGroup;

    [Header("Channel")]
    public GameEventChannelSO bgmChannel;

    [SerializeField] private bool startPlayBGM = true;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.playOnAwake = false;

        if (bgmMixerGroup != null)
        {
            audioSource.outputAudioMixerGroup = bgmMixerGroup;
        }

        bgmChannel.AddListener<StartEscapeBGM>(StartEscape);
        bgmChannel.AddListener<BGMFadeIn>(FadeIn);
        bgmChannel.AddListener<BGMFadeout>(FadeOut);
    }

    private void Start()
    {
        startBGM.LoadAudioData();
        escapeBGM.LoadAudioData();
        if (startPlayBGM == true)
        {
            PlayStartBGM();
        }
    }

    private void OnDestroy()
    {
        bgmChannel.RemoveListener<StartEscapeBGM>(StartEscape);
        bgmChannel.RemoveListener<BGMFadeIn>(FadeIn);
        bgmChannel.RemoveListener<BGMFadeout>(FadeOut);
    }
    public void FadeIn(BGMFadeIn evt)
    {
        StopAllCoroutines();
        StartCoroutine(FadeInRoutine());
    }

    public void FadeOut(BGMFadeout evt)
    {
        StopAllCoroutines();
        StartCoroutine(FadeOutRoutine());
    }

    private IEnumerator FadeInRoutine()
    {
        audioSource.volume = 0f;

        float currentTime = 0f;

        while (currentTime < fadeDuration)
        {
            currentTime += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(0f, 1f, currentTime / fadeDuration);
            yield return null;
        }

        audioSource.volume = 1f;
    }

    private IEnumerator FadeOutRoutine()
    {
        float startVolume = audioSource.volume;
        float currentTime = 0f;

        while (currentTime < fadeDuration)
        {
            currentTime += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, currentTime / fadeDuration);
            yield return null;
        }

        audioSource.volume = 0f;
    }

    public void PlayStartBGM()
    {
        if (startBGM != null)
        {
            audioSource.clip = startBGM;
            audioSource.Play();
            FadeIn(new BGMFadeIn());
        }
    }

    void StartEscape(StartEscapeBGM evt)
    {
        StopAllCoroutines();
        audioSource.volume = 1f;
        audioSource.clip = escapeBGM;
        audioSource.Play();
    }
}
