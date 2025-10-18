using System.Collections;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using Oneiric.Theater;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class InterludeTest {
	[UnitySetUp]
	public IEnumerator SetUp() {
		yield return Theater.SwitchRootAsync(Utils.sceneKey).ToCoroutine();
		yield return Theater.UnloadAllAdditiveStages().ToCoroutine();
	}

	[UnityTest]
	public IEnumerator SwitchingRoot_CleansUpSceneScopedInterludes() {
		var mockInterlude = new GameObject("InterludeTesting").AddComponent<InterludeExample>();

		var interludes = GameObject.FindObjectsByType<Interlude>(FindObjectsInactive.Include, FindObjectsSortMode.None);
		Assert.AreEqual(2, interludes.Length, "Expected 2 interludes in the scene (one default one + our mock)");

		yield return Theater.SwitchRootAsync(Utils.sceneKey2).ToCoroutine();
		yield return null;

		var interludesAfterSwitch = GameObject.FindObjectsByType<Interlude>(FindObjectsInactive.Include, FindObjectsSortMode.None);
		Assert.AreEqual(1, interludesAfterSwitch.Length, "Expected mock interlude to be destroyed");
		Assert.AreNotEqual(mockInterlude, Theater.ExecutingInterlude, "Fallback interlude should be active after switching root");
	}

	[UnityTest]
	public IEnumerator WithInterlude_UsesProvidedInterludeDuringSwitch() {
		var mockInterlude = new GameObject("InterludeTesting").AddComponent<InterludeExample>();

		Theater.SwitchRoot(Utils.sceneKey3)
			   .WithInterlude(mockInterlude);
		yield return null;

		Assert.AreEqual(mockInterlude, Theater.ExecutingInterlude);

		yield return new WaitUntil(() => SceneManager.GetActiveScene().name == Utils.sceneKey3);
		Assert.AreEqual(mockInterlude, Theater.ExecutingInterlude);
	}

	[UnityTest]
	public IEnumerator SwitchingRootAfterOverride_RevertsToFallbackInterlude() {
		var mockInterlude = new GameObject("InterludeOverride").AddComponent<InterludeExample>();

		Theater.SwitchRoot(Utils.sceneKey4)
			   .WithInterlude(mockInterlude);

		yield return new WaitUntil(() => SceneManager.GetActiveScene().name == Utils.sceneKey4);
		Assert.AreEqual(mockInterlude, Theater.ExecutingInterlude, "Override interlude should be active after switch");

		yield return Theater.SwitchRootAsync(Utils.sceneKey5).ToCoroutine();
		yield return null;

		Assert.IsTrue(mockInterlude == null, "Override interlude should be destroyed once a new root stage is loaded");

		var remainingInterludes = GameObject.FindObjectsByType<Interlude>(FindObjectsInactive.Include, FindObjectsSortMode.None);
		Assert.AreEqual(1, remainingInterludes.Length, "Fallback interlude should remain after override cleanup");
		Assert.AreEqual(remainingInterludes[0], Theater.ExecutingInterlude, "Fallback interlude should be active after cleanup");
	}
}