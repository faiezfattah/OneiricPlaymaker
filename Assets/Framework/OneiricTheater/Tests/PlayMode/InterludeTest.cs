using System.Collections;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using Oneiric.TheaterModule;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class InterludeTest {
	[UnitySetUp]
	public IEnumerator SetUp() {
		yield return Theater.SwitchRootAsync(Utils.mainSceneKey).ToCoroutine();
		yield return Theater.UnloadAllAdditiveStages().ToCoroutine();
	}

	[UnityTest]
	public IEnumerator SwitchingRoot_CleansUpSceneScopedInterludes() {
		var mockInterlude = new GameObject("InterludeTesting").AddComponent<MockInterlude>();

		Theater.SwitchRoot(Utils.sceneKey1);
        yield return null;
		
        var interludes = GameObject.FindObjectsByType<Interlude>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Assert.AreEqual(2, interludes.Length, "Expected 2 interludes in the scene (one default one + our mock), current: " + string.Join<string>(", ", interludes.Select(i => i.name)));

        yield return new WaitUntil(() => SceneManager.GetActiveScene().name == Utils.sceneKey1);

		var interludesAfterSwitch = GameObject.FindObjectsByType<Interlude>(FindObjectsInactive.Include, FindObjectsSortMode.None);
		Assert.AreEqual(1, interludesAfterSwitch.Length, "Expected mock interlude to be destroyed");
		Assert.AreNotEqual(mockInterlude, Theater.ExecutingInterlude, "Fallback interlude should be active after switching root");
	}

	[UnityTest]
	public IEnumerator SetInterlude_UsesProvidedInterludeDuringSwitch() {
		var mockInterlude = new GameObject("InterludeTesting").AddComponent<InterludeExample>();

		Theater.SwitchRoot(Utils.sceneKey2, mockInterlude);
		yield return null;

		Assert.AreEqual(mockInterlude, Theater.ExecutingInterlude, "Expected override interlude to be active during switch");

        yield return new WaitUntil(() => SceneManager.GetActiveScene().name == Utils.sceneKey2);
        yield return null;
        
		Assert.AreNotEqual(mockInterlude, Theater.ExecutingInterlude, "Expected override interlude to be cleaned up after switch completion");
	}

	[UnityTest]
	public IEnumerator SwitchingRootAfterOverride_RevertsToFallbackInterlude() {
		var mockInterlude = new GameObject("InterludeOverride").AddComponent<InterludeExample>();

        Theater.SwitchRoot(Utils.sceneKey3, mockInterlude);

        yield return null;
		Assert.AreEqual(mockInterlude, Theater.ExecutingInterlude, "Override interlude should be active after switch");

		yield return new WaitUntil(() => SceneManager.GetActiveScene().name == Utils.sceneKey3);

		yield return Theater.SwitchRootAsync(Utils.sceneKey5).ToCoroutine();
		yield return null;

		Assert.IsTrue(mockInterlude == null, "Override interlude should be destroyed once a new root stage is loaded");

		var remainingInterludes = GameObject.FindObjectsByType<Interlude>(FindObjectsInactive.Include, FindObjectsSortMode.None);
		Assert.AreEqual(1, remainingInterludes.Length, "Fallback interlude should remain after override cleanup");
		Assert.AreEqual(remainingInterludes[0], Theater.ExecutingInterlude, "Fallback interlude should be active after cleanup");
	}

	[UnityTest]
	public IEnumerator SwitchRoot_InvokesInterludeLifecycleCallbacks() {
		SpyInterlude.Reset();
		var spyInterlude = new GameObject("SpyInterlude").AddComponent<SpyInterlude>();

		Theater.SwitchRoot(Utils.sceneKey2, spyInterlude);

		yield return new WaitUntil(() => SceneManager.GetActiveScene().name == Utils.sceneKey2);

		Assert.IsTrue(SpyInterlude.InterludeInCalled, "InterludeIn should be called during root switch.");
		Assert.IsTrue(SpyInterlude.InterludeOutCalled, "InterludeOut should be called after root switch.");
		Assert.GreaterOrEqual(SpyInterlude.OnLoadingCallCount, 1, "OnLoading should be invoked at least once during root load.");

		yield return Theater.SwitchRootAsync(Utils.mainSceneKey).ToCoroutine();
        yield return null;
        Assert.IsFalse(Theater.ExecutingInterlude == spyInterlude, "Spy interlude should be cleaned up after switching root.");

		if (spyInterlude != null) {
			Object.Destroy(spyInterlude.gameObject);
		}
	}

    [UnityTest]
    public IEnumerator SetInterlude_PrefabOverrideInstantiatesAndCleansUp() {
        var loadTask = Resources.LoadAsync<Interlude>("TestingInterlude");
        yield return loadTask;
        var prefab = loadTask.asset as Interlude;

        Assert.IsNotNull(prefab, "Prefab could not be created for override test.");

        Theater.SwitchRoot(Utils.sceneKey2, prefab);

        yield return new WaitUntil(() => SceneManager.GetActiveScene().name == Utils.sceneKey2);

        Assert.AreNotSame(prefab, Theater.ExecutingInterlude, "Prefab asset should not be the executing instance.");
        var testingInterludeInstance = Theater.ExecutingInterlude;

        yield return Theater.SwitchRootAsync(Utils.sceneKey3).ToCoroutine();
        yield return new WaitForSeconds(0.2f);

        var allInterlude = Object.FindObjectsByType<Interlude>(FindObjectsSortMode.None);

        foreach (var interlude in allInterlude) {
            // Assert.AreNotSame(testingInterludeInstance, interlude, "Prefab override interlude instance should be cleaned up after switching root.");
            Assert.IsFalse(Object.ReferenceEquals(interlude, testingInterludeInstance));
        }
    }

    private class SpyInterlude : Interlude {
        public static bool InterludeInCalled { get; private set; }
        public static bool InterludeOutCalled { get; private set; }
        public static int OnLoadingCallCount { get; private set; }
        public static void Reset() {
            InterludeInCalled = false;
            InterludeOutCalled = false;
            OnLoadingCallCount = 0;
        }

        public override UniTask InterludeIn() {
            InterludeInCalled = true;
            return UniTask.CompletedTask;
        }

        public override UniTask InterludeOut() {
            InterludeOutCalled = true;
            return UniTask.CompletedTask;
        }

        public override void OnLoading(float progress) {
            OnLoadingCallCount++;
        }
    }
     class MockInterlude : Interlude {

		public override UniTask InterludeIn() {
			return UniTask.CompletedTask;
		}

		public override UniTask InterludeOut() {
			return UniTask.CompletedTask;
		}

		public override void OnLoading(float progress) {
            return;
		}
	}
}