using Cysharp.Threading.Tasks;
using NUnit.Framework;
using UnityEditor.SceneManagement;

namespace Oneiric.Theater.Test {
    public class SingleStageTest {
        [Test]
        public async UniTask SingleStageLoadTest() {
            EditorSceneManager.CreateScene("Scene1");
            try {
                Theater.SwitchRoot("Scene1");
            }
            catch (System.Exception ex) {
                Assert.Fail($"Loading stage failed with exception: {ex.Message}");
            }
            var activeScene = EditorSceneManager.GetActiveScene();
            Assert.AreEqual("Scene1", activeScene.name);
        }  
    }
}