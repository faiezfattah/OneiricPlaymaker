using UnityEngine.SceneManagement;

namespace Oneiric.TheaterModule {
    public class SceneManagerLoader : IStageLoader {
        public IStageOperation LoadStage(string key) {
            var asyncOp = SceneManager.LoadSceneAsync(key);
            return new AsyncOperationAdapter(asyncOp);
        }

        public IStageOperation LoadStage(params string[] key) {
            var operations = new IStageOperation[key.Length];
            for (int i = 0; i < key.Length; i++) {
                var asyncOp = SceneManager.LoadSceneAsync(key[i]);
                operations[i] = new AsyncOperationAdapter(asyncOp);
            }
            return new MergedStageOperation(operations);
        }

        public IStageOperation UnloadStage(string key) {
            var asyncOp = SceneManager.UnloadSceneAsync(key);
            return new AsyncOperationAdapter(asyncOp);
        }

        public IStageOperation UnloadStage(params string[] key) {
            var operations = new IStageOperation[key.Length];
            for (int i = 0; i < key.Length; i++) {
                var asyncOp = SceneManager.UnloadSceneAsync(key[i]);
                operations[i] = new AsyncOperationAdapter(asyncOp);
            }
            return new MergedStageOperation(operations);
        }
    }
}