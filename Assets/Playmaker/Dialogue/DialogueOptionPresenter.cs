using System;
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
        readonly DialogueOptionButton[] _optionsBubble;
        public DialogueOptionPresenter(DialogueOptionButton[] optionsBubble) {
            _optionsBubble = optionsBubble;
        }
        public async YarnTask<DialogueOption?> RunOptionsAsync(DialogueOption[] dialogueOptions, CancellationToken cancellationToken) {
            if (dialogueOptions.Length > _optionsBubble.Length) {
                Debug.LogWarning("Not enough option bubbles assigned in the DialogueOptionPresenter.");
            }

            var tcs = new YarnTaskCompletionSource<DialogueOption?>();

            var optionCount = Mathf.Min(dialogueOptions.Length, _optionsBubble.Length);

            List<UniTask> showTasks = new(optionCount);
            for (int i = 0; i < optionCount; i++) {
                var optionBubble = _optionsBubble[i];
                if (optionBubble == null) {
                    Debug.LogWarning($"Dialogue option bubble at index {i} is missing.");
                    continue;
                }

                var option = dialogueOptions[i];

                optionBubble.gameObject.SetActive(true);
                optionBubble
                    .SetText(option.Line.TextWithoutCharacterName.Text)
                    .SetOption(option);

                showTasks.Add(optionBubble.Show(tcs.TrySetResult));
            }

            for (int i = optionCount; i < _optionsBubble.Length; i++) {
                var optionBubble = _optionsBubble[i];
                if (optionBubble == null) {
                    continue;
                }
                optionBubble.gameObject.SetActive(false);
            }

            if (showTasks.Count > 0) {
                await UniTask.WhenAll(showTasks);
            }

            DialogueOption? selectedOption = await tcs.Task;
            
            await HideAllOptionsAsyncInternal();

            return selectedOption;
        }

        public YarnTask HideAllOptionsAsync() {
            return HideAllOptionsAsyncInternal();
        }

        async UniTask HideAllOptionsAsyncInternal() {
            List<UniTask> hideTasks = new List<UniTask>(_optionsBubble.Length);
            foreach (var optionBubble in _optionsBubble) {
                if (optionBubble == null) {
                    continue;
                }

                if (!optionBubble.isActiveAndEnabled) {
                    optionBubble.gameObject.SetActive(false);
                    continue;
                }

                hideTasks.Add(optionBubble
                    .Hide()
                    .ContinueWith(() => optionBubble.gameObject.SetActive(false)));
            }

            if (hideTasks.Count > 0) {
                await UniTask.WhenAll(hideTasks);
            }
        }
    }
}