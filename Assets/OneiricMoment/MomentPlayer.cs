using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Oneiric.Moment {
    public class MomentPlayer : MonoBehaviour {
        public Moment moment;

        [ContextMenu("Run Set")]
        public async UniTask RunSet() {
            await using var set = Instantiate(moment);
            set.transform.parent = transform;
            
            await set.InitializeAsync();

            await set.RunSet();
            
            Destroy(set.gameObject);
        }

    }
}