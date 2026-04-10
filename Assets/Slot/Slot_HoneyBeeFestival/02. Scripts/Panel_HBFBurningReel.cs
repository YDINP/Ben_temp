using TEMP.Sound;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TEMP.Slot.HoneyBeeFestival {
    public class Panel_HBFBurningReel : Panel_BurningReel {

        private Data_SoundID burningSound;

        protected override void PlayBurningSound(int reelIdx) {
            burningSound = Master_SlotGameBase.instance.Sound.PlayHPE(eHBFSound.Burning);
        }
        protected override void StopBurningSound() {
            Master_SlotGameBase.instance.Sound.StopHPE(burningSound);
        }
    }
}
