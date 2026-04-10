using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static TEMP.Slot.Global_SlotCommonData;
using TEMP.Sound;
using static TEMP.Slot.ThunderOfOlympus.SoundLibrary_ThunderOfOlympus;

namespace TEMP.Slot.ThunderOfOlympus {
    public enum eTaskNameTag {
        None = 0,
        GOOFreeMultiply,
    }

    public class SlotTask {
        public eTaskNameTag TaskNameTag = eTaskNameTag.None;
    }

    public class ApplyMultiply : SlotTask {

        public long MultiplyPrize = 0;

        public ApplyMultiply() {
            TaskNameTag = eTaskNameTag.GOOFreeMultiply;
        }
    }

    public class Panel_ThunderOfOlympusReel : Panel_FreeSpinReel {

        protected Stack<SlotTask> _taskList = new Stack<SlotTask>();

        protected List<Object_Symbol> _multiplySymbolList = new List<Object_Symbol>();

        protected bool _spaceBarSkiping = false;

        protected int _tumbleCrashIdx = 0;

        protected Vector3 _lastAddedPos = Vector3.zero;
        public Vector3 LastAddedPos {
            get { return _lastAddedPos; }
        }

        private static eTaskNameTag _currentTask = eTaskNameTag.None;
        public static eTaskNameTag CurrentTask {
            get { return _currentTask; }
        }

        /// <summary>
        /// task list 가 1개라도 있다면 바로 현재 애니메이션 종료를 해야 한다.
        /// </summary>
        protected override bool ForceNextTurnWhenHitCondition(SlotWinInfo winInfo, bool nextTurnIsEnd, bool waitNextSpin) {
            return nextTurnIsEnd && base.ForceNextTurnWhenHitCondition(winInfo, nextTurnIsEnd, waitNextSpin) && _taskList.Count <= 0;
        }

        /// <summary>
        /// 해당 조건이 추가된 이유 : PB Freespin 상황에서 배율심볼 연출 할 때, OnEndAllReel 에서 해당 조건이 필요한 CheckNextTurn 에서
        /// 바로 forcenextturn 을 조건으로 넘겨야 배율심볼 연출 애니메이션으로 적절히 넘어갈 수 있다. 이게 없으면 당첨금은 있는데 히트애니메이션이 없어서 넘어가질 않는다
        /// </summary>
        protected override bool ForceNextTurnWhenNoHitCondition() {
            return 0 < _taskList.Count;
        }

        /// <summary>
        /// PB 에서는 OnTurnAnimationEnd 시작 전 다음 task 이 있을 시 task 재생 대응 때문에 이렇게 정의.
        /// </summary>
        protected override void OnTurnAnimationEnd() {
            // 아직 태스크 진행중
            if (_currentTask != eTaskNameTag.None) {
                return;
            }

            SlotTask nextTask;
            if (_taskList.Count == 0) {
                nextTask = null;
            } else {
                nextTask = _taskList.Pop();
            }

            // 더 이상 남은 task 없음. 다음 턴으로 진행
            if (null == nextTask) {
                OnTaskAnimationEnd();
                return;
            }

            switch (nextTask.TaskNameTag) {
                case eTaskNameTag.GOOFreeMultiply:
                    OnStartFreeMultiply(nextTask);
                    break;

                default:
                    base.OnTurnAnimationEnd();
                    break;
            }
        }

        private void OnTaskAnimationEnd() {
            ThunderOfOlympusVariable variable = Master_SlotGameBase.instance.Variable as ThunderOfOlympusVariable;

            // 혹시 이게 마지막 텀블이면 상단 당첨액 부분도 가려줘야 함.
            if (variable.IsLastFreeSpin() || variable.IsPrevLastTurn() || variable.IsTumble[variable.CurrentTurn + 1] != true) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnHideMultiflyPanel);
            }

            // 내 다음턴이 텀블이 아니면 리스트를 비워주자
            if (variable.IsPrevLastTurn() || variable.IsTumble[variable.CurrentTurn + 1] != true) {
                _multiplySymbolList = new List<Object_Symbol>();
            }

            // super.OnTurnAnimationEnd 에서 exitgame 이 1 인 조건을 먼저 체크하지 않고 있어서 적절히 프리스핀이 종료되지 않음
            // 그래서 이곳에서 먼저 처리한다.
            if (variable.Exitgame[variable.CurrentTurn] == true && variable.CurrentSpinType() == eSpinType.FreeSpin) {
                checkNextTurn = true;
                Master_SlotGameBase.instance.Event.CallEvent<eSlotEventType, Action>(eSlotEventType.ShowFreeSpinResult, OnFreeTurnEnd);
                return;
            }

            base.OnTurnAnimationEnd();
        }

        /// <summary>
        /// PB 프리스핀 멀티플라이 배율 증가 연출 시작
        /// </summary>
        protected void OnStartFreeMultiply(SlotTask task) {
            if (_currentTask == eTaskNameTag.GOOFreeMultiply) {
                return;
            }

            _currentTask = eTaskNameTag.GOOFreeMultiply;

            StartCoroutine(FreeMultiplyRoutine(task));
        }

        protected IEnumerator FreeMultiplyRoutine(SlotTask task) {
            // 배수심볼 이전에 합계 멀티플라이어부터 증가시킴
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnIncreaseSumMultifly);

            yield return new WaitForSeconds(0.5f);

            for (int idx = 0; idx < _multiplySymbolList.Count; idx++) {
                if (null == _multiplySymbolList[idx]) {
                    continue;
                }

                _multiplySymbolList[idx].MaskGraphicSymbol().PlayHitAnim();

                yield return new WaitForSeconds(0.3f);

                // 배수 연출 이벤트 발생 시도
                Object_Symbol multiSymbol = _multiplySymbolList[idx];
                if (null != multiSymbol) {
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnIncreaseMultifly, (multiSymbol.MaskGraphicSymbol() as Graphic_ThunderOfOlympusSymbol).MultiAmount, (multiSymbol.MaskGraphicSymbol() as Graphic_ThunderOfOlympusMultiply).GetMulPos());
                }

                yield return new WaitForSeconds(0.5f);
            }

            yield return new WaitForSeconds(0.5f);

            // 윈인포 먼저 제작
            int currentTurn = Master_SlotGameBase.instance.Variable.CurrentTurn;
            long prize = (task as ApplyMultiply).MultiplyPrize;
            SlotWinInfo bigwin = SlotWinInfo.CalculateWinInfo(Master_SlotGameBase.instance.Variable.GetTotalBet(), prize, false, "B1", currentTurn);
            bigwin.IsAccumulate = true;

            // 상단 당첨금 연출 패널에서 merge 해주는거 약간 대기.
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnMergeMultiflyPanel, prize);

            // 빅윈 및 윈영역 누적은 여기가 아닌 OnMergeMultiflyPanel 를 타고 들어간 Panel_PBIngame 에서 만들어줌!!!!
            // 왜냐면 누적정보를 거기서 들고있기 때문
        }

        /// <summary>
        /// PB task 대응 필요한 부분 추가
        /// </summary>
        protected override IEnumerator OnEndAllReel() {
            ThunderOfOlympusVariable variable = Master_SlotGameBase.instance.Variable as ThunderOfOlympusVariable;

            // 프리스핀 배율 연출 조건
            if (variable.MulPrizeList[variable.CurrentTurn] != 0) {
                long mulPrize = variable.TurnTotalHit[variable.CurrentTurn].Prize;
                ApplyMultiply task = new ApplyMultiply();
                task.MultiplyPrize = mulPrize;
                _taskList.Push(task);
            }

            yield return base.OnEndAllReel();
        }

        protected override IEnumerator CheckBigwinAndNexTurn(SlotWinInfo info) {
            switch (_currentTask) {
                case eTaskNameTag.GOOFreeMultiply:
                    // 빅윈 팝업 사라지는 시간
                    yield return new WaitForSeconds(info.BigWinIndex > 0 ? 3f : 1f);
                    _currentTask = eTaskNameTag.None;
                    OnTurnAnimationEnd();
                    yield break;

                default:
                    if (info.BigWinIndex > 0) {
                        yield return new WaitForSeconds(GetBigWinEndAnimationTime());
                    } else if (isClickSkipBtn) {
                        //bool isPass = true;

                        //if (Master_SlotGameBase.instance.Variable.TotalTurnCount > 1) isPass = false;
                        //else if (Master_SlotGameBase.instance.Variable.RemainAutoSpinCount() && info.Prize == 0 && !Master_SlotGameBase.instance.Variable.TurboSpin) isPass = false;
                        //if (!isPass) yield return new WaitForSeconds(0.5f);
                    }
                    //if (!isClickSkipBtn && info.Prize > 0)
                    //    yield return new WaitForSeconds(1f);
                    CheckNextTurn(IsNoWaitHitAnimation(info) ? eCheckNextTurnType.ForceNextTurn : eCheckNextTurnType.WinDescriptionEnd);
                    break;
            }
        }


        /// <summary>
        /// 다른 조건들에다가 텀블 마지막 턴일때의 조건도 추가해야 함
        /// 왜냐면 텀블 히트 후 마지막 턴 일때, 실제 당첨된 애는 없어서 히트 연출은 없지만 인자로 들어오는 info 에 prize 가 0이 아니기 때문임
        /// </summary>
        protected override bool IsNoWaitHitAnimation(SlotWinInfo info) {
            return base.IsNoWaitHitAnimation(info) || (Master_SlotGameBase.instance.Variable as ThunderOfOlympusVariable).IsPrevLastTurn();
        }

        /// <summary>
        /// 텀블을 포함하고 있기 때문에, 프리스핀 시작 조건을 텀블의 마지막 턴으로 잡아야 진행에 문제가 없다!
        /// </summary>
        protected override bool IsFreeSpinStart() {
            ThunderOfOlympusVariable variable = Master_SlotGameBase.instance.Variable as ThunderOfOlympusVariable;
            return (!variable.IsPrevLastTurn() && variable.IsTumble[variable.CurrentTurn + 1] != true && 0 < variable.GetFreeSpinEachTurn[variable.GetTumbleBaseTurn(variable.CurrentTurn)]);
        }

        /// <summary>
        /// 특정한 피쳐 애니메이션을 재생해야 한다면 그 조건을 여기서 체크한다.
        /// </summary>
        protected override (bool, string) UseFeatureAnimation() {
            ThunderOfOlympusVariable variable = Master_SlotGameBase.instance.Variable as ThunderOfOlympusVariable;

            if (!variable.IsPrevLastTurn() && variable.IsTumble[variable.CurrentTurn + 1] == true) {
                return (false, null);
            }

            // 만약 지금 배수연출이 나와야 한다면 스캐터 당첨이 되었어도 스캐터연출을 바로 보여주지 않는다
            // 배수연출 끝나고 스캐터 연출 그 이후에 보여준다.
            if (variable.MulPrizeList[variable.CurrentTurn] != 0) {
                return (false, null);
            }

            return (0 < variable.GetFreeSpinEachTurn[variable.GetTumbleBaseTurn(variable.CurrentTurn)], "S1");
        }

        /// <summary>
        ///  PB 프리스핀 전환 연출
        /// </summary>
        protected override void StartFreeSpinGainProcess() {
            StartCoroutine(PBFreeSpinGainRoutine());
        }

        protected IEnumerator PBFreeSpinGainRoutine() {
            if ((Master_ThunderOfOlympus.instance.Variable as Global_FreespinVariable).FreeSpinCounter != 0)
                yield return new WaitForSeconds(1f);
            Master_SlotGameBase.instance.Event.CallEvent<eSlotEventType, Action>(eSlotEventType.ShowFreeSpinGained, FreeSpinGainedPopupCloseCallback);
        }

        protected override void FreeSpinGainedPopupCloseCallback() {
            Master_SlotGameBase.instance.Sound.PlayBGM(eSlot_Sound.BGM_FreeGames);
            base.FreeSpinGainedPopupCloseCallback();
        }

        /// <summary>
        /// PB 프리스핀 턴이 끝났을 때 전환 연출
        /// </summary>
        protected override void OnFreeTurnEnd() {
            Master_SlotGameBase.instance.Sound.PlayBGM(eSlot_Sound.BGM_Normal);
            base.OnFreeTurnEnd();
        }

        /// <summary>
        /// PB 에서는 mulprize 가 존재하는 턴에서는 당첨된 prize 를 애니메이션 종료 이후 배수 심볼 연출 부분에서 따로 보여줘야 한다
        /// 따라서 이 함수의 콜백은 mulprize 가 존재할 경우 prize 를 0 으로 내려서 보내줘야 한다!
        /// </summary>
        protected override SlotWinInfo GetTurnTotalWinInfo(bool hasFeature, string hitFeatureSymbolName) {
            ThunderOfOlympusVariable variable = Master_SlotGameBase.instance.Variable as ThunderOfOlympusVariable;
            if (variable.MulPrizeList[variable.CurrentTurn] != 0) {
                return SlotWinInfo.CalculateWinInfo(Master_SlotGameBase.instance.Variable.GetTotalBet(), 0, hasFeature, hitFeatureSymbolName, variable.CurrentTurn);
            }

            bool isTumble = !variable.IsPrevLastTurn() && variable.IsTumble[variable.CurrentTurn + 1];

            // true == Global_Common.HasFlag(Master_Slot.Variable.NextSpinType, eSpinType.FreeSpin) 이라는 조건을 넣는 이유는,
            // super.OnShowHitResult 에서 위 조건일 때 wininfo 누적 플래그를 강제적으로 켜주기 때문임
            if (true == isTumble || variable.CurrentSpinType() == eSpinType.FreeSpin || variable.NextSpinType().HasFlag(eSpinType.FreeSpin)) {
                // 텀블 중이고, freespin 중일때는 일반적인 wininfo 반환
                return SlotWinInfo.CalculateWinInfo(variable.GetTotalBet(), variable.TurnTotalHit[variable.CurrentTurn].Prize, hasFeature, hitFeatureSymbolName, variable.CurrentTurn);

            } else {
                // 일반 상태에서 텀블이 아닐때는, 이 턴에서 획득한 totalprize 를 보내줘야함..
                int currentTurn = variable.CurrentTurn;
                long totalPrize = 0;

                for (int turnIdx = variable.GetTumbleBaseTurn(currentTurn); turnIdx <= currentTurn; turnIdx++) {
                    totalPrize = totalPrize + variable.TurnTotalHit[turnIdx].Prize;
                }

                return SlotWinInfo.CalculateWinInfo(variable.GetTotalBet(), totalPrize, hasFeature, hitFeatureSymbolName, currentTurn);
            }
        }

        /// <summary>
        /// PB 에서 mulprize 존재 시 show result 를 맘대로 하면 안된다.
        /// 거기에 freespin 상태이고 win prize 가 존재하고, mulprize 가 없을 경우 상단 당첨금 연출부를 보여줘야 한다.
        /// 그리고 현재턴이 tumble 이라면 누적 플래그를 올려줘서 넘기자.
        /// </summary>
        protected override void OnShowHitResult(SlotWinInfo winInfo) {
            ThunderOfOlympusVariable variable = Master_SlotGameBase.instance.Variable as ThunderOfOlympusVariable;
            bool isTumble = Master_SlotGameBase.instance.isTumble && Master_SlotGameBase.instance.Variable.IsTumble.Length > 0 && !Master_SlotGameBase.instance.Variable.IsPrevLastTurn() && Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn + 1];


            decimal mulprize = variable.MulPrizeList[variable.CurrentTurn];
            if (0 < mulprize) {
                return;
            }

            if (0 < winInfo.Prize && isTumble) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnIncreaseFreespinWinMoney, winInfo.Prize, winInfo.HitFeatureSymbolName);

                // 이 시점에 텀블레코드 추가 필요
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnAddTumbleRecord);
            }

            // 마지막 턴이 아닐때만 누적 플래그를 세워줘야 함
            // 그렇지 않으면 GetTurnTotalWinInfo 에서 윈인포를 줄 때 텀블턴이 끝나는 경우 총합해서 내려주는데 그것까지 중복해서 집계할 수 있기 때문
            if (variable.IsTumble[variable.CurrentTurn] && false == variable.IsPrevLastTurn()) {
                winInfo.IsAccumulate = true;
            }

            if (variable.IsTumble[variable.CurrentTurn] && variable.IsPrevLastTurn() && winInfo.BigWinIndex == 0) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnWinDesciptionEnd, winInfo);
                //return;
            }

            base.OnShowHitResult(winInfo);
        }

        /// <summary>
        /// PB의 spread bounce 에서는 릴 한개라도 이미 bounce 에 돌입한 상태라면, skip 시 심볼을 바로 보여줘야 함.
        /// 그렇지 않다면 서서히 내려줘야 한다.
        /// </summary>
        protected override void OnSkipAllSpinReel() {
            // 이미 continuously 스킵이 되고 있었다면 다른 스킵을 발생시키지 않는다.
            //bool isContinuously = false;

            //for (int reelIdx = 0; reelIdx < Master_SlotGameBase.instance.Status.Width; reelIdx++) {
            //    if ((ReelList[reelIdx] as Graphic_ThunderOfOlympusReel).SpreadBounceStatus == eSpreadBounceStatus.SkipContinuously) {
            //        isContinuously = true;
            //        break;
            //    }
            //}

            //if (true == isContinuously) {
            //    return;
            //}

            bool isBouncing = false;

            for (int reelIdx = 0; reelIdx < Master_SlotGameBase.instance.Status.Width; reelIdx++) {
                if ((ReelList[reelIdx] as Graphic_ThunderOfOlympusReel).SpreadBounceStatus != eSpreadBounceStatus.None) {
                    isBouncing = true;
                    break;
                }
            }

            for (int reelIdx = 0; reelIdx < Master_SlotGameBase.instance.Status.Width; reelIdx++) {
                ReelList[reelIdx].OnClickSkip();

                if (true == isBouncing) {
                    (ReelList[reelIdx] as Graphic_ThunderOfOlympusReel).OnSkipBounceImmediately();
                } else {
                    (ReelList[reelIdx] as Graphic_ThunderOfOlympusReel).OnSkipContinuously();
                }
            }

            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnNextReelStop, isClickSkipBtn);
        }

        /// <summary>
        /// 여기에서 텀블 시작시 당첨금 금액이 나오는 연출을 재생한다.
        /// GOO 에서는 스캐터 당첨시 금액 연출이 나오면 안됨!!!
        /// </summary>
        protected override void OnStartHitAnimation(SlotHitInfo hitinfo, bool isFirstHitRoutine, SlotWinInfo winInfo) { }

        /// <summary>
        /// PB 에서는 배수 연출이 나오는 시점엔 어떠한 히트도 나오면 안된다! 애초에 히트가 나오는 경우 자체가 이상한 경우임
        /// 단 한가지 경우는 스캐터 심볼 리트리거 당첨되었을때 인데, 해당 경우는 배수연출 나온 다음에 임의로 따로 재생해주기 때문에 고려하지 않는다.
        /// </summary>
        /// <param name="hitinfo"></param>
        /// <param name="winInfo"></param>
        /// <returns></returns>
        protected override bool HitAnimationSkipCondition(SlotHitInfo hitinfo, SlotWinInfo winInfo) {
            return base.HitAnimationSkipCondition(hitinfo, winInfo) || (Master_SlotGameBase.instance.Variable as ThunderOfOlympusVariable).MulPrizeList[Master_SlotGameBase.instance.Variable.CurrentTurn] != 0;
        }

        protected override void HitAnimationSkipProcess(SlotHitInfo hitinfo, SlotWinInfo winInfo, bool isFirstHitRoutine) {
            if ((Master_SlotGameBase.instance.Variable as ThunderOfOlympusVariable).MulPrizeList[Master_SlotGameBase.instance.Variable.CurrentTurn] != 0) {
                return;
            }

            base.HitAnimationSkipProcess(hitinfo, winInfo, isFirstHitRoutine);
        }

        /// <summary>
        /// PB 에서는 텀블 드랍 사운드를 각 릴에서 따로따로 재생해준다.
        /// 따라서 이 함수를 빈 상태로 놔둔다
        /// </summary>
        protected override IEnumerator PlayTumbleDropSound(float delay) {
            Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFX_NM_TumbleDrop);
            yield break;
        }


        /// <summary>
        /// PB 에서는 이곳으로 stop reel 이 불리는 경우 (터보, 빠른 스핀일 경우) 에는 강제적으로 일정 시간을 기다려야 연출이 적절하다.
        /// 이곳이 아닌 stop reel 이 불리는 경우 (마우스 클릭으로 스킵) 에는 관여하지 않는다.
        /// </summary>
        protected override IEnumerator StopReelRoutine() {
            if (Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn]) {
                yield return new WaitForSeconds(startBounceTime * ReelList.Length);
            } else {
                yield return new WaitForSeconds(Master_SlotGameBase.instance.Variable.IsForceSkip() ? 0.25f : 0.75f);
            }

            OnStopAllSpinReel();
        }

        public void OnMultiplySymbolAppear(Object_Symbol target) {
            if (true == _multiplySymbolList.Contains(target)) {
                return;
            }

            // 새로운 multiply 심볼을 획득한다면 일단 발생시켜줌
            //Master_SlotGameBase.instance.Event.CallEvent(eThunderOfOlympusSlotEventType.OnTryZeusAction);

            (target.MaskGraphicSymbol() as Graphic_ThunderOfOlympusMultiply)?.PlayMultiplyAppear();

            _multiplySymbolList.Add(target);
        }


        protected override void OnClickStopBtn() {
            if (true == WaitSkipTerm) {
                return;
            }

            if (Master_SlotGameBase.instance.Variable.IsCurrentTumble()) {
                return;
            }

            isClickSkipBtn = true;

            if (true == Master_SlotGameBase.instance.Variable.SpacebarDown) {
                if (false == _spaceBarSkiping) {
                    _spaceBarSkiping = true;
                    StartCoroutine(SpacebarSkipRoutine());
                }
            } else {
                //스핀중인 코루틴들을 전부 꺼주자. 스킵의 경우 독불장군처럼 바로 멈춰줘야 합니다.
                if (_stopReelRoutine != null)
                    StopCoroutine(_stopReelRoutine);
                if (_stopSpinReelRoutine != null)
                    StopCoroutine(_stopSpinReelRoutine);
                if (spinRoutine != null)
                    StopCoroutine(spinRoutine);
                StartCoroutine(WaitSkipCoolTime());
                OnSkipAllSpinReel();
            }
        }

        protected IEnumerator SpacebarSkipRoutine() {
            WaitSkipTerm = true;

            //스핀중인 코루틴들을 전부 꺼주자. 스킵의 경우 독불장군처럼 바로 멈춰줘야 합니다.
            if (_stopReelRoutine != null)
                StopCoroutine(_stopReelRoutine);
            if (_stopSpinReelRoutine != null)
                StopCoroutine(_stopSpinReelRoutine);
            if (spinRoutine != null)
                StopCoroutine(spinRoutine);
            StartCoroutine(WaitSkipCoolTime());

            yield return new WaitForSeconds(1.4f);

            _spaceBarSkiping = false;
            WaitSkipTerm = false;
            OnSkipAllSpinReel();
        }

        protected override IEnumerator WaitSkipCoolTime() {
            WaitSkipTerm = true;

            if (true == Master_SlotGameBase.instance.Variable.SpacebarDown) {
                yield return new WaitForSeconds(1);
            } else {
                yield return new WaitForSeconds(Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature() ? 0.4f : 0.2f);
            }

            WaitSkipTerm = false;
        }

        /// <summary>
        /// GOO 에서는 따로 대응을 하였기 때문에 무조건 false 리턴
        /// </summary>
        protected override bool ExitGameConditionWhenTumble() {
            return false;
        }

        /// <summary>
        /// GOO 에서는 turn 시작시 현재턴이 텀블이 아니라면 tumble record 를 청소해줘야 한다.
        /// </summary>
        protected override void TryTurnStart() {

            ThunderOfOlympusVariable variable = Master_SlotGameBase.instance.Variable as ThunderOfOlympusVariable;

            if (variable.IsTumble[variable.CurrentTurn] != true) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClearTumbleRecord);
            }

            Master_SlotGameBase.instance.Event.CallEvent(eThunderOfOlympusSlotEventType.OnInitZeusAction);

            base.TryTurnStart();
        }

        protected override void PlayTotalHitSound(SlotHitInfo hitinfo, bool isFirstHitRoutine = false) {
            if (false == isFirstHitRoutine) {
                return;
            }
            StartCoroutine(PlaySymbolHitSound());
        }
        protected IEnumerator PlaySymbolHitSound() {
            Master_SlotGameBase.instance.Sound.PlaySFX(GOO_Sound.SymbolHit);

            yield return new WaitForSeconds(1f);

            Master_SlotGameBase.instance.Sound.PlaySFX(((_tumbleCrashIdx++) % 2) == 1 ? GOO_Sound.TUMBLE_HIT_1 : GOO_Sound.TUMBLE_HIT_2);
        }

        protected override void PlayFeatureHitSound(string name) {
            Master_SlotGameBase.instance.Sound.PlaySFX(GOO_Sound.SCATTER_HIT);
        }
    }
}