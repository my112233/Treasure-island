using DG.Tweening;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup fadein;
    [SerializeField] private RectTransform[] _menuItems;
    [SerializeField] private TextMeshProUGUI _scoreTxt;
    [SerializeField] private HubCollectibleUI _collectibleUI;
    [SerializeField] private Image image;
    [SerializeField] private Sprite[] images;

    private int _currentIndex = 0;
    private int stageIndex = 0;

    private void Start()
    {
        ArrowPosChange();
        fadein.DOFade(0f, 0.3f);
    }

    private void Update()
    {
        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            _currentIndex = (_currentIndex + 1) % _menuItems.Length;
            ArrowPosChange();
        }
        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            _currentIndex = (_currentIndex - 1 + _menuItems.Length) % _menuItems.Length;
            ArrowPosChange();
        }
        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            switch (_currentIndex)
            {
                case 0: StageStartFade(1); break;
                case 1: StageStartFade(2); break;
                case 2: Application.Quit(); break;
            }
        }
    }

    private void ArrowPosChange()
    {
        for (int i = 0; i < _menuItems.Length; i++)
        {
            if (i == _currentIndex)
                _menuItems[i].gameObject.SetActive(true);
            else
                _menuItems[i].gameObject.SetActive(false);
        }
        switch (_currentIndex)
        {
            case 0:
                {
                    _scoreTxt.text = $"BestScore\n{PlayerPrefs.GetInt($"1BestScore", 0)}";
                    _collectibleUI.SetUI(1);
                    image.sprite = images[0];
                    break;
                }
            case 1:
                {
                    _scoreTxt.text = $"BestScore\n{PlayerPrefs.GetInt($"2BestScore", 0)}";
                    _collectibleUI.SetUI(2);
                    image.sprite = images[1];
                    break;
                }
            case 2:
                {
                    _scoreTxt.text = $"None";
                    _collectibleUI.UnSetUI();
                    image.sprite = images[2];
                    break;
                }
        }
    }

    void StageStartFade(int index)
    {
        stageIndex = index;
        DG.Tweening.Sequence s = DOTween.Sequence();
        s.Append(fadein.DOFade(1f, 0.3f));
        s.AppendCallback(LoadStage);
    }

    void LoadStage()
    {
        SceneManager.LoadScene(stageIndex);
    }
}