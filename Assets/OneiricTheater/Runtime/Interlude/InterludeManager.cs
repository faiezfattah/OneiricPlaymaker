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
        Interlude? _sceneDefinedInterludeInstance;
        Interlude? _functionOverrideInterludeInstance;
        public InterludeManager(Interlude fallbackInterlude, Transform parent) {
            this.parent = parent;
            
            if (fallbackInterlude == null){
                throw new System.ArgumentNullException(nameof(_fallbackInterludeInstance), "Fallback interlude prefab is not assigned on Theater.");
            }
            else if (fallbackInterlude.gameObject.scene == null && Object.Instantiate(fallbackInterlude, parent) is Interlude instance) {
                _fallbackInterludeInstance = instance;
            } else {
                var asset = Resources.Load<Interlude>("FallbackInterlude");
                if (asset == null) {
                    throw new System.ArgumentNullException(nameof(_fallbackInterludeInstance), "Fallback interlude prefab could not be found in Resources/Folder.");
                }
                _fallbackInterludeInstance = Object.Instantiate(asset, parent);
                _fallbackInterludeInstance.name = "[Resources] FallbackInterlude";
            }
            SetupInterludeIfNeeded();
        }
        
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

        internal void SetupInterludeIfNeeded() {
            if (_functionOverrideInterludeInstance != null) {
                Object.Destroy(_functionOverrideInterludeInstance.gameObject);
                _functionOverrideInterludeInstance = null;
            }

            if (_sceneDefinedInterludeInstance != null) {
                Object.Destroy(_sceneDefinedInterludeInstance.gameObject);
                _sceneDefinedInterludeInstance = null;
            }

            var interludes = Object.FindObjectsByType<Interlude>(FindObjectsSortMode.None);
            if (interludes == null) {
                return;
            }

            foreach (var interlude in interludes) {
                if (interlude == null || interlude == _fallbackInterludeInstance) continue;

                _sceneDefinedInterludeInstance = interlude;
                _sceneDefinedInterludeInstance.transform.SetParent(parent);
                break;
            }
        }
        public void SetInterlude(Interlude interlude) {
            Debug.Log("[TheaterSingleton] SetInterlude called: " + interlude.gameObject.name);
            if (_functionOverrideInterludeInstance != null && _functionOverrideInterludeInstance != interlude) {
                Object.Destroy(_functionOverrideInterludeInstance.gameObject);
            }

            var isPrefabAsset = !interlude.gameObject.scene.IsValid();
#if UNITY_EDITOR
            isPrefabAsset |= PrefabUtility.IsPartOfPrefabAsset(interlude);
#endif
            if (isPrefabAsset) {
                _functionOverrideInterludeInstance = Object.Instantiate(interlude, parent);
            }
            else {
                _functionOverrideInterludeInstance = interlude;
                _functionOverrideInterludeInstance.transform.SetParent(parent);
            }
        }

    }
}