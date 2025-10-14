using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Oneiric.Theater {
    public partial class Theater : MonoBehaviour {
        internal static Stage CurrentStage = null;

        internal async UniTask<TheaterResult<Stage>> LoadStageInternal(string key) {
            if (CurrentStage != null && CurrentStage.key == key) {
                return new TheaterResult<Stage>(TheaterResultCode.StageAlreadyLoaded);
            }

            await SceneManager.LoadSceneAsync(key, LoadSceneMode.Single);

            var stage = new Stage(key);
            CurrentStage = stage;

            return new TheaterResult<Stage>(stage);
        }

        internal static List<MonoBehaviour> availableFixtures = new List<MonoBehaviour>();
        internal UniTask<TheaterResult> SetFixturesInternal(params string[] keys) {
            foreach (var key in keys) {
                var fixture = availableFixtures.Find(f => f.name == key);
                if (fixture == null) {
                    return UniTask.FromResult(new TheaterResult(TheaterResultCode.FixtureNotFound));
                }
                fixture.gameObject.SetActive(true);
            }
            foreach (var fixture in availableFixtures) {
                if (Array.IndexOf(keys, fixture.name) < 0) {
                    fixture.gameObject.SetActive(false);
                }
            }
            return UniTask.FromResult(new TheaterResult(TheaterResultCode.Success));
        }
        internal UniTask<TheaterResult> SetFixtureInternal(string key) {
            var fixture = availableFixtures.Find(f => f.name == key);
            if (fixture == null) {
                return UniTask.FromResult(new TheaterResult(TheaterResultCode.FixtureNotFound));
            }
            foreach (var f in availableFixtures) {
                f.gameObject.SetActive(f == fixture);
            }
            return UniTask.FromResult(new TheaterResult(TheaterResultCode.Success));
        }
    }
}