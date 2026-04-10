using TEMP.Sound;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TEMP.Slot.FiveBeastsOfMyth {
    public class Panel_FiveBeastsOfMythFreeSpinPopup : Panel_FreeSpinStartPopup {
        [Header("5LM")]
        [SerializeField]
        private Image[] Multipier = null;

        protected override void Awake() {
            base.Awake();

            Master_SlotGameBase.instance.Event.RegisterEvent<eFiveBeastsOfMythSlotEventType, Action>(eFiveBeastsOfMythSlotEventType.Remain_FreeGames, ShowFreeSpinGained_Re);
        }

        public void ShowFreeSpinGained_Re(Action action) {
            UpdateTextSprite();

            base.ShowFreeSpinGained(action);
        }

        protected override void PlaySound() {
            base.PlaySound(); 
            Master_SlotGameBase.instance.Sound.PlayBGM(eFiveBeastsOfMythSound.FreeGames_Start_Popup_BGM);
        }

        private void UpdateTextSprite() {
            if ((Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth).GetSelectW1Color() == "6") {
                Multipier[0].sprite = Global_FiveBeastsOfMythResource.Ins.GetMultiplier((Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth).randomWildMul[0][0]);
                Multipier[1].sprite = Global_FiveBeastsOfMythResource.Ins.GetMultiplier((Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth).randomWildMul[0][1]);
                Multipier[2].sprite = Global_FiveBeastsOfMythResource.Ins.GetMultiplier((Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth).randomWildMul[0][2]);
            } else {
                int index = int.Parse((Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth).GetSelectW1Color());
                Multipier[0].sprite = Global_FiveBeastsOfMythResource.Ins.Multipier[index];
                Multipier[1].sprite = Global_FiveBeastsOfMythResource.Ins.Multipier[index + 1];
                Multipier[2].sprite = Global_FiveBeastsOfMythResource.Ins.Multipier[index + 2];
            }
        }

        public override void ShowFreeSpinGained(Action action) {
            UpdateTextSprite();

            Global_FreespinVariable Variable = Master_SlotGameBase.instance.Variable as Global_FreespinVariable;
            int total = Variable.GetFreeSpinEachTurn[0];
            isRetrigger = Variable.FreeSpinCounter != 0;
            foreach (TMP_Text text in tmp_TxtSpinCount) {
                text.text = (isRetrigger ? "+" : "") + total;
            }
            foreach (Text text in t_TxtSpinCount) {
                text.text = (isRetrigger ? "+" : "") + total;
            }
            _onCloseAction = action;
            Open();
        }

        protected override void CallTransition() { }

        protected override void CloseComplete() {
            if (_onCloseAction != null) { 
                _onCloseAction.Invoke();
                _onCloseAction = null;
            } else Master_SlotGameBase.instance.Event.CallEvent(eFiveBeastsOfMythSlotEventType.FreeGameStart);

            Master_SlotGameBase.instance.Sound.PlayBGM(eSlot_Sound.BGM_FreeGames);
        }
    }
}