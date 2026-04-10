using TEMP.Slot;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TEMP.Slot.ThunderOfOlympus {
    public class Panel_ThunderOfOlympusSlotCommonUI : Panel_SlotCommonUI {
        public override bool GetCreditCardCoinUpSoundCheck() {
            return checkCreditCardCoinUpSound && !(Master_SlotGameBase.instance.Variable.TurboSpin || Master_SlotGameBase.instance.Variable.SpacebarDown);
        }
    }
}