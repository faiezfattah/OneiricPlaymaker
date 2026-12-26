using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Yarn.Unity;

namespace Oneiric.Yarnball {
    public class OptionBox : MonoBehaviour {
        public OptionButton TextBoxPrefab;
        List<OptionButton> _optionButtons = new();
        #nullable enable
        public async YarnTask<DialogueOption?> RunOptionsAsync(DialogueOption[] dialogueOptions, LineCancellationToken cancellationToken) {
            _optionButtons.Clear();

            var completionSource = new UniTaskCompletionSource<DialogueOption?>();

            foreach (var option in dialogueOptions) {
                var textBox = Instantiate(TextBoxPrefab, transform)
                    .SetText(option.Line.Text.Text)
                    .SetCallback(() => completionSource.TrySetResult(option));
                _optionButtons.Add(textBox);
            }
            var tasks = _optionButtons.Select(button => button.AwaitPress());
            var index = await UniTask.WhenAny(tasks);

            var pick = dialogueOptions[index];
            Debug.Log($"OptionBox: {pick.Line.Text.Text}");

            for (var i = 0; i < _optionButtons.Count; i++) {
                if (i == index) continue;
                Destroy(_optionButtons[i].gameObject);
            }

            return pick;
        }
    }
}
