using TEMP.Network;
using Newtonsoft.Json.Linq;
using System;

namespace TEMP.Slot.FiveBeastsOfMyth {

    public enum eFiveBeastsOfMythSlotEventType {
        None = eSlotEventType.SlotEventTypeCount,

        Select_FreeGame_in, // 프리스핀 Wild 선택 팝업 오픈
        Remain_FreeGames, // 프리스핀중 스캐터 히트 시 횟수 추가 팝업
        Select_Complete, // 선택지 완료 이벤트
        FreeGameStart, // 팝업이 닫히면서 게임을 시작 
        ShowMultipleEffect, // 멀티플 이펙트를 재생시킴

        MoveFly,
        ShowProgressiveJackpotMiniGame,
        ShowProgressiveJackpotResult,
        PlayTitleLight,
    }

    public class Master_FiveBeastsOfMyth : Master_MegaWaySlot {

        public static string slot_FiveBeastsOfMyth_version = "0.0.22";

        protected override void Awake() {
            base.Awake();
            slot_version = slot_FiveBeastsOfMyth_version;
        }

        protected override void InitStatus(Global_SlotCommonData.BetInit data) {
            _status = new SlotStatusFiveBeastsOfMyth(data, slotRule, isTumble);
        }

        protected override void InitVariable() {
            _variable = new SlotVariableFiveBeastsOfMyth();
        }

        protected override Global_SlotCommonData.BetInit ParseInitData(JToken result) {
            return TR.TryParseJObject<SlotStatusFiveBeastsOfMyth.FiveLionsMWBetInit>(result);
        }


        Action temp;

        public bool TrySelect_FiveBeastsOfMyth(int select, Action onEndFunc) {
            Select(select);

            temp = onEndFunc;

            return true;
        }

        protected override void SelectResponse(JToken result) {
            base.SelectResponse(result);

            temp?.Invoke();
        }
    }
}
