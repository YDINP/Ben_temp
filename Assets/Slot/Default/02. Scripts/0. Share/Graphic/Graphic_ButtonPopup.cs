using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine;

namespace TEMP.Slot {
    public class Graphic_ButtonPopup : Graphic_PopUp {
        private UnityAction ok_cb;
        private UnityAction cancle_cb;
        [SerializeField]
        private Text t_context;

        public virtual void UpdateText(string s) {
            if (t_context != null)
                t_context.text = s;
        }

        protected override void InputEscape() {
            if (_isPopUpShow) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.InputEscapeEnd);
                OnClickCLOSE();
            }
        }

        public virtual void RegisterOKCallback(UnityAction callback) {
            ok_cb = callback;
        }
        public virtual void RegisterCancleCallback(UnityAction callback) {
            cancle_cb = callback;
        }

        public virtual void OnClickOK() {
            ok_cb?.Invoke();
            Hide();
        }

        public virtual void OnClickCLOSE() {
            cancle_cb?.Invoke();
            Hide();
        }
    }
}