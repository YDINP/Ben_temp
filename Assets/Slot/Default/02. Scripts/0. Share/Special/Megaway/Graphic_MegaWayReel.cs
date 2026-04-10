using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TEMP.Slot {
    /// <summary>
    /// 메가웨이 슬롯인 경우에 사용합니다.
    /// </summary>
    public class Graphic_MegaWayReel : Graphic_Reel {
        [SerializeField] protected int minRow = 2;
        [SerializeField] protected int maxRow = 7;
        [SerializeField] protected float rowTotalHeight = 0; //ROW의 전체 높이

        protected int makeSymbolCount = 0;
        public override void ChangeReel(string[] targetSymbols, eSpinType spinType) {
            if (CantChangeReelType(spinType)) {
                return;
            }

            base.ChangeReel(targetSymbols, spinType);
            ChangeRowCount(RowCount);

            if (_stopResultSymbolList != null) {
                for (int i = 0; i < _stopResultSymbolList.Length; i++) {
                    if (_stopResultSymbolList[i] == null) continue;
                    _stopResultSymbolList[i].gameObject.transform.SetParent(gameObject.transform);
                }
            }
            // Get the children of the current GameObject
            Transform[] children = new Transform[transform.childCount];
            for (int i = 0; i < transform.childCount; i++) {
                children[i] = transform.GetChild(i);
            }

            // Sort the children based on their Y positions
            Array.Sort(children, (a, b) => b.localPosition.y.CompareTo(a.localPosition.y));

            for (int i = 0; i < children.Length - 1; i++) {
                children[i].SetSiblingIndex(i);
            }
            for (int i = 0; i < gameObject.transform.childCount; i++) {
                gameObject.transform.GetChild(i).transform.localPosition = new Vector3(0, symbolStartPos + symbolHeight * (gameObject.transform.childCount - i - 1));
                gameObject.transform.GetChild(i).GetComponent<Object_Symbol>().MaskGraphicSymbol()?.GetComponent<Graphic_MegaWaySymbol>().UpdateGraphic(RowCount, spinType);
                gameObject.transform.GetChild(i).GetComponent<Object_Symbol>().GraphicSymbol()?.GetComponent<Graphic_MegaWaySymbol>().UpdateGraphic(RowCount, spinType);
            }
            for (int i = 0; i < _stopResultSymbolList.Length; i++) {
                if (_stopResultSymbolList[i] != null) {
                    _stopResultSymbolList[i].MaskGraphicSymbol()?.GetComponent<Graphic_MegaWaySymbol>().UpdateGraphic(RowCount, spinType);
                    _stopResultSymbolList[i].GraphicSymbol()?.GetComponent<Graphic_MegaWaySymbol>().UpdateGraphic(RowCount, spinType);
                }
            }
        }

        /// <summary>
        /// RowCount를 바꾸면서, 릴 높이와 배치를 일괄적으로 재배치 진행합니다.
        /// </summary>
        /// <param name="newRowCount"></param>
        protected virtual void ChangeRowCount(int newRowCount) {
            RowCount = newRowCount;
            symbolHeight = rowTotalHeight / newRowCount;
            symbolStartPos = -symbolHeight / 2;
        }
        public override void InitMaskSymbol() {
            base.InitMaskSymbol();
            UpdateResultSymbol(eSpinType.Normal);
        }

        protected virtual void UpdateResultSymbol(eSpinType spinType) {
            for (int i = 0; i < _stopResultSymbolList.Length; i++) {
                if (_stopResultSymbolList[i] != null) {
                    _stopResultSymbolList[i].MaskGraphicSymbol()?.GetComponent<Graphic_MegaWaySymbol>().UpdateGraphic(RowCount, spinType);
                    _stopResultSymbolList[i].GraphicSymbol()?.GetComponent<Graphic_MegaWaySymbol>().UpdateGraphic(RowCount, spinType);
                }
            }
        }

        /// <summary>
        /// 스핀 최초 실행 시 구해야 할 값과 초기화해야할 값을 만듭니다.
        /// </summary>
        /// <returns></returns>
        public override float StartSpin() {
            MakeNewRandomReelCount();
            return base.StartSpin();
        }

        protected virtual void MakeNewRandomReelCount() {
            if (makeSymbolCount < RowCount) return;

            if (Master_MegaWaySlot.instance.Status.IsTumble) {
                if (Master_SlotGameBase.instance.Variable.IsTumble.Length > Master_SlotGameBase.instance.Variable.CurrentTurn && Master_MegaWaySlot.instance.Variable.IsTumble[Master_MegaWaySlot.instance.Variable.CurrentTurn])
                    return;
            }

            while (true) {
                int newRowCount = UnityEngine.Random.Range(minRow, maxRow);
                if (newRowCount == RowCount) continue;
                ChangeRowCount(newRowCount);
                makeSymbolCount = 0;
                break;
            }
        }
        /// <summary>
        /// 마지노선 체크지점은 메가웨이에서는 자기의 심볼 RowCount를 기점으로 계산을 하도록 합니다.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        protected override float ReturnCheckPosition(Transform obj) {
            return -rowTotalHeight / obj.GetComponent<Object_Symbol>().GraphicSymbol().GetComponent<Graphic_MegaWaySymbol>().CurrentRow() / 2;
        }

        /// <summary>
        /// override : 다음 심볼을 위에 올린 뒤, 그래픽을 업데이트해주도록 합니다.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        protected override Object_Symbol MakeNextSymbol(Transform obj) {
            GameObject nextNode = SetNextSymbol(obj).gameObject;

            makeSymbolCount++;
            MakeNewRandomReelCount();

            float nextMakeSymbolCnt = RowCount + defaultAddInReelSymbolCnt - gameObject.transform.childCount;
            if (nextMakeSymbolCnt < 0 || isSkip) nextMakeSymbolCnt = 0;

            for (int i = 0; i < nextMakeSymbolCnt; i++) {
                nextNode = SetNextSymbol(nextNode.transform).gameObject;
                makeSymbolCount++;
                MakeNewRandomReelCount();
            }
            return null;
        }

        protected Object_Symbol SetNextSymbol(Transform obj) {
            Object_Symbol nextObjectSymbol = base.MakeNextSymbol(obj);
            nextObjectSymbol.GetComponent<Object_Symbol>().MaskGraphicSymbol()?.GetComponent<Graphic_MegaWaySymbol>().UpdateGraphic(RowCount, Master_MegaWaySlot.instance.Variable.CurrentSpinType());
            nextObjectSymbol.GetComponent<Object_Symbol>().GraphicSymbol()?.GetComponent<Graphic_MegaWaySymbol>().UpdateGraphic(RowCount, Master_MegaWaySlot.instance.Variable.CurrentSpinType());
            return nextObjectSymbol;
        }
        protected override float CalNextSymbolAddHeight(Transform obj) {
            if (makeSymbolCount == 0) {
                float height = rowTotalHeight / obj.GetComponent<Object_Symbol>().GraphicSymbol().GetComponent<Graphic_MegaWaySymbol>().CurrentRow() / 2;
                height += symbolHeight / 2;
                return height;
            }
            return symbolHeight;
        }
        /// <summary>
        /// override : 멈출 때 바뀐 reelCount를 적용해줍니다.
        /// </summary>
        /// <param name="topIdx"></param>
        /// <returns></returns>
        protected override IEnumerator SymbolStopRoutine(int topIdx) {
            ChangeRowCount((Master_MegaWaySlot.instance.Variable as Global_MegaWayVariable).GetRandReel(Master_MegaWaySlot.instance.Variable.CurrentTurn)[ReelIndex()]);
            yield return StartCoroutine(base.SymbolStopRoutine(topIdx));
        }

        /// <summary>
        /// 마지막 심볼 위치 통과 후, 바운스를 위해 현재 위치에 얼마나 더 더해줄지에 대한 값을 구합니다.
        /// </summary>
        /// <param name="child"></param>
        /// <returns></returns>
        protected override float CalEndBounceCompare(Transform child) {
            float time = base.CalEndBounceCompare(child);
            return Master_MegaWaySlot.instance.Variable.QuickSpin && !Master_MegaWaySlot.instance.Variable.CurrentSpinTypeIsFeature() ? time / 2 : time;
        }
        /// <summary>
        /// override: 만들어진 결과 심볼의 RowCount 업데이트를 진행합니다.
        /// </summary>
        protected override void ResultSymbolPostProcess() {
            UpdateResultSymbol(Master_MegaWaySlot.instance.Variable.CurrentSpinType());

            if (Master_MegaWaySlot.instance.Variable.IsTumble[Master_MegaWaySlot.instance.Variable.CurrentTurn]) {
                base.ResultSymbolPostProcess();
                return;
            }

            int insertIdx = 0;
            Vector3 firstLocalPos = gameObject.transform.GetChild(gameObject.transform.childCount - 1).localPosition;

            for (int i = gameObject.transform.childCount - 1; i >= 0; i--) {
                if (gameObject.transform.GetChild(i).localPosition.y > rowTotalHeight) {
                    insertIdx = i;
                    firstLocalPos = gameObject.transform.GetChild(insertIdx + 1).localPosition;
                    for (int j = _stopResultSymbolList.Length - 1; j >= 0; j--) {
                        _stopResultSymbolList[j]?.gameObject.transform.SetSiblingIndex(insertIdx);
                    }
                    break;
                }
            }

            float sumHeight = 0;
            for (int i = insertIdx; i >= 0; i--) {
                sumHeight += rowTotalHeight / gameObject.transform.GetChild(i).GetComponent<Object_Symbol>().GraphicSymbol().GetComponent<Graphic_MegaWaySymbol>().CurrentRow() / 2;
                sumHeight += rowTotalHeight / gameObject.transform.GetChild(i + 1).GetComponent<Object_Symbol>().GraphicSymbol().GetComponent<Graphic_MegaWaySymbol>().CurrentRow() / 2;
                gameObject.transform.GetChild(i).localPosition = new Vector3(firstLocalPos.x, firstLocalPos.y + sumHeight);
            }

            for (int i = insertIdx - _stopResultSymbolList.Length; i >= 0; i--) ReturnRootParent(gameObject.transform.GetChild(i).GetComponent<Object_Symbol>());

            //for (int i = 0; i < _resultSymbolList.Length; i++) {
            //    if (_resultSymbolList[i] != null) _resultSymbolList[i].SetResultLayer();
            //}
        }

        /// <summary>
        /// override : 메가웨이 카운팅 이벤트를 재생합니다.
        /// </summary>
        protected override void ResultSymbolEndEvent() {
            base.ResultSymbolEndEvent();
            Master_MegaWaySlot.instance.Event.CallEvent(eSlotEventType.UpdateMegaWayCounting, ReelIndex(), isSkip);
        }
        /// <summary>
        /// override : 메가웨이는 이전 릴 구조로 바뀌지 않고, 현재꺼 그대로 옮깁니다.
        /// </summary>
        public override void SaveSnapShot() { }
        /// <summary>
        ///  override : 메가웨이는 이전 릴 구조로 바뀌지 않고, 현재꺼 그대로 옮깁니다.
        /// </summary>
        public override void LoadSnapShot() { }
    }
}