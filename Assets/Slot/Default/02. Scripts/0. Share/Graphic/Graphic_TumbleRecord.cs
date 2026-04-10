using TMPro;
using UnityEngine.UI;
using UnityEngine;
using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot {
    public class Graphic_TumbleRecord : MonoBehaviour {
        [SerializeField]
        protected Image SymbolThumbnail = null;

        [SerializeField]
        protected Graphic_NumericText HitPrize = null;

        [SerializeField]
        protected Graphic_NumericText SymbolCount = null;

        public virtual void OnUpdate(SlotHitInfo hitInfo) {
            // 단일힛 당첨시 처리
            int hitCount = 0;

            foreach (int bitwise in hitInfo.BitwiseHitPos) {
                int bitTemp = bitwise;
                while (0 < bitTemp) {
                    if (bitTemp % 2 == 1) {
                        hitCount++;
                    }

                    bitTemp = bitTemp >> 1;
                }
            }

            // 심볼 개수 nX 표기
            SymbolCount.SetText(hitCount.ToString() + "x");

            // 심볼 썸네일 표기
            string symbolName = "";

            foreach (string name in hitInfo.HitSymbols) {
                if (name != "") {
                    symbolName = name.ToUpper();
                    break;
                }
            }

            SymbolThumbnail.sprite = Global_ResourceManager.GetSymbolThumbnail(symbolName.ToLower());

            // 지불 금액 표기
            HitPrize.SetText(Global_SlotCommonData.CommaString(hitInfo.Prize));
        }
    }
}
