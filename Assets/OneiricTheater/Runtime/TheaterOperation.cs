using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Oneiric.Theater {
    public class StageOperation {
        private readonly string key;
        private readonly AsyncOperation asyncOperation;
        public float progress => asyncOperation.progress;
        public bool isDone => asyncOperation.isDone;
        public Stage GetStage() => new Stage(key);
        public StageOperation(AsyncOperation asyncOperation, string key) {
            this.key = key;
            this.asyncOperation = asyncOperation;
        }
        public static StageOperation Create(string key) {
            var asyncOperation = SceneManager.LoadSceneAsync(key, LoadSceneMode.Single);
            return new StageOperation(asyncOperation, key);
        }
    }
    public class MultiStageOperation {
        private readonly string[] keys;
        private readonly AsyncOperation[] asyncOperations;
        public float progress {
            get {
                float total = 0;
                foreach (var op in asyncOperations) {
                    total += op.progress;
                }
                return total / asyncOperations.Length;
            }
        }
        public bool isDone {
            get {
                foreach (var op in asyncOperations) {
                    if (!op.isDone) return false;
                }
                return true;
            }
        }
        public Stage[] GetStages() => keys.Select(k => new Stage(k)).ToArray();
        public MultiStageOperation(AsyncOperation[] asyncOperations, string[] keys) {
            this.keys = keys;
            this.asyncOperations = asyncOperations;
        }
        public static MultiStageOperation Create(string[] keys) {
            var asyncOperations = new AsyncOperation[keys.Length];
            for (int i = 0; i < keys.Length; i++) {
                asyncOperations[i] = SceneManager.LoadSceneAsync(keys[i], LoadSceneMode.Additive);
            }
            return new MultiStageOperation(asyncOperations, keys);
        }
    }

}