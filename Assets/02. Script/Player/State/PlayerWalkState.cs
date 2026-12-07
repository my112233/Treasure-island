using _02._Script.AgentModule;
using _02._Script.AgentModule.FSM.State;
using UnityEngine;
using UnityEngine.Assertions.Must;

namespace _02._Script.Player.State
{
    public class PlayerWalkState : AbstractPlayerAgentState
    {
        public PlayerWalkState(Agent agent, ActionAnim[] actionAnims) : base(agent, actionAnims)
        {
        }
        
        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            base.Enter(transitionDuration, layerIndex);
            _runModule.SetCurrentSpeed(4);
            _player.InputSystem.OnMovementChange += HandleMoveChanged;
            _player.InputSystem.OnJumpKeyPressed += HandleJumpChanged;
            _player.InputSystem.OnRunKeyPressed += HandleStartRun;
            _player.InputSystem.OnAttackKeyPressed += HandleGrabbing;

            HandleMoveChanged(_player.InputSystem.MovementInput);
        }
        
        public override void Update()
        {
            if (_groundChecker.IsGrounded == false)
                HandleFalling();
        }

        public override void Exit()
        {
            _player.InputSystem.OnMovementChange -= HandleMoveChanged;
            _player.InputSystem.OnJumpKeyPressed -= HandleJumpChanged;
            _player.InputSystem.OnRunKeyPressed -= HandleStartRun;
            _player.InputSystem.OnAttackKeyPressed -= HandleGrabbing;
            base.Exit();
        }

        private void HandleMoveChanged(Vector2 movementKey)
        {
            _controlMovement.SetMoveDirection(movementKey);

            if (movementKey.magnitude < INPUT_DEADZONE)
            {
                _player.ChangeState(PlayerStates.IDLE, 0.1f);
            }
        }
        
        private void HandleJumpChanged()
        {
            _player.ChangeState(PlayerStates.JUMP, 0.1f);
        }
        
        private void HandleFalling()
        {
            _playerJump.SetAirGravityScale();
            _player.ChangeState(PlayerStates.FALL, 0.1f);
        }

        private void HandleStartRun()
        {
            _player.ChangeState(PlayerStates.RUN, 0.1f);
        }
        
        private void HandleGrabbing()
        {
            PressAttack();
        }
    }
}