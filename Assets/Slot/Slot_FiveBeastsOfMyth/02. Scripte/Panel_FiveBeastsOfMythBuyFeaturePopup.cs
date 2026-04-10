using TEMP.Sound;
using UnityEngine;

namespace TEMP.Slot.FiveBeastsOfMyth {
    public class Panel_FiveBeastsOfMythBuyFeaturePopup : Panel_BuyFeaturePopup {
        [SerializeField]
        protected Animator ani = null;

        protected bool IsOk = false;


        protected override void ShowBuyFeaturePopup() {
            graphic.gameObject.SetActive(true);

            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_PP_Open);

            ani.SetBool("open", true);

            Master_SlotGameBase.instance.Variable.IsShowBuyFeaturePopup = true;
        }


        protected override void CloseAnimation(bool isOk) {
            IsOk = isOk;
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_PP_Cancle);

            ani.SetBool("open", false);

            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateAuto);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateAutoCount);


            if (Master_SlotGameBase.instance.Variable.AutoSpinCount > 0) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.TryStartAuto);
            }
        }


        public void OnOpenComplete() {
            graphic.interactable = true;
        }


        public void OnCloseComplete() {
            if (IsOk) {
                switch (FeatureType) {
                    case eFeatureType.Free:
                        Master_SlotGameBase.instance.FeatureBet(Master_SlotGameBase.instance.Status.CashItemData[0].id);
                        break;
                    case eFeatureType.Bonus:
                        Master_SlotGameBase.instance.FeatureBonusBet(Master_SlotGameBase.instance.Status.CashItemData[0].id);
                        break;
                }
            }
            Master_SlotGameBase.instance.Variable.IsShowBuyFeaturePopup = false;
        }
    }
}