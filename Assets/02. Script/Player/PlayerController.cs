using _02._Script.AgentModule;
using _02._Script.AgentModule.FSM.State;
using _02._Script.AgentModule.Render;
using _02._Script.Input;
using _02._Script.Player.State;
using GGMLib.EventChannelSystem;
using UnityEngine;
using StateMachine = _02._Script.AgentModule.FSM.StateMachine;

namespace _02._Script.Player
{
    public class PlayerController : Agent
    {
        [field:SerializeField] public InputSystem InputSystem { get; private set; }
        [SerializeField] private StateListSO _playerStates;
        
        
        private StateMachine _stateMachine;
        private IAfterimageModule _afterimageModule;
        private PlayerStateChanger _playerStateChanger;

        public Rigidbody2D Rigid { get; private set; }
        public Collider2D Collider { get; private set; }
        public IRunModule PlayerRunModule { get; private set; }
        public PlayerJumpModule PlayerJump { get; private set; }
        public IGroundChecker GroundChecker { get; private set; }
        public IGrabModule GrabModule { get; private set; }
        public IRenderer AgentRenderer { get; private set; }
        public PlayerHitModule HitModule { get; private set; }
        
        protected override void InitializeComponents()
        {
            _stateMachine = new StateMachine(this, _playerStates.states);
            
            _afterimageModule = GetModule<IAfterimageModule>();
            Rigid = GetComponent<Rigidbody2D>();
            HitModule = GetModule<PlayerHitModule>();
            Collider = GetComponent<Collider2D>();

            PlayerRunModule = GetModule<IRunModule>();
            PlayerJump = GetModule<PlayerJumpModule>();
            GroundChecker = GetModule<IGroundChecker>();
            GrabModule = GetModule<IGrabModule>();
            AgentRenderer = GetModule<IRenderer>();
            _playerStateChanger = GetComponent<PlayerStateChanger>();
            base.InitializeComponents();
        }

        private void Start()
        {
            InputSystem.OnJumpKeyReleased += PlayerJump.JumpHeldEnd;
            ChangeDontActionState(DontActionType.STOP);
        }

        private void Update()
        {
            _stateMachine.UpdateMachine();
        }

        private void OnDestroy()
        {
            InputSystem.OnJumpKeyReleased -= PlayerJump.JumpHeldEnd;
        }

        public void StartRunEffect()
        {
            _afterimageModule.StartAfterimage();
        }

        public void EndRunEffect()
        {
            _afterimageModule.StopAfterimage();
        }

        public void ChangeState(PlayerStates changeState, float transitionDuration)
            => _stateMachine.ChangeState((int)changeState, transitionDuration);

        public void ChangeDontActionState(DontActionType type)
        {
            PlayerState.ChangeDontActionType(type);
            ChangeState(PlayerStates.DONTACTOIN, 0.1f);
        }

        public void Transformations()
        {
            _playerStateChanger.Transformations();
        }

        public void EndTransform()
        {
            _playerStateChanger.EndTransform();
        }
    }
}