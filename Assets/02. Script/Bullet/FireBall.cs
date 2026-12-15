using _02._Script.CoreSystem.Events;
using _02._Script.ObjectPooling;
using _02._Script.Player;
using GGMLib.EventChannelSystem;
using UnityEngine;

public class FireBall : AbstractMonoPoolable, IPoolableBullet
{
    [SerializeField] private float _speed;
    [SerializeField] private GameEventChannelSO transformChannel;
    //[Header("DeadEffect")]
    //[SerializeField] private PoolItemSO elecBallDeadEffect;
    //[SerializeField] private GameEventChannelSO createChennel;
    private Rigidbody2D _rigid;

    private void Awake()
    {
        _rigid = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        _rigid.linearVelocityX = transform.right.x * _speed;
    }

    public void Show(Vector3 position, float angle, bool isFlip)
    {
        transform.position = position;
        transform.rotation = Quaternion.Euler(0, isFlip == true ? 180 : 0, angle);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out PlayerController player))
        {
            player.Transformations();
            PlayerTransform evt = TransformEvent.OnTransformation.
                InitData(player.transform.position, TransformType.FIRE);
            transformChannel.RaiseEvent(evt);
            OnEffectEndEvent();
        }
        else
        {
            if (collision.TryGetComponent<PlatformEffector2D>(out PlatformEffector2D platform)) return;
            //ShowPoolingEffect evt = CreateEvent.ShowPoolingEffect.InitData(
            //    elecBallDeadEffect, transform.position, transform.rotation);
            //createChennel.RaiseEvent(evt);
            OnEffectEndEvent();
        }
    }
}
