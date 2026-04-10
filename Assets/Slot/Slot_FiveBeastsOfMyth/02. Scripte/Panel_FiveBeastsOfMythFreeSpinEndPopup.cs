using TEMP.Sound;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace TEMP.Slot.FiveBeastsOfMyth {
    public class Panel_FiveBeastsOfMythFreeSpinEndPopup : Panel_FreeSpinEndPopup {
        protected override void ShowFreeSpinResult(Action onEndFunc) {
            base.ShowFreeSpinResult(onEndFunc);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateDescription);
        }

        protected override void SetTotalMoney() {
            Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.FreeGames_EndPopup_CoinUp);
            TxtTotalMoney.SetTextWithoutAnim(0);
            TxtTotalMoney.SetLinearText(Master_SlotGameBase.instance.Variable.ResultSum, 1.5f);
        }

        protected override void OnClose() {
            base.OnClose();
            TxtTotalMoney.StopAnimation();
        }

        protected override void PlaySound() {
            try {
                if ((eSlot_Sound)Master_SlotGameBase.instance.Sound.CurrentBGM() == eSlot_Sound.BGM_FreeGames) Master_SlotGameBase.instance.Sound.StopBGM();
                Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFX_NM_FreeGamesEnd);
                StartCoroutine(PlaySoundCo());
            } catch {
                Debug.Log("사운드 라이브러리가 없습니다.");
            }
        }

        protected IEnumerator PlaySoundCo() {
            yield return new WaitForSeconds(0.5f);
            Master_SlotGameBase.instance.Sound.PlayBGM(eSlot_Sound.BGM_Stay);
        }

        protected override void CloseComplete() {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnChangeSpinType, eSpinType.Normal);
            //if (_onEndFunc != null) _onEndFunc();

            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnSelectReply);
        }
    }
}