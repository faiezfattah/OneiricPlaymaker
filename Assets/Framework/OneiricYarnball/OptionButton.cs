using UnityEngine;
using TMPro;
using System;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;


namespace Oneiric.Yarnball {
    public class OptionButton : MonoBehaviour {
        [SerializeField] TextMeshProUGUI _text;
        [SerializeField] Button _button;
        Action _cb;
        public OptionButton SetText(string text) {
            _text.text = text;
            return this;
        }
        public OptionButton SetCallback(Action cb) {
            _cb = cb;
            return this;
        }
        public UniTask AwaitPress() {
            return _button.OnClickAsync();
        }
        void Awake() {
            _button.onClick.AddListener(() => _cb?.Invoke());
        }
        void OnDestroy() {
            _button.onClick.RemoveAllListeners();
        }
    }
}