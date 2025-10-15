using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class TestMoment : Oneiric.Moment.Moment {
    public override UniTask InitializeAsync() {
        Debug.Log("TestMoment Initialized");
        return UniTask.CompletedTask;
    }
    public override async UniTask RunSet() {
        Debug.Log("TestMoment Running");
        await UniTask.Delay(1000);
        Debug.Log("TestMoment Finished");
    }
    public override void Dispose() {
        Debug.Log("TestMoment Disposed");
    }
    public override async ValueTask DisposeAsync() {
        Dispose();
        await UniTask.CompletedTask;
    }
}