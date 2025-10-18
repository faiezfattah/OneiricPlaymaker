using Cysharp.Threading.Tasks;

namespace Oneiric.Theater {
    public static class Theater {
        #region multi stage API
        public static Stage[] LoadedAdditiveStages => TheaterSingleton.Instance._loadedAdditiveStage.ToArray();
        public static void LoadAdditiveStage(string key) => TheaterSingleton.Instance.LoadAdditiveStageInternal(key).Forget();
        public static void LoadAdditiveStage(params string[] keys) => TheaterSingleton.Instance.LoadAdditiveStageInternal(keys).Forget();
        public static void UnloadAdditiveStage(string key) => TheaterSingleton.Instance.UnloadAdditiveStageInternal(key).Forget();
        public static void UnloadAdditiveStage(params string[] keys) => TheaterSingleton.Instance.UnloadAdditiveStageInternal(keys).Forget();
        public static UniTask LoadAdditiveStageAsync(string key) => TheaterSingleton.Instance.LoadAdditiveStageInternal(key);
        public static UniTask LoadAdditiveStageAsync(params string[] keys) => TheaterSingleton.Instance.LoadAdditiveStageInternal(keys);
        public static UniTask UnloadAdditiveStageAsync(string key) => TheaterSingleton.Instance.UnloadAdditiveStageInternal(key);
        public static UniTask UnloadAdditiveStageAsync(params string[] keys) => TheaterSingleton.Instance.UnloadAdditiveStageInternal(keys);
        public static UniTask UnloadAllAdditiveStages() => TheaterSingleton.Instance.UnloadAllAdditiveStages();
        #endregion

        #region single or root scene API
        public static Stage CurrentRoot => TheaterSingleton.Instance._currentRoot;
        /// <summary>
        /// Removed all other loaded stages and switch the root stage to the specified scene.
        /// </summary>
        /// <param name="key">the scene key parameter</param>
        public static TheaterSingleton SwitchRoot(string key) {
            TheaterSingleton.Instance.SwitchRootInternal(key).Forget();
            return TheaterSingleton.Instance;
        }
        public static void SwitchRoot(string key, Interlude interlude) {
            TheaterSingleton.Instance.SetInterlude(interlude);
            TheaterSingleton.Instance.SwitchRootInternal(key).Forget();
        }
        public static async UniTask SwitchRootAsync(string key, Interlude interlude) {
            TheaterSingleton.Instance.SetInterlude(interlude);
            await TheaterSingleton.Instance.SwitchRootInternal(key);
        }
        public static void SetInterlude(Interlude interlude) => TheaterSingleton.Instance.SetInterlude(interlude);
        public static UniTask SwitchRootAsync(string key) => TheaterSingleton.Instance.SwitchRootInternal(key);
        public static Interlude ExecutingInterlude => TheaterSingleton.Instance.GetInterlude();
        #endregion
    }
}