using TEMP.Sound;
using System.Collections;
using UnityEngine;
using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot {
    /// <summary>
    /// 스핀 도중 큰 당첨이 발생하였을 때 작동합니다.
    /// TODO : 기존 빅윈팝업이 슬롯 로직과는 별개로 떨어진 UI로 취급하는 구조였는데 실제로는 빅윈과 연계되는 프리스핀 팝업과 크게 다를바가 없었습니다.
    /// TODO : 빅윈 팝업의 흐름도 Panel_Reel에 연계해서 진행할 수 있도록 합니다.
    /// </summary>
    public class Panel_BigWinPopup : MonoBehaviour {
        [SerializeField]
        public Graphic_NumericText TxtMoney = null;
        [SerializeField]
        public Animator BigWinAnimation = null;

        private Coroutine _bigwinShowRoutine = null;
        private bool _isSkipped = false;
        protected SlotWinInfo _currentInfo = null;

        protected Data_SoundID bigwinSoundID;
        protected Data_SoundID coinUpSoundID;

        //↓각 빅윈 연출이 나오는데까지 걸리는 시간.
        private float[] bigWinTimeInterval = { 4f, 2.5f, 2.5f, 2.5f, 2.5f };
        public float BigWinTimeInterval(int index) { return bigWinTimeInterval[index]; }

        protected int currentBigwinIdx = -1;

        protected virtual void Awake() {
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, SlotWinInfo>(eSlotEventType.ShowBigWinPopupAndWinArea, ShowBigWinPopupCheck);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickAnyScreenClick, OnClickTryStop);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.TrySpacebarSkipBtn, TrySpacebarSkipBtn);
        }

        public virtual void ShowBigWinPopupCheck(SlotWinInfo winInfo) {
            BigWinAnimation.SetInteger("big_win_active", 0);
            currentBigwinIdx = 0;
            //빅윈 연출을 보여줄 필요가 없으면 그냥 나감. (콜백은 Panel_Reel에서 호출함)
            if (winInfo.BigWinIndex == eBigwinPopupType.None) {
                return;
            }

            _currentInfo = winInfo;
            _isSkipped = false;
            _bigwinShowRoutine = StartCoroutine(BigWinShowRoutine(winInfo));

            if (true == BigwinAutoSkipCondition()) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.TrySpacebarSkipBtn);
            }
        }
        protected virtual IEnumerator BigWinShowRoutine(SlotWinInfo winInfo) {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowBigwinPopup);

            Master_SlotGameBase.instance.Variable.BigwinOn = true;

            coinUpSoundID = Master_SlotGameBase.instance.Sound.PlayLoopHPE(eSlot_Sound.BigWinCoinUp);
            Master_SlotGameBase.instance.Sound.PlayBGM(eSlot_Sound.BGM_BigWin);

            SetBigWin((int)winInfo.BigWinIndex);   //일단 1단계로 만들어놓고 시작
            PlayBigWinSound((int)winInfo.BigWinIndex);

            TxtMoney.SetTextWithoutAnim(0);
            TxtMoney.AddText(_currentInfo.Prize, _currentInfo, (Global_SlotCommonData.SlotWinInfo info) => {
                StartCoroutine(AutoClose());
            });

            yield break;
        }
        /**
         * 퀵 제외 터보모드(or 스페이스바 누르고 있을 때)시 빅윈팝업 스킵
         * @returns
         */
        protected bool BigwinAutoSkipCondition() {
            return Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.Normal && (Master_SlotGameBase.instance.Variable.TurboSpin || Master_SlotGameBase.instance.Variable.SpacebarDown);
        }


        public void BigwinEnd() {
            if (null != _bigwinShowRoutine) {
                StopCoroutine(_bigwinShowRoutine);
            }
            _currentInfo = null;

            Master_SlotGameBase.instance.Sound.StopHPE(coinUpSoundID);
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.BigWinCoinUpStop);
        }

        public void OnClickDim() {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickAnyScreenClick);
        }

        private void TrySpacebarSkipBtn() {
            if (true == _isSkipped) {
                return;
            }

            if (null == _currentInfo) {
                return;
            }
            Master_SlotGameBase.instance.Sound.StopHPE(coinUpSoundID);

            if (Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature() && Master_SlotGameBase.instance.Variable.SpacebarDown) return;
            ForceSetBigWin((int)_currentInfo.BigWinIndex);
            OnClickTryStop();
        }
        /**
         * 빅윈팝업 연출을 스킵하려 했음
         */
        public void OnClickTryStop() {
            if (true == _isSkipped) {
                return;
            }

            if (null == _currentInfo) {
                return;
            }

            //안 스킵되었을 때만
            _isSkipped = true;

            Master_SlotGameBase.instance.Sound.StopHPE(coinUpSoundID);

            ForceSetBigWin((int)_currentInfo.BigWinIndex);

            if (null != _bigwinShowRoutine) {
                StopCoroutine(_bigwinShowRoutine);
            }

            TxtMoney.StopAnimation(); //NumericText가 종료될 때 할당시킨 onEndFunc(AutoClose)가 같이 호출됨
        }

        protected IEnumerator AutoClose() {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.EndBigwinPopup);
            BigwinEnd();

            yield return new WaitForSeconds(2);

            SetBigWin(0);
            Master_SlotGameBase.instance.Variable.IsShowPopup = false;

            yield return new WaitForSeconds(1);
            Master_SlotGameBase.instance.Variable.BigwinOn = false;

            switch (Master_SlotGameBase.instance.Variable.CurrentSpinType()) {
                case eSpinType.None:
                case eSpinType.Normal:
                    Master_SlotGameBase.instance.Sound.PlayBGM(eSlot_Sound.BGM_Normal);
                    break;

                case eSpinType.FreeSpin:
                    Master_SlotGameBase.instance.Sound.PlayBGM(eSlot_Sound.BGM_FreeGames);
                    break;
            }
        }

        #region Sound
        protected virtual void PlayBigWinSound(int bigWinIndex) {
            Master_SlotGameBase.instance.Sound.StopHPE(bigwinSoundID);

            eSlot_Sound soundType = new eSlot_Sound();

            if (bigWinIndex == 0 || bigWinIndex == 1)
                soundType = eSlot_Sound.Voice_BigWin;
            else if (bigWinIndex == 2) {
                soundType = eSlot_Sound.Voice_SuperWin;
            } else if (bigWinIndex == 3) {
                soundType = eSlot_Sound.Voice_CrazyWin;
            } else if (bigWinIndex == 4) {
                soundType = eSlot_Sound.Voice_InsaneWin;
            } else if (bigWinIndex == 5) {
                soundType = eSlot_Sound.Voice_LegendaryWin;
            }
            bigwinSoundID = Master_SlotGameBase.instance.Sound.PlayHPE(soundType, false);
        }
        #endregion
        //1 : BIG
        //2 : SUPER
        //3 : CRAZY
        //4 : INSANE
        //5 : LEGENDERY
        protected virtual void SetBigWin(int bigWinIndex) {
            BigWinAnimation.SetInteger("big_win_active", bigWinIndex);
            currentBigwinIdx = bigWinIndex;
        }

        //Transition을 거치지 않고 즉시 플레이 (스킵용)
        protected virtual void ForceSetBigWin(int bigWinIndex) {
            if (currentBigwinIdx == bigWinIndex) return;
            SetBigWin(bigWinIndex);
            PlayBigWinSound(bigWinIndex == 1 ? 0 : bigWinIndex);
            BigWinAnimation.Play("big_wins_" + bigWinIndex + "_loop", 0, 0);
        }
    }
}