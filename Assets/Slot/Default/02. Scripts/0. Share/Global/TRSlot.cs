using TEMP.Slot;
using System.Collections;
using UnityEngine;

namespace TEMP.Network {
    public class TRSlot : MonoBehaviour {
        // 심의용 URL
        //private static string serverDomain = "http://lnp.lnpgames.com:50750/";
        // 개발용 URL
        private static string serverDomain = "https://mag_server.lnpgames.com/";

        public static IEnumerator Init(int idx, int slotnum, string userToken, OnResponseSuccess cb) {
            Global_WebAPI request = new Global_WebAPI(serverDomain + "SlotBet/init")
            .AddField("useridx", idx)
            .AddField("slotnum", slotnum)
            .SendPostWebRequest();

            yield return TR.RequestRoutine(request, cb);
        }

        public static IEnumerator Bet(int idx, int slotnum, string userToken, int bpl, int payvalue, bool antebet, OnResponseSuccess cb) {
            Global_WebAPI request = new Global_WebAPI(serverDomain + "SlotBet/Bet")
            .AddField("useridx", idx)
            .AddField("slotnum", slotnum)
            .AddField("bpl", bpl)
            .AddField("payvalue", payvalue)
            .AddField("antebet", antebet ? 1 : 0)
            .AddField("userbalance", Master_SlotGameBase.instance.player.m_PlayerData.GameMoney.ToString())
            .SendPostWebRequest();

            yield return TR.RequestRoutine(request, cb);
        }

        public static IEnumerator FeatureBet(int idx, int slotnum, string userToken, int bpl, int payvalue, int itemid, long buycredit, OnResponseSuccess cb) {
            Global_WebAPI request = new Global_WebAPI(serverDomain + "SlotBet/Bet")
            .AddField("useridx", idx)
            .AddField("slotnum", slotnum)
            .AddField("bpl", bpl)
            .AddField("payvalue", payvalue)
            .AddField("buyfree", "1")
            .AddField("itemid", itemid)
            .AddField("buycredit", buycredit.ToString())
            .AddField("userbalance", Master_SlotGameBase.instance.player.m_PlayerData.GameMoney.ToString())
            .SendPostWebRequest();

            yield return TR.RequestRoutine(request, cb);
        }

        public static IEnumerator FeatureBonusBet(int idx, int slotnum, string userToken, int bpl, int payvalue, int itemid, long buycredit, OnResponseSuccess cb) {
            Global_WebAPI request = new Global_WebAPI(serverDomain + "SlotBet/Bet")
            .AddField("useridx", idx)
            .AddField("slotnum", slotnum)
            .AddField("bpl", bpl)
            .AddField("payvalue", payvalue)
            .AddField("buybonus", "2")
            .AddField("itemid", itemid)
            .AddField("buycredit", buycredit.ToString())
            .AddField("userbalance", Master_SlotGameBase.instance.player.m_PlayerData.GameMoney.ToString())
            .SendPostWebRequest();

            yield return TR.RequestRoutine(request, cb);
        }

        public static IEnumerator Select(int idx, int slotnum, string userToken, int bpl, int payvalue, int select, OnResponseSuccess cb) {
            Global_WebAPI request = new Global_WebAPI(serverDomain + "SlotBet/Select")
            .AddField("useridx", idx)
            .AddField("slotnum", slotnum)
            .AddField("bpl", bpl)
            .AddField("payvalue", payvalue)
            .AddField("select", select)
            .SendPostWebRequest();

            yield return TR.RequestRoutine(request, cb);
        }

        public static IEnumerator End(int idx, int slotnum, string userToken, OnResponseSuccess cb) {
            Global_WebAPI request = new Global_WebAPI(serverDomain + "SlotBet/End")
            .AddField("useridx", idx)
            .AddField("slotnum", slotnum)
            .SendPostWebRequest();

            yield return TR.RequestRoutine(request, cb);
        }
        
        public static IEnumerator History(int idx, int slotnum, string userToken, OnResponseSuccess cb) {
            Global_WebAPI request = new Global_WebAPI(serverDomain + "SlotBet/history")
            .AddField("useridx", idx)
            .AddField("slotnum", slotnum)
            .SendPostWebRequest();

            yield return TR.RequestRoutine(request, cb);
        }
        public static IEnumerator HistoryDetail(int idx, int slotnum, string userToken, string roundId, OnResponseSuccess cb) {
            Global_WebAPI request = new Global_WebAPI(serverDomain + "SlotBet/history_detail")
            .AddField("useridx", idx)
            .AddField("slotnum", slotnum)
            .AddField("usertoken", userToken)
            .AddField("roundId", roundId)
            .SendPostWebRequest();

            yield return TR.RequestRoutine(request, cb);
        }

        #region CHEAT 영역
        public static IEnumerator SetSymbolHit(int idx, int slotnum, string userToken, string row, string symbols, OnResponseSuccess cb) {
            Global_WebAPI request = new Global_WebAPI(serverDomain + "slotbet/setsymbolhit")
            .AddField("useridx", idx)
            .AddField("slotnum", slotnum)
            .AddField("usertoken", userToken)
            .AddField("row", row)
            .AddField("symbols", symbols)
            .SendPostWebRequest();

            yield return TR.RequestRoutine(request, cb);
        }

        public static IEnumerator SetFixed(int idx, int slotnum, string userToken, string _fixed, OnResponseSuccess cb) {
            Global_WebAPI request = new Global_WebAPI(serverDomain + "slotbet/fixed")
            .AddField("useridx", idx)
            .AddField("slotnum", slotnum)
            .AddField("usertoken", userToken)
            .AddField("fixed", _fixed)
            .SendPostWebRequest();

            yield return TR.RequestRoutine(request, cb);
        }

        public static IEnumerator SetFixedSpecial(int idx, int slotnum, string userToken, string fixedspecial, OnResponseSuccess cb) {
            Global_WebAPI request = new Global_WebAPI(serverDomain + "slotbet/fixed")
            .AddField("useridx", idx)
            .AddField("slotnum", slotnum)
            .AddField("usertoken", userToken)
            .AddField("fixedspecial", fixedspecial)
            .SendPostWebRequest();

            yield return TR.RequestRoutine(request, cb);
        }
        public static IEnumerator SetFixedSpecialList(int idx, int slotnum, string userToken, string fixedspeciallist, OnResponseSuccess cb) {
            Global_WebAPI request = new Global_WebAPI(serverDomain + "slotbet/fixed")
            .AddField("useridx", idx)
            .AddField("slotnum", slotnum)
            .AddField("usertoken", userToken)
            .AddField("fixedspeciallist", fixedspeciallist)
            .SendPostWebRequest();

            yield return TR.RequestRoutine(request, cb);
        }

        #endregion
    }
}
