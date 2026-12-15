using _02._Script.CoreSystem.Events;
using _02._Script.Effect;
using _02._Script.ObjectPooling;
using GGMLib.EventChannelSystem;
using UnityEngine;

namespace _02._Script.CoreSystem
{
    public class CreateManager : MonoBehaviour
    {
        [SerializeField] private float minYPower;
        [SerializeField] private float maxYPower;
        [SerializeField] private float minXPower;
        [SerializeField] private float maxXPower;
        [SerializeField] private GameEventChannelSO createChannel;
        [SerializeField] private PoolManagerSO poolManager;

        private void Awake()
        {
            createChannel.AddListener<ShowPoolingEffect>(HandleShowPoolingGameObject);
            createChannel.AddListener<EnemyDropCoin>(HandleEnemyDropCoin);
            createChannel.AddListener<PoolableBullet>(HandlePopPoolableBullet);
        }
        
        private void OnDestroy()
        {
            createChannel.RemoveListener<ShowPoolingEffect>(HandleShowPoolingGameObject);
            createChannel.RemoveListener<EnemyDropCoin>(HandleEnemyDropCoin);
            createChannel.RemoveListener<PoolableBullet>(HandlePopPoolableBullet);
        }
        
        private void HandleShowPoolingGameObject(ShowPoolingEffect evt)
        {
            IPoolableEffect effect = poolManager.Pop<IPoolableEffect>(evt.ItemData);
            effect.onEffectEnd += HandleEffectEnd;
            
            if (evt.SourceRenderer != null && effect is ISpriteCopyEffect spriteCopyEffect)
                spriteCopyEffect.CopySpriteFrom(evt.SourceRenderer);
            
            effect.Show(evt.Position, evt.Rotation);
        }

        private void HandleEnemyDropCoin(EnemyDropCoin evt)
        {
            for (int i = 0; i < 5; i++)
            {
                AbstractMonoPoolable coin = poolManager.Pop<AbstractMonoPoolable>(evt.ItemData);
                IPoolableEffect item = coin.GetComponent<IPoolableEffect>();
                item.onEffectEnd += HandleEffectEnd;
                Rigidbody2D rigid = coin.GetComponent<Rigidbody2D>();
                float xPower = UnityEngine.Random.Range(minXPower, maxXPower);
                float yPower = UnityEngine.Random.Range(minYPower, maxYPower);
                Vector2 ForceDir = new Vector2(xPower, yPower);
                coin.gameObject.transform.SetParent(null);
                rigid.AddForce(ForceDir, ForceMode2D.Impulse);

                item.Show(evt.Position, evt.Rotation);
            }
        }

        private void HandlePopPoolableBullet(PoolableBullet evt)
        {
            IPoolableBullet bullet = poolManager.Pop<IPoolableBullet>(evt.ItemData);
            bullet.onEffectEnd += HandleEffectEnd;
  
            bullet.Show(evt.Position, evt.Angle, evt.IsFlip);
        }

        private void HandleEffectEnd(IPoolable effect)
        {
            effect.onEffectEnd -= HandleEffectEnd;
            poolManager.Push(effect);
        }
    }
}
