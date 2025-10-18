using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using PlasticGui.CloudDrive;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Oneiric.Theater {
    public partial class TheaterSingleton : MonoBehaviour {
        internal List<Stage> _loadedAdditiveStage = new();
        internal Stack<Stage> _loadedStackedStage = new();
        internal Stage _currentRoot;

        internal async UniTask SwitchRootInternal(string key) {
            if (_currentRoot != null && _currentRoot.key == key) {
                return;
            }
            await UnloadAllAdditiveStages();
            await UnloadAllStackedStages();

            await AnimateInInterlude();

            Debug.Log("[TheaterSingleton] Switching Root ");
            var task = SceneManager.LoadSceneAsync(key, LoadSceneMode.Single);

            while (!task.isDone) {
                OnLoadingInterlude(task.progress);
                await UniTask.Yield();
            }
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(key));
            await AnimateOutInterlude();

            Debug.Log("[TheaterSingleton] Switching Root Complete, loaded additive stages: " + _loadedAdditiveStage.Count);

            _currentRoot = new Stage(key);
            return;
        }
        internal async UniTask OpenTheaterInternal(TheaterScope scope) {
            await UnloadAllAdditiveStages();
            await UnloadAllStackedStages();

            var process = 0f;
            int processCount = scope.stagesToLoad.Count + 1;

            await SwitchRootInternal(scope.rootStage.key);
            var progress = Progress.Create<float>((value) => process = value / processCount);
            
            var loadTasks = new List<UniTask>();
            foreach (var stage in scope.stagesToLoad) {
                loadTasks.Add(LoadAdditiveStageInternal(stage.key));
            }
        }
        internal async UniTask LoadAdditiveStageInternal(string key) {
            // check if already loaded
            if (_loadedAdditiveStage.Exists(s => s.key == key)) {
                return;
            }
            // check if already in stacked stages
            foreach (var stage in _loadedStackedStage) {
                if (stage.key == key) {
                    return;
                }
            }

            await SceneManager.LoadSceneAsync(key, LoadSceneMode.Additive);

            _loadedAdditiveStage.Add(new Stage(key));

            return;
        }
        internal async UniTask LoadAdditiveStageInternal(params string[] keys) {
            var loadTasks = new List<UniTask>();
            foreach (var key in keys) {
                // check if already loaded
                if (_loadedAdditiveStage.Exists(s => s.key == key)) {
                    Debug.Log($"[TheaterSingleton] Stage with key {key} is already loaded as additive stage. Skipping additive load.");
                    continue;
                }
                if (_loadedStackedStage.Any(stage => stage.key == key)) {
                    Debug.LogWarning($"[TheaterSingleton] Stage with key {key} is already loaded as stacked stage. Skipping additive load.");
                    continue;
                }

                loadTasks.Add(SceneManager.LoadSceneAsync(key, LoadSceneMode.Additive).ToUniTask().ContinueWith(() => {
                    _loadedAdditiveStage.Add(new Stage(key));
                }));
            }
            await UniTask.WhenAll(loadTasks);
        }
        internal async UniTask UnloadAdditiveStageInternal(string key) {
            var stage = _loadedAdditiveStage.Find(s => s.key == key);
            if (stage == null) {
                return;
            }

            await SceneManager.UnloadSceneAsync(key);

            _loadedAdditiveStage.Remove(stage);

            return;
        }
        internal async UniTask UnloadAdditiveStageInternal(params string[] keys) {
            var unloadTasks = new List<UniTask>();
            foreach (var key in keys) {
                var stage = _loadedAdditiveStage.Find(s => s.key == key);
                if (stage == null) {
                    continue;
                }

                unloadTasks.Add(SceneManager.UnloadSceneAsync(key).ToUniTask().ContinueWith(() => {
                    _loadedAdditiveStage.Remove(stage);
                }));
            }
            await UniTask.WhenAll(unloadTasks);
        }
        internal async UniTask UnloadAllAdditiveStages() {
            var unloadTasks = new List<UniTask>();
            foreach (var stage in _loadedAdditiveStage) {
                unloadTasks.Add(SceneManager.UnloadSceneAsync(stage.key).ToUniTask());
            }
            await UniTask.WhenAll(unloadTasks);

            _loadedAdditiveStage.Clear();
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
            foreach (var stage in _loadedAdditiveStage) {
                Debug.Log($"- {stage.key}");
            }
            Debug.Log("Stacked Stages:");
            foreach (var stage in _loadedStackedStage) {
                Debug.Log($"- {stage.key}");
            }
        }
    }
}