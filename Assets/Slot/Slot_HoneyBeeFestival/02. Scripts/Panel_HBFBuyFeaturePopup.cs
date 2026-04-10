using DG.Tweening;
using TEMP.Sound;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TEMP.Slot.HoneyBeeFestival {
    public class Panel_HBFBuyFeaturePopup : Panel_BuyFeaturePopup {

        [SerializeField] Animator ani_popup;

        [SerializeField] CanvasGroup dim;

        protected override void ShowBuyFeaturePopup() {

            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_PP_Open);

            dim.DOFade(1f, 0.4f).OnComplete(() => {
                graphic.interactable = true;
            });

            ani_popup.SetBool("open", true);

            Master_SlotGameBase.instance.Variable.IsShowBuyFeaturePopup = true;
        }

        bool isOkClick = false;

        protected override void CloseAnimation(bool isOk) {
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_PP_Cancle);

            ani_popup.SetBool("open", false);
            isOkClick = isOk;

            // 결과

            // 0-- 여기까지

            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateAuto);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateAutoCount);

            Master_SlotGameBase.instance.Variable.IsShowBuyFeaturePopup = false;

            if (Master_SlotGameBase.instance.Variable.AutoSpinCount > 0) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.TryStartAuto);
            }
        }

        public void OpenComplete() {

            graphic.interactable = true;
        }

        public void CloseComplete() {
            dim.DOFade(0f, 0.2f);

            if (isOkClick) {
                switch (FeatureType) {
                    case eFeatureType.Free:
                        Master_SlotGameBase.instance.FeatureBet(Master_SlotGameBase.instance.Status.CashItemData[0].id);
                        break;
                    case eFeatureType.Bonus:
                        Master_SlotGameBase.instance.FeatureBonusBet(Master_SlotGameBase.instance.Status.CashItemData[0].id);
                        break;
                }
            }
        }
    }
}
