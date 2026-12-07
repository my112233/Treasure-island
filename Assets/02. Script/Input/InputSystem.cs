using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _02._Script.Input
{
    [CreateAssetMenu(fileName = "InputSystem", menuName = "PlayerInput", order = 0)]
    public class InputSystem : ScriptableObject, PlayerAction.IPlayerActions
    {
        public event Action<Vector2> OnMovementChange;
        public event Action OnJumpKeyPressed;
        public event Action OnJumpKeyReleased;
        public event Action OnAttackKeyPressed;
        public event Action OnRunKeyPressed;
        public event Action OnRunKeyReleased;

        public bool IsMoveKeyPressed = false;
        public bool IsRunKeyPressed = false;
        public Vector2 MovementInput { get; private set; }
        private PlayerAction _controls;

        public InputActionAsset Asset
        {
            get
            {
                EnsureControls();
                return _controls.asset;
            }
        }

        private void EnsureControls()
        {
            if (_controls == null)
            {
                _controls = new PlayerAction();
                _controls.Player.SetCallbacks(this);
            }
        }

        private void OnEnable()
        {
            EnsureControls();
            _controls.Player.Enable();
        }

        private void OnDisable()
        {
            if (_controls != null)
                _controls.Player.Disable();
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            Vector2 movementKey = context.ReadValue<Vector2>();
            MovementInput = movementKey;
            OnMovementChange?.Invoke(MovementInput);
            if (context.performed)
                IsMoveKeyPressed = true;
            if (context.canceled)
                IsMoveKeyPressed = false;
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnJumpKeyPressed?.Invoke();
            if (context.canceled)
                OnJumpKeyReleased?.Invoke();
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnAttackKeyPressed?.Invoke();
        }

        public void OnRun(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnRunKeyPressed?.Invoke();
                IsRunKeyPressed = true;
            }

            if (context.canceled)
            {
                OnRunKeyReleased?.Invoke();
                IsRunKeyPressed = false;
            }
        }
    }
}