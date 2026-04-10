using TEMP.Data;
using System.Collections;
using UnityEngine;

namespace TEMP.Slot {
    public class Panel_Popup : MonoBehaviour {
        private static Panel_Popup _instance;
        public static Panel_Popup Instance {
            get {
                if (null == _instance) {
                    Debug.LogError("Panel_Popup 가 초기화되기 전에 호출했습니다! 치명적입니다!");
                }
                return _instance;
            }
        }

        [SerializeField]
        private Graphic_ButtonPopup graphic_oneButtonPopup;
        [SerializeField]
        private Graphic_ButtonPopup graphic_twoButtonPopup;
        [SerializeField]
        private Graphic_NoButtonPopup graphic_noButtonPopup;

        private WaitForSeconds ws = new WaitForSeconds(0.01f);

        private void Awake() {
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, PopupData>(eSlotEventType.OneButtonT1, ShowOneButtonPopup);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, PopupData>(eSlotEventType.TwoButtonT1, ShowTwoButtonPopup);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, PopupData>(eSlotEventType.NoButtonT1, ShowNoButtonPopup);

            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.InputEscapeEnd, InputEscapeEnd);
            StartCoroutine(CheckInputKey());
        }

        private void OnDestroy() {
            Master_SlotGameBase.instance.Event.RemoveEvent<eSlotEventType, PopupData>(eSlotEventType.OneButtonT1, ShowOneButtonPopup);
            Master_SlotGameBase.instance.Event.RemoveEvent<eSlotEventType, PopupData>(eSlotEventType.TwoButtonT1, ShowTwoButtonPopup);
            Master_SlotGameBase.instance.Event.RemoveEvent<eSlotEventType, PopupData>(eSlotEventType.NoButtonT1, ShowNoButtonPopup);

            Master_SlotGameBase.instance.Event.RemoveEvent(eSlotEventType.InputEscapeEnd, InputEscapeEnd);
        }

        IEnumerator CheckInputKey() {
            while (true) {
                if (Input.GetKeyUp(KeyCode.Escape)) {
                    if (graphic_oneButtonPopup.IsPopUpShow) graphic_oneButtonPopup.OnClickOK();
                    else if (graphic_twoButtonPopup.IsPopUpShow) graphic_twoButtonPopup.Hide();
                    else if (graphic_noButtonPopup.IsPopUpShow) graphic_noButtonPopup.Hide();
                    else {
                        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.InputEscape);
                        yield return null;
                        ShowGameExit();
                    }
                }
                yield return ws;
            }
        }

        int cbCount = 0;
        private void InputEscapeEnd() {
            cbCount++;
        }

        private void ShowGameExit() {
            if (cbCount == 0) {
                //ShowTwoButtonPopup(new PopupData(ConstVar.GAME_EXIT, () => {
                //    LoadingScene.LoadScene(Constants.SCENE_LOBBY);
                //}));
            }
            cbCount = 0;
        }

        private void ShowOneButtonPopup(PopupData data) {
            if (graphic_twoButtonPopup.IsPopUpShow) {
                graphic_twoButtonPopup.OnClickOK();
            }

            if (graphic_oneButtonPopup.IsPopUpShow) {
                graphic_oneButtonPopup.OnClickOK();
            }

            graphic_oneButtonPopup.UpdateText(data.context);
            graphic_oneButtonPopup.RegisterOKCallback(data.okcb);
            graphic_oneButtonPopup.RegisterCancleCallback(data.cancleCb);
            graphic_oneButtonPopup.Show(data.anicb);
        }

        private void ShowTwoButtonPopup(PopupData data) {
            if (graphic_oneButtonPopup.IsPopUpShow) {
                graphic_oneButtonPopup.OnClickOK();
            }

            if (graphic_twoButtonPopup.IsPopUpShow) {
                graphic_twoButtonPopup.OnClickOK();
            }

            graphic_twoButtonPopup.UpdateText(data.context);
            graphic_twoButtonPopup.RegisterOKCallback(data.okcb);
            graphic_twoButtonPopup.RegisterCancleCallback(data.cancleCb);
            graphic_twoButtonPopup.Show(data.anicb);
        }

        private void ShowNoButtonPopup(PopupData data) {
            graphic_noButtonPopup.UpdateText(data.context);
            graphic_noButtonPopup.Show(data.anicb);
        }
    }
}