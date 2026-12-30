using _02._Script.AgentModule;
using _02._Script.AgentModule.FSM.State;
using UnityEngine;

namespace _02._Script.Player.State
{
    public class PlayerJumpState : AbstractPlayerAgentState
    {
        private Vector2 _moveDir => _player.InputSystem.MovementInput;
        public PlayerJumpState(Agent agent, ActionAnim[] actionAnims) : base(agent, actionAnims)
        {
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            base.Enter(transitionDuration, layerIndex);
            _playerJump.SetAirGravityScale();
            _playerJump.Jump();
            _swimModule.ExitSurface();
            _player.InputSystem.OnMovementChange += HandleMoveChanged;
            _playerJump.OnFallingPlayer += HandleFallingPlayer;
            _player.InputSystem.OnAttackKeyPressed += HandleDownAttack;
            _player.InputSystem.OnJumpKeyPressed += HandleJump;

            HandleMoveChanged(_player.InputSystem.MovementInput);
        }

        public override void Exit()
        {
            _player.InputSystem.OnMovementChange -= HandleMoveChanged;
            _playerJump.OnFallingPlayer -= HandleFallingPlayer;
            _player.InputSystem.OnAttackKeyPressed -= HandleDownAttack;
            _player.InputSystem.OnJumpKeyPressed -= HandleJump;
            base.Exit();
        }
        
        private void HandleMoveChanged(Vector2 movementKey)
        {
            if (_runModule.IsRunning == true) return;
            _controlMovement.SetMoveDirection(movementKey);
        }

        private void HandleFallingPlayer()
        {
            _player.ChangeState(PlayerStates.FALL, 0.1f);
        }

        void HandleDownAttack()
        {
            if (_moveDir.y < -0.5f)
            {
                _player.ChangeState(PlayerStates.DOWNATTACK, 0.1f);
            }
            else
            {
                if ((_moveDir == Vector2.left || _moveDir == Vector2.right) && _isCanKickJump == true)
                {
                    _player.Rigid.linearVelocityY = 0;
                    _airActonMoveDir = _moveDir;
                    _isMinSideAction = true;
                    _player.ChangeState(PlayerStates.AIRACTION, 0.1f);
                }
                else
                    PressAttack();
            }
        }

        void HandleJump()
        {
            _playerJump.StartJumpBuffering();
        }
    }
}