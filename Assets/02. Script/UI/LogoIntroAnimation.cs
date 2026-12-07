using System;
using DG.Tweening;
using GGMLib.EventChannelSystem;
using UnityEngine;

public class LogoIntroAnimation : MonoBehaviour
{
    [SerializeField] private CanvasGroup fadein;
    [SerializeField] private CanvasGroup panel;
    [SerializeField] private RectTransform topLogo;
    [SerializeField] private RectTransform backLogo;
    [SerializeField] private RectTransform middleLogo;
    [SerializeField] private RectTransform frontLogo;
    [SerializeField] private RectTransform text;

    [SerializeField] private float fadeDuration = 0.4f;
    [SerializeField] private float moveDuration = 0.5f;
    [SerializeField] private float holdDuration = 1.5f;
    [SerializeField] private float exitDuration = 0.4f;
    [SerializeField] private Ease enterEase = Ease.OutBack;
    [SerializeField] private Ease exitEase = Ease.InBack;

    [SerializeField] private Vector2 topLogoExitPos;
    [SerializeField] private Vector2 backLogoExitPos;
    [SerializeField] private Vector2 middleLogoExitPos;
    [SerializeField] private Vector2 frontLogoExitPos;
    [SerializeField] private Vector2 textExitPos;
    [Header("Channel")]
    [SerializeField] private GameEventChannelSO uiChannel;

    private Vector2 topLogoStartPos;
    private Vector2 backLogoStartPos;
    private Vector2 middleLogoStartPos;
    private Vector2 frontLogoStartPos;
    private Vector2 textStartPos;

    private bool initialized;
    private DG.Tweening.Sequence sequence;

    private void Awake()
    {
        Initialize();
    }

    private void Start()
    {
        fadein.alpha = 1f;
        Play();
    }

    private void Initialize()
    {
        if (initialized) return;

        topLogoStartPos = topLogo.anchoredPosition;
        backLogoStartPos = backLogo.anchoredPosition;
        middleLogoStartPos = middleLogo.anchoredPosition;
        frontLogoStartPos = frontLogo.anchoredPosition;
        textStartPos = text.anchoredPosition;

        initialized = true;
    }

    private void ResetState()
    {
        topLogo.anchoredPosition = topLogoStartPos;
        backLogo.anchoredPosition = backLogoStartPos;
        middleLogo.anchoredPosition = middleLogoStartPos;
        frontLogo.anchoredPosition = frontLogoStartPos;
        text.anchoredPosition = textStartPos;

        panel.alpha = 0f;
        panel.gameObject.SetActive(true);
    }

    public void Play(Action onComplete = null)
    {
        Initialize();

        sequence?.Kill();
        ResetState();

        sequence = DOTween.Sequence();

        sequence.Append(fadein.DOFade(0f, 0.5f));

        sequence.Append(panel.DOFade(1f, fadeDuration));

        sequence.Append(backLogo.DOAnchorPos(Vector2.zero, moveDuration).SetEase(enterEase));

        sequence.Append(middleLogo.DOAnchorPos(Vector2.zero, moveDuration).SetEase(enterEase));
        sequence.Join(topLogo.DOAnchorPos(Vector2.zero, moveDuration).SetEase(enterEase));

        sequence.Append(frontLogo.DOAnchorPos(Vector2.zero, moveDuration).SetEase(enterEase));
        sequence.Join(text.DOAnchorPos(new Vector2(-847f, 356), moveDuration).SetEase(enterEase));

        sequence.AppendInterval(holdDuration);

        sequence.Append(topLogo.DOAnchorPos(topLogoExitPos, exitDuration).SetEase(exitEase));
        sequence.Join(backLogo.DOAnchorPos(backLogoExitPos, exitDuration).SetEase(exitEase));
        sequence.Join(middleLogo.DOAnchorPos(middleLogoExitPos, exitDuration).SetEase(exitEase));
        sequence.Join(frontLogo.DOAnchorPos(frontLogoExitPos, exitDuration).SetEase(exitEase));
        sequence.Join(text.DOAnchorPos(textExitPos, exitDuration).SetEase(exitEase));
        sequence.Join(panel.DOFade(0f, exitDuration));

        sequence.OnComplete(End);
        sequence.SetLink(gameObject);
    }

    void End()
    {
        StageStartLogoEnd evt = new StageStartLogoEnd();
        uiChannel.RaiseEvent(evt);
    }

    private void OnDestroy()
    {
        sequence?.Kill();
    }
}