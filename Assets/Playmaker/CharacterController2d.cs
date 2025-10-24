using UnityEngine;
using UnityHFSM;

namespace Oneiric.Playmaker {
    public class CharacterController2d : MonoBehaviour {
        [SerializeField] Rigidbody2D rb;
        StateMachine<CharacterState, CharacterEvent> mainFsm;
        CharacterContext context;
        float moveInput;
        bool HasMoveInput() => moveInput != 0;
        // is grounded function
        bool IsGrounded() {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 0.1f, LayerMask.GetMask("Ground"));
            return hit.collider != null;
        }
        void OnEnable() {
            mainFsm = new StateMachine<CharacterState, CharacterEvent>();
            context = new CharacterContext {
                moveInputHorizontal = () => moveInput,
                mainFsm = mainFsm,
                rigidbody2D = rb,
                isGrounded = IsGrounded
            };
            
            var groundedFsm = new GroundedStateMachine(context);
            var airborneFsm = new AirborneStateMachine(context);

            mainFsm.AddState(CharacterState.Grounded, groundedFsm);
            mainFsm.AddState(CharacterState.Airborne, airborneFsm);

            mainFsm.AddTriggerTransition(CharacterEvent.JumpInput, CharacterState.Grounded, CharacterState.Airborne);
            mainFsm.AddTriggerTransition(CharacterEvent.Landed, CharacterState.Airborne, CharacterState.Grounded);

            mainFsm.SetStartState(CharacterState.Grounded);
            mainFsm.Init();
        }

        void FixedUpdate() {
            mainFsm.OnLogic();
        }

        public void Move(float horizontal) {
            moveInput = horizontal;

            if (horizontal == 0) mainFsm.Trigger(CharacterEvent.MoveInputStopped);
            else mainFsm.Trigger(CharacterEvent.MoveInputChange);
        }

        public void Jump() {
            mainFsm.Trigger(CharacterEvent.JumpInput);
        }
        void OnCollisionEnter2D(Collision2D collision) {
            if (collision.otherCollider.CompareTag("Ground")) {
                mainFsm.Trigger(CharacterEvent.Landed);
            }
        }
    }
}