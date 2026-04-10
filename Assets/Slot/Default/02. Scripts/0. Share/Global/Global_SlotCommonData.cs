using TEMP.Network;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace TEMP.Slot {
    public enum eSpinType {
        None = 0,
        Normal = 1 << 0,
        FreeSpin = 1 << 1,
        Respin = 1 << 2,
        LinkRespin = 1 << 3,
        BonusGame = 1 << 4,
        ExtendedLinkRespin = 1 << 5,
    }

    public enum eNumericType {
        Comma = 0,
        KR = 1,
    }

    public enum eSlotRule {
        None = 0,
        LineGame = 1,
        WayGame = 2,
        MegaWayGame = 3,
    }

    public enum eBigwinPopupType {
        None = 0,
        Big,
        Super,
        Crazy,
        Insane,
        Legendery,
    }

    public enum eBigWinShowType {
        None = 0, // 기본은 윈영역 재생 -> 빅윈팝업 재생 이다.
        Showboth, // 윈영역과 빅윈팝업 동시에 보여줌
    }

    public enum eReelStatus {
        None = 0, // None 상태
        Spinning, // 스핀도는중
        WaitForStop, //멈추기 전 대기 상황.
        WillEnd, // 멈춤 예약됨
    }
    public enum eCheckNextTurnType {
        ForceNextTurn = 0, //강제로 턴을 넘깁니다.
        HitAnimationEnd, //히트 애니메이션이 종료되었습니다.
        WinDescriptionEnd, //당첨금 상승 연출이 종료되었습니다.
    }


    #region 슬롯 데이터
    /// <summary>
    ///스핀버튼 상태제어 이넘
    /// </summary>
    public enum eButtonState_Slot {
        None = 0,
        CanSpin,
        CanSkip,
        AnimRemain,
        DoNothing,
    }

    public enum eDesciption_Slot {
        GoodLuck = 0,
        Betting,
        SpinForWin,
    }
    public enum InputSpin_Slot {
        None,
        clickBtn,
        spacebar,
    }

    /// <summary>
    ///가로/세로 구분되어있는 팝업 리스트입니다.
    /// </summary>
    public enum ePopupType_Slot {
        None,
        AutoSpin,
        Setting,
        BetDetail,
        PayTable,
        QuickSpin,
    }


    public enum eOrientationType {
        Landscape = 0,
        Portrait = 1 << 0,
    }

    public enum eShareJackpotType {
        Minor = 0,
        Major,
        Grand,
    }
    #endregion

    public class Global_SlotCommonData {
        /// <summary>
        /// 슬롯 엔진의 기본 버전입니다.
        /// </summary>
        public static string engine_Version = "1.2.132";

        /// <summary>
        /// 슬롯 머신의 기본 버전입니다.
        /// </summary>
        public static string machine_Version = "0.1.20";

        /// <summary>
        ///  SPIN TYPE ENUM
        ///  enum flag 형식으로 하나의 턴에 여러가지 스핀 타입이 동시에 존재할 수 있다.
        /// </summary>

        public class PoolObject : MonoBehaviour {

            public virtual void UnUse() { }
            public virtual void ReUse() { }
        }

        public class DescriptionInfo {
            // freespin 남은 개수 표기
            private bool _showFreespinCount = false;
            public bool ShowFreespinCount {
                get { return _showFreespinCount; }
                set { _showFreespinCount = value; }
            }
        }

        public class LimitMoney {
            public string mode;
            public int maxmul;
            public int antebetmaxmu;
        }

        public class BetInit {
            public string reeltype;
            public int width;
            public int height;
            public string[][] reel;
            public string[][] reelfree;
            public string[][] reelbuyfree;
            public string[][] reelantebet;
            public string[][] reelfreeantebet;
            public string[][] horizontal_reel;
            public string[][] horizontal_reel_free;
            public int[] bpl;
            public long multiplayerbet;
            public int wildmultiplier_add;
            public int[] payvalue;
            public int[] TotalBetIdx;
            public int[][] paylines;
            public long currentmoney;
            public string[] symbol;
            public PayData[] pay;
            public int bpp;
            public CashItemData[] cashitemdata;
            public JToken progressgame;
            public string[] tumbleexcept;
            public Antebet antebet;
            public LimitMoney[] limitmoney;
            public long[] share_jackpot;
            public long[] minbet;
            public string version;
            public string json_version;
        }

        public class Antebet {
            public long tb;
        }

        public class CashItemData {
            public int idx;
            public int id;
            public string name;
            public long unit_cost;
        }

        public class PayData {
            public long prize;
            public string method;
            public string[] line;
        }

        public class HitLineData {
            public long prize;
            public int lineidx;
            public int[] hitpos;
            public int[] symbols;
            public string[] hitsymbols;
        }

        public class HitWayData {
            public long prize;
            public int[] hitpos;
            public int way;
            public int baseway;
            public int hitSymbolCnt;
            public string[] hitsymbols;
        }

        public class OverSymbol {
            public int symbol_idx;
            public string symbol_name;
            public int[] position;
        }

        public class SlotHitInfo {
            public SlotHitInfo() {
                _hitSymbolCnt = 0;
            }

            //각 릴별 히트 정보를 bit array 로 변환해 들고잇는거
            protected int[] _bitwiseHitPos;

            public int[] BitwiseHitPos {
                get => _bitwiseHitPos;
                set => _bitwiseHitPos = value;
            }

            //이 히트 정보에서 당첨된 돈
            protected long _prize;

            public long Prize {
                get => _prize;
                set => _prize = value;
            }

            protected int _lineAndWay;

            public int LineAndWay {
                get => _lineAndWay;
                set => _lineAndWay = value;
            }


            //이 정보가 totalhit info 인가?
            protected bool _isTotalHitInfo;

            public bool IsTotalHitInfo {
                get => _isTotalHitInfo;
                set => _isTotalHitInfo = value;
            }

            //멀티 히트 여부 (_isTotalHitInfo = true 일 때만)
            protected bool _isMultiHit;

            public bool IsMultiHit {
                get => _isMultiHit;
                set => _isMultiHit = value;
            }

            protected int _hitSymbolCnt = 0;

            public int HitSymbolCnt {
                get => _hitSymbolCnt;
                set => _hitSymbolCnt = value;
            }

            protected string[] _hitSymbols = new string[0];

            public string[] HitSymbols {
                get => _hitSymbols;
                set => _hitSymbols = value;
            }

            /// <summary>
            /// 라인 게임 정보로 파싱 시도.
            /// note: 기존과 다르게 targetGame 을 인자로 안받는 이유는 display margin 이 필요 없어서.
            /// </summary>
            public SlotHitInfo ParseLineGameInfo(JToken token, int[][] payLines) {
                HitLineData lineHitInfo = TR.TryParseJObject<HitLineData>(token);
                return ParseLineGameInfoData(lineHitInfo, payLines);
            }

            public SlotHitInfo ParseLineGameInfoData(HitLineData lineHitInfo, int[][] payLines) {
                _bitwiseHitPos = lineHitInfo.hitpos;
                _hitSymbols = lineHitInfo.hitsymbols.Select((name) => name.ToLower()).ToArray();

                //라인 인덱스가 -1 인 경우에는 스크린 히트... 관련 처리
                if (lineHitInfo.lineidx != -1) {
                    for (int reelIdx = 0; reelIdx < _bitwiseHitPos.Length; reelIdx++) {
                        if (_bitwiseHitPos[reelIdx] == 1) {
                            _hitSymbolCnt++;
                            //row Index 를 bitwise 형태로 변환해서 저장한다.
                            _bitwiseHitPos[reelIdx] = (int)Math.Pow(2, payLines[lineHitInfo.lineidx][reelIdx]);
                        }
                    }
                }

                _prize = lineHitInfo.prize;
                _lineAndWay = lineHitInfo.lineidx;
                _isTotalHitInfo = false;
                return this;
            }

            /// <summary>
            /// 일반 웨이 데이터로 변환 / way 수에 맞춰서 라인으로 변경해줍니다.
            /// </summary>
            public SlotHitInfo[] ParseWayGameInfo(JToken token) {
                HitWayData wayHitInfo = TR.TryParseJObject<HitWayData>(token);
                return ParseWayGameInfoData(wayHitInfo);
            }

            public SlotHitInfo ParseWayGameInfo(HitWayData wayData) {
                _bitwiseHitPos = wayData.hitpos;
                _prize = wayData.prize;
                _lineAndWay = wayData.baseway;
                _hitSymbols = wayData.hitsymbols.Select((name) => name.ToLower()).ToArray();

                for (int reelIdx = 0; reelIdx < _bitwiseHitPos.Length; reelIdx++) {
                    if (0 < _bitwiseHitPos[reelIdx]) {
                        _hitSymbolCnt += BitCnt(_bitwiseHitPos[reelIdx]);
                    }
                }

                _isTotalHitInfo = false;

                return this;
            }

            /// <summary>
            /// 해당 데이터를 기반으로 1개의 hitInfo가 아닌, 배열을 만들어 반환해야 합니다.
            /// </summary>
            public SlotHitInfo[] ParseWayGameInfoData(HitWayData wayData) {
                _bitwiseHitPos = wayData.hitpos;
                _lineAndWay = wayData.way;

                List<SlotHitInfo> slotHitInfoArr = new List<SlotHitInfo>();
                int[][] hitBitArr = new int[_bitwiseHitPos.Length][];


                for (int reelIdx = 0; reelIdx < _bitwiseHitPos.Length; reelIdx++) {
                    if (0 < _bitwiseHitPos[reelIdx]) {
                        hitBitArr[reelIdx] = GetBit(_bitwiseHitPos[reelIdx]);
                    } else {
                        hitBitArr[reelIdx] = new int[] { 0 };
                    }
                }

                int[] arrIdx = new int[hitBitArr.Length];

                //각각의 배열을 돌면서, 신규 배열을 생성합니다.
                while (true) {
                    bool finish = false;

                    int[] newBitArr = new int[hitBitArr.Length];
                    for (int i = 0; i < hitBitArr.Length; i++) newBitArr[i] = hitBitArr[i][arrIdx[i]];

                    SlotHitInfo hitInfo = new SlotHitInfo();
                    hitInfo._bitwiseHitPos = newBitArr;
                    hitInfo._prize = wayData.prize / (wayData.way == 0 ? 1 : wayData.way);
                    hitInfo._isTotalHitInfo = false;
                    hitInfo._hitSymbols = wayData.hitsymbols.Select((name) => name.ToLower()).ToArray();
                    slotHitInfoArr.Add(hitInfo);

                    for (int j = hitBitArr.Length - 1; j >= 0; j--) {
                        if (hitBitArr[j].Length - 1 == arrIdx[j]) {
                            if (j == 0) finish = true;
                            arrIdx[j] = 0;
                        } else {
                            arrIdx[j]++;
                            break;
                        }
                    }

                    if (finish) break;
                }

                _prize = wayData.prize;
                _hitSymbols = wayData.hitsymbols.Select((name) => name.ToLower()).ToArray();
                _isTotalHitInfo = false;

                return slotHitInfoArr.ToArray();
            }

            private int[] GetBit(int bit) {
                int[] hitRow = new int[32]; // Assuming 32-bit integer, adjust as needed
                int row = 0;
                int index = 0;

                while (bit != 0) {
                    if ((bit & 1) == 1) {
                        hitRow[index] = (int)Math.Pow(2, row);
                        index++;
                    }

                    row++;
                    bit >>= 1;
                }

                // Truncate the array to remove unused elements
                Array.Resize(ref hitRow, index);
                return hitRow;
            }

            /// <summary>
            /// 메가웨이 게임 정보로 파싱 시도.
            /// </summary>
            public SlotHitInfo ParseMegaWayGameInfo(JToken token) {
                HitWayData wayHitInfo = TR.TryParseJObject<HitWayData>(token);
                return ParseMegaWayGameInfoData(wayHitInfo);
            }

            public SlotHitInfo ParseMegaWayGameInfoData(HitWayData wayData) {
                _bitwiseHitPos = wayData.hitpos;
                _prize = wayData.prize;
                _lineAndWay = wayData.baseway;
                _hitSymbols = wayData.hitsymbols.Select((name) => name.ToLower()).ToArray();

                for (int reelIdx = 0; reelIdx < _bitwiseHitPos.Length; reelIdx++) {
                    if (0 < _bitwiseHitPos[reelIdx]) {
                        _hitSymbolCnt += BitCnt(_bitwiseHitPos[reelIdx]);
                    }
                }

                _isTotalHitInfo = false;

                return this;
            }

            protected int BitCnt(int bit) {
                int cnt = 0;
                while (bit != 0) {
                    cnt += bit & 1;
                    bit >>= 1;
                }
                return cnt;
            }

            /// <summary>
            /// Total hit 계산을 위해 다른 슬롯 인포들 끼리 합쳐주는 부분
            /// </summary>
            public virtual void MergeHitInfo(SlotHitInfo[] hitInfo, long prize, int reelCount) {
                _bitwiseHitPos = new int[reelCount];
                for (int reelIdx = 0; reelIdx < reelCount; reelIdx++) {
                    int hitEachReel = 0;

                    if (hitInfo != null) {
                        for (int infoIdx = 0; infoIdx < hitInfo.Length; infoIdx++) {
                            _hitSymbols = _hitSymbols.Concat(hitInfo[infoIdx].HitSymbols).ToArray();
                            int hitposLength = hitInfo[infoIdx]._bitwiseHitPos.Length;
                            if (hitposLength <= reelIdx) {
                                continue;
                            }

                            hitEachReel = hitEachReel | hitInfo[infoIdx]._bitwiseHitPos[reelIdx];
                        }
                    }

                    _bitwiseHitPos[reelIdx] = hitEachReel;
                }

                _prize = prize;
                _lineAndWay = -1;
                _isTotalHitInfo = true;
                _isMultiHit = hitInfo?.Length > 1;
            }
        }
        /// <summary>
        /// 현재 인터넷 연결 여부를 체크합니다. (서버문제인지 인터넷연결문제인지 구분 가능)
        /// </summary>
        /// <returns></returns>
        public static IEnumerator ChkNetWork(Action<bool> action, float waitTime) {
            //if (Application.internetReachability.Equals(NetworkReachability.NotReachable)) {
            //	action(false);
            //	yield break;
            //}

#if !UNITY_WEBGL
            Ping p = new Ping("8.8.8.8");

            float time = 0;

            while (p.isDone == false) {
                time += Time.deltaTime;

                if (time > waitTime) {
                    action(false);
                    yield break;
                }

                yield return null;
            }
            action(true); //핑 연결 성공		
#else
            yield return null;  
     
#endif
    }



    /**
     * 한번 BET 시 콜백 JSON DATA
     */
    public class BetResult {
            public TurnData[] turn;
            public long sum;
            public long lastmoney;
            public long currentmoney;
            public int bpl;
            public long payvalue;
            public long totalbet;
            public long paysum;
            public bool buyfreespin;
            public bool buybonus;
            public long buytb;
            public bool select;
            public long[] before_share_jackpot;
            public long[] after_share_jackpot;
        }

        public class TurnData {
            public int[] top;
            public int top_horizontal = -1;
            public bool isfree;
            public bool isbonus;
            public bool isjackpot;
            public bool istumble;
            public string gamereel;
            public int[] symbols;
            public string[] symbols_string;
            public string[] hreel_string;
            public OverSymbol[] over_symbol;
            public long summul;
            public JToken hitlines;
            public long prize;
            public int freespin;
            public bool exitgame;
            /// <summary> [메가웨이] </summary>
            public int[] randreel;
            /// <summary> [텀블] 텀블이 이루어진이후에 스캐터가 당첨된 경우 </summary>
            public bool isscat;
            /// <summary> [텀블] 텀블이 끝났을때를 나타냄 </summary>
            public bool istumbleend;
        }

        public class SlotHistoryDataList {
            public SlotHistoryData[] historys;
        }
        public class SlotWinInfo {
            public static int[] _bigWinThreshold { get; private set; } = new int[] { 30, 50, 100, 200, 300 };
            private static int[] IndividualBigWinSoundsDuration = new int[] { 12, 20, 30, 40, 50 };

            //당첨금액
            private long _prize;
            public long Prize {
                get { return _prize; }
            }

            //피쳐 당첨 히트 여부
            private bool _hitFeature;
            public bool HitFeature {
                get { return _hitFeature; }
            }

            private string _hitFeatureSymbolName;

            public string HitFeatureSymbolName {
                get { return _hitFeatureSymbolName; }
            }

            //WIN 당시의 턴
            private int _turn;
            public long Turn {
                get { return _turn; }
            }

            //TOTALBET 의 몇배?
            private int _tbRate;
            public int TbRate {
                get { return _tbRate; }
            }

            //빅윈 단계 (0: 없음, 1: 빅윈 2: 슈퍼윈 .. )
            private eBigwinPopupType _bigWinIndex;
            public eBigwinPopupType BigWinIndex {
                get { return _bigWinIndex; }
                set { _bigWinIndex = value; }
            }
            //빅윈 보여줄 타입
            private eBigWinShowType _bigWinShowType = eBigWinShowType.None;
            public eBigWinShowType BigWinShowType {
                get { return _bigWinShowType; }
                set { _bigWinShowType = value; }
            }

            //윈영역에 이전 금액과 비교에 이 윈금액을 더해줄 것인가.
            //기본은 이전에 그냥 더해주지만 false 로 내리면 0으로 초기화.
            private bool _isAccumulate = false;
            public bool IsAccumulate {
                get { return _isAccumulate; }
                set { _isAccumulate = value; }
            }

            //true일 경우 당첨금 올라가는 연출 없이, 바로 당첨금을 보여줍니다.
            private bool _noAnimation = false;
            public bool NoAnimation {
                get { return _noAnimation; }
                set { _noAnimation = value; }
            }

            // 윈영역 보여줄때 체크해줘야하는 부분 정보
            private DescriptionInfo _showInfo = new DescriptionInfo();
            public DescriptionInfo ShowInfo {
                get { return _showInfo; }
            }

            // 지정된 시간만큼 당첨금 시간을 보여주고 싶을 때만 사용합니다. (현재 엔진에는 관련 대응 미포함)
            private float _targetTime = -1;
            public float TargetTime {
                get { return _targetTime; }
            }

            public SlotWinInfo() {
                BigWinIndex = 0;
            }

            public static void SetbigwinThreshold(int[] bigwinThreshold) {
                _bigWinThreshold = bigwinThreshold;
            }

            public static SlotWinInfo CalculateWinInfo(long totalBet, long prize, bool hasFeature, string hitFeatureSymbolName, int turn) {
                SlotWinInfo rv = new SlotWinInfo();

                rv._prize = prize;
                rv._tbRate = (int)(prize / totalBet);
                rv._bigWinIndex = GetBigWinIndex(rv._tbRate);
                rv._hitFeature = hasFeature;
                rv._hitFeatureSymbolName = hitFeatureSymbolName;
                rv._turn = turn;

                return rv;
            }

            /// <summary>
            /// targetTime이 존재하는 경우에만 사용합니다.
            /// </summary>
            public static SlotWinInfo CalculateWinInfo(long totalBet, long prize, bool hasFeature, string hitFeatureSymbolName, int turn, float targetTime) {
                SlotWinInfo rv = new SlotWinInfo();

                rv._prize = prize;
                rv._tbRate = (int)(prize / totalBet);
                rv._bigWinIndex = GetBigWinIndex(rv._tbRate);
                rv._hitFeature = hasFeature;
                rv._hitFeatureSymbolName = hitFeatureSymbolName;
                rv._turn = turn;
                rv._targetTime = targetTime;

                return rv;
            }

            public static eBigwinPopupType GetBigWinIndex(int tbRate) {
                int rv = 0;

                for (; rv < _bigWinThreshold.Length; rv++) {
                    if (tbRate < _bigWinThreshold[rv]) {
                        break;
                    }
                }

                return (eBigwinPopupType)rv;
            }

            public static decimal GetBigwinSpeed(SlotWinInfo winInfo) {
                long timesTotalBet = winInfo.Prize / Master_SlotGameBase.instance.Variable.GetTotalBet() * 100 / 100;
                return winInfo.BigWinIndex == 0 ? 1 : (decimal)IndividualBigWinSoundsDuration[(int)winInfo.BigWinIndex - 1] / timesTotalBet;
            }
        }
        public static string CommaString(long value, bool onlyKRData = false) {
            if (onlyKRData) {
                return Regex.Replace(value.ToString(), @"(\d)(?=(\d{3})+$)", "$1,");
            }
            return Regex.Replace((value * Master_SlotGameBase.instance.Variable.GetCoinValue()).ToString(), @"(\d)(?=(\d{3})+$)", "$1,");
        }
        public static bool HasFlag(int compareEnum, int flag) {
            return (compareEnum & flag) == flag;
        }
        public static bool[] ToBooleanArray(int target, int maxLength = 0) {
            string str = Convert.ToString(target, 2);
            bool[] rv = new bool[str.Length];

            for (int idx = 0; idx < str.Length; idx++) {
                rv[idx] = str[idx].ToString() == "1";
            }

            Array.Reverse(rv);

            if (0 != maxLength) {
                for (int idx = rv.Length; idx < maxLength; idx++) {
                    rv[idx] = false;
                }
            }

            return rv;
        }
        public static int power_of_two(int num) {
            if (num == 1) return 0;

            var i = 1;
            while (true) {
                if (num == Math.Pow(2, i)) return i;
                i++;
            }
        }
    }
}
