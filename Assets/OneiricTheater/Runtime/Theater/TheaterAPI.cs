using Cysharp.Threading.Tasks;

namespace Oneiric.Theater {
    public static class TheaterAPI {
        #region multi stage API
        public static Stage[] LoadedAdditiveStages => Theater.Instance._loadedAdditiveStage.ToArray();
        public static void LoadAdditiveStage(string key) => Theater.Instance.LoadAdditiveStageInternal(key).Forget();
        public static void UnloadAdditiveStage(string key) => Theater.Instance.UnloadAdditiveStageInternal(key).Forget();
        public static UniTask LoadAdditiveStageAsync(string key) => Theater.Instance.LoadAdditiveStageInternal(key);
        public static UniTask UnloadAdditiveStageAsync(string key) => Theater.Instance.UnloadAdditiveStageInternal(key);
        #endregion
        #region single or root scene API
        public static Stage CurrentRoot => Theater.Instance._currentRoot;
        /// <summary>
        /// Removed all other loaded stages and switch the root stage to the specified scene.
        /// </summary>
        /// <param name="key">the scene key parameter</param>
        public static void SwitchRoot(string key) => Theater.Instance.SwitchRootInternal(key).Forget();
        public static UniTask SwitchRootAsync(string key) => Theater.Instance.SwitchRootInternal(key);
        
        #endregion
    }
}