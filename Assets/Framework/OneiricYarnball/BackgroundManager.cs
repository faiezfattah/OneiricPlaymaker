using System;
using System.IO;
using Cysharp.Threading.Tasks;
using Oneiric.Commons;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using VContainer.Unity;

namespace Oneiric.Yarnball {
    public class BackgroundManager : MonoBehaviour {
        [SerializeField] Image _image;
        Loader<Sprite> _spriteLoader = new("background/");
        Loader<GameObject> _prefabLoader = new("background/");
        GameObject _instance;
        [Inject] IObjectResolver _resolver;
        string _currentName;
        public async UniTask SetBackground(string name) {
            if (_currentName == name) return;
            _currentName = name;
            
            Debug.Log($"Setting background to {name}");
            if (name.EndsWith(".prefab")) {
                var prefab = await _prefabLoader.Load(name);
                SetBackground(prefab);
            }
            else if (name.EndsWith(".png") || name.EndsWith(".jpg") || name.EndsWith(".jpeg")) {
                var sprite = await _spriteLoader.Load(name);
                SetBackground(sprite);
            }
            else {
                throw new NotImplementedException($"Unknown background type: {name}");
            }
        }
        public void SetBackground(Sprite sprite) {
            Debug.Log($"Setting background to sprite {sprite.name}");
            Cleanup();
            _image.sprite = sprite;
        }
        public void SetBackground(GameObject prefab) {
            Debug.Log($"Setting background to prefab {prefab.name}");
            Cleanup();
            _instance = _resolver.Instantiate(prefab, _image.transform);
            _instance.transform.localPosition = Vector3.zero;
        }
        void Cleanup() {
            if (_instance != null) Destroy(_instance);
        }
    }
}
