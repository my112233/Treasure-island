using _02._Script.AgentModule;
using _02._Script.AgentModule.FSM.State;
using UnityEngine;

namespace _02._Script.Player.State
{
    public class PlayerAirActionState : AbstractPlayerAgentState
    {
        private bool isFalling;
        private float _enterTime;
        private const float MinAirTime = 0.1f;
        public PlayerAirActionState(Agent agent, ActionAnim[] actionAnims) : base(agent, actionAnims)
        {
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            _playerJump.ResetFall();
            _airAction.AirAction(_airActonMoveDir, _isMinSideAction);
            if (_airActonMoveDir.x != _runModule.MoveDir.x)
            {
                if (_runModule.MoveDir.x != 0)
                    _runModule.FlipXToSelf();
                else
                {
                    if ((_airActonMoveDir.x == 1 && _player.transform.rotation.y == -1) || (_airActonMoveDir.x == -1 && _player.transform.rotation.y == 0))
                    {
                        _runModule.FlipXToSelf();
                    }
                }
            }
            _runModule.MoveLock(true);
            isFalling = false;
            _playerJump.OnFallingPlayer += HandleFalling;
            _player.InputSystem.OnMovementChange += HandleMoveChanged;
            _airAction.OnEndSideAirAction += HandleEndSideAirAction;
            _playerJump.UseDefaultGravity();
            _runModule.WallCheck(false);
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
            _runModule.MoveLock(false);
            _playerJump.OnFallingPlayer -= HandleFalling;
            _player.InputSystem.OnMovementChange -= HandleMoveChanged;
            _airAction.OnEndSideAirAction -= HandleEndSideAirAction;
            _isMinSideAction = false;
            base.Exit();
        }

        void HandleIsGround()
        {
            _playerJump.ResetGravityScale();
            _playerJump.RestoreJumpFeel();
            _airAction.ApplyGround();
            ChangeMove(true);
        }

        void HandleFalling()
        {
            isFalling = true;
        }

        void HandleEndSideAirAction()
        {
            _player.ChangeState(PlayerStates.FALL, 0.1f);
        }

        private void HandleMoveChanged(Vector2 movementKey)
        {
            if (_airAction.IsAirUp == true)
            {
                _airAction.GetDirection(movementKey);
            }
        }
    }

}