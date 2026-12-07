using _02._Script.AgentModule;
using _02._Script.AgentModule.FSM.State;

namespace _02._Script.Player.State
{
    public class PlayerThrowState : AbstractPlayerAgentState
    {
        public PlayerThrowState(Agent agent, ActionAnim[] actionAnims) : base(agent, actionAnims)
        {
        }
        
        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            base.Enter(transitionDuration, layerIndex);
            _trigger.OnAnimationEnd += HandleEndThrow;
            _trigger.OnThrowEnemy += HandleEnemyThrow;
            _catchedEnemyTrm.SetPosition(CatchedEnemyTransform.ChangeCatchedEnemyPos.THROW);
        }

        public override void Exit()
        {
            _trigger.OnAnimationEnd -= HandleEndThrow;
            _trigger.OnThrowEnemy -= HandleEnemyThrow;
            base.Exit();
        }

        void HandleEnemyThrow()
        {
            _grabModule.Throw();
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