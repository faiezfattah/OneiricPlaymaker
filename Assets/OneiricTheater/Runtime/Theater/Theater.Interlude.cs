using Cysharp.Threading.Tasks;
using UnityEngine;

#nullable enable

namespace Oneiric.Theater {
    public partial class Theater : MonoBehaviour {
        [SerializeField] private Interlude fallbackInterlude;
        private Interlude? _fallbackInterludeInstance;
        private Interlude? _definedInterludeInstance;

        // we use method to make it easier to extend later
        // the plan is to have 2 interlude: in and out
        internal Interlude GetInterlude() {
            if (_definedInterludeInstance != null) return _definedInterludeInstance;
            else if (_fallbackInterludeInstance != null) return _fallbackInterludeInstance;
            throw new System.InvalidOperationException("No interlude instance is available.");
        }
        internal async UniTask AnimateInInterlude() {
            var instance = GetInterlude();
            await instance.InterludeIn();
        }
        internal void OnLoadingInterlude(float progress) {
            var instance = GetInterlude();
            instance.OnLoading(progress);
        }
        internal async UniTask AnimateOutInterlude() {
            var instance = GetInterlude();
            await instance.InterludeOut();
        }
        internal void SetupInterlude() {
            if (fallbackInterlude == null)
                throw new System.ArgumentNullException(nameof(fallbackInterlude), "Fallback interlude prefab is not assigned on Theater.");

            if (_fallbackInterludeInstance != null) return;

            _fallbackInterludeInstance = Instantiate(fallbackInterlude, transform);
            SetupInterludeIfNeeded();
        }
        internal void SetupInterludeIfNeeded() {
            if (_definedInterludeInstance != null) {
                Destroy(_definedInterludeInstance.gameObject);
                _definedInterludeInstance = null;
            }

            var interludes = FindObjectsByType<Interlude>(FindObjectsSortMode.None);
            if (interludes == null) return;

            foreach (var interlude in interludes) {
                if (interlude == _fallbackInterludeInstance) continue;
                _definedInterludeInstance = interlude;
                _definedInterludeInstance.transform.SetParent(transform);
                break;
            }
        }
        internal void UpdateInterludeAfterSceneChange() {
            SetupInterludeIfNeeded();
        }
    }
}