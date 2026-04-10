using TEMP.Slot;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Panel_MegaWayReel : Panel_FreeSpinReel {
    protected override void OnGameStart() {
        Master_MegaWaySlot.instance.Event.CallEvent(eSlotEventType.UpdateMegaWayCounting, -1, Master_MegaWaySlot.instance.Variable.IsForceSkip());
        base.OnGameStart();
    }

    protected override void LoadSnapShot() { }
}
