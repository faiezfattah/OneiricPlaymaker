using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityHFSM;

namespace Oneiric.Playmaker {
    public class GroundedStateMachine : StateMachine<CharacterState, GroundedSubstate, CharacterEvent> {
        public GroundedStateMachine(CharacterContext context) : base(rememberLastState: true) {
            this.AddState(GroundedSubstate.Idle, new State<GroundedSubstate, CharacterEvent> (
                onEnter: _ => Debug.Log("entering Grounded:Idle state")
            ));
            this.AddState(GroundedSubstate.Moving, new State<GroundedSubstate, CharacterEvent>(
                onEnter: _ => Debug.Log("entering Grounded:Moving state"),
                onLogic: state => {
                    context.rigidbody2D.linearVelocityX = context.moveInputHorizontal * 5f;
                },
                needsExitTime: true,
                canExit: _ => context.rigidbody2D.linearVelocityX == 0
            ));
            this.AddTriggerTransitionFromAny(CharacterEvent.MoveInputChange,
                to: GroundedSubstate.Moving
            );
            this.AddTriggerTransitionFromAny(CharacterEvent.MoveInputStopped,
                to: GroundedSubstate.Idle
            );
            this.AddExitTriggerTransitionFromAny(CharacterEvent.JumpInput);

            AddTwoWayTransition(
                new Transition<GroundedSubstate>(
                    from: GroundedSubstate.Idle,
                    to: GroundedSubstate.Moving,
                    condition: s => context.moveInputHorizontal != 0
                )
            );

            this.SetStartState(GroundedSubstate.Idle);
        }
    }
}