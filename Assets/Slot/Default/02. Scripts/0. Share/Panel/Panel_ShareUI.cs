using TEMP.Data;
using TEMP.Sound;
using UnityEngine;
using UnityEngine.SceneManagement;


namespace TEMP.Slot {
    public class Panel_ShareUI : MonoBehaviour {
        //[SerializeField]
        //private Object_SpinButton spinAnimation = null;

        [SerializeField]
        private PopupData curretPopData = null;

        [SerializeField]
        private GameObject anyScreenClick = null;


        protected virtual void Awake() {
            //최초 클릭벽이 비활성화된 경우에만, 하단 UI가 활성화될 경우 임시로 다시 활성화를 시켰다 꺼줄 것입니다.
            if (!anyScreenClick.activeSelf) {
                anyScreenClick.SetActive(true);
                anyScreenClick.SetActive(false);
            }

            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, PopupData>(eSlotEventType.OneButtonT1, SetMessageBox);
        }

        #region 공용 팝업

        #endregion
        private void SetMessageBox(PopupData data) {
            if (curretPopData != null)
                curretPopData = data;
            else {
                curretPopData.okcb?.Invoke();
            }

        }

        public void OnClickMessageBox() {
            curretPopData.okcb?.Invoke();
            curretPopData = null;
        }
        #region 버튼 콜백 

        /// <summary>
        /// [버튼콜백] 빈 화면이 클릭 된경우 호출됩니다. 
        /// </summary>
        public void OnClickAnyScreenClick() {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickAnyScreenClick);
        }

        public void OnClickHomeBtn() {
#if UNITY_WEBGL && !UNITY_EDITOR
        WebGLBridge.Instance.GameEnd();
#endif
            SceneManager.LoadScene("TempScene");

            //if (Master_SlotGameBase.instance.isReplayMode)
            //    Application.Quit();
            //else
            //    SceneManager.LoadScene("TempScene");
        }

        public void OnClickPayTable() {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickPayTable);
            Master_MegaWaySlot.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
        }

        public void OnClickMenuPanel() {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickMenuPanel);
        }
        //private void OnUpdateActiveBtn(BtnType btnType, bool active) {
        //	if (!Application.isMobilePlatform && btnType == BtnType.Tab) return;

        //	anyScreenClick.SetActive(active);
        //}
        #endregion
    }
}