using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettingPanel : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider masterSlider;
    [SerializeField] private AudioMixer _audioMixer;

    private void Start()
    {
        SetPanel(false);
        bgmSlider.onValueChanged.AddListener(SetBGMVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        masterSlider.onValueChanged.AddListener(SetMasterVolume);
        SetBGMVolume(PlayerPrefs.GetFloat("BGMVolume", 0.5f));
        SetSFXVolume(PlayerPrefs.GetFloat("SFXVolume", 0.5f));
        SetMasterVolume(PlayerPrefs.GetFloat("MasterVolume", 0.5f));
        bgmSlider.value = PlayerPrefs.GetFloat("BGMVolume", 0.5f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 0.5f);
        masterSlider.value = PlayerPrefs.GetFloat("MasterVolume", 0.5f);
    }

    void SetBGMVolume(float volume)
    {
        volume = Mathf.Max(volume, 0.0001f);
        _audioMixer.SetFloat("BGM", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("BGMVolume", volume);
    }

    void SetSFXVolume(float volume)
    {
        volume = Mathf.Max(volume, 0.0001f);
        _audioMixer.SetFloat("SFX", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    void SetMasterVolume(float volume)
    {
        volume = Mathf.Max(volume, 0.0001f);
        _audioMixer.SetFloat("Master", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }

    public void OpenClosePanel()
    {
        SetPanel(!panel.activeSelf);
    }

    public void SetPanel(bool open)
    {
        panel.SetActive(open);
    }
}
