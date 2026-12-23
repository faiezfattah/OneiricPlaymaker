using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace Oneiric.Commons
{
    public class Loader<T> {
        readonly string _prefix;
        readonly string _suffix;
        List<string> _loaded = new();
        public Loader(string prefix, string suffix = "") {
            _prefix = prefix;
            _suffix = suffix;
        }
        public void Release(string key) {
            if (!_loaded.Remove(key)) return;

            Addressables.Release(key);
        }

        public void ReleaseAll() {
            foreach (var key in _loaded) {
                Addressables.Release(key);
            }

            _loaded.Clear();
        }

        public virtual async UniTask<T> Load(string key, CancellationToken token = default) {
            return await Addressables
                .LoadAssetAsync<T>(_prefix + key + _suffix)
                .WithCancellation(token);
        }
    }
    public class PrefabLoader<T> where T : Component {
        Loader<GameObject> _loader;
        public PrefabLoader(string prefix) {
            _loader = new Loader<GameObject>(prefix, ".prefab");
        }

        public async UniTask<T> Load(string key, CancellationToken token = default) {
            var prefab = await _loader.Load(key, token);
            return prefab.GetComponent<T>();
        }
    }
}
