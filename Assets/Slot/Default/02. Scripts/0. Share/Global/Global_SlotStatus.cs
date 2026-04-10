using TEMP.Network;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot {
    /// <summary>
    /// 슬롯의 변치 않는 데이터를 저장해둡니다.
    /// ex) 릴 구조, 슬롯 배팅 정보, 버전, 타입 등등.. 절대 변하지 않은 상수 정보들
    /// </summary>
    public class Global_SlotStatus {

        public readonly int Width;

        public readonly int Height;

        public readonly int[] BplList;

        public readonly bool IsTumble;

        public readonly LimitMoney[] Limitmoney;

        // ALLWays 슬롯에서 사용하는 라인 수
        public readonly long Bpp;

        // 피쳐 구매 관련 기능
        public readonly CashItemData[] CashItemData;

        public readonly long Multiplayerbet;

        /// <summary>
        /// 와일드의 계산 방식이 곱연산인지, 합연산인지를 구분하는 상태값입니다.
        /// <br> 0(or 빈값)인 경우에는 곱연산으로 처리되며, 1인 경우에는 합연산으로 처리됩니다.</br>
        /// </summary>
        public readonly int WildMultiplier_Add;

        //payValue 목록
        public readonly int[] CoinValueList;

        //TotalBetCoinValue 목록
        public readonly long[] TotalbetByCoinValueList;

        /// <summary>
        /// 가능한 hit 라인 개수. line 게임에서만 사용
        /// </summary>
        public readonly int HittableLineCount;

        public readonly eSlotRule GameRule;

        public readonly int[][] PayLine;

        // 노말 릴 심볼 리스트.
        public readonly string[][] NormalSymbolList;

        // 프리스핀 릴 심볼 리스트.
        public readonly string[][] FreeSymbolList;

        // 바이프리스핀 릴 심볼 리스트.
        public readonly string[][] BuyFreeSymbolList;

        // 이 슬롯에서 사용되는 심볼들의 이름 리스트
        public readonly string[] Symbols;

        public JToken originProgressGame;
        public BetResult ProgressGame;

        //텀블기능이 있는 슬롯일 때 텀블에서 제외할 심볼 리스트
        public readonly string[] TumbleExcept;

        /// <summary>  
        /// /// 앤티벳TB
        /// </summary>
        public readonly long AnteBet;

        // 앤티벳 노멀 심볼 리스트
        public readonly string[][] AntebetSymbolList;

        // 앤티벳 프리 심볼 리스트
        public readonly string[][] AntebetFreeSymbolList;

        // 앤티벳 바이프리스핀 릴 심볼 리스트.
        public readonly string[][] AnteBetBuyFreeSymbolList;

        // 가로 릴
        public readonly string[][] Horizontal_reel_SymbolList;
        // 가로 릴
        public readonly string[][] Horizontal_reel_FreeSymbolList;
        // 가로 릴
        public readonly string[][] Horizontal_reel_BuyFreeSymbolList;

        // 잭팟 데이터
        public readonly long[] share_jackpot;
        // 잭팟 활성화 최소 베팅 사이즈 ( 순서대로 major, mega, grand )
        public readonly long[] minbet;

        protected BetInit _initData;

        public readonly int HorizontalReelCount;
        //버전
        public readonly string ServerVersion;

        public readonly string JsonVersion;

        public Global_SlotStatus(BetInit data, eSlotRule gameRule, bool isTumble) {
            ServerVersion = data.version;
            JsonVersion = data.json_version;

            IsTumble = isTumble;

            BplList = data.bpl;
            Multiplayerbet = data.multiplayerbet;
            WildMultiplier_Add = data.wildmultiplier_add;
            CoinValueList = data.payvalue;
            List<long> TotalbetByCoinValueArray = new List<long>();

            Width = data.width;
            Height = data.height;
            GameRule = gameRule;
            NormalSymbolList = data.reel;
            FreeSymbolList = data.reelfree;
            BuyFreeSymbolList = data.reelbuyfree;
            Symbols = data.symbol;
            Bpp = data.bpp;
            Limitmoney = data.limitmoney;
            CashItemData = data.cashitemdata;

            if (data.progressgame != null) {
                originProgressGame = data.progressgame;
                ProgressGame = TR.TryParseJObject<BetResult>(data.progressgame);
            }
            TumbleExcept = data.tumbleexcept != null ? data.tumbleexcept : null;
            //현재 슬롯에서는 앤티벳 기능을 사용하지않음 //AnteBet = data.antebet != null ? data.antebet.tb : 0;
            AnteBet = 0;
            AntebetSymbolList = data.reelantebet;
            AntebetFreeSymbolList = data.reelfreeantebet;
            Horizontal_reel_SymbolList = data.horizontal_reel;
            Horizontal_reel_FreeSymbolList = data.horizontal_reel_free;

            if (gameRule == eSlotRule.LineGame) {
                HittableLineCount = data.paylines.Length;
                PayLine = data.paylines;
            } else if (gameRule == eSlotRule.WayGame || gameRule == eSlotRule.MegaWayGame) {
                HittableLineCount = data.bpp;
            }

            HittableLineCount = (int)data.multiplayerbet;

            for (int i = 0; i < BplList.Length; i++) {
                for (int j = 0; j < CoinValueList.Length; j++) {
                    long bet = BplList[i] * HittableLineCount * CoinValueList[j];
                    if (!TotalbetByCoinValueArray.Contains(bet)) TotalbetByCoinValueArray.Add(bet);
                }
            }

            TotalbetByCoinValueList = TotalbetByCoinValueArray.ToArray();

            Array.Sort(TotalbetByCoinValueList, (a, b) => {
                return (int)(a - b);
            });

            share_jackpot = data.share_jackpot;
            minbet = data.minbet;

            _initData = data;
        }


        public long GetMaxBetWithCoinValue() {
            if (AnteBet != 0) return (long)(TotalbetByCoinValueList[TotalbetByCoinValueList.Length - 1] + TotalbetByCoinValueList[TotalbetByCoinValueList.Length - 1] * 0.01 * AnteBet);
            return TotalbetByCoinValueList[TotalbetByCoinValueList.Length - 1];
        }

        public long GetMinGetWithCoinValue() {
            return TotalbetByCoinValueList[0];
        }

        /// <summary>
        /// 해당 심볼이 페이를 가지고 있는지를 체크합니다.
        /// 스캐터가 페이를 가지고 있지 않은 경우 히트 루프 연출에 강제로 추가합니다.
        /// </summary>
        /// <param name="symbolName"></param>
        /// <returns></returns>
        public bool HasFeatureSymbolPay(string symbolName) {
            for (int i = 0; i < _initData.pay.Length; i++) {
                if (_initData.pay[i].line[0] == symbolName) return true;
            }

            return false;
        }

        public long GetPayData(string[] symbolName) {
            for (int i = 0; i < _initData.pay.Length; i++) {
                if (_initData.pay[i].line.Length == symbolName.Length && _initData.pay[i].line[0] == symbolName[0]) {
                    return _initData.pay[i].prize * Master_SlotGameBase.instance.Variable.GetBPL();
                }
            }

            return 0;
        }

        public long GetBuyFeatureCost(int idx = 0) {
            return CashItemData[idx].unit_cost;
        }

        public int GetBuyFeatureID(int idx = 0) {
            return CashItemData[idx].id;
        }
    }
}
