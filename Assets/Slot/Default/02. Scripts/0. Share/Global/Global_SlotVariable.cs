using TEMP.Network;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot {
    /// <summary>
    /// 슬롯 배팅때마다 바뀌는 값들이 저장됩니다.
    /// 배팅 결과 | 현재 턴 | 각 스핀 타입 등등..
    /// </summary>
    public class Global_SlotVariable {
        #region 슬롯 결과 데이터가 아닌, UI 등에 의해 컨트롤 되는 변수

        public bool BigwinOn = false;
        /// <summary> 
        /// 터보스핀인지 아닌지를 판단합니다.
        /// 해당 값이 true일 경우에는 스핀 시, 5개 릴이 동시에 시작/스탑되며 일반 모드일 경우 히트가 아주 간단하게만 출력된 뒤 바로 다음으로 넘어갑니다. 
        /// 스킵하는 것과 똑같은 효과로, 버닝 연출 등도 출력되지 않습니다.
        /// 해당 값을 true로 바꾸는 경우 : 오토스핀 창에서 해당 값을 true로 바꾸는 경우'만' 있습니다. 그 외의 true 설정이 있으면 안됩니다.
        /// 해당 값을 false로 바꾸는 경우 : 오토스핀 창에서 해당 값을 false로 바꾸던, 혹은 오토스핀이 0이하로 도달하여 멈추는 경우만 있습니다.
        /// </summary>
        public bool TurboSpin = false;

        /// <summary> 
        ///퀵스핀 여부를 판단합니다.
        ///해당 값이 true일 경우 스핀 시, 5개 릴이 동시에 시작/스탑됩니다. 히트가 있을 경우에는 히트 연출을 보여준 뒤에 다음으로 넘어갑니다.(오토스핀일 경우, 오토스핀이 아닐 경우에는 그대로 멈춤). 버닝 연출 등은 출력됩니다.
        ///해당 값을 true로 바꾸는 경우 : 오토스핀 창에서 해당 값을 true로 바꾸는 경우 혹은 시스템 설정에서 바꾸는 경우가 있습니다. 그 외의 true 설정이 있으면 안됩니다.
        ///해당 값을 false로 바꾸는 경우 : 오토스핀 창에서 해당 값을 false로 바꾸던, 시스템 설정에서 바꾸던 둘 중 하나입니다. 그 외의 false 설정이 있으면 안됩니다. (오토스핀과 true/false 여부 관계 없습니다.)
        /// </summary>
        public bool QuickSpin = false;

        /// <summary> 
        ///스크린 자동 스킵 여부를 판단합니다.
        ///해당 값이 true일 경우에는 어떠한 피쳐가 나오더라도, 유저 인풋 없이 다음으로 진행되어야 합니다. (오토스핀에서만 해당 됩니다.)
        /// </summary>
        public bool ScreenSkip = true;

        /// <summary> 
        ///(모바일 전용) 스핀 버튼의 LOCK 온 오프를 체크합니다.
        ///OFF일 경우 유저가 원하는 위치로 버튼을 움직일 수 있습니다.
        /// </summary>
        public bool IsLockSpin = false;

        /// <summary>
        /// 치트를 활용해서 제이슨 데이터가 파싱된 경우를 체크합니다.
        /// <br> 치트를 활용하는 타이밍에 true로 전환됩니다. </br>
        /// <br> 게임이 끝난 경우에는 다시 false로 전환됩니다. </br>
        /// </summary>
        public bool IsCheatData = false;

        /// <summary> 
        ///스페이스바를 누르고 있는지 아닌지를 판단합니다.
        ///해당 값이 true일 경우 TurboSpin과 거의 유사한 작동을 하게 됩니다.
        /// </summary>
        public bool SpacebarDown = false;

        /// <summary> 
        ///보통 4번 정도 스핀을 하게 되면, 퀵스핀 유도 팝업이 뜨게 됩니다.
        ///다만, 그 전에 특정 행위를 (예를 들어 이미 퀵스핀을 사용해보려 시도했을 경우) 하면, 해당 값을 false로 만들어서 보여주지 않습니다.
        /// </summary>
        public bool CanShowQuickSpinPanel = true;

        /// <summary> 
        ///퀵 스핀 패널이 현재 보여지고 있는지를 판단합니다.
        ///보여지고 있을 경우에는 아주 예외적으로, 인풋키를 통한 스핀이 제한됩니다.
        ///추후 이런 케이스가 더 있을 경우 이름을 수정하게 될 수도 있습니다.
        /// </summary>
        public bool IsShowQuickSpinPanel = false;

        /// <summary> 
        ///게임 시작 이후로 스핀을 할 때마다 1씩 증가합니다.
        ///증가 시키는 이유는 1차적으로는 퀵스핀 패널 유도를 보여주기 위함도 있지만, 추후 활용할 여지가 있지 않을까 싶어서 계속 올립니다.
        /// </summary>
        public int TotalSpinCnt = 0;

        /// <summary>  
        /// 강제로 스킵을 해야하는 상황인지를 판단합니다.
        /// 퀵/터보스핀의 경우 피쳐 진입 상황에서는 무효됩니다.
        /// 단, 스페이스바를 누르고 있는 경우에는 피쳐 상황에서도 똑같이 스킵이 강제됩니다.
        ///@returns
        /// </summary>
        public bool IsForceSkip() {
            return ((QuickSpin || TurboSpin) && !Master_SlotGameBase.instance.Variable.CurrentSpinTypeIsFeature()) || SpacebarDown;
        }

        /// <summary> 
        /// 스핀 상태가 DoNothing일 경우에 true로 바꾸게 됩니다. (DoNothing은 스핀 직후, 그리고 CanSkip 사이의 상태입니다.)
        /// 해당 값이 true일 경우에는 CanSkip으로 바뀔 때 스킵이벤트를 호출하도록 합니다.
        /// </summary>
        public bool ReserveSkip = false;

        /// <summary> 
        /// 현재 팝업이 보여지고 있는지 여부를 판단합니다.
        /// 보여지고 있는 경우에는 스페이스바 등의 행위를 했을 경우 팝업이 꺼지거나 하는 이벤트가 발생합니다.
        /// </summary>
        public bool IsShowPopup = false;

        /// <summary> 
        /// 현재 버튼 타입을 기준으로 스핀이 가능한 상태인지를 체크합니다. 베팅이 중복되서 실행되는걸 방지합니다.
        /// </summary>
        public bool IsCanSpin = false;

        /// <summary>
        /// 현재 보여지고 있는 팝업 타입
        /// 타입에 따라 처리해줘야하는게 달라질 수 있습니다.
        /// </summary>
        public ePopupType_Slot IsShowPopupEnum = ePopupType_Slot.None;

        /// <summary>
        /// 피쳐 구매 팝업 여부
        /// </summary>
        public bool IsShowBuyFeaturePopup = false;

        /// <summary>
        /// 치트용 : 스핀 횟수 무한으로 돌릴 때 사용합니다.
        /// </summary>
        public bool IsInfiniteAutoPlayMode = false;
        #endregion

        #region 배팅 금액 관련 설정값들
        protected int _bplIndex = 0;
        public int BplIndex {
            get => _bplIndex;
            set {
                bool plus = _bplIndex < value;

                //이미 최대치 혹은 최저치인데, 더 증가/감소하려고 시도 했습니다.
                if (plus && _bplIndex == Master_SlotGameBase.instance.Status.BplList.Length - 1) return;
                if (!plus && _bplIndex == 0) return;
                if (_bplIndex == value) return;

                _bplIndex = value;
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnChangeBPL);

                if (IsMaxTotalbet()) Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateTotalBetBtn, false, true);
                else if (IsMinTotalbet()) Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateTotalBetBtn, true, false);
                else Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateTotalBetBtn, true, true);
            }
        }
        private int FindBPLIndex(int bpl) {
            int idx = 0;
            for (int i = 0; i < Master_SlotGameBase.instance.Status.BplList.Length; i++) {
                if (Master_SlotGameBase.instance.Status.BplList[i] == bpl) {
                    idx = i;
                    break;
                }
            }
            return idx;
        }
        public int GetBPL() {
            if (_bplIndex < 0 || _bplIndex > Master_SlotGameBase.instance.Status.BplList.Length - 1) return Master_SlotGameBase.instance.Status.BplList[0];
            return Master_SlotGameBase.instance.Status.BplList[_bplIndex];
        }

        protected int _coinValueIndex = 0;
        public int CoinValueIndex {
            get => _coinValueIndex;
            set {
                bool plus = _coinValueIndex < value;

                //이미 최대치 혹은 최저치인데, 더 증가/감소하려고 시도 했습니다.
                if (plus && _coinValueIndex == Master_SlotGameBase.instance.Status.CoinValueList.Length - 1) return;
                if (!plus && _coinValueIndex == 0) return;
                if (_coinValueIndex == value) return;

                _coinValueIndex = value;
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnChangeCoinValue);

                if (IsMaxTotalbet()) Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateTotalBetBtn, false, true);
                else if (IsMinTotalbet()) Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateTotalBetBtn, true, false);
                else Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateTotalBetBtn, true, true);
            }
        }
        public virtual void NextTotalbet() {
            if (IsMaxTotalbet()) return;

            FindNextbet(false);

            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateTotalBet);
            if (IsMaxTotalbet()) Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateTotalBetBtn, false, true);
            else Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateTotalBetBtn, true, true);
        }

        public virtual void PrevTotalbet() {
            FindNextbet(true);

            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateTotalBet);
            if (IsMinTotalbet()) Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateTotalBetBtn, true, false);
            else Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateTotalBetBtn, true, true);
        }
        public virtual void SetMaxBet() {
            _bplIndex = Master_SlotGameBase.instance.Status.BplList.Length - 1;
            _coinValueIndex = Master_SlotGameBase.instance.Status.CoinValueList.Length - 1;

            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateTotalBet);
            if (IsMaxTotalbet()) Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateTotalBetBtn, false, true);
            else Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateTotalBetBtn, true, true);
        }
        protected void FindNextbet(bool isPrev) {
            int index = Master_SlotGameBase.instance.Status.TotalbetByCoinValueList.ToList().FindIndex(a => a == GetTotalBetCoinValue());
            long nextTotalBet = Master_SlotGameBase.instance.Status.TotalbetByCoinValueList[index + (isPrev ? -1 : +1)];

            bool isEndLoop = false;
            for (int j = 0; j < Master_SlotGameBase.instance.Status.CoinValueList.Length; j++) {
                for (int i = 0; i < Master_SlotGameBase.instance.Status.BplList.Length; i++) {
                    if (string.Format("{0:0.00} ", nextTotalBet) == string.Format("{0:0.00} ", Master_SlotGameBase.instance.Status.BplList[i] * Master_SlotGameBase.instance.Status.CoinValueList[j] * Master_SlotGameBase.instance.Status.HittableLineCount)) {
                        BplIndex = i;
                        CoinValueIndex = j;
                        isEndLoop = true;
                        break;
                    }
                }
                if (isEndLoop) break;
            }
        }

        public int FindCoinValueIndex(long coinvalue) {
            int idx = 0;
            for (int i = 0; i < Master_SlotGameBase.instance.Status.CoinValueList.Length; i++) {
                if (Master_SlotGameBase.instance.Status.CoinValueList[i] == coinvalue) {
                    idx = i;
                    break;
                }
            }
            return idx;
        }

        protected bool _antebet = false;
        public bool Antebet {
            get => _antebet;
        }

        public int GetCoinValue() {
            if (Master_SlotGameBase.instance.Status == null) return 1;

            if (_coinValueIndex < 0 || _coinValueIndex > Master_SlotGameBase.instance.Status.CoinValueList.Length - 1) return Master_SlotGameBase.instance.Status.CoinValueList[0];
            return Master_SlotGameBase.instance.Status.CoinValueList[_coinValueIndex];
        }

        public long GetTotalBet() {
            return GetBPL() * Master_SlotGameBase.instance.Status.HittableLineCount;
        }

        public long GetTotalBetCoinValue() {
            return GetBPL() * Master_SlotGameBase.instance.Status.HittableLineCount * GetCoinValue();
        }

        public long GetTotalAnteBet() {
            return (long)(GetTotalBet() + GetTotalBet() * 0.01 * Master_SlotGameBase.instance.Status.AnteBet);
        }

        public long GetTotalAnteBetCoinValue() {
            return (long)(GetTotalBetCoinValue() + GetTotalBetCoinValue() * 0.01 * Master_SlotGameBase.instance.Status.AnteBet);
        }

        public bool IsMaxTotalbet() {
            return IsMaxBPL() && IsMaxCoinValue();
        }

        public bool IsMaxBPL() {
            return _bplIndex == Master_SlotGameBase.instance.Status.BplList.Length - 1;
        }

        public bool IsMaxCoinValue() {
            return _coinValueIndex == Master_SlotGameBase.instance.Status.CoinValueList.Length - 1;
        }

        public bool IsMinTotalbet() {
            return _bplIndex == 0 && _coinValueIndex == 0;
        }
        #endregion


        protected int _autoSpinCount = 0;

        protected bool _autoSpinEnd = false;

        public int AutoSpinCount {
            get { return _autoSpinCount; }
            set { _autoSpinCount = value; }
        }
        protected int _autoCountSave = 0;
        public int AutoCountSave {
            get { return _autoCountSave; }
            set { _autoCountSave = value; }
        }

        private string[] _gamereel;
        public string[] GameReel {
            get { return _gamereel; }
            set { _gamereel = value; }
        }

        //오토스핀 카운터가 남아잇으면 true 반환
        public void DecreaseAutoSpinCount() {
            if (false == RemainAutoSpinCount()) {
                return;
            }

            if (_autoSpinCount > 0) {
                _autoSpinCount--;
            }

            if (_autoSpinCount == 0) _autoSpinEnd = true;
        }
        public bool RemainAutoSpinCount() {
            if (_autoSpinCount <= 0 && _autoSpinCount != -1) {
                return false;
            }
            return true;
        }

        #region 슬롯 결과에 대한 데이터들
        protected JToken _originResult = null;
        public JToken OriginResult {
            get { return _originResult; }
        }
        protected BetResult _betResult = null;
        public BetResult BetResult {
            get { return _betResult; }
        }
        protected long _resultSum = 0;
        public long ResultSum {
            get { return _resultSum; }
        }
        protected int _totalTurnCount = 0;
        public int TotalTurnCount {
            get { return _totalTurnCount; }
        }
        protected eSpinType[] _spinTypeEachTurn = new eSpinType[] { };
        public eSpinType[] SpinTypeEachTurn { get { return _spinTypeEachTurn; } }

        protected int[][] _topEachTurn = new int[][] { };
        public int[][] TopEachTurn {
            get { return _topEachTurn; }
        }

        protected string[][] _symbol_string = new string[][] { };
        public string[][] SymbolString() => _symbol_string;

        protected SlotHitInfo[][] _hitInfo = new SlotHitInfo[][] { };
        public SlotHitInfo[][] HitInfo {
            get { return _hitInfo; }
        }
        protected SlotHitInfo[] _turnTotalHit = new SlotHitInfo[] { };
        public SlotHitInfo[] TurnTotalHit {
            get { return _turnTotalHit; }
        }
        protected string[][][] _resultSymbolNames = new string[][][] { };
        public string[] CurrentTurnResultSymbolName(int reelIdx) {
            return _resultSymbolNames[_currentTurn][reelIdx];
        }
        protected bool[] _istumble = new bool[] { };
        public bool[] IsTumble {
            get { return _istumble; }
        }

        public int LastTumbleTurn = 0;

        public virtual bool IsCurrentTumble() {
            return _istumble[_currentTurn];
        }
        public virtual bool IsNextTumble() {
            if (IsPrevLastTurn() || IsLastTurn()) return false;

            return _istumble[_currentTurn + 1];
        }
        public virtual bool IsLastTumble() {
            if (_currentTurn > _istumble.Length - 1) return true;

            return _istumble[_currentTurn] && _istumble.Length < _currentTurn + 1 && (_istumble[_currentTurn + 1] == false || _istumble[_currentTurn + 1] == false);
        }
        /// <summary>  
        /// 인자로 들어온 target turn 가 tumble 이라면 적절한 base turn 을 반환해줌.  
        /// </summary>  
        public virtual int GetTumbleBaseTurn(int targetTurn) {
            if (_istumble[targetTurn] == false) {
                return targetTurn;
            }

            // 적절한 턴이 나올때까지 거슬러 올라감  
            for (; 0 < targetTurn; targetTurn--) {
                if (_istumble[targetTurn] == false) {
                    break;
                }
            }

            return targetTurn;
        }
        protected bool[] _exitgame = new bool[] { };
        public bool[] Exitgame {
            get { return _exitgame; }
        }
        protected OverSymbol[][] _oversymbol = new OverSymbol[][] { };
        protected string[][] _h_reel = new string[][] { };

        protected long[] _multiplySum;
        public long[] MultiplySum {
            get { return _multiplySum; }
        }
        #endregion

        #region 가공하여 쓰는 데이터들

        protected int _currentTurn = 0;
        public int CurrentTurn {
            get { return _currentTurn; }
            set { _currentTurn = value; }
        }
        public void AddTurn() {
            _currentTurn++;
        }

        public bool IsLastTurn() {
            return _currentTurn == _totalTurnCount;
        }

        public bool IsPrevLastTurn() {
            return _currentTurn + 1 == _totalTurnCount;
        }

        public virtual bool CurrentSpinTypeIsFeature() {
            if (_spinTypeEachTurn.Length == 0) return false;

            eSpinType spinType = _currentTurn < _spinTypeEachTurn.Length ? _spinTypeEachTurn[_currentTurn] : eSpinType.None;

            if (spinType == eSpinType.None || spinType == eSpinType.Normal) return false;
            return true;
        }

        public eSpinType CurrentSpinType() {
            if (_spinTypeEachTurn.Length == 0) return eSpinType.None;
            return _currentTurn < _spinTypeEachTurn.Length ? _spinTypeEachTurn[_currentTurn] : eSpinType.None;
        }

        /// <summary>
        /// 다음 스핀 타입
        /// </summary>
        public eSpinType NextSpinType() {
            return _currentTurn < _spinTypeEachTurn.Length - 1 ? _spinTypeEachTurn[_currentTurn + 1] : eSpinType.None;
        }

        /// <summary>
        /// 이전 스핀 타입
        /// </summary>
        public eSpinType PrevSpinType() {
            return _currentTurn > 0 ? _spinTypeEachTurn[_currentTurn - 1] : eSpinType.None;
        }
        #endregion

        /// <summary>
        /// TURN 데이터에 들어오지만, 실제 클라이언트에서는 하나의 TURN으로 취급하지 않는 데이터가 있는 경우 강제로 제거하여 데이터를 처리해야하기에 해당 변수를 사용합니다.
        /// </summary>
        protected int[] _exceptTurn;
        protected int GetExceptTotalTurn(int turnIdx) {
            int sum = 0;
            for (int i = 0; i < _exceptTurn.Length; i++) {
                if (i > turnIdx) break;
                sum += _exceptTurn[i];
            }
            return sum;
        }

        public virtual void Init(int turn = 0) {
            _currentTurn = turn;
            _totalTurnCount = 0; // 실제 데이터가 들어와서 파씽되기전을 판단하기위한 초기화값

            _spinTypeEachTurn = new eSpinType[] { };
            _topEachTurn = new int[][] { };
            _symbol_string = new string[][] { };
            _hitInfo = new SlotHitInfo[][] { };
            _turnTotalHit = new SlotHitInfo[] { };
            _resultSymbolNames = new string[][][] { };
            _istumble = new bool[] { };
            _exitgame = new bool[] { };
            _oversymbol = new OverSymbol[][] { };
            _h_reel = new string[][] { };
            _exceptTurn = new int[] { };
            LastTumbleTurn = 0;
        }

        /// <summary>
        /// 베팅 결과값을 파싱해서 들고있게 한다.
        /// </summary>
        public virtual void SetBetResult(JToken originResult, BetResult value) {
            _originResult = originResult;
            PreParseResult(value);
            SetDataSize(value);
            ParseResult(value);
            AfterParseResult(value);
        }

        /// <summary>
        /// 데이터를 실제 파싱하기 전, 필요한 데이터를 셋팅합니다.
        /// </summary>        
        protected virtual void PreParseResult(BetResult value) {
            _totalTurnCount = GetTotalTurnCount(value);
            _resultSum = value.sum;
            BplIndex = FindBPLIndex(value.bpl);
            CoinValueIndex = FindCoinValueIndex(value.payvalue);
        }

        /// <summary>
        /// totalTurnCount를 구하는 함수입니다.
        /// 슬롯에 따라, turn의 길이가 곧 실제 스핀횟수를 의미하지는 않기 때문에 상속받아 처리를 해줘야할 수 있습니다
        /// ex) 잭팟 데이터가 하나의 turn으로 별도로 들어올 수 있음.
        /// </summary>        
        protected virtual int GetTotalTurnCount(BetResult value) {
            return value.turn.Length;
        }

        /// <summary>
        /// 각 배열들을 turn에 맞춰서 작업하도록 합니다.
        /// </summary>
        protected virtual void SetDataSize(BetResult value) {
            int turnCount = _totalTurnCount;
            //실제 TURN의 길이를 기준으로 생성해야하기 때문에 specialExceptTurn은 예외적으로 전체 TURN 길이에 맞춰 작업합니다.
            _exceptTurn = new int[value.turn.Length];
            _spinTypeEachTurn = new eSpinType[turnCount];
            _topEachTurn = new int[turnCount][];
            _gamereel = new string[turnCount];
            _symbol_string = new string[turnCount][];
            _istumble = new bool[turnCount];
            _exitgame = new bool[turnCount];
            _oversymbol = new OverSymbol[turnCount][];
            _multiplySum = new long[turnCount];
            _h_reel = new string[Master_SlotGameBase.instance.Status.HorizontalReelCount > 0 ? turnCount : 0][];
            _hitInfo = new SlotHitInfo[turnCount][];
            _resultSymbolNames = new string[turnCount][][];
            _turnTotalHit = new SlotHitInfo[turnCount];
            LastTumbleTurn = 0;
        }

        /// <summary>
        /// betResult를 가지고 실질적인 히트 혹은 스페셜한 데이터를 만들어냅니다. 
        /// </summary>
        protected virtual void ParseResult(BetResult value) {
            _betResult = value;
            _betResult.lastmoney = (long)Master_SlotGameBase.instance.player.GetGameMoney();
            //각 턴마다 파싱 시도
            //_totalTurnCount로 하지 않고 value.turn.Length로 함으로써, 생략된 TURN 정보도 전부 접근하여 데이터를 만들 수 있도록 합니다.
            for (int turnIdx = 0; turnIdx < value.turn.Length; turnIdx++) {
                if (MakeExceptInfo(turnIdx, value)) {
                    continue;
                }
                if (MakeSpecialInfo(turnIdx, value)) {
                    continue;
                }
                MakeHitInfo(turnIdx, value);
            }

            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Jackpot_SetPoint_Grand, _betResult.before_share_jackpot[2], false);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Jackpot_SetPoint_Mega, _betResult.before_share_jackpot[1], false);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Jackpot_SetPoint_Major, _betResult.before_share_jackpot[0], false);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Jackpot_SetPoint_Mini, true);
        }

        /// <summary>
        /// 모든 데이터를 완성시킨 뒤에, 갈무리해야하는 경우가 있을 경우 상속받아 사용합니다.
        /// </summary>
        protected virtual void AfterParseResult(BetResult value) {
        }

        /// <summary>
        /// 스페셜 히트인 경우에는 실제 TURN으로 소모되지 않기 때문에 히트 정보를 파싱하지 않도록 합니다.
        /// </summary>
        protected virtual bool MakeSpecialInfo(int turnIdx, BetResult value) {
            int targetIdx = turnIdx - GetExceptTotalTurn(turnIdx);

            _spinTypeEachTurn[targetIdx] = eSpinType.Normal;
            _topEachTurn[targetIdx] = value.turn[turnIdx].top;

            //가로 릴이 있는 경우, TOP 정보 앞에 가로 릴 정보를 추가해야합니다.
            if (value.turn[turnIdx].top_horizontal != -1) {
                int newTopHorizontal = value.turn[turnIdx].top_horizontal;
                int[] newTop = new int[_topEachTurn[turnIdx].Length + 1];
                newTop[0] = newTopHorizontal;
                Array.Copy(_topEachTurn[turnIdx], 0, newTop, 1, _topEachTurn[turnIdx].Length);
                _topEachTurn[targetIdx] = newTop;
            }

            _gamereel[targetIdx] = value.turn[turnIdx].gamereel;
            _symbol_string[targetIdx] = value.turn[turnIdx].symbols_string;
            _istumble[targetIdx] = value.turn[turnIdx].istumble;
            if (value.turn[turnIdx].istumbleend)
                LastTumbleTurn = turnIdx;
            _exitgame[targetIdx] = value.turn[turnIdx].exitgame;
            _oversymbol[targetIdx] = value.turn[turnIdx].over_symbol;
            _multiplySum[targetIdx] = value.turn[turnIdx].summul;
            if (Master_SlotGameBase.instance.Status.HorizontalReelCount > 0)
                _h_reel[targetIdx] = value.turn[turnIdx].hreel_string != null ? value.turn[turnIdx].hreel_string : new string[] { };
            return false;
        }

        /// <summary>
        /// 해당 데이터는 아에 'TURN'으로써 데이터로 취급하지 않는 경우에 사용됩니다.
        /// 예를 들어 JACKPOT만 담고 있는 TURN 정보로 활용될 경우, 이 데이터는 이전 TURN에 합산되어 사용되어야 하며, 별도의 TURN으로써 활용을 할 수 없도록 사용됩니다.
        /// </summary>
        protected virtual bool MakeExceptInfo(int turnIdx, BetResult value) {
            /* 만약 isjackpot인 데이터를 별도 데이터로 처리해야한다면?
             * return 을 true로 해주고, specialExceptTurn을 true로 바꿔줍니다.
             * 그러면 이후 TURN 관련 데이터를 생성할 때, 실제 생성해야하는 TURN 의 접근을 해당 TURN의 이전 데이터에서 true인 횟수를 제외하고 카운팅됩니다.
             * 
             * 예시 참고
             *  if (value.turn[turnIdx].isbonus || value.turn[turnIdx].isjackpot) {
                //맨 마지막 턴이 예외 턴일 경우에는 해당 데이터를 굳이 정리하지 않아도 됩니다.
                if (_exceptTurn.Length > turnIdx + 1) {
                    _exceptTurn[turnIdx + 1]++;
                }

                int targetIdx = turnIdx - GetExceptTotalTurn(turnIdx) - 1;
                _b1Prize[targetIdx] = value.turn[turnIdx].prize;
                _b1HitCount[targetIdx] = value.turn[turnIdx].symbols.ToList().FindAll(x => x == 1).Count;
                _b1HitPos[targetIdx] = value.turn[turnIdx].symbols;
                return true;
            }
             */

            return false;
        }

        /// <summary>
        /// TURN 데이터 중 가장 핵심인 히트 정보를 파싱하여 등록합니다.
        /// </summary>
        /// <param name="turnIdx">JSON에 접근하는 TURNIDX</param>
        protected virtual void MakeHitInfo(int turnIdx, BetResult value) {
            HitLineData[] hitLineData = TR.TryParseJObject<HitLineData[]>(value.turn[turnIdx].hitlines);
            int Length = hitLineData.Length;
            int targetIdx = turnIdx - GetExceptTotalTurn(turnIdx);
            _hitInfo[targetIdx] = new SlotHitInfo[Length];

            _resultSymbolNames[targetIdx] = GetResultSymbols(_symbol_string, targetIdx);

            List<SlotHitInfo[]> wayList = new List<SlotHitInfo[]>();

            //각 히트 정보마다 적절한 형태로 변환함
            for (int idx = 0; idx < Length; idx++) {
                if (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.LineGame) {
                    _hitInfo[targetIdx][idx] = new SlotHitInfo().ParseLineGameInfo(value.turn[turnIdx].hitlines[idx], Master_SlotGameBase.instance.Status.PayLine);
                } else if (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.WayGame) {
                    wayList.Add(new SlotHitInfo().ParseWayGameInfo(value.turn[turnIdx].hitlines[idx]));
                } else if (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.MegaWayGame) {
                    _hitInfo[targetIdx][idx] = new SlotHitInfo().ParseMegaWayGameInfo(value.turn[turnIdx].hitlines[idx]);
                }
            }

            if (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.WayGame)
                MergeWayHitInfo(wayList, targetIdx);

            SortHitInfo(targetIdx);

            //들어왔던 히트 정보를 전부 적절히 합쳐주는 부분
            _turnTotalHit[targetIdx] = new SlotHitInfo();

            if (_istumble[targetIdx] && IsLastTurn()) {
                _turnTotalHit[targetIdx].MergeHitInfo(_hitInfo[targetIdx], value.sum, Master_SlotGameBase.instance.Status.Width);
            } else {
                _turnTotalHit[targetIdx].MergeHitInfo(_hitInfo[targetIdx], value.turn[turnIdx].prize, Master_SlotGameBase.instance.Status.Width);
            }
        }

        /// <summary>
        /// 웨이에서 라인마다 개별로 조립된 당첨정보를 하나의 히트정보로 재조립하는 기능
        /// </summary>
        protected virtual void MergeWayHitInfo(List<SlotHitInfo[]> wayList, int turn) {
            if (wayList.Count > 0) {
                int totalCount = 0;
                foreach (var way in wayList) {
                    totalCount += way.Length;
                }
                _hitInfo[turn] = new SlotHitInfo[totalCount];

                int startIndex = 0;
                for (int i = 0; i < wayList.Count; i++) {
                    Array.Copy(wayList[i], 0, _hitInfo[turn], startIndex, wayList[i].Length);
                    startIndex += wayList[i].Length;
                }
            }
        }

        /// <summary>
        /// 심볼 리스트에서 Symbol_string 토대로 결과 심볼들을 돌려준다..
        /// </summary>
        protected virtual string[][] GetResultSymbols(string[][] _symbol_string, int _turnIdx) {
            string[][] resultSymbols = new string[Master_SlotGameBase.instance.Status.Width + Master_SlotGameBase.instance.Status.HorizontalReelCount][];

            for (int i = 0; i < Master_SlotGameBase.instance.Status.Width + Master_SlotGameBase.instance.Status.HorizontalReelCount; i++) {
                resultSymbols[i] = new string[Master_SlotGameBase.instance.Status.Height + Master_SlotGameBase.instance.Status.HorizontalReelCount];

                if (_h_reel.Length > 0) {
                    //추후 서버Json에서 가로릴 변경사항 있을 시 변경할 것 ( 가로릴1개 -> 복수개로 추가될 때 변경 )
                    for (int j = 0; j < _h_reel[_turnIdx].Length; j++) {
                        resultSymbols[i][j] = _h_reel[_turnIdx][j].ToUpper();
                    }
                }
            }

            int width = Master_SlotGameBase.instance.Status.Width;

            if (_h_reel.Length > 0) {
                for (int i = _h_reel[_turnIdx].Length; i < _symbol_string[_turnIdx].Length + _h_reel[_turnIdx].Length; i++) {
                    resultSymbols[i % Master_SlotGameBase.instance.Status.Width][i] = _symbol_string[_turnIdx][i].ToUpper();
                }
            } else {
                for (int i = 0; i < _symbol_string[_turnIdx].Length; i++) {
                    int columnIndex = i % width;
                    int rowIndex = i / width;
                    resultSymbols[columnIndex][rowIndex] = _symbol_string[_turnIdx][i].ToUpper();
                }
            }

            return resultSymbols;
        }

        /// <summary>
        /// 적절하게 HitInfo의 순서를 Sort해줍니다.
        /// </summary>       
        protected virtual void SortHitInfo(int turnIdx) {
            if (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.LineGame) {
                if (_hitInfo[turnIdx] != null && _hitInfo[turnIdx].Length > 1)
                    Array.Sort(_hitInfo[turnIdx], (a, b) => {
                        if (a.LineAndWay == -1) {
                            return 1;
                        }

                        if (b.LineAndWay == -1) {
                            return -1;
                        }

                        return a.LineAndWay - b.LineAndWay;
                    });
            } else if (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.WayGame) {
                if (_hitInfo[turnIdx] != null && _hitInfo[turnIdx].Length > 1)
                    Array.Sort(_hitInfo[turnIdx], (a, b) => {
                        if (a.LineAndWay == 0 || a.LineAndWay == -1) {
                            return 1;
                        }

                        if (b.LineAndWay == 0 || b.LineAndWay == -1) {
                            return -1;
                        }

                        return 0; // 기본적으로는 같은 값으로 처리하도록
                    });
            } else if (Master_SlotGameBase.instance.Status.GameRule == eSlotRule.MegaWayGame) {
                if (_hitInfo[turnIdx] != null && _hitInfo[turnIdx].Length > 1)

                    Array.Sort(_hitInfo[turnIdx], (a, b) => {
                        if (a.LineAndWay == 0 || a.LineAndWay == -1) {
                            return 1;
                        }

                        if (b.LineAndWay == 0 || b.LineAndWay == -1) {
                            return -1;
                        }

                        return 0; // 기본적으로는 같은 값으로 처리하도록
                    });
            }
        }

        /// <summary>
        /// 특정 symbol name 으로 개수를 가져옵니다.
        /// </summary>
        public virtual int GetSymbolCount(string[] symbolName) {
            int rv = 0;

            if (_resultSymbolNames.Length <= CurrentTurn) return 0;
            // 텀블 이후에 턴이 증가하여 또 들어와서 배열 범위를 벗어나기에 예외처리

            if (null == _resultSymbolNames[CurrentTurn]) {
                return 0;
            }

            foreach (string[] reels in _resultSymbolNames[CurrentTurn]) {
                foreach (string names in reels) {
                    foreach (string target in symbolName) {
                        if (names == target) {
                            rv++;
                        }
                    }
                }
            }

            return rv;
        }

        /// <summary>
        /// 특정 릴 인덱스에 있는 symbol name 만 반환한다.
        /// </summary>
        public virtual int GetSymbolReel(int reelIdx, string[] symbolName) {
            int rv = 0;

            for (int i = 0; i < _resultSymbolNames[_currentTurn][reelIdx].Length; i++)
                foreach (var target in symbolName) {
                    if (_resultSymbolNames[CurrentTurn][reelIdx][i] == target) {
                        rv++;
                    }
                }

            return rv;
        }
    }
}