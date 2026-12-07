using _02._Script.Player;
using GGMLib.EventChannelSystem;
using UnityEngine;

public class ScoreItem : MonoBehaviour
{
    [SerializeField] private int score = 10;
    [SerializeField] private ItemType itemType = ItemType.Default;
    [SerializeField] private int diamondNum;
    [SerializeField] private GameEventChannelSO uiChannel;

    public int Score => score;

    private ItemManager _manager;

    public void Bind(ItemManager manager) => _manager = manager;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<PlayerController>(out PlayerController player))
        {
            Collect();
        }

        if (collision.TryGetComponent<ITransformation>(out ITransformation transform))
        {
            Collect();
        }
    }

    private void Collect()
    {
        if (_manager == null)
        {
            Debug.LogWarning($"[{name}] ItemManager에 등록되지 않은 아이템입니다. 매니저에서 수집 버튼을 눌러주세요.", this);
            return;
        }
        _manager.OnItemCollected(this);
        if (itemType == ItemType.Diamond)
        {
            CollectiblesUI evt = UIEvent.OnCollectiblesUI.InitData(diamondNum);
            uiChannel.RaiseEvent(evt);
        }
        SFXManager.Instance.SFXPlay(SFXTypes.CoinGet);
    }

    public enum ItemType
    {
        Default,
        Diamond
    }
}
