using _02._Script.AgentModule;
using _02._Script.AgentModule.FSM.State;
using UnityEngine;

namespace _02._Script.Player.State
{
    public class PlayerSpinJumpState : AbstractPlayerAgentState
    {
        private bool isFalling;
        private Vector2 _moveDir => _player.InputSystem.MovementInput;
        private float _enterTime;
        private const float MinAirTime = 0.1f;
        public PlayerSpinJumpState(Agent agent, ActionAnim[] actionAnims) : base(agent, actionAnims)
        {
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            base.Enter(transitionDuration, layerIndex);
            isFalling = false;
            _playerJump.OnFallingPlayer += HandleFalling;
            _player.InputSystem.OnAttackKeyPressed += HandleAirAction;
            _playerJump.SetAirGravityScale();
            _playerJump.ResetFall();
            _runModule.FlipXToSelf();
            _runModule.WallCheck(false);
            _playerJump.UseDefaultGravity();
            _airAction.SpinJump();
            isFalling = false;
            _enterTime = Time.time;
        }

        public override void Update()
        {
            if (!_groundChecker.IsGrounded) return;
            if (Time.time - _enterTime < MinAirTime) return;

            if (isFalling || _playerJump.VelocityY <= 0.01f)
                HandleIsGround();
        }

        public override void Exit()
        {
            _playerJump.RestoreJumpFeel();
            _playerJump.OnFallingPlayer -= HandleFalling;
            _player.InputSystem.OnAttackKeyPressed -= HandleAirAction;
            base.Exit();
        }

        void HandleIsGround()
        {
            _playerJump.ResetGravityScale();
            _airAction.ApplyGround();
            ChangeMove();
        }

        void HandleFalling()
        {
            isFalling = true;
        }

        void HandleAirAction()
        {
            if (_moveDir.sqrMagnitude < 0.01f) return;

            if (_moveDir.y < -0.5f)
            {
                _player.ChangeState(PlayerStates.DOWNATTACK, 0.1f);
            }
            else
            {
                _airActonMoveDir = _moveDir;
                _player.ChangeState(PlayerStates.AIRACTION, 0.1f);
            }
        }
    }
}