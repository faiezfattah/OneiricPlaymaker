using LitMotion;
using LitMotion.Extensions;
using TMPro;
using UnityEngine;
using Yarn.Unity;

namespace Oneiric.Playmaker.Dialogue {
    public class DialogueTextPresenter {
        GameObject _dialogueBubble;
        TextMeshProUGUI _dialogueText;
        public DialogueTextPresenter(GameObject dialogueBubble, TextMeshProUGUI dialogueText) {
            _dialogueBubble = dialogueBubble;
            _dialogueText = dialogueText;
        }
        public async YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token) {            
            _dialogueText.text = string.Empty;

            // await LMotion.Create(Vector3.zero, Vector3.one, 0.25f)
            //     .WithEase(Ease.InOutCubic)
            //     .BindToLocalScale(_dialogueBubble.transform)
            //     .ToAwaitable();

            _dialogueText.text = line.Text.Text;

            await LMotion.Create(0, line.Text.Text.Length, line.Text.Text.Length * 0.05f)
                    .BindToMaxVisibleCharacters(_dialogueText)
                    .ToUniTask(CancelBehavior.Complete, token.HurryUpToken)
                    .SuppressCancellationThrow();

            _dialogueText.text = line.Text.Text;
            _dialogueText.maxVisibleCharacters = line.Text.Text.Length;

            await YarnTask
                .WaitUntilCanceled(token.NextContentToken)
                .SuppressCancellationThrow();

            // await LMotion.Create(Vector3.one, Vector3.zero, 0.25f)
            //     .WithEase(Ease.InOutCubic)
            //     .BindToLocalScale(_dialogueBubble.transform)
            //     .ToUniTask();
        }
    }
}