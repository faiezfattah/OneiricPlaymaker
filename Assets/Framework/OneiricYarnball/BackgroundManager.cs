using System;
using System.IO;
using Cysharp.Threading.Tasks;
using Oneiric.Commons;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using VContainer.Unity;

namespace Oneiric.Yarnball
{
    public class BackgroundManager : MonoBehaviour
    {
        [SerializeField] Image _image;
        Loader<Sprite> _spriteLoader = new("background/");
        Loader<GameObject> _prefabLoader = new("background/");
        GameObject _instance;
        [Inject] IObjectResolver _resolver;
        public async UniTask SetBackground(string name) {
            if (name.EndsWith(".prefab")) {
                var prefab = await _prefabLoader.Load(name);
                SetBackground(prefab);
            }
            else if (name.EndsWith(".png") || name.EndsWith(".jpg") || name.EndsWith(".jpeg")) {
                var sprite = await _spriteLoader.Load(name);
                SetBackground(sprite);
            }
        }
        public void SetBackground(Sprite sprite) {
            _image.sprite = sprite;
        }
        public void SetBackground(GameObject prefab) {
            if (_instance != null) Destroy(_instance);
            _instance = _resolver.Instantiate(prefab, _image.transform);
            _instance.transform.localPosition = Vector3.zero;
        }
    }
}
