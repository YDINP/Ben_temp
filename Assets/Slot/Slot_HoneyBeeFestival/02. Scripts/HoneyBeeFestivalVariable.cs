using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace TEMP.Slot.HoneyBeeFestival {
    public class HoneyBeeFestivalVariable : Global_FreespinVariable {
        //각 턴별 TOP
        protected string[] _gameReelEachTurn;
        public string GameReelCurrentTurn() => _gameReelEachTurn[CurrentTurn];

        // 특수한 심볼이 릴에 있는지 체크합니다. 
        public string[][][] resultSpecialSymbols;

        // 해당 턴에 추가된 심볼만 체크하는 리스트입니다. 
        public List<List<string>> resultSpecialSymbolList = new List<List<string>>();

        public string[] specialSymbolNameList = new string[] {
            "S1", "W2", "W3", "W5", "W0"
        };

        /// <summary>
        /// 프리스핀 진입 전 미니게임에서 사용하는 변수 데이터
        /// </summary>
        protected int[] freerandom;
        public int[] GetFreeRandom() => freerandom;

        public int[] sharejackpotchance;
        public int[] shareJackpotHit;
        public int[] jackpottype;
        public long[] prize;
        public override void Init(int turn = 0) {
            base.Init(turn);
        }

        public string[] PrevTurnResultSymbolName(int reelIdx) {
            return _resultSymbolNames[_currentTurn - 1][reelIdx];
        }

        protected override void PreParseResult(Global_SlotCommonData.BetResult value) {
            base.PreParseResult(value);
        }

        protected override void SetDataSize(Global_SlotCommonData.BetResult value) {
            base.SetDataSize(value);
            _gameReelEachTurn = new string[_totalTurnCount];
            sharejackpotchance = new int[_totalTurnCount];
            shareJackpotHit = new int[_totalTurnCount];
            jackpottype = new int[_totalTurnCount];
            for(int i=0; i< _totalTurnCount; i++) {
                shareJackpotHit[i] = -1;
                jackpottype[i] = -1;
            }
            prize = new long[_totalTurnCount];
        }

        protected override void AfterParseResult(Global_SlotCommonData.BetResult value) {
            base.AfterParseResult(value);

            resultSpecialSymbols = new string[_totalTurnCount][][];
            resultSpecialSymbolList.Clear();

            for (int turn = 0; turn < _totalTurnCount; turn++) {
                resultSpecialSymbols[turn] = new string[Master_SlotGameBase.instance.Status.Width][];
                resultSpecialSymbolList.Add(new List<string>());
                
                if (_resultSymbolNames[turn] == null) continue;

                for (int reelIndex = 0; reelIndex < Master_SlotGameBase.instance.Status.Width; reelIndex++) {
                    resultSpecialSymbols[turn][reelIndex] = new string[Master_SlotGameBase.instance.Status.Height];

                    for (int symbol = 0; symbol < _resultSymbolNames[turn][reelIndex].Length; symbol++) {
                        if (_resultSymbolNames[turn][reelIndex][symbol] != null && specialSymbolNameList.Contains(_resultSymbolNames[turn][reelIndex][symbol])) {
                            resultSpecialSymbols[turn][reelIndex][symbol] = _resultSymbolNames[turn][reelIndex][symbol];
                            resultSpecialSymbolList[turn].Add(_resultSymbolNames[turn][reelIndex][symbol]);
                        } else {
                            resultSpecialSymbols[turn][reelIndex][symbol] = null;
                        }
                    }
                }
            }
        }

        public bool GetResultContainsSpecialSymbol(int turn, int reelIndex, string symbolName) => resultSpecialSymbols[turn][reelIndex].Any(s => s != null && s.Contains(symbolName));

        public int GetResultContatinsCountSpecialSymbol(int turn, int reelIndex, string symbolName) => resultSpecialSymbols[turn][reelIndex].Count(s => s != null && s.Contains(symbolName));

        /// <summary>
        /// 이번턴에 새롭게 등장한 심볼만 체크합니다. 
        /// </summary>
        /// <returns></returns>
        public List<string> GetNewSpecialSymbolList(int turn, string symbolName) {
            List<string> newSymbolList = new List<string>();

            if (turn == 0) {
                newSymbolList = resultSpecialSymbolList[turn];
            } else {
                newSymbolList.AddRange(resultSpecialSymbolList[turn]);

                for (int i = 0; i < resultSpecialSymbolList[turn - 1].Count; i++) {
                    newSymbolList.Remove(resultSpecialSymbolList[turn - 1][i]);
                }
                //newSymbolList = resultSpecialSymbolList[turn].Where(item => !resultSpecialSymbolList[turn - 1].Contains(item)).ToList();
            }

            return newSymbolList.Where(item => item.Contains(symbolName)).ToList();
        }

        public bool GetResultContainsSpecialSymbol(int turn, string symbolName) {
            for (int reelIndex = 0; reelIndex < Master_SlotGameBase.instance.Status.Width; reelIndex++) {
                if (resultSpecialSymbols[turn][reelIndex].Any(s => s != null && s.Contains(symbolName)))
                    return true;
            }

            return false;
        }

        public int GetResultContatinsCountSpecialSymbol(int turn, string symbolName) {
            int count = 0;
            for (int reelIndex = 0; reelIndex < Master_SlotGameBase.instance.Status.Width; reelIndex++) {
                count += resultSpecialSymbols[turn][reelIndex].Count(s => s != null && s.Contains(symbolName));
            }

            return count;
        }


        protected override bool MakeSpecialInfo(int turnIdx, Global_SlotCommonData.BetResult value) {
            //프리게임 미니게임 결과 배열
            if (value.turn[turnIdx].isfree) {
                if (_originResult["turn"][0]["freerandom"].ToObject<int[]>() != null) {
                    freerandom = _originResult["turn"][0]["freerandom"].ToObject<int[]>();
                }

                //와일드 배수를 처리합니다. W1 -> W2 or W3
                int[] symbolIndexes = value.turn[turnIdx - 1].symbols;
                for (int reelIdx = 0; reelIdx < Master_SlotGameBase.instance.Status.Width; reelIdx++) {
                    for (int rowIdx = 0; rowIdx < Master_SlotGameBase.instance.Status.Height; rowIdx++) {
                        if (_resultSymbolNames[turnIdx - 1][reelIdx][rowIdx] == "W0") {
                            _resultSymbolNames[turnIdx - 1][reelIdx][rowIdx] = Master_SlotGameBase.instance.Status.Symbols[symbolIndexes[reelIdx + Master_SlotGameBase.instance.Status.Width * rowIdx]];
                        }
                    }
                }
            }

            sharejackpotchance[turnIdx] = _originResult["turn"][turnIdx]["sharejackpotchance"].ToObject<int>();

            if (value.turn[turnIdx].isjackpot) {
                int targetIdx = turnIdx - GetExceptTotalTurn(turnIdx);

                shareJackpotHit[targetIdx] = _originResult["turn"][turnIdx]["sharejackpothit"].ToObject<int>();
                jackpottype[targetIdx] = _originResult["turn"][turnIdx]["jackpot"][0]["jackpottype"].ToObject<int>();
                prize[targetIdx] = _originResult["turn"][turnIdx]["jackpot"][0]["prize"].ToObject<long>();
                return true;
            }

            base.MakeSpecialInfo(turnIdx, value);

            _gameReelEachTurn[turnIdx] = value.turn[turnIdx].gamereel;
            return false;
        }

    }
}