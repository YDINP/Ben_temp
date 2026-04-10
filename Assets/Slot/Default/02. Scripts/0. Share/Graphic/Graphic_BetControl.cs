using TEMP.Slot;
using TEMP.Sound;
using UnityEngine;

namespace TEMP.Slot {
    public class Graphic_BetControl : MonoBehaviour {
        /// <summary>
        /// 배팅금을 표시합니다.
        /// </summary>
        public virtual void OnUpdateBetMoney() {
            UILibrary.Instance.t_betMoney.text = Global_SlotCommonData.CommaString(Master_SlotGameBase.instance.Status.AnteBet != 0 ? Master_SlotGameBase.instance.Variable.GetTotalAnteBet() : Master_SlotGameBase.instance.Variable.GetTotalBet()).ToString();
        }
        /// <summary>
        /// 하단 UI의 배팅 +, - 금액의 클릭 여부를 갱신합니다.
        /// </summary>
        public virtual void OnUpdateTotalBetBtn(bool plusActive, bool minusActive) {
            UILibrary.Instance.b_betIncrease.interactable = plusActive;
            UILibrary.Instance.b_betDecrease.interactable = minusActive;
        }
        public virtual void ActiveBetBtn(bool active) {
            UILibrary.Instance.b_betIncrease.interactable = active ? (Master_SlotGameBase.instance.Variable.IsMaxTotalbet() ? false : true) : active;
            UILibrary.Instance.b_betDecrease.interactable = active ? (Master_SlotGameBase.instance.Variable.IsMinTotalbet() ? false : true) : active;
            UILibrary.Instance.b_betMax.interactable = active;
            UILibrary.Instance.b_Auto.interactable = active;
        }

        #region Button CallBack
        public virtual void OnClickAddBetMoney() {
            Master_SlotGameBase.instance.Variable.NextTotalbet();
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickBetContorlByBottomUI);
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
        }

        public virtual void OnClickReduceBetMoney() {
            Master_SlotGameBase.instance.Variable.PrevTotalbet();
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickBetContorlByBottomUI);
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
        }
        public virtual void OnClickMaxBetBtn() {
            Master_SlotGameBase.instance.Variable.SetMaxBet();
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
        }
        #endregion
    }
}