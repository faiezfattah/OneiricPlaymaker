using System;
using UnityEngine;
using UnityHFSM;

namespace Oneiric.Playmaker {
    public class CharacterContext {
        public StateMachine<CharacterState, CharacterEvent> mainFsm;
        public Rigidbody2D rigidbody2D;
        public Func<float> moveInputHorizontal;
        public Func<bool> isGrounded;
    }
}