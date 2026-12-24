using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Yarn.Unity;

namespace Oneiric.Yarnball {
    public class OptionBox : MonoBehaviour {
        public OptionButton TextBoxPrefab;
        List<OptionButton> _textBoxes = new();
        #nullable enable
        public async YarnTask<DialogueOption?> RunOptionsAsync(DialogueOption[] dialogueOptions, LineCancellationToken cancellationToken) {
            _textBoxes.Clear();

            var completionSource = new UniTaskCompletionSource<DialogueOption?>();
            
            foreach (var option in dialogueOptions) {
                var textBox = Instantiate(TextBoxPrefab, transform)
                    .SetText(option.Line.Text.Text)
                    .SetCallback(() => completionSource.TrySetResult(option));
                _textBoxes.Add(textBox);
            }
            
            return await completionSource.Task;
        }
    }
}
