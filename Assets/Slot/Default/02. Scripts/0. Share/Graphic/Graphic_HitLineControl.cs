using TEMP.Slot;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TEMP.Slot {
    public class Graphic_HitLineControl : MonoBehaviour {

        protected bool _winValueAnimation = false;
        public virtual void SetWinValueAnimation(bool value) {
            _winValueAnimation = value;
        }
        public virtual long GetHitPrize(Global_SlotCommonData.SlotHitInfo hitInfo) {
            return hitInfo.Prize;
        }
        /// <summary>
        /// 프리스핀 표시를 키거나 끕니다.
        /// </summary>
        public virtual void TurnFreeSpinCount(bool active) {
            UILibrary.Instance.t_FreeSpin.gameObject.SetActive(active);
        }

        /// <summary>
        /// 빅윈 여부 등을 체크하여 당첨금 아래쪽에 표시할 UI들을 갱신합니다.
        /// 썸네일이나 각 라인 표시 등이 있습니다.
        /// </summary>
        public virtual void SetDescription(Global_SlotCommonData.SlotHitInfo hitInfo, Global_SlotCommonData.SlotWinInfo winInfo, bool freeSpinResult) {
            if (freeSpinResult) {
                return;
            }
            if (TurboSpacebarCheck() && winInfo.BigWinIndex == 0) {
                return;
            }

            DesciptionLogic(hitInfo, winInfo, GetExceptDescriptionCheck(hitInfo));
        }

        /// <summary>
        /// 해당 변수를 True로 반환 시 예외적으로 심볼이 히트되는 경우 심볼 미니 썸네일을 생략하지 않고 전부 표시하도록 합니다.
        /// ex ) 스캐터 심볼 히트 시 메가웨이 슬롯에서 생략되는 경우 -> 5라이언즈메가웨이에서는 생략하지않고 스캐터 히트정보를 표시합니다.
        /// </summary>
        /// <param name="hitInfo"></param>
        /// <returns></returns>
        public virtual bool GetExceptDescriptionCheck(Global_SlotCommonData.SlotHitInfo hitInfo) {
            //if (exceptDescription && hitInfo.HitSymbols.filter((x) => GetExceptSymbolName().includes(x)).length > 0) return true;
            return false;
        }
        public virtual bool TurboSpacebarCheck() {
            if (Master_SlotGameBase.instance.Variable.TurboSpin || Master_SlotGameBase.instance.Variable.SpacebarDown) return true;
            return false;
        }
        /// <summary>
        /// 코인 가치가 변경되었습니다.
        /// 재생되고 있던 히트 연출 등은 전부 멈춰야 합니다.
        /// </summary>
        public virtual void OnUpdateCoinvalue() {
            foreach (var thumbnail in UILibrary.Instance.i_HitSymbolThumbnails)
                thumbnail.gameObject.SetActive(false);
            UILibrary.Instance.t_wayHitCntLabel.gameObject.SetActive(false);
            UILibrary.Instance.t_FreeSpin.gameObject.SetActive(false);
            UILibrary.Instance.TxtWinValue.gameObject.SetActive(false);
            UILibrary.Instance.t_BottomDescription.text = "";
            UILibrary.Instance.TxtWinValue.SetTextWithoutAnim(0);
            //t_betMoney.text = Global_SlotCommonData.CommaString(Master_SlotGameBase.instance.Status.AnteBet != 0 ? Master_SlotGameBase.instance.Variable.GetTotalAnteBet() : Master_SlotGameBase.instance.Variable.GetTotalBet()).ToString();
        }
        /// <summary>
        /// 남은 무료 스핀 횟수를 보여줍니다.
        /// </summary>
        public virtual void UpdateFreeSpinCount(eButtonState_Slot currentButtonStatus) {
            var total = (Master_SlotGameBase.instance.Variable as Global_FreespinVariable).AccumulateGetFreeSpin(Master_SlotGameBase.instance.Variable.CurrentTurn);
            var current = (Master_SlotGameBase.instance.Variable as Global_FreespinVariable).FreeSpinCounter;
            UpdateHitLineDescription(currentButtonStatus);
            ClearHitLineDescription();
            UILibrary.Instance.t_FreeSpin.gameObject.SetActive(true);
            UILibrary.Instance.t_FreeSpin.text = "남은 무료 스핀 " + (total - current).ToString();
        }

        /// <summary>
        /// 리트리거 무료 스핀 횟수를 보여줍니다.
        /// </summary>
        public virtual void FreeSpinCountAdded(eButtonState_Slot currentButtonStatus) {
            var total = (Master_SlotGameBase.instance.Variable as Global_FreespinVariable).AccumulateGetFreeSpin(Master_SlotGameBase.instance.Variable.CurrentTurn - 1);
            var current = (Master_SlotGameBase.instance.Variable as Global_FreespinVariable).FreeSpinCounter;
            UpdateHitLineDescription(currentButtonStatus);
            ClearHitLineDescription();
            UILibrary.Instance.t_FreeSpin.gameObject.SetActive(true);
            UILibrary.Instance.t_FreeSpin.text = "남은 무료 스핀 " + (total - current).ToString();
        }

        /// <summary>
        /// 남은 리스핀 횟수를 보여줍니다.
        /// </summary>
        public virtual void UpdateRespinCount(int remainCnt) {
            ClearHitLineDescription();
            UILibrary.Instance.t_FreeSpin.gameObject.SetActive(true);
            UILibrary.Instance.t_FreeSpin.text = "남은 리스핀 " + remainCnt.ToString();
        }

        /// <summary>
        /// 하단 SpriteDescrion을 초기화 합니다.
        /// </summary>
        public virtual void ClearDescription() {
            UILibrary.Instance.t_Description.gameObject.SetActive(false);
            UILibrary.Instance.t_BottomDescription.text = "";
            foreach (var thumbnail in UILibrary.Instance.i_HitSymbolThumbnails)
                thumbnail.gameObject.SetActive(false);
            UILibrary.Instance.t_wayHitCntLabel.gameObject.SetActive(false);
            UILibrary.Instance.t_FreeSpin.gameObject.SetActive(false);
        }

        /// <summary>
        /// 크레디트 금액 / 당첨금 상승을 스킵합니다.
        /// </summary>
        public virtual bool WinAnimationSkip() {
            if (!_winValueAnimation) {
                return false;
            }
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.WinAnimationSkip);
            UILibrary.Instance.TxtWinValue.StopAnimation();
            return true;
        }
        /// <summary>
        /// 하단 UI 중 당첨금 표시 영역에 대한 갱신을 시도합니다.
        /// </summary
        public virtual void UpdateHitLineDescription(eButtonState_Slot currentButtonStatus, Global_SlotCommonData.SlotWinInfo info = null) {
            //info가 없는 경우에는 버튼 상태 값에 의해 초기화됩니다.
            if (info == null) {
                switch (currentButtonStatus) {
                    case eButtonState_Slot.None:
                        UILibrary.Instance.t_Description.gameObject.SetActive(true);
                        UILibrary.Instance.t_Description.text = UILibrary.Instance.DescriptionList[UnityEngine.Random.Range(0, 2)];

                        UILibrary.Instance.t_BottomDescription.text = "";
                        foreach (var thumbnail in UILibrary.Instance.i_HitSymbolThumbnails)
                            thumbnail.gameObject.SetActive(false);
                        UILibrary.Instance.t_wayHitCntLabel.gameObject.SetActive(false);

                        UILibrary.Instance.t_FreeSpin.gameObject.SetActive(false);
                        if (!Master_SlotGameBase.instance.Variable.IsForceSkip()) {
                            UILibrary.Instance.TxtWinValue.gameObject.SetActive(false);
                            UILibrary.Instance.TxtWinValue.SetTextWithoutAnim(0);
                        }
                        break;
                    case eButtonState_Slot.CanSpin:
                        UILibrary.Instance.t_BottomDescription.text = "";
                        foreach (var thumbnail in UILibrary.Instance.i_HitSymbolThumbnails)
                            thumbnail.gameObject.SetActive(false);
                        UILibrary.Instance.t_wayHitCntLabel.gameObject.SetActive(false);
                        break;

                    case eButtonState_Slot.DoNothing: //스핀 한 직후
                        if (Master_SlotGameBase.instance.Variable.CurrentSpinType() != eSpinType.FreeSpin)
                            UILibrary.Instance.t_FreeSpin.gameObject.SetActive(false);
                        UILibrary.Instance.t_BottomDescription.text = "";
                        foreach (var thumbnail in UILibrary.Instance.i_HitSymbolThumbnails)
                            thumbnail.gameObject.SetActive(false);
                        UILibrary.Instance.t_wayHitCntLabel.gameObject.SetActive(false);
                        break;

                    case eButtonState_Slot.CanSkip:
                        break;

                    case eButtonState_Slot.AnimRemain:
                        UILibrary.Instance.t_BottomDescription.text = "";
                        UILibrary.Instance.t_wayHitCntLabel.gameObject.SetActive(false);
                        foreach (var thumbnail in UILibrary.Instance.i_HitSymbolThumbnails)
                            thumbnail.gameObject.SetActive(false);
                        break;
                }
                return;
            }

            if (info.Prize <= 0) {
                //프리스핀일 경우에는 히트가 없더라도 이전 당첨금을 계속 표시합니다.
                if (CheckShowTextWinValue(info)) {
                    UILibrary.Instance.TxtWinValue.gameObject.SetActive(false);
                    if (!Master_SlotGameBase.instance.Variable.RemainAutoSpinCount() && !info.HitFeature) {
                        UILibrary.Instance.t_Description.gameObject.SetActive(true);
                        UILibrary.Instance.t_Description.text = UILibrary.Instance.DescriptionList[UnityEngine.Random.Range(1, 3)];
                    } else {
                        UILibrary.Instance.t_Description.gameObject.SetActive(false);
                    }
                } else if (Master_SlotGameBase.instance.Variable.NextSpinType() == eSpinType.FreeSpin) {
                    //다음 스핀이 프리스핀이라면 어떤 상황이던 행운을 빌거나, 다른 문구가 뜨지 않아야 합니다. (히트된 거긴 하니까)
                    UILibrary.Instance.t_Description.gameObject.SetActive(false);
                }
                UILibrary.Instance.t_BottomDescription.text = "";
                foreach (var thumbnail in UILibrary.Instance.i_HitSymbolThumbnails)
                    thumbnail.gameObject.SetActive(false);
                UILibrary.Instance.t_wayHitCntLabel.gameObject.SetActive(false);

                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnWinDesciptionEnd, info); //당첨금이 없으면 바로 끝납니다.
                return;
            }

            UILibrary.Instance.t_FreeSpin.gameObject.SetActive(info.ShowInfo.ShowFreespinCount);
            UILibrary.Instance.t_Description.gameObject.SetActive(false);
            UILibrary.Instance.TxtWinValue.gameObject.SetActive(true);
            _winValueAnimation = true;
            return;
        }

        /// <summary>
        /// 금액 표시를 지속적으로 표시할지를 판단하는 조건입니다. 
        /// </summary>
        protected virtual bool CheckShowTextWinValue(Global_SlotCommonData.SlotWinInfo info) {
            return false == Global_SlotCommonData.HasFlag((int)Master_SlotGameBase.instance.Variable.CurrentSpinType(), (int)eSpinType.FreeSpin) && !info.IsAccumulate;
        }

        /// <summary>
        /// TotalHit 당첨시 하단 description 영역 업데이트 부분
        /// </summary>
        public virtual void TotalHitDescriptionProcess(Global_SlotCommonData.SlotHitInfo hitInfo, Global_SlotCommonData.SlotWinInfo winInfo, TMP_Text txtBottomDescription, TMP_Text txtFreeSpin, Graphic_NumericText txtWinValue, TMP_Text Descriptiontext, TMP_Text wayHitCntLabel, Image[] hitSymbolThumbnails) {
            var hitPrize = GetHitPrize(hitInfo);

            if (Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature()) {
                if (winInfo.BigWinIndex > 0) {
                    return;
                }
                if (Master_SlotGameBase.instance.Status.IsTumble) {
                    txtBottomDescription.text = "게임 지불 " + Global_SlotCommonData.CommaString(hitPrize);
                } else {
                    txtBottomDescription.text = "당첨자";
                    txtFreeSpin.gameObject.SetActive(false);
                }
            } else {
                if (Master_SlotGameBase.instance.Status.IsTumble && txtWinValue.IsAnimation() && !Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn]) {
                    txtBottomDescription.text = "당첨자";
                } else if (winInfo.BigWinIndex > 0 && txtWinValue.CurrentNumber() == 0) {
                    txtBottomDescription.text = "";
                    Descriptiontext.gameObject.SetActive(false);
                } else {
                    if (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.MegaWayGame) {
                        txtBottomDescription.text = "게임 지불 " + Global_SlotCommonData.CommaString(hitPrize);
                    } else {
                        txtBottomDescription.text = hitInfo.IsMultiHit ? "게임 지불 " + Global_SlotCommonData.CommaString(hitPrize) : "";
                    }
                }
            }
        }

        /// <summary>
        /// 당첨금 상승 애니메이션이 끝날떄까지 기다리거나, 스킵하고 잠시 기다린뒤 스핀 콜백을 실행합니다.
        /// </summary>
        /// <param name="func"> 스핀 함수 </param>
        public virtual IEnumerator WaitWinAnimation(Action<InputSpin_Slot> func) {
            if (Master_SlotGameBase.instance.Variable.TurboSpin) {
                UILibrary.Instance.TxtWinValue.StopAnimation();
                _winValueAnimation = false;
                // 주석 사유 :: 오토 스핀 직후에, 바이 프리스핀 버튼이 활성화되는 시간이 발생해서 주석처리
                //if (true == TxtWinValue.gameObject.activeSelf)
                //    yield return new WaitForSeconds(0.2f);
            } else {
                while (_winValueAnimation) {
                    yield return null;
                }
            }

            func(InputSpin_Slot.None);
            //if (CheckTriggerEvent()) {
            //    func(InputSpin_Slot.None);
            //}
        }

        /// <summary>
        /// 스핀 이후 하단 UI 디스크립션을 갱신합니다. 다만, 조건에 따라 시간 텀을 줘야할 때가 있습니다.
        /// </summary>
        protected virtual IEnumerator UpdateTxtWinValueRoutine(bool isInitBet) {
            if (UILibrary.Instance.TxtWinValue.gameObject.activeSelf && !Master_SlotGameBase.instance.Variable.TurboSpin && !Master_SlotGameBase.instance.Variable.SpacebarDown)
                yield return new WaitForSeconds(0.5f);
            UpdateTxtWinValue(isInitBet);
        }

        /// <summary>
        /// 당첨금 초기화 / 하단 UI 디스크립션 업데이트
        /// </summary>
        public virtual void UpdateTxtWinValue(bool isInitBet) {
            eSpinType nextSpinType = Master_SlotGameBase.instance.Variable.NextSpinType();
            if (UILibrary.Instance.TxtWinValue.gameObject.activeSelf) { // TODO : 뒷 IF문이 추가된 이유에 대한 체크 && (!Master_SlotGameBase.instance.Variable.IsForceSkip() || (nextSpinType != eSpinType.Normal && nextSpinType != eSpinType.None))
                UILibrary.Instance.TxtWinValue.SetTextWithoutAnim(0);
                UILibrary.Instance.TxtWinValue.gameObject.SetActive(false);
            }

            if (false == Global_SlotCommonData.HasFlag((int)Master_SlotGameBase.instance.Variable.CurrentSpinType(), (int)eSpinType.FreeSpin)) {
                TurnFreeSpinCount(false);
                UILibrary.Instance.t_Description.gameObject.SetActive(true);
                if (Master_SlotGameBase.instance.Variable.AutoSpinCount != 0) {
                    UILibrary.Instance.t_Description.gameObject.SetActive(false);
                } else {
                    UILibrary.Instance.t_Description.text = UILibrary.Instance.DescriptionList[UnityEngine.Random.Range(0, 2)];
                }
            }
        }
        public virtual void SetBigwinText(Global_SlotCommonData.SlotWinInfo winInfo) {
            switch (winInfo.BigWinIndex) {
                case eBigwinPopupType.Big:
                    UILibrary.Instance.t_BottomDescription.text = "빅 윈";
                    break;
                case eBigwinPopupType.Super:
                    UILibrary.Instance.t_BottomDescription.text = "슈퍼 윈";
                    break;
                case eBigwinPopupType.Crazy:
                    UILibrary.Instance.t_BottomDescription.text = "크레이지 윈";
                    break;
                case eBigwinPopupType.Insane:
                    UILibrary.Instance.t_BottomDescription.text = "인세인 윈";
                    break;
                case eBigwinPopupType.Legendery:
                    UILibrary.Instance.t_BottomDescription.text = "레전더리";
                    break;
            }
        }
        public virtual void UpdateAutoSpin(int autoCount) {
            if (0 < autoCount || autoCount == -1) {
                UILibrary.Instance.t_FreeSpin.gameObject.SetActive(false);
            } else {
                if (!UILibrary.Instance.TxtWinValue.gameObject.activeSelf && !Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature() && !UILibrary.Instance.t_Description.gameObject.activeSelf && Master_SlotGameBase.instance.Variable.AutoCountSave == 0) {
                    UILibrary.Instance.t_Description.gameObject.SetActive(true);
                    UILibrary.Instance.t_Description.text = UILibrary.Instance.DescriptionList[UnityEngine.Random.Range(0, 2)];
                }
            }
        }
        /// <summary>
        /// 하단 UI 갱신을 진행합니다.
        /// 빅윈 여부 / 게임 타입에 따라 구분하여 표시합니다.
        /// </summary>
        protected virtual void DesciptionLogic(Global_SlotCommonData.SlotHitInfo hitInfo, Global_SlotCommonData.SlotWinInfo winInfo, bool GetExceptDescriptionCheck) {
            if ((true == hitInfo.IsTotalHitInfo || Master_SlotGameBase.instance.Variable.BigwinOn) && !GetExceptDescriptionCheck) {
                foreach (var thumbnail in UILibrary.Instance.i_HitSymbolThumbnails) {
                    thumbnail.gameObject.SetActive(false);
                }

                if (Master_SlotGameBase.instance.Variable.BigwinOn) {
                    SetBigwinText(winInfo);
                    UILibrary.Instance.TxtAutoCounter.gameObject.SetActive(false);
                    return;
                }

                TotalHitDescriptionProcess(hitInfo, winInfo, UILibrary.Instance.t_BottomDescription, UILibrary.Instance.t_FreeSpin, UILibrary.Instance.TxtWinValue, UILibrary.Instance.t_Description, UILibrary.Instance.t_wayHitCntLabel, UILibrary.Instance.i_HitSymbolThumbnails);

                return;
            }

            foreach (var thumbnail in UILibrary.Instance.i_HitSymbolThumbnails)
                thumbnail.gameObject.SetActive(false);

            UILibrary.Instance.t_wayHitCntLabel.gameObject.SetActive(false);

            // 배수계산을 곱연산을 해야되서, 디폴트 값을 1로 지정
            var multiPlierWild = Master_SlotGameBase.instance.Status.WildMultiplier_Add == 0 ? 1 : 0;
            var thumbnailIdx = 0;
            if (hitInfo.HitSymbols != null) {
                if (GetExceptDescriptionCheck) {
                    for (int i = 0; i < Master_SlotGameBase.instance.Status.Width; i++) {
                        if (hitInfo.HitSymbols[i] == "") continue;
                        bool[] bitArray = Global_SlotCommonData.ToBooleanArray(hitInfo.BitwiseHitPos[i]);
                        for (int j = 0; j < bitArray.Length; j++) {
                            if (!bitArray[j]) continue;
                            UILibrary.Instance.i_HitSymbolThumbnails[thumbnailIdx].gameObject.SetActive(true);
                            var symbolString = hitInfo.HitSymbols[i];
                            GetSymbolThumbnail(UILibrary.Instance.i_HitSymbolThumbnails[thumbnailIdx++], symbolString, hitInfo, i);
                        }
                    }
                } else {
                    for (int i = 0; i < hitInfo.HitSymbols.Length; i++) {
                        if (hitInfo.HitSymbols[i] == "") continue;
                        bool waycheck = false;
                        bool[] bitArray = Global_SlotCommonData.ToBooleanArray(hitInfo.BitwiseHitPos[i]);
                        for (int j = 0; j < bitArray.Length; j++) {
                            if (!bitArray[j]) continue;
                            UILibrary.Instance.i_HitSymbolThumbnails[thumbnailIdx].gameObject.SetActive(true);
                            var symbolString = hitInfo.HitSymbols[i];
                            if (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.WayGame) {
                                symbolString = GetWayGameSymbolString(hitInfo, i);
                            }

                            // --- 와일드 계산 방식 --- //
                            if (Master_SlotGameBase.instance.Status.WildMultiplier_Add == 0) {
                                int multi = GetSymbolThumbnail(UILibrary.Instance.i_HitSymbolThumbnails[thumbnailIdx++], symbolString, hitInfo, i);
                                multiPlierWild *= multi == 0 ? 1 : multi;
                            } else {
                                multiPlierWild += GetSymbolThumbnail(UILibrary.Instance.i_HitSymbolThumbnails[thumbnailIdx++], symbolString, hitInfo, i);
                            }
                            // --- --- --- --- --- --- --- //

                            if (CheckThumbnailCountOne(hitInfo)) {
                                waycheck = true;
                                break;
                            }; //웨이류 게임은 썸네일을 하나만 보여줍니다.
                        }
                        if (waycheck) break; //웨이류 게임은 썸네일을 하나만 보여줍니다.
                    }
                }
            }

            UpdateBottmDescription(hitInfo, UILibrary.Instance.t_BottomDescription, UILibrary.Instance.t_wayHitCntLabel, multiPlierWild);
            //TxtBottomDescription.updateRenderData(true);
            //HitDescription.Resize();
            //HitDescription.updateLayout(true);
            //Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateBottomLayout);
        }
        /// <summary>
        /// 프리스핀 정산 UI로 갱신합니다.
        /// </summary>
        public virtual void ShowFreeSpinResult() {
            ClearHitLineDescription();
            FreeSpinResultTxtFreespin(UILibrary.Instance.t_FreeSpin.gameObject);
        }

        /// <summary>
        /// 프리스핀까지 완전히 종료 후, 스핀 완료 UI로 갱신합니다.
        /// </summary>
        public virtual void FreeSpinEnd() {
            ClearHitLineDescription();
            UILibrary.Instance.t_FreeSpin.gameObject.SetActive(true);
            UILibrary.Instance.t_FreeSpin.text = "무료 스핀 완료";
        }

        public void ClearHitLineDescription() {
            UILibrary.Instance.t_BottomDescription.text = "";
            foreach (var thumbnail in UILibrary.Instance.i_HitSymbolThumbnails)
                thumbnail.gameObject.SetActive(false);
            UILibrary.Instance.t_wayHitCntLabel.gameObject.SetActive(false);
        }
        /// <summary>
        /// 남은 무료 스핀 0을 보여줄지 안보여줄지 슬롯마다 좀 다른 듯 합니다.
        /// </summary>
        public virtual void FreeSpinResultTxtFreespin(GameObject txtFreseSpin) { }
        /// <summary>
        /// 하단 히트 심볼 출력할 갯수가 1개라면 True
        /// 웨이류 게임은 1개만 보여집니다.
        /// </summary>
        /// <returns></returns>
        public virtual bool CheckThumbnailCountOne(Global_SlotCommonData.SlotHitInfo info) {
            return Master_SlotGameBase.instance.Status.GameRule == eSlotRule.MegaWayGame;
        }
        public virtual int GetSymbolThumbnail(Image HitSymbolThumbnail, string HitSymbol, Global_SlotCommonData.SlotHitInfo _hitinfo = null, int idx = 0) {
            int multiPlierWild = 0;
            HitSymbol = HitSymbol.ToLower();

            if (HitSymbol.Contains("w") && (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.LineGame || Master_SlotGameBase.instance.Status.GameRule == eSlotRule.WayGame)) {
                if (!HitSymbol.Contains("1")) {
                    //WILD 배수의 경우 W1로 통일해서 썸네일로 표시하도록 약속합니다.
                    multiPlierWild += int.Parse(HitSymbol.Split("w")[1]);
                }
                HitSymbolThumbnail.sprite = Global_ResourceManager.GetSymbolThumbnail("w1");
            } else {
                HitSymbolThumbnail.sprite = Global_ResourceManager.GetSymbolThumbnail(HitSymbol);
            }

            return multiPlierWild;
        }
        public virtual void UpdateBottmDescription(Global_SlotCommonData.SlotHitInfo hitInfo, TMP_Text TxtBottomDescription, TMP_Text wayHitCntLabel, int multiPlierWild) {
            var hitPrize = GetHitPrize(hitInfo);
            if (hitInfo.LineAndWay < 0) {
                //스캐터 등 예외 히트
                wayHitCntLabel.gameObject.SetActive(true);
                wayHitCntLabel.text = " X" + hitInfo.HitSymbolCnt;
                TxtBottomDescription.text = " 지불 " + Global_SlotCommonData.CommaString(hitPrize);
            } else {
                if (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.MegaWayGame) {
                    wayHitCntLabel.gameObject.SetActive(true);
                    wayHitCntLabel.text = " X" + hitInfo.HitSymbolCnt;
                    TxtBottomDescription.text = " 지불 " + Global_SlotCommonData.CommaString(hitPrize) + " " + (hitInfo.LineAndWay > 1 ? hitInfo.LineAndWay + " 가지" : "");
                } else {
                    wayHitCntLabel.gameObject.SetActive(false);
                    if (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.WayGame) {
                        if (multiPlierWild > (Master_SlotGameBase.instance.Status.WildMultiplier_Add == 0 ? 1 : 0)) {
                            TxtBottomDescription.text = (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.WayGame ? "" : "라인 " + (hitInfo.LineAndWay + 1)) + " 지불 " + Global_SlotCommonData.CommaString((hitPrize)) + " x " + multiPlierWild + " = " + Global_SlotCommonData.CommaString(hitPrize * multiPlierWild);
                        } else {
                            TxtBottomDescription.text = (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.WayGame ? "" : "라인 " + (hitInfo.LineAndWay + 1)) + " 지불 " + Global_SlotCommonData.CommaString(hitPrize);
                        }
                    } else {
                        if (multiPlierWild > (Master_SlotGameBase.instance.Status.WildMultiplier_Add == 0 ? 1 : 0)) {
                            TxtBottomDescription.text = (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.WayGame ? "" : "라인 " + (hitInfo.LineAndWay + 1)) + " 지불 " + Global_SlotCommonData.CommaString((hitPrize / multiPlierWild)) + " x " + multiPlierWild + " = " + Global_SlotCommonData.CommaString(hitPrize);
                        } else {
                            TxtBottomDescription.text = (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.WayGame ? "" : "라인 " + (hitInfo.LineAndWay + 1)) + " 지불 " + Global_SlotCommonData.CommaString(hitPrize);
                        }
                    }
                }
            }
        }
        public virtual string GetWayGameSymbolString(Global_SlotCommonData.SlotHitInfo hitInfo, int idx) {
            return Master_SlotGameBase.instance.Variable.SymbolString()[Master_SlotGameBase.instance.Variable.IsLastTurn() ? Master_SlotGameBase.instance.Variable.CurrentTurn - 1 : Master_SlotGameBase.instance.Variable.CurrentTurn][Master_SlotGameBase.instance.Status.Width * Global_SlotCommonData.power_of_two(hitInfo.BitwiseHitPos[idx]) + idx];
        }
        protected virtual string[] GetExceptSymbolName() {
            return new string[10]; //["s1"]; //TODO 
        }

    }
}