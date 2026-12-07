
using _02._Script.AgentModule;
using _02._Script.AgentModule.FSM.State;
using UnityEngine;

namespace _02._Script.Player.State
{
    public class PlayerRunState : AbstractPlayerAgentState
    {
        public PlayerRunState(Agent agent, ActionAnim[] actionAnims) : base(agent, actionAnims)
        {
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            if (!_runModule.IsCollisionWall)
                base.Enter(transitionDuration, layerIndex);
            _playerJump.ResetGravityScale();
            _player.InputSystem.OnMovementChange += HandleChangeMove;
            _player.InputSystem.OnRunKeyReleased += HandleUpRunKey;
            _player.InputSystem.OnJumpKeyPressed += HandleJumpChanged;
            _runModule.OnEnterMach2 += HandleEnterMach2;
            _player.InputSystem.OnAttackKeyPressed += HandleGrabbing;
            _runModule.OnEndRun += HandleEndRun;
            _swimModule.OnEnterWater += HandleWater;
            _runModule.ChangeRunState(true);
            _runModule.WallCheck(true);
            EnteringCheck();

            HandleChangeMove(_player.InputSystem.MovementInput);
        }

        public override void Exit()
        {
            _player.InputSystem.OnMovementChange -= HandleChangeMove;
            _player.InputSystem.OnRunKeyReleased -= HandleUpRunKey;
            _player.InputSystem.OnJumpKeyPressed -= HandleJumpChanged;
            _runModule.OnEnterMach2 -=  HandleEnterMach2;
            _player.InputSystem.OnAttackKeyPressed -= HandleGrabbing;
            _runModule.OnEndRun -= HandleEndRun;
            _swimModule.OnEnterWater -= HandleWater;
            _runModule.ChangeRunState(false);
            base.Exit();
        }

        void HandleChangeMove(Vector2 movementKey)
        {
            if (_groundChecker.IsGrounded == false) return;
            _controlMovement.SetMoveDirection(movementKey);
        }

        void HandleUpRunKey()
        {
            _runModule.StopRun();
        }
        
        private void HandleJumpChanged()
        {
            if (_runModule.IsTurning == true || (_groundChecker.IsGrounded == false && _playerJump.CoyoteCounter < 0)) return;
            _player.ChangeState(PlayerStates.JUMP, 0.1f);
        }

        private void HandleEnterMach2()
        {
            int mach2ClipHash = 0;
            if (_grabModule.IsCatched == false)
            {
                mach2ClipHash = FindHash(_actionAnims, ActiveEnumMove.MACH2OVER, false) ?? 0;
            }
            else
            {
                mach2ClipHash = FindHash(_actionAnims, ActiveEnumMove.MACH2OVER, true) ?? 0;
            }
            _renderer.PlayClip(mach2ClipHash, 0, 0.01f, 0);
        }

        private void HandleEndRun()
        {
            if (_player.InputSystem.IsMoveKeyPressed == true)
                _player.ChangeState(PlayerStates.WALK, 0.1f);
            else
                _player.ChangeState(PlayerStates.IDLE, 0.1f);
        }
        
        private void HandleGrabbing()
        {
            if (_runModule.IsApplingFriction == true || _runModule.IsTurning == true) return;
            PressAttack();
        }

        void EnteringCheck()
        {
            if (_runModule.IsApplingFriction == false)
                _runModule.StartRun();
            if (_runModule.IsMach2 == true)
            {
                _catchedEnemyTrm.SetPosition(CatchedEnemyTransform.ChangeCatchedEnemyPos.MACH2);
            }
        }

        void HandleWater()
        {
            _player.ChangeState(PlayerStates.SWIM, 0.1f);
        }
    }
}