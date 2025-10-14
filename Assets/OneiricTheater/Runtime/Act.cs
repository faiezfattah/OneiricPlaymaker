using System;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Oneiric.Theater {
    public abstract class Act : MonoBehaviour, IAsyncDisposable, IDisposable {
        public virtual UniTask InitializeAsync() {
            Dispose();
            return UniTask.CompletedTask;
        }
        public abstract UniTask RunSet();
        public abstract ValueTask DisposeAsync();
        public abstract void Dispose();
    }
}