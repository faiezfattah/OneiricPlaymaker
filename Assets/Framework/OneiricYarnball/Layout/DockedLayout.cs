using System;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using Yarn.Unity;

namespace Oneiric.Yarnball {
    public class DockedLayout : Layout {
        [SerializeField] DialoguePresenterBase _line;
        [SerializeField] DialoguePresenterBase _option;
        public override UniTask RunLineAsync(LocalizedLine line, LineCancellationToken token, int boxId) {
            return _line.RunLineAsync(line, token);
        }
        public override UniTask<DialogueOption?> RunOptionsAsync(DialogueOption[] dialogueOptions, LineCancellationToken cancellationToken, int boxId) {
            return _option.RunOptionsAsync(dialogueOptions, cancellationToken);
        }
    }
}