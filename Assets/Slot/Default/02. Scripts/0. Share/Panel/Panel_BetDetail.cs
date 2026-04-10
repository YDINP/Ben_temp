using TEMP.Sound;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace TEMP.Slot {
    public class Panel_BetDetail : MonoBehaviour {
        [SerializeField]
        public Graphic_PopUp Popup = null;
        [SerializeField]
        public BetController LinePerCoin;
        [SerializeField]
        public BetController MoneyValue;
        [SerializeField]
        public BetController TotalBet;
        [SerializeField]
        public TMP_Text MultipierBet;
        [SerializeField]
        protected string MultipierBetColor = "#FF9900";


        private void Awake() {
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickBetContorlByBottomUI, OnClickBetContorlByBottomUI);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnUpdateTotalBet, UpdateLables);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnChangeBPL, UpdateLables);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnChangeCoinValue, UpdateLables);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnChangeTotalBetIndex, UpdateLables);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickAnyScreenClick, OnClickAnyScreenClick);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickChangeValueType, UpdateLables);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.BetControlForceClose, BetControlForceClose);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnInitialized, UpdateLables);
            //Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnInitialized, OnClickBetContorlByBottomUI);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.AllClosePopup, PopupClose);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickSpinBtn, PopupClose);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.ShowAutoSpinPopup, PopupClose);

        }

        private void OnEnable() {
            if (Master_SlotGameBase.instance.Status != null)
                OnClickBetContorlByBottomUI();
        }
        private void UpdateLables() {
            LinePerCoin.context.text = Global_SlotCommonData.CommaString(Master_SlotGameBase.instance.Variable.GetBPL());
            MoneyValue.context.text = Global_SlotCommonData.CommaString(Master_SlotGameBase.instance.Variable.GetCoinValue());
            TotalBet.context.text = Global_SlotCommonData.CommaString(Master_SlotGameBase.instance.Status.AnteBet != 0 ? Master_SlotGameBase.instance.Variable.GetTotalAnteBet() : Master_SlotGameBase.instance.Variable.GetTotalBet());
            if (MultipierBet != null /* && Master_SlotGameBase.instance.Status.AnteBet != 0*/) MultipierBet.text = (Master_SlotGameBase.instance.Status.AnteBet != 0 ? Master_SlotGameBase.instance.Variable.GetTotalAnteBet() / Master_SlotGameBase.instance.Variable.GetBPL() : Master_SlotGameBase.instance.Status.HittableLineCount) + "x";
            UpdateButtons();
        }

        private void OnClickAnyScreenClick() {
            Popup.Hide();
        }

        public void OnClickDim() {
            Popup.Hide();
        }

        /// <summary>
        /// 강제로 베팅 설정 창을 닫습니다.
        /// 베팅설정 창의 경우 다른 팝업과 좀 특이하게 관리되는 경우가 많아 추가되었습니다.
        /// </summary>
        private void BetControlForceClose() {
            Popup.Hide();
        }

        private void UpdateButtons() {
            LinePerCoin.ActiveInteractive();
            //MoneyValue.ActiveInteractive();
            TotalBet.ActiveInteractive();

            if (Master_SlotGameBase.instance.Variable.BplIndex == 0) LinePerCoin.minusBtn.interactable = false;
            else if (Master_SlotGameBase.instance.Variable.IsMaxBPL()) LinePerCoin.plusBtn.interactable = false;
            //if (Master_SlotGameBase.instance.Variable.CoinValueIndex == 0) MoneyValue.minusBtn.interactable = false;
            //else if (Master_SlotGameBase.instance.Variable.IsMaxCoinValue()) MoneyValue.plusBtn.interactable = false;
            MoneyValue.plusBtn.interactable = false; 
            MoneyValue.minusBtn.interactable = false;
            if (Master_SlotGameBase.instance.Variable.IsMinTotalbet()) TotalBet.minusBtn.interactable = false;
            else if (Master_SlotGameBase.instance.Variable.IsMaxTotalbet()) TotalBet.plusBtn.interactable = false;
        }

        private void OnClickBetContorlByBottomUI() {
            //if (!Popup.gameObject.activeSelf) {
            //    Popup.Show();
            //} else {
            //    Popup.Hide();
            //}
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.AllClosePopup);
            Popup.Show();
            UpdateButtons();
        }

        public void PopupClose() {
            Popup.Hide();
        }

        public virtual void OnClickClose() {
            if (!Popup.IsPopUpShow) return;

            PopupClose();
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
        }

        public void OnClickLinePerCoinPlus() {
            Master_SlotGameBase.instance.Variable.BplIndex += 1;
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
        }

        public void OnClickLinePerCoinMinus() {
            Master_SlotGameBase.instance.Variable.BplIndex -= 1;
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
        }

        public void OnClickCoinValuePlus() {
            Master_SlotGameBase.instance.Variable.CoinValueIndex += 1;
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
        }

        public void OnClickCoinValueMinus() {
            Master_SlotGameBase.instance.Variable.CoinValueIndex -= 1;
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
        }

        public void OnClickTotalBetPlus() {
            Master_SlotGameBase.instance.Variable.NextTotalbet();
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
        }

        public void OnClickTotalBetMinus() {
            Master_SlotGameBase.instance.Variable.PrevTotalbet();
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
        }
    }

    [Serializable]
    public struct BetController {
        [SerializeField]
        public Button minusBtn;
        [SerializeField]
        public Button plusBtn;
        [SerializeField]
        public TMP_Text context;
        public void ActiveInteractive() {
            minusBtn.interactable = true;
            plusBtn.interactable = true;
        }
    }
}