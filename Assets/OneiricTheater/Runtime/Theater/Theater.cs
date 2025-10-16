using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Oneiric.Theater {
    public partial class Theater : MonoBehaviour {
        public static UniTask<TheaterResult<Stage>> LoadStage(string key) {
            return Instance.LoadStageInternal(key);
        }

    }
}