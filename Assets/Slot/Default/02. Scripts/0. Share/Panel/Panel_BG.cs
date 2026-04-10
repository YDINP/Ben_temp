using TEMP.Sound;
using UnityEngine;

namespace TEMP.Slot {
    public class Panel_BG : MonoBehaviour {
        [SerializeField]
        public GameObject[] NormalBgList;
        [SerializeField]
        public GameObject[] FreeBgList;

        protected eSpinType _currentSpinType = eSpinType.Normal;

        protected virtual void Awake() {
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, eSpinType>(eSlotEventType.OnChangeSpinType, OnChangeSpinType);
        }
        protected virtual void OnChangeSpinType(eSpinType spinType) {
            if (_currentSpinType == spinType) {
                return;
            }

            _currentSpinType = spinType;

            if (null != NormalBgList) {
                foreach (GameObject normalBG in NormalBgList) {
                    normalBG.SetActive(spinType == eSpinType.Normal);
                }
            }

            if (null != FreeBgList) {
                foreach (GameObject freeBG in FreeBgList) {
                    freeBG.SetActive(spinType == eSpinType.FreeSpin);
                }
            }

            PlaySound(spinType);
        }

        protected virtual void PlaySound(eSpinType spinType) {
            switch (spinType) {
                case eSpinType.Normal:
                    Master_SlotGameBase.instance.Sound.PlayBGM(eSlot_Sound.BGM_Stay);
                    break;

                case eSpinType.FreeSpin:
                    Master_SlotGameBase.instance.Sound.PlayBGM(eSlot_Sound.BGM_FreeGames);
                    break;
            }
        }
    }
}