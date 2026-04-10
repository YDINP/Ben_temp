using System;
using TEMP.Slot;
using TEMP.Slot.HoneyBeeFestival;
using UnityEngine;

public class Panel_HBFJackpot : Panel_Jackpot {
    protected override void Awake() {
        base.Awake();

        Master_SlotGameBase.instance.Event.RegisterEvent<eHBFSlotEventType, int>(eHBFSlotEventType.ShowJackpot, OnPlayJackpotAni);
    }


    private void OnPlayJackpotAni(int n) {
        JackPotWinUpdate();

        switch (n) {
            case 0: // Major
                for (int i = 0; i < jackpots.Length; i++) {
                    (jackpots[i] as Graphic_HBFJackpot).OnPlayMajor();
                }
                break;
            case 1: // Mega
                for (int i = 0; i < jackpots.Length; i++) {
                    (jackpots[i] as Graphic_HBFJackpot).OnPlayMega();
                }
                break;
            case 2: // Grand
                for (int i = 0; i < jackpots.Length; i++) {
                    (jackpots[i] as Graphic_HBFJackpot).OnPlayGrand();
                }
                break;
        }
    }
}
