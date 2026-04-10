using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot {
    /// <summary>
    /// 프리스핀에서 필요한 데이터를 가지고 있습니다.
    /// </summary>
    public class Global_FreespinVariable : Global_SlotVariable {
        // 프리스핀 획득 스핀횟수
        protected int[] _getFreeSpinEachTurn;
        /// <summary>
        /// [정보] 각 턴마다 획득한 스핀 횟수를 나타냅니다.
        /// </summary>
        public int[] GetFreeSpinEachTurn {
            get { return _getFreeSpinEachTurn; }
        }

        public virtual int GetCurrentFreeSpin() {
            return _currentTurn < _getFreeSpinEachTurn.Length - 1 ? _getFreeSpinEachTurn[_currentTurn] : 0;
        }

        // 프리스핀 턴 카운터
        protected int _freeSpinCounter = 0;

        public int FreeSpinCounter {
            get { return _freeSpinCounter; }
        }

        public void AddFreeSpinCounter() {
            _freeSpinCounter++;
        }

        // 프리스핀 트리거 횟수 (진입팝업 뜬 횟수)
        protected int _freeSpinTriggerCount;

        public void AddFreeSpinTriggerCount() {
            _freeSpinTriggerCount++;
        }

        public int FreeSpinTriggerCount {
            get { return _freeSpinCounter; }
        }

        // 지금 이게 마지막 프리스핀인가?
        public bool IsLastFreeSpin() {
            if (true == CurrentSpinType().HasFlag(eSpinType.FreeSpin) && Master_SlotGameBase.instance.isTumble && !Master_SlotGameBase.instance.Variable.IsPrevLastTurn() && Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn + 1]) {
                return false;
            }

            return true == CurrentSpinType().HasFlag(eSpinType.FreeSpin) && AccumulateGetFreeSpin(_totalTurnCount - 1) == _freeSpinCounter;
        }

        // 이번 게임에 프리스핀이  존재했는지
        public bool WasFreeGameExistInThisGame() {
            return 0 < _freeSpinCounter;
        }

        public override void Init(int turn = 0) {
            base.Init(turn);
            _getFreeSpinEachTurn = new int[_totalTurnCount];
            _freeSpinCounter = 0;
            _freeSpinTriggerCount = 0;
        }

        /// <summary>
        /// 인자로 들어온 턴까지 얻은 프리스핀 총 횟수를 반환한다.
        /// </summary>
        /// <param name="turn"></param>
        /// <returns></returns>
        public int AccumulateGetFreeSpin(int turn) {
            int result = 0;

            for (int i = 0; i <= turn; i++) {
                result += _getFreeSpinEachTurn[i];
            }

            return result;
        }
        protected override void PreParseResult(BetResult value) {
            base.PreParseResult(value);
            _getFreeSpinEachTurn = new int[_totalTurnCount];
        }

        /// <summary>
        /// [override] 프리스핀 전용 데이터를 파싱합니다. 
        /// </summary>
        /// <returns>true일 경우, HitInfo를 만들지 않습니다.</returns>
        protected override bool MakeSpecialInfo(int turnIdx, BetResult value) {
            base.MakeSpecialInfo(turnIdx, value);
            int targetIdx = turnIdx - GetExceptTotalTurn(turnIdx);
            _spinTypeEachTurn[targetIdx] = value.turn[turnIdx].isfree ? eSpinType.FreeSpin : eSpinType.Normal;
            _getFreeSpinEachTurn[targetIdx] = value.turn[turnIdx].freespin;
            return false;
        }

        /// <summary>
        /// 현재 들고있는 변수대로 프리스핀에서만 획득한 prize 를 반환
        /// </summary>
        /// <returns></returns>
        public long GetFreeSpinPrizeOnly() {
            //프리스핀 들어오기전에 획득한애들
            long prevFreeSum = 0;
            for (int idx = 0; _spinTypeEachTurn[idx] != eSpinType.FreeSpin; idx++) {
                prevFreeSum += _turnTotalHit[idx].Prize;
            }

            return _resultSum - prevFreeSum;
        }
    }
}