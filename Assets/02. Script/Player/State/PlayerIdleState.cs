using System;
using _02._Script.AgentModule;
using _02._Script.AgentModule.FSM.State;
using UnityEngine;

namespace _02._Script.Player.State
{
    public class PlayerIdleState : AbstractPlayerAgentState
    {
        public PlayerIdleState(Agent agent, ActionAnim[] actionAnims) : base(agent, actionAnims)
        {
        }

        public override void Enter(float transitionDuration, int layerIndex = 0)
        {
            base.Enter(transitionDuration, layerIndex);
            _player.InputSystem.OnMovementChange += HandleMoveChanged;
            _player.InputSystem.OnJumpKeyPressed += HandleJumpChanged;
            _player.InputSystem.OnAttackKeyPressed += HandleGrabbing;
            _player.InputSystem.OnRunKeyPressed += HandleRunning;
            _swimModule.OnEnterWater -= HandleWater;
            _controlMovement.SetMoveDirection(Vector2.zero);
        }

        public override void Update()
        {
            if (_groundChecker.IsGrounded == false)
                HandleFalling();
        }

        public override void Exit()
        {
            _player.InputSystem.OnMovementChange -= HandleMoveChanged;
            _player.InputSystem.OnJumpKeyPressed -= HandleJumpChanged;
            _player.InputSystem.OnAttackKeyPressed -= HandleGrabbing;
            _player.InputSystem.OnRunKeyPressed -= HandleRunning;
            _swimModule.OnEnterWater -= HandleWater;
            base.Exit();
        }

        private void HandleMoveChanged(Vector2 movementkey)
        {
            if (movementkey.magnitude > INPUT_DEADZONE && movementkey.x != 0)
                _player.ChangeState(PlayerStates.WALK, 0.1f);
        }

        private void HandleJumpChanged()
        {
            _player.ChangeState(PlayerStates.JUMP, 0.1f);
        }

        private void HandleFalling()
        {
            _playerJump.SetAirGravityScale();
            _player.ChangeState(PlayerStates.FALL, 0.1f);
        }

        private void HandleGrabbing()
        {
            PressAttack();
        }

        private void HandleRunning()
        {
            _player.ChangeState(PlayerStates.RUN, 0.1f);
        }

        void HandleWater()
        {
            _player.ChangeState(PlayerStates.SWIM, 0.1f);
        }
    }
}