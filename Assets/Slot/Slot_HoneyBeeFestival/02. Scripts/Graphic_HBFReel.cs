using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TEMP.Slot.HoneyBeeFestival {
    public class Graphic_HBFReel : Graphic_Reel {
        public override void InitMaskSymbol() {
            // 와일드를 검사해서 배수 심볼로 교체하고, 베이스에서 다시 재배치하지않도록 랜덤 기능을 끕니다. .
            if (RandomInitSymbol) {
                for (int i = 0; i < SymbolInitNames.Length; i++) {
                    SymbolInitNames[i] = Master_SlotGameBase.instance.Status.NormalSymbolList[ReelIndex()][UnityEngine.Random.Range(0, Master_SlotGameBase.instance.Status.NormalSymbolList[ReelIndex()].Length)];

                    if (SymbolInitNames[i] == "W0") {
                        switch (UnityEngine.Random.Range(0, 3)) {
                            case 0:
                                SymbolInitNames[i] = "W2";
                                break;
                            case 1:
                                SymbolInitNames[i] = "W3";
                                break;
                            case 2:
                                SymbolInitNames[i] = "W5";
                                break;
                        }
                    }
                }
            }

            RandomInitSymbol = false;

            base.InitMaskSymbol();
        }

        /// <summary>
        /// * override : 어피어 심볼 재생 조건이 핫 피에스타에 특화되어, 별도 제작합니다.
        /// </summary>
        protected override float PlayAppearSymbols() {
            float rv = 0;
            List<string> symbolName = new List<string>();

            for (int idx = 0; idx < _resultSymbolList.Length; idx++) {
                if (_resultSymbolList[idx] != null) {
                    if (ReelIndex() == 2) {
                        if (!Master_SlotGameBase.instance.Variable.CurrentTurnResultSymbolName(0).Contains("S1")) {
                            continue;
                        }
                    } else if (ReelIndex() == 4) {
                        if (!Master_SlotGameBase.instance.Variable.CurrentTurnResultSymbolName(0).Contains("S1") || !Master_SlotGameBase.instance.Variable.CurrentTurnResultSymbolName(2).Contains("S1")) {
                            continue;
                        }
                    }

                    float timer = _resultSymbolList[idx].PlayAppearAnim();
                    rv = Mathf.Max(timer, rv);

                    if (0 < rv) {
                        symbolName.Add(_resultSymbolList[idx].GetSymbolName());
                    }
                }
            }

            if (null != symbolName && 0 < symbolName.Count) {
                PlayAppearSound(symbolName);
            }

            return rv;
        }

        public override void PlayAppearSound(List<string> symbolName) {
            //if (Master_SlotGameBase.instance.Variable.TurboSpin || isSkip) return;

            if (ReelIndex() == 0 && symbolName.Contains("S1")) Master_SlotGameBase.instance.Sound.PlaySFX(eHBFSound.Scatter_Appear_1);
            else if (ReelIndex() == 2 && symbolName.Contains("S1")) Master_SlotGameBase.instance.Sound.PlaySFX(eHBFSound.Scatter_Appear_2);
            else if (ReelIndex() == 4 && symbolName.Contains("S1")) Master_SlotGameBase.instance.Sound.PlaySFX(eHBFSound.Scatter_Appear_3);
        }

        private Graphic_Symbol[] fixedSymbolList = null;

        public void SetFixedSymboldata(Graphic_Symbol[] _fixedSymbolList) {
            fixedSymbolList = _fixedSymbolList;
        }

        //protected override void ResultSymbolPostProcess() {
        //    base.ResultSymbolPostProcess();
        //    return;
        //    for (int i = 0; i < _resultSymbolList.Length; i++) {
        //        if (_resultSymbolList[i] == null) continue;
        //        if (_resultSymbolList[i].GetSymbolName().Equals("W2") || _resultSymbolList[i].GetSymbolName().Equals("W3") || _resultSymbolList[i].GetSymbolName().Equals("W5")) {
        //            if (fixedSymbolList != null && fixedSymbolList.Length <= i) {
        //                Debug.LogError("배열 크기가 i 보다 작습니다. 불가능한 상황 " + fixedSymbolList.Length);

        //                // 발생 JSON :: 
        //                /*
        //                {"turn":[{"top":[35,8,4,20,27],"isfree":0,"isbonus":0,"reelidx":0,"gamereel":"reel","isscat":0,"symbols":[10,8,10,14,12,5,1,6,10,15,4,10,15,12,13],"symbols_string":["P6","P4","P6","NJ","NK","P1","W2","P2","P6","NT","S1","P6","NT","NK","NQ"],"hitlines":[{"prize":40.0,"lineidx":13,"hitpos":[1,1,1,1,0],"hitsymbols":["P6","W2","P6","P6",""],"symbols":[10,1,10,10,12],"symbols_string":["P6","W2","P6","P6","NK"]},{"prize":8.0,"lineidx":23,"hitpos":[1,1,1,0,0],"hitsymbols":["P6","P6","P6","",""],"symbols":[10,10,10,12,12],"symbols_string":["P6","P6","P6","NK","NK"]}],"prize":48,"freespin":0}],"sum":48,"bpl":1,"payvalue":1.0,"paysum":48.0,"lastmoney":899732350353,"select":false,"currentmoney":899732350376,"totalbet":25,"buyfreespin":false,"buybonus":false,"multiplayerbet":25,"buytb":0}
        //                {"turn":[{"top":[30,23,28,6,10],"isfree":0,"isbonus":0,"reelidx":0,"gamereel":"reel","isscat":0,"symbols":[10,11,13,14,14,11,13,14,5,4,12,10,2,13,9],"symbols_string":["P6","NA","NQ","NJ","NJ","NA","NQ","NJ","P1","S1","NK","P6","W3","NQ","P5"],"hitlines":[{"prize":24.0,"lineidx":19,"hitpos":[1,1,1,0,0],"hitsymbols":["P6","P6","W3","",""],"symbols":[10,10,2,13,14],"symbols_string":["P6","P6","W3","NQ","NJ"]},{"prize":15.0,"lineidx":22,"hitpos":[1,1,1,0,0],"hitsymbols":["NA","NA","W3","",""],"symbols":[11,11,2,14,4],"symbols_string":["NA","NA","W3","NJ","S1"]}],"prize":39,"freespin":0}],"sum":39,"bpl":1,"payvalue":1.0,"paysum":39.0,"lastmoney":899732350376,"select":false,"currentmoney":899732350390,"totalbet":25,"buyfreespin":false,"buybonus":false,"multiplayerbet":25,"buytb":0}
        //                 */
        //            }

        //            if (fixedSymbolList == null || fixedSymbolList.Length == 0)
        //                Master_SlotGameBase.instance.Event.CallEvent(eHBFSlotEventType.OnMultiCharacterAction);
        //            else if (fixedSymbolList != null && fixedSymbolList[i] == null)
        //                Master_SlotGameBase.instance.Event.CallEvent(eHBFSlotEventType.OnMultiCharacterAction);
        //            return;
        //        }
        //    }

        //    fixedSymbolList = null;
        //}
    }
}