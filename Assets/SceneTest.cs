using Cysharp.Threading.Tasks;
using Oneiric.TheaterModule;
using UnityEngine;

public class SceneTest : MonoBehaviour {
    public string key = "Scene1";

    [ContextMenu("Load Scene")]
    void LoadScene() {
        Theater.SwitchRoot(key);
    }
    void ApiTest_DoNotRun() {
        Theater.LoadAdditiveStage(key);
        Theater.SwitchRoot(key);
    }
}