using System.Threading;
using Cysharp.Threading.Tasks;
using LitMotion.Extensions;
using LitMotion;
using TMPro;
using UnityEngine;
using Yarn.Unity;

namespace Oneiric.Playmaker.Dialogue {
    public class DialogueSpeaker : DialoguePresenterBase {
        [Header("Dialogue Text")]
        [SerializeField] GameObject dialogueBubble;
        [SerializeField] TextMeshProUGUI dialogueText;
        [Header("Dialogue Options ")]
        [SerializeField] DialogueOptionButton[] optionsBubble;
        [Header("References")]
        [SerializeField] DialogueRunner dialogueRunner;
        DialogueTextPresenter _textPresenter;
        DialogueOptionPresenter _optionPresenter;
        void OnEnable() {
            _textPresenter = new DialogueTextPresenter(dialogueBubble, dialogueText);
            _optionPresenter = new DialogueOptionPresenter(optionsBubble);
        }
        [ContextMenu("advance")]
        public void Advance() {
            dialogueRunner.RequestNextLine();
        }
        public override YarnTask OnDialogueCompleteAsync() {
            YarnTask hideDialogueTask = LMotion.Create(Vector3.one, Vector3.zero, 0.25f)
                .WithEase(Ease.InOutCubic)
                .BindToLocalScale(dialogueBubble.transform)
                .ToAwaitable();

            return YarnTask.WhenAll(
                hideDialogueTask,
                _optionPresenter.HideAllOptionsAsync()
            );
        }

        public override YarnTask OnDialogueStartedAsync() {
            return LMotion.Create(Vector3.zero, Vector3.one, 0.25f)
                .WithEase(Ease.InOutCubic)
                .BindToLocalScale(dialogueBubble.transform)
                .ToAwaitable();
            // return YarnTask.CompletedTask;
        }

        public override async YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token) {
            await _textPresenter.RunLineAsync(line, token);
        }

        public override YarnTask<DialogueOption> RunOptionsAsync(DialogueOption[] dialogueOptions, CancellationToken cancellationToken) {
            return _optionPresenter.RunOptionsAsync(dialogueOptions, cancellationToken);
        }
    }
}