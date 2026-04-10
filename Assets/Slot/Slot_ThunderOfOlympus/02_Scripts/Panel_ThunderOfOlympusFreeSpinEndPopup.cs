using TEMP.Sound;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace TEMP.Slot.ThunderOfOlympus {
    public class Panel_ThunderOfOlympusFreeSpinEndPopup : Panel_FreeSpinEndPopup {
        [SerializeField]
        protected TMP_Text resultText;
        protected override void ShowFreeSpinResult(Action onEndFunc) {
            _onEndFunc = onEndFunc;
            if (null != t_TxtSpinCount) {
                t_TxtSpinCount.text = (Master_SlotGameBase.instance.Variable as Global_FreespinVariable).FreeSpinCounter.ToString();
            }
            if (null != tmp_TxtSpinCount) {
                tmp_TxtSpinCount.text = (Master_SlotGameBase.instance.Variable as Global_FreespinVariable).FreeSpinCounter.ToString();
            }
            TxtTotalMoney.SetTextWithoutAnim(0);
            isOpenComplete = false;
            Open();
        }
        protected override void SetTotalMoney() {
            Global_SlotVariable variable = Master_ThunderOfOlympus.instance.Variable;
            TxtTotalMoney.SetLinearText(variable.ResultSum, 2f);
            resultText.text = "Line Bet " + variable.GetBPL() + " x " + Global_SlotCommonData.CommaString(variable.ResultSum / variable.GetBPL()) + " in " + (variable as Global_FreespinVariable).FreeSpinCounter + " free Spins";
        }
        protected override void PlaySound() {
            Master_SlotGameBase.instance.Sound.StopBGM();
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFX_NM_FreeGamesResult);
        }
        protected override void OpenStart() {
            //연출 적용을 위해선, 확실하게 Active된 상태임을 보장받고 진행해야합니다.
            SetTotalMoney();
            PlaySound();
        }

    }
}