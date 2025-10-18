using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Oneiric.Theater {
    public class AdditiveStage {
        List<Stage> _loadedAdditiveStage = new();
        public int Count => _loadedAdditiveStage.Count;
        public AsyncOperation LoadAdditiveStageAsync(string key) {
            if (_loadedAdditiveStage.Exists(s => s.key == key)) {
                Debug.LogWarning($"[AdditiveStage] Stage with key {key} is already loaded.");
                return null;
            }
            var task = SceneManager.LoadSceneAsync(key, LoadSceneMode.Additive);
            _loadedAdditiveStage.Add(new Stage(key));
            return task;
        }
        public UniTask LoadAdditiveStageAsync(params string[] key) {
            foreach (var k in key) {
                if (_loadedAdditiveStage.Exists(s => s.key == k)) {
                    Debug.LogWarning($"[AdditiveStage] Stage with key {k} is already loaded.");
                    return UniTask.CompletedTask;
                }
            }
            var tasks = new List<UniTask>();
            foreach (var k in key) {
                var t = SceneManager.LoadSceneAsync(k, LoadSceneMode.Additive);
                _loadedAdditiveStage.Add(new Stage(k));
                tasks.Add(t.ToUniTask());
            }
            return UniTask.WhenAll(tasks);
        }
        public AsyncOperation LoadAdditiveStageAsync(Stage stage) {
            if (_loadedAdditiveStage.Exists(s => s.key == stage.key)) {
                Debug.LogWarning($"[AdditiveStage] Stage with key {stage.key} is already loaded.");
                return null;
            }
            var task = SceneManager.LoadSceneAsync(stage.key, LoadSceneMode.Additive);
            _loadedAdditiveStage.Add(stage);
            return task;
        }
        public async UniTask UnloadAdditiveStageAsync(string key) {
            var stage = Find(key);
            if (stage == null) {
                Debug.LogWarning($"[AdditiveStage] Stage with key {key} is not loaded.");
                return;
            }
            await SceneManager.UnloadSceneAsync(stage.key);
            _loadedAdditiveStage.Remove(stage);
        }
        
        public async UniTask UnloadAdditiveStageAsync(params string[] key) {
            var stages = new List<Stage>();
            foreach (var k in key) {
                var stage = Find(k);
                if (stage == null) {
                    Debug.LogWarning($"[AdditiveStage] Stage with key {k} is not loaded.");
                    continue;
                }
                stages.Add(stage);
            }
            if (stages.Count == 0) return;

            await UniTask.WhenAll(stages.Select(s => SceneManager.UnloadSceneAsync(s.key).ToUniTask()));
            _loadedAdditiveStage.RemoveAll(s => stages.Contains(s));
        }
        public bool Contains(Stage stage) {
            return _loadedAdditiveStage.Contains(stage);
        }
        public Stage Find(string key) {
            return _loadedAdditiveStage.Find(s => s.key == key);
        }
        public Stage[] GetAllLoadedStages() {
            return _loadedAdditiveStage.ToArray();
        }
        public async UniTask UnloadAll() {
            var unloadTasks = new List<UniTask>();
            foreach (var stage in _loadedAdditiveStage) {
                unloadTasks.Add(SceneManager.UnloadSceneAsync(stage.key).ToUniTask());
            }
            await UniTask.WhenAll(unloadTasks);
            _loadedAdditiveStage.Clear();
        }
    }
}