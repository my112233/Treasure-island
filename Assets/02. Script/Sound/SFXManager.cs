using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SFXManager : MonoBehaviour
{
    [SerializeField] private SFXListSO sfxList;
    [Header("Audio Mixer")]
    public AudioMixerGroup bgmMixerGroup;
    public static SFXManager Instance { get; private set; }
    private Dictionary<SFXTypes, AudioClip> sfxDict = new Dictionary<SFXTypes, AudioClip>();
    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        foreach(var item in sfxList.sfxClasses)
        {
            sfxDict.Add(item.type, item.clip);
        }

        if (bgmMixerGroup != null)
        {
            audioSource.outputAudioMixerGroup = bgmMixerGroup;
        }
    }

    public void SFXPlay(SFXTypes type)
    {
        audioSource.PlayOneShot(sfxDict[type]);
    }
}
