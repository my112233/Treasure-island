using DG.Tweening;
using GGMLib.EventChannelSystem;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StageClearUI : MonoBehaviour
{
    [SerializeField] private GameEventChannelSO uiChannel;
    [Header("UI")]
    [SerializeField] private CanvasGroup ClearfadeIn;
    [SerializeField] private RectTransform clearTxt;
    [SerializeField] private RectTransform scoreTxtRectTrm;
    [SerializeField] private RectTransform bestScoreTxtRectTrm;
    [SerializeField] private CanvasGroup fadein;
    [Header("EnterPos")]
    [SerializeField] private Vector2 _clearTxtEnterPos;
    [SerializeField] private Vector2 _scoreTxtEnterPos;
    [SerializeField] private Vector2 _bestScoreTxtEnterPos;
    private TextMeshProUGUI _scoreTxt;
    private TextMeshProUGUI _bestScoreTxt;

    private void Awake()
    {
        uiChannel.AddListener<StageClearUIPlay>(Play);
    }

    private void Start()
    {
        _scoreTxt = scoreTxtRectTrm.GetComponent<TextMeshProUGUI>();
        _bestScoreTxt = bestScoreTxtRectTrm.GetComponent<TextMeshProUGUI>();
    }

    private void OnDestroy()
    {
        uiChannel.RemoveListener<StageClearUIPlay>(Play);
    }

    private void Play(StageClearUIPlay _)
    {
        int score = ScoreManager.Instance.GetCurrentScore();
        int stageIndex = StageManager.Instance.StageId;
        _scoreTxt.text = $"Score: {score}";
        if (score > PlayerPrefs.GetInt($"{stageIndex}BestScore", 0))
        {
            _bestScoreTxt.text = $"BestScore: {score}\n(½Å±â·Ï!)";
            PlayerPrefs.SetInt($"{stageIndex}BestScore", score);
        }
        else
        {
            _bestScoreTxt.text = $"BestScore: {PlayerPrefs.GetInt($"{stageIndex}BestScore")}";
        }
        Sequence sequence = DOTween.Sequence();
        sequence.Append(ClearfadeIn.DOFade(0.6f, 0.5f));
        sequence.Append(clearTxt.DOAnchorPos(_clearTxtEnterPos, 0.7f));
        sequence.Append(scoreTxtRectTrm.DOAnchorPos(_scoreTxtEnterPos, 0.7f));
        sequence.Append(bestScoreTxtRectTrm.DOAnchorPos(_bestScoreTxtEnterPos, 0.7f));
        sequence.AppendInterval(1f);
        sequence.Append(fadein.DOFade(1f, 0.5f));
        sequence.AppendCallback(SceneChange);
    }

    void SceneChange()
    {
        SceneManager.LoadScene(0);
    }
}
