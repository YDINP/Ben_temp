using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TEMP.Slot {
    public class Graphic_MegaWaySymbol : Graphic_Symbol {
        [SerializeField] protected SpriteRenderer i_Bg;
        [SerializeField] protected SpriteRenderer i_base;
        [SerializeField] protected SpriteRenderer i_move;
        [SerializeField] protected Sprite[] rowSpriteList;
        [SerializeField] protected Vector3[] rowPos;

        protected int currentRow = 2;

        public int CurrentRow() {
            return currentRow;
        }

        /**
         * rowCount에 맞춰서 그래픽을 업데이트하도록 합니다.
         * TODO : 묶음 기준에 따라 용어가 바뀔 수 있습니다. 필요시 추후 리뉴얼합니다.
         * @param idx 현재 ROW COUNT
         */
        public virtual void UpdateGraphic(int idx, eSpinType spinType) {
            currentRow = idx;
            if (i_base != null) {
                //if (symbolName.includes("W")) i_base.spriteFrame = i_base.spriteAtlas.getSpriteFrame("W1/W1_" + idx);
                //else i_base.spriteFrame = i_base.spriteAtlas.getSpriteFrame(symbolName + "/" + symbolName + "_" + idx);
                i_base.sprite = rowSpriteList[idx - 2]; // 기본 값이 2이기 때문에 2를 차감
            }
            //if (i_move != null) {
            //    if (symbolName.includes("W")) i_move.spriteFrame = i_move.spriteAtlas.getSpriteFrame("W1/W1_" + idx + "_move");
            //    else i_move.spriteFrame = i_move.spriteAtlas.getSpriteFrame(symbolName + "/" + symbolName + "_" + idx + "_move");
            //}
            //if (i_Bg != null) {
            //    string prefix = "Symbol_Bg";
            //    if (spinType == eSpinType.FreeSpin) prefix = "Symbol_Free_Bg";
            //    i_Bg.spriteFrame = i_Bg.spriteAtlas.getSpriteFrame(prefix + "/" + idx + "x");
            //}
            UpdateBaseSpritePosition(idx);
            //UpdateVfxPosition(idx);
        }
        /**
     * 이미지의 대응이 로우에 따라 정상적이지 않은 경우 수동으로 Position을 정해줘야 할 수 있습니다.
     * 주의점은 1개라도 변경될 경우 각 Row에 따른 대응을 모두 입력해줘야 합니다.
     * @param idx
     * @returns
     */
        protected void UpdateBaseSpritePosition(int idx) {
            if (rowPos.Length == 0) return;
            i_base.gameObject.transform.localPosition = rowPos[idx - 2];
        }
    }
}
