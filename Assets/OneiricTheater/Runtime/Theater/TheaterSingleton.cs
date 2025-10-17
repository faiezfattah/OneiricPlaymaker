using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Oneiric.Theater {
    public partial class TheaterSingleton : MonoBehaviour {
        // #region multi stage API
        // public static Stage[] LoadedAdditiveStages => Instance._loadedAdditiveStage.ToArray();
        // public static void LoadAdditiveStage(string key) => Instance.LoadAdditiveStageInternal(key).Forget();
        // public static void UnloadAdditiveStage(string key) => Instance.UnloadAdditiveStageInternal(key).Forget();
        // public static UniTask LoadAdditiveStageAsync(string key) => Instance.LoadAdditiveStageInternal(key);
        // public static UniTask UnloadAdditiveStageAsync(string key) => Instance.UnloadAdditiveStageInternal(key);
        // #endregion
        // #region single or root scene API
        // public static Stage CurrentRoot => Instance._currentRoot;
        // /// <summary>
        // /// Removed all other loaded stages and switch the root stage to the specified scene.
        // /// </summary>
        // /// <param name="key">the scene key parameter</param>
        // public static void SwitchRoot(string key) => Instance.SwitchRootInternal(key).Forget();
        // public static UniTask SwitchRootAsync(string key) => Instance.SwitchRootInternal(key);
        
        // #endregion

        // // implement later

        // //     public static class StackedStages {
        // //         public static void PushStage(string key) {
        // //         }
        // //         public static void PopStage() {
        // //         }
        // //         public static void RemoveStage(string key) {
        // //         }
        // //         public static void ClearStages() {
        // //         }
        // //     }
        // // }
    }
}