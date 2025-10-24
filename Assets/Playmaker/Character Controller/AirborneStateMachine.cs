using UnityEngine;
using UnityHFSM;

namespace Oneiric.Playmaker {
    public class AirborneStateMachine : StateMachine<CharacterState, AirborneSubstate, CharacterEvent> {
        public AirborneStateMachine(CharacterContext context) : base() {
            AddState(AirborneSubstate.Ascend, new State<AirborneSubstate>(
                onEnter: _ => {
                    Debug.Log("entered Airborne:Ascend");
                    context.rigidbody2D.linearVelocityY = 5f; 
                    // _wasAscending = true;
                },
                onLogic: _ => {
                    context.rigidbody2D.linearVelocityX = context.moveInputHorizontal() * 5f;
                },
                needsExitTime: true,
                canExit: s => context.rigidbody2D.linearVelocityY <= 0
            ));
            AddState(AirborneSubstate.Descend, new State<AirborneSubstate>(
                onEnter: _ => {
                    Debug.Log("entered Airborne:Descend");
                    // _coyoteTimer = 0;
                },
                onLogic: state => {
                    context.rigidbody2D.linearVelocityX = context.moveInputHorizontal() * 5f;
                    // _coyoteTimer += Time.deltaTime;
                    // _hasCoyote = _coyoteTimer <= _coyote && _wasAscending;
                    if (context.isGrounded()) Trigger(CharacterEvent.Landed);
                },
                onExit: s => {
                    // _hasCoyote = false;
                    // _wasAscending = false;
                }
            ));

            // falling
            this.AddTransitionFromAny(
                to: AirborneSubstate.Descend,
                condition: s => !context.isGrounded()
            );

            // jumping
            this.AddTriggerTransitionFromAny(
                CharacterEvent.JumpInput,
                to: AirborneSubstate.Ascend,
                condition: s => context.isGrounded()
            );
            // this.AddTransitionFromAny(
            //     to: AirborneSubstate.Descend,
            // );

            // coyote
            // this.AddTriggerTransition(CharacterEvent.JumpInput, new Transition<AirborneSubstate>(
            //     from: AirborneSubstate.Descend,
            //     to: AirborneSubstate.Ascend,
            //     condition: s => _hasCoyote
            // ));
            this.AddExitTriggerTransitionFromAny(CharacterEvent.Landed);
            SetStartState(AirborneSubstate.Ascend);
        }
    }
}