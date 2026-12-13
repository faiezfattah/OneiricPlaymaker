using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Playables;

namespace Oneiric.Moment {
    public class CutsceneMoment : Moment {
        [SerializeField] PlayableDirector _director;

        public override UniTask DisposeAsync() {
            _director.Stop();
            return UniTask.CompletedTask;
        }

        public override async UniTask RunSetAsync() {
            _director.Play();
            await UniTask.WaitForSeconds((float)_director.duration);
        }
    }
}
