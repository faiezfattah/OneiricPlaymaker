using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using Yarn.Unity;

namespace Oneiric.Yarnball {
    public class TransientLayout : Layout {
        public RectTransform Root;
        public DialogueBox DialogueBoxPrefab;
        public OptionBox OptionBoxPrefab;
        public override UniTask RunLineAsync(LocalizedLine line, LineCancellationToken token, int boxId) {
            var textbox = Instantiate(DialogueBoxPrefab, Root);
            return textbox.SetText(line, token.HurryUpToken);
        }
        public override async UniTask<DialogueOption?> RunOptionsAsync(DialogueOption[] dialogueOptions, LineCancellationToken cancellationToken, int boxId) {
            var optionBox = Instantiate(OptionBoxPrefab, Root);
            return await optionBox.RunOptionsAsync(dialogueOptions, cancellationToken);
        }
    }
}