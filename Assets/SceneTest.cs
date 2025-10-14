using Cysharp.Threading.Tasks;
using Oneiric.Theater;
using UnityEngine;

public class SceneTest : MonoBehaviour {
    public string key = "Scene1";

    [ContextMenu("Load Scene")]
    async UniTask LoadScene() {
        var result = await Theater.LoadStage(key);
        if (!result.Success) {
            Debug.LogError($"Failed to load stage: {result.code}");
            return;
        }
    }
}