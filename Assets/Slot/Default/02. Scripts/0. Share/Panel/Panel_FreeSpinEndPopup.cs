using TEMP.Sound;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TEMP.Slot {
    /// <summary>
    /// 프리스핀의 마지막 정산할때 사용합니다.
    /// 보통은 Panel_FreeSpinReel에서 끝났다는 이벤트를 보낼 경우 작동하며, 콜백함수를 실행시킴으로써 스핀을 진행시킵니다.
    /// </summary>
    public class Panel_FreeSpinEndPopup : MonoBehaviour {
        public Animator animationController = null;
        public Graphic_NumericText TxtTotalMoney = null;
        public TMP_Text tmp_TxtSpinCount;
        public Text t_TxtSpinCount = null;
        protected Action _onEndFunc = null;
        protected bool isOpenComplete = false;
        protected virtual void Awake() {
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, Action>(eSlotEventType.ShowFreeSpinResult, ShowFreeSpinResult);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickAnyScreenClick, Close);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.TrySpacebarSkipBtn, Close);
        }
        protected virtual void ShowFreeSpinResult(Action onEndFunc) {
            _onEndFunc = onEndFunc;
            if (null != t_TxtSpinCount) {
                t_TxtSpinCount.text = (Master_SlotGameBase.instance.Variable as Global_FreespinVariable).FreeSpinCounter.ToString();
            }
            if (null != tmp_TxtSpinCount) {
                tmp_TxtSpinCount.text = (Master_SlotGameBase.instance.Variable as Global_FreespinVariable).FreeSpinCounter.ToString();
            }
            isOpenComplete = false;
            PlaySound();
            Open();
        }
        protected virtual void PlaySound() {
            Master_SlotGameBase.instance.Sound.PlayBGM(eSlot_Sound.BGM_Stay);
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFX_NM_FreeGamesEnd);
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFX_NM_FreeGamesResult);
        }
        protected virtual void SetTotalMoney() {
            TxtTotalMoney.SetTextWithoutAnim(Master_SlotGameBase.instance.Variable.ResultSum);
        }
        public virtual void Open() {
            animationController.SetBool("open", true);
        }
        public virtual void Close() {
            if (!isOpenComplete) return;
            OnClose();
        }
        protected virtual void OnClose() {
            isOpenComplete = false;
            animationController.SetBool("open", false);
        }

        /// <summary>
        /// Animation Callback 모음.
        /// 참조 없어도 사용 중임
        /// </summary>
        protected virtual void OpenStart() {
            //연출 적용을 위해선, 확실하게 Active된 상태임을 보장받고 진행해야합니다.
            SetTotalMoney();
        }
        protected virtual void OpenComplete() {
            isOpenComplete = true;
            StartCoroutine(WaitAndAutoClose());
            //if (Master_SlotGameBase.instance.Variable.ScreenSkip) {
            //    StartCoroutine(WaitAndAutoClose());
            //}
        }
        protected virtual IEnumerator WaitAndAutoClose() {
            yield return new WaitForSeconds(3);
            if (isOpenComplete) {
                Close();
            }
        }
        protected virtual void CallTransition() {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowTransition, _onEndFunc);
        }
        protected virtual void CloseComplete() { }
    }
}