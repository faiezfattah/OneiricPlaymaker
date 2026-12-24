using Cysharp.Threading.Tasks;
using TMPro;
using Yarn.Unity;

namespace Oneiric.Yarnball {
    public class TransientLayout : Layout {
        public DialogueBox DialogueBoxPrefab;
        public OptionBox OptionBoxPrefab;
        public override UniTask RunLineAsync(LocalizedLine line, LineCancellationToken token, int boxId) {
            var textbox = Instantiate(DialogueBoxPrefab, transform);
            return textbox.SetText(line, token.HurryUpToken);
        }
        public override async UniTask RunOptionsAsync(DialogueOption[] dialogueOptions, LineCancellationToken cancellationToken, int boxId) {
            var optionBox = Instantiate(OptionBoxPrefab, transform);
            await optionBox.RunOptionsAsync(dialogueOptions, cancellationToken);
        }
    }
}