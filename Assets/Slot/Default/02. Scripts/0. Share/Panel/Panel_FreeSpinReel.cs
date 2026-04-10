using System;
using System.Collections;
using UnityEngine;
using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot {
    /// <summary>
    /// 프리스핀 정보를 관리하는 릴로 프리스핀이 있는 슬롯에서는 해당 스크립를 사용해야 합니다.
    /// </summary>
    public class Panel_FreeSpinReel : Panel_Reel {
        protected string SCATTER_NAME = "S1";
        protected int _scatterCount = 0;

        protected override void Awake() {
            base.Awake();
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, Action>(eSlotEventType.ShowFreeSpinResult, ShowFreeSpinResult);
        }

        protected override void OnGameStart() {
            if (Master_SlotGameBase.instance.Variable.CurrentSpinType().HasFlag(eSpinType.FreeSpin)) {
                if (Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn] == false) {
                    (Master_SlotGameBase.instance.Variable as Global_FreespinVariable).AddFreeSpinCounter();
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.FreeSpinCountAdded);
                }
            }

            base.OnGameStart();
        }

        protected override string[][] CheckCurrentReel(eSpinType spinType) {
            switch (spinType) {
                case eSpinType.Normal:
                    return base.CheckCurrentReel(spinType);
                case eSpinType.FreeSpin:
                    // 역할 :: 피쳐 구매한 경우에대해 구분하여 buyFreeSymbolList로 변경하는 부분
                    if (Master_SlotGameBase.instance.Variable.GameReel[Master_SlotGameBase.instance.Variable.CurrentTurn + 1].Equals("reelbuyfree")) {
                        return Master_SlotGameBase.instance.Status.BuyFreeSymbolList;
                    } else {
                        if (Master_SlotGameBase.instance.Variable.Antebet && Master_SlotGameBase.instance.Status.AntebetFreeSymbolList != null) return Master_SlotGameBase.instance.Status.AntebetFreeSymbolList;
                        else return Master_SlotGameBase.instance.Status.FreeSymbolList;
                    }
            }

            return Master_SlotGameBase.instance.Status.NormalSymbolList;
        }

        protected override string[][] CheckCurrentHorizontalReel(eSpinType spinType) {
            switch (spinType) {
                case eSpinType.Normal:
                    return base.CheckCurrentHorizontalReel(spinType);
                case eSpinType.FreeSpin:
                    return Master_SlotGameBase.instance.Status.Horizontal_reel_FreeSymbolList;
            }

            return base.CheckCurrentHorizontalReel(spinType);
        }

        /// <summary>
        /// override : 프리스핀일 때는 별도로 처리해줍니다.
        /// </summary>
        protected override void OnTurnAnimationEnd() {
            checkNextTurn = true;
            Global_SlotVariable variable = Master_SlotGameBase.instance.Variable;

            if (true == IsFreeSpinStart() && !variable.Exitgame[variable.CurrentTurn]) {
                //이번턴에 프리게임을 획득햇나?
                FreeSpinStart(variable);
            } else if (true == (variable as Global_FreespinVariable).IsLastFreeSpin() || (variable.Exitgame[variable.CurrentTurn] && variable.CurrentSpinType() == eSpinType.FreeSpin)) {
                //마지막 프리스핀
                Master_SlotGameBase.instance.Event.CallEvent<eSlotEventType, Action>(eSlotEventType.ShowFreeSpinResult, OnFreeTurnEnd);
            } else {
                //일반 게임이거나 아직 안끝났다.
                base.OnTurnAnimationEnd();
            }
        }

        /// <summary>
        /// 프리스핀 시작 조건
        /// </summary>
        /// <returns></returns>
        protected virtual bool IsFreeSpinStart() {
            int curTurn = Master_SlotGameBase.instance.Variable.CurrentTurn;
            TurnData turnData = Master_SlotGameBase.instance.Variable.BetResult.turn[curTurn];


            if (Master_SlotGameBase.instance.isTumble) {
                return (turnData.isscat);
            }

            return ((0 < (Master_SlotGameBase.instance.Variable as Global_FreespinVariable).GetFreeSpinEachTurn[curTurn]));
        }

        /// <summary>
        /// 프리스핀 진입 단계입니다.
        /// </summary>
        /// <param name="variable"></param>
        protected virtual void FreeSpinStart(Global_SlotVariable variable) {
            EndAllReelStopProcess();

            //스냅샷 찍음 - 최초일 때의 상황에서만
            if ((variable as Global_FreespinVariable).FreeSpinCounter == 0) {
                //TODO : 스냅샷이 보통 필요 없음
                SaveSnapShot();
            }

            //프리스핀 트리거 카운트 증가
            (Master_SlotGameBase.instance.Variable as Global_FreespinVariable).AddFreeSpinTriggerCount();

            //프리스핀 획득팝업 보여주자.
            StartFreeSpinGainProcess();

            //프리스핀 시작시 초기화해야하는 코드들을 수정합니다.
            FreespinVariableSetting();
        }

        /// <summary>
        /// 프리스핀 시작될 때, 변경해야할 상태값들을 수정합니다.
        /// </summary>
        protected virtual void FreespinVariableSetting() {
            Master_SlotGameBase.instance.Variable.ReserveSkip = false;

            if (Master_SlotGameBase.instance.Variable.AutoSpinCount != 0) {
                //프리스핀 진입시에 버튼 비활성화                
                Master_SlotGameBase.instance.Variable.AutoCountSave = Master_SlotGameBase.instance.Variable.AutoSpinCount;
                Master_SlotGameBase.instance.Variable.AutoSpinCount = 0;
                Master_SlotGameBase.instance.Variable.QuickSpin = false;
                Master_SlotGameBase.instance.Variable.TurboSpin = false;
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateAuto);
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.AllClosePopup);
            }
        }

        /// <summary>
        /// 기본 : 바로 프리스핀 팝업 보여줌
        /// 상황에 따라 기타 연출들과 싱크를 맞춰야 하는 상황이 있기에 함수로 따로 분리.
        /// </summary>
        protected virtual void StartFreeSpinGainProcess() {
            Master_SlotGameBase.instance.Event.CallEvent<eSlotEventType, Action>(eSlotEventType.ShowFreeSpinGained, FreeSpinGainedPopupCloseCallback);
        }

        /// <summary>
        /// 프리스핀 팝업이 종료된 뒤에 진행되는 콜백입니다.
        /// </summary>
        protected virtual void FreeSpinGainedPopupCloseCallback() {
            FreeSpinAddTurn();

            hasWinDesciptionEnd = false;
            hasWinAnimationEnd = false;

            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.FreeSpinGainedPopupClose);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnChangeBottomUI, false);
            OnGameStart();
        }

        /// <summary>
        /// 슬롯마다 프로스핀 AddTurn의 타이밍이 다를 수 있습니다.
        /// 기본적으로는 프리스핀 팝업이 종료될 때 호출해도 문제가 없지만, 이전에 호출해야하는 상황(프리스핀으로 미리 만들어야하는 상황 or 정식 프리스핀 팝업이 아닌 중간에 다른 미니게임 등이 호출되는 경우) 에서는
        /// AddTurn을 하지 않도록 상속받아야할 수 있습니다.
        /// </summary>
        protected virtual void FreeSpinAddTurn() {
            Master_SlotGameBase.instance.Variable.AddTurn();
        }

        /// <summary>
        ///  프리스핀 턴이 끝났을 때 호출됨
        /// </summary>
        protected virtual void OnFreeTurnEnd() {
            StopAllAnimation();
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.FreeSpinEnd);
            StartCoroutine(OnWaitFreeSpinEnd());
        }

        /// <summary>
        /// 배경빼고 바뀌고 난 뒤 일정 시간 뒤에 스핀이 가능하도록 설정합니다.
        /// </summary>
        /// <returns></returns>
        protected virtual IEnumerator OnWaitFreeSpinEnd() {
            yield return new WaitForSeconds(GetFreeSpinEndWaitTime());
            base.OnTurnAnimationEnd();
        }

        /// <summary>
        /// 시간을 설정할 수 있도록 합니다.
        /// </summary>
        /// <returns></returns>
        protected virtual float GetFreeSpinEndWaitTime() {
            return 1;
        }

        /// <summary>
        /// 프리스핀 결과를 보여줄 때 히트 연출을 멈추기 위해 호출됩니다.
        /// TODO : OnChangeCoinValue 나 EndAllReelStopProcess 와 거의 겹치는 로직이라..함께 처리할 수 있으면 더 좋아보입니다.
        /// </summary>
        /// <param name="cb"></param>
        protected virtual void ShowFreeSpinResult(Action cb) {
            if (null != _onEndAllReelRoutine) {
                StopCoroutine(_onEndAllReelRoutine);
            }
        }

        /// <summary>
        /// 히트 결과 애니메이션 재생 부분 (빅윈같은거)
        /// </summary>
        /// <param name="winInfo"></param>
        protected override void OnShowHitResult(SlotWinInfo winInfo) {
            //프리스핀은 여기서 윈영역 누적만 해주고 프리스핀 피쳐 끝난 후 OnFreeTurnEnd 에서 직접 빅윈을 따로 띄워준다.
            if ((Master_SlotGameBase.instance.Variable.CurrentSpinType().HasFlag(eSpinType.FreeSpin) || Master_SlotGameBase.instance.Variable.NextSpinType().HasFlag(eSpinType.FreeSpin))) {
                winInfo.IsAccumulate = true;
            }

            base.OnShowHitResult(winInfo);
        }

        /// <summary>
        /// 특정한 피쳐 애니메이션을 재생해야 한다면 그 조건을 여기서 체크한다.
        /// </summary>
        /// <returns></returns>
        protected override (bool, string) UseFeatureAnimation() {
            if (Master_SlotGameBase.instance.isTumble && Master_SlotGameBase.instance.Variable.IsTumble.Length > Master_SlotGameBase.instance.Variable.CurrentTurn + 1 && Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn + 1]) return (false, null);
            return (3 <= Master_SlotGameBase.instance.Variable.GetSymbolCount(new string[] { "S1" }), "S1");
        }

        /// <summary>
        /// 특정한 피쳐 애니메이션 재생 루틴
        /// </summary>
        /// <returns></returns>
        protected override IEnumerator OnFeatureSymbolHitRoutine() {
            foreach (Graphic_Reel reel in ReelList) {
                reel.StopAllAnimation();
            }

            float rv = 0;
            foreach (Graphic_Reel reel in ReelList) {
                rv = Math.Max(reel.PlayHitSymbolsWithName(PlayDimAnim, "S1"), rv);
            }

            yield return new WaitForSeconds(rv);

            foreach (Graphic_Reel reel in ReelList) {
                reel.PlayNoHit();
            }
        }
    }
}

