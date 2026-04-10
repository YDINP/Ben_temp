using TEMP.Slot;
using TEMP.Slot.ThunderOfOlympus;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static TEMP.Slot.ThunderOfOlympus.SoundLibrary_ThunderOfOlympus;

public class Panel_ThunderOfOlympusBurningReel : Panel_BurningReel {
    protected bool PlayZeusSpine = false;
    protected override void Awake() {
        base.Awake();
        Master_SlotGameBase.instance.Event.RegisterEvent(eThunderOfOlympusSlotEventType.OnInitZeusAction, OnInitZeusCheck);
    }
    public override void ShowReelBurning(int reelIdx) {
        base.ShowReelBurning(reelIdx);
        BurningReels[reelIdx].GetComponent<Animator>().Play("BonusReelEFF", 0, 0);
        Master_ThunderOfOlympus.instance.Sound.PlaySFX(GOO_Sound.MULTIPLIER_ARREAR_READY);
        if (!PlayZeusSpine) {
            PlayZeusSpine = true;
            Master_SlotGameBase.instance.Event.CallEvent(eThunderOfOlympusSlotEventType.OnTryZeusAction);
        }
    }
    protected void OnInitZeusCheck() {
        PlayZeusSpine = false;
    }
}
