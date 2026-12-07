using DG.Tweening;
using TMPro;
using UnityEngine;

public class SpeakBubble : MonoBehaviour
{
    [SerializeField] private RectTransform speakBubble;
    [SerializeField] private TextMeshProUGUI speakText;
    [SerializeField] private float enterPos;
    [SerializeField] private float exitPos;

    private Tween _tween;

    private void Start()
    {
        speakBubble.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        _tween?.Kill();
    }

    public void Show(string msg)
    {
        _tween?.Kill();

        speakBubble.gameObject.SetActive(true);
        speakText.text = msg;
        _tween = speakBubble.DOAnchorPosY(enterPos, 0.3f);
    }

    public void Close()
    {
        _tween?.Kill();

        _tween = speakBubble.DOAnchorPosY(exitPos, 0.3f)
            .OnComplete(() => speakBubble.gameObject.SetActive(false));
    }
}
