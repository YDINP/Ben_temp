using DG.Tweening;
using TEMP.Slot;
using TEMP.Sound;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Panel_ThunderOfOlympusBuyFeaturePopup : Panel_BuyFeaturePopup {
    protected bool IsOk;
    protected override void ShowBuyFeaturePopup() {
        graphic.gameObject.SetActive(true);

        gameObject.GetComponent<Animator>().SetBool("open", true);
        graphic.interactable = true;

        Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_PP_Open);
        Master_SlotGameBase.instance.Variable.IsShowBuyFeaturePopup = true;
    }
    protected override void CloseAnimation(bool isOk) {
        IsOk = isOk;
        gameObject.GetComponent<Animator>().SetBool("open", false);
        Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_PP_Cancle);

        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateAuto);
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateAutoCount);


        if (Master_SlotGameBase.instance.Variable.AutoSpinCount > 0) {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.TryStartAuto);
        }
    }
    public void OnCompleteClose() {
        Master_SlotGameBase.instance.Variable.IsShowBuyFeaturePopup = false;
        if (IsOk) Master_SlotGameBase.instance.FeatureBet(Master_SlotGameBase.instance.Status.CashItemData[0].id);
    }
    //public override void OnClickOK() {
    //    graphic.interactable = false;
    //    Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_PP_Ok);
    //    CloseAnimation(true);
    //}
    //public override void OnClickCancle() {
    //    graphic.interactable = false;
    //    CloseAnimation(false);
    //}
}
