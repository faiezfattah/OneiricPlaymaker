using System;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Oneiric.Moment {
    public abstract class Moment : MonoBehaviour {
        public virtual UniTask InitializeAsync() {
            return UniTask.CompletedTask;
        }
        public abstract UniTask RunSetAsync();
        public abstract UniTask DisposeAsync();
    }
}