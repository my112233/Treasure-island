using _02._Script.AgentModule;
using _02._Script.AgentModule.Render;
using _02._Script.CoreSystem.Events;
using _02._Script.Enemy.Behaiviour_Graph;
using _02._Script.ObjectPooling;
using GGMLib.EventChannelSystem;
using Unity.Behavior;
using UnityEngine;

namespace _02._Script.Enemy
{
    public abstract class AbstractEnemy : Agent, ICatchable, IKillable
    {
        [SerializeField] private PoolItemSO dropCoin;
        [SerializeField] protected GameEventChannelSO createChannel;
        [field:SerializeField] public bool IsThrowAction { get; private set; }
        [field: SerializeField] public ThrowActionSO ThrowActionSO { get; private set; }
        public BehaviorGraphAgent BtAgent { get; private set; }
        public AgentRenderer AgentRenderer { get; private set; }
        public StateChannel StateChannel { get; private set; }

        public bool IsCatched { get; private set; } = false;
        public bool IsThrowing { get; private set; } = false;
        public bool IsDead { get; private set; } = false;

        protected Rigidbody2D _rigid;
        protected Vector2 deadThrowDir;
        protected Collider2D _collider;
        protected SpriteRenderer _renderer;
        private int _defaultLayer;
        private int _defaultSortingOrder;
        private RigidbodyType2D _defaultBodyType;
        private float _defaultGravityScale;
        private RigidbodyInterpolation2D _defaultInterpolation;

        public event System.Action OnDead;

        protected override void InitializeComponents()
        {
            base.InitializeComponents();
            AgentRenderer = GetModule<AgentRenderer>();
            BtAgent = GetComponent<BehaviorGraphAgent>();

            _rigid = GetComponent<Rigidbody2D>();
            _collider = GetComponent<Collider2D>();
            _renderer = GetComponentInChildren<SpriteRenderer>();

            _defaultLayer = gameObject.layer;
            _defaultSortingOrder = _renderer.sortingOrder;
            _defaultBodyType = _rigid.bodyType;
            _defaultGravityScale = _rigid.gravityScale;
            _defaultInterpolation = _rigid.interpolation;
        }

        protected virtual void Start()
        {
            if (!GetVariable<StateChannel>(BtVars.StateChannel, out var channelVariable))
            {
                Debug.LogError($"BTAgent에 상태채널이 없습니다. : {gameObject}"); return;
            }
            
            StateChannel = channelVariable.Value;
            SetVariableValue(BtVars.Enemy, this);
        }

        #region BT helpers

        public void SetVariableValue<T>(string variableName, T value)
        {
            Debug.Assert(!string.IsNullOrEmpty(variableName), "변수 이름은 null일 수 없습니다.");

            if (BtAgent.GetVariable<T>(variableName, out BlackboardVariable<T> variable))
            {
                variable.Value = value;
            }
            else
            {
                Debug.LogError($"Var : {variableName} 을 찾을 수 없습니다.");
            }
        }

        public bool GetVariable<T>(string variableName, out BlackboardVariable<T> variable)
        {
            Debug.Assert(!string.IsNullOrEmpty(variableName), "변수 이름은 null일 수 없습니다.");
            return BtAgent.GetVariable<T>(variableName, out variable);
        }

        #endregion

        public virtual void ChangeCatchState(Transform catchedEnemyTrm)
        {
            if (BtAgent.GetVariable(BtVars.ChangeCatchChannel, out BlackboardVariable<ChangeCatch> ch))
                ch.Value.SendEventMessage();
            _renderer.sortingOrder = 3;
            transform.SetParent(catchedEnemyTrm);
        }

        public virtual void ChangeThrowState()
        {
            if (BtAgent.GetVariable(BtVars.ChangeThrowChannel, out BlackboardVariable<ChangeThrow> ch))
                ch.Value.SendEventMessage();
            gameObject.layer = 8;
            transform.SetParent(null);
        }

        public virtual void Catch()
        {
            _rigid.linearVelocity = Vector2.zero;
            _rigid.angularVelocity = 0f;
            _rigid.bodyType = RigidbodyType2D.Kinematic;
            _rigid.interpolation = RigidbodyInterpolation2D.None;
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.Euler(0,0,0);
            IsCatched = true;
        }

        public virtual void Throw()
        {
            _rigid.bodyType = RigidbodyType2D.Dynamic;
            _rigid.gravityScale = 1f;
            IsCatched = false;
            IsThrowing = true;
        }

        public void ChangeDeath(Vector2 dir)
        {
            if (BtAgent.GetVariable(BtVars.CHangeDeathChannel, out BlackboardVariable<ChangeDeath> ch))
                ch.Value.SendEventMessage();
            _rigid.bodyType = RigidbodyType2D.Dynamic;
            _rigid.gravityScale = 1f;
            transform.SetParent(null);
            deadThrowDir = dir;
        }

        public virtual void Death()
        {
            IsDead = true;
            _collider.enabled = false;
            EnemyDropCoin evt = CreateEvent.EnemyDropCoin.InitData(
                    dropCoin, transform.position, transform.rotation);
            createChannel.RaiseEvent(evt);
            _rigid.linearVelocity = Vector2.zero;
            _rigid.angularVelocity = 0f;
            _rigid.gravityScale = 1f;
            if (deadThrowDir == Vector2.up)
            {
                _rigid.AddForceY(5, ForceMode2D.Impulse);
            }
            else
            {
                Vector2 dir = deadThrowDir.normalized;
                dir.y = Mathf.Max(dir.y, 0f) + 0.5f;
                dir.Normalize();

                _rigid.AddForce(dir * 10f * _rigid.mass, ForceMode2D.Impulse);
                _rigid.AddTorque(-Mathf.Sign(dir.x) * 5f, ForceMode2D.Impulse);
            }
            OnDead?.Invoke();
        }

        public virtual void Respawn(Transform spawnTrm)
        {
            if (BtAgent.GetVariable(BtVars.ChangeRespawnChannel, out BlackboardVariable<ChangeRespawn> ch))
                ch.Value.SendEventMessage();
            IsDead = false;
            IsCatched = false;
            IsThrowing = false;
            deadThrowDir = Vector2.zero;

            transform.SetParent(null);
            transform.rotation = Quaternion.identity;

            _rigid.bodyType = _defaultBodyType;
            _rigid.gravityScale = _defaultGravityScale;
            _rigid.interpolation = _defaultInterpolation;
            _rigid.linearVelocity = Vector2.zero;
            _rigid.angularVelocity = 0f;

            _collider.enabled = true;
            _renderer.sortingOrder = _defaultSortingOrder;
            gameObject.layer = _defaultLayer;
            transform.position = spawnTrm.position;
            _rigid.AddForceY(4, ForceMode2D.Impulse);
        }

        protected void SetIsThrowing(bool value)
        {
            IsThrowing = value;
        }
    }
}