using DG.Tweening;
using TEMP.Sound;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Purchasing;

namespace TEMP.Slot.FiveBeastsOfMyth {
    public class Graphic_FiveBeastsOfMythReel : Graphic_MegaWayReel {
        protected override bool CantChangeReelType(eSpinType spinType) {
            return false;
        }

        public override float PlayHitSymbolTumble(bool[] bitArray, Graphic_Reel[] horizontal_reel = null) {
            return base.PlayHitSymbolTumble(bitArray, horizontal_reel);
        }

        /// <summary>
        /// override :: 위로만 통통 팅기는 바운스 연출이라 별도 상속처리됨. 
        /// </summary>
        protected override IEnumerator Tumble_SymbolMovementProcessWithPreMove(int[] tumbledTargetIdx) {
            Object_Symbol[] children = _stopResultSymbolList;

            float tumbleTimer = 0.75f;
            int length = _stopResultSymbolList.Length;

            for (int childIdx = 0; childIdx < children.Length; childIdx++) {
                float epsilon = 0.01f; // 소수점 2자리까지의 오차 범위를 설정

                bool areEqual = Math.Abs(_stopResultSymbolList[childIdx].transform.localPosition.y - (symbolStartPos + CalNextSymbolAddHeight(_stopResultSymbolList[childIdx].transform) * childIdx)) < epsilon;

                int idx = childIdx;

                if (areEqual) {
                    _stopResultSymbolList[idx].transform.DOLocalMove(new Vector3(0, ResultSymbolStopPos(_stopResultSymbolList[idx].transform) + CalNextSymbolAddHeight(_stopResultSymbolList[idx].transform) * idx), 0);
                    continue;
                }

                TumbleBounce(idx);

                //TODO : Cocos의 "Smooth"와 비슷한 Easing을 제작해야된다. 해결방안 : -0.2f값을 추가
                //_stopResultSymbolList[idx].transform.DOLocalMove(new Vector3(0, 0.3f + ResultSymbolStopPos(_stopResultSymbolList[idx].transform) + CalNextSymbolAddHeight(_stopResultSymbolList[idx].transform) * idx), tumbleTimer - SYMBOL_SPREAD_BOUNCE_TIMER).SetEase(Ease.OutExpo).OnComplete(() => {
                //    _stopResultSymbolList[idx].transform.DOLocalMove(new Vector3(0, ResultSymbolStopPos(_stopResultSymbolList[idx].transform) + CalNextSymbolAddHeight(_stopResultSymbolList[idx].transform) * idx), SYMBOL_SPREAD_BOUNCE_TIMER).SetEase(Ease.InOutBounce);
                //});
            }

            //Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFX_NM_TumbleDrop);

            yield return new WaitForSeconds(0.2f);

            // appear 연출 다시 재생.. 텀블시 appear 이 아닌 다른 연출이 필요하면 임의로 재정의 필요
            foreach (int index in tumbledTargetIdx) {
                _resultSymbolList[index].MaskGraphicSymbol().PlayAppear();
            }

            yield return new WaitForSeconds(tumbleTimer - 0.2f);

            // 역할 :: 바운스로 인해서 미세한 포지션값이 벗어난 경우 위치 체크가 곤란하기 때문에, 모든 바운스가 종료된 이후에 위치를 한번 재조정 해준다. 
            for (int idx = 0; idx < _stopResultSymbolList.Length; idx++) {
                _stopResultSymbolList[idx].transform.DOKill();
                _stopResultSymbolList[idx].transform.localPosition = new Vector2(0, ResultSymbolStopPos(_stopResultSymbolList[idx].transform) + CalNextSymbolAddHeight(_stopResultSymbolList[idx].transform) * idx);
            }

        }

        /// <summary>
        /// - 바운스 횟수를 카운트하는 경우는 올라갔다가 내려간 순회를 1회로 칩니다. 
        /// </summary>
        private void TumbleBounce(int idx, float bounceCount = -1, bool up = true) {
            float dropSymbolTime = 0.25f;
            /// 처음
            if (bounceCount == -1) {
                _stopResultSymbolList[idx].transform.DOLocalMove(new Vector3(0, ResultSymbolStopPos(_stopResultSymbolList[idx].transform) + CalNextSymbolAddHeight(_stopResultSymbolList[idx].transform) * idx), dropSymbolTime).SetEase(Ease.InQuad)
                    .OnComplete(() => { TumbleBounce(idx, ++bounceCount, up); });
                return;
            }

            /// 통통 튀는 연출

            float bounceTime = 0.75f - dropSymbolTime; // (최초 심볼이 떨어지는 시간이 감산된 수치)
            float maxBounces = 5;
            float totalCount = 0;
            // 역할 :: 바운스 최대치만큼 바운스가 진행된 경우 바운스를 중단합니다. 
            if (bounceCount >= maxBounces) return;

            for (int i = 1; i <= maxBounces; i++) {
                totalCount += i;
            }
            float currentBounceTime = ((maxBounces - bounceCount) / totalCount * bounceTime) / 2;


            _stopResultSymbolList[idx].transform.DOLocalMove(new Vector3(0, (!up ? 0 : (currentBounceTime * 2)) + ResultSymbolStopPos(_stopResultSymbolList[idx].transform) + CalNextSymbolAddHeight(_stopResultSymbolList[idx].transform) * idx), currentBounceTime).SetEase(up ? Ease.OutCirc : Ease.InBounce)
                .OnComplete(() => { TumbleBounce(idx, up ? ++bounceCount : bounceCount, !up); });
        }





        protected override void ResultSymbolBounce() { }
        protected override void ResultSymoblAfterProcess() {
            if (Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn]) {
                base.ResultSymoblAfterProcess();
                return;
            }

            for (int i = 0; i < transform.childCount; i++) {
                transform.GetChild(i).DOLocalMove(new Vector3(0, symbolStartPos + symbolHeight * (transform.childCount - i - 1)), symbolEndBounceTime)
                    .SetEase(Ease.OutBack)
                    .OnComplete(() => {
                        base.ResultSymoblAfterProcess();
                    });
            }
        }

        protected override void PlayTumbleAppearSymbols(int[] tumbledTargetIdx, List<Object_Symbol> newSymbolArr) {
            List<string> symbolName = new List<string>();

            for (int i = 0; i < newSymbolArr.Count; i++) {
                if (newSymbolArr[i].GetSymbolName() == "S1") {
                    symbolName.Add(newSymbolArr[i].GetSymbolName());
                    break;
                }
            }

            if (Master_SlotGameBase.instance.Variable.CurrentTurnResultSymbolName(ReelIndex()).Contains("W1")) {
                Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.WILD_APPEAR);
                // Wild 심볼에서 타이틀로 빛 올라가는 연출 추가
                for (int i = 0; i < _resultSymbolList.Length; i++) {
                    if (_resultSymbolList[i] != null && _resultSymbolList[i].GetSymbolName() == "W1")
                        Master_SlotGameBase.instance.Event.CallEvent(eFiveBeastsOfMythSlotEventType.MoveFly, _resultSymbolList[i].GetCurrentSymbol().gameObject);
                }
            }

            if (null != symbolName && 0 < symbolName.Count) {
                PlayAppearSound(symbolName);
            }
        }
        protected override float PlayAppearSymbols() {
            if (Master_SlotGameBase.instance.Variable.CurrentTurnResultSymbolName(ReelIndex()).Contains("W1")) {
                Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.WILD_APPEAR);
                // Wild 심볼에서 타이틀로 빛 올라가는 연출 추가
                for (int i = 0; i < _resultSymbolList.Length; i++) {
                    if (_resultSymbolList[i] != null && _resultSymbolList[i].GetSymbolName() == "W1")
                        Master_SlotGameBase.instance.Event.CallEvent(eFiveBeastsOfMythSlotEventType.MoveFly, _resultSymbolList[i].GetCurrentSymbol().gameObject);
                }
            }


            return base.PlayAppearSymbols();
        }
        public override void PlayAppearSound(List<string> symbolName) {
            if (symbolName.Contains("S1")) {
                int Scatter_AppearSound_Count = 0;

                for (int reelIdx = 0; reelIdx < ReelIndex(); reelIdx++) {
                    // 이전 릴에 스캐터심볼이 있다면 체크 ( 스캐터가 나온 갯수에 따라 Appear 사운드 달라짐 )
                    if (Master_SlotGameBase.instance.Variable.CurrentTurnResultSymbolName(reelIdx).Contains("S1")) Scatter_AppearSound_Count += 1;
                }

                if (ReelIndex() > 3 && Scatter_AppearSound_Count == 0) return;
                else if (ReelIndex() > 4 && Scatter_AppearSound_Count <= 1) return;

                switch (Scatter_AppearSound_Count) {
                    case 0:
                        Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.SCATTER_Appear_1);
                        break;
                    case 1:
                        Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.SCATTER_Appear_2);
                        break;
                    case 2:
                        Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.SCATTER_Appear_3);
                        break;
                    case 3:
                        Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.SCATTER_Appear_4);
                        break;
                    case 4:
                        Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.SCATTER_Appear_5);
                        break;
                    case 5:
                        Master_SlotGameBase.instance.Sound.PlaySFX(eFiveBeastsOfMythSound.SCATTER_Appear_6);
                        break;
                }
            }
        }
    }
}
