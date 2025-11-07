using Oneiric.Playmaker.Utils;
using UnityEngine;

namespace Oneiric.Playmaker.Core {
    public interface IInteractable {
        void Interact();
        public SpriteRenderer InteractIndicator { get; set; }
        void OnFocus() {
            InteractIndicator.Enable();
        }
        void OnUnfocus() {
            InteractIndicator.Disable();
        }
    }
}