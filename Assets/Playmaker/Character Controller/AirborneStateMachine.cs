using UnityEngine;
using UnityHFSM;

namespace Oneiric.Playmaker {
    public class AirborneStateMachine : StateMachine<CharacterState, AirborneSubstate, CharacterEvent> {
        public AirborneStateMachine(CharacterContext context) : base() {
            AddState(AirborneSubstate.Ascend, new State<AirborneSubstate>(
                onEnter: _ => context.rigidbody2D.linearVelocityY = 5f,
                onLogic: _ => {
                    context.rigidbody2D.linearVelocityX = context.moveInputHorizontal() * 5f;
                }
            ));
            AddState(AirborneSubstate.Descend, new State<AirborneSubstate>(
                onLogic: state => {
                    context.rigidbody2D.linearVelocityX = context.moveInputHorizontal() * 5f;
                    if (context.rigidbody2D.linearVelocityY < 0.05f) context.mainFsm.Trigger(CharacterEvent.Landed);
                }
            ));

            AddTransition(new Transition<AirborneSubstate>(
                    from: AirborneSubstate.Ascend,
                    to: AirborneSubstate.Descend,
                    condition: _ => context.rigidbody2D.linearVelocityX <= 0f
                )
            );
            this.AddExitTriggerTransitionFromAny(CharacterEvent.Landed);
            SetStartState(AirborneSubstate.Ascend);
        }
    }
}