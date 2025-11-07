using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
namespace Oneiric.TheaterModule {
    public class FallbackInterlude : Interlude {
        [SerializeField]
        public Image coverImage;
        public Text loadingText;
        void Awake() {
            coverImage.gameObject.SetActive(false);
            TweenPosition(coverImage, coverImage.rectTransform.rect.height).Forget();  
        }
        public override UniTask InterludeIn() {
            loadingText.text = "Loading... 0%";

            coverImage.gameObject.SetActive(true);
            return TweenPosition(coverImage, 0);
        }
        public override async UniTask InterludeOut() {
            await TweenPosition(coverImage, coverImage.rectTransform.rect.height);
            coverImage.gameObject.SetActive(false);
        }

        public override void OnLoading(float progress) {
            loadingText.text = $"Loading... {progress * 100f}%";
        }
        
        async UniTask TweenPosition(Image coverImage, float to) {
            var rect = coverImage.rectTransform;
            var start = rect.anchoredPosition;
            var duration = 0.5f;
            var elapsed = 0f;

            while (elapsed < duration) {
                elapsed += Time.unscaledDeltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                var y = Mathf.Lerp(start.y, to, t);
                rect.anchoredPosition = new Vector2(start.x, y);
                await UniTask.Yield(PlayerLoopTiming.Update);
            }

            rect.anchoredPosition = new Vector2(start.x, to);
        }
    }
}