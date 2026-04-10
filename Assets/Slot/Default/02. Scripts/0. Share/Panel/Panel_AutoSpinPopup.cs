using TEMP.Sound;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TEMP.Slot {
    public class Panel_AutoSpinPopup : MonoBehaviour {
        [SerializeField]
        public Graphic_PopUp Popup = null;
        [SerializeField]
        public Toggle TurboSpinToggle;
        [SerializeField]
        public Toggle QuickSpinToggle;
        [SerializeField]
        public Toggle ScreenSkipToggle;
        [SerializeField]
        public TMP_Text t_OkButtonText;
        [SerializeField]
        public GameObject[] autoSpinCountActive;
        [SerializeField]
        public int[] autoSpinCntArry = { 10, 25, 50, 100, -1 }; // -1 : Eternity

        private int autoSpinCount = 10;
        protected virtual void Awake() {
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.ShowAutoSpinPopup, ShowAutoSpinPopup);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickAnyScreenClick, OnClickAnyScreenClick);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.ShowBuyFeaturePopup, OnClickClose);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnCloseAutoSpinPopup, OnClickClose);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.AllClosePopup, OnClickClose);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, bool>(eSlotEventType.SyncQuickToggle, OnSyncQuickToggle);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, eSpinType>(eSlotEventType.OnChangeSpinType, OnChangeSpinType);
        }

        public virtual void ShowAutoSpinPopup() {
            if (!gameObject.activeInHierarchy) return;

            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);

            if (Popup.IsPopUpShow) {
                Popup.Hide();
                return;
            }
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.AllClosePopup);
            //Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateQuickSpinPanel, false);
            Master_SlotGameBase.instance.Variable.CanShowQuickSpinPanel = false;
            Master_SlotGameBase.instance.Variable.IsShowQuickSpinPanel = true;
            Master_SlotGameBase.instance.Variable.ScreenSkip = ScreenSkipToggle.isOn;
            Master_SlotGameBase.instance.Variable.TurboSpin = TurboSpinToggle.isOn;
            Master_SlotGameBase.instance.Variable.QuickSpin = QuickSpinToggle.isOn;
            //Popup.NoCloseBecauseOtherPopup = true;
            Popup.Show();
            //StartCoroutine(AutoTimer());
        }

        public virtual void OnClickClose() {
            if (!Popup.IsPopUpShow) return;

            PopupClose();
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
        }

        /// <summary>
        ///  얘는 좀 특별하게 스핀 도중에 뜨는 팝업이라, 별도로 관리해주는 코드가 추가되었습니다.
        /// </summary>
        protected virtual void OnClickAnyScreenClick() {
            PopupClose();
        }

        public virtual void OnClickStart() {
            PopupClose();

            if (!Master_SlotGameBase.instance.CheckEnoughMoney()) {
                return;
            }

            Master_SlotGameBase.instance.Variable.AutoSpinCount = autoSpinCount;
            Master_SlotGameBase.instance.Variable.CanShowQuickSpinPanel = false;
            //Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);

            if (!Master_SlotGameBase.instance.Variable.IsShowBuyFeaturePopup) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.TryStartAuto);
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateAutoCount);
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateAuto);
            }
        }

        protected virtual void PopupClose() {
            if (!Popup.gameObject.activeSelf) return;
            Master_SlotGameBase.instance.Variable.IsShowQuickSpinPanel = false;
            //Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateQuickSpinPanel, true);
            Popup.Hide();
        }


        protected virtual IEnumerator AutoTimer() {
            yield return new WaitForSeconds(4);
            //Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateQuickSpinPanel, true);
            Master_SlotGameBase.instance.Variable.IsShowQuickSpinPanel = false;
            Popup.Hide();
        }

        public virtual void OnUpdateAutoSpinCountText(int n) {
            t_OkButtonText.text = "자동 재생 시작 (" + (n == -1 ? "∞" : +n) + ")";
        }

        protected virtual void SetAutonSpinToggle(int n) {
            for(int i=0;i< autoSpinCountActive.Length;i++) {
                autoSpinCountActive[i].SetActive(i == n);
            }
        }
        public virtual void OnChangeSpinType(eSpinType type) {
            //if (type == eSpinType.Normal) {
            //    UILibrary.Instance.tg_FastToggle.interactable = true;
            //} else {
            //    UILibrary.Instance.tg_FastToggle.interactable = false;
            //}
            if (type == eSpinType.Normal) {
                Master_SlotGameBase.instance.Variable.TurboSpin = TurboSpinToggle.isOn;
                Master_SlotGameBase.instance.Variable.QuickSpin = QuickSpinToggle.isOn;
                Master_SlotGameBase.instance.Variable.ScreenSkip = ScreenSkipToggle.isOn;
            }
        }
        protected void OnSyncQuickToggle(bool sync) {
            QuickSpinToggle.SetIsOnWithoutNotify(sync);
        }

        #region ButtonCallBack
        public virtual void OnClickAutoSpinCount(int n) {
            autoSpinCount = autoSpinCntArry[n];
            SetAutonSpinToggle(n);
            OnUpdateAutoSpinCountText(autoSpinCntArry[n]);
        }
        public virtual void OnClickTurboSpin() {
            Master_SlotGameBase.instance.Variable.TurboSpin = TurboSpinToggle.isOn;
            PlayerPrefs.SetString("TurboSpin", TurboSpinToggle.isOn ? "true" : "false");
        }
        public virtual void OnClickQuickSpin() {
            Master_SlotGameBase.instance.Variable.QuickSpin = QuickSpinToggle.isOn;
            PlayerPrefs.SetString("QuickSpin", QuickSpinToggle.isOn ? "true" : "false");
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.SyncQuickToggle, QuickSpinToggle.isOn);
        }
        public virtual void OnClickScreenSkip() {
            Master_SlotGameBase.instance.Variable.ScreenSkip = ScreenSkipToggle.isOn;
            PlayerPrefs.SetString("ScreenSkip", ScreenSkipToggle.isOn ? "true" : "false");
        }
        #endregion
    }
}