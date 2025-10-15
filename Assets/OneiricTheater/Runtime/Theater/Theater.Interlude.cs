using UnityEngine;

namespace Oneiric.Theater {
    public partial class Theater : MonoBehaviour {
        [SerializeField] private Interlude fallbackInterlude;
        private Interlude _fallbackInterludeInstance;


        // we use method to make it easier to extend later
        // the plan is to have 2 interlude: in and out
        internal static Interlude GetInterlude() {
            return Instance._fallbackInterludeInstance;
        }
        internal void SetupInterlude() {
            _fallbackInterludeInstance = Instantiate(fallbackInterlude, transform);
        }
    }
}