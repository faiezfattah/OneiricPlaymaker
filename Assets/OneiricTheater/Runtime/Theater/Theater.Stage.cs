using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable enable
namespace Oneiric.TheaterModule {
    public partial class TheaterSingleton : MonoBehaviour {
        internal AdditiveStage additiveStage = new();
        internal StackedStage _loadedStackedStage = new();
        internal Stage _currentRoot;
        internal TheaterContext? _currentCtx { get; private set; }

        internal async UniTask SwitchRootInternal(string key, TheaterContext? ctx = null) {
            if (_currentRoot != null && _currentRoot.key == key) return;
            
            _currentCtx = ctx;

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
        internal async UniTask SwitchTheaterInternal(TheaterContext ctx) {
            _currentCtx = ctx;

            await SwitchRootInternal(_currentCtx.Root.key, ctx);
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