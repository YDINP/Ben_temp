using TEMP.Sound;
using System;
using TMPro;
using UnityEngine.UI;
using UnityEngine;

namespace TEMP.Slot.FiveBeastsOfMyth {
    public class Panel_FiveBeastsOfMythFreeSpinRemainPopup : Panel_FiveBeastsOfMythFreeSpinPopup {
        protected override void Awake() {
            base.Awake();
            Master_SlotGameBase.instance.Event.RegisterEvent<eFiveBeastsOfMythSlotEventType, Action>(eFiveBeastsOfMythSlotEventType.Remain_FreeGames, FreeGameRemainPopupOpen);
        }

        public override void ShowFreeSpinGained(Action action) {
            Debug.Log("");
        }

        public override void Open() { }

        protected void FreeGameRemainPopupOpen(Action action) {
            var Variable = Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth;
            var total = Variable.GetCurrentFreeSpin();

            foreach (TMP_Text text in tmp_TxtSpinCount) {
                text.text = (isRetrigger ? "+" : "") + total;
            }
            foreach (Text text in t_TxtSpinCount) {
                text.text = (isRetrigger ? "+" : "") + total;
            }

            _onCloseAction = action;
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFX_NM_FreeGamesStart);
            //animationController.setValue("open", true);
            //for (let i = 0; i < spine.length; i++) {
            //    spine[i].setAnimation(0, animationNames[0], false);
            //}
        }

        public override void Close() {
            if (isOpenComplete == false) return;

            base.Close();
        }

        protected override void CloseComplete() {
            if (!isRetrigger) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.UpdateFreeSpinCount);
            }
            if (_onCloseAction != null) _onCloseAction();
        }
    }
}
