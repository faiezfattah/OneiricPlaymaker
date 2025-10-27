// using System.Collections;
// using Cysharp.Threading.Tasks;
// using NUnit.Framework;
// using Oneiric.Theater;
// using UnityEngine;
// using UnityEngine.TestTools;

// public class AdditiveStageTests {
//     [UnitySetUp]
//     public IEnumerator SetUp() {
//         yield return Theater.SwitchRootAsync(Utils.mainSceneKey).ToCoroutine();
//         yield return Theater.UnloadAllAdditiveStages().ToCoroutine();
//     }
//     [UnityTest]
//     public IEnumerator LoadAdditiveStage_LoadsSpecifiedSceneAsAdditiveStage() {
//         Theater.LoadAdditiveStage(Utils.sceneKey1);
//         yield return new WaitUntil(() => Theater.LoadedAdditiveStages.Length == 1);

//         Assert.AreEqual(1, Theater.LoadedAdditiveStages.Length);
//     }
//     [UnityTest]
//     public IEnumerator LoadAdditiveStageAsync_LoadsSpecifiedSceneAsAdditiveStage() {
//         yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey2).ToCoroutine();

//         Assert.AreEqual(1, Theater.LoadedAdditiveStages.Length);
//         Assert.AreEqual(Utils.sceneKey2, Theater.LoadedAdditiveStages[0].key);
//     }
//     [UnityTest]
//     public IEnumerator LoadAdditiveStage_IgnoresDuplicateStageRequests() {
//         yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey1).ToCoroutine();
//         yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey1).ToCoroutine();

//         Assert.AreEqual(1, Theater.LoadedAdditiveStages.Length);
//         Assert.AreEqual(Utils.sceneKey1, Theater.LoadedAdditiveStages[0].key);
//     }
//     [UnityTest]
//     public IEnumerator UnloadAdditiveStageAsync_UnloadsSpecifiedAdditiveStage() {
//         yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey3).ToCoroutine();

//         yield return null;

//         yield return Theater.UnloadAdditiveStageAsync(Utils.sceneKey3).ToCoroutine();


//         Assert.AreEqual(0, Theater.LoadedAdditiveStages.Length);
//     }
//     [UnityTest]
//     public IEnumerator UnloadAdditiveStageAsync_IgnoresUnknownStage() {
//         yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey3).ToCoroutine();

//         yield return Theater.UnloadAdditiveStageAsync("UnknownStage").ToCoroutine();

//         Assert.AreEqual(1, Theater.LoadedAdditiveStages.Length);
//         Assert.AreEqual(Utils.sceneKey3, Theater.LoadedAdditiveStages[0].key);
//     }
//     [UnityTest]
//     public IEnumerator LoadMultipleAdditiveStages_WorksCorrectly() {

//         yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey1, Utils.sceneKey2, Utils.sceneKey3, Utils.sceneKey5).ToCoroutine();

//         Assert.AreEqual(4, Theater.LoadedAdditiveStages.Length);
//     }
//     [UnityTest]
//     public IEnumerator UnloadMultipleAdditiveStages_WorksCorrectly() {
//         yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey1, Utils.sceneKey2, Utils.sceneKey3, Utils.sceneKey5).ToCoroutine();

//         yield return null;

//         yield return Theater.UnloadAdditiveStageAsync(Utils.sceneKey1, Utils.sceneKey3).ToCoroutine();

//         Assert.AreEqual(2, Theater.LoadedAdditiveStages.Length);
//         Assert.AreEqual(Utils.sceneKey2, Theater.LoadedAdditiveStages[0].key);
//         Assert.AreEqual(Utils.sceneKey5, Theater.LoadedAdditiveStages[1].key);
//     }
//     [UnityTest]
//     public IEnumerator UnloadAllAdditiveStages_RemovesEveryLoadedStage() {
//         yield return Theater.LoadAdditiveStageAsync(Utils.sceneKey1, Utils.sceneKey2, Utils.sceneKey3).ToCoroutine();

//         yield return Theater.UnloadAllAdditiveStages().ToCoroutine();

//         Assert.AreEqual(0, Theater.LoadedAdditiveStages.Length);
//     }
// }