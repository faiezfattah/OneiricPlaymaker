using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Oneiric.Theater {
    public partial class Theater : MonoBehaviour {
        internal List<Stage> _loadedStage = new();
        internal Stack<Stage> _loadedStackedStage = new();
        internal static Stage CurrentStage = null;

        internal async UniTaskVoid LoadStageInternal(string key) {
            if (CurrentStage != null && CurrentStage.key == key) {
                return;
            }
            _loadedStage.Clear();

            await AnimateInInterlude();

            var task = StageOperation.Create(key);

            while (!task.isDone) {
                OnLoadingInterlude(task.progress);
                await UniTask.Yield();
            }

            await AnimateOutInterlude();

            UpdateInterludeAfterSceneChange();

            CurrentStage = task.GetStage();
            _loadedStage.Add(CurrentStage);

            return;
        }

        internal async UniTaskVoid LoadMultiScenesInternal(params string[] sceneNames) {
            var task = MultiStageOperation.Create(sceneNames);
            _loadedStage.Clear();

            await AnimateInInterlude();

            while (!task.isDone) {
                OnLoadingInterlude(task.progress);
                await UniTask.Yield();
            }
            _loadedStage.AddRange(task.GetStages());

            await AnimateOutInterlude();
            UpdateInterludeAfterSceneChange();
        }
        internal async UniTaskVoid UnloadScene(string sceneName) {
            if (Instance._loadedStage.Count == 1) {
                Debug.LogWarning("Cannot unload the last loaded stage.");
                return;
            }
            
            var task = SceneManager.UnloadSceneAsync(sceneName);
            await task;
            var stage = _loadedStage.Find(x => x.key == sceneName);
            if (stage != null) {
                _loadedStage.Remove(stage);
            }
        }
    }
}