using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

namespace Oneiric.TheaterModule {
    public class AdditiveStage {
        List<Stage> _loadedAdditiveStage = new();
        IStageLoader _loader = new SceneManagerLoader();
        public int Count => _loadedAdditiveStage.Count;
        public IStageOperation LoadAdditiveStageAsync(string key) {
            if (_loadedAdditiveStage.Exists(s => s.key == key)) {
                Debug.LogWarning($"[AdditiveStage] Stage with key {key} is already loaded.");
                return new CompletedOperation();
            }
            var task = _loader.LoadStage(key);
            _loadedAdditiveStage.Add(new Stage(key));
            return task;
        }
        public IStageOperation LoadAdditiveStageAsync(params string[] key) {
            foreach (var k in key) {
                if (_loadedAdditiveStage.Exists(s => s.key == k)) {
                    Debug.LogWarning($"[AdditiveStage] Stage with key {k} is already loaded.");
                    return new CompletedOperation();
                }
            }

            var task = _loader.LoadStage(key);
            return task;
        }
        public IStageOperation LoadAdditiveStageAsync(Stage stage) {
            if (_loadedAdditiveStage.Exists(s => s.key == stage.key)) {
                Debug.LogWarning($"[AdditiveStage] Stage with key {stage.key} is already loaded.");
                return new CompletedOperation();
            }
            var task = _loader.LoadStage(stage.key);
            _loadedAdditiveStage.Add(stage);
            return task;
        }
        public IStageOperation UnloadAdditiveStageAsync(string key) {
            var stage = Find(key);
            if (stage == null) {
                Debug.LogWarning($"[AdditiveStage] Stage with key {key} is not loaded.");
                return new CompletedOperation();
            }
            _loadedAdditiveStage.Remove(stage);
            return _loader.UnloadStage(stage.key);
        }
        
        public IStageOperation UnloadAdditiveStageAsync(params string[] key) {
            var stages = new List<Stage>();
            foreach (var k in key) {
                var stage = Find(k);
                if (stage == null) {
                    Debug.LogWarning($"[AdditiveStage] Stage with key {k} is not loaded.");
                    continue;
                }
                stages.Add(stage);
            }
            if (stages.Count == 0) return new CompletedOperation();

            _loadedAdditiveStage.RemoveAll(s => stages.Contains(s));
            return _loader.UnloadStage(stages.Select(s => s.key).ToArray());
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
            if (Count == 0) return;

            var task = _loader.UnloadStage(_loadedAdditiveStage.Select(s => s.key).ToArray());
            await task.WaitAsync();

            _loadedAdditiveStage.Clear();
        }
    }
}