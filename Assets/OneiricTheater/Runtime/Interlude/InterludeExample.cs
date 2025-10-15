using UnityEngine;

namespace Oneiric.Theater {
    public class InterludeExample : Interlude {
        public override void InterludeIn() {
            Debug.Log("Interlude In");
        }
        public override void InterludeOut() {
            Debug.Log("Interlude Out");
        }
        public override void OnLoading(float progress) {
            Debug.Log($"Interlude Loading... {progress * 100f}%");
        }
    }
}