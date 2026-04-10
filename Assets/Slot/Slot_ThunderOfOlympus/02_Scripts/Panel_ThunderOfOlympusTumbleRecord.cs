using TEMP.Slot;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Panel_ThunderOfOlympusTumbleRecord : Panel_TumbleRecord {
    protected override void Awake() {
        base.Awake();
        Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, eSpinType>(eSlotEventType.OnChangeSpinType, OnChangeSpinType);

    }
    protected virtual void OnChangeSpinType(eSpinType spinType) {
        if (spinType == eSpinType.Normal) ClearRecord();
    }
}
