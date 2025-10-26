using UnityEngine;
using UnityHFSM;

namespace Oneiric.Playmaker {
    public class CharacterController2d : MonoBehaviour {
        [SerializeField] Rigidbody2D rb;
        [SerializeField, Tooltip("Calculated as the sprite half-height + the ground check range")] float groundCastDistance = 0.1f;
        StateMachine<CharacterState, CharacterEvent> mainFsm;
        CharacterContext _context;
        bool IsGrounded() {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, groundCastDistance, LayerMask.GetMask("Ground"));
            return hit.collider != null;
        }
        void OnEnable() {
            mainFsm = new StateMachine<CharacterState, CharacterEvent>();
            _context = new CharacterContext {
                mainFsm = mainFsm,
                rigidbody2D = rb,
            };
            
            var groundedFsm = new GroundedStateMachine(_context);
            var airborneFsm = new AirborneStateMachine(_context);

            mainFsm.AddState(CharacterState.Grounded, groundedFsm);
            mainFsm.AddState(CharacterState.Airborne, airborneFsm);

            mainFsm.AddTriggerTransition(CharacterEvent.JumpInput, CharacterState.Grounded, CharacterState.Airborne, condition: s => _context.isGrounded);
            mainFsm.AddTriggerTransition(CharacterEvent.Landed, CharacterState.Airborne, CharacterState.Grounded);

            mainFsm.SetStartState(CharacterState.Grounded);
            mainFsm.Init();
        }

        void FixedUpdate() {
            mainFsm.OnLogic();
            _context.isGrounded = IsGrounded();
            Debug.Log("isGrounded: " + _context.isGrounded);
        }

        public void Move(float horizontal) {
            _context.moveInputHorizontal = horizontal;

            if (horizontal == 0) mainFsm.Trigger(CharacterEvent.MoveInputStopped);
            else mainFsm.Trigger(CharacterEvent.MoveInputChange);
        }

        public void Jump() {
            mainFsm.Trigger(CharacterEvent.JumpInput);
        }
        void OnCollisionEnter2D(Collision2D collision) {;
            if (collision.collider.CompareTag("Ground")) {
                mainFsm.Trigger(CharacterEvent.Landed);
            }
        }
    }
}