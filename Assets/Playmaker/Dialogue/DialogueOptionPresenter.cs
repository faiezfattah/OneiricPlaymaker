using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using LitMotion;
using LitMotion.Extensions;
using UnityEngine;
using Yarn.Unity;

#nullable enable
namespace Oneiric.Playmaker.Dialogue {
    public class DialogueOptionPresenter {
        DialogueOptionButton[] _optionsBubble;
        public DialogueOptionPresenter(DialogueOptionButton[] optionsBubble) {
            _optionsBubble = optionsBubble;
        }
        public async YarnTask<DialogueOption?> RunOptionsAsync(DialogueOption[] dialogueOptions, CancellationToken cancellationToken) {
            YarnTaskCompletionSource<DialogueOption?> tcs = new YarnTaskCompletionSource<DialogueOption?>();

            // display
            List<UniTask> showTasks = new List<UniTask>();
            for (int i = 0; i < dialogueOptions.Length; i++) {
                if (_optionsBubble[i] == null) {
                    Debug.Log("Not enough option bubbles assigned in the DialogueOptionPresenter.");
                    break;
                }

                showTasks.Add(
                    _optionsBubble[i]
                        .SetText(dialogueOptions[i].Line.TextWithoutCharacterName.Text)
                        .Show(tcs.TrySetResult)
                );
            }

            await tcs.Task; // wait for result

            // cleanup
            List<UniTask> hideTasks = new List<UniTask>();
            foreach (var optionBubble in _optionsBubble) {
                if (!optionBubble.isActiveAndEnabled) continue;
                hideTasks.Add(optionBubble
                    .Hide()
                    .ContinueWith(() => optionBubble.gameObject.SetActive(false)));
            }
            await UniTask.WhenAll(hideTasks);

            return await tcs.Task;
        }
    }
}