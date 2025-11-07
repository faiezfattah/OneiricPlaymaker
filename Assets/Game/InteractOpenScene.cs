using Oneiric.Playmaker.Core;
using Oneiric.TheaterModule;
using UnityEngine;

namespace Game {
    public class InteractOpenScene : MonoBehaviour, IInteractable {
        public string sceneKey;
        [field: SerializeField]
        public SpriteRenderer InteractIndicator { get; set; }
        public void Interact() {
            Theater.SwitchRoot(sceneKey);
        }
    }
}