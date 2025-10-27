using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Triggers;
using Mono.Cecil;


#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

#nullable enable

namespace Oneiric.Theater {
    public class InterludeManager {
        Transform parent;
        Interlude _fallbackInterludeInstance;
        public InterludeManager(Interlude fallbackInterlude, Transform parent) {
            this.parent = parent;

            if (fallbackInterlude == null) {
                throw new System.ArgumentNullException(nameof(_fallbackInterludeInstance), "Fallback interlude prefab is not assigned on the Theater.");
            }

            _fallbackInterludeInstance = fallbackInterlude;
            _sceneDefinedInterludeInstance = null;
            _functionOverrideInterludeInstance = null;

            SearchSceneDefinedInterlude();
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

            Reset();
        }

        internal void Reset() {
            if (_functionOverrideInterludeInstance != null) {
                Object.Destroy(_functionOverrideInterludeInstance.gameObject);
                _functionOverrideInterludeInstance = null;
            }

            if (_sceneDefinedInterludeInstance != null) {
                Object.Destroy(_sceneDefinedInterludeInstance.gameObject);
                _sceneDefinedInterludeInstance = null;
            }

            SearchSceneDefinedInterlude();
        }


        Interlude? _sceneDefinedInterludeInstance;
        Interlude? _functionOverrideInterludeInstance;

        internal Interlude GetInterlude() {
            if (_functionOverrideInterludeInstance != null) return _functionOverrideInterludeInstance;
            else if (_sceneDefinedInterludeInstance != null) return _sceneDefinedInterludeInstance;

            return _fallbackInterludeInstance;
        }

        public void SetInterlude(Interlude interlude) {
            Debug.Log("[TheaterSingleton] SetInterlude called: " + interlude.gameObject.name);
            if (_functionOverrideInterludeInstance != null && _functionOverrideInterludeInstance != interlude) {
                Object.Destroy(_functionOverrideInterludeInstance.gameObject);
            }

            var isPrefabAsset = !interlude.gameObject.scene.IsValid();
            if (isPrefabAsset) {
                _functionOverrideInterludeInstance = Object.Instantiate(interlude, parent);
            }
            else {
                _functionOverrideInterludeInstance = interlude;
                _functionOverrideInterludeInstance.transform.SetParent(parent);
            }
        }
        
        internal void SearchSceneDefinedInterlude() {
            var interludes = Object.FindObjectsByType<Interlude>(FindObjectsSortMode.None);
            if (interludes == null) {
                return;
            }

            foreach (var interlude in interludes) {
                if (interlude == _fallbackInterludeInstance) continue;
                // if (interlude.gameObject.scene != Theater.CurrentRoot.scene) continue // not supported yet

                _sceneDefinedInterludeInstance = interlude;
                _sceneDefinedInterludeInstance.transform.SetParent(parent);
                break;
            }
        }

    }
}