using TEMP.Slot;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Panel_ThunderOfOlympusBuyFeature : Panel_BuyFeature {

    protected override void Awake() {
        base.Awake();

        Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, eSpinType>(eSlotEventType.OnChangeSpinType, OnChangeSpinType);
    }

    protected void OnChangeSpinType(eSpinType spinType) {
        switch (spinType) {
            case eSpinType.Normal:
                canvasGroup.gameObject.SetActive(true);
                break;
            case eSpinType.FreeSpin:
                canvasGroup.gameObject.SetActive(false);
                break;
        }
    }
}
