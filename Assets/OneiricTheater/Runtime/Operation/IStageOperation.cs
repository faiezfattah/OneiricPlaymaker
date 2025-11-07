using System;
using Cysharp.Threading.Tasks;

namespace Oneiric.TheaterModule {
    public interface IStageOperation {
        public bool IsDone { get; }
        public float Progress { get; }
        public UniTask WaitAsync(IProgress<float> progress = null);
    }
}