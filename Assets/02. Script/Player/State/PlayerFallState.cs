using _02._Script.AgentModule;
using _02._Script.AgentModule.FSM.State;
using UnityEngine;

namespace _02._Script.Player.State
{
    public class PlayerFallState : AbstractPlayerAgentState
    {
        private Vector2 _moveDir => _player.InputSystem.MovementInput;
        public PlayerFallState(Agent agent, ActionAnim[] actionAnims) : base(agent, actionAnims)
        {
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            base.Enter(transitionDuration, layerIndex);
            _playerJump.OnLandingGround += HandleLanding;
            _player.InputSystem.OnMovementChange += HandleMoveChanged;
            _player.InputSystem.OnAttackKeyPressed += HandleAttack;
            _player.InputSystem.OnJumpKeyPressed += HandleJump;
            _swimModule.OnEnterWater += HandleWater;
        }

        public override void Exit()
        {
            _isCanKickJump = false;
            _playerJump.OnLandingGround -= HandleLanding;
            _player.InputSystem.OnMovementChange -= HandleMoveChanged;
            _player.InputSystem.OnAttackKeyPressed -= HandleAttack;
            _player.InputSystem.OnJumpKeyPressed -= HandleJump;
            _swimModule.OnEnterWater -= HandleWater;
            base.Exit();
        }
        
        private void HandleMoveChanged(Vector2 movementKey)
        {
            if (_runModule.IsRunning == true) return;
            _controlMovement.SetMoveDirection(movementKey);
        }

        private void HandleLanding()
        {
            _playerJump.ResetGravityScale();
            if (_player.InputSystem.IsRunKeyPressed == true)
                _player.ChangeState(PlayerStates.RUN, 0.1f);
            else
            {
                if (_runModule.IsRunning == true)
                {
                    _runModule.StopRun();
                    _player.ChangeState(PlayerStates.RUN, 0.1f);
                }
                else
                {
                    _player.ChangeState(_player.InputSystem.IsMoveKeyPressed == true 
                        ? PlayerStates.WALK : PlayerStates.IDLE, 0.1f);
                }
            }
        }

        void HandleAttack()
        {
            if (_moveDir.y < -0.5f)
            {
                _playerJump.ResetGravityScale();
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
            if (_playerJump.CoyoteCounter > 0)
                _player.ChangeState(PlayerStates.JUMP, 0.1f);
            else
                _playerJump.StartJumpBuffering();
        }

        void HandleWater()
        {
            _player.ChangeState(PlayerStates.SWIM, 0.1f);
        }
    }
}