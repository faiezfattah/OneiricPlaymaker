using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Oneiric.Theater {
    public partial class Theater : MonoBehaviour {
        internal List<Stage> _loadedAdditiveStage = new();
        internal Stack<Stage> _loadedStackedStage = new();
        internal Stage _currentRoot = null;

        internal async UniTask SwitchRootInternal(string key) {
            if (_currentRoot != null && _currentRoot.key == key) {
                return;
            }
            // todo: THIS IS PROBLEMATIC WE NEED TO UNLOAD IT 
            _loadedStackedStage.Clear(); 
            _loadedAdditiveStage.Clear();

            await AnimateInInterlude();

            var task = SceneManager.LoadSceneAsync(key, LoadSceneMode.Single);

            while (!task.isDone) {
                OnLoadingInterlude(task.progress);
                await UniTask.Yield();
            }

            await AnimateOutInterlude();

            UpdateInterludeAfterSceneChange();

            _currentRoot = new Stage(key);
            return;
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
        internal async UniTask UnloadAdditiveStageInternal(string key) {
            var stage = _loadedAdditiveStage.Find(s => s.key == key);
            if (stage == null) {
                return;
            }

            await SceneManager.UnloadSceneAsync(key);

            _loadedAdditiveStage.Remove(stage);

            return;
        }
    }
}