using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TEMP.Slot.HoneyBeeFestival {
    public class Graphic_HBFHitLineControl : Graphic_HitLineControl {

        public override int GetSymbolThumbnail(Image HitSymbolThumbnail, string HitSymbol, Global_SlotCommonData.SlotHitInfo _hitinfo = null, int idx = 0) {
            int multiPlierWild = 0;
            HitSymbol = HitSymbol.ToLower();
            HitSymbolThumbnail.sprite = Global_ResourceManager.GetSymbolThumbnail(HitSymbol);
            if (HitSymbol.Contains("w")) multiPlierWild += int.Parse(HitSymbol.Split("w")[1]);
            return multiPlierWild;
        }


        //public override bool TurboSpacebarCheck() {
        //    if (Master_SlotGameBase.instance.Variable.GetSymbolCount(new string[] { "S1" }) >= 3) return false;

        //    return base.TurboSpacebarCheck();
        //}


        /// <summary>
        /// override :: 스캐터 당첨시 갯수 표시를 하지 않음
        /// </summary>
        public override void UpdateBottmDescription(Global_SlotCommonData.SlotHitInfo hitInfo, TMP_Text TxtBottomDescription, TMP_Text wayHitCntLabel, int multiPlierWild) {
            var hitPrize = GetHitPrize(hitInfo);
            if (hitInfo.LineAndWay < 0) {
                //스캐터 등 예외 히트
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
    }
}