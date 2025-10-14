using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Oneiric.Theater;
using UnityEngine;

public class LoadingSet : Act {
    public override UniTask InitializeAsync() {
        Debug.Log("[LoadingSet] InitializeAsync");
        return UniTask.CompletedTask;
    }

    public override async UniTask RunSet() {
        await UniTask.Delay(1000 * 1);
        Debug.Log("[LoadingSet] RunSet");
        
        await UniTask.Delay(1000 * 1);
        Debug.Log("[LoadingSet] RunSet");

        await UniTask.Delay(1000 * 1);
    }
    public override void Dispose() {
        DisposeAsync();
        Debug.Log("[LoadingSet] Dispose");
    }

    public override ValueTask DisposeAsync() {
        Debug.Log("[LoadingSet] DisposeAsync");
        return UniTask.CompletedTask;
    }
}