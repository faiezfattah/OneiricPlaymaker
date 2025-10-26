using Oneiric.Playmaker.Core;
using Oneiric.Theater;
using UnityEngine;

namespace Game {
    public class InteractOpenScene : MonoBehaviour, IInteractable {
        public void Interact() {
            Theater.SwitchRoot("Scene2");
        }
    }
}