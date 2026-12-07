using System;
using System.Collections;
using _02._Script.AgentModule;
using _02._Script.AgentModule.ModuleSystem;
using _02._Script.Enemy;
using UnityEngine;

namespace _02._Script.Player
{
    public interface IGrabModule
    {
        public void Grab();
        public void Throw();
        public void EndGrabing();
        public void StopGrabing();
        public bool IsCatched { get;}
        public bool IsGrabbing { get; }
        public ICatchable CatchedEnemy { get; }

        public event Action onEndGrab;
        public event Action OnSpinJump;
        public event Action OnStopGrab;
    }

    public class PlayerGrabModule : MonoBehaviour, IModule, IGrabModule
    {
        [SerializeField] private Transform catchedEnemyTrm;
        [SerializeField] private float grabSpeed;
        [SerializeField] private float groundGrabSpeed;
        [SerializeField] private float grabDuration = 0.6f;
        [SerializeField] private Transform grabPoint;
        [SerializeField] private Vector2 grabBoxSize;
        [SerializeField] private Transform grabPointToBlock;
        [SerializeField] private Vector2 grabBoxSizeToBlock;
        [SerializeField] private LayerMask enemyLayer;
        [SerializeField] private LayerMask groundLayer;
        private Coroutine _grabRoutine;
        private ModuleOwner _owner;
        private Rigidbody2D _rigid;
        private AgentTrigger _trigger;
        private IRunModule runModule;
        private IGroundChecker _groundChecker;
        public ICatchable CatchedEnemy { get; private set; }
        private CanBreakBlock _throwingBlock;
        private bool isThrowBlock = false;
        private bool _isGround => _groundChecker.IsGrounded;

        public event Action onEndGrab;
        public event Action OnSpinJump;
        public event Action OnStopGrab;
        public bool IsCatched { get; private set; }
        public bool IsGrabbing => _grabRoutine != null;
        
        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            _rigid = _owner.GetComponent<Rigidbody2D>();
            runModule = _owner.GetModule<IRunModule>();
            _trigger = _owner.GetModule<AgentTrigger>();
            _groundChecker = _owner.GetModule<IGroundChecker>();
        }

        public void Grab()
        {
            if (IsGrabbing || IsCatched) return;
            isThrowBlock = false;
            if (_isGround == false)
                _grabRoutine = StartCoroutine(AirGrabCoroutine());
            else
                _grabRoutine = StartCoroutine(GroundGrabCoroutine());
        }

        public void Throw()
        {
            if (!IsCatched || CatchedEnemy == null) return;

            SFXManager.Instance.SFXPlay(SFXTypes.Hit);
            CatchedEnemy.ChangeThrowState();
            CatchedEnemy = null;
            IsCatched = false;
        }

        public void EndGrabing()
        {
            if (!IsCatched || CatchedEnemy == null) return;

            CatchedEnemy = null;
            IsCatched = false;
        }

        private IEnumerator AirGrabCoroutine()
        {
            var wait = new WaitForFixedUpdate();
            float timer = 0f;
            float dir = _owner.transform.right.x;

            _rigid.AddForceX(dir * grabSpeed, ForceMode2D.Impulse);
            while (timer < grabDuration)
            {
                if (TryCatch())
                    break;

                yield return wait;
                timer += Time.fixedDeltaTime;
            }

            if (!isThrowBlock)
            {
                EndGrab();
            }
        }

        private IEnumerator GroundGrabCoroutine()
        {
            var wait = new WaitForFixedUpdate();
            float timer = 0f;
            float dir = _owner.transform.right.x;

            while (timer < grabDuration)
            {
                _rigid.linearVelocityX = groundGrabSpeed * _owner.transform.right.x;

                if (TryCatch())
                    break;

                yield return wait;
                timer += Time.fixedDeltaTime;
            }

            if (!isThrowBlock)
            {
                EndGrab();
            }
        }

        private bool TryCatch()
        {
            Collider2D col = Physics2D.OverlapBox(grabPoint.position, grabBoxSize, 0f, enemyLayer);
            if (col != null && col.TryGetComponent(out ICatchable catchable) && catchable.IsThrowing == false)
            {
                CatchedEnemy = catchable;
                CatchedEnemy.ChangeCatchState(catchedEnemyTrm);
                IsCatched = true;
                return true;
            }

            Collider2D[] blocks = Physics2D.OverlapBoxAll(grabPointToBlock.position, grabBoxSizeToBlock, 0f, groundLayer);
            if (blocks.Length == 0) return false;
            foreach (Collider2D block in blocks)
            {
                if (block.TryGetComponent(out CanBreakBlock canBreakBlock))
                {
                    _throwingBlock = canBreakBlock;
                    isThrowBlock = true;
                    _trigger.OnThrowEnemy += ThrowBlock;
                    runModule.BackJump("Throw", false);
                    return true;
                }
            }
            foreach (Collider2D block in blocks)
            {
                if (block.TryGetComponent(out PlatformEffector2D platform))
                    continue;

                OnSpinJump?.Invoke();
                return true;
            }
            return false;
        }

        private void EndGrab()
        {
            _trigger.OnAnimationEnd -= EndGrab;
            _grabRoutine = null;
            onEndGrab?.Invoke();
        }

        void ThrowBlock()
        {
            if (!isThrowBlock) return;
            SFXManager.Instance.SFXPlay(SFXTypes.Hit);
            _trigger.OnThrowEnemy -= ThrowBlock;
            _throwingBlock.ThrowBlock(_owner.transform.right.x);
            _throwingBlock = null;
            isThrowBlock = false;
            _trigger.OnAnimationEnd += EndGrab;
        }
        
        private void OnDrawGizmos()
        {
            if (grabPoint == null) return;
            Gizmos.color = IsGrabbing ? Color.red : Color.yellow;
            Gizmos.DrawWireCube(grabPoint.position, grabBoxSize);
            Gizmos.color = Color.purple;
            Gizmos.DrawWireCube(grabPointToBlock.position, grabBoxSizeToBlock);
        }

        public void StopGrabing()
        {
            _grabRoutine = null;
            OnStopGrab?.Invoke();
        }
    }
}
