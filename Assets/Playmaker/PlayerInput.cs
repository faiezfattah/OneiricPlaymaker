using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Oneiric.Playmaker {
    public class PlayerInput : MonoBehaviour {
        public CharacterController2d characterController;
        public UnityEvent OnJump;
        @InputSystem_Actions inputSystem;
        void OnEnable() {
            inputSystem = new();
            inputSystem.Enable();
            inputSystem.Player.Jump.performed += OnJumpPerformed;
            inputSystem.Player.Move.performed += OnMovePerformed;
            inputSystem.Player.Move.canceled += OnMovePerformed;
        }
        void OnDisable() {
            inputSystem.Player.Jump.performed -= OnJumpPerformed;
            inputSystem.Player.Move.performed -= OnMovePerformed;
            inputSystem.Player.Move.canceled -= OnMovePerformed;
        }
        void OnJumpPerformed(InputAction.CallbackContext context) {
            OnJump.Invoke();
        }
        void OnMovePerformed(InputAction.CallbackContext context) {
            float horizontal = context.ReadValue<Vector2>().x;
            characterController.Move(horizontal);
        }
    }
}