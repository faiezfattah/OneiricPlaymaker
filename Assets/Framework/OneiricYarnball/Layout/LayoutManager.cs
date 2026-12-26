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
            if (_instance != null) UnityEngine.Object.Destroy(_instance.gameObject);

            var prefab = await _loader.Load(name);

            Debug.Log($"Setting layout to prefab {prefab.name}");
            _instance = _resolver.Instantiate(prefab, _canvas.transform);
            _instance.transform.localPosition = Vector3.zero;        
        }
    }
}
