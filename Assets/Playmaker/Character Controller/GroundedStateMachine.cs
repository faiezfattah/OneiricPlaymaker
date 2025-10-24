using UnityEngine;
using UnityHFSM;

namespace Oneiric.Playmaker {
    public class GroundedStateMachine : StateMachine<CharacterState, GroundedSubstate, CharacterEvent> {
        public GroundedStateMachine(CharacterContext context) : base() {
            this.AddState(GroundedSubstate.Idle, new State<GroundedSubstate, CharacterEvent> (
                onEnter: _ => Debug.Log("entering idle state")
            ));
            this.AddState(GroundedSubstate.Moving, new State<GroundedSubstate, CharacterEvent>(
                onEnter: _ => Debug.Log("entering moving state"),
                onLogic: state => {
                    context.rigidbody2D.linearVelocityX = context.moveInputHorizontal() * 5f;
                }
            ));
            this.AddTwoWayTriggerTransition(
                CharacterEvent.MoveInput,
                new Transition<GroundedSubstate>(
                    from: GroundedSubstate.Idle,
                    to: GroundedSubstate.Moving,
                    condition: _ => context.moveInputHorizontal() != 0
                )
            );
            this.AddExitTriggerTransitionFromAny(CharacterEvent.JumpInput);
            this.AddTriggerTransition(CharacterEvent.MoveInputStopped, GroundedSubstate.Moving, GroundedSubstate.Idle);
            this.AddTriggerTransitionFromAny(CharacterEvent.Landed, GroundedSubstate.Idle, condition: (s) => context.moveInputHorizontal() == 0);
            this.AddTriggerTransitionFromAny(CharacterEvent.Landed, GroundedSubstate.Moving, condition: s => context.moveInputHorizontal() > 0);
            this.SetStartState(GroundedSubstate.Idle);
        }
    }
}