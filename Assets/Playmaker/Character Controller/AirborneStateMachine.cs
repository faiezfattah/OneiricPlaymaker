using UnityEngine;
using UnityHFSM;

namespace Oneiric.Playmaker {
    public class AirborneStateMachine : StateMachine<CharacterState, AirborneSubstate, CharacterEvent> {
        public AirborneStateMachine(CharacterContext context) : base() {
            AddState(AirborneSubstate.Ascend, new State<AirborneSubstate>(
                onEnter: _ => {
                    context.rigidbody2D.linearVelocityY = context.jumpForce;
                },
                onLogic: _ => {
                    context.rigidbody2D.linearVelocityX = context.moveInputHorizontal * context.characterSpeed;
                },
                needsExitTime: true,
                canExit: s => context.isGrounded
            ));
            AddState(AirborneSubstate.Descend, new State<AirborneSubstate>(
                onEnter: _ => {
                },
                onLogic: state => {
                    context.rigidbody2D.linearVelocityX = context.moveInputHorizontal * context.characterSpeed;
                }
            ));

            // falling
            this.AddTriggerTransitionFromAny(
                trigger: CharacterEvent.JumpInput,
                to: AirborneSubstate.Ascend,
                condition: s => context.isGrounded
            );

            // jumping
            this.AddTransitionFromAny(
                to: AirborneSubstate.Descend,
                condition: s => !context.isGrounded
            );
            this.AddExitTriggerTransitionFromAny(CharacterEvent.Landed);
        }
    }
}