using Alchemy.Inspector;
using UnityEngine;
using UnityEngine.Events;

namespace Oneiric.Yarnball {
    public class Decoration : MonoBehaviour {
        public UnityEvent OnActivate;
        // public UnityEvent<string> OnMessage; // we could not set what kind of message on the editor. plan for future support

        [Button]
        public void Activate() {
            Debug.Log($"Activating deco: {name}");
            OnActivate?.Invoke();
        }
        // public void Message(string text) {
        //     OnMessage?.Invoke(text);
        // }
        
    }
}
