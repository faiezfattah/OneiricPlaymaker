using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Oneiric.Yarnball
{
    public class BackgroundManager : MonoBehaviour
    {
        [SerializeField] Image _image;
        [Inject] BackgroundAssetProvider _bgProvider;
        public async UniTask SetBackground(string name)
        {
            var sprite = await _bgProvider.Load(name);
            SetBackground(sprite);
        }
        public void SetBackground(Sprite sprite)
        {
            _image.sprite = sprite;
        }
    }
}
