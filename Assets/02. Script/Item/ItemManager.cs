using System.Collections.Generic;
using System;
using UnityEngine;
using _02._Script.ObjectPooling;
using GGMLib.EventChannelSystem;
using _02._Script.CoreSystem.Events;

public class ItemManager : MonoBehaviour
{
    [SerializeField] private List<ScoreItem> items = new List<ScoreItem>();
    [SerializeField] private bool autoCollectOnSave = true;
    [Header("Effect")]
    [SerializeField] private PoolItemSO coinCollectEffect;
    [SerializeField] private PoolItemSO coinCollectEffectBig;
    [SerializeField] private GameEventChannelSO createChennel;


    public int TotalScore { get; private set; }
    public int CollectedCount { get; private set; }
    public int ItemCount => items.Count;
    public bool AutoCollectOnSave => autoCollectOnSave;
    public event Action OnAllItemsCollected;

    private void Awake()
    {
        foreach (var item in items)
        {
            if (item != null) item.Bind(this);
        }
    }

    public void OnItemCollected(ScoreItem item)
    {
        ScoreManager.Instance.AddScore(item.Score);

        if (item.Score >= 100)
        {
            ShowPoolingEffect evt = CreateEvent.ShowPoolingEffect.InitData(
                        coinCollectEffectBig, item.transform.position, item.transform.rotation);
            createChennel.RaiseEvent(evt);
        }
        else
        {
            ShowPoolingEffect evt = CreateEvent.ShowPoolingEffect.InitData(
                        coinCollectEffect, item.transform.position, item.transform.rotation);
            createChennel.RaiseEvent(evt);
        }

        item.gameObject.SetActive(false);

        if (CollectedCount >= items.Count)
            OnAllItemsCollected?.Invoke();
    }

#if UNITY_EDITOR
    public void Editor_SetItems(List<ScoreItem> newItems)
    {
        items = newItems;
    }

    public IReadOnlyList<ScoreItem> Editor_Items => items;
#endif
}
