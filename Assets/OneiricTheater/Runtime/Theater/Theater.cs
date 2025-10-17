using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Oneiric.Theater {
    public partial class Theater : MonoBehaviour {
        public static void LoadStage(string key) {
            Instance.LoadStageInternal(key).Forget();
        }
        public static void LoadStage(int buildIndex) {
            throw new System.NotImplementedException();
        }
        public static UniTaskVoid LoadStageAsync(string key) {
            return Instance.LoadStageInternal(key);
        }
        public static UniTaskVoid LoadStageAsync(int buildIndex) {
            throw new System.NotImplementedException();
        }

        public static UniTaskVoid UnloadStageAsync(string sceneName) {
            return Instance.UnloadScene(sceneName);
        }
        public static void UnloadStage(string sceneName) {
            Instance.UnloadScene(sceneName).Forget();
        }

        public static UniTaskVoid LoadStagesAsync(params string[] sceneNames) {
            return Instance.LoadMultiScenesInternal(sceneNames);
        }
        public static void LoadStages(params string[] sceneNames) {
            Instance.LoadMultiScenesInternal(sceneNames).Forget();
        }

        public static UniTaskVoid AddStageStack(string sceneName) {
            throw new System.NotImplementedException();
        }
        public static UniTaskVoid RemoveStageStack() {
            throw new System.NotImplementedException();
        }
        public static UniTaskVoid PopStageStack() {
            throw new System.NotImplementedException();
        }

    }
}