using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Events;

namespace TEMP.Slot {
    public class Graphic_NoButtonPopup : Graphic_PopUp {
        [SerializeField]
        private Text t_context;
        public float autoCloseTime = 3f;
        private WaitForSeconds waitAutoCloseTime = new WaitForSeconds(3);
        public void UpdateText(string s) {
            waitAutoCloseTime = new WaitForSeconds(autoCloseTime);
            if (t_context != null)
                t_context.text = s;
        }

        public virtual void OnClickCLOSE() {
            Hide();
        }

        protected override void ShowAnimation(UnityAction callback = null) {
            base.ShowAnimation(callback);
            StartCoroutine(AutoCloseRoutine());
        }

        private IEnumerator AutoCloseRoutine() {
            yield return waitAutoCloseTime;
            Hide();
        }
    }
}