using System;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Oneiric.Moment {
    public abstract class Moment : MonoBehaviour, IAsyncDisposable, IDisposable {
        public virtual UniTask InitializeAsync() {
            Dispose();
            return UniTask.CompletedTask;
        }
        public abstract UniTask RunSet();
        public abstract ValueTask DisposeAsync();
        public abstract void Dispose();
    }
}