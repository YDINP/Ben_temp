using TEMP.Sound;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TEMP.Slot {
    public class Panel_PayTable : MonoBehaviour {
        [SerializeField] Graphic_PayTable paytable;

        [SerializeField]
        protected ScrollRect sr_vertical;
        private UI_PayTableDragHandler dragHandler;


        protected void Awake() {
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickPayTable, OnShowPayTable);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.HitEvent, OnClickHidePopUp);

            if (dragHandler == null)
                dragHandler = gameObject.AddComponent<UI_PayTableDragHandler>();
            dragHandler?.Init(OnDragEnd);
        }
        public void OnShowPayTable() {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.AllClosePopup);
            paytable.Show(() => {
                InitVerticalContentPos();
            });
        }
        public void OnClickHidePopUp() {
            if (paytable.IsPopUpShow)
                Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
            paytable.Hide();
        }
        private void OnDragEnd(bool isLeft) {
            if (isLeft) {
                paytable.PreviousPage();
            } else {
                paytable.NextPage();
            }
        }

        public void OnClickPrevious() {
            paytable.PreviousPage();
        }
        public void OnClickNext() {
            paytable.NextPage();
        }

        protected void InitVerticalContentPos() {
            float sv_x = sr_vertical.content.GetComponent<RectTransform>().anchoredPosition.x;
            sr_vertical.content.GetComponent<RectTransform>().anchoredPosition = new Vector3(sv_x, 0, 0);
        }

    }
    public delegate void OnDragSuccess(bool isLeft);
    public class UI_PayTableDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {

        private const float dragThreshold = 200;
        private OnDragSuccess onDragSuccess;
        private Vector3 startPos;

        public void Init(OnDragSuccess onDragSuccess) {
            this.onDragSuccess = onDragSuccess;
        }

        public void OnBeginDrag(PointerEventData eventData) {
            startPos = eventData.position;
        }

        public void OnDrag(PointerEventData eventData) {
            //Nothing
        }

        public void OnEndDrag(PointerEventData eventData) {

            float deltaX = eventData.position.x - startPos.x;

            if (deltaX > dragThreshold) {
                onDragSuccess?.Invoke(true);
            } else if (deltaX < -dragThreshold) {
                onDragSuccess?.Invoke(false);
            }
        }
    }
}
