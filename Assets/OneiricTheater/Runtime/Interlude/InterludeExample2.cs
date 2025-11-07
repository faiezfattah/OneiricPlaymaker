using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Oneiric.TheaterModule {
    public class InterludeExample2 : Interlude {
        public override UniTask InterludeIn() {
            Debug.Log("[Interlude 2] Interlude In");
            return UniTask.CompletedTask;
        }
        public override UniTask InterludeOut() {
            Debug.Log("[Interlude 2] Interlude Out");
            return UniTask.CompletedTask;
        }
        public override void OnLoading(float progress) {
            Debug.Log($"[Interlude 2] Interlude Loading... {progress * 100f}%");
        }
    }
}