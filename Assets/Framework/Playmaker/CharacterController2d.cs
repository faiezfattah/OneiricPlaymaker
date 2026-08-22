using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityHFSM;

namespace Oneiric.Playmaker {
    public class CharacterController2d : MonoBehaviour {
        [SerializeField] public CharacterContext context;
        StateMachine<CharacterState, CharacterEvent> mainFsm;
        bool IsGrounded() {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, context.groundCastDistance, LayerMask.GetMask("Ground"));
            return hit.collider != null;
        }
        void OnEnable() {
            mainFsm = new StateMachine<CharacterState, CharacterEvent>();
            context.mainFsm = mainFsm;

            var groundedFsm = new GroundedStateMachine(context);
            var airborneFsm = new AirborneStateMachine(context);

            mainFsm.AddState(CharacterState.Grounded, groundedFsm);
            mainFsm.AddState(CharacterState.Airborne, airborneFsm);

            mainFsm.AddTriggerTransition(
                trigger: CharacterEvent.JumpInput,
                from: CharacterState.Grounded,
                to: CharacterState.Airborne,
                condition: s => context.isGrounded);

            mainFsm.AddTriggerTransition(
                trigger: CharacterEvent.Landed,
                from: CharacterState.Airborne,
                to: CharacterState.Grounded
            );

            mainFsm.SetStartState(CharacterState.Grounded);
            mainFsm.Init();
        }

        void FixedUpdate() {
            mainFsm.OnLogic();
            context.isGrounded = IsGrounded();
        }
        void Update() {
            context.animator.SetFloat(context.animationKeys.float_HorizontalSpeed, Mathf.Abs(context.moveInputHorizontal));
            context.animator.SetFloat(context.animationKeys.float_VerticalSpeed, context.rigidbody2D.linearVelocityY);
            // switch (context.moveInputHorizontal) {
            //     case < 0:
            //         context.animator.SetBool(context.animationKeys.bool_IsLeftFacing, true);
            //         break;
            //     case > 0:
            //         context.animator.SetBool(context.animationKeys.bool_IsLeftFacing, false);
            //         break;
            //     // case 0: no change
            // }

        }
        public void TriggerAnimation(string triggerName) {
            context.animator.SetTrigger(triggerName);
        }
        public void Move(float horizontal) {
            context.moveInputHorizontal = horizontal;
            context.spriteRenderer.flipX = horizontal switch {
                > 0 => true,
                < 0 => false,
                _ => context.spriteRenderer.flipX
            };

            mainFsm.Trigger(CharacterEvent.MoveInputChange);
        }

        public void Jump() {
            mainFsm.Trigger(CharacterEvent.JumpInput);
        }
        void OnCollisionEnter2D(Collision2D collision) {
            ;
            if (collision.collider.CompareTag("Ground")) {
                mainFsm.Trigger(CharacterEvent.Landed);
            }
        }
#if UNITY_EDITOR
        [ContextMenu("Ground Player")]
        public void GroundPlayer() {
            var hit = Physics2D.Raycast(transform.position, Vector2.down, 1000f, LayerMask.GetMask("Ground"));
            if (hit.collider != null) {
                transform.position = hit.point + Vector2.up * GetComponent<Collider2D>().bounds.extents.y;
            }
        }
#endif
    }
}