using _02._Script.AgentModule;
using _02._Script.AgentModule.FSM.State;

namespace _02._Script.Player.State
{
    public class PlayerGrabState : AbstractPlayerAgentState
    {
        public PlayerGrabState(Agent agent, ActionAnim[] actionAnims) : base(agent, actionAnims)
        {
        }
        
        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            base.Enter(transitionDuration, layerIndex);
            _grabModule.onEndGrab += HandleEndGrab;
            _grabModule.OnSpinJump += HandleSpinJump;
            _player.InputSystem.OnJumpKeyPressed += HandleJump;
            _grabModule.OnStopGrab += HandleEndGrab;
            _runModule.MoveLock(true);
            _grabModule.Grab();
        }

        public override void Exit()
        {
            _runModule.MoveLock(false);
            _grabModule.onEndGrab -= HandleEndGrab;
            _grabModule.OnSpinJump -= HandleSpinJump;
            _player.InputSystem.OnJumpKeyPressed -= HandleJump;
            _grabModule.OnStopGrab -= HandleEndGrab;
            base.Exit();
        }

        private void HandleEndGrab()
        {
            if (_groundChecker.IsGrounded == false)
            {
                _player.ChangeState(PlayerStates.FALL, 0.1f);
                return;
            }
            _playerJump.ResetGravityScale();
            if (_player.InputSystem.IsRunKeyPressed == true)
                _player.ChangeState(PlayerStates.RUN, 0.1f);
            else
            {
                if (_runModule.IsRunning == true)
                {
                    _runModule.NowEndRun();
                    _player.ChangeState(PlayerStates.WALK, 0.1f);
                }
                else
                {
                    _player.ChangeState(_player.InputSystem.IsMoveKeyPressed == true
                        ? PlayerStates.WALK : PlayerStates.IDLE, 0.1f);
                }
            }
        }

        void HandleSpinJump()
        {
            if (_groundChecker.IsGrounded == true) return;
            _runModule.WallCheck(false);
            _player.ChangeState(PlayerStates.SPINJUMP, 0.1f);
        }

        void HandleJump()
        {
            _playerJump.SetAirGravityScale();
            _playerJump.Jump();
        }
    }
}