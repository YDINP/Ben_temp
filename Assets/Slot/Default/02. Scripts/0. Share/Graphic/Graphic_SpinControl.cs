using TEMP.Slot;
using TEMP.Sound;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TEMP.Slot {
    public class Graphic_SpinControl : MonoBehaviour {
        public virtual void OnGameEnd() {
            UILibrary.Instance.spinButton.OnGameEnd();
            //Master_SlotGameBase.instance.Variable.TurboSpin = UILibrary.Instance.tg_FastToggle.isOn;
        }
        public virtual void OnPreBetting() {
            UILibrary.Instance.spinButton.OnPreBetting();
        }
        public virtual void AutoSpinRestore() {
            if (Master_SlotGameBase.instance.Variable.AutoCountSave == 0) return;

            Master_SlotGameBase.instance.Variable.AutoSpinCount = Master_SlotGameBase.instance.Variable.AutoCountSave;
            Master_SlotGameBase.instance.Variable.AutoCountSave = 0;
        }

        public virtual void OnChangeSpinType(eSpinType type) {
            //if (type == eSpinType.Normal) {
            //    UILibrary.Instance.tg_FastToggle.interactable = true;
            //} else {
            //    UILibrary.Instance.tg_FastToggle.interactable = false;
            //}
        }


        /// <summary>
        /// 현재 스핀 상황에 맞춰서 스핀 버튼의 Sprite를 갱신해줍니다.
        /// </summary>
        public virtual void UpdateSpinButtonSprite(eButtonState_Slot currentButtonStatus) {
            switch (currentButtonStatus) {
                case eButtonState_Slot.CanSpin:
                    if (Master_SlotGameBase.instance.Variable.AutoSpinCount <= 0 && Master_SlotGameBase.instance.Variable.AutoSpinCount != -1) {
                        UILibrary.Instance.spinButton.button.image.sprite = UILibrary.Instance.SpinBtnImage[0];
                    } else {
                        UILibrary.Instance.spinButton.button.image.sprite = UILibrary.Instance.AutoSprite[0];
                    }
                    break;

                case eButtonState_Slot.DoNothing:
                    if (Master_SlotGameBase.instance.Variable.AutoSpinCount <= 0 && Master_SlotGameBase.instance.Variable.AutoSpinCount != - 1) {
                        UILibrary.Instance.spinButton.button.image.sprite = UILibrary.Instance.SkipBtnImage[0];
                    } else {
                        UILibrary.Instance.spinButton.button.image.sprite = UILibrary.Instance.AutoSprite[0];
                    }
                    break;

                case eButtonState_Slot.CanSkip:
                    if (Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature()) {
                        UILibrary.Instance.spinButton.button.image.sprite = UILibrary.Instance.SkipBtnImage[0];
                    }
                    else if (Master_SlotGameBase.instance.Variable.AutoSpinCount <= 0 && Master_SlotGameBase.instance.Variable.AutoSpinCount != -1 && UILibrary.Instance.spinButton.button.image.sprite != UILibrary.Instance.AutoSprite[0]) {
                        UILibrary.Instance.spinButton.button.image.sprite = UILibrary.Instance.SkipBtnImage[0];
                    } else {
                        UILibrary.Instance.spinButton.button.image.sprite = UILibrary.Instance.AutoSprite[0];
                    }
                    break;
            }
        }
        public virtual void UpdateAutoSpin(int autoCount, Graphic_NumericText _txtWinValue) {
            SpriteState spriteState = new SpriteState();

            UILibrary.Instance.TxtAutoCounter.AutoSpinCountUpdate(autoCount);

            if (0 < autoCount || autoCount == -1) {
                //UILibrary.Instance.spinButton.button.image.sprite = UILibrary.Instance.AutoSprite[0];
                spriteState.pressedSprite = UILibrary.Instance.AutoSprite[1];

                UILibrary.Instance.TxtAutoCounter.gameObject.SetActive(true);
            } else {
                //UILibrary.Instance.spinButton.button.image.sprite = UILibrary.Instance.SpinBtnImage[0];
                spriteState.pressedSprite = UILibrary.Instance.SpinBtnImage[1];

                UILibrary.Instance.TxtAutoCounter.gameObject.SetActive(false);
            }
            UILibrary.Instance.spinButton.button.spriteState = spriteState;
        }
        #region Button CallBack
        public virtual void OnClickAutoCountButton(int count) {
            //UILibrary.Instance.autospinPopup.SetActive(false);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnCloseAutoSpinPopup);

            if (!Master_SlotGameBase.instance.CheckEnoughMoney()) {
                return;
            }

            Master_SlotGameBase.instance.Variable.AutoSpinCount = count;
            Master_SlotGameBase.instance.Variable.CanShowQuickSpinPanel = false;
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);

            if (!Master_SlotGameBase.instance.Variable.IsShowBuyFeaturePopup) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.TryStartAuto);
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateAutoCount);
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateAuto);
            }
        }
        //public virtual void OnChangedFastToggle() {
        //    if (Master_SlotGameBase.instance != null) {
        //        Master_SlotGameBase.instance.Variable.TurboSpin = UILibrary.Instance.tg_FastToggle.isOn;
        //        Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
        //    }
        //}
        #endregion
    }
}