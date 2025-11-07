using Cysharp.Threading.Tasks;
using Oneiric.TheaterModule;
using UnityEngine;

public class SceneTest : MonoBehaviour {
    public string key = "Scene1";

    [ContextMenu("Load Scene")]
    void LoadScene() {
        Theater.SwitchRoot(key);
    }
    [ContextMenu("Load Theater")]
    void LoadTheater() {
        TheaterScope.Create()
            .ChangeRootStageTo("Scene1")
            .AddAdditiveStage("Scene2")
            .AddAdditiveStage("Scene3")
            .Execute()
            .Forget();
    }
    void ApiTest_DoNotRun() {
        Theater.LoadAdditiveStage(key);
        Theater.SwitchRoot(key);
    }
}