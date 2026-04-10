using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TEMP.Slot.HoneyBeeFestival {

    public enum eHBFSlotEventType {
        NONE = eSlotEventType.SlotEventTypeCount,
        BONUS_START, //프리게임 전 보너스라운드에 진입합니다.
        BONUS_END, //프리게임 전 보너스라운드가 완료되었습니다.
        OnInitCharacterAction, // 캐릭터 애니메이션을 초기화합니다.
        OnPlayCharacterCenterAni, // 특정 배수 이상일 때 전조 애니메이션을 재생합니다.
        OnMultiCharacterAction, // 배수 심볼이 나올 때 같이 재생되는 연출
        OnMultiCharacterReelAction, // 배수 심볼이 특정 릴로 빨려들어가는 연출
        ShowReelBurningBee, // Wild심볼 등장 시 연출 중 릴 연출 나오도록
        EndReelidxBurning, // 특정 릴만 버닝 이펙트 종료
        ShowJackpot, // 잭팟 당첨 시 연출
    }

    public class Master_HoneyBeeFestival : Master_SlotGameBase {

        public static string slot_honeybeefestival_version = "0.0.26";

        protected override void Awake() {
            base.Awake();
            slot_version = slot_honeybeefestival_version;
        }

        protected override void InitStatus(Global_SlotCommonData.BetInit data) {
            _status = new HoneyBeeFestivalStatus(data, slotRule, isTumble);
        }

        protected override void InitVariable() {
            _variable = new HoneyBeeFestivalVariable();
        }
    }
}