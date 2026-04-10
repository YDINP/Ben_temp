namespace TEMP.Slot {
    public class Global_MegaWayVariable : Global_FreespinVariable {

        /// <summary>
        /// 스핀 돌릴 때마다 릴의 갯수가 바뀝니다.
        /// </summary>
        protected int[][] randreel;

        public int[] GetRandReel(int turn) {
            return randreel[turn];
        }

        protected override void ParseResult(Global_SlotCommonData.BetResult value) {
            base.ParseResult(value);
            randreel = new int[_totalTurnCount][];

            for (int turnIdx = 0; turnIdx < _totalTurnCount; turnIdx++) {
                randreel[turnIdx] = value.turn[turnIdx].randreel;
                //int[] temp = value.turn[turnIdx].randreel; // 수정 대안 1
                // 가로릴이 있는 슬롯일 시 가로릴은 4칸으로 고정이기 때문에 메가웨이인 경우 randreel의 0번째부터 가로릴(4) 갯수를 추가합니다
                //for (int h_reelIdx = 0; h_reelIdx < Master_MegaWaySlot.Status.HorizontalReelCount; h_reelIdx++) {
                //    randreel[turnIdx].splice(h_reelIdx, 0, 4); // 원본 
                //    //randreel[turnIdx][h_reelIdx] = temp[h_reelIdx]; // 수정 대안 1
                //}
            }
        }


        /// <summary>
        /// 특정 symbol name 으로 개수를 가져온다.
        /// </summary>
        /// <param name="symbolName"></param>
        /// <returns></returns>
        public override int GetSymbolCount(string[] symbolName) {
            var rv = 0;

            if (_resultSymbolNames.Length <= CurrentTurn) return 0;
            // 텀블 이후에 턴이 증가하여 또 들어와서 배열 범위를 벗어나기에 예외처리

            if (null == _resultSymbolNames[CurrentTurn]) {
                return 0;
            }

            // "P1", "S1" ....
            for (int row = 0; row < Master_SlotGameBase.instance.Status.Width; row++) {
                for (int i = 0; i < randreel[CurrentTurn][row]; i++)
                    foreach (var target in symbolName) {
                        if (_resultSymbolNames[CurrentTurn][row][i] == target) {
                            rv++;
                        }
                    }
            }

            return rv;
        }

        /// <summary>
        /// 특정 릴 인덱스에 있는 symbol name 만 반환한다.
        /// </summary>
        public override int GetSymbolReel(int reelIdx, string[] symbolName) {
            int rv = 0;

            if (randreel == null) return rv;

            for (int i = 0; i < randreel[CurrentTurn][reelIdx]; i++)
                foreach (var target in symbolName) {
                    if (_resultSymbolNames[CurrentTurn][reelIdx][i] == target) {
                        rv++;
                    }
                }

            return rv;
        }
    }
}