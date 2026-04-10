using DG.Tweening;
using TEMP.Sound;
using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using Spine.Unity;
using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot.FiveBeastsOfMyth {
    public class Panel_FiveBeastsOfMythReel : Panel_MegaWayReel {
        [SerializeField]
        private GameObject[] moon_Wild_Multiply;

        [SerializeField]
        private TMP_Text[] FreeSpinCountLabel;

        [SerializeField]
        private Sprite[] topSprite;

        [SerializeField]
        private Sprite[] bottomSprite;

        private bool isCenterAniPlaying = false;
        protected override void Awake() {
            base.Awake();

            Master_SlotGameBase.instance.Event.RegisterEvent(eFiveBeastsOfMythSlotEventType.FreeGameStart, OnFreeGameStart);
        }

        private void OnFreeGameStart() {
            OnGameStart();
        }

        protected override void OnGameStart() {
            base.OnGameStart();
            FreeSpinCount();
        }

        protected override IEnumerator OnPrehitRoutine() {
            if ((Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth).CheckResultSymbolIncludeWild()) {
                // 결과 심볼에 Wild심볼이 존재한다.


                // 타이틀 쪽으로 와일드 심볼에서 뭔가 날라가는 연출 추가하기.


                foreach (var mWildMul in moon_Wild_Multiply) {
                    GameObject wildObj = mWildMul.transform.GetChild(GetWildIndex((Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth).wildmul[Master_SlotGameBase.instance.Variable.CurrentTurn])).gameObject;
                    wildObj.SetActive(true);
                    mWildMul.GetComponent<CanvasGroup>().alpha = 0;
                    mWildMul.GetComponent<CanvasGroup>().DOFade(1, 0.25f);
                    mWildMul.GetComponent<CanvasGroup>().DOFade(0, 0.25f)
                           .SetDelay(1.5f).OnComplete(() => {
                               wildObj.SetActive(false);
                           });
                }

                Master_SlotGameBase.instance.Event.CallEvent(eFiveBeastsOfMythSlotEventType.ShowMultipleEffect);
                Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.WILD_Random_Multipier);
            }

            yield break;
        }
        protected override void PlayCenterAniSound() {
            Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.CENTERANI);
        }

        private int GetWildIndex(int wildmul) {
            int temp = 0;

            switch (wildmul) {
                case 1:
                    temp = 0;
                    break;
                case 2:
                    temp = 1;
                    break;
                case 3:
                    temp = 2;
                    break;
                case 5:
                    temp = 3;
                    break;
                case 8:
                    temp = 4;
                    break;
                case 10:
                    temp = 5;
                    break;
                case 15:
                    temp = 6;
                    break;
                case 30:
                    temp = 7;
                    break;
                case 40:
                    temp = 8;
                    break;
            }

            return temp;
        }

        protected override void OnShowHitResult(Global_SlotCommonData.SlotWinInfo winInfo) {
            winInfo.IsAccumulate = true;

            if ((winInfo.BigWinIndex == eBigwinPopupType.None) || winInfo.HitFeature || Master_SlotGameBase.instance.Variable.Exitgame[Master_SlotGameBase.instance.Variable.CurrentTurn]) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowWinArea, winInfo);
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnWinDesciptionEnd, winInfo);

            } else if (Master_SlotGameBase.instance.Variable.CurrentSpinType() != eSpinType.FreeSpin) {
                winInfo.IsAccumulate = false;
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowWinArea, winInfo);
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnWinDesciptionEnd, winInfo);

                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateDescription);
            }

            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowBigWinPopupAndWinArea, winInfo);
        }

        protected override void PlayTotalHitSound(Global_SlotCommonData.SlotHitInfo hitinfo, bool isFirstHitRoutine = false) {
            if (!isFirstHitRoutine) return;
            if (hitinfo.HitSymbols.Contains("p1")) Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.P1_Hit);
            if (!hitinfo.HitSymbols.Contains("p1") && (Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth).CheckResultSymbolIncludeWild()) Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.WILD_HIT);
            if (hitinfo.HitSymbols.Contains("p2")) Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.P2_Hit);
            if (hitinfo.HitSymbols.Contains("s1")) Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.SCATTER_HIT);
        }

        protected override bool ForceNextTurnWhenHitCondition(Global_SlotCommonData.SlotWinInfo winInfo, bool nextTurnIsEnd, bool waitNextSpin) {
            // 스캐터 심볼 히트 시 당첨금 상승이 전부 끝나야 다음턴으로 넘어가도록 한다.
            if (Master_SlotGameBase.instance.Variable.TurnTotalHit[Master_SlotGameBase.instance.Variable.CurrentTurn].HitSymbols.Contains("s1")) return false;

            return base.ForceNextTurnWhenHitCondition(winInfo, nextTurnIsEnd, waitNextSpin);
        }

        /// <summary>
        /// 5라이온스메가웨이에서는 선택지 팝업에서 Turn을 관리하기 때문에 Turn을 증가시키지 않습니다.
        /// </summary>
        protected override void FreeSpinAddTurn() { }

        int tumbleSoundNumber = 0;

        protected override void PlayTumbleSound() {
            // 0부터 9까지 순차적으로 재생
            Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.Symbol_Hit_1 + tumbleSoundNumber++);
            if (tumbleSoundNumber > 9) tumbleSoundNumber = 0;
        }

        protected override float TumbleDropSoundDelay() {
            SlotVariableFiveBeastsOfMyth variable = Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth;
            if (!variable.IsLastTurn() && variable.IsTumble[variable.CurrentTurn + 1] && variable.TurnTotalHit[variable.CurrentTurn + 1].Prize >= variable.GetTotalBet() * Global_SlotCommonData.SlotWinInfo._bigWinThreshold[0])
                return 4.7f;
            return 1f;
        }
        /// <summary>
        /// 라이온즈메가웨이에서는 히트가 모두 끝나고 빅윈이 터지기 때문에 빅윈 연출 전 심볼히트처리를 하지 않습니다.
        /// </summary>
        protected override IEnumerator PlayBigwinHit(Global_SlotCommonData.SlotWinInfo winInfo) {
            yield break;
        }

        protected override Global_SlotCommonData.SlotWinInfo GetTurnTotalWinInfo(bool hasFeature, string hitFeatureSymbolName) {
            SlotVariableFiveBeastsOfMyth variable = Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth;
            int currentTurn = Master_SlotGameBase.instance.Variable.CurrentTurn;

            if (variable.IsTumble[currentTurn] && variable.TurnTotalHit[currentTurn].Prize == 0) {
                long TumbleAmountPrize = 0;
                for (int turnIdx = currentTurn - 1; turnIdx >= 0; turnIdx--) {
                    //if (variable.TurnTotalHit[turnIdx] == null) break; // <- 여기 이슈인듯.

                    if (variable.TurnTotalHit[turnIdx].Prize == 0 || (variable.CurrentSpinType() == eSpinType.FreeSpin && turnIdx == 0)) break;
                    TumbleAmountPrize += variable.TurnTotalHit[turnIdx].Prize;
                }

                // 텀블했을 때 빅윈의 최소 조건이 만족되면 텀블 전 첫 히트부터 텀블이 끝난 턴까지의 금액 합산해서 빅윈금액으로 표시
                if (TumbleAmountPrize >= variable.GetTotalBet() * Global_SlotCommonData.SlotWinInfo._bigWinThreshold[0]) return Global_SlotCommonData.SlotWinInfo.CalculateWinInfo(variable.GetTotalBet(), TumbleAmountPrize, hasFeature, hitFeatureSymbolName, currentTurn);
            }

            return Global_SlotCommonData.SlotWinInfo.CalculateWinInfo(variable.GetTotalBet(), variable.TurnTotalHit[currentTurn].Prize, hasFeature, hitFeatureSymbolName, currentTurn);
        }


        protected override bool ForceNextTurnWhenNoHitCondition() {
            return true;
        }

        protected override void OnTurnAnimationEnd() {
            checkNextTurn = true;

            hasWinDesciptionEnd = false;
            hasWinAnimationEnd = false;

            var variable = Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth;

            if (variable.CurrentTurn + 1 != variable.TotalTurnCount && variable.BetResult.turn[variable.CurrentTurn + 1].isjackpot) {
                // 마그넷 잭팟
                StartCoroutine(RoutineProgressive());
            } else if (variable.TurnTotalHit[variable.CurrentTurn].HitSymbols.Contains("s1") && variable.CurrentSpinType() == eSpinType.Normal) {
                StopCoroutine(_onEndAllReelRoutine);

                foreach (var reel in ReelList) {
                    reel.StopAllAnimation();
                }

                OnPreJoinFreeSpin();
            } else if (variable.TurnTotalHit[variable.CurrentTurn].HitSymbols.Contains("s1") && variable.CurrentSpinType() == eSpinType.FreeSpin) {
                // 프리스핀 횟수 추가
                Master_SlotGameBase.instance.Event.CallEvent<eFiveBeastsOfMythSlotEventType, Action>(eFiveBeastsOfMythSlotEventType.Remain_FreeGames, () => {
                    Master_SlotGameBase.instance.Variable.AddTurn();
                    FreeSpinCount();
                    OnGameStart();
                });
            } else {
                base.OnTurnAnimationEnd();
                if (variable.CurrentSpinType() == eSpinType.FreeSpin) FreeSpinCount();
            }
        }
        private void OnPreJoinFreeSpin() {
            if (Master_SlotGameBase.instance.Variable.AutoSpinCount != 0) {
                //프리스핀 진입시에 버튼 비활성화
                Master_SlotGameBase.instance.Variable.AutoCountSave = Master_SlotGameBase.instance.Variable.AutoSpinCount;
                Master_SlotGameBase.instance.Variable.AutoSpinCount = 0;
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateAuto);
            }
            Master_SlotGameBase.instance.Event.CallEvent<eFiveBeastsOfMythSlotEventType, Action>(eFiveBeastsOfMythSlotEventType.Select_FreeGame_in, () => {
                FreeSpinCount();
                Master_SlotGameBase.instance.Variable.AddTurn();

                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnChangeSpinType, eSpinType.FreeSpin);
                Master_SlotGameBase.instance.Event.CallEvent(eFiveBeastsOfMythSlotEventType.FreeGameStart);
            });
        }
        protected IEnumerator RoutineProgressive() {
            var variable = Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth;

            yield return new WaitForSeconds(1f);
            Master_SlotGameBase.instance.Event.CallEvent(eFiveBeastsOfMythSlotEventType.PlayTitleLight);
            yield return new WaitForSeconds(2f);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.PlayPJackpotPopup);
            yield return new WaitForSeconds(3f);
            variable.AddTurn();
            Master_SlotGameBase.instance.Event.CallEvent<eFiveBeastsOfMythSlotEventType, Action>(eFiveBeastsOfMythSlotEventType.ShowProgressiveJackpotMiniGame, () => {
                if ((!variable.CurrentSpinTypeIsFeature() && variable.NextSpinType() == eSpinType.FreeSpin) || (variable.TurnTotalHit[variable.CurrentTurn].HitSymbols.Contains("s1") && variable.CurrentSpinType() == eSpinType.Normal)) {
                    variable.SpinTypeEachTurn[variable.CurrentTurn] = eSpinType.FreeSpin;
                    OnPreJoinFreeSpin();
                } else
                    OnTurnAnimationEnd();
            });
        }

        protected override void PlayFeatureHitSound(string name) {
            Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.SCATTER_HIT);
        }

        protected override string[][] CheckCurrentReel(eSpinType spinType) {
            switch (spinType) {
                case eSpinType.Normal:
                    return base.CheckCurrentReel(spinType);
                case eSpinType.FreeSpin:
                    return (Master_SlotGameBase.instance.Status as SlotStatusFiveBeastsOfMyth).GetReelList(Master_SlotGameBase.instance.Variable.GameReel[Master_SlotGameBase.instance.Variable.CurrentTurn]);
            }
            return Master_SlotGameBase.instance.Status.NormalSymbolList;
        }

        protected void FreeSpinCount() {
            if (!Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature()) return;

            var variable = Master_SlotGameBase.instance.Variable as SlotVariableFiveBeastsOfMyth;

            var total = variable.AccumulateGetFreeSpin(variable.CurrentTurn);
            //리트리거 상황에서 호출을 막기 위함인듯, 근데 일반 히트도 막아버리는디?
            if (variable.FreeSpinTriggerCount != 0 && variable.TurnTotalHit[variable.CurrentTurn].HitSymbols.Contains("s1")) {
                total = variable.AccumulateGetFreeSpin(variable.CurrentTurn - 1);
            }

            var current = variable.FreeSpinCounter;

            foreach (var fSpinCountLabel in FreeSpinCountLabel) {
                fSpinCountLabel.text = total - current <= 0 ? "0" : (total - current).ToString();
            }
        }
        protected override void OnChangeReel(eSpinType spinType) {
            base.OnChangeReel(spinType);

            if (spinType != eSpinType.FreeSpin) {
                foreach (var fSpinCountLabel in FreeSpinCountLabel) {
                    fSpinCountLabel.text = "";
                }
            }
        }
    }
}