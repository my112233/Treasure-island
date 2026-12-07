using _02._Script.AgentModule;
using _02._Script.AgentModule.FSM.State;
using _02._Script.Player.State;
using Unity.AppUI.Core;
using UnityEngine;

namespace _02._Script.Player.State
{
    public class PlayerDownAttackState : AbstractPlayerAgentState
    {
        private bool isFalling;
        private Vector2 _moveDir => _player.InputSystem.MovementInput;

        public PlayerDownAttackState(Agent agent, ActionAnim[] actionAnims) : base(agent, actionAnims)
        {
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            isFalling = false;
            _playerJump.ResetFall();
            _playerJump.UseDefaultGravity();
            _airAction.StartDownAttck();
            _runModule.MoveLock(true);
            _runModule.WallCheck(false);
            _player.InputSystem.OnMovementChange += HandleMoveChanged;
            _playerJump.OnFallingPlayer += HandleFalling;
            _player.InputSystem.OnJumpKeyPressed += HandleJump;
            _player.InputSystem.OnAttackKeyPressed += HandleAirAction;

            HandleMoveChanged(_player.InputSystem.MovementInput);
        }

        public override void Update()
        {
            if (!_airAction.IsAirUp)
            {
                if (_groundChecker.IsGrounded == true)
                    HandleIsGround();
            }
            else
            {
                if (_groundChecker.IsGrounded == true && isFalling)
                    HandleIsGround();
            }
        }

        public override void Exit()
        {
            _runModule.MoveLock(false);
            _player.InputSystem.OnMovementChange -= HandleMoveChanged;
            _playerJump.OnFallingPlayer -= HandleFalling;
            _player.InputSystem.OnJumpKeyPressed -= HandleJump;
            _player.InputSystem.OnAttackKeyPressed -= HandleAirAction;
            _airAction.IsDownAttack = false;
            base.Exit();
        }

        void HandleIsGround()
        {
            _playerJump.RestoreJumpFeel();
            _airAction.ApplyGround();
            ChangeMove(_airAction.IsAirUp == true ? true : false);
        }

        private void HandleMoveChanged(Vector2 movementKey)
        {
            if (_airAction.IsAirUp == true)
            {
                _airAction.GetDirection(movementKey);
            }
        }

        void HandleFalling()
        {
            if (!_airAction.IsAirUp) return;
            isFalling = true;
        }

        void HandleJump()
        {
            _playerJump.StartJumpBuffering();
        }

        void HandleAirAction()
        {
            if (_moveDir.sqrMagnitude < 0.01f) return;
            if (_moveDir == Vector2.left || _moveDir == Vector2.right)
            {
                _player.Rigid.linearVelocityY = 0;
                _airActonMoveDir = _moveDir;
                _isMinSideAction = true;
                _player.ChangeState(PlayerStates.AIRACTION, 0.1f);
            }
        }
    }
}
