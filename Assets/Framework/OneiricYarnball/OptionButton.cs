using UnityEngine;
using TMPro;
using System;


namespace Oneiric.Yarnball {
    public class OptionButton : MonoBehaviour {
        [SerializeField] TextMeshProUGUI Text;
        Action _cb;
        public OptionButton SetText(string text) {
            Text.text = text;
            return this;
        }
        public OptionButton SetCallback(Action cb) {
            _cb = cb;
            return this;
        }
    }
}