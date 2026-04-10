using DG.Tweening;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot.HoneyBeeFestival {
    public class Panel_HBFReel : Panel_FreeSpinReel {
        [SerializeField]
        protected Graphic_HBFFixReel FixReel = null;
        protected string[] WildSymbolNameList = { "W2", "W3", "W5" };


        protected List<(int, int)> randomPosition = new List<(int, int)>();

        protected override void Awake() {
            base.Awake();
            Master_SlotGameBase.instance.Event.RegisterEvent(eHBFSlotEventType.BONUS_END, BonusEnd);
        }

        protected override void OnPreBetting() {
            base.OnPreBetting();

            if (Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.FreeSpin && Master_SlotGameBase.instance.Variable.PrevSpinType() == eSpinType.FreeSpin) {
                for (int reelIdx = 0; reelIdx < ReelList.Length; reelIdx++) {
                    for (int rowIdx = 0; rowIdx < Master_SlotGameBase.instance.Status.Height; rowIdx++) {
                        if (WildSymbolNameList.Contains(ReelList[reelIdx].ResultSymbolList[rowIdx].GetSymbolName())) {
                            FixReel.TryFixResultSymbol(ReelList[reelIdx].ResultSymbolList[rowIdx], reelIdx, rowIdx);
                            ReelList[reelIdx].ResultSymbolList[rowIdx].OnPutOnMaskGraphic((Master_SlotGameBase.instance.Variable as HoneyBeeFestivalVariable).PrevTurnResultSymbolName(reelIdx)[rowIdx]);
                        }
                    }
                }
                MoveWildSymbol_Reel_Spining();
            }
        }

        protected override bool IsForceSkipReelStop() {
            if ((Master_SlotGameBase.instance.Variable as HoneyBeeFestivalVariable).sharejackpotchance[Master_SlotGameBase.instance.Variable.CurrentTurn] >= 0)
                return false;
            if ((!(Master_SlotGameBase.instance.Variable.TurboSpin && ((Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.Normal) || (Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.None))) && (Master_SlotGameBase.instance.Variable as HoneyBeeFestivalVariable).GetResultContainsSpecialSymbol(Master_SlotGameBase.instance.Variable.CurrentTurn, "W")))
                return false;
            return base.IsForceSkipReelStop();
        }

        protected override IEnumerator BeforeStopAnimRoutine() {
            SlotWinInfo winInfo = GetTurnTotalWinInfo(false, "");
            HoneyBeeFestivalVariable variable = (Master_SlotGameBase.instance.Variable as HoneyBeeFestivalVariable);

            if (variable.sharejackpotchance[Master_SlotGameBase.instance.Variable.CurrentTurn] >= 0) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.PlayPJackpotPopup);
                yield return new WaitForSeconds(3f);
            }

            if (!(Master_SlotGameBase.instance.Variable.TurboSpin && ((Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.Normal) || (Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.None))))
                yield return NewBeeCharacterAnimRoutine();

            int rowIdx = variable.SymbolString()[variable.CurrentTurn].ToList().FindIndex(x => new string[] { "J0", "J1", "J2" }.Contains(x.ToUpper()));
            // 잭팟 심볼이 나오는 경우 미리 심볼을 만들어 둔 후 릴에 고정시킨다.
            if (rowIdx > -1) {
                Master_SlotGameBase.instance.Event.CallEvent(eHBFSlotEventType.OnMultiCharacterAction);
                rowIdx = rowIdx / 5;
                Object_Symbol symbol = Global_ResourceManager.GetObjectSymbol().GetComponent<Object_Symbol>();
                symbol.OnChangeGraphic(variable.SymbolString()[variable.CurrentTurn][4 + rowIdx * 5].ToUpper(), 0);
                symbol.gameObject.transform.position = new Vector3(ReelList[4].transform.position.x, ReelList[4].symbolHeight * (1 - rowIdx) - 0.213f);
                symbol.gameObject.transform.localScale = new Vector3(0, 0, 0);
                FixReel.TryFixResultSymbol(symbol, 4, rowIdx);
                Graphic_HBFWildSymbol fixedsymbol = (FixReel.GetFixSymbolList()[4][rowIdx] as Graphic_HBFWildSymbol);
                fixedsymbol?.PlayFlyAnim();
                fixedsymbol.gameObject.transform.localPosition = new Vector3(fixedsymbol.gameObject.transform.localPosition.x, ReelList[4].symbolHeight * (1 - rowIdx) - 0.213f);
                fixedsymbol?.gameObject.transform.DOScale(new Vector3(1, 1, 1), 0.25f).SetEase(Ease.OutBack);
                symbol.UnUse();
                yield return new WaitForSeconds(1f);
            }

            yield return StopWildSymbols();

            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnCanSkipSpin);
        }

        protected override void PlayCenterAniSound() {
            Master_SlotGameBase.instance.Event.CallEvent(eHBFSlotEventType.OnPlayCharacterCenterAni);
        }

        /// <summary>
        /// 새로운 벌이 등장할때에대한 전조 애니메이션
        /// </summary>
        /// <returns></returns>
        protected IEnumerator NewBeeCharacterAnimRoutine() {
            var variable = (Master_SlotGameBase.instance.Variable as HoneyBeeFestivalVariable);

            var newSymbolList = variable.GetNewSpecialSymbolList(variable.CurrentTurn, "W");
            // 새로운 벌이 등장했는지 판단하는 변수
            bool isCurrentNewBee = newSymbolList.Count != 0;

            int count_W2, count_W3, count_W5;

            if (variable.CurrentTurn > 0) {
                count_W2 = variable.GetResultContatinsCountSpecialSymbol(variable.CurrentTurn - 1, "W2");
                count_W3 = variable.GetResultContatinsCountSpecialSymbol(variable.CurrentTurn - 1, "W3");
                count_W5 = variable.GetResultContatinsCountSpecialSymbol(variable.CurrentTurn - 1, "W5");
            } else {
                count_W2 = 0;
                count_W3 = 0;
                count_W5 = 0;
            }



            for (int reelIndex = 0; reelIndex < ReelList.Length; reelIndex++) {
                // 해당 릴에 벌이 있는지 확인하는 조건
                if (variable.GetResultContainsSpecialSymbol(variable.CurrentTurn, reelIndex, "W")) {
                    // TODO :: 프리스핀에서는 벌이 어디에 뜨는지 예측해야함. 조건이 하나 추가되서 프리스핀 도중에, 결과적으로 새로 등장하는 와일드를 특정해서 해당 릴에만 연출을 넣어야함.
                    if (isCurrentNewBee) { // 새로운 벌이 있는 경우에만 연출 재생 

                        for (int row = 0; row < variable.resultSpecialSymbols[variable.CurrentTurn][reelIndex].Length; row++) {
                            if (variable.resultSpecialSymbols[variable.CurrentTurn][reelIndex][row] == null)
                                continue;


                            if (variable.resultSpecialSymbols[variable.CurrentTurn][reelIndex][row].Equals("W2")) {
                                if (count_W2 > 0) {
                                    count_W2--;
                                    continue;
                                }
                                Master_SlotGameBase.instance.Event.CallEvent(eHBFSlotEventType.OnMultiCharacterReelAction, reelIndex);
                            } else if (variable.resultSpecialSymbols[variable.CurrentTurn][reelIndex][row].Equals("W3")) {
                                if (count_W3 > 0) {
                                    count_W3--;
                                    continue;
                                }
                                Master_SlotGameBase.instance.Event.CallEvent(eHBFSlotEventType.OnMultiCharacterReelAction, reelIndex);
                            } else if (variable.resultSpecialSymbols[variable.CurrentTurn][reelIndex][row].Equals("W5")) {
                                if (count_W5 > 0) {
                                    count_W5--;
                                    continue;
                                }
                                Master_SlotGameBase.instance.Event.CallEvent(eHBFSlotEventType.OnMultiCharacterReelAction, reelIndex);
                            }
                        }
                    }
                }
            }

            if (isCurrentNewBee) { // 새로운 벌이 있는 경우에만(연출이 진행된 경우에만) 연출 딜레이
                yield return new WaitForSeconds(1f);
                if (!Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature()) // 일반 스핀인 경우에는 연출이 종료후에 스킵이 가능하겠금 호출
                    Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnCanSkipSpin);
            }
        }


        protected override bool CheckBeforeStopAnimation() {
            SlotWinInfo winInfo = GetTurnTotalWinInfo(false, "");
            return Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.FreeSpin ||
                winInfo.BigWinIndex > eBigwinPopupType.None ||
                (!(Master_SlotGameBase.instance.Variable.TurboSpin && ((Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.Normal) || (Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.None))) && (Master_SlotGameBase.instance.Variable as HoneyBeeFestivalVariable).GetResultContainsSpecialSymbol(Master_SlotGameBase.instance.Variable.CurrentTurn, "W"))
                || (Master_SlotGameBase.instance.Variable as HoneyBeeFestivalVariable).sharejackpotchance[Master_SlotGameBase.instance.Variable.CurrentTurn] >= 0;
        }

        protected override bool CheckSpecialFeature() {
            SlotWinInfo winInfo = GetTurnTotalWinInfo(false, "");
            return FixReel.HasFixReel() || winInfo.BigWinIndex > eBigwinPopupType.None ||
                (!(Master_SlotGameBase.instance.Variable.TurboSpin && ((Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.Normal) || (Master_SlotGameBase.instance.Variable.CurrentSpinType() == eSpinType.None))) && (Master_SlotGameBase.instance.Variable as HoneyBeeFestivalVariable).GetResultContainsSpecialSymbol(Master_SlotGameBase.instance.Variable.CurrentTurn, "W"));
        }

        protected override void OnAllSpinEnd(bool isSkip) {
            FixReel.ClearSymbols();
            FixReel.Init();
            base.OnAllSpinEnd(isSkip);
        }

        private void BonusEnd() {
            FreeSpinStart(Master_SlotGameBase.instance.Variable);
        }

        protected override void OnTurnAnimationEnd() {
            checkNextTurn = true;
            HoneyBeeFestivalVariable variable = Master_SlotGameBase.instance.Variable as HoneyBeeFestivalVariable;

            if (0 < variable.GetFreeSpinEachTurn[variable.CurrentTurn]) {
                //이번턴에 프리게임을 획득햇나?
                BonusGameStart();
            } else if (true == variable.IsLastFreeSpin()) {
                //마지막 프리스핀
                Master_SlotGameBase.instance.Event.CallEvent<eSlotEventType, Action>(eSlotEventType.ShowFreeSpinResult, OnFreeTurnEnd);
            } else if (!variable.IsLastTurn() && !variable.IsPrevLastTurn() && variable.BetResult.turn[variable.CurrentTurn + 1].isjackpot) {
                Master_SlotGameBase.instance.Variable.AddTurn();
                Master_SlotGameBase.instance.Event.CallEvent(eHBFSlotEventType.ShowJackpot, variable.jackpottype[variable.CurrentTurn]);
                StartCoroutine(DelayJackpotRoutine());
            } else {
                //일반 게임이거나 아직 안끝났다.
                base.OnTurnAnimationEnd();
            }
        }
        IEnumerator DelayJackpotRoutine() {
            yield return new WaitForSeconds(4f);
            base.OnTurnAnimationEnd();
        }

        /// <summary>
        /// override : 프리스핀 진입 시 획득 팝업이 아닌, 미니게임 시작으로 기본 로직이 다릅니다.
        /// </summary>
        protected override void FreeSpinStart(Global_SlotVariable variable) {
            EndAllReelStopProcess();

            //프리스핀 트리거 카운트 증가
            (Master_SlotGameBase.instance.Variable as HoneyBeeFestivalVariable).AddFreeSpinTriggerCount();

            //프리스핀 시작시 초기화해야하는 코드들을 수정합니다.
            FreespinVariableSetting();

            FreeSpinGainedPopupCloseCallback();
        }

        /// <summary>
        /// 어떤 경우던 다음 스핀 시작할 때는 캐릭터 애니메이션이 초기화되어야 합니다.
        /// </summary>
        protected override void TryTurnStart() {
            Master_SlotGameBase.instance.Event.CallEvent(eHBFSlotEventType.OnInitCharacterAction);
            base.TryTurnStart();
        }

        protected void BonusGameStart() {
            EndAllReelStopProcess();

            //보너스 라운드에 진입합니다.
            Master_SlotGameBase.instance.Event.CallEvent(eHBFSlotEventType.BONUS_START);
        }

        /// <summary>
        /// 해당 릴이 버닝인지 아닌지를 체크합니다.
        /// </summary>
        protected override bool CheckIsBurning(int reelIdx) {
            if (reelIdx == 4) {
                if (Master_SlotGameBase.instance.Variable.GetSymbolReel(0, new string[] { "S1" }) >= 1 && Master_SlotGameBase.instance.Variable.GetSymbolReel(2, new string[] { "S1" }) >= 1) return true;
            }
            return false;
        }
        protected override IEnumerator FeatureHit(bool playSound, string symbolName) {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.AllClosePopup);
            yield return new WaitForSeconds(0.75f);
            if (playSound) PlayFeatureHitSound(symbolName);
            yield return OnFeatureSymbolHitRoutine();
        }
        protected override void PlayFeatureHitSound(string name) {
            if (Master_SlotGameBase.instance.Variable.TurboSpin || isClickSkipBtn) Master_SlotGameBase.instance.Sound.PlaySFX(eHBFSound.Scatter_Turbo_Appear);
            Master_SlotGameBase.instance.Sound.PlaySFX(eHBFSound.Scatter_Hit);
        }

        protected override bool HitAnimationSkipCondition(SlotHitInfo hitinfo, SlotWinInfo winInfo) {
            if (winInfo.HitFeature) return false;

            return base.HitAnimationSkipCondition(hitinfo, winInfo);
        }

        /// <summary>
        /// 프리스핀에서 와일드 심볼이 등장했을 경우, 스핀 시 넘어가지 않고 랜덤한 위치로 이동한다.
        /// </summary>
        private void MoveWildSymbol_Reel_Spining() {
            if (!FixReel.HasFixReel()) return;

            RandomPositionListInit();

            for (int reelIdx = 0; reelIdx < FixReel.GetFixSymbolList().Length; reelIdx++) {
                if (FixReel.GetFixSymbolList()[reelIdx] == null) continue;

                for (int rowIdx = 0; rowIdx < FixReel.GetFixSymbolList()[reelIdx].Length; rowIdx++) {
                    if (FixReel.GetFixSymbolList()[reelIdx][rowIdx] == null) continue;

                    (FixReel.GetFixSymbolList()[reelIdx][rowIdx] as Graphic_HBFWildSymbol).fixPosition = (-10, -10);
                    MoveWildSymbolTween(FixReel.GetFixSymbolList()[reelIdx][rowIdx]);
                }
            }
        }

        /// <summary>
        /// 와일드 심볼이 이동할때 빈칸만을 찾아가기 위해서 사용되는 빈칸 리스트입니다. 해당 리스트를 초기화합니다. 
        /// </summary>
        public void RandomPositionListInit() {
            randomPosition.Clear();

            for (int i = 0; i < Master_SlotGameBase.instance.Status.Width; i++) {
                for (int j = -1; j < 2; j++) {
                    randomPosition.Add((i, j));
                }
            }
        }

        /// <summary>
        /// 무작위 위치 리스트에서 하나의 값을 꺼내다가 사용합니다. 
        /// </summary>
        public (int, int) GetRandomPosition(Graphic_HBFWildSymbol _symbol) {
            int random = UnityEngine.Random.Range(0, randomPosition.Count);
            (int, int) returnValue = randomPosition[random];
            randomPosition.RemoveAt(random);

            if (_symbol.fixPosition != (-10, -10))
                randomPosition.Add(_symbol.fixPosition);
            _symbol.fixPosition = returnValue;

            return returnValue;
        }

        private int[] EaseList = { 1, 2, 3, 4, 6, 7, 9, 10, 11, 14, 26, 27, 27, 27, 28, 32, 33, 34, 35 };
        private const float LastMoveTime = 1f;

        /// <summary>
        /// _targetPosition 있는경우 = 릴이 멈출 때 / 없는경우 = 릴 스핀중
        /// </summary>
        protected void MoveWildSymbolTween(Graphic_Symbol _symbol, Vector3 _targetPosition = new Vector3()) {
            float targetPositionX = 0;
            float targetPositionY = 0;
            (_symbol as Graphic_HBFSymbol).PlayFlyAnim();

            if (_targetPosition == Vector3.zero) {
                (int, int) random = GetRandomPosition(_symbol as Graphic_HBFWildSymbol);
                targetPositionX = ReelList[random.Item1].transform.position.x;
                targetPositionY = ReelList[0].symbolHeight * random.Item2;
                if (targetPositionX == _symbol.transform.position.x || targetPositionY == _symbol.transform.position.y) {
                    MoveWildSymbolTween(_symbol);
                    return;
                }
            } else {
                targetPositionX = _targetPosition.x;
                targetPositionY = _targetPosition.y;
            }

            _symbol.transform.DOMoveX(targetPositionX, _targetPosition == Vector3.zero ? Vector3.Distance(_symbol.transform.localPosition, _targetPosition) / 13.05142f + 1.2f : LastMoveTime);
            _symbol.transform.DOLocalMoveY(targetPositionY, _targetPosition == Vector3.zero ? Vector3.Distance(_symbol.transform.localPosition, _targetPosition) / 13.05142f + 1.2f : LastMoveTime)
            .OnComplete(() => {
                _symbol.transform.position = new Vector3(targetPositionX, _symbol.transform.position.y);
                if (_targetPosition == Vector3.zero) MoveWildSymbolTween(_symbol);
            }).SetEase((Ease)EaseList[UnityEngine.Random.Range(0, EaseList.Length)]);
        }

        protected override string[][] CheckCurrentReel(eSpinType spinType) {
            switch (spinType) {
                case eSpinType.Normal:
                    return base.CheckCurrentReel(spinType);
                case eSpinType.FreeSpin:
                    // 역할 :: 피쳐 구매한 경우에대해 구분하여 buyFreeSymbolList로 변경하는 부분
                    if (Master_SlotGameBase.instance.Variable.GameReel[Master_SlotGameBase.instance.Variable.CurrentTurn].Equals("reelbuyfree")) {
                        return Master_SlotGameBase.instance.Status.BuyFreeSymbolList;
                    } else {
                        if (Master_SlotGameBase.instance.Variable.Antebet && Master_SlotGameBase.instance.Status.AntebetFreeSymbolList != null) return Master_SlotGameBase.instance.Status.AntebetFreeSymbolList;
                        else return Master_SlotGameBase.instance.Status.FreeSymbolList;
                    }
            }

            return Master_SlotGameBase.instance.Status.NormalSymbolList;
        }

        protected IEnumerator StopWildSymbols(Action _endAction = null) {
            // 움직이고있는 Wild심볼이 있는가?
            if (!FixReel.HasFixReel()) {
                if (_endAction != null) _endAction();
                yield break;
            }

            if (FixReel.transform.childCount - 1 != 0)
                yield return new WaitForSeconds(FixReel.transform.childCount < 3 ? FixReel.transform.childCount - 1 : UnityEngine.Random.Range(2, 4));

            List<Graphic_Symbol> tempArrayFixedSymbols = new List<Graphic_Symbol>();
            RandomPositionListInit();

            for (int reelIdx = 0; reelIdx < FixReel.GetFixSymbolList().Length; reelIdx++) {
                if (FixReel.GetFixSymbolList()[reelIdx] == null) continue;

                for (int rowIdx = 0; rowIdx < FixReel.GetFixSymbolList()[reelIdx].Length; rowIdx++) {
                    if (FixReel.GetFixSymbolList()[reelIdx][rowIdx] == null) continue;
                    if (!FixReel.GetFixSymbolList()[reelIdx][rowIdx].symbolName.Contains("W")) continue; // 잭팟심볼은 예외 시킴

                    tempArrayFixedSymbols.Add(FixReel.GetFixSymbolList()[reelIdx][rowIdx]);
                    FixReel.GetFixSymbolList()[reelIdx][rowIdx].transform.DOKill();
                    (FixReel.GetFixSymbolList()[reelIdx][rowIdx] as Graphic_HBFWildSymbol).fixPosition = (-10, -10);
                    (FixReel.GetFixSymbolList()[reelIdx][rowIdx] as Graphic_HBFSymbol).PlayNotFly();
                }
            }

            // 와일드 심볼들을 추려서
            for (int idx = 0; idx < tempArrayFixedSymbols.Count; idx++) {
                bool check = false;
                // 다음 결과에 와일드 심볼들 파악한다
                for (int reelIdx = 0; reelIdx < ReelList.Length; reelIdx++) {
                    if (Master_SlotGameBase.instance.Variable.GetSymbolReel(reelIdx, new string[] { tempArrayFixedSymbols[idx].symbolName }) >= 1) {
                        // 릴 결과값에 와일드 심볼이 있다
                        for (int rowIdx = 0; rowIdx < Master_SlotGameBase.instance.Status.Height; rowIdx++) {
                            // 어떤 row에 있는지 확인
                            if (tempArrayFixedSymbols[idx].symbolName != Master_SlotGameBase.instance.Variable.CurrentTurnResultSymbolName(reelIdx)[rowIdx]) continue;
                            // 만약 같은 배수의 와일드심볼이 먼저 들어갔다면 패스
                            if (!FixReel.Set_FixedTargetSymbolList(tempArrayFixedSymbols[idx], reelIdx, rowIdx)) continue;
                            MoveWildSymbolTween(tempArrayFixedSymbols[idx], new Vector3(ReelList[reelIdx].transform.position.x, ReelList[reelIdx].symbolHeight * (1 - rowIdx) - 0.213f));
                            check = true;
                            break;
                        }
                    }
                    if (check) break;
                }
            }

            yield return new WaitForSeconds(LastMoveTime);

            Graphic_Symbol[][] fixedReel = FixReel.GetTargetFixedList();
            for (int reelIdx = 0; reelIdx < fixedReel.Length; reelIdx++) {
                Graphic_Symbol[] tempArrayPerReelFixedSymbols = new Graphic_Symbol[3]; //릴별 픽스 심볼 데이터 따로 저장

                if (fixedReel[reelIdx] == null) {
                    (ReelList[reelIdx] as Graphic_HBFReel).SetFixedSymboldata(tempArrayPerReelFixedSymbols);
                    continue;
                }

                for (int rowIdx = 0; rowIdx < fixedReel[reelIdx].Length; rowIdx++) {
                    if (fixedReel[reelIdx][rowIdx] == null) continue;
                    tempArrayPerReelFixedSymbols[rowIdx] = fixedReel[reelIdx][rowIdx];
                }

                (ReelList[reelIdx] as Graphic_HBFReel).SetFixedSymboldata(tempArrayPerReelFixedSymbols);
            }

            // 들어왔다는 건 Wild심볼이 있어서.
            Master_SlotGameBase.instance.Sound.PlaySFX(eHBFSound.FREEGAMES_WILD_STOP);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnCanSkipSpin);
            if (_endAction != null) _endAction();
        }
    }
}