using System;
using System.Collections;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using Oneiric.TheaterModule;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class RootStageTests {    
    [UnitySetUp]
    public IEnumerator SetUp() {
        yield return Theater.SwitchRootAsync(Utils.mainSceneKey).ToCoroutine();
        yield return Theater.UnloadAllAdditiveStages().ToCoroutine();
    }
    [UnityTest]
    public IEnumerator SwitchRoot_LoadsSpecifiedSceneAsRootStage() {
        // Act
        Theater.SwitchRoot(Utils.mainSceneKey);
        yield return UniTask.WaitUntil(() => SceneManager.GetActiveScene().name == Utils.mainSceneKey)
                            .TimeoutWithoutException(TimeSpan.FromSeconds(3))
                            .ToCoroutine();

        // Assert
        Assert.AreEqual(Utils.mainSceneKey, SceneManager.GetActiveScene().name);
        Assert.IsNotNull(Theater.CurrentRoot);
        Assert.AreEqual(Utils.mainSceneKey, Theater.CurrentRoot.key);
    }
    [UnityTest]
    public IEnumerator SwitchRoot_LoadsSpecifiedSceneAsRootStageAsync() {

        // Act
        yield return Theater.SwitchRootAsync(Utils.mainSceneKey).ToCoroutine();

        // Assert
        Assert.AreEqual(Utils.mainSceneKey, SceneManager.GetActiveScene().name);
        Assert.IsNotNull(Theater.CurrentRoot);
        Assert.AreEqual(Utils.mainSceneKey, Theater.CurrentRoot.key);
    }
    [UnityTest]
    public IEnumerator SwitchRoot_RemovesPreviouslyLoadedAdditiveStages() {
        yield return Theater.SwitchRootAsync(Utils.mainSceneKey).ToCoroutine();

        // Act
        yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey1).ToCoroutine();
        yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey2).ToCoroutine();

        yield return null;

        yield return Theater.SwitchRootAsync(Utils.sceneKey1).ToCoroutine();

        // Assert
        Assert.AreEqual(Utils.sceneKey1, SceneManager.GetActiveScene().name);
        Assert.AreEqual(Utils.sceneKey1, Theater.CurrentRoot.key);
        Assert.IsNotNull(Theater.CurrentRoot);
        Assert.AreEqual(0, Theater.LoadedAdditiveStages.Length);
    }
    [UnityTest]
    public IEnumerator SwitchRootAsync_SameKeyKeepsExistingAdditiveStages() {
        yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey1).ToCoroutine();

        Assert.AreEqual(1, Theater.LoadedAdditiveStages.Length);

        yield return Theater.SwitchRootAsync(Utils.mainSceneKey).ToCoroutine();

        Assert.AreEqual(Utils.mainSceneKey, SceneManager.GetActiveScene().name);
        Assert.AreEqual(Utils.mainSceneKey, Theater.CurrentRoot.key);
        Assert.AreEqual(1, Theater.LoadedAdditiveStages.Length);
        Assert.AreEqual(Utils.sceneKey1, Theater.LoadedAdditiveStages[0].key);
    }
}

