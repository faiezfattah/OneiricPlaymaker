using System;
using System.Collections;
using System.Linq;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using Oneiric.Theater;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class RootStageTests {    
    [UnitySetUp]
    public IEnumerator SetUp() {
        yield return Theater.SwitchRootAsync(Utils.sceneKey).ToCoroutine();
        yield return Theater.UnloadAllAdditiveStages().ToCoroutine();
    }
    [UnityTest]
    public IEnumerator SwitchRoot_LoadsSpecifiedSceneAsRootStage() {
        // Act
        Theater.SwitchRoot(Utils.sceneKey);
        yield return UniTask.WaitUntil(() => SceneManager.GetActiveScene().name == Utils.sceneKey)
                            .TimeoutWithoutException(TimeSpan.FromSeconds(3))
                            .ToCoroutine();

        // Assert
        Assert.AreEqual(Utils.sceneKey, SceneManager.GetActiveScene().name);
        Assert.IsNotNull(Theater.CurrentRoot);
        Assert.AreEqual(Utils.sceneKey, Theater.CurrentRoot.key);
    }
    [UnityTest]
    public IEnumerator SwitchRoot_LoadsSpecifiedSceneAsRootStageAsync() {

        // Act
        yield return Theater.SwitchRootAsync(Utils.sceneKey).ToCoroutine();

        // Assert
        Assert.AreEqual(Utils.sceneKey, SceneManager.GetActiveScene().name);
        Assert.IsNotNull(Theater.CurrentRoot);
        Assert.AreEqual(Utils.sceneKey, Theater.CurrentRoot.key);
    }
    [UnityTest]
    public IEnumerator SwitchRoot_RemovesPreviouslyLoadedAdditiveStages() {
        yield return Theater.SwitchRootAsync(Utils.sceneKey).ToCoroutine();

        // Act
        yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey2).ToCoroutine();
        yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey3).ToCoroutine();

        yield return null;

        yield return Theater.SwitchRootAsync(Utils.sceneKey2).ToCoroutine();

        // Assert
        Assert.AreEqual(Utils.sceneKey2, SceneManager.GetActiveScene().name);
        Assert.AreEqual(Utils.sceneKey2, Theater.CurrentRoot.key);
        Assert.IsNotNull(Theater.CurrentRoot);
        Assert.AreEqual(0, Theater.LoadedAdditiveStages.Length);
    }
    [UnityTest]
    public IEnumerator SwitchingRoot_RaisesInterludeEvents() {
        // arrange
        var mockInterlude = new GameObject("InterludeTesting").AddComponent<InterludeExample>();

        var interludes = GameObject.FindObjectsByType<Interlude>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Assert.AreEqual(2, interludes.Length, "Expected 2 interludes in the scene (one default one + our mock)");

        yield return Theater.SwitchRootAsync(Utils.sceneKey2).ToCoroutine();
        yield return null;

        var interludesAfterSwitch = GameObject.FindObjectsByType<Interlude>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Assert.AreEqual(1, interludesAfterSwitch.Length, "Expected mock interlude to be destroyed");

    }
    [UnityTest]
    public IEnumerator SwitchingRootWithInterlude_RaisesInterludeEvents() {
        var mockInterlude = new GameObject("InterludeTesting").AddComponent<InterludeExample>();

        Theater.SwitchRoot(Utils.sceneKey3)
               .WithInterlude(mockInterlude);
        yield return null;

        Assert.AreEqual(mockInterlude, Theater.ExecutingInterlude);

        yield return new WaitUntil(() => SceneManager.GetActiveScene().name == Utils.sceneKey3);
    }
}

