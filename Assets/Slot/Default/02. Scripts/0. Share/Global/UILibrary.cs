using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TEMP.Slot {
    [DefaultExecutionOrder(-10000)]
    public class UILibrary : MonoBehaviour {
        public static UILibrary Instance;

        // SpinControl
        [Header("SpinControl")]
        //public GameObject autospinPopup;
        public Object_SpinButton spinButton;
        //public Toggle tg_FastToggle;
        public Graphic_AutoSpinUpdate TxtAutoCounter = null;
        public Sprite[] AutoSprite;
        public Sprite[] SpinBtnImage;
        public Sprite[] SkipBtnImage;
        // ----------

        // SettingControl
        [Header("SettingControl")]
        //public Graphic_SimplePopUp settingPopup = null;
        public Slider sl_Sound = null;
        public TMP_Text t_currentSoundValue;
        public Image i_Sound;
        public Sprite[] sp_SoundList;
        public GameObject SoundPanel;
        // ----------

        // BetControl
        [Header("BetControl")]
        public TMP_Text t_betMoney = null;
        public Button b_betIncrease = null;
        public Button b_betDecrease = null;
        public Button b_betMax = null;
        public Button b_Auto = null;
        // ----------

        // HitLineControl
        [Header("HitLineControl")]
        public HorizontalLayoutGroup HitDescription = null;
        public TMP_Text t_Description = null;
        public string[] DescriptionList;
        public Image[] i_HitSymbolThumbnails;
        public TMP_Text t_wayHitCntLabel = null;
        public TMP_Text t_BottomDescription = null;
        public Graphic_NumericText TxtWinValue = null;
        public TMP_Text t_FreeSpin = null;
        // ----------

        // PlayerControl
        [Header("PlayerControl")]
        public GameObject PlayerMoneyObj = null;
        public Graphic_NumericText PlayerMoney = null;
        // ----------

        // etc
        [Header("etc")]
        public Button b_paytable = null;
        // ----------
        private void Awake() {
            Instance = this;
        }
        private void Start() {
            if (Master_SlotGameBase.instance.isReplayMode) {
                UILibrary.Instance.b_Auto.gameObject.SetActive(false);
                UILibrary.Instance.PlayerMoneyObj.SetActive(false);
                UILibrary.Instance.b_paytable.gameObject.SetActive(false);
            }
        }
    }
}