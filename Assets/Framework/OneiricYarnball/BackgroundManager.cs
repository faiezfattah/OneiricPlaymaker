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
        [Inject] IObjectResolver _resolver;
        string _currentName;
        public async UniTask SetBackground(string name) {
            if (_currentName == name) return;
            _currentName = name;
            
            if (name.EndsWith(".png") || name.EndsWith(".jpg") || name.EndsWith(".jpeg")) {
                var sprite = await _spriteLoader.Load(name);
                SetBackground(sprite);
            }
            else {
                throw new NotImplementedException($"Unknown background type: {name}");
            }
        }
        public void SetBackground(Sprite sprite) {
            Debug.Log($"Setting background to sprite {sprite.name}");
            _image.sprite = sprite;
        }
    }
}
