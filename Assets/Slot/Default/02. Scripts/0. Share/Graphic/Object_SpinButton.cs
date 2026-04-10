using TEMP.Sound;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


namespace TEMP.Slot {
    public class Object_SpinButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler {
        [SerializeField]
        public Button button;
        //[SerializeField]
        //protected GameObject autospinTextObj;
        //[SerializeField]
        //protected Vector3 autospinDefaultPos;
        //[SerializeField]
        //protected Vector3 autospinPressPos;


        protected bool pressCheck = false;

        public float pressedTime = 0;
        private float localTime = 0;
        private bool animationPlaying = false;
        private Vector3 _prevPosition = new Vector3();
        private bool isGameEnd = false;

        private void Update() {
            localTime += Time.deltaTime;

            if (!Equals(_prevPosition, transform.position)) {
                pressCheck = false;
                localTime = 0;
                animationPlaying = false;
                _prevPosition = transform.position;
                return;
            }
            _prevPosition = transform.position;

            if (pressCheck) {
                pressedTime += Time.deltaTime;
            }

            if (pressCheck && pressedTime >= 1 && !Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature() && !(Master_SlotGameBase.instance.Variable.AutoSpinCount > 0 || Master_SlotGameBase.instance.Variable.AutoSpinCount == -1)) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowAutoPlayPopup);
                pressCheck = false;
            }
        }

        //private void OnChangeSpacebar() {
        //    if (isGameEnd && !Master_SlotGameBase.instance.Variable.SpacebarDown) {
        //        for (var i = 0; i < activeBtnList.Length; i++) {
        //            activeBtnList[i].SetActive(true);
        //        }
        //    }
        //}

        //private void OnMobileBtnUpdate(bool active) {
        //    StartCoroutine(WaitOneFrame(active));
        //}

        ///// <summary>
        ///// 한 프레임을 쉬고 반응함으로써, Global_Common.SpacebarDown의 변화에 대응합니다.
        ///// </summary>
        ///// <param name="active"></param>
        ///// <returns></returns>
        //private IEnumerator WaitOneFrame(bool active) {
        //    yield return new WaitForSeconds(Time.deltaTime);
        //    if (active) {
        //        for (var i = 0; i < activeBtnList.Length; i++) {
        //            if (Master_SlotGameBase.instance.Variable.SpacebarDown) {
        //                activeBtnList[i].SetActive(false);
        //            } else activeBtnList[i].SetActive(true);
        //        }
        //    } else {
        //        for (var i = 0; i < activeBtnList.Length; i++) activeBtnList[i].SetActive(false);
        //    }
        //}

        public void OnGameEnd() {
            localTime = 0;
            animationPlaying = false;
            isGameEnd = true;
            //if (Master_SlotGameBase.instance.Variable.AutoSpinCount <= 0) Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnMobileBtnUpdate, true);
        }

        public void OnPreBetting() {
            localTime = 0;
            animationPlaying = false;
            isGameEnd = false;
            //Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnMobileBtnUpdate, false);
        }

        public void OnClickAutoStop() {
            localTime = 0;
            animationPlaying = false;
            //if (Master_SlotGameBase.instance.Variable.AutoSpinCount <= 0) Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnMobileBtnUpdate, true);
        }

        public void OnPointerDown(PointerEventData eventData) {
            if (GetComponent<Button>().interactable == false) return;

            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_SpinButton);

            pressCheck = true;
            //autospinTextObj.transform.localPosition = autospinDefaultPos;
        }

        public void OnPointerUp(PointerEventData eventData) {
            //autospinTextObj.transform.localPosition = autospinPressPos;
            if (pressedTime < 1) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnCloseAutoSpinPopup);
                if (Master_SlotGameBase.instance.Variable.AutoSpinCount > 0 || Master_SlotGameBase.instance.Variable.AutoSpinCount == -1) {
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickAnyScreenClick);
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickAutoPlay);
                    //이벤트 순서 호출 중요
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateAutoSpinReset);
                } else {
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickSpinBtn);
                }
            }
            pressCheck = false;
            pressedTime = 0;
        }
    }
}