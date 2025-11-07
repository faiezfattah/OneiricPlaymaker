using System;
using Cysharp.Threading.Tasks;

namespace Oneiric.TheaterModule {
    public struct CompletedOperation : IStageOperation {
        public bool IsDone => true;
        public float Progress => 1f;
        public UniTask WaitAsync(IProgress<float> progress = null) {
            progress?.Report(1f);
            return UniTask.CompletedTask;
        }
    }
}