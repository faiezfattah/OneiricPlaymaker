using System.Threading;
using LitMotion;
using LitMotion.Extensions;
using UnityEngine;
using Yarn.Unity;

namespace Oneiric.Playmaker.Dialogue {
    public class DialogueOptionPresenter {
        GameObject[] _optionsBubble;
        Vector3 _optionScale;
        public DialogueOptionPresenter(GameObject[] optionsBubble) {
            _optionsBubble = optionsBubble;
            foreach (var optionBubble in _optionsBubble) {
                _optionScale = optionBubble.transform.localScale;
                optionBubble.transform.localScale = Vector3.zero;
            }
        }
        public async YarnTask<DialogueOption> RunOptionsAsync(DialogueOption[] dialogueOptions, CancellationToken cancellationToken) {
            var seq = LSequence.Create();
            foreach (var optionBubble in _optionsBubble) {
                seq.Insert(0,
                    LMotion.Create(Vector3.zero, _optionScale, 0.25f)
                        .WithEase(Ease.InOutCubic)
                        .BindToLocalScale(optionBubble.transform)
                );
            }

            await seq.Run();

            await YarnTask.Delay(3000);

            var seq2 = LSequence.Create();
            foreach (var optionBubble in _optionsBubble) {
                seq2.Insert(0,
                    LMotion.Create(_optionScale, Vector3.zero, 0.25f)
                        .WithEase(Ease.InOutCubic)
                        .BindToLocalScale(optionBubble.transform)
                );
            }

            await seq2.Run();

            return await YarnTask.FromResult<DialogueOption>(null);
        }
    }
}