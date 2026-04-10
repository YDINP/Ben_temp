using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TEMP.Slot.HoneyBeeFestival {
    public class Graphic_HBFFixReel : Graphic_FixReel {
        protected Graphic_Symbol[][] _fixedTargetSymbolList = new Graphic_Symbol[5][];

        public bool Set_FixedTargetSymbolList(Graphic_Symbol symbol, int reelIdx, int rowIdx) {
            if (null != _fixedTargetSymbolList[reelIdx] && null != _fixedTargetSymbolList[reelIdx][rowIdx]) return false;

            if (null == _fixedTargetSymbolList[reelIdx]) _fixedTargetSymbolList[reelIdx] = new Graphic_Symbol[Master_SlotGameBase.instance.Status.Height];

            _fixedTargetSymbolList[reelIdx][rowIdx] = symbol;

            return true;
        }

        public Graphic_Symbol[][] GetTargetFixedList() {
            return _fixedTargetSymbolList;
        }

        /// <summary>
        /// 잭팟도 픽스릴에 포함되있어서 기존 로직이 와일드만 고정된걸 판단해있어서, 잭팟을 제외한 와일드만 판단하도록 변경함. 
        /// 문제시 픽스심볼이 있는 경우체크하는 거랑 와일드만 체크하는 로직을 분리해야할듯.
        /// </summary>
        /// <returns></returns>
        public override bool HasFixReel() {
            foreach (Graphic_Symbol[] symbolList in _fixedSymbolList) {
                if (null != symbolList) {
                    foreach (Graphic_Symbol symbol in symbolList) {
                        if (null != symbol) {
                            if (symbol.symbolName.Contains("J"))
                                continue;

                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public void Init() {
            _fixedTargetSymbolList = new Graphic_Symbol[Master_SlotGameBase.instance.Status.Width][];
        }
    }
}