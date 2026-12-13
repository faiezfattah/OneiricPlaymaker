using UnityEngine;
using UnityEngine.UI;

namespace Oneiric.Yarnball
{
    public class BackgroundManager : MonoBehaviour
    {
        [SerializeField] Image _image;
        public void SetBackground(Sprite sprite)
        {
            _image.sprite = sprite;
        }
    }
}