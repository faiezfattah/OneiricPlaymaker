using System;
using Cysharp.Threading.Tasks;
using TMPro;
using Yarn.Unity;

namespace Oneiric.Yarnball {
    public class FixedLayout : Layout {
        public LayoutEntry[] Entry;
        public override UniTask RunLineAsync(LocalizedLine line, LineCancellationToken token, int boxId) {
            var textBox = GetBox(boxId);
            if (textBox == null) {
                throw new Exception($"No box found with id {boxId}");
            }

            return textBox.SetText(line, token.HurryUpToken);
        }
        public DialogueBox GetBox(int boxId) {
            return Array.Find(Entry, e => e.BoxId == boxId).DialogueBox;
        }
        public override async UniTask<DialogueOption?> RunOptionsAsync(DialogueOption[] dialogueOptions, LineCancellationToken cancellationToken, int boxId) {
            // var optionBox = Instantiate(OptionBoxPrefab, transform);
            // await optionBox.RunOptionsAsync(dialogueOptions, cancellationToken);
            return null;
        }
        
        [Serializable]
        public struct LayoutEntry {
            public int BoxId;
            public DialogueBox DialogueBox;
        }
    }
}