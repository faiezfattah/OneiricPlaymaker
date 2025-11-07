using UnityEngine;

namespace Oneiric.Playmaker.Utils {
    public static class BehaviourExtension {
        public static void Enable(this Behaviour behaviour) {
            behaviour.enabled = true;
        }
        public static void Disable(this Behaviour behaviour) {
            behaviour.enabled = false;
        }
        public static void Enable(this Renderer renderer) {
            renderer.enabled = true;
        }
        public static void Disable(this Renderer renderer) {
            renderer.enabled = false;
        }
        public static void Enable(this GameObject gameObject) {
            gameObject.SetActive(true);
        }
        public static void Disable(this GameObject gameObject) {
            gameObject.SetActive(false);
        }
    }
}