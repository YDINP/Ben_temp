using TEMP.Sound;
using UnityEngine;

namespace TEMP.Slot.FiveBeastsOfMyth {
    public class SoundLibrary_FiveBeastsOfMyth : SoundLibrary {
        public override AudioClip[] GetClips() {
            return defaultClips;
        }
    }

    public enum eFiveBeastsOfMythSound {
        Symbol_Hit_1 = eSlot_Sound.DEFALUTSOUND_LENGTH, // 히트 연출 후 심볼 터지는 연출 시 재생 ( 1부터 10까지 순서대로 나옴 , 초기화 X )
        Symbol_Hit_2,
        Symbol_Hit_3,
        Symbol_Hit_4,
        Symbol_Hit_5,
        Symbol_Hit_6,
        Symbol_Hit_7,
        Symbol_Hit_8,
        Symbol_Hit_9,
        Symbol_Hit_10,
        Symbol_Hit_DROP, // 텀블 후 심볼이 릴 바닥에 닿을 때 재생
        P1_Hit, // P1 심볼 히트 연출 시 재생 ( 와일드 히트 사운드와 동일 사운드로 중복 재생 시 둘중 1개만 재생됨 )
        P2_Hit, // P2 심볼 히트 연출 시 재생
        WILD_APPEAR, // 와일드 심볼 등장 시 재생
        WILD_HIT, // 와일드 심볼 히트 시 재생 ( P1 히트 사운드와 동일 사운드로 중복 재생 시 둘중 1개만 재생됨 )
        WILD_Random_Multipier, // 와일드 랜덤 배수가 화면에 노출될 때 재생
        SCATTER_Appear_1, // 스캐터 당첨 기대감이 남아 있을 때 재생
        SCATTER_Appear_2,
        SCATTER_Appear_3,
        SCATTER_Appear_4,
        SCATTER_Appear_5,
        SCATTER_Appear_6,
        SCATTER_HIT, // 스캐터 히트 시 재생 ( 스캐터 당첨 코인업 사운드는 5LIONSMEGAWAYS_FREEGAMES_COINUP, 5LIONSMEGAWAYS_FREEGAMES_COINUP_STOP이 재생되야 함.)
        FreeGames_Select_Transition, // 스캐터 당첨 후 프리게임 선택 화면 전환 시 재생
        FreeGames_EndPopup_CoinUp, // 프리스핀 종료 팝업 코인업 사운드 ( 해당 사운드 길이와 코인업 시간이 동일 = 코인연출 중간부터 시작되야함. )
        FreeGames_Select_Mystery_Spin, // 중앙 미스터리 선택 시 재생
        FreeGames_Select_Mystery_Stop_1, // 중앙 미스터리 '무료스핀횟수' 정지 시 재생
        FreeGames_Select_Mystery_Stop_2, // 중앙 미스터리 '배수' 정지 시 재생
        FreeGames_Select_Mystery_Correct_1, // 프리게임 선택 완료 후 사자 연출 시 재생
        FreeGames_Select_Mystery_Correct_2, // 프리게임 선택 완료 후 사자 연출 완료 후 재생
        FreeGames_Transition, // 선택 완료 후 화면 전환 시 재생 ( 사자 화면 )
        FreeGames_Select_BGM, // 프리게임 선택 BGM
        FreeGames_Start_Popup_BGM, // 프리게임 시작 직전 팝업 BGM
        CENTERANI, // 큰 금액 당첨 전 연출에 재생되는 사운드
    }
}