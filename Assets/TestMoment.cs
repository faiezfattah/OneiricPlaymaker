using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class TestMoment : Oneiric.Moment.Moment {

    public override UniTask InitializeAsync() {
        Debug.Log("TestMoment Initialized");
        return UniTask.CompletedTask;
    }
    public override async UniTask RunSetAsync() {
        Debug.Log("TestMoment Running");
        await UniTask.Delay(1000);
        Debug.Log("TestMoment Finished");
    }
    public override UniTask DisposeAsync() {
        Debug.Log("TestMoment Disposed");
        return UniTask.CompletedTask;
    }
}