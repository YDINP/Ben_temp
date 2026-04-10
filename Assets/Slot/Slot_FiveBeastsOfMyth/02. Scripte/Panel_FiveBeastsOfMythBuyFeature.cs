using UnityEngine;
using UnityEngine.UI;

namespace TEMP.Slot.FiveBeastsOfMyth {
    public class Panel_FiveBeastsOfMythBuyFeature : Panel_BuyFeature {
        private Image i_main;
        [SerializeField]
        private Sprite[] main_sprites;


        protected override void Awake() {
            base.Awake();
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnProgressInfoClear, OnClickBuyFeature);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, eSpinType>(eSlotEventType.OnChangeSpinType, OnChangeSpinType);

            canvasGroup.TryGetComponent(out i_main);
        }

        protected override void OnClickBuyFeature() {
            canBuyNode.SetActive(false);
            alreadyBuyNode.SetActive(true);
        }

        protected void OnChangeSpinType(eSpinType type) {
            if (type == eSpinType.FreeSpin) {
                i_main.sprite = main_sprites[1];
                featrueCostLabel.gameObject.SetActive(false);
            } else {
                i_main.sprite = main_sprites[0];
                featrueCostLabel.gameObject.SetActive(true);
            }
        }
    }
}