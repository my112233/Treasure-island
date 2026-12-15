using _02._Script.CoreSystem.Events;
using _02._Script.ObjectPooling;
using _02._Script.Player;
using GGMLib.EventChannelSystem;
using UnityEngine;

public class ElecBall : AbstractMonoPoolable, IPoolableBullet
{
    [SerializeField] private float _speed;
    [SerializeField] private GameEventChannelSO transformChannel;
    [Header("DeadEffect")]
    [SerializeField] private PoolItemSO elecBallDeadEffect;
    [SerializeField] private GameEventChannelSO createChennel;
    private Rigidbody2D _rigid;

    private void Awake()
    {
        _rigid = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        _rigid.linearVelocity = transform.right * _speed;
    }

    public void Show(Vector3 position, float angle, bool isFlip)
    {
        transform.position = position;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out PlayerController player))
        {
            player.Transformations();
            PlayerTransform evt = TransformEvent.OnTransformation.
                InitData(player.transform.position, TransformType.GHOST);
            transformChannel.RaiseEvent(evt);
            OnEffectEndEvent();
        }
        else
        {
            if (collision.TryGetComponent<PlatformEffector2D>(out PlatformEffector2D platform)) return;
            ShowPoolingEffect evt = CreateEvent.ShowPoolingEffect.InitData(
                elecBallDeadEffect, transform.position, transform.rotation);
            createChennel.RaiseEvent(evt);
            OnEffectEndEvent();
        }
    }
}
