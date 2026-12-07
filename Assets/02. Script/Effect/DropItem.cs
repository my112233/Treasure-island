using _02._Script.CoreSystem.Events;
using _02._Script.ObjectPooling;
using _02._Script.Player;
using GGMLib.EventChannelSystem;
using System.Collections;
using UnityEngine;

public class DropItem : AbstractMonoPoolable, IPoolableEffect
{
    [SerializeField] private float canCollectTime;
    [SerializeField] private float speed;
    [SerializeField] private Collider2D groundCol;
    [SerializeField] private PoolItemSO coinCollectEffect;
    [SerializeField] private GameEventChannelSO createChannel;
    [SerializeField] private int addScoreValue;
    private bool isCanCollect = false;
    private Transform playerTrm;
    private Rigidbody2D _rigid;
    private Vector2 moveDir;

    private void Awake()
    {
        _rigid = GetComponent<Rigidbody2D>();
    }

    public void Show(Vector3 position, Quaternion rotation)
    {
        transform.position = position;
        transform.rotation = rotation;
        groundCol.enabled = true;
        playerTrm = GameManager.Instance.PlayerTrm;
        GameManager.Instance.MapSystem.OnMapChanged += GetItem;
        StartCoroutine(CanCollectCoroutine());
    }

    private void Update()
    {
        if (!isCanCollect) return;

        moveDir = (playerTrm.position - transform.position).normalized;
    }

    private void FixedUpdate()
    {
        if (!isCanCollect) return;

        _rigid.linearVelocity = moveDir * speed;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (isCanCollect == false) return;
        if ((collision.TryGetComponent<PlayerController>(out PlayerController player) 
            || collision.TryGetComponent<ITransformation>(out ITransformation transform)) && isCanCollect == true)
        {
            ShowPoolingEffect evt = CreateEvent.ShowPoolingEffect.InitData(
                coinCollectEffect, gameObject.transform.position, gameObject.transform.rotation);
            createChannel.RaiseEvent(evt);
            SFXManager.Instance.SFXPlay(SFXTypes.CoinGet);
            GetItem();
            return;
        }
    }

    void GetItem(Transform trm = null)
    {
        if (gameObject.activeSelf == false) return;
        ScoreManager.Instance.AddScore(addScoreValue);
        isCanCollect = false;
        OnEffectEndEvent();
        GameManager.Instance.MapSystem.OnMapChanged -= GetItem;
        gameObject.SetActive(false);
    }

    IEnumerator CanCollectCoroutine()
    {
        yield return new WaitForSeconds(canCollectTime);
        groundCol.enabled = false;
        isCanCollect = true;
    }
}
