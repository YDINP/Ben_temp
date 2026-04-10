using System;
using System.Collections.Generic;
using UnityEngine;

namespace TEMP.Slot {
    /// <summary>
    /// 고정되는 심볼이 있을 때 해당 심볼을 관리하는 릴의 스크립트입니다.
    /// </summary>
    public class Graphic_FixReel : MonoBehaviour {
        protected Graphic_Symbol[][] _fixedSymbolList;
        public virtual Graphic_Symbol[][] GetFixSymbolList() {
            return _fixedSymbolList;
        }
        private void Awake() {
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnInitialized, OnInitialized);
        }

        private void OnInitialized() {
            _fixedSymbolList = new Graphic_Symbol[Master_SlotGameBase.instance.Status.Width][];
        }

        /// <summary>
        /// 특정한 reelidx 와 rowidx 의 심볼을 이곳에 고정시킨다.
        /// </summary>
        public virtual Graphic_Symbol TryFixResultSymbol(Object_Symbol symbol, int reelIdx, int rowIdx) {
            //이미 해당 자리에 고정된 심볼이 있는 경우는 진행하지 않습니다.
            if (null != _fixedSymbolList[reelIdx] && null != _fixedSymbolList[reelIdx][rowIdx]) return null;

            if (null == _fixedSymbolList[reelIdx]) {
                _fixedSymbolList[reelIdx] = new Graphic_Symbol[Master_SlotGameBase.instance.Status.Height];
            }
            if (null == _fixedSymbolList[reelIdx][rowIdx]) {
                _fixedSymbolList[reelIdx][rowIdx] = symbol.PopMaskSymbol();
                symbol.OnChangeGraphic(_fixedSymbolList[reelIdx][rowIdx].symbolName);
            }

            Graphic_Symbol symbolNode = _fixedSymbolList[reelIdx][rowIdx];
            symbolNode.gameObject.transform.SetParent(gameObject.transform, true);
            symbolNode.PlaySpecialAnim(0);

            SortFixSymbol();
            return symbolNode;
        }

        public virtual bool IsFullFixReel(int reelIdx, int maxRow) {
            if (null == _fixedSymbolList[reelIdx]) return false;
            if (_fixedSymbolList[reelIdx].Length != maxRow) return false;

            return true;
        }

        public virtual bool HasFixReel() {
            foreach (Graphic_Symbol[] symbolList in _fixedSymbolList) {
                if (null != symbolList) {
                    foreach (Graphic_Symbol symbol in symbolList) {
                        if (null != symbol) {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        protected virtual void SortFixSymbol() {
            if (_fixedSymbolList != null) {
                for (int i = Master_SlotGameBase.instance.Status.Width - 1; i >= 0; i--) {
                    if (_fixedSymbolList[i] != null) {
                        for (int j = _fixedSymbolList[i].Length - 1; j >= 0; j--) {
                            if (_fixedSymbolList[i][j] != null) {
                                _fixedSymbolList[i][j].gameObject.transform.SetSiblingIndex(0);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 고정릴에 있는 심볼들 히트 애니메이션 재생
        /// </summary>
        public virtual (float, int[]) PlayHitSymbols(int reelIdx, bool[] bitArray) {
            if (null == _fixedSymbolList[reelIdx]) {
                return (0, null);
            }

            float rv = 0;
            List<int> hitSymbolIdx = new List<int>();
            for (int idx = 0; idx < bitArray.Length; idx++) {
                if (true == bitArray[idx] && _fixedSymbolList[reelIdx][idx] != null) {
                    hitSymbolIdx.Add(idx);
                    rv = Math.Max(_fixedSymbolList[reelIdx][idx].PlayHitAnim(), rv);
                }
            }

            return (rv, hitSymbolIdx.ToArray());
        }

        /// <summary>
        /// 인자로 받은 릴의 결과 심볼들에서 고정릴에 있는 심볼들을 제거해주는 로직.
        /// </summary>
        public virtual void DeleteFixFromResultSymbol(int reelIdx, Graphic_Reel targetReel) {
            if (null == _fixedSymbolList[reelIdx]) {
                return;
            }

            // 릴의 결과심볼이 없을수도 있음
            if (null == targetReel || null == targetReel.ResultSymbolList) {
                return;
            }

            for (int idx = 0; idx < targetReel.ResultSymbolList.Length; idx++) {
                if (null != targetReel.ResultSymbolList[idx] && null != _fixedSymbolList[reelIdx][idx]) {
                    targetReel.BackupSymbols(idx);
                }
            }
        }

        /// <summary>
        /// 여기에 고정되어있는 심볼들을 모두 지운다.
        /// </summary>
        public virtual void ClearSymbols() {
            for (int i = _fixedSymbolList.Length - 1; i >= 0; i--) {
                Graphic_Symbol[] symbolList = _fixedSymbolList[i];

                if (symbolList == null)
                    continue;

                for (int j = symbolList.Length - 1; j >= 0; j--) {
                    Graphic_Symbol symbol = symbolList[j];

                    if (null == symbol) {
                        continue;
                    }
                    symbol.PlayIdle();
                    symbol.ReturnPool();
                }
            }
            _fixedSymbolList = new Graphic_Symbol[Master_SlotGameBase.instance.Status.Width][];
        }

        public virtual void PlayNoHit() {
            foreach (Graphic_Symbol[] symbolList in _fixedSymbolList) {
                if (null != symbolList) {
                    foreach (Graphic_Symbol symbol in symbolList) {
                        if (null != symbol) {
                            symbol.PlayNoHit();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Graphic_Reel 의 StopAllAnimation 와 하는 역할이 같음
        /// 여기서 들고 있는 모든 심볼에 idle 애니메이션을 재생시킨다.
        /// </summary>
        public virtual void StopAllAnimation() {
            if (_fixedSymbolList == null) return;

            foreach (Graphic_Symbol[] symbolList in _fixedSymbolList) {
                if (null != symbolList) {
                    foreach (Graphic_Symbol symbol in symbolList) {
                        if (null != symbol) {
                            symbol.PlayIdle();
                        }
                    }
                }
            }
        }

        public virtual Graphic_Symbol[][] GetList() {
            return _fixedSymbolList;
        }
    }
}
