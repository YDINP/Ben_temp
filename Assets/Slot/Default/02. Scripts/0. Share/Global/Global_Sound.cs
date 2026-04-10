using DG.Tweening;
using System.Collections;
using System.Linq.Expressions;
using TEMP.Slot;
using UnityEngine;

namespace TEMP.Sound {
    public class Global_Sound : MonoBehaviour {
        public static Global_Sound instance;

        [SerializeField] protected AudioSource ambientPlayer;
        [SerializeField] protected AudioSource[] bgmPlayer;   //Background Music      : 브금
        [SerializeField] protected AudioSource[] sfxPlayer;   //Sound Effects         : 단발성 이펙트
        [SerializeField] protected AudioSource[] hpePlayer;   //High Priority Effects : 사운드 길이가 좀 길거나 중요한 것. 루프재생 및 원할 때 재생중지하는 기능 제공
        [SerializeField] protected AudioSource[] voicePlayer;

        private int currentBgmPlayerIndex = -1;
        private int currentSfxPlayerIndex = -1;
        private int currentVoicePlayerIndex = -1;
        private int currentHpePlayerIndex = -1;

        private bool isPause = false;
        private bool isBgmMute = false;
        private bool isSfxMute = false;


        #region Option
        public void SetActiveBGM(bool isActive) {
            for (int i = 0; i < bgmPlayer.Length; i++) {
                bgmPlayer[i].mute = !isActive;
            }
            ambientPlayer.mute = !isActive;
            isBgmMute = !isActive;
        }
        public void SetActiveSFX(bool isActive) {
            for (int i = 0; i < sfxPlayer.Length; i++) {
                sfxPlayer[i].mute = !isActive;
            }
            for (int i = 0; i < hpePlayer.Length; i++) {
                hpePlayer[i].mute = !isActive;
            }
            isSfxMute = !isActive;
        }
        public void SetActiveVOICE(bool isActive) {
            for (int i = 0; i < voicePlayer.Length; i++) {
                voicePlayer[i].mute = !isActive;
            }
        }
        #endregion

        protected static AudioClip[] localClips;          //공용 글로벌 사운드가 아닌 해당 씬에서만 사용될 사운드 클립들

        /// <summary>
        /// 개별 클립에대한 정보를 반환받기위해서 읽기전용으로 접근가능하게 설정된 변수입니다. (클립 종류, 사운드 길이 등...)
        /// </summary>
        public AudioClip[] GetClips => localClips;

        public static void RegisterLocalLibrary(SoundLibrary localLibrary) {
            localClips = localLibrary.GetClips();
            if (localLibrary is SoundLibraryWithAmbient) {
                instance.ambientPlayer.clip = (localLibrary as SoundLibraryWithAmbient).GetAmbientClip();
                instance.ambientPlayer.Play();
            }
        }
        private void Awake() {
            instance = this;
            if (bgmPlayer.Length == 0) { Debug.LogError("BGM Player does not assigned"); }
            if (sfxPlayer.Length == 0) { Debug.LogError("SFX Player does not assigned"); }
            if (hpePlayer.Length == 0) { Debug.LogError("HPE Player does not assigned"); }
#if UNITY_WEBGL
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.Web_EnablePage, OnEnablePage);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.Web_DisablePage, OnDisablePage);
#endif

            try {
                var Asset = Global_AssetBundleManager.LoadSceneAsset();
                if (Asset == null) {
                    Debug.Log("에셋 번들이 로드되지 않았습니다.");
                    return;
                }

                GameObject gameobject = Asset.LoadAsset<GameObject>("SoundLibrary_SLOT");

                if (gameobject != null)
                    Instantiate(gameobject, transform);
                else
                    Debug.Log("로드된 사운드가 없습니다!");
            } catch {
                Debug.Log("에셋 번들이 로드되지 않았습니다.");
            }

            isBgmMute = (PlayerPrefs.HasKey("Music") ? PlayerPrefs.GetInt("Music") == 0 : false);
            isSfxMute = (PlayerPrefs.HasKey("Sound") ? PlayerPrefs.GetInt("Sound") == 0 : false);
        }

        #region Interface
        private System.Enum _currentBGM;
        public System.Enum CurrentBGM() {
            return _currentBGM;
        }

        private System.Enum _currentOverlayBGM;
        public System.Enum CurrentOverlayBGM() {
            return _currentOverlayBGM;
        }
        #region 웹 대응
#if UNITY_WEBGL
        /// <summary>
        /// 웹상에서 해당 페이지 활성화된 경우에 호출됩니다.
        /// </summary>
        private void OnEnablePage() {
            for (int i = 0; i < bgmPlayer.Length; i++) {
                bgmPlayer[i].UnPause();
                bgmPlayer[i].mute = isBgmMute;
            }
            for (int i = 0; i < sfxPlayer.Length; i++) {
                sfxPlayer[i].UnPause();
                sfxPlayer[i].mute = isSfxMute;
            }
            for (int i = 0; i < hpePlayer.Length; i++) {
                hpePlayer[i].UnPause();
                hpePlayer[i].mute = isSfxMute;
            }
            isPause = false;
            Debug.Log("최종 실행 확인 :: 사운드 재실행");
        }

        /// <summary>
        /// 웹상에서 해당 페이지가 비활성화된 경우 호출됩니다.
        /// </summary>
        private void OnDisablePage() {
            for (int i = 0; i < bgmPlayer.Length; i++) {
                bgmPlayer[i].Pause();
                bgmPlayer[i].mute = true;
            }
            for (int i = 0; i < sfxPlayer.Length; i++) {
                sfxPlayer[i].Pause();
                sfxPlayer[i].mute = true;
            }
            for (int i = 0; i < hpePlayer.Length; i++) {
                hpePlayer[i].Pause();
                hpePlayer[i].mute = true;
            }
            isPause = true;
            Debug.Log("최종 실행 확인 :: 사운드 일시정지");
        }
#endif
        #endregion
        public void PlayBGM(System.Enum index) {
            if (isPause) return;
            if ((_currentBGM == null ? -1 : System.Convert.ToInt32(_currentBGM)) == System.Convert.ToInt32(index)) return;
            if (localClips == null) return;

            if (System.Convert.ToInt32(index) < localClips.Length && localClips[System.Convert.ToInt32(index)]) {
                _currentBGM = index;
                PlayBGM(localClips[System.Convert.ToInt32(index)]);
            } else {
                Debug.LogError("클립이 존재하지 않습니다.");
                return;
            }
        }
        public void SetVolume(float v) {
            maxBgmVolume = v;
            for (int i = 0; i < bgmPlayer.Length; i++) {
                bgmPlayer[i].volume = v * 0.01f;
            }
            for (int i = 0; i < sfxPlayer.Length; i++) {
                sfxPlayer[i].volume = v * 0.01f;
            }
            for (int i = 0; i < voicePlayer.Length; i++) {
                voicePlayer[i].volume = v * 0.01f;
            }
            for (int i = 0; i < hpePlayer.Length; i++) {
                hpePlayer[i].volume = v * 0.01f;
            }
        }
        public void StopOverlayBGM() {
            _currentOverlayBGM = null;
            PlayBGM(_currentBGM);
        }

        public void StopBGM() {
            int lastBgmIndex = currentBgmPlayerIndex;
            bgmPlayer[lastBgmIndex].Stop();
        }

        public void PlaySFX(System.Enum index, bool fadeBGM = false) {
            if (isPause) return;
            int clipIndex = System.Convert.ToInt32(index);
            if (localClips == null) return;
            if (clipIndex < localClips.Length) {
                PlaySFX(localClips[clipIndex], fadeBGM);
            } else {
                Debug.LogError("클립이 존재하지 않습니다.");
            }
        }

        public void PlayRandomSFX(System.Enum firstIndex, System.Enum lastIndex, bool fadeBGM = false) {
            if (isPause) return;
            int selectedIndex = Random.Range(
                System.Convert.ToInt32(firstIndex),
                System.Convert.ToInt32(lastIndex) + 1);
            PlaySFX(localClips[selectedIndex], fadeBGM);
        }
        public Data_SoundID PlayHPE(System.Enum index, bool fadeBGM = false) {
            if (isPause) return new Data_SoundID();
            if (localClips == null) return new Data_SoundID();
            int clipIndex = System.Convert.ToInt32(index);
            if (clipIndex < localClips.Length) {
                return PlayHPE(localClips[clipIndex], false, fadeBGM);
            } else {
                Debug.LogError("클립이 존재하지 않습니다.");
                return new Data_SoundID();
            }
        }
        public Data_SoundID PlayLoopHPE(System.Enum index, bool fadeBGM = false) {
            if (isPause) return new Data_SoundID();
            int clipIndex = System.Convert.ToInt32(index);
            if (localClips == null) {
                return new Data_SoundID();
            }

            if (clipIndex < localClips.Length) {
                return PlayHPE(localClips[clipIndex], true, fadeBGM);
            } else {
                Debug.LogError("클립이 존재하지 않습니다.");
                return new Data_SoundID();
            }
        }

        public void StopHPE(Data_SoundID info) {
            if (info.id == -1) { return; }
            if (hpePlayer[info.id].isPlaying == false) { return; }

            hpePlayer[info.id].Stop();

            if (info.fadeBGM) {
                if (info.fadeTimerRoutine != null) {
                    StopCoroutine(info.fadeTimerRoutine);
                }
                ManualFadeInBgm();
            }
        }
        public void PlayVoice(System.Enum index, bool fadeBGM = false) {
            if (isPause) return;
            int clipIndex = System.Convert.ToInt32(index);
            if (clipIndex < localClips.Length) {
                PlayVoice(localClips[clipIndex], fadeBGM);
            } else {
                Debug.LogError("클립이 존재하지 않습니다.");
            }
        }

        //해당 씬 이탈시
        public void Dispose() {
            if (currentBgmPlayerIndex < 0 || bgmPlayer.Length <= currentBgmPlayerIndex) {
                Debug.Log("올바르지 않은 인덱스! : " + currentBgmPlayerIndex);
                return;
            }

            int lastBgmIndex = currentBgmPlayerIndex;
            bgmPlayer[lastBgmIndex].DOKill();
            bgmPlayer[lastBgmIndex].DOFade(0f, 2f).OnComplete(() => {
                bgmPlayer[lastBgmIndex].Stop();
            });

            if (ambientPlayer.isPlaying) {
                ambientPlayer.DOFade(0f, 2f).OnComplete(() => {
                    ambientPlayer.Stop();
                });
            }
        }
        #endregion

        private void PlayBGM(AudioClip clip) {
            if (clip == null) return;

            if (currentBgmPlayerIndex != -1 && clip == bgmPlayer[currentBgmPlayerIndex].clip) return;

            if (currentBgmPlayerIndex != -1) {
                bgmPlayer[currentBgmPlayerIndex].Stop();
            }
            currentBgmPlayerIndex = (currentBgmPlayerIndex + 1) % bgmPlayer.Length;

            if (fadeRequestCount > 0) {
                bgmPlayer[currentBgmPlayerIndex].volume = fadedBgmVolume;
            } else {
                bgmPlayer[currentBgmPlayerIndex].volume = maxBgmVolume;
            }

            bgmPlayer[currentBgmPlayerIndex].clip = clip;
            bgmPlayer[currentBgmPlayerIndex].time = 0;
            bgmPlayer[currentBgmPlayerIndex].Play();
        }

        private void PlaySFX(AudioClip clip, bool fadeBGM) {
            if (clip == null) return;
            if (fadeBGM) { FadeBgm(clip.length); }

            currentSfxPlayerIndex = (currentSfxPlayerIndex + 1) % sfxPlayer.Length;
            sfxPlayer[currentSfxPlayerIndex].clip = clip;
            sfxPlayer[currentSfxPlayerIndex].time = 0;
            sfxPlayer[currentSfxPlayerIndex].Play();
        }

        private void PlayVoice(AudioClip clip, bool fadeBGM) {
            if (clip == null) return;
            if (fadeBGM) { FadeBgm(clip.length); }

            currentVoicePlayerIndex = (currentVoicePlayerIndex + 1) % voicePlayer.Length;
            voicePlayer[currentVoicePlayerIndex].clip = clip;
            voicePlayer[currentVoicePlayerIndex].time = 0;
            voicePlayer[currentVoicePlayerIndex].Play();
        }

        private Data_SoundID PlayHPE(AudioClip clip, bool loop, bool fadeBGM) {
            Coroutine fadeTimerRoutine = null;
            if (fadeBGM) {
                if (loop) {     //루프 사운드일때는 무기약 페이드아웃
                    ManualFadeOutBgm();
                } else {        //일반 사운드는 클립 길이만큼 페이드 (수동 정지 페이드인을 위해 코루틴 저장)
                    fadeTimerRoutine = FadeBgm(clip.length);
                }
            }

            int loopCounter = 0;
            do {    //플레이중이 아닌 플레이어를 찾음
                currentHpePlayerIndex = (currentHpePlayerIndex + 1) % hpePlayer.Length;

                loopCounter++;
                if (loopCounter > hpePlayer.Length) {   //모든 HPE플레이어가 점령당함
                    return new Data_SoundID(-1, false, null);
                }
            } while (hpePlayer[currentHpePlayerIndex].isPlaying);

            hpePlayer[currentHpePlayerIndex].loop = loop;
            hpePlayer[currentHpePlayerIndex].clip = clip;
            hpePlayer[currentHpePlayerIndex].time = 0;
            hpePlayer[currentHpePlayerIndex].Play();

            return new Data_SoundID(currentHpePlayerIndex, fadeBGM, fadeTimerRoutine);
        }

        #region FadeBGM
        private float maxBgmVolume = 1f;
        private float fadedBgmVolume = 0.2f;

        private int fadeRequestCount = 0;

        //기약없이 Fade Out
        private void ManualFadeOutBgm() {
            fadeRequestCount++;
            if (fadeRequestCount == 1) {
                StartCoroutine(FadeBgmRoutine());
            }
        }

        //Fade리퀘스트를 하나 줄임 (무기약 FadeOut과 짝지어서 사용할 것)
        private void ManualFadeInBgm() {
            fadeRequestCount--;
            if (fadeRequestCount < 0) {
                fadeRequestCount = 0;
                Debug.LogError("Fade Out-In 짝이 맞지 않음. 코드가 잘못 짜여졌을 가능성 농후.");
            }
        }

        //브금을 원하는 시간동안 Fade Out->In
        private Coroutine FadeBgm(float time) {
            Coroutine fadeTimerRoutine = StartCoroutine(FadeTimerRoutine(time));
            if (fadeRequestCount == 1) {
                StartCoroutine(FadeBgmRoutine());
            }
            return fadeTimerRoutine;
        }

        //클립의 길이에 맞춰서 fadeRequest를 컨트롤
        private IEnumerator FadeTimerRoutine(float time) {
            //if (time - 0.5f > 0) { time -= 0.5f; }  //보통 효과음의 뒷부분은 소리크기가 작으므로 0.5초정도 미리 페이드 인을 시작하면 더 자연스럽다.
            fadeRequestCount++;
            yield return new WaitForSeconds(time);
            fadeRequestCount--;
        }

        //특정 사운드가 재생이 끝날때까지 브금을 잠시 줄여놓는 것.
        //fadeRequest가 0이될때까지 대기 후 볼륨 컨트롤
        private IEnumerator FadeBgmRoutine() {
            bgmPlayer[currentBgmPlayerIndex].DOKill();
            FadeAudioSource(bgmPlayer[currentBgmPlayerIndex], fadedBgmVolume);
            yield return new WaitUntil(() => fadeRequestCount <= 0);
            bgmPlayer[currentBgmPlayerIndex].DOKill();
            FadeAudioSource(bgmPlayer[currentBgmPlayerIndex], maxBgmVolume);
        }

        //해당 오디오 소스를 정해진 목표까지 정해진 속도로 페이드 인/아웃
        private void FadeAudioSource(AudioSource target, float targetVolume) {
            float time = Mathf.Abs(target.volume - targetVolume) * 0.5f;
            if (time == 0) { return; }
            target.DOFade(targetVolume, time);
        }
        #endregion
    }

    public struct Data_SoundID {
        public Data_SoundID(int id, bool fadeBGM, Coroutine fadeTimerRoutine) {
            this.id = id;
            this.fadeBGM = fadeBGM;
            this.fadeTimerRoutine = fadeTimerRoutine;
        }
        public int id;
        public bool fadeBGM;
        public Coroutine fadeTimerRoutine;
    }
}
