using _02._Script.AgentModule;
using _02._Script.AgentModule.FSM.State;
using _02._Script.AgentModule.ModuleSystem;
using UnityEngine;

namespace _02._Script.Player.State
{
    public abstract class AbstractPlayerAgentState : PlayerState
    {
        protected PlayerController _player;
        protected IAgentMoveModule _controlMovement;
        protected PlayerJumpModule _playerJump;
        protected IGroundChecker _groundChecker;
        protected AgentTrigger _trigger;
        protected PlayerInAirAction _airAction;
        protected PlayerThrowAction _thorwAction;
        protected ISwimModule _swimModule;
        protected PlayerLaunchModule _launchModule;

        protected const float INPUT_DEADZONE = 0.1f;

        protected static Vector2 _airActonMoveDir;
        protected static bool _isMinSideAction;
        protected static bool _isCanKickJump;
        
        protected AbstractPlayerAgentState(Agent agent, ActionAnim[] actionAnims) : base(agent, actionAnims)
        {
            _player = agent as  PlayerController;
            _controlMovement = agent.GetModule<IAgentMoveModule>();
            _playerJump = agent.GetModule<PlayerJumpModule>();
            _groundChecker = agent.GetModule<IGroundChecker>();
            _trigger = agent.GetModule<AgentTrigger>();
            _airAction = agent.GetModule<PlayerInAirAction>();
            _thorwAction = agent.GetModule<PlayerThrowAction>();
            _swimModule = agent.GetModule<ISwimModule>();
            _launchModule = agent.GetModule<PlayerLaunchModule>();
        }

        protected void PressAttack()
        {
            if (_grabModule.IsCatched == false)
                _player.ChangeState(PlayerStates.GRAB, 0.1f);
            else
            {
                if (_grabModule.CatchedEnemy.IsThrowAction == true)
                {
                    _player.ChangeState(PlayerStates.THROWACTION, 0.1f);
                }
                else
                {
                    _player.ChangeState(PlayerStates.THROW, 0.1f);
                }
            }
        }

        protected void ChangeMove(bool isRunTurn = false)
        {
            if (_playerJump.JumpBufferingCounter > 0)
            {
                _player.ChangeState(PlayerStates.JUMP, 0.1f);
                return;
            }
            if (_player.InputSystem.IsRunKeyPressed == true)
            {
                if (isRunTurn == true && (_player.InputSystem.MovementInput.x != _runModule.MoveDir.x 
                    && _player.InputSystem.MovementInput.x != 0))
                    _runModule.FlipXToSelf();
                _player.ChangeState(PlayerStates.RUN, 0.1f);
            }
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

    public enum PlayerStates
    {
        IDLE      = 0,
        WALK      = 1,
        JUMP      = 2,
        FALL      = 3,
        RUN       = 4,
        GRAB      = 5,
        THROW     = 6,
        SPINJUMP  = 7,
        AIRACTION = 8,
        DOWNATTACK= 9,
        DONTACTOIN= 10,
        THROWACTION=11,
        SWIM      = 12,
    }
}