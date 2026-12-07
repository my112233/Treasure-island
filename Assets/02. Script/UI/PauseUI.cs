using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TestKeyBindingMenu keyBindingMenu;
    [SerializeField] private VolumeSettingPanel volumeSettingMenu;
    [SerializeField] private CanvasGroup fadein;

    private void Start()
    {
        SetPanel(false);
    }

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SetPanel(!panel.activeSelf);
        }
    }

    private void SetPanel(bool open)
    {
        panel.SetActive(open);
        keyBindingMenu.SetPanel(false);
        volumeSettingMenu.SetPanel(false);
        if (open)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    public void ClosePanel()
    {
        SetPanel(false);
    }

    public void StageExit()
    {
        SetPanel(false);
        Sequence s = DOTween.Sequence();
        s.Append(fadein.DOFade(1f, 0.3f));
        s.AppendCallback(SceneChange);
    }

    void SceneChange()
    {
        SceneManager.LoadScene(0);
    }
}
