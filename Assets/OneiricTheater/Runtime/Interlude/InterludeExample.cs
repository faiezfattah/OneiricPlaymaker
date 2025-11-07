using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Oneiric.TheaterModule {
    public class InterludeExample : Interlude {
        public override UniTask InterludeIn() {
            Debug.Log($"[{name}] " + "Interlude In");
            return UniTask.CompletedTask;
        }
        public override UniTask InterludeOut() {
            Debug.Log($"[{name}] " + "Interlude Out");
            return UniTask.CompletedTask;
        }
        public override void OnLoading(float progress) {
            Debug.Log($"[{name}] " + $"Interlude Loading... {progress * 100f}%");
        }
        public void OnDestroy() {
            Debug.Log($"[{name}] " + "Interlude Destroyed");
        }
    }
}