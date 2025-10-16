using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Oneiric.Theater {
    public partial class Theater : MonoBehaviour {
        internal static Stage CurrentStage = null;

        internal async UniTask<TheaterResult<Stage>> LoadStageInternal(string key) {
            if (CurrentStage != null && CurrentStage.key == key) {
                return new TheaterResult<Stage>(TheaterResultCode.StageAlreadyLoaded);
            }

            await AnimateInInterlude();

            var task = SceneManager.LoadSceneAsync(key, LoadSceneMode.Single);

            while (!task.isDone) {
                OnLoadingInterlude(task.progress);
                await UniTask.Yield();
            }
            await UniTask.WaitForSeconds(3);

            await AnimateOutInterlude();

            UpdateInterludeAfterSceneChange();

            var stage = new Stage(key);
            CurrentStage = stage;

            return new TheaterResult<Stage>(stage);
        }
    }
}