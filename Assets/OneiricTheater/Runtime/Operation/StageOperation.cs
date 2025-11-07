using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Oneiric.TheaterModule {
    public class AsyncOperationAdapter : IStageOperation {
        public bool IsDone => asyncOperation.isDone;
        public float Progress => asyncOperation.progress;
        private AsyncOperation asyncOperation;

        public UniTask WaitAsync(IProgress<float> progress = null) {
            return asyncOperation.ToUniTask(progress: progress);
        }
        public AsyncOperationAdapter(AsyncOperation asyncOperation) {
            this.asyncOperation = asyncOperation;
        }
    }
    public class MergedStageOperation : IStageOperation {
        public bool IsDone => throw new NotImplementedException();
        public float Progress {
            get {
                float sum = 0f;
                foreach (var op in operations) {
                    sum += op.Progress;
                }
                return sum / operations.Length;
            }
        }
        IStageOperation[] operations;
        public async UniTask WaitAsync(IProgress<float> progress = null) {
            if (operations.Length == 0) await UniTask.CompletedTask;

            var tasks = new UniTask[operations.Length];
            for (int i = 0; i < operations.Length; i++)
                tasks[i] = operations[i].WaitAsync();

            await UniTask.WhenAny(
                UniTask.WhenAll(tasks),
                UniTask.Create(async () => {
                    while (true) {
                        progress?.Report(Progress);
                        await UniTask.Yield();
                    }
                })
            );  
        }
        public MergedStageOperation(params IStageOperation[] operations) {
            this.operations = operations;
        }
    }
}