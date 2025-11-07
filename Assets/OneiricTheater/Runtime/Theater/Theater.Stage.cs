using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Oneiric.TheaterModule {
    public partial class TheaterSingleton : MonoBehaviour {
        internal AdditiveStage additiveStage = new();
        internal StackedStage _loadedStackedStage = new();
        internal Stage _currentRoot;

        internal async UniTask SwitchRootInternal(string key) {
            if (_currentRoot != null && _currentRoot.key == key) {
                return;
            }
            await additiveStage.UnloadAll();
            await UnloadAllStackedStages();

            await interludeManager.AnimateInInterlude();

            var task = SceneManager.LoadSceneAsync(key, LoadSceneMode.Single);
            while (!task.isDone) {
                interludeManager.OnLoadingInterlude(task.progress);
                await UniTask.Yield();
            }

            SceneManager.SetActiveScene(SceneManager.GetSceneByName(key));
            await interludeManager.AnimateOutInterlude();

            _currentRoot = new Stage(key);
            return;
        }
        internal async UniTask OpenTheaterInternal(TheaterScope scope) {
            await additiveStage.UnloadAll();
            await UnloadAllStackedStages();

            var process = 0f;
            int processCount = scope.stagesToLoad.Count + 1;

            await SwitchRootInternal(scope.rootStage.key);
            var progress = Progress.Create<float>((value) => process = value / processCount);

            var task = additiveStage.LoadAdditiveStageAsync(scope.stagesToLoad.Select(s => s.key).ToArray());
            await task.WaitAsync(progress);
        }
        internal async UniTask UnloadAllStackedStages() {
            while (_loadedStackedStage.Count > 0) {
                var stage = _loadedStackedStage.Pop();
                await SceneManager.UnloadSceneAsync(stage.key);
            }
        }
        [ContextMenu("Debug Print Loaded Stages")]
        private void DebugPrintLoadedStages() {
            Debug.Log($"Current Root: {_currentRoot?.key ?? "null"}");
            Debug.Log("Additive Stages:");
            foreach (var stage in additiveStage.GetAllLoadedStages()) {
                Debug.Log($"- {stage.key}");
            }
            Debug.Log("Stacked Stages:");
            foreach (var stage in _loadedStackedStage.GetAllLoadedStages()) {
                Debug.Log($"- {stage.key}");
            }
        }
    }
}