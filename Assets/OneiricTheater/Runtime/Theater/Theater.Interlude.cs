using Cysharp.Threading.Tasks;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;


namespace Oneiric.Theater {
    public partial class TheaterSingleton : MonoBehaviour {
        [SerializeField] private Interlude fallbackInterlude;
        private Interlude _fallbackInterludeInstance;
        #nullable enable
        private Interlude? _sceneDefinedInterludeInstance;
        private Interlude? _functionOverrideInterludeInstance;
        
        internal Interlude GetInterlude() {
            if (_functionOverrideInterludeInstance != null) return _functionOverrideInterludeInstance;
            else if (_sceneDefinedInterludeInstance != null) return _sceneDefinedInterludeInstance;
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
            
            SetupInterludeIfNeeded();
        }

        internal void SetupInterlude() {
            if (fallbackInterlude == null)
                throw new System.ArgumentNullException(nameof(fallbackInterlude), "Fallback interlude prefab is not assigned on Theater.");

            if (_fallbackInterludeInstance != null) return;

            _fallbackInterludeInstance = Instantiate(fallbackInterlude, transform);
            SetupInterludeIfNeeded();
        }

        internal void SetupInterludeIfNeeded() {
            if (_functionOverrideInterludeInstance != null) {
                Destroy(_functionOverrideInterludeInstance.gameObject);
                _functionOverrideInterludeInstance = null;
            }

            if (_sceneDefinedInterludeInstance != null) {
                Destroy(_sceneDefinedInterludeInstance.gameObject);
                _sceneDefinedInterludeInstance = null;
            }

            var interludes = FindObjectsByType<Interlude>(FindObjectsSortMode.None);
            if (interludes == null) {
                return;
            }

            foreach (var interlude in interludes) {
                if (interlude == null || interlude == _fallbackInterludeInstance) continue;

                _sceneDefinedInterludeInstance = interlude;
                _sceneDefinedInterludeInstance.transform.SetParent(transform);
                break;
            }
        }
        public void SetInterlude(Interlude interlude) {
            Debug.Log("[TheaterSingleton] SetInterlude called: " + interlude.gameObject.name);
            if (_functionOverrideInterludeInstance != null && _functionOverrideInterludeInstance != interlude) {
                Destroy(_functionOverrideInterludeInstance.gameObject);
            }

            var isPrefabAsset = !interlude.gameObject.scene.IsValid();
#if UNITY_EDITOR
            isPrefabAsset |= PrefabUtility.IsPartOfPrefabAsset(interlude);
#endif
            if (isPrefabAsset) {
                _functionOverrideInterludeInstance = Instantiate(interlude, transform);
            }
            else {
                _functionOverrideInterludeInstance = interlude;
                _functionOverrideInterludeInstance.transform.SetParent(transform);
            }
        }

    }
}