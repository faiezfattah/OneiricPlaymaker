using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Oneiric.Playmaker {
    public class PlayerInput : MonoBehaviour {
        public InputAction moveAction;
        public InputAction jumpAction;
        public CharacterController2d characterController;
        public UnityEvent OnJump;
        void OnEnable() {
            moveAction.Enable();
            jumpAction.Enable();
            jumpAction.performed += OnJumpPerformed;
            moveAction.performed += OnMovePerformed;
            moveAction.canceled += OnMovePerformed;
        }
        void OnDisable() {
            moveAction.Disable();
            jumpAction.Disable();
            jumpAction.performed -= OnJumpPerformed;
            moveAction.performed -= OnMovePerformed;
            moveAction.canceled -= OnMovePerformed;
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