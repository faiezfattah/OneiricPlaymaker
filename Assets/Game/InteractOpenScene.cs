using Oneiric.Playmaker.Core;
using Oneiric.Theater;
using UnityEngine;

namespace Game {
    public class InteractOpenScene : MonoBehaviour, IInteractable {
        public string sceneKey;
        public void Interact() {
            Theater.SwitchRoot(sceneKey);
        }
    }
}