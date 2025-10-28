using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Oneiric.Moment;
using UnityEngine;

namespace Game {
    public class TalkingMoment : Moment {
        public override async UniTask RunSetAsync() {
            Debug.Log("TalkingMoment Running");
            await UniTask.Delay(2000);
            Debug.Log("TalkingMoment Finished");
        }
        public override UniTask DisposeAsync() {
            return UniTask.CompletedTask;
        }
    }
}