using System;
using System.IO;
using Cysharp.Threading.Tasks;
using Oneiric.Commons;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Oneiric.Yarnball {
    public class LayoutManager {
        PrefabLoader<Layout> _loader = new("layout/");
        Layout _instance;
        [Inject] IObjectResolver _resolver;
        [Inject] Canvas _canvas;
        string _currentName;
        public async UniTask SetLayout(string name) {          
            if (_currentName == name) return;
            _currentName = name;

            var prefab = await _loader.Load(name);
            SetLayout(prefab);
        }
        public void SetLayout(Layout prefab) {
            Debug.Log($"Setting layout to prefab {prefab.name}");
            Cleanup();
            _instance = _resolver.Instantiate(prefab, _canvas.transform);
            _instance.transform.localPosition = Vector3.zero;
        }
        void Cleanup() {
            if (_instance != null) UnityEngine.Object.Destroy(_instance);
        }
    }
}
