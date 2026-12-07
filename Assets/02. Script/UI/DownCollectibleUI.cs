using DG.Tweening;
using GGMLib.EventChannelSystem;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DownCollectibleUI : MonoBehaviour
{
    [SerializeField] private Image[] images;
    [Header("Enter/ExitPos")]
    [SerializeField] private float enterPos;
    [SerializeField] private float exitPos;
    [Header("Channel")]
    [SerializeField] private GameEventChannelSO channel;
    private RectTransform rectTransform;
    private Coroutine _closeRoutine;
    private int stageNum => StageManager.Instance.StageId;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void Start()
    {
        int saved = GetMask();
        for (int i = 0; i < images.Length; i++)
            images[i].color = (saved & ToMask(i + 1)) != 0 ? new Color(1,1,1,0.5f) : Color.black;

        channel.AddListener<CollectiblesUI>(Show);
    }

    private void OnDestroy()
    {
        channel.RemoveListener<CollectiblesUI>(Show);
    }

    void Show(CollectiblesUI evt)
    {
        images[evt.CollectiblesNum - 1].color = Color.white;

        int mask = GetMask() | ToMask(evt.CollectiblesNum);
        PlayerPrefs.SetInt($"{stageNum}Collectible", mask);
        PlayerPrefs.Save();

        rectTransform.DOKill();
        rectTransform.DOAnchorPosY(enterPos, 0.3f);

        if (_closeRoutine != null) StopCoroutine(_closeRoutine);
        _closeRoutine = StartCoroutine(Close());
    }

    int GetMask()
    {
        return PlayerPrefs.GetInt($"{stageNum}Collectible", 0);
    }

    private int ToMask(int number)
    {
        return 1 << (4 - number);
    }

    IEnumerator Close()
    {
        yield return new WaitForSeconds(2.3f);
        rectTransform.DOAnchorPosY(exitPos, 0.3f);
    }
}
