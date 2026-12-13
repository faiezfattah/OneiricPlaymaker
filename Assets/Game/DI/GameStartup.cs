using Yarn.Unity;
using Cysharp.Threading.Tasks;
using VContainer.Unity;
using System.Threading;
using VContainer;
using Oneiric.Yarnball;

public class GameStartup : IAsyncStartable
{
    [Inject] DialogueRunner _dialogueRunner;
    [Inject] BackgroundManager _bg;
    [Inject] string _node;

    public async UniTask StartAsync(CancellationToken token = default) {
        await _dialogueRunner.StartDialogue(_node);
    }
}
