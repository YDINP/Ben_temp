using TEMP.Network;
using Newtonsoft.Json.Linq;
using UnityEngine;
using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot.ThunderOfOlympus {
    public enum eThunderOfOlympusSlotEventType {
        NONE = eSlotEventType.SlotEventTypeCount,

        GOOChangeIngameObj,
        OnTryZeusAction,
        OnInitZeusAction,
        OnHideZeus,
        OnUpdateMultiplySum,

        OnShowHitAmount,
    }

    [DefaultExecutionOrder(-1)]
    public class Master_ThunderOfOlympus : Master_SlotGameBase {
        public static string slot_ThunderOfOlympus_version = "0.0.51";

        protected override void Awake() {
            base.Awake();
            slot_version = slot_ThunderOfOlympus_version;
        }

        protected override void InitStatus(BetInit data) {
            _status = new ThunderOfOlympusStatus(data, slotRule, isTumble);
        }

        protected override void InitVariable() {
            _variable = new ThunderOfOlympusVariable();
        }

        protected override BetResult ParseBetResult(JToken result) {
            BetResult temp = TR.TryParseJObject<ThunderOfOlympusBetResult>(result);
            temp.turn = (temp as ThunderOfOlympusBetResult).turn;
            return temp;
        }

    }
}
