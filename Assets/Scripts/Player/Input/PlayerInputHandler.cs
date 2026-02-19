using DualSmash.Core.Input;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DualSmash.Player.Input
{
    public class PlayerInputHandler : MonoBehaviour
    {
        private PlayerInputActions inputActions;

        public Vector2 MoveInput { get; private set; }
        public Vector2 LookInput { get; private set; }

        private void Awake() =>  inputActions = new PlayerInputActions();

        private void OnEnable()
        {
            inputActions.Enable();

            inputActions.Player.Move.performed += OnMovePerformed;
            inputActions.Player.Move.canceled += OnMoveCanceled;

            inputActions.Player.Look.performed += OnLookPerformed;
            inputActions.Player.Look.canceled += OnLookCanceled;
        }

        private void OnDisable()
        {
            inputActions.Player.Move.performed -= OnMovePerformed;
            inputActions.Player.Move.canceled -= OnMoveCanceled;

            inputActions.Player.Look.performed -= OnLookPerformed;
            inputActions.Player.Look.canceled -= OnLookCanceled;

            inputActions.Disable();
        }

        private void OnMovePerformed(InputAction.CallbackContext ctx) => MoveInput = ctx.ReadValue<Vector2>();

        private void OnMoveCanceled(InputAction.CallbackContext ctx) => MoveInput = Vector2.zero;

        private void OnLookPerformed(InputAction.CallbackContext ctx) => LookInput = ctx.ReadValue<Vector2>();

        private void OnLookCanceled(InputAction.CallbackContext ctx) => LookInput = Vector2.zero;
    }
}