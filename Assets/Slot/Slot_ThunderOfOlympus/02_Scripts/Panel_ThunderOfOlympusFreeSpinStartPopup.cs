using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static TEMP.Slot.ThunderOfOlympus.SoundLibrary_ThunderOfOlympus;

namespace TEMP.Slot.ThunderOfOlympus {
    public class Panel_ThunderOfOlympusFreeSpinStartPopup : Panel_FreeSpinStartPopup {
        [SerializeField]
        protected GameObject Title;
        [SerializeField]
        protected GameObject extraTitle;
        [SerializeField]
        protected GameObject anyclick;
        public override void ShowFreeSpinGained(Action action) {
            Global_FreespinVariable Variable = Master_SlotGameBase.instance.Variable as Global_FreespinVariable;
            int total = Variable.GetCurrentFreeSpin();
            isRetrigger = Variable.FreeSpinCounter != 0;
            
            Master_ThunderOfOlympus.instance.Sound.PlaySFX(GOO_Sound.FREEGAMES_POPUP_BGM);

            Title.SetActive(!isRetrigger);
            extraTitle.SetActive(isRetrigger);
            anyclick.SetActive(!isRetrigger);
            foreach (Text text in t_TxtSpinCount) {
                text.text = (isRetrigger ? "+" : "") + total;
            }
            _onCloseAction = action;
            Open();
        }
    }
}
