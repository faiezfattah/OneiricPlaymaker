using Oneiric.Playmaker.Core;
using UnityEngine;


namespace Oneiric.Playmaker {
    public class Interactor : MonoBehaviour {
        // todo: remove this. 
        // quick patch for DuniaSiMeng
        public static bool IsEnabled;
        [SerializeField] float interactRange = 1.5f;
        CircleCollider2D _collider;
#nullable enable
        IInteractable? _currentInteractable;

        [ContextMenu("Interact")]
        public void Interact() {
            if (!IsEnabled) return;
            _currentInteractable?.Interact();
        }
        void RecalculateNearest() {
            var hit = Physics2D.OverlapCircleAll(transform.position, interactRange);
            Collider2D? closestCollider = null;
            float closestSqrDist = float.MaxValue;

            foreach (var collider in hit) {
                if (collider.TryGetComponent<IInteractable>(out _)) {
                    float sqrDist = (collider.transform.position - transform.position).sqrMagnitude;
                    if (sqrDist < closestSqrDist) {
                        closestSqrDist = sqrDist;
                        closestCollider = collider;
                    }
                }
            }
            if (closestCollider != null &&
                closestCollider.TryGetComponent<IInteractable>(out var interactable)) {
                if (_currentInteractable != interactable) {
                    _currentInteractable?.OnUnfocus();
                    _currentInteractable = interactable;
                    _currentInteractable.OnFocus();
                }
            } else {
                _currentInteractable?.OnUnfocus();
                _currentInteractable = null;
            }
        }
        void OnTriggerEnter2D(Collider2D collision) {
            if (collision.TryGetComponent<IInteractable>(out var interactable)) {
                RecalculateNearest();
            }
        }
        void OnTriggerExit2D(Collider2D collision) {
            if (collision.TryGetComponent<IInteractable>(out var interactable)) {
                RecalculateNearest();
            }
        }
        void OnValidate() {
            TryGetComponent<CircleCollider2D>(out _collider);
            if (_collider != null &&
                _collider.isTrigger &&
                _collider.radius == interactRange) {
                return;
            }
            _collider = gameObject.AddComponent<CircleCollider2D>();
            _collider.isTrigger = true;
            _collider.radius = interactRange;
        }
        public void OnDrawGizmosSelected() {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactRange);
        }
    }
}