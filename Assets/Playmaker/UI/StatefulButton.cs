using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Oneiric.Playmaker.UI {
    [RequireComponent(typeof(Image))]
    public class StatefulButton : Button {
        [Header("Extra Events")]
        public UnityEvent onPressBegan = new();
        public UnityEvent onPressEnded = new();

        bool _pressed;

        public override void OnPointerDown(PointerEventData eventData) {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            base.OnPointerDown(eventData);

            if (_pressed) return;
            _pressed = true;

            onPressBegan.Invoke();
        }

        public override void OnPointerUp(PointerEventData eventData) {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            base.OnPointerUp(eventData);
            
            if (!_pressed) return;
            _pressed = false;

            onPressEnded.Invoke();
        }

        protected override void OnDisable() {
            if (_pressed) {
                _pressed = false;
                onPressEnded.Invoke();
            }
            base.OnDisable();
        }
    }
}