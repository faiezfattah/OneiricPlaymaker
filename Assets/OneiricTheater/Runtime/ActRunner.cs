using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Oneiric.Theater {
    public class ActRunner : MonoBehaviour {
        public Act set;

        [ContextMenu("Run Set")]
        public async UniTask RunSet() {
            await using var set = Instantiate(this.set);
            set.transform.parent = this.transform;
            
            await set.InitializeAsync();

            await set.RunSet();
            
            Destroy(set.gameObject);
        }

    }
}