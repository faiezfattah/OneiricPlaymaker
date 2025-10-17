using System.Collections;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using Oneiric.Theater;
using UnityEngine.TestTools;

public class AdditiveStageTests {
    [UnityTest]
    public IEnumerator LoadAdditiveStage_LoadsSpecifiedSceneAsAdditiveStage() {
        yield return Theater.SwitchRootAsync(Utils.sceneKey).ToCoroutine();

        Theater.LoadAdditiveStage(Utils.sceneKey2);
        yield return UniTask.WaitUntil(() => {
            return Theater.LoadedAdditiveStages.Length == 1 &&
                   Theater.LoadedAdditiveStages[0].key == Utils.sceneKey2;
        });

        Assert.AreEqual(1, Theater.LoadedAdditiveStages.Length);
    }
    [UnityTest]
    public IEnumerator LoadAdditiveStageAsync_LoadsSpecifiedSceneAsAdditiveStage() {
        yield return Theater.SwitchRootAsync(Utils.sceneKey).ToCoroutine();

        yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey2).ToCoroutine();

        Assert.AreEqual(1, Theater.LoadedAdditiveStages.Length);
        Assert.AreEqual(Utils.sceneKey2, Theater.LoadedAdditiveStages[0].key);
    }
    [UnityTest]
    public IEnumerator UnloadAdditiveStageAsync_UnloadsSpecifiedAdditiveStage() {
        yield return Theater.SwitchRootAsync(Utils.sceneKey).ToCoroutine();
        yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey2).ToCoroutine();

        yield return Theater.UnloadAdditiveStageAsync(Utils.sceneKey2).ToCoroutine();

        Assert.AreEqual(0, Theater.LoadedAdditiveStages.Length);
    }
    [UnityTest]
    public IEnumerator LoadMultipleAdditiveStages_WorksCorrectly() {
        yield return Theater.SwitchRootAsync(Utils.sceneKey).ToCoroutine();

        yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey2).ToCoroutine();
        yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey3).ToCoroutine();
        yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey4).ToCoroutine();
        yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey5).ToCoroutine();

        Assert.AreEqual(4, Theater.LoadedAdditiveStages.Length);
    }
}