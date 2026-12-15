using _02._Script.AgentModule;
using _02._Script.AgentModule.FSM.State;

namespace _02._Script.Player.State
{
    public class PlayerThrowActionState : AbstractPlayerAgentState
    {
        public PlayerThrowActionState(Agent agent, ActionAnim[] actionAnims) : base(agent, actionAnims)
        {
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            _runModule.MoveLock(true);
            _thorwAction.ThrowAction(_grabModule.CatchedEnemy.ThrowActionSO.EnemyName);
            _thorwAction.OnActionEnd += HandleEndThrow;
        }

        public override void Exit()
        {
            _runModule.MoveLock(false);
            _thorwAction.OnActionEnd -= HandleEndThrow;
            base.Exit();
        }

        void HandleEndThrow()
        {
            if (_groundChecker.IsGrounded == false)
            {
                _player.ChangeState(PlayerStates.FALL, 0.1f);
                return;
            }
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
    }
}
