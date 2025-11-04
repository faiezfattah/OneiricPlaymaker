using UnityEngine;

namespace Oneiric.Playmaker.Utils {
    public static class BehaviourExtension {
        public static void Enable(this UnityEngine.Object behaviour) {
            ((Behaviour)behaviour).enabled = true;
        }
        public static void Disable(this UnityEngine.Object behaviour) {
            ((Behaviour)behaviour).enabled = false;
        }
    }
}