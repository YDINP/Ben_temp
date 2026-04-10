using TEMP.Slot.FiveBeastsOfMyth;
using TEMP.Slot;
using UnityEngine;
using System;

public class Panel_FiveBeastsOfMythMinigameResultPopup : Panel_FiveBeastsOfMythFreeSpinEndPopup {
    protected long progressiveResult = 0;
    protected override void Awake() {
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickAnyScreenClick, Close);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.TrySpacebarSkipBtn, Close);
        Master_SlotGameBase.instance.Event.RegisterEvent<eFiveBeastsOfMythSlotEventType, long, Action>(eFiveBeastsOfMythSlotEventType.ShowProgressiveJackpotResult, ShowProgressiveJackpotResult);
    }
    protected void ShowProgressiveJackpotResult(long n, Action onEndFunc) {
        base.ShowFreeSpinResult(onEndFunc);
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateDescription);
        progressiveResult = n;
    }
    protected override void SetTotalMoney() {
        Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.FreeGames_EndPopup_CoinUp);
        TxtTotalMoney.SetTextWithoutAnim(0);
        TxtTotalMoney.SetLinearText(progressiveResult, 1.5f);
    }
    protected override void CloseComplete() { }
    protected override void CallTransition() {
        if (_onEndFunc != null) {
            _onEndFunc();
            _onEndFunc = null;
        }
    }
}
