using System;
using Cysharp.Threading.Tasks;
using Oneiric.Sense.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

namespace Oneiric.Playmaker.Dialogue
{
    public class DialogueOptionButton : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI optionText;
        [SerializeField] SenseGroup showSense;
        [SerializeField] SenseGroup hideSense;


#nullable enable
        Func<DialogueOption?, bool>? _onClick;
        DialogueOption? _option;
        Button? _button;
        void Awake()
        {
            _button = GetComponent<Button>();
            _button.onClick.AddListener(InvokeAction);

        }
        void OnDisable()
        {
            _button?.onClick.RemoveListener(InvokeAction);
        }
        void InvokeAction()
        {
            _onClick?.Invoke(_option);
        }
        void OnEnable()
        {
            Hide().Forget();
        }
        public DialogueOptionButton SetText(string text)
        {
            optionText.text = text;
            return this;
        }
        public DialogueOptionButton SetOption(DialogueOption option)
        {
            _option = option;
            return this;
        }
        public UniTask Show(Func<DialogueOption?, bool> onClick)
        {
            _onClick = onClick;
            showSense.Execute().Forget();
            return UniTask.CompletedTask;
        }
        public UniTask Hide()
        {
            return hideSense.Execute();
        }
    }
}
