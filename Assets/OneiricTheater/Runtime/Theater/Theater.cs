using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Oneiric.Theater {
    public partial class Theater : MonoBehaviour {
        public static UniTask<TheaterResult<Stage>> LoadStage(string key) {
            return Instance.LoadStageInternal(key);
        }
        public static TheaterResult SetFixture(string key) {
            return Instance.SetFixtureInternal(key);
        }
        public static TheaterResult SetFixtures(params string[] keys) {
            return Instance.SetFixturesInternal(keys);
        }

    }
}