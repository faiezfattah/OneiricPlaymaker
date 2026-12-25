using System.Threading;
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
        [SerializeField] float animationDuration = 0.25f;
        [SerializeField] DialogueOptionButton[] optionsBubble;
        [Header("References")]
        [SerializeField] DialogueRunner dialogueRunner;
        DialogueTextPresenter _textPresenter;
        DialogueOptionPresenter _optionPresenter;
        float _initialScale;
        void OnEnable() {
            _textPresenter = new DialogueTextPresenter(dialogueBubble, dialogueText);
            _optionPresenter = new DialogueOptionPresenter(optionsBubble);

            _initialScale = dialogueBubble.transform.localScale.x;
            dialogueBubble.transform.localScale = Vector3.zero;
        }
        [ContextMenu("advance")]
        public void Advance() {
            dialogueRunner.RequestNextLine();
        }
        public override YarnTask OnDialogueCompleteAsync() {
            YarnTask hideDialogueTask = LMotion.Create(Vector3.one * _initialScale, Vector3.zero, animationDuration)
                .WithEase(Ease.InOutCubic)
                .BindToLocalScale(dialogueBubble.transform)
                .ToAwaitable();

            return YarnTask.WhenAll(
                hideDialogueTask,
                _optionPresenter.HideAllOptionsAsync()
            );
        }

        public override YarnTask OnDialogueStartedAsync() {
            return LMotion.Create(Vector3.zero, Vector3.one * _initialScale, animationDuration)
                .WithEase(Ease.InOutCubic)
                .BindToLocalScale(dialogueBubble.transform)
                .ToAwaitable();
            // return YarnTask.CompletedTask;
        }

        public override async YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token) {
            await _textPresenter.RunLineAsync(line, token);
        }

        public override YarnTask<DialogueOption?> RunOptionsAsync(DialogueOption[] dialogueOptions, LineCancellationToken cancellationToken) {
            return _optionPresenter.RunOptionsAsync(dialogueOptions, cancellationToken.HurryUpToken);
        }
        
        public override YarnTask OnNodeEnter(string nodeName, CancellationToken token = default(CancellationToken)) {
            dialogueRunner.Stop();
            
            var headers = dialogueRunner.Dialogue.GetHeaders(nodeName);
            var location = dialogueRunner.Dialogue.GetHeaderValue(nodeName, "location");
            var transition = dialogueRunner.Dialogue.GetHeaderValue(nodeName, "transition");

            dialogueRunner.StartDialogue(nodeName);

            return YarnTask.CompletedTask;
        }
    }
}