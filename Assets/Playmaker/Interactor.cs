using Oneiric.Playmaker.Core;
using UnityEngine;

namespace Oneiirc.Playmaker {
    public class Interactor : MonoBehaviour {
        [SerializeField] float interactRange = 1.5f;
        [ContextMenu("Interact")]
        public void Interact() {
            var hit = Physics2D.OverlapCircleAll(transform.position, interactRange);

            foreach (var collider in hit) {
                var interactable = collider.GetComponent<IInteractable>();
                if (interactable != null) {
                    interactable.Interact();
                    break;
                }
            }
        }
        public void OnDrawGizmosSelected() {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactRange);
        }
    }
}