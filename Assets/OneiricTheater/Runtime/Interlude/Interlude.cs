using UnityEngine;

namespace Oneiric.Theater {
    public abstract class Interlude : MonoBehaviour {
        public virtual void InterludeIn() { }
        public virtual void InterludeOut() { }
        public virtual void OnLoading(float progress) { }     
    }
}