using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Oneiric.Theater {
    public abstract class Interlude : MonoBehaviour {
        public virtual UniTask InterludeIn() => UniTask.CompletedTask;
        public virtual UniTask InterludeOut() => UniTask.CompletedTask;
        public virtual void OnLoading(float progress) { }     
    }
}