using UnityEngine;
using TMPro;
using VContainer;
using Cysharp.Threading.Tasks;
using System.Threading;
using Yarn.Unity;
namespace Oneiric.Yarnball {
    public class DialogueBox : MonoBehaviour {
        [SerializeField] TextMeshProUGUI _textBox;
        [field: SerializeField] public int Id { get; private set; }
        [Inject] YarnballRunner _runner;
        void Awake() {
            _textBox.text = "";
            _runner.DialogueBoxes.Add(this);
        }
        void OnDestroy()
        {
            _runner.DialogueBoxes.Remove(this);
        }
        public async UniTask SetText(LocalizedLine line, CancellationToken cancellationToken) {
            _textBox.text = line.Text.Text;
        }
    }
}
