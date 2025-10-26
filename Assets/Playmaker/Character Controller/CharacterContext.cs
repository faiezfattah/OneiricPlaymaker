using System;
using UnityEngine;
using UnityHFSM;

namespace Oneiric.Playmaker {
    [Serializable]
    public class CharacterContext {
        public StateMachine<CharacterState, CharacterEvent> mainFsm;
        public Rigidbody2D rigidbody2D;
        public float characterSpeed = 5;
        public float jumpForce = 5f;
        public float groundCastDistance = 1.1f;
        [HideInInspector] public float moveInputHorizontal;
        [HideInInspector] public bool isGrounded;
    }
}