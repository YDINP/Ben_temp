using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot.FiveBeastsOfMyth {
    public class SlotVariableFiveBeastsOfMyth : Global_MegaWayVariable {
        public int[] wildmul;
        public int[] randomFreeSpinNum;
        public int[][] randomWildMul;
        public int[] remainselectnum;

        private string select = "4";

        public int[] JackpotType;
        public long[] Prize;
        public int[][] caishen;
        public string GetSelectW1Color() {
            return select;
        }

        public override void Init(int turn = 0) {
            //wildmul = new int[_totalTurnCount == 0 ? 1 : _totalTurnCount];
            //randomFreeSpinNum = new int[_totalTurnCount == 0 ? 1 : _totalTurnCount];
            //randomWildMul = new int[_totalTurnCount == 0 ? 1 : _totalTurnCount][];
            //remainselectnum = new int[_totalTurnCount == 0 ? 1 : _totalTurnCount];
            base.Init(turn);
        }

        protected override void SetDataSize(Global_SlotCommonData.BetResult value) {
            wildmul = new int[_totalTurnCount];
            randomFreeSpinNum = new int[_totalTurnCount];
            randomWildMul = new int[_totalTurnCount][];
            remainselectnum = new int[_totalTurnCount];
            JackpotType = new int[_totalTurnCount];
            Prize = new long[_totalTurnCount];
            caishen = new int[_totalTurnCount][];
            base.SetDataSize(value);
        }
        protected override bool MakeExceptInfo(int turnIdx, BetResult value) {
            return base.MakeExceptInfo(turnIdx, value);
        }
        protected override bool MakeSpecialInfo(int turnIdx, Global_SlotCommonData.BetResult value) {
            // TODO
            if (_originResult["turn"][turnIdx]["mul"] != null)
                wildmul[turnIdx] = _originResult["turn"][turnIdx]["mul"].ToObject<int>();

            if (_originResult["turn"][turnIdx]["randomfreespin"] != null)
                randomFreeSpinNum[turnIdx] = _originResult["turn"][turnIdx]["randomfreespin"].ToObject<int>();

            if (_originResult["turn"][turnIdx]["randommullist"] != null)
                randomWildMul[turnIdx] = _originResult["turn"][turnIdx]["randommullist"].ToObject<int[]>();

            if (_originResult["turn"][turnIdx]["remainselectnum"] != null)
                remainselectnum[turnIdx] = _originResult["turn"][turnIdx]["remainselectnum"].ToObject<int>();

            if (_originResult["turn"][0]["select"] != null)
                select = _originResult["turn"][0]["select"].ToString();

            if (value.turn[turnIdx].isjackpot) {
                JackpotType[turnIdx] = _originResult["turn"][turnIdx]["jackpot"][0]["jackpottype"].ToObject<int>();
                Prize[turnIdx] = _originResult["turn"][turnIdx]["jackpot"][0]["prize"].ToObject<long>();
                caishen[turnIdx] = _originResult["turn"][turnIdx]["caishen"].ToObject<int[]>();
                base.MakeSpecialInfo(turnIdx, value);

                _turnTotalHit[turnIdx] = new SlotHitInfo();
                return true;
            }

            base.MakeSpecialInfo(turnIdx, value);
            return false;
        }
        public int GetSelectCaishen(int n) {
            return caishen[_currentTurn][n];
        }
        public bool CheckResultSymbolIncludeWild() {
            bool check = false;
            // TODO
            foreach (var value in HitInfo[CurrentTurn]) {
                for (int reelIdx = 0; reelIdx < value.BitwiseHitPos.Length; reelIdx++) {
                    bool[] bitArray = Global_SlotCommonData.ToBooleanArray(value.BitwiseHitPos[reelIdx]);

                    for (int rowIdx = 0; rowIdx < Master_SlotGameBase.instance.Status.Width; rowIdx++) {
                        if (bitArray.Length < rowIdx + 1) break;
                        if (bitArray[rowIdx] == true && CurrentTurnResultSymbolName(reelIdx)[rowIdx] == "W1") check = true;
                    }
                }
            }

            return check;
        }
    }
}