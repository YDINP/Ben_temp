using UnityEngine;

namespace TEMP.Sound {
    public abstract class SoundLibrary : MonoBehaviour {
        [SerializeField] protected AudioClip[] defaultClips;
        public abstract AudioClip[] GetClips();
        protected virtual void Awake() {
            Global_Sound.RegisterLocalLibrary(this);
        }
    }
    public abstract class SoundLibraryWithAmbient : SoundLibrary {
        [Header("Ambient")]
        [SerializeField] AudioClip ambientClip;
        public AudioClip GetAmbientClip() {
            return ambientClip;
        }
    }
    public enum eSlot_Sound {
        #region BGM
        BGM_Stay,
        BGM_Normal,
        BGM_FreeGames,
        #endregion

        #region Normal
        SFX_NM_FreeGamesEnd,

        SFX_NM_NormalCoinUp,
        SFX_NM_NormalCoinUpEnd,

        SFX_NM_FreeCoinup,
        SFX_NM_FreeCoinUpEnd,

        SFX_NM_FreeGamesStart,
        SFX_NM_FreeGamesResult,

        SFX_NM_NormalSpinLooping,
        SFX_NM_NormalSpinStop,
        SFX_NM_TurboSpinStop,

        SFX_NM_FreeSpinLooping,
        SFX_NM_FreeSpinStop,
        SFX_NM_FreeTurboSpinStop,

        SFX_NM_FeatureCoinUp,
        SFX_NM_FeatureCoinUpEnd,

        SFX_NM_TumbleHit, // 텀블될 때 사운드
        SFX_NM_TumbleDrop, // 텀블된 후 심볼이 바닥에 닿을 때 사운드
        #endregion

        #region BigWin
        BGM_BigWin,
        Voice_BigWin,
        Voice_SuperWin,
        Voice_CrazyWin,
        Voice_InsaneWin,
        Voice_LegendaryWin,
        BigWinHit,
        BigWinCoinUp,
        BigWinCoinUpStop,
        #endregion

        #region Popup
        SFW_PP_Open,
        SFW_PP_Ok,
        SFW_PP_Cancle,
        SFW_PP_Transition,
        #endregion

        #region Share
        SFW_SH_MouseOver,
        SFW_SH_MouseClick,
        SFW_SH_SpinButton,
        SFW_SH_TabClick,
        SFW_SH_InputSpinButton,
        SFW_SH_PlayTabOverSound,
        #endregion

        MAGNETJACKPOTCHANCE, // 잭팟 찬스 팝업 시 사운드 재생

        DEFALUTSOUND_LENGTH
    }
}