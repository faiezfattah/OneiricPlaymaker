using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Oneiric.Theater {
    public class InterludeExample : Interlude {
        public override UniTask InterludeIn() {
            Debug.Log("Interlude In");
            return UniTask.CompletedTask;
        }
        public override UniTask InterludeOut() {
            Debug.Log("Interlude Out");
            return UniTask.CompletedTask;
        }
        public override void OnLoading(float progress) {
            Debug.Log($"Interlude Loading... {progress * 100f}%");
        }
    }
}