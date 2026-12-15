using _02._Script.AgentModule;
using _02._Script.AgentModule.FSM.State;
using _02._Script.Player.State;
using UnityEngine;

namespace _02._Script.Player.State
{
    public class PlayerSwimState : AbstractPlayerAgentState
    {
        private SwimAnimation _currentAnim;
        private SwimAnimation _prevAnim;
        private Vector2 _moveDir;
        public PlayerSwimState(Agent agent, ActionAnim[] actionAnims) : base(agent, actionAnims)
        {
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            _swimModule.Water.TryGetSurfaceY(_player.transform.position, out float surfaceY);
            _swimModule.EnterWater(surfaceY, 4);
            _runModule.MoveLock(true);
            _currentAnim = SwimAnimation.NONE;
            _prevAnim = SwimAnimation.NONE;
            if (_runModule.IsRunning == true)
            {
                _swimModule.EnterRunWater(_runModule.MoveDir.x, _runModule.GetCurrentSpeed());
                _currentAnim = SwimAnimation.SURFACE_RUN;
            }
            else
            {
                if (_swimModule.IsOnSurface == true)
                    HandleEnterSurface();
                else
                    HandleExitSurface();
            }
            _player.InputSystem.OnMovementChange += HandleMoveChanged;
            _player.InputSystem.OnJumpKeyPressed += HandleJump;
            _swimModule.OnEnterSurface += HandleEnterSurface;
            _swimModule.OnExitSurface += HandleExitSurface;

            HandleMoveChanged(_player.InputSystem.MovementInput);
        }

        public override void Update()
        {
            switch (_currentAnim)
            {
                case SwimAnimation.SURFACE_IDLE:
                    {
                        if (_prevAnim == SwimAnimation.SURFACE_IDLE) return;
                        _renderer.PlayClipToString("Swim_Surface_Idle", 0.1f, 0);
                        _prevAnim = SwimAnimation.SURFACE_IDLE;
                        break;
                    }
                case SwimAnimation.SURFACE_MOVE:
                    {
                        if (_prevAnim == SwimAnimation.SURFACE_MOVE) return;
                        _renderer.PlayClipToString("Swim_Surface_Move", 0.1f, 0);
                        _prevAnim = SwimAnimation.SURFACE_MOVE;
                        break;
                    }
                case SwimAnimation.SURFACE_RUN:
                    {
                        if (_prevAnim == SwimAnimation.SURFACE_RUN) return;
                        _renderer.PlayClipToString("Swim_Surface_Run", 0.1f, 0);
                        _prevAnim = SwimAnimation.SURFACE_RUN;
                        break;
                    }
                case SwimAnimation.UNDER_IDLE:
                    {
                        if (_prevAnim == SwimAnimation.UNDER_IDLE) return;
                        _renderer.PlayClipToString("Swim_Under_Idle", 0.1f, 0);
                        _prevAnim = SwimAnimation.UNDER_IDLE;
                        break;
                    }
                case SwimAnimation.UNDER_SIDE:
                    {
                        if (_prevAnim == SwimAnimation.UNDER_SIDE) return;
                        _renderer.PlayClipToString("Swim_Under_Side", 0.1f, 0);
                        _prevAnim = SwimAnimation.UNDER_SIDE;
                        break;
                    }
                case SwimAnimation.UNDER_UP:
                    {
                        if (_prevAnim == SwimAnimation.UNDER_UP) return;
                        _renderer.PlayClipToString("Swim_Under_Up", 0.1f, 0);
                        _prevAnim = SwimAnimation.UNDER_UP;
                        break;
                    }
                case SwimAnimation.UNDER_DOWN:
                    {
                        if (_prevAnim == SwimAnimation.UNDER_DOWN) return;
                        _renderer.PlayClipToString("Swim_Under_Down", 0.1f, 0);
                        _prevAnim = SwimAnimation.UNDER_DOWN;
                        break;
                    }
            }
        }

        public override void Exit()
        {
            base.Exit();
            _swimModule.ExitWater();
            _runModule.MoveLock(false);
            if (_runModule.MoveDir.x != _swimModule.MoveDirection.x)
                _runModule.FlipXToSelf();
            _currentAnim = SwimAnimation.NONE;
            _prevAnim = SwimAnimation.NONE;
            _player.InputSystem.OnMovementChange -= HandleMoveChanged;
            _player.InputSystem.OnJumpKeyPressed -= HandleJump;
            _swimModule.OnEnterSurface -= HandleEnterSurface;
            _swimModule.OnExitSurface -= HandleExitSurface;
        }

        void HandleMoveChanged(Vector2 movementKey)
        {
            _swimModule.SetMoveDirection(movementKey);
            if (_swimModule.IsOnSurface == false)
            {
                if (movementKey == Vector2.zero)
                    _currentAnim = SwimAnimation.UNDER_IDLE;
                else if (movementKey == Vector2.up)
                    _currentAnim = SwimAnimation.UNDER_UP;
                else if (movementKey == Vector2.down)
                    _currentAnim = SwimAnimation.UNDER_DOWN;
                else if (movementKey.x != 0)
                    _currentAnim = SwimAnimation.UNDER_SIDE;
            }
            else if (movementKey.x != 0 && _runModule.IsRunning == false)
                _currentAnim = SwimAnimation.SURFACE_MOVE;
            else if (_runModule.IsRunning == false)
                _currentAnim = SwimAnimation.SURFACE_IDLE;

            _moveDir = movementKey;
        }

        void HandleJump()
        {
            if (_swimModule.IsOnSurface == false) return;
            if (_swimModule.MoveDirection.x != _runModule.MoveDir.x) _runModule.FlipXToSelf();
            _player.ChangeState(PlayerStates.JUMP, 0.1f);
        }

        void HandleEnterSurface()
        {
            if (_runModule.IsRunning == true)
                _swimModule.EnterRunWater(_swimModule.MoveDirection.x, _runModule.GetCurrentSpeed());
            if (_runModule.IsRunning == true)
            {
                _currentAnim = SwimAnimation.SURFACE_RUN;
            }
            else if (_moveDir.x != 0)
            {
                _currentAnim = SwimAnimation.SURFACE_MOVE;
            }
            else
            {
                _currentAnim = SwimAnimation.SURFACE_IDLE;
            }
        }

        void HandleExitSurface()
        {
            if (_moveDir == Vector2.zero)
                _currentAnim = SwimAnimation.UNDER_IDLE;
            else if (_moveDir == Vector2.down)
                _currentAnim = SwimAnimation.UNDER_DOWN;
            else if (_moveDir == Vector2.up)
                _currentAnim = SwimAnimation.UNDER_UP;
            else
                _currentAnim = SwimAnimation.UNDER_SIDE;
        }
    }

    enum SwimAnimation
    {
        SURFACE_IDLE,
        SURFACE_MOVE,
        SURFACE_RUN,
        UNDER_IDLE,
        UNDER_SIDE,
        UNDER_UP,
        UNDER_DOWN,
        NONE
    }
}