using TEMP.Sound;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

namespace TEMP.Slot {
    /// <summary>
    /// 하단 UI에서 공통으로 사용하는 스크립트입니다.
    /// </summary>
    public class Panel_SlotCommonUI : MonoBehaviour {
        [SerializeField]
        protected Graphic_SettingControl graphic_SettingControl;
        [SerializeField]
        protected Graphic_SpinControl graphic_SpinControl;
        [SerializeField]
        protected Graphic_BetControl graphic_BetControl;
        [SerializeField]
        protected Graphic_PlayerControl graphic_PlayerControl;
        [SerializeField]
        protected Graphic_HitLineControl graphic_HitLineControl;
        /// <summary>
        /// 당첨금 합산금액이 크레디트 카드에 추가될 때 코인업 사운드 여부를 정합니다.
        /// </summary>
        [SerializeField]
        protected bool checkCreditCardCoinUpSound = true;
        [SerializeField]
        private bool exceptDescription = false;

        private bool _hasBetReply = false;
        private bool _hasReelBounceEnd = false;
        private bool _isInitBet = true;
        private bool _isTurboOn = false;
        private Global_SlotCommonData.SlotHitInfo lastHitInfo = null;
        private Global_SlotCommonData.SlotWinInfo lastWinInfo = null;

        protected bool _isBigwinShow = false;
        protected bool freeSpinResult = false;
        protected Coroutine updateTxtWinValueRoutine = null;

        protected Data_SoundID coinupsoundID;

        protected eButtonState_Slot _currentButtonStatus = eButtonState_Slot.None;
        protected virtual void CurrentButtonStatus(eButtonState_Slot value) {
            if (_currentButtonStatus == value) return;
            _currentButtonStatus = value;
            if (value == eButtonState_Slot.CanSpin)
                Master_SlotGameBase.instance.Variable.IsCanSpin = true;
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateButtonState, _currentButtonStatus);
        }

        protected virtual void Awake() {
            CommonUISetting();

            #region 이벤트 등록
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnInitialized, OnInitialized);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, bool>(eSlotEventType.OnChangeBottomUI, OnChangeBottomUI);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, bool, eOrientationType>(eSlotEventType.OnChangeBottomUI_Orientation, OnChangeBottomUI_Orientation);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnUpdateMuteBtn, OnUpdateMuteBtn);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickAnyScreenClick, OnClickAnyScreenClick);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.TrySpacebarSkipBtn, TrySpacebarSkipBtn);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnCanSkipSpin, OnCanSkipSpin);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnSpinStart, OnSpinStart);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, bool, bool>(eSlotEventType.OnUpdateTotalBetBtn, OnUpdateTotalBetBtn);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnAllSpinEnd, OnAllSpinEnd);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.TryStartAuto, TryStartAuto);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnUpdateAuto, StartNextAuto);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnUpdateAutoCount, UpdateAutoSpinCount);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.UpdateFreeSpinCount, UpdateFreeSpinCount);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.FreeSpinCountAdded, FreeSpinCountAdded);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, int>(eSlotEventType.UpdateReSpinCount, UpdateRespinCount);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, Global_SlotCommonData.SlotWinInfo>(eSlotEventType.ShowWinArea, ShowWinArea);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, Global_SlotCommonData.SlotHitInfo, Global_SlotCommonData.SlotWinInfo>(eSlotEventType.WinDescription, SetDescription);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, Action>(eSlotEventType.ShowFreeSpinResult, ShowFreeSpinResult);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.FreeSpinEnd, FreeSpinEnd);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.ShowBigwinPopup, ShowBigwinPopup);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.EndBigwinPopup, EndBigwinPopup);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnPreBetting, OnPreBetting);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnSkipStopComplete, OnSkipStopComplete);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnBetReply, OnBetReply);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnBetReplyFeature, OnBetReplyFeature);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnBetReplyProgressgame, OnBetReplyProgressgame);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.ClearDescription, ClearDescription);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.FeatureHit, FeatureHit);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnUpdateTotalBet, OnUpdateBetMoney);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnChangeBPL, OnUpdateBetMoney);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnChangeCoinValue, OnUpdateCoinvalue);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType>(eSlotEventType.OnUpdateDescription, UpdateDescription);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnGameEnd, OnGameEnd);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickBuyFeature, OnClickBuyFeature);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, bool>(eSlotEventType.TurnFreeSpinCount, TurnFreeSpinCount);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickChangeValueType, OnClickChangeValueType);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickAutoPlay, OnClickAutoPlay);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickSpinBtn, OnClickSpinBtn);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickMenuPanel, OnClickMenuPanel);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, eSpinType>(eSlotEventType.OnChangeSpinType, OnChangeSpinType);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, eButtonState_Slot>(eSlotEventType.OnUpdateButtonState, CurrentButtonStatus);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType>(eSlotEventType.OnUpdateAutoSpinReset, OnUpdateAutoSpinReset);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.AllClosePopup, () => {
                UILibrary.Instance.SoundPanel.SetActive(false);
            });
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.ShowCurrentCredit, ShowPlayerCredit);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.HideCurrentCredit, HidePlayerCredit);

            // Share
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.ShowBuyFeaturePopup, OnShowBuyFeaturePopup);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.FreeSpinEnd, FreeSpinEnd);

            // SettingControll
            //Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickMenu, OnClickMenu);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickMute, OnClickMute);

            // SpinControll
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.AutoSpinRestore, OnRestoreAutoSpin);
            #endregion


            UpdateDescription();
        }

        private void CommonUISetting() {
            if (graphic_SettingControl == null) graphic_SettingControl = GetComponentInChildren<Graphic_SettingControl>();
            if (graphic_SpinControl == null) graphic_SpinControl = GetComponentInChildren<Graphic_SpinControl>();
            if (graphic_BetControl == null) graphic_BetControl = GetComponentInChildren<Graphic_BetControl>();
            if (graphic_PlayerControl == null) graphic_PlayerControl = GetComponentInChildren<Graphic_PlayerControl>();
            if (graphic_HitLineControl == null) graphic_HitLineControl = GetComponentInChildren<Graphic_HitLineControl>();
        }

        #region Share
        protected void OnShowBuyFeaturePopup() {
            OnCloseAutoSpinPopup();
        }
        protected void OnCloseAllPopup() {
            OnCloseAutoSpinPopup();
        }
        #endregion

        #region SpinControl
        protected void OnCloseAutoSpinPopup() {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnCloseAutoSpinPopup);
        }
        protected void OnRestoreAutoSpin() {
            graphic_SpinControl.AutoSpinRestore();
        }
        #endregion

        #region SettingControl
        protected void OnClickMenu() {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickMenu);
        }
        protected void OnClickMute() {

        }
        #endregion
        /// <summary>
        /// 최초 실행되었을 때 기본값을 셋팅합니다.
        /// </summary>
        protected virtual void OnInitialized() {
            Master_SlotGameBase.instance.Variable.BplIndex = 0;
            Master_SlotGameBase.instance.Variable.CoinValueIndex = 0;

            //for (var i = 0; i < graphic_BottomUI.Length; i++) {
            //    graphic_BottomUI[i].OnInitialized();
            //}
            graphic_PlayerControl.OnInitialized();
            //graphic_SettingControl.UpdateToggle();
            graphic_BetControl.OnUpdateBetMoney();
            CurrentButtonStatus(eButtonState_Slot.CanSpin);
        }

        /// <summary>
        /// 하단 UI의 모드를 변경합니다.
        /// 일반 / 미니모드가 존재합니다.보통 미니게임이나, 특정 피쳐에서 미니UI로 변경됩니다.
        /// </summary>
        /// <param name="goToMini">미니UI로 변경합니다. false : 일반 UI로 변경합니다.</param>
        protected virtual void OnChangeBottomUI(bool goToMini) {
            //for (var i = 0; i < graphic_BottomUI.Length; i++) {
            //    graphic_BottomUI[i].OnChangeBottomUI(goToMini);
            //}
        }

        /// <summary>
        /// 하단 UI의 모드를 변경합니다.
        /// 일반 / 미니모드가 존재합니다.보통 미니게임이나, 특정 피쳐에서 미니UI로 변경됩니다.
        /// 화면방향에 따라 개별적으로 변환시킵니다.
        /// </summary>
        /// <param name="goToMini">true : 미니UI로 변경합니다. false : 일반 UI로 변경합니다.</param>
        /// <param name="orientation">화면방향 0 : Landscape / 1 : Portrait</param>
        protected virtual void OnChangeBottomUI_Orientation(bool goToMini, eOrientationType orientation) {
            //for (var i = 0; i < graphic_BottomUI.Length; i++) {
            //    if (orientation == graphic_BottomUI[i].Orientation()) {
            //        graphic_BottomUI[i].OnChangeBottomUI(goToMini);
            //    }
            //}
        }

        protected virtual void HidePlayerCredit() {
            graphic_PlayerControl.HideCredit();
        }

        protected virtual void ShowPlayerCredit() {
            graphic_PlayerControl.ShowCreditAndUpdate();
        }

        /// <summary>
        /// 하단 UI의 작은 사운드 UI를 변경합니다.
        /// </summary>
        protected virtual void OnUpdateMuteBtn() {
            //for (var i = 0; i < graphic_BottomUI.Length; i++) {
            //    graphic_BottomUI[i].OnUpdateMuteBtn();
            //}
        }

        /// <summary>
        /// 화면을 클릭하면 스킵 혹은 예약이 진행됩니다.
        /// </summary>
        protected virtual void OnClickAnyScreenClick() {
            if (!CheckTriggerEvent()) {
                return;
            }

            //graphic_SpinControl.OnCloseAutoSpinPopup();
            //graphic_SettingControl.OnClickClose();
            UILibrary.Instance.SoundPanel.SetActive(false);

            if (!graphic_HitLineControl.WinAnimationSkip())
                graphic_PlayerControl.OnClickAnyScreen();

            switch (_currentButtonStatus) {
                case eButtonState_Slot.CanSkip:
                    graphic_BetControl.ActiveBetBtn(false);
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickStopBtn);
                    UpdateDescription();
                    break;
                case eButtonState_Slot.DoNothing:
                    Master_SlotGameBase.instance.Variable.ReserveSkip = true;
                    break;
            }
        }


        /// <summary>
        ///  스페이스바 / 엔터 등의 키보드 인풋키가 들어왔을 때 작동합니다.
        /// </summary>
        protected virtual void TrySpacebarSkipBtn() {
            switch (_currentButtonStatus) {
                case eButtonState_Slot.None:
                case eButtonState_Slot.CanSpin:
                case eButtonState_Slot.CanSkip:
                    SpinBtn(InputSpin_Slot.spacebar);
                    break;
                case eButtonState_Slot.AnimRemain:
                    if (Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature() && Master_SlotGameBase.instance.Variable.SpacebarDown) return;
                    if (WinAnimationSkip()) return;
                    break;
                case eButtonState_Slot.DoNothing:
                    Master_SlotGameBase.instance.Variable.ReserveSkip = true;
                    break;
            }
        }


        /// <summary>
        /// 릴의 모든 바운스가 완료되었고, 스킵이 가능해졌습니다.
        /// </summary>
        protected virtual void OnCanSkipSpin() {
            _hasReelBounceEnd = true;
            CanSkip();
        }


        /// <summary>
        /// 스핀이 시작하였습니다. 버튼 상태를 업데이트합니다.
        /// </summary>
        protected virtual void OnSpinStart() {
            CurrentButtonStatus(eButtonState_Slot.DoNothing);
        }


        /// <summary>
        /// 하단 우측 하단의 + , - 의 버튼의 버튼 가능 여부를 설정합니다.
        /// </summary>
        /// <param name="plusActive"></param>
        /// <param name="minusActive"></param>
        protected virtual void OnUpdateTotalBetBtn(bool plusActive, bool minusActive) {
            if (_currentButtonStatus == eButtonState_Slot.None || _currentButtonStatus == eButtonState_Slot.AnimRemain || _currentButtonStatus == eButtonState_Slot.CanSpin) {
                graphic_BetControl.OnUpdateTotalBetBtn(plusActive, minusActive);
            }
        }


        /// <summary>
        /// 릴의 스핀이 전부 끝났습니다.
        /// 특별한 피쳐가 아니라면, 히트 애니메이션이 재생되면서 대기하고 있는 상태일 것입니다.
        /// </summary>
        protected virtual void OnAllSpinEnd() {
            CurrentButtonStatus(eButtonState_Slot.AnimRemain);
        }


        /// <summary>
        /// 오토스핀 시작 조건 체크하고 오토스핀을 돌립니다.
        /// </summary>
        protected virtual void TryStartAuto() {
            if (_currentButtonStatus != eButtonState_Slot.CanSpin && _currentButtonStatus != eButtonState_Slot.None) {
                return;
            }

            //if (false == Master_SlotGameBase.instance.Variable.RemainAutoSpinCount()) {
            //    Master_SlotGameBase.instance.Variable.ScreenSkip = false;
            //    return;
            //}

            UILibrary.Instance.t_Description.gameObject.SetActive(false);

            if (Master_SlotGameBase.instance.Variable.TurboSpin)
                graphic_PlayerControl.GetPlayerMoney().StopAnimation();

            StartCoroutine(graphic_HitLineControl.WaitWinAnimation(SpinBtn));
        }


        /// <summary>
        /// 오토스핀 여부에 따라 하단 UI의 오브젝트들을 갱신합니다.
        /// </summary>
        protected virtual void StartNextAuto() {
            UpdateAutoSpin();
        }


        /// <summary>
        /// 오토스핀 갯수를 체크하여 표시 여부를 갱신합니다.
        /// </summary>
        protected virtual void UpdateAutoSpinCount() {
            //CurrentButtonStatus(eButtonState_Slot.DoNothing);
            UpdateDescription(); // 수정 부분
            int autoCount = Master_SlotGameBase.instance.Variable.AutoSpinCount;
            graphic_SpinControl.UpdateAutoSpin(autoCount, UILibrary.Instance.TxtWinValue);
        }


        /// <summary>
        /// 프리스핀일 경우, 남은 무료스핀 등을 표시해주도록 갱신합니다.
        /// </summary>
        protected virtual void UpdateFreeSpinCount() {
            graphic_HitLineControl.UpdateFreeSpinCount(_currentButtonStatus);
        }


        /// <summary>
        /// 프리스핀 개수가 늘어났을 때는 total 을 계산하지 않고 현재 갯수만 갱신해준다.
        /// </summary>
        protected virtual void FreeSpinCountAdded() {
            graphic_HitLineControl.FreeSpinCountAdded(_currentButtonStatus);
        }


        /// <summary>
        /// 리스핀으로 표시되어야 할 경우엔 리스핀으로 표시합니다.
        /// 단, 프리스핀 + 리스핀이 동시에 표시될 경우가 없다는 전제조건입니다.
        /// </summary>
        /// <param name="remainCnt"></param>
        protected virtual void UpdateRespinCount(int remainCnt) {
            graphic_HitLineControl.UpdateRespinCount(remainCnt);
        }


        /// <summary>
        /// 윈영역 연출 보여주는 함수
        /// 기본적으로 하나의 게임이 끝나기 전까지는 피쳐 상관없이 모두 누적하면서 보여줌.
        /// 게임이 끝날때 윈영역을 0 으로 초기화 할 것이다.
        /// </summary>
        /// <param name="info"></param>
        public virtual void ShowWinArea(Global_SlotCommonData.SlotWinInfo info) {
            _isInitBet = false;

            if (info != null) {
                lastWinInfo = info;
            }

            if (info.Prize <= 0) {
                UpdateDescription(info);
                return;
            }

            OnEndCoinupSound();

            //누적 금지이면 0으로 초기화해주고 3초 카운트를 세자.
            if (false == info.IsAccumulate) {
                UILibrary.Instance.TxtWinValue.SetTextWithoutAnim(0);
            }

            UpdateDescription(info);

            if (info.BigWinIndex > 0) {
                return;
            }

            if ((Master_SlotGameBase.instance.Variable.TurboSpin || Master_SlotGameBase.instance.Variable.SpacebarDown) && !Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature() && !info.HitFeature) {
                return;
            }

            bool checkMul = false;
            for (int i = 0; i < Master_SlotGameBase.instance.Variable.MultiplySum.Length; i++) {
                if (Master_SlotGameBase.instance.Variable.MultiplySum[i] != 0) {
                    checkMul = true;
                }
            }
            if (!checkMul && Master_SlotGameBase.instance.Variable.IsLastTumble() && (Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature() || ((Master_SlotGameBase.instance.Variable.TurboSpin || Master_SlotGameBase.instance.Variable.SpacebarDown) && !Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature())))
                return;

            if (!CheckTriggerEvent()) {
                return;
            }


            // 크레디트카드 금액 상승 시 코인업 사운드를 들리게 할지
            if (CheckCoinUpSound()) {
                return;
            }

            OnPlayCoinupWinAreaSound(info);
        }


        /// <summary>
        /// 히트 디스크립션 표시 (라인 인덱스, 페이 배수 등)
        /// Panel_Reel의 OnHitAnimationRoutine에서 정보를 Loop로 불러냅니다.
        /// </summary>
        /// <param name="hitInfo"></param>
        /// <param name="winInfo"></param>
        protected virtual void SetDescription(Global_SlotCommonData.SlotHitInfo hitInfo, Global_SlotCommonData.SlotWinInfo winInfo) {
            lastHitInfo = hitInfo;
            lastWinInfo = winInfo;

            graphic_HitLineControl.SetDescription(hitInfo, winInfo, freeSpinResult);
        }

        protected virtual void OnChangeSpinType(eSpinType spinType) {
            graphic_SpinControl.OnChangeSpinType(spinType);
        }

        protected virtual void OnUpdateAutoSpinReset() {
            TurnOnBetBtn();
            UpdateAutoSpin();
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateButtonState, _currentButtonStatus);
        }

        /// <summary>
        /// 프리스핀을 시작합니다.
        /// </summary>
        /// <param name="cb"></param>
        protected virtual void ShowFreeSpinResult(Action cb) {
            freeSpinResult = true;
            graphic_HitLineControl.ShowFreeSpinResult();
            graphic_PlayerControl.UpdateFeatureLastMoney();
        }

        /// <summary>
        /// 프리스핀이 완료되었습니다.
        /// </summary>
        protected virtual void FreeSpinEnd() {
            freeSpinResult = false;

            graphic_HitLineControl.FreeSpinEnd();

            if (Master_SlotGameBase.instance.Variable.AutoSpinCount == 0 && Master_SlotGameBase.instance.Variable.AutoCountSave == 0)
                graphic_BetControl.ActiveBetBtn(true);

            graphic_SpinControl.AutoSpinRestore();
        }

        /// <summary>
        /// 빅윈이 시작되었습니다.
        /// </summary>
        protected virtual void ShowBigwinPopup() {
            _isBigwinShow = true;
        }

        /// <summary>
        /// 빅윈이 완료되었습니다.
        /// </summary>
        protected virtual void EndBigwinPopup() {
            _isBigwinShow = false;

            if (true == IsBigWinCallEndCallbackEventCondition()) {
                if (CheckTriggerEvent()) {
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnWinDesciptionEnd, lastWinInfo);
                }
            }
        }
        /// <summary>
        /// 빅윈이 종료되었을 때, bottomui 에서 windescriptionend 이벤트 콜백을 되돌려줄 것인가를 판단하는 함수..
        /// </summary>
        /// <returns></returns>
        public virtual bool IsBigWinCallEndCallbackEventCondition() {
            return (Master_SlotGameBase.instance.Status.IsTumble && Master_SlotGameBase.instance.Variable.IsLastTumble() && Master_SlotGameBase.instance.Variable.IsPrevLastTurn()) || (Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.FreeSpin && Master_SlotGameBase.instance.Variable.TurnTotalHit[Master_SlotGameBase.instance.Variable.CurrentTurn].Prize == 0);
        }

        /// <summary>
        /// 슬롯 스핀 시작 전에 들어옵니다.
        /// </summary>
        protected virtual void OnPreBetting() {
            graphic_SpinControl.OnPreBetting();
        }

        /// <summary>
        /// 스킵이 완료되었습니다.
        /// </summary>
        protected virtual void OnSkipStopComplete() {
            Master_SlotGameBase.instance.Variable.ReserveSkip = false;
        }

        /// <summary>
        /// 배팅버튼의 응답이 도착함.
        /// </summary>
        protected virtual void OnBetReply() {
            Global_SlotCommonData.BetResult result = Master_SlotGameBase.instance.Variable.BetResult;
            _hasBetReply = true;

            graphic_PlayerControl.GetPlayerMoney().SetTextWithoutAnim(result.lastmoney - (Master_SlotGameBase.instance.Status.AnteBet != 0 ? Master_SlotGameBase.instance.Variable.GetTotalAnteBetCoinValue() : Master_SlotGameBase.instance.Variable.GetTotalBetCoinValue()));
            if (updateTxtWinValueRoutine != null)
                StopCoroutine(updateTxtWinValueRoutine);
            graphic_HitLineControl.UpdateTxtWinValue(_isInitBet);

            CanSkip();
        }

        /// <summary>
        /// 피쳐구매의 응답이 도착함.
        /// </summary>
        protected virtual void OnBetReplyFeature() {
            Global_SlotCommonData.BetResult result = Master_SlotGameBase.instance.Variable.BetResult;
            _hasBetReply = true;

            OnEndCoinupSound();

            graphic_PlayerControl.GetPlayerMoney().SetTextWithoutAnim(result.lastmoney - result.buytb);
            if (updateTxtWinValueRoutine != null)
                StopCoroutine(updateTxtWinValueRoutine);
            graphic_HitLineControl.UpdateTxtWinValue(_isInitBet);

            graphic_BetControl.ActiveBetBtn(false);

            CanSkip();
        }

        /// <summary>
        /// 선택지 있는 상황에서 종료 후 재접속을 하였습니다.
        /// </summary>
        protected virtual void OnBetReplyProgressgame() {
            Global_SlotCommonData.BetResult result = Master_SlotGameBase.instance.Variable.BetResult;
            _hasBetReply = true;

            OnEndCoinupSound();

            graphic_PlayerControl.GetPlayerMoney().SetTextWithoutAnim(result.currentmoney);
            if (updateTxtWinValueRoutine != null)
                StopCoroutine(updateTxtWinValueRoutine);
            graphic_HitLineControl.UpdateTxtWinValue(_isInitBet);

            graphic_BetControl.ActiveBetBtn(false);

            CanSkip();
        }

        /// <summary>
        ///  주의!! 재접속 시 강제로 초기화할 때만 사용합니다.
        /// </summary>
        protected virtual void ClearDescription() {
            CurrentButtonStatus(eButtonState_Slot.AnimRemain);
            graphic_HitLineControl.ClearDescription();
        }

        /// <summary>
        /// 피쳐에 히트했을 경우 직후에 들어옵니다.
        /// </summary>
        protected virtual void FeatureHit() {
            ClearDescription();
        }
        /// <summary>
        /// 현재 베팅금액을 갱신합니다.
        /// </summary>
        protected virtual void OnUpdateBetMoney() {
            graphic_BetControl.OnUpdateBetMoney();
        }

        /// <summary>
        /// 코인 가치가 변경되어 갱신합니다.
        /// 히트 연출 등이 멈춰야 합니다.
        /// </summary>
        protected virtual void OnUpdateCoinvalue() {
            lastHitInfo = null;
            graphic_HitLineControl.OnUpdateCoinvalue();
        }

        /// <summary>
        /// 당첨금 / 그 아래 영역의 업데이트에 대해서 집중적으로 관리합니다.
        /// </summary>
        protected virtual void UpdateDescription() {
            UpdateDescription(null);
        }

        protected virtual void UpdateDescription(Global_SlotCommonData.SlotWinInfo info = null) {
            graphic_HitLineControl.UpdateHitLineDescription(_currentButtonStatus, info);
            //info가 없는 경우에는 버튼 상태 값에 의해 초기화됩니다.
            if (info == null) {
                //if (_currentButtonStatus == eButtonState_Slot.None)
                //    UILibrary.Instance.TxtAutoCounter.gameObject.SetActive(false);
                return;
            }

            if (info.Prize <= 0) {
                if (!CheckTriggerEvent()) {
                    return;
                }
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnWinDesciptionEnd, info); //당첨금이 없으면 바로 끝납니다.
                graphic_PlayerControl.UpdatePlayerMoney(info);
                return;
            }

            UILibrary.Instance.TxtAutoCounter.gameObject.SetActive(false);

            if (Master_SlotGameBase.instance.Status.IsTumble && Master_SlotGameBase.instance.Variable.IsNextTumble() && !graphic_HitLineControl.GetExceptDescriptionCheck(Master_SlotGameBase.instance.Variable.TurnTotalHit[Master_SlotGameBase.instance.Variable.IsLastTurn() ? Master_SlotGameBase.instance.Variable.CurrentTurn - 1 : Master_SlotGameBase.instance.Variable.CurrentTurn])) {
                TumbleDescriptionProcess(info);
            } else {
                if (Master_SlotGameBase.instance.Variable.TurboSpin && !Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature() && !info.HitFeature) {
                    OnEndCoinupSound();
                    UILibrary.Instance.TxtWinValue.SetTextWithoutAnim(UILibrary.Instance.TxtWinValue.CurrentNumber() + info.Prize);
                    graphic_HitLineControl.SetWinValueAnimation(false);
                    if (!CheckTriggerEvent()) {
                        return;
                    }
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnWinDesciptionEnd, info);
                } else {
                    AddWinTxt(info, WinValueCB);
                }
            }

            graphic_PlayerControl.UpdatePlayerMoney(info);
        }

        protected virtual void WinValueCB(Global_SlotCommonData.SlotWinInfo info) {
            graphic_HitLineControl.SetWinValueAnimation(false);
            OnEndCoinupSound();
            if (!CheckTriggerEvent()) {
                return;
            }
            if (ClearTxtMoneyWithWinValue() && graphic_PlayerControl.GetPlayerMoney().IsAnimation()) {
                graphic_PlayerControl.GetPlayerMoney().StopAnimation();
            }
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnWinDesciptionEnd, info);
            if (info.BigWinIndex > 0) {
                return;
            }
        }

        /// <summary>
        /// 텀블시에 하단 UI description 보여주는 부분.
        /// </summary>
        /// <param name="graphic_BottomUI"></param>
        /// <param name="currentButtonStatus"></param>
        /// <param name="info"></param>
        public void TumbleDescriptionProcess(Global_SlotCommonData.SlotWinInfo info = null) {
            if (SkipWinValueAnimationCheck(info)) {
                graphic_HitLineControl.SetWinValueAnimation(false);
                //UILibrary.Instance.TxtWinValue.SetLinearText(info.Prize, 0, );
                OnEndCoinupSound();

                if (info.BigWinIndex == 0 && CheckTriggerEvent()) {
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnWinDesciptionEnd, info);
                }
            } else if (Master_SlotGameBase.instance.Variable.Exitgame[Master_SlotGameBase.instance.Variable.CurrentTurn] || (Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.FreeSpin && info.BigWinIndex > 0)) {
                UILibrary.Instance.TxtWinValue.AddText(info.Prize, info, (Global_SlotCommonData.SlotWinInfo info) => {
                    graphic_HitLineControl.SetWinValueAnimation(false);
                    OnEndCoinupSound();
                    if (!CheckTriggerEvent()) {
                        return;
                    }
                    if (ClearTxtMoneyWithWinValue() && UILibrary.Instance.TxtWinValue.IsAnimation()) {
                        UILibrary.Instance.TxtWinValue.StopAnimation();
                    }
                    if (CheckTriggerEvent()) {
                        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnWinDesciptionEnd, info);
                    }
                    if (info.BigWinIndex > 0) {
                        return;
                    }
                });
            } else {
                UILibrary.Instance.TxtWinValue.SetLinearText(info.Prize, GetTumbleTimer(), info, (Global_SlotCommonData.SlotWinInfo info) => {
                    graphic_HitLineControl.SetWinValueAnimation(false);
                    OnEndCoinupSound();
                    if (!CheckTriggerEvent()) {
                        return;
                    }
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnWinDesciptionEnd, info);
                    if (info.BigWinIndex > 0) {
                        return;
                    }
                });
            }
        }

        /// <summary> 
        /// 일반 스핀 당첨금 표시 로직입니다. 
        /// </summary> 
        public virtual void AddWinTxt(Global_SlotCommonData.SlotWinInfo info, Graphic_NumericText.AddTextCB cb) {
            UILibrary.Instance.TxtWinValue.AddText(info.Prize, info, cb);
        }



        public virtual bool SkipWinValueAnimationCheck(Global_SlotCommonData.SlotWinInfo info) {
            return !Master_SlotGameBase.instance.Variable.Exitgame[Master_SlotGameBase.instance.Variable.CurrentTurn] && (info.Prize == 0 || info.BigWinIndex > 0 || (Master_SlotGameBase.instance.Status.IsTumble && Master_SlotGameBase.instance.Variable.IsLastTurn() && Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn - 1]) || (Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.FreeSpin && Master_SlotGameBase.instance.Variable.TurnTotalHit[Master_SlotGameBase.instance.Variable.CurrentTurn].Prize == 0));
            //return Master_SlotGameBase.instance.Variable.TurboSpin && Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.Normal || (!Master_SlotGameBase.instance.Variable.Exitgame[Master_SlotGameBase.instance.Variable.CurrentTurn] && (info.Prize == 0 || info.BigWinIndex > 0 || (Master_SlotGameBase.instance.Status.IsTumble && Master_SlotGameBase.instance.Variable.IsLastTurn() && Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn - 1]) || (Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.FreeSpin && Master_SlotGameBase.instance.Variable.TurnTotalHit[Master_SlotGameBase.instance.Variable.CurrentTurn].Prize == 0)));
        }

        /// <summary>
        /// 게임이 끝났을 때는 현재 버튼 상태를 보고 돌린다.
        /// </summary>
        protected virtual void OnGameEnd() {
            CurrentButtonStatus(eButtonState_Slot.CanSpin);

            //if (0 == Master_SlotGameBase.instance.Variable.AutoSpinCount) {
            //    Master_SlotGameBase.instance.Variable.ScreenSkip = false;
            //}

            TurnOnBetBtn();
            UpdateSpinButtonSprite();

            graphic_SpinControl.OnGameEnd();
        }

        /// <summary>
        /// 피쳐 구매 버튼을 클릭하였습니다.
        /// </summary>
        protected virtual void OnClickBuyFeature() {
            CurrentButtonStatus(eButtonState_Slot.DoNothing);

            UpdateDescription();

            Global_SlotCommonData.BetResult result = Master_SlotGameBase.instance.Variable.BetResult;
            if (result != null) graphic_PlayerControl.GetPlayerMoney().SetTextWithoutAnim(result.currentmoney);

            graphic_BetControl.ActiveBetBtn(false);
        }

        /// <summary>
        /// TxtFreeSpin 만 단독으로 끄거나 키거나 해주는 함수
        /// </summary>
        /// <param name="active"></param>
        protected virtual void TurnFreeSpinCount(bool active) {
            graphic_HitLineControl.TurnFreeSpinCount(active);
        }


        /// <summary>
        /// 스킵이 가능한 상태로 업데이트합니다.
        /// </summary>
        protected virtual void CanSkip() {
            if (!_hasReelBounceEnd || !_hasBetReply) {
                return;
            }

            CurrentButtonStatus(eButtonState_Slot.CanSkip);

            if (true == _isTurboOn) {
                //터보모드 중이고 프리스핀 아닐때는..
                SpinBtn(InputSpin_Slot.None);
            } else {
                UpdateSpinButtonSprite();
            }

            _hasReelBounceEnd = false;

            if (Master_SlotGameBase.instance.Variable.ReserveSkip) Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.TrySpacebarSkipBtn);
        }
        /// <summary>
        /// 오토스핀을 갱신합니다.
        /// </summary>
        protected virtual void UpdateAutoSpin() {
            int autoCount = Master_SlotGameBase.instance.Variable.AutoSpinCount;
            graphic_SpinControl.UpdateAutoSpin(autoCount, UILibrary.Instance.TxtWinValue);
            graphic_HitLineControl.UpdateAutoSpin(autoCount);
        }

        /// <summary>
        /// 베팅버튼을 모두 켜준다.
        /// </summary>
        protected virtual void TurnOnBetBtn() {
            //막턴에서만 조작 가능해야 한다..
            if (false == Master_SlotGameBase.instance.Variable.IsLastTurn()) {
                return;
            }

            //오토스핀이 아직 남아있다면 베팅관련 버튼을 조작 못하게 막아야 한다.
            if (true == Master_SlotGameBase.instance.Variable.RemainAutoSpinCount()) {
                return;
            }

            //for (var i = 0; i < graphic_BottomUI.Length; i++) {
            //    graphic_BottomUI[i].ActiveBetBtn(true);
            //}

            graphic_BetControl.ActiveBetBtn(true);
        }

        /// <summary>
        /// _currentButtonStatus 값에 따라 스핀 버튼의 Sprite를 바꿔줍니다.
        /// </summary>
        protected virtual void UpdateSpinButtonSprite() {
            graphic_SpinControl.UpdateSpinButtonSprite(_currentButtonStatus);
        }

        /// <summary>
        /// 하단 UI의 당첨금 상승 연출을 스킵합니다.
        /// </summary>
        protected virtual bool WinAnimationSkip() {
            return graphic_HitLineControl.WinAnimationSkip();
        }

        /// <summary>
        /// 어느 UI에서 오토플레이 버튼이 클릭되었습니다.
        /// </summary>
        protected virtual void OnClickAutoPlay() {
            var autoCount = Master_SlotGameBase.instance.Variable.AutoSpinCount;
            if ((0 < autoCount || autoCount == -1) && !Master_SlotGameBase.instance.Variable.IsShowBuyFeaturePopup) {
                //auto 카운트가 이미 있으면 눌러서 제거
                Master_SlotGameBase.instance.Variable.AutoSpinCount = 0;

                //제거할때 베팅을 누를수 있는 상태라면 베팅버튼도 다시 활성화시키자

                if (_currentButtonStatus == eButtonState_Slot.CanSpin) {
                    TurnOnBetBtn();
                    UpdateAutoSpin();
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateMoblieSpin);
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateButtonState, _currentButtonStatus);
                }

            } else {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowAutoPlayPopup);
            }

            graphic_SpinControl.UpdateSpinButtonSprite(_currentButtonStatus);
        }

        /// <summary>
        /// 어느 UI에서 스핀 버튼이 클릭되었습니다.
        /// </summary>
        protected virtual void OnClickSpinBtn() {
            SpinBtn(InputSpin_Slot.clickBtn);
        }

        /// <summary>
        /// 스핀을 합니다. 외부 버튼으로 인한 버튼 클릭 혹은 인풋키를 통한 클릭 혹은 오토 플레이 등 다양한 루트로 접근이 가능합니다.
        /// 또 그 접근 방식에 따라 재생되는 사운드 종류가 다를 수 있습니다.
        /// </summary>
        /// <param name="clickBtn"></param>
        protected virtual void SpinBtn(InputSpin_Slot clickBtn) {
            //if (!Global_Common.ConnetWS) return;

            //인트로 화면에서 비활성화된 상태에서 들어올 경우 차단하기 위한 플래그
            if (!gameObject.activeInHierarchy) return;

            if (Master_SlotGameBase.instance.Variable.IsShowBuyFeaturePopup) {
                if (clickBtn == InputSpin_Slot.clickBtn) Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_SpinButton);
                return;
            }

            if (WinAnimationSkip()) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickAnyScreenClick);
                //오토플레이가 남아있는 경우에는 다음 스핀을 진행합니다.
                if (Master_SlotGameBase.instance.Variable.AutoSpinCount == 0) {
                    return;
                }
            }

            switch (_currentButtonStatus) {
                case eButtonState_Slot.CanSpin:
                    //Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickAnyScreenClick, true);
                    if (clickBtn == InputSpin_Slot.clickBtn && Master_SlotGameBase.instance.Variable.AutoSpinCount == 0) {
                        //Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_SpinButton);
                    } else if (clickBtn == InputSpin_Slot.spacebar && !Master_SlotGameBase.instance.CheckEnoughMoney()) {
                        Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_InputSpinButton);
                    }
                    if (Master_SlotGameBase.instance.isReplayMode) break;
                    StartCoroutine(WaitNextSpin());
                    break;
                case eButtonState_Slot.CanSkip:
                    graphic_BetControl.ActiveBetBtn(false);
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickStopBtn);
                    UpdateSpinButtonSprite();
                    UpdateDescription();
                    break;
                case eButtonState_Slot.None:
                case eButtonState_Slot.DoNothing:
                    Master_SlotGameBase.instance.Variable.ReserveSkip = true;
                    break;
            }
        }

        /// <summary>
        ///  1프레임 대기 후, 서버에 베팅 API를 호출합니다.
        /// </summary>
        /// <returns></returns>
        protected virtual IEnumerator WaitNextSpin() {
            CurrentButtonStatus(eButtonState_Slot.DoNothing);
            yield return null;

            UpdateDescription();

            Global_SlotCommonData.BetResult result = Master_SlotGameBase.instance.Variable.BetResult;
            if (result != null) graphic_PlayerControl.GetPlayerMoney().SetTextWithoutAnim(result.currentmoney);

            _hasBetReply = false;
            _hasReelBounceEnd = false;

            if (false == TryBet()) {
                CurrentButtonStatus(eButtonState_Slot.CanSpin);
                yield break;
            }

            AfterNextSpin(_isInitBet);
            graphic_BetControl.ActiveBetBtn(false);
        }

        /// <summary>
        /// 스핀 시도 이후, 하단 UI에서 더 이상 클릭되어선 안되는 UI를 갱신합니다.
        /// EX) 배팅 단위 변경 / 스핀 버튼 / 기타 등등..
        /// </summary>
        public void AfterNextSpin(bool isInitBet) {
            graphic_SpinControl.UpdateSpinButtonSprite(_currentButtonStatus);
            UpdateDescription();
            updateTxtWinValueRoutine = StartCoroutine(UpdateTxtWinValueRoutine(isInitBet));
        }
        /// <summary>
        /// 스핀 이후 하단 UI 디스크립션을 갱신합니다. 다만, 조건에 따라 시간 텀을 줘야할 때가 있습니다.
        /// </summary>
        protected IEnumerator UpdateTxtWinValueRoutine(bool isInitBet) {
            if (UILibrary.Instance.TxtWinValue.gameObject.activeSelf && !Master_SlotGameBase.instance.Variable.TurboSpin && !Master_SlotGameBase.instance.Variable.SpacebarDown)
                yield return new WaitForSeconds(0.5f);
            graphic_HitLineControl.UpdateTxtWinValue(isInitBet);
        }

        /// <summary>
        /// 베팅을 시도합니다.
        /// 상속받아 처리해야될 수 있습니다.
        /// </summary>
        /// <returns></returns>
        protected virtual bool TryBet() {
            return Master_SlotGameBase.instance.Bet();
        }
        public virtual bool CheckTriggerEvent() {
            return true;
        }
        public virtual bool ClearTxtMoneyWithWinValue() {
            return false;
        }
        public virtual float GetTumbleTimer() {
            return Master_SlotGameBase.instance.Variable.TurboSpin && Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.Normal ? 0f : 1f;
        }
        /// <summary>
        /// 슬롯의 스핀 타입에 따라서 코인업 사운드의 유무를 판단하기위해 조건을 별도로 상속받을 수 있게 뺌
        /// </summary>
        protected virtual bool CheckCoinUpSound() {
            return (Master_SlotGameBase.instance.Variable.IsPrevLastTurn() || Master_SlotGameBase.instance.Variable.NextSpinType() == eSpinType.FreeSpin) && !GetCreditCardCoinUpSoundCheck();
        }
        public virtual bool GetCreditCardCoinUpSoundCheck() {
            return checkCreditCardCoinUpSound;
        }
        public void OnClickMenuPanel() {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickMenu);
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
        }
        public void OnClickPayTable() {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickPayTable);
            Master_MegaWaySlot.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
        }
        public void OnClickSoundPanel() {
            bool tempBool = !UILibrary.Instance.SoundPanel.activeSelf;
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.AllClosePopup);
            UILibrary.Instance.SoundPanel.SetActive(tempBool);
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);
        }
        public virtual void OnEndCoinupSound() {
            Master_SlotGameBase.instance.Sound.StopHPE(coinupsoundID);
            //if () {
            //    Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFX_NM_FeatureCoinUpEnd);
            //} else {
            //}
            switch (Master_SlotGameBase.instance.Variable.CurrentSpinType()) {
                case eSpinType.None:
                case eSpinType.Normal:
                    Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFX_NM_NormalCoinUpEnd);
                    break;
                case eSpinType.Respin:
                case eSpinType.LinkRespin:
                case eSpinType.FreeSpin:
                    Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFX_NM_FreeCoinUpEnd);
                    break;
            }
        }
        /// <summary>
        /// 코인업 사운드 재생을 컨트롤합니다.
        /// </summary>
        public virtual void OnPlayCoinupWinAreaSound(Global_SlotCommonData.SlotWinInfo info) {
            switch (Master_SlotGameBase.instance.Variable.CurrentSpinType()) {
                case eSpinType.None:
                case eSpinType.Normal:
                    coinupsoundID = Master_SlotGameBase.instance.Sound.PlayLoopHPE(eSlot_Sound.SFX_NM_NormalCoinUp);
                    break;
                case eSpinType.Respin:
                case eSpinType.LinkRespin:
                case eSpinType.FreeSpin:
                    coinupsoundID = Master_SlotGameBase.instance.Sound.PlayLoopHPE(eSlot_Sound.SFX_NM_FreeCoinup);
                    break;
            }
        }

        #region unuse

        /// <summary>
        /// 칩/원화 표시를 바꾸는 이벤트가 실행되었습니다.
        /// </summary>
        protected virtual void OnClickChangeValueType() {
            //    for (var i = 0; i < graphic_BottomUI.Length; i++) {
            //        graphic_BottomUI[i].OnClickChangeValueType(lastHitInfo, lastWinInfo);
            //    }
        }
        /// <summary>
        /// 하단 UI 중 KRW<-> CHIP 변경 버튼이 클릭되었습니다.
        /// </summary>
        //public void OnClickChangeValueType(Global_SlotCommonData.SlotHitInfo lastHitInfo, Global_SlotCommonData.SlotWinInfo lastWinInfo) {
        //    //OnUpdateBetMoney();
        //    if (lastHitInfo != null && t_BottomDescription.text != "" && !t_FreeSpin.gameObject.activeSelf && !TxtAutoCounter.gameObject.activeSelf) {
        //        SetDescription(lastHitInfo, lastWinInfo);
        //    }
        //}
        //[SerializeField] public eOrientationType orientation = eOrientationType.Landscape;

        //public eOrientationType Orientation() {
        //    return orientation;
        //}


        /// <summary>
        /// 노말 / MINI UI로의 변환 여부
        /// </summary>
        /// <param name="goToMini"> true: 미니로 변환 / false : 노말로 변환 </param>
        //public void OnChangeBottomUI(bool goToMini) {
        //    if (_winValueAnimation) {
        //        TxtWinValue.StopAnimation();
        //    }

        //    if (goToMini) {
        //        gameObject.SetActive(false);
        //    } else {
        //        gameObject.SetActive(true);
        //    }

        //    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.AllClosePopup);
        //    OnUpdateMuteBtn();
        //}

        /// <summary>
        /// 하단 UI의 MUTE 버튼의 Sprite를 갱신합니다.
        /// MUTE일 때는 빨간색으로 변경해야 합니다.
        /// </summary>
        //public void OnUpdateMuteBtn() {
        //if (true == Global_Data.IsMusic) { // 기존 전체 사운드 음량 조절  mute 유무 체크
        //    BtnSound.spriteState.p.normalSprite = SpriteMuteOn[0];
        //    BtnSound.hoverSprite = SpriteMuteOn[1];
        //    BtnSound.pressedSprite = SpriteMuteOn[2];
        //} else {
        //    BtnSound.normalSprite = SpriteMuteOff[0];
        //    BtnSound.hoverSprite = SpriteMuteOff[1];
        //    BtnSound.pressedSprite = SpriteMuteOff[2];
        //}
        //}
        #region 버튼 이벤트
        //public void OnClickMenu() {
        //    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickMenu);
        //}

        //public void OnClickBetControl() {
        //    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickBetContorlByBottomUI);
        //}

        //public void OnClickMute() {
        //    //Global_SlotSound.ToggleMute();
        //    //if (!Global_SlotSound.IsMute()) Global_SlotSound._instance.shareSoundList[eShareSound.MouseClick];
        //    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickMute, false, true);
        //    OnUpdateMuteBtn();
        //}

        //public void OnClickJustMute() {
        //    //Global_SlotSound.ToggleMute();
        //    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickMute, false, false);
        //    OnUpdateMuteBtn();
        //}

        //public void OnClickAutoBtn() {
        //    if (WinAnimationSkip()) {
        //        return;
        //    }
        //    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickAutoPlay);
        //}

        #endregion
        #endregion
    }
}
