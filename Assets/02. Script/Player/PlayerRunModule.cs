using System;
using System.Collections;
using _02._Script.AgentModule;
using _02._Script.AgentModule.ModuleSystem;
using _02._Script.AgentModule.Render;
using _02._Script.CameraSystem;
using UnityEngine;

namespace _02._Script.Player
{
    public interface IRunModule
    {
        void StartRun();
        void StopRun();
        public void MoveLock(bool value);
        public void FlipXToSelf();
        public void ChangeRunState(bool value);
        public void WallCheck(bool value);
        public void NowEndRun();
        public void BackJump(string clipHash, bool endRun, float xPower = 7, float yPower = 7);
        public float GetCurrentSpeed();
        public void SetCurrentSpeed(float speed);
        public ActiveEnumMove CurrentMove { get; }
        public bool IsApplingFriction { get; }
        public bool IsRunning { get; }
        public bool IsMach2 { get; }
        public bool IsTurning { get; }
        public bool IsRunState { get; }
        public bool IsCollisionWall { get; }
        public Vector2 MoveDir { get; }
        public event Action OnEnterMach2;
        public event Action OnEndRun;
    }

    public class PlayerRunModule : AbstractMoveModule, IRunModule
    {
        [Header("Run Settings")]
        [SerializeField] private float startRunSpeed;
        [SerializeField] private float plusSpeedAmount;
        [SerializeField] private float plusSpeedTime;
        [SerializeField] private float maxRunSpeed;
        [SerializeField] private float stopThreshold;
        [SerializeField] private float deceleration;
        [SerializeField] private float backJumpMinAirTime = 0.1f;
        [Header("Turn Settings")]
        [SerializeField] private float turnDeceleration = 60f;
        [SerializeField] private float turnEndThreshold = 0.5f;
        [SerializeField] private float maxTurnTime = 0.3f;
        [Header("Effect")]
        [SerializeField] private ParticleSystem runParticle;

        private float currentTimer = 0;
        private float currentSpeed;
        private float _backJumpStartTime;
        private IAfterimageModule _afterimageModule;
        private IRenderer _agentRenderer;
        private IGrabModule _grabModule;
        private PlayerJumpModule _jumpModule;
        private RunMach2Checker runMach2Checker;
        private RunWalllChecker walllChecker;
        private PlayerEffectModule _effectModule;
        private PlayerController _player;

        public ActiveEnumMove CurrentMove { get; private set; }

        private bool _isRunning;
        private bool _isApplingFriction;
        private bool _isMach2 = false;
        private bool isLock = false;
        private bool _isRunState;
        private bool _isCollisionWall;

        private int _runDir = 1;
        private bool _isTurning;
        private float _turnTimer;
        private float _savedSpeed;

        public bool IsRunning => _isRunning;
        public bool IsMach2 => _isMach2;
        public bool IsApplingFriction => _isApplingFriction;
        public bool IsTurning => _isTurning;
        public bool IsRunState => _isRunState;
        public Vector2 MoveDir => _moveDirection;
        public bool IsCollisionWall => _isCollisionWall;

        public event Action OnEnterMach2;
        public event Action OnEndRun;

        public event Action OnApplyFriction;
        public event Action OnTurn;
        public event Action OnFinishTurn;

        private void Start()
        {
            _player = _owner as PlayerController;
            _afterimageModule = _owner.GetModule<IAfterimageModule>();
            _agentRenderer = _player.AgentRenderer;
            _jumpModule = _player.PlayerJump;
            _grabModule = _player.GrabModule;
            runMach2Checker = GetComponentInChildren<RunMach2Checker>();
            walllChecker = GetComponentInChildren<RunWalllChecker>();
            _effectModule = _owner.GetModule<PlayerEffectModule>();
            runMach2Checker.InitializeOwner(_owner.gameObject);
            walllChecker.InitializeOwner(_owner.gameObject);
            walllChecker.OnChecked += CollisionWall;
            currentSpeed = speed;
        }

        private void Update()
        {
            if (_isRunning && !isLock)
                HandleTurnInput();

            UpdateAcceleration();
        }

        private void HandleTurnInput()
        {
            int inputDir = GetInputDir();

            if (inputDir == -_runDir)
            {
                BeginTurn();
            }
        }

        private int GetInputDir()
        {
            float x = _moveDirection.x;
            if (Mathf.Abs(x) < 0.5f) return 0;
            return x > 0 ? 1 : -1;
        }

        private void BeginTurn()
        {
            if (_isTurning) return;
            if (!_groundChecker.IsGrounded)
            {
                _runDir = -_runDir;
                return;
            }

            _isTurning = true;
            _effectModule.DashEffect(false);
            runMach2Checker.StopCheck();
            _turnTimer = 0f;
            _savedSpeed = currentSpeed;
            currentTimer = 0f;
            OnTurn?.Invoke();
        }

        private void FinishTurn()
        {
            if (_isMach2 == true)
            {
                currentSpeed = startRunSpeed + 0.5f;
                EndMach2();
            }
            else
            {
                currentSpeed = _savedSpeed;
            }
            _runDir = -_runDir;
            _velocity.x = currentSpeed * _runDir;
            _isTurning = false;
            OnFinishTurn?.Invoke();
        }

        private void UpdateAcceleration()
        {
            if (!_isRunning || _isTurning || !_groundChecker.IsGrounded || currentSpeed >= maxRunSpeed || isLock) return;
            currentTimer += Time.deltaTime;
            if (currentTimer >= plusSpeedTime)
            {
                currentSpeed += plusSpeedAmount;
                currentTimer = 0;
            }

            if (currentSpeed >= 7)
            {
                EnterMach2();
            }
        }

        protected override void FixedUpdate()
        {
            base.FixedUpdate();
        }

        protected override void SetVelocity()
        {
            if (isLock)
            {
                _velocity.x = _rigid.linearVelocity.x;
                _velocity.y = _rigid.linearVelocity.y;
                return;
            }

            if (_isApplingFriction == true)
            {
                OnApplyFriction?.Invoke();
                _velocity.x = Mathf.MoveTowards(_rigid.linearVelocityX, 0, deceleration * Time.fixedDeltaTime);
                _velocity.y = _rigid.linearVelocity.y;

                if (Mathf.Abs(_velocity.x) < stopThreshold)
                {
                    OnEndRun?.Invoke();
                    _afterimageModule.StopAfterimage();
                    _velocity.x = 0f;
                    _isApplingFriction = false;
                }

                return;
            }

            if (_isTurning)
            {
                _turnTimer += Time.fixedDeltaTime;
                _velocity.x = Mathf.MoveTowards(_rigid.linearVelocityX, 0, turnDeceleration * Time.fixedDeltaTime);
                _velocity.y = _rigid.linearVelocity.y;

                if ((Mathf.Abs(_velocity.x) < turnEndThreshold && _groundChecker.IsGrounded) 
                    || (_turnTimer >= maxTurnTime && _groundChecker.IsGrounded))
                    FinishTurn();

                return;
            }

            float dir = _isRunning ? _runDir : _moveDirection.x;

            if (_groundChecker.IsGrounded && !_isOnSlope)
            {
                _velocity.Set(currentSpeed * dir, _rigid.linearVelocity.y);
            }
            else if (_groundChecker.IsGrounded && _isOnSlope)
            {
                if (_rigid.linearVelocity.y > 0.1f)
                {
                    _velocity.Set(currentSpeed * dir, _rigid.linearVelocity.y);
                }
                else
                {
                    _velocity.Set(currentSpeed * _slopeNormalPerp.x, currentSpeed * _slopeNormalPerp.y);
                }
            }
            else if (!_groundChecker.IsGrounded)
            {
                _velocity.Set(currentSpeed * dir, _rigid.linearVelocity.y);
            }
        }

        public void StartRun()
        {
            _isRunning = true;

            int inputDir = GetInputDir();
            if (inputDir != 0)
            {
                _runDir = inputDir;
            }
            else if (Mathf.Abs(_rigid.linearVelocityX) > 0.01f)
            {
                _runDir = _rigid.linearVelocityX > 0 ? 1 : -1;
            }
            else
            {
                if (_owner.transform.rotation.y == 0)
                    _runDir = 1;
                else
                    _runDir = -1;
            }

            if (currentSpeed <= startRunSpeed)
            {
                _afterimageModule.StartAfterimage();
                currentSpeed = startRunSpeed;
                CurrentMove = ActiveEnumMove.MACH1;
            }
        }

        public void StopRun()
        {
            _isRunning = false;
            _isTurning = false;
            EndMach2();
            StartApplyFriction();
            currentSpeed = speed;
            CurrentMove = ActiveEnumMove.WALK;
        }

        private void StartApplyFriction()
        {
            _isApplingFriction = true;
        }

        private void EnterMach2()
        {
            if (_isMach2 == true) return;
            _effectModule.DashEffect(true);
            var emission = runParticle.emission;
            emission.rateOverTime = 30;
            OnEnterMach2?.Invoke();
            _isMach2 = true;
            runMach2Checker.StartCheck();
            CurrentMove = ActiveEnumMove.MACH2OVER;
            PlayerCameraRig.Instance.ZoomOut();
        }

        private void EndMach2()
        {
            _effectModule.DashEffect(false);
            var emission = runParticle.emission;
            emission.rateOverTime = 10;
            _isMach2 = false;
            runMach2Checker.StopCheck();
            CurrentMove = ActiveEnumMove.MACH1;
            PlayerCameraRig.Instance.ZoomIn();
        }

        public void MoveLock(bool value)
        {
            if (value == true)
            {
                StopAllCoroutines();
            }
            isLock = value;
        }

        private void CollisionWall()
        {
            if (_isRunning == false || _isTurning) return;
            if (_isMach2)
            {
                _player.ChangeDontActionState(State.DontActionType.COLLISIONWALL);
                NowEndRun();
                OnEndRun?.Invoke();
            }
            else
            {
                NowEndRun();
                OnEndRun?.Invoke();
            }
        }

        public void FlipXToSelf()
        {
            _moveDirection = Mathf.Approximately(_owner.transform.rotation.y, 0)
        ? Vector2.left
        : Vector2.right;
            base.FlipX();
        }

        public void ChangeRunState(bool value)
        {
            if (value == true)
                runParticle.Play();
            else
                runParticle.Stop();
                _isRunState = value;
        }

        public void WallCheck(bool value)
        {
            if (value == false)
                walllChecker.StopCheck();
            else
                walllChecker.StartCheck();
        }

        public void NowEndRun()
        {
            _isRunning = false;
            _isTurning = false;
            EndMach2();
            currentSpeed = speed;
            _afterimageModule.StopAfterimage();
            _velocity.x = 0f;
            _isApplingFriction = false;
            CurrentMove = ActiveEnumMove.WALK;
        }

        public void BackJump(string clipHash, bool endRun, float xPower = 7, float yPower = 7)
        {
            _isCollisionWall = true;
            NowEndRun();
            _jumpModule.ResetFall();
            MoveLock(true);
            if (endRun == true)
            {
                _jumpModule.OnLandingGround -= LandingBackJumpEndRun;
                _jumpModule.OnLandingGround += LandingBackJumpEndRun;
            }
            else
            {
                _jumpModule.OnLandingGround -= LandingBackJump;
                _jumpModule.OnLandingGround += LandingBackJump;
            }
            _backJumpStartTime = Time.time;
            _rigid.linearVelocity = new Vector2(-_owner.transform.right.x * xPower, yPower);
            _agentRenderer.PlayClipToString(clipHash, 0, 0.01f, 0);
        }

        void LandingBackJumpEndRun()
        {
            _isCollisionWall = false;
            if (Time.time - _backJumpStartTime < backJumpMinAirTime) return;
            if (_rigid.linearVelocityY > 0.01f) return;

            _jumpModule.OnLandingGround -= LandingBackJumpEndRun;
            StartCoroutine(EndRunBackJumpCoroutine());
        }

        void LandingBackJump()
        {
            _isCollisionWall = false;
            if (Time.time - _backJumpStartTime < backJumpMinAirTime) return;
            if (_rigid.linearVelocityY > 0.01f) return;

            _jumpModule.OnLandingGround -= LandingBackJump;
            StartCoroutine(EndBackJumpCoroutine());
        }

        IEnumerator EndBackJumpCoroutine()
        {
            yield return new WaitForSeconds(0.1f);
            MoveLock(false);
        }

        IEnumerator EndRunBackJumpCoroutine()
        {
            yield return new WaitForSeconds(0.1f);
            MoveLock(false);
            OnEndRun?.Invoke();
        }

        protected override void FlipX()
        {
            if (isLock) return;
            base.FlipX();
        }

        public float GetCurrentSpeed()
        {
            return currentSpeed;
        }
        public void SetCurrentSpeed(float speed)
        {
            currentSpeed = speed;
        }
    }

    public enum ActiveEnumMove
    {
        DEFAULT = 0,
        WALK = 1,
        MACH1 = 2,
        MACH2OVER = 3,
    }
}