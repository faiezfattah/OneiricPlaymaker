using UnityEngine;
using TMPro;
using VContainer;
using Cysharp.Threading.Tasks;
using System.Threading;
using Yarn.Unity;
using LitMotion;
using LitMotion.Extensions;
namespace Oneiric.Yarnball {
    public class DialogueBox : MonoBehaviour {
        [SerializeField] TextMeshProUGUI _textBox;
        public float Speed = 0.1f;
        [field: SerializeField, Min(1)] public int Id { get; private set; } = 1;
        // [Inject] YarnballRunner _runner;
        void Awake() {
            _textBox.text = "";
            // _runner.DialogueBoxes.Add(this);
        }
        void OnDestroy() {
            // _runner.DialogueBoxes.Remove(this);
        }
        public UniTask SetText(LocalizedLine line, CancellationToken cancellationToken) {
            _textBox.maxVisibleCharacters = 0;
            _textBox.text = line.Text.Text;

            var length = line.Text.Text.Length;

            return LMotion
                .Create(0, length, length * Speed)
                .WithOnCancel(() => _textBox.maxVisibleCharacters = length)
                .WithOnComplete(() => _textBox.maxVisibleCharacters = length)
                .BindToMaxVisibleCharacters(_textBox)
                .ToUniTask(cancellationToken)
                .SuppressCancellationThrow();
        }
    }
}
