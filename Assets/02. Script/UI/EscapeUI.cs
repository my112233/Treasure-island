using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class EscapeUI : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] private RectTransform timerText;
    [SerializeField] private RectTransform intruderText;
    [Header("Warnings")]
    [SerializeField] private Transform warningBarUp;
    [SerializeField] private Transform warningBarDown;
    [Header("EnterPos")]
    [SerializeField] private Vector2 timerEnterPos;
    [SerializeField] private float warningBarUpEnterPos;
    [SerializeField] private float warningBarDownEnterPos;
    [SerializeField] private float intruderEnterPos;
    [Header("ExitPos")]
    [SerializeField] private float warningBarUpExitPos;
    [SerializeField] private float warningBarDownExitPos;
    [SerializeField] private float intruderExitPos;
    [Header("Other")]
    [SerializeField] private float warningLogoSpeed;
    [SerializeField] private Volume volume;
    [SerializeField] private Portal portal;

    private StageManager stageManager;
    private TextMeshProUGUI timerTextMesh;
    private Vignette vignette;
    private bool _isEscape = false;
    private bool _isWarning = false;
    private bool _isClear;

    private void Start()
    {
        warningBarUp.gameObject.SetActive(false);
        warningBarDown.gameObject.SetActive(false);
        stageManager = StageManager.Instance;
        stageManager.OnEscapeStart += Play;
        timerTextMesh = timerText.GetComponent<TextMeshProUGUI>();
        volume.profile.TryGet(out vignette);
        vignette.intensity.value = 0;
        portal.OnStageClear += Clear;
    }

    private void Update()
    {
        if (_isEscape == false) return;
        UpdateTimer();

        if (_isWarning == false) return;
        warningBarUp.transform.position += new Vector3(-warningLogoSpeed, 0, 0);
        warningBarDown.transform.position += new Vector3(warningLogoSpeed, 0, 0);
    }

    private void OnDisable()
    {
        stageManager.OnEscapeStart -= Play;
        portal.OnStageClear -= Clear;
    }

    void Play()
    {
        _isEscape = true;
        _isWarning = true;
        Sequence sequence = DOTween.Sequence();
        SetWarningBar(true);
        sequence.Append(timerText.DOAnchorPos(timerEnterPos, 0.5f));
        sequence.Join(warningBarUp.DOLocalMoveY(warningBarUpEnterPos, 0.5f));
        sequence.Join(warningBarDown.DOLocalMoveY(warningBarDownEnterPos, 0.5f));
        sequence.Join(intruderText.DOAnchorPosY(intruderEnterPos, 0.5f));
        sequence.JoinCallback(FadeStart);

        sequence.AppendInterval(2f);

        sequence.Append(warningBarDown.DOLocalMoveY(warningBarDownExitPos, 0.5f));
        sequence.Join(warningBarUp.DOLocalMoveY(warningBarUpExitPos, 0.5f));
        sequence.Join(intruderText.DOAnchorPosY(intruderExitPos, 0.5f));
        
        sequence.AppendInterval(1f);
        sequence.AppendCallback(SetWarningBarFalse);
    }

    void UpdateTimer()
    {
        if (_isClear == true) return;
        int totalSeconds = (int)stageManager.EscapeTime;
        if (totalSeconds <= 0)
        {
            timerTextMesh.text = $"TIME UP";
            return;
        }

        int minute = totalSeconds / 60;
        int second = totalSeconds % 60;

        timerTextMesh.text = $"{minute} : {second:D2}";
    }

    void SetWarningBarFalse()
    {
        SetWarningBar(false);
        _isWarning = false;
    }

    void SetWarningBar(bool value)
    {
        warningBarUp.gameObject.SetActive(value);
        warningBarDown.gameObject.SetActive(value);
    }

    void FadeStart()
    {
        StartCoroutine(Fade());
    }

    private IEnumerator Fade()
    {
        float fading = 0f;
        float targetIntensity = 0.5f;
        float duration = 0.5f;

        while (fading < targetIntensity)
        {
            fading += Time.deltaTime / duration * targetIntensity;
            vignette.intensity.value = Mathf.Min(fading, targetIntensity);
            yield return null;
        }
        yield return new WaitForSeconds(0.3f);
        while (fading > 0)
        {
            fading -= Time.deltaTime / duration * targetIntensity;
            vignette.intensity.value = Mathf.Max(fading, 0f);
            yield return null;
        }
        yield return new WaitForSeconds(0.5f);
        while (fading < targetIntensity)
        {
            fading += Time.deltaTime / duration * targetIntensity;
            vignette.intensity.value = Mathf.Min(fading, targetIntensity);
            yield return null;
        }
        yield return new WaitForSeconds(0.3f);
        while (fading > 0)
        {
            fading -= Time.deltaTime / duration * targetIntensity;
            vignette.intensity.value = Mathf.Max(fading, 0f);
            yield return null;
        }
    }

    void Clear()
    {
        _isClear = true;
        timerTextMesh.text = "IM SAD";
    }
}
