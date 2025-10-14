using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Oneiric.Theater {
    public partial class Theater : MonoBehaviour {
        public static UniTask<TheaterResult<Stage>> LoadStage(string key) {
            return Instance.LoadStageInternal(key);
        }
        public static UniTask<TheaterResult<Set>> LoadSet(string key) {
            return Instance.LoadSetInternal(key);
        }
        public static UniTask<TheaterResult<Set>> LoadSetUnstacked(string key)
        {
            return Instance.LoadSetUnstackedInternal(key);
        }
        public static UniTask<TheaterResult> UnloadSet(Set set) {
            return Instance.UnloadSetInternal(set);
        }
    }
}