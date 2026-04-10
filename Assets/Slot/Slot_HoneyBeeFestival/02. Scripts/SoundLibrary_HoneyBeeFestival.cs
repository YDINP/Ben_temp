using TEMP.Sound;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TEMP.Slot.HoneyBeeFestival {
    public class SoundLibrary_HoneyBeeFestival : SoundLibrary {
        public override AudioClip[] GetClips() {
            return defaultClips;
        }
    }

    public enum eHBFSound {
        /// <summary> 스캐터 당첨 후 화면전환 된 후 바로재생 ( 보너스 게임 BGM ) </summary>
        BONUSROUND_BGM = eSlot_Sound.DEFALUTSOUND_LENGTH,
        /// <summary> 프리게임 진입 시 까지 계속 재생되다가 진입하면 정지 </summary>
        NORMAL_AMBIENCE,
        /// <summary> 1번릴 S1심볼 등장 시 재생 </summary>
        Scatter_Appear_1,
        /// <summary> 3번릴 S1심볼 등장 시 재생 </summary>
        Scatter_Appear_2,
        /// <summary> 5번릴 S1심볼 등장 시 재생 </summary>
        Scatter_Appear_3,
        /// <summary> 터보 또는 스킵으로 S1심볼 3개 등장 시 재생(기존 appear사운드 재생 X) </summary>
        Scatter_Turbo_Appear,
        /// <summary> 스캐터 3개 히트 시 재생 , 히트 연출 총 2번으로, 연출에 맞춰 2번 재생됨 </summary>
        Scatter_Hit,
        /// <summary> 1,3 릴에 스캐터 등장 -> 5번릴 스핀 시작 시 재생 ( 버닝연출 ) </summary>
        Burning,
        /// <summary> 스캐터 히트 후 화면 전환 시 / 보너스라운드 종료 후 화면 전환 시 / 프리스핀 종료 팝업 닫기 후 화면 전환 시 </summary>
        Transition,
        /// <summary> 프리게임 진입 후 종료팝업 닫기 전까지 재생 </summary>
        FREEGAMES_AMBIENCE,
        /// <summary> 와일드 심볼 랜덤으로 이동 후 멈췄을 때 재생 ( 여러개여도 1번만 재생 ) </summary>
        FREEGAMES_WILD_STOP,
        /// <summary> 프리게임 획득 팝업 등장 시 재생 </summary>
        FREEGAMES_START_POPUP,
        /// <summary> 숫자가 나오는 타이밍에 재생 </summary>
        BONUSROUND_COUNT,
        /// <summary> 모두 열기 버튼 클릭 시 재생 </summary>
        BONUSROUND_BEEHIVECLICK,
        /// <summary> 상단 UI에 숫자가 합산될 때 마다 재생 </summary>
        BONUSROUND_COUNT_SUM,
        /// <summary> 마지막 숫자 합산 1초후 재생되는 보너스 라운드 종료 사운드 </summary>
        BONUSROUND_END,
        /// <summary> WIld심볼 등장 시 스파인 연출에 재생되는 사운드 </summary>
        MULTIPLE,
        /// <summary> 빅윈 시 스파인 연출에 재생되는 사운드 </summary>
        CENTERANI,
    }
}