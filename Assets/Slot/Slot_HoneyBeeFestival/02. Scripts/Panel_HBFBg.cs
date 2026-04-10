using Spine.Unity;
using System.Collections;
using TEMP.Sound;
using UnityEngine;

namespace TEMP.Slot.HoneyBeeFestival {
    public class Panel_HBFBg : Panel_BG {
        [SerializeField]
        protected GameObject[] BonusBgList;

        [SerializeField]
        private SkeletonGraphic character;

        Data_SoundID data_sound;

        protected override void Awake() {
            base.Awake();
            Master_SlotGameBase.instance.Event.RegisterEvent(eHBFSlotEventType.OnInitCharacterAction, OnPlayIdle);
            Master_SlotGameBase.instance.Event.RegisterEvent(eHBFSlotEventType.OnMultiCharacterAction, OnPlayMulti);
            Master_SlotGameBase.instance.Event.RegisterEvent<eHBFSlotEventType, int>(eHBFSlotEventType.OnMultiCharacterReelAction, OpPlayMultiLine);
            Master_SlotGameBase.instance.Event.RegisterEvent(eHBFSlotEventType.OnPlayCharacterCenterAni, OnDisableCharacter);
        }

        private void OnPlayIdle() {
            if (character == null) return;

            character.AnimationState.AddAnimation(0, "IdleLoop", true, 0f);
        }

        private void OnPlayMulti() {
            if (character == null) return;

            character.AnimationState.SetAnimation(0, "Multiple", false);
            Master_SlotGameBase.instance.Sound.PlaySFX(eHBFSound.MULTIPLE);

            // BigWin 애니메이션이 끝나면 IdleLoop를 자동으로 재생
            character.AnimationState.AddAnimation(0, "IdleLoop", true, 0f);
        }

        private void OpPlayMultiLine(int reelIndex) {
            if (character == null) return;

            character.AnimationState.SetAnimation(0, "Multiple", false);

            // BigWin 애니메이션이 끝나면 IdleLoop를 자동으로 재생
            character.AnimationState.AddAnimation(0, "IdleLoop", true, 0f);
        }

        protected override void OnChangeSpinType(eSpinType spinType) {
            if (_currentSpinType == spinType) {
                return;
            }

            _currentSpinType = spinType;

            if (null != NormalBgList) {
                foreach (var nodes in NormalBgList) {
                    nodes.SetActive(spinType == eSpinType.Normal);
                }
            }

            if (null != FreeBgList) {
                foreach (var nodes in FreeBgList) {
                    nodes.SetActive(spinType == eSpinType.FreeSpin);
                }
            }

            if (null != BonusBgList) {
                foreach (var nodes in BonusBgList) {
                    nodes.SetActive(spinType == eSpinType.BonusGame);
                }
            }

            PlaySound(spinType);
        }

        protected void OnDisableCharacter() {
            if (character == null) return;

            StartCoroutine(RoutineDisableCharacter());
        }
        private IEnumerator RoutineDisableCharacter() {
            character.gameObject.SetActive(false);
            yield return new WaitForSeconds(3f);
            character.gameObject.SetActive(true);
        }

        protected override void PlaySound(eSpinType spinType) {
            switch (spinType) {
                case eSpinType.Normal:
                    // 프리스핀 -> 노멀로 돌아올 때 노멀BGM이 아닌 인트로BGM이 재생
                    Master_SlotGameBase.instance.Sound.PlayBGM(eSlot_Sound.BGM_Stay);
                    Master_SlotGameBase.instance.Sound.StopHPE(data_sound);
                    data_sound = Master_SlotGameBase.instance.Sound.PlayHPE(eHBFSound.NORMAL_AMBIENCE);
                    break;

                case eSpinType.FreeSpin:
                    // 프리스핀 팝업 종료 시 프리스핀BGM 재생
                    Master_SlotGameBase.instance.Sound.PlayBGM(eSlot_Sound.BGM_FreeGames);
                    Master_SlotGameBase.instance.Sound.StopHPE(data_sound);
                    data_sound = Master_SlotGameBase.instance.Sound.PlayHPE(eHBFSound.FREEGAMES_AMBIENCE);
                    break;
            }
        }
    }
}