using Newtonsoft.Json;
using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot.ThunderOfOlympus {
    public class ThunderOfOlympusBetResult : BetResult {
        [JsonProperty("turn")]
        public new ThunderOfOlympusTurnData[] turn;
    }

    public class ThunderOfOlympusTurnData : TurnData {
        public decimal mulprize;
        public long[] tb;
    }

    public class ThunderOfOlympusVariable : Global_FreespinVariable {
        protected decimal[] _mulPrizeList;
        public decimal[] MulPrizeList {
            get { return _mulPrizeList; }
        }

        protected long[][] _mulAmountList;
        public long[][] MulAmountList {
            get { return _mulAmountList; }
        }

        protected string[] _gameReelType;
        public string[] GameReelType {
            get { return _gameReelType; }
        }
        public override int GetCurrentFreeSpin() {
            return GetTumbleBaseTurn(_currentTurn) < _getFreeSpinEachTurn.Length - 1 ? _getFreeSpinEachTurn[GetTumbleBaseTurn(_currentTurn)] : 0;
        }
        public long GetMulAmount(int reelIdx, int symbolIdx, int reelCount) {
            return _mulAmountList[_currentTurn][symbolIdx * reelCount + reelIdx];
        }

        public override bool IsLastTumble() {
            bool isNormalSpin = CurrentSpinType() == eSpinType.Normal;
            bool isFreeSpin = CurrentSpinType() == eSpinType.FreeSpin;

            if (isNormalSpin) {
                return _istumble[_currentTurn] && _istumble.Length < _currentTurn + 1;
            } else if (isFreeSpin) {
                bool hasNextTurn = _istumble.Length > _currentTurn + 1;
                bool nextTurnIsFalse = hasNextTurn && !_istumble[_currentTurn + 1];

                return _istumble[_currentTurn] && hasNextTurn && nextTurnIsFalse;
            }
            return false;
        }
        protected override int GetTotalTurnCount(BetResult value) {
            return (value as ThunderOfOlympusBetResult).turn.Length;
        }

        public override void Init(int turn = 0) {
            base.Init(turn);

            _mulPrizeList = new decimal[] { };
        }

        protected override void SetDataSize(BetResult value) {
            base.SetDataSize(value);
            _mulPrizeList = new decimal[_totalTurnCount];
            _mulAmountList = new long[_totalTurnCount][];
            _gameReelType = new string[_totalTurnCount];
            _multiplySum = new long[_totalTurnCount];
        }

        protected override bool MakeSpecialInfo(int turnIdx, BetResult value) {
            ThunderOfOlympusBetResult newBetResult = (value as ThunderOfOlympusBetResult);
            _mulPrizeList[turnIdx] = newBetResult.turn[turnIdx].mulprize;
            _mulAmountList[turnIdx] = newBetResult.turn[turnIdx].tb;
            _gameReelType[turnIdx] = newBetResult.turn[turnIdx].gamereel;
            _multiplySum[turnIdx] = newBetResult.turn[turnIdx].summul;

            return base.MakeSpecialInfo(turnIdx, value);
        }
    }
}
