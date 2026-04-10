using TEMP.Sound;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace TEMP.Slot {
    public class Panel_Setting : MonoBehaviour {
        [SerializeField]
        public Graphic_SimplePopUp Popup = null;
        [SerializeField]
        private Toggle ToggleMusic = null;
        [SerializeField]
        private Toggle ToggleSound = null;
        [SerializeField]
        private Toggle ToggleQuickSpin = null;
        [SerializeField]
        private Button b_history;
        //[SerializeField]
        //private Text t_version = null;

        protected eButtonState_Slot _currentButtonStatus = eButtonState_Slot.None;

        private void Awake() {
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickMenu, ShowMenu);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickAnyScreenClick, OnClickAnyScreenClick);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnInitialized, OnInitialized);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickMute, OnClickMute);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.AllClosePopup, PopupClose);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, bool>(eSlotEventType.SyncQuickToggle, OnSyncQuickToggle);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, eSpinType>(eSlotEventType.OnChangeSpinType, OnChangeSpinType);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, eButtonState_Slot>(eSlotEventType.OnUpdateButtonState, OnUpdateButtonState);

            if (ToggleMusic != null) {
                ToggleMusic.SetIsOnWithoutNotify(PlayerPrefs.HasKey("Music") ? PlayerPrefs.GetInt("Music") == 1 : true);
            }
            if (ToggleSound != null) {
                ToggleSound.SetIsOnWithoutNotify(PlayerPrefs.HasKey("Sound") ? PlayerPrefs.GetInt("Sound") == 1 : true);
            }
            UpdateToggle();
        }

        private void UpdateToggle() {
            if (ToggleMusic != null && ToggleSound != null) {
                //음소거 상태면 토글 끔
                Master_SlotGameBase.instance.Sound.SetActiveBGM(ToggleMusic.isOn);
                Master_SlotGameBase.instance.Sound.SetActiveSFX(ToggleSound.isOn);
            }
        }
        private void OnInitialized() {
            UpdateToggle();
            b_history.gameObject.SetActive(!Master_SlotGameBase.instance.isReplayMode);
        }

        private void OnUpdateButtonState(eButtonState_Slot state) {
            b_history.interactable = state == eButtonState_Slot.CanSpin || state == eButtonState_Slot.None;
        }

        private void OnEnable() {
            if (Master_SlotGameBase.instance.Status != null)
                ShowMenu();
        }
        private void ShowMenu() {
            if (!gameObject.activeInHierarchy) return;

            if (Popup.gameObject.activeSelf) {
                Popup.Hide();
            } else {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.AllClosePopup);
                OnInitialized();
                Popup.Show();
            }
        }
        public virtual void OnChangeSpinType(eSpinType type) {
            //if (type == eSpinType.Normal) {
            //    Master_SlotGameBase.instance.Variable.QuickSpin = ToggleQuickSpin.isOn;
            //}
        }
        public void OnClickToggleMusic() {
            Master_SlotGameBase.instance.Sound.SetActiveBGM(ToggleMusic.isOn);
            OnSaveSettingData();
        }
        public void OnClickToggleSound() {
            Master_SlotGameBase.instance.Sound.SetActiveSFX(ToggleSound.isOn);
            OnSaveSettingData();
        }
        public void OnClickToggleQuickSpin() {
            Master_SlotGameBase.instance.Variable.QuickSpin = ToggleQuickSpin.isOn;
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.SyncQuickToggle, ToggleQuickSpin.isOn);
        }
        protected void OnSyncQuickToggle(bool sync) {
            ToggleQuickSpin.SetIsOnWithoutNotify(sync);
        }
        protected void OnClickMute() {
            ToggleMusic.isOn = false;
            ToggleSound.isOn = false;
        }
        protected void OnSaveSettingData() {
            PlayerPrefs.SetInt("Music", ToggleMusic.isOn ? 1 : 0);
            PlayerPrefs.SetInt("Sound", ToggleSound.isOn ? 1 : 0);
            PlayerPrefs.Save();
        }
        public void PopupClose() {
            Popup.Hide();
        }
        public void OnClickClose() {
            PopupClose();
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
        }
        private void OnClickAnyScreenClick() {
            PopupClose();
        }

        public void OnClickShowHoldemHistoryPopup() {
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.AllClosePopup);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowHoldemHistoryPopup);
        }
    }
}