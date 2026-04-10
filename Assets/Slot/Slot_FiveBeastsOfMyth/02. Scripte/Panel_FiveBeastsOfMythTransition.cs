using Spine.Unity;
using System;
using UnityEngine;
using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot.FiveBeastsOfMyth {
    public class Panel_FiveBeastsOfMythTransition : Panel_ScreenTransition {
        [SerializeField]
        protected SkeletonAnimation five_Spine = null;
        [SerializeField]
        protected CanvasGroup cg_Description = null;
        protected override void ShowTransition(Action onEndFunc) {
            Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.FreeGames_Transition);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.HideBuyFreeSpinButton);
            animationController.SetBool("open", true);

            if (Screen.height > Screen.width) {
                UILibrary.Instance.spinButton.gameObject.SetActive(false);
                UILibrary.Instance.b_betIncrease.gameObject.SetActive(false);
                UILibrary.Instance.b_betDecrease.gameObject.SetActive(false);

                if (cg_Description != null)
                    cg_Description.alpha = 0;
            }

            _onEndFunc = onEndFunc;

            five_Spine.AnimationState.SetAnimation(0, spineName_Start, false);
            base.ShowTransition(onEndFunc);
        }

        protected override void CompleteRoutine_Result() {
            waitEndTransition = true;
        }

        protected override void TransitionComplete() {
            int currentTurn = Master_SlotGameBase.instance.Variable.CurrentTurn;
            TurnData turnData = Master_SlotGameBase.instance.Variable.BetResult.turn[currentTurn];

            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowBuyFreeSpinButton);

            UILibrary.Instance.spinButton.gameObject.SetActive(true);
            UILibrary.Instance.b_betIncrease.gameObject.SetActive(true);
            UILibrary.Instance.b_betDecrease.gameObject.SetActive(true);

            if (cg_Description != null)
                cg_Description.alpha = 1f;

            if (!turnData.isjackpot && Master_SlotGameBase.instance.Variable.NextSpinType() == eSpinType.FreeSpin) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowFreeSpinGained, _onEndFunc);
            } else {
                _onEndFunc?.Invoke();
                _onEndFunc = null;
            }
        }

        public void OnChangeReel() { }
    }
}