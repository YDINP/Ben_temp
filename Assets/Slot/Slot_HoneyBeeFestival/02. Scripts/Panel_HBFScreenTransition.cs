using Spine.Unity;
using System.Collections;
using UnityEngine;

namespace TEMP.Slot.HoneyBeeFestival {
    public class Panel_HBFScreenTransition : Panel_ScreenTransition {


        protected eSpinType CurrentSpinType = eSpinType.Normal;

        protected override void Awake() {
            base.Awake();
        }

        /// <summary>
        /// 적절한 DIM 절정 타이밍에 콜백을 호출하여, 화면 전환을 시도합니다.
        /// </summary>
        protected override IEnumerator CheckReelDimComplete() {
            Master_SlotGameBase.instance.Sound.PlaySFX(eHBFSound.Transition);

            animationController.SetTrigger("open");

            if (CurrentSpinType == eSpinType.Normal) {
                CurrentSpinType = eSpinType.BonusGame;
            } else if (CurrentSpinType == eSpinType.BonusGame) {
                CurrentSpinType = eSpinType.FreeSpin;
            } else if (CurrentSpinType == eSpinType.FreeSpin && (Master_SlotGameBase.instance.Variable.NextSpinType() == eSpinType.Normal || Master_SlotGameBase.instance.Variable.NextSpinType() == eSpinType.None)) {
                CurrentSpinType = eSpinType.Normal;
            }

            if (CurrentSpinType == eSpinType.BonusGame) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnChangeBottomUI, CurrentSpinType == eSpinType.BonusGame ? true : false);
            }
            yield return new WaitForSeconds(1.1f);

            if (CurrentSpinType == eSpinType.BonusGame) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnChangeSpinType, eSpinType.BonusGame);
            } else if (CurrentSpinType == eSpinType.FreeSpin) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnChangeSpinType, eSpinType.FreeSpin);
            } else if (CurrentSpinType == eSpinType.Normal) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnChangeSpinType, eSpinType.Normal);
            }
            TransitionComplete();


            yield return new WaitForSeconds(1);

            if (CurrentSpinType != eSpinType.BonusGame) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnChangeBottomUI, CurrentSpinType == eSpinType.BonusGame ? true : false);
            }
        }
    }
}