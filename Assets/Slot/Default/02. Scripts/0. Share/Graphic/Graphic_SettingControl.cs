using TEMP.Slot;
using TEMP.Sound;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.UI;

namespace TEMP.Slot {
    public class Graphic_SettingControl : MonoBehaviour {
        private float currentSoundValue;
        private bool isMute = false;
        //public virtual void UpdateToggle() {
        //    if (UILibrary.Instance.ToggleMusic != null && UILibrary.Instance.ToggleSound != null) {
        //        //음소거 상태면 토글 끔
        //        Master_SlotGameBase.instance.Sound.SetActiveBGM(UILibrary.Instance.ToggleMusic.isOn);
        //        Master_SlotGameBase.instance.Sound.SetActiveSFX(UILibrary.Instance.ToggleSound.isOn);
        //    }
        //}
        //protected virtual void OnSaveSettingData() {
        //    PlayerPrefs.SetInt("Music", UILibrary.Instance.ToggleMusic.isOn ? 1 : 0);
        //    PlayerPrefs.SetInt("Sound", UILibrary.Instance.ToggleSound.isOn ? 1 : 0);
        //    PlayerPrefs.Save();
        //}
        //public virtual void OnClickClose() {
        //    UILibrary.Instance.settingPopup.Hide();
        //}
        //#region ButtonCallBack
        //public virtual void OnClickToggleMusic() {
        //    Master_SlotGameBase.instance.Sound.SetActiveBGM(UILibrary.Instance.ToggleMusic.isOn);
        //    UILibrary.Instance.ToggleMusic.targetGraphic.GetComponent<Image>().enabled = !UILibrary.Instance.ToggleMusic.isOn;
        //    OnSaveSettingData();
        //}
        //public virtual void OnClickToggleSound() {
        //    Master_SlotGameBase.instance.Sound.SetActiveSFX(UILibrary.Instance.ToggleSound.isOn);
        //    UILibrary.Instance.ToggleSound.targetGraphic.GetComponent<Image>().enabled = !UILibrary.Instance.ToggleSound.isOn;
        //    OnSaveSettingData();
        //}
        //#endregion
        public void UpdateSoundSlider(float i) {
            UILibrary.Instance.t_currentSoundValue.text = ((int)i).ToString();
            Master_SlotGameBase.instance.Sound.SetVolume(i);

            if (i <= 0) {
                // off
                UILibrary.Instance.i_Sound.sprite = UILibrary.Instance.sp_SoundList[1];
            } else {
                // on
                UILibrary.Instance.i_Sound.sprite = UILibrary.Instance.sp_SoundList[0];
            }
        }
        public void OnClickMute() {
            if(!isMute)
                currentSoundValue = UILibrary.Instance.sl_Sound.value;

            isMute = !isMute;

            UILibrary.Instance.sl_Sound.value = isMute ? 0 : currentSoundValue;
        }
    }
}