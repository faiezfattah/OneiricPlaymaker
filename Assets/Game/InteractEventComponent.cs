using Oneiric.Playmaker.Core;
using UnityEngine;
using UnityEngine.Events;

namespace Game {
    public class InteractEventComponent : MonoBehaviour, IInteractable {
        public UnityEvent OnInteract;
        [field: SerializeField]
        public SpriteRenderer InteractIndicator { get; set; }
        public void Interact() {
            OnInteract.Invoke();
        }
    }
}