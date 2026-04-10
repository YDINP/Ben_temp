using TEMP.Sound;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TEMP.Slot {
    /// <summary>
    /// 프리스핀에 당첨되었을 때 표시하는 팝업입니다.
    /// 보통은 Panel_FreeSpinReel에서 당첨되었다는 이벤트를 보낼 경우 작동하며, 콜백함수를 실행시킴으로써 스핀을 진행시킵니다.
    /// </summary>
    public class Panel_FreeSpinStartPopup : MonoBehaviour {
        public Animator animationController = null;
        public float AutoCloseTimer = 2f;
        public TMP_Text[] tmp_TxtSpinCount;
        public Text[] t_TxtSpinCount;
        protected Action _onCloseAction = null;
        protected bool isOpenComplete = false;
        protected bool isRetrigger = false;
        protected virtual void Awake() {
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, Action>(eSlotEventType.ShowFreeSpinGained, ShowFreeSpinGained);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickAnyScreenClick, Close);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.TrySpacebarSkipBtn, Close);
        }
        public virtual void ShowFreeSpinGained(Action action) {
            Global_FreespinVariable Variable = Master_SlotGameBase.instance.Variable as Global_FreespinVariable;
            int total = Variable.GetCurrentFreeSpin();
            isRetrigger = Variable.FreeSpinCounter != 0;
            foreach (TMP_Text text in tmp_TxtSpinCount) {
                text.text = (isRetrigger ? "+" : "") + total;
            }
            foreach (Text text in t_TxtSpinCount) {
                text.text = (isRetrigger ? "+" : "") + total;
            }
            _onCloseAction = action;
            Open();
        }
        protected virtual void PlaySound() {
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFX_NM_FreeGamesStart);
        }
        public virtual void Open() {
            UpdateBottomFreeSpinCount();
            PlaySound();
            if (!isRetrigger) animationController.SetBool("open", true);
            else if (isRetrigger) animationController.SetBool("open_retrigger", true);
        }

        /// <summary>
        /// 하단 남은 무료 스핀 숫자 출력 합니다.
        /// 슬롯마다 타이밍이 다를 수 있습니다.
        /// </summary>
        protected virtual void UpdateBottomFreeSpinCount() {
            if (isRetrigger) {
                return;
            }
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.UpdateFreeSpinCount);
        }
        public virtual void Close() {
            if (isOpenComplete == false) return;
            isOpenComplete = false;
            animationController.SetBool("open", false);
            animationController.SetBool("open_retrigger", false);
        }
        /// <summary>
        /// Animation Callback 모음.
        /// 참조 없어도 사용 중임
        /// </summary>
        protected virtual void OpenComplete() {
            isOpenComplete = true;

            StartCoroutine(WaitAndAutoClose());
            //if (Master_SlotGameBase.instance.Variable.ScreenSkip || isRetrigger) {
            //    StartCoroutine(WaitAndAutoClose());
            //}
        }
        protected virtual IEnumerator WaitAndAutoClose() {
            yield return new WaitForSeconds(3);
            //아직 Close가 아니라면 진행합니다.
            if (isOpenComplete) {
                Close();
            }
        }
        protected virtual void CallTransition() {
            if (!isRetrigger)
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowTransition, _onCloseAction);
            else {
                if (null != _onCloseAction) _onCloseAction();
            }
        }
        protected virtual void CloseComplete() { }
    }
}