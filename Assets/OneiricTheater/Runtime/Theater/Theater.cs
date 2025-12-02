using Cysharp.Threading.Tasks;

#nullable enable
namespace Oneiric.TheaterModule {
    public static class Theater {
        #region multi stage API
        public static Stage[] LoadedAdditiveStages => TheaterSingleton.Instance.additiveStage.GetAllLoadedStages();
        public static void LoadAdditiveStage(string key) => TheaterSingleton.Instance.additiveStage.LoadAdditiveStageAsync(key);
        public static void LoadAdditiveStage(params string[] keys) => TheaterSingleton.Instance.additiveStage.LoadAdditiveStageAsync(keys);
        public static void UnloadAdditiveStage(string key) => TheaterSingleton.Instance.additiveStage.UnloadAdditiveStageAsync(key).WaitAsync().Forget();
        public static void UnloadAdditiveStage(params string[] keys) => TheaterSingleton.Instance.additiveStage.UnloadAdditiveStageAsync(keys).WaitAsync().Forget();
        public static UniTask LoadAdditiveStageAsync(string key) => TheaterSingleton.Instance.additiveStage.LoadAdditiveStageAsync(key).WaitAsync();
        public static UniTask LoadAdditiveStageAsync(params string[] keys) => TheaterSingleton.Instance.additiveStage.LoadAdditiveStageAsync(keys).WaitAsync();
        public static UniTask UnloadAdditiveStageAsync(string key) => TheaterSingleton.Instance.additiveStage.UnloadAdditiveStageAsync(key).WaitAsync();
        public static UniTask UnloadAdditiveStageAsync(params string[] keys) => TheaterSingleton.Instance.additiveStage.UnloadAdditiveStageAsync(keys).WaitAsync();
        public static UniTask UnloadAllAdditiveStages() => TheaterSingleton.Instance.additiveStage.UnloadAll();
        #endregion

        public static TheaterContext? CurrentContext => TheaterSingleton.Instance._currentCtx;
        public static ITheaterContextBuilderOption Root(string key) => new TheaterContext(new Stage(key));
        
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
            TheaterSingleton.Instance.interludeManager.SetInterlude(interlude);
            TheaterSingleton.Instance.SwitchRootInternal(key).Forget();
        }
        public static async UniTask SwitchRootAsync(string key, Interlude interlude) {
            TheaterSingleton.Instance.interludeManager.SetInterlude(interlude);
            await TheaterSingleton.Instance.SwitchRootInternal(key);
        }
        public static void SetInterlude(Interlude interlude) => TheaterSingleton.Instance.interludeManager.SetInterlude(interlude);
        public static UniTask SwitchRootAsync(string key) => TheaterSingleton.Instance.SwitchRootInternal(key);
        public static Interlude ExecutingInterlude => TheaterSingleton.Instance.interludeManager.GetInterlude();
        #endregion
    }
}