using Oneiric.Playmaker.Core;
using UnityEngine;

namespace Oneiirc.Playmaker {
    public class Interactor : MonoBehaviour {
        [SerializeField] float interactRange = 1.5f;
        public void CastInteract() {
            Debug.Log("Casting interact");
            var hit = Physics2D.OverlapCircleAll(transform.position, interactRange);

            foreach (var collider in hit) {
                var interactable = collider.GetComponent<IInteractable>();
                if (interactable != null) {
                    interactable.Interact();
                    break;
                }
            }
        }
    }
}