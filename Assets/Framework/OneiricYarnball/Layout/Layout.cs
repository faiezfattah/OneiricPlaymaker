using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;
using Yarn.Unity;

namespace Oneiric.Yarnball {    
    public abstract class Layout : MonoBehaviour {
        [Inject] YarnballRunner _runner;
        void Start() {
            _runner.CurrentLayout = this;
        }
        public abstract UniTask RunLineAsync(LocalizedLine line, LineCancellationToken token, int boxId);

        #nullable enable
        public abstract UniTask<DialogueOption?> RunOptionsAsync(DialogueOption[] dialogueOptions, LineCancellationToken cancellationToken, int boxId);
    }
}