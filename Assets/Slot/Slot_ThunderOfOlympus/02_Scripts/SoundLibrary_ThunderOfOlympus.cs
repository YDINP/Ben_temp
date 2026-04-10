using TEMP.Sound;
using UnityEngine;

namespace TEMP.Slot.ThunderOfOlympus {
    public class SoundLibrary_ThunderOfOlympus : SoundLibrary {

        public override AudioClip[] GetClips() {
            return defaultClips;
        }

        public enum GOO_Sound {
            SCATTER_APPEAR_1 = eSlot_Sound.DEFALUTSOUND_LENGTH,
            SCATTER_APPEAR_2,
            SCATTER_APPEAR_3,
            SCATTER_APPEAR_4,
            SCATTER_APPEAR_5,
            SCATTER_APPEAR_6,

            SCATTER_HIT,

            ZeusHandUp,

            MULTIPLIER_APPEAR,

            MultiplierMove,
            MultiplierMerge,

            SumMultiplierMove,

            SymbolHit,

            TUMBLE_HIT_1,
            TUMBLE_HIT_2,

            FREEGAMES_POPUP_BGM,

            MULTIPLIER_ARREAR_READY,
        }
    }
}