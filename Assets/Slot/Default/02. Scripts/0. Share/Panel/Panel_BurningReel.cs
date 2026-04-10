using UnityEngine;

namespace TEMP.Slot {
    /// <summary>
    /// 버닝 연출을 재생하거나 끄는 역할을 진행합니다.    
    /// </summary>
    public class Panel_BurningReel : MonoBehaviour {
        [SerializeField]
        public GameObject[] BurningReels;

        protected virtual void Awake() {
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, int>(eSlotEventType.ShowReelBurning, ShowReelBurning);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.EndReelBurning, EndReelBurning);
        }

        public virtual void ShowReelBurning(int reelIdx) {
            PlayBurningSound(reelIdx);
            BurningReels[reelIdx]?.SetActive(true);
        }

        public virtual void EndReelBurning() {
            StopBurningSound();

            foreach (GameObject reel in BurningReels) {
                reel?.SetActive(false);
            }
        }

        protected virtual void PlayBurningSound(int reelIdx) { }
        protected virtual void StopBurningSound() { }
    }
}
