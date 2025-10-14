using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Oneiric.Theater {
    public partial class Theater : MonoBehaviour {
        internal static Stage? CurrentStage = null;

        internal async UniTask<TheaterResult<Stage>> LoadStageInternal(string key) {
            if (CurrentStage.HasValue && CurrentStage.Value.key == key) {
                return new TheaterResult<Stage>(TheaterResultCode.StageAlreadyLoaded);
            }
            if (CurrentStage.HasValue) {
                await CurrentStage.Value.DisposeInternal();
            }

            await SceneManager.LoadSceneAsync(key, LoadSceneMode.Single);
            
            var stage = new Stage(key);
            CurrentStage = stage;

            return new TheaterResult<Stage>(stage);
        }

        internal async UniTask<TheaterResult<Set>> LoadSetInternal(string key) {
            await SceneManager.LoadSceneAsync(key, LoadSceneMode.Additive);
            var set = new Set(key);
            return new TheaterResult<Set>(set);
        }
        internal async UniTask<TheaterResult<Set>> LoadSetUnstackedInternal(string key) {
            await SceneManager.LoadSceneAsync(key, LoadSceneMode.Additive);
            var set = new Set(key);
            return new TheaterResult<Set>(set);
        }
        internal async UniTask<TheaterResult> UnloadSetInternal(Set set) {
            if (!string.IsNullOrEmpty(set.key)) {
                await SceneManager.UnloadSceneAsync(set.key);
                set = new Set();
                return new TheaterResult(TheaterResultCode.Success);
            } else {
                return new TheaterResult(TheaterResultCode.UnloadingUnloadedSet);
            }
        }
    }
}