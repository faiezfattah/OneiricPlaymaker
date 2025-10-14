using Cysharp.Threading.Tasks;
using Oneiric.Theater;
using UnityEngine;

public class SceneTest : MonoBehaviour {
    public string key = "Scene1";
    public Set? tempSet;

    [ContextMenu("Load Scene")]
    async UniTask LoadScene() {
        var result = await Theater.LoadStage(key);
        if (!result.Success) {
            Debug.LogError($"Failed to load stage: {result.code}");
            return;
        }
    }
    [ContextMenu("load temp scene")]
    async UniTask LoadTempScene() {
        var result = await Theater.LoadSetUnstacked(key);
        if (!result.Success) {
            Debug.LogError($"Failed to load set: {result.code}");
            return;
        }
        tempSet = result.value;
    }
    [ContextMenu("Unload temp scene")]
    void UnloadTempScene() {
        tempSet.Value.Dispose();
        tempSet = null;
    }
    [ContextMenu("unload after delay with using")]
    async UniTask UnloadAfterDelay() {
        var result = await Theater.LoadSetUnstacked(key);
        if (!result.Success) {
            Debug.LogError($"Failed to load set: {result.code}");
            return;
        }
        using (result.value)
        await UniTask.Delay(1000);
        tempSet = null;
    }
}