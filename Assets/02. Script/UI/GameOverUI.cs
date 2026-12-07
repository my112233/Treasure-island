using DG.Tweening;
using GGMLib.EventChannelSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameEventChannelSO uiChannel;
    [SerializeField] private CanvasGroup GameOverfadeIn;
    [SerializeField] private RectTransform gameoverTxt;
    [SerializeField] private CanvasGroup fadein;

    private void Awake()
    {
        uiChannel.AddListener<GameOverUIPlay>(Play);
    }

    private void OnDestroy()
    {
        uiChannel.RemoveListener<GameOverUIPlay>(Play);
    }

    private void Play(GameOverUIPlay _)
    {
        Sequence sequence = DOTween.Sequence();
        sequence.AppendInterval(1f);
        sequence.Append(GameOverfadeIn.DOFade(0.6f, 0.5f));
        sequence.Append(gameoverTxt.DOAnchorPosY(0, .07f));
        sequence.AppendInterval(1f);
        sequence.Append(fadein.DOFade(1f, 0.5f));
        sequence.AppendCallback(SceneChange);
    }

    void SceneChange()
    {
        SceneManager.LoadScene(0);
    }
}
