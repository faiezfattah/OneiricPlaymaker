using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Oneiric.Moment {
    public class MomentPlayer : MonoBehaviour {
        public Moment moment;

        [ContextMenu("Run Set")]
        public async UniTask RunSetAsync() {
            var set = Instantiate(moment, transform);
            
            await set.InitializeAsync();

            await set.RunSetAsync();

            await set.DisposeAsync();
            
            Destroy(set.gameObject);
        }
        public void RunSet() {
            RunSetAsync().Forget();
        }
    }
}