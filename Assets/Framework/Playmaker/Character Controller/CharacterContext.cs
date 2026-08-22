using System;
using UnityEngine;
using UnityHFSM;

namespace Oneiric.Playmaker {
    [Serializable]
    public class CharacterContext {
        public StateMachine<CharacterState, CharacterEvent> mainFsm;
        public Rigidbody2D rigidbody2D;
        public Animator animator;
        public SpriteRenderer spriteRenderer;
        public AnimationParams animationKeys = new();
        public float characterSpeed = 5;
        public float jumpForce = 5f;
        public float groundCastDistance = 1.1f;
        [HideInInspector] public float moveInputHorizontal;
        [HideInInspector] public bool isGrounded;
    }
    [Serializable]
    public class AnimationParams {
        public string float_VerticalSpeed = "VerticalSpeed";
        public string float_HorizontalSpeed = "HorizontalSpeed";
        public string bool_IsLeftFacing = "IsLeftFacing";
    }
}