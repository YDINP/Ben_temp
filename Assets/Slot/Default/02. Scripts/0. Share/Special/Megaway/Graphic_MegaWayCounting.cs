using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TEMP.Slot {
    /// <summary>
    /// 메가웨이에서 발생할 수 있는 모든 경우의 수를 나타내는 UI입니다.
    /// </summary>
    public class Graphic_MegaWayCounting : MonoBehaviour {
        [SerializeField]
        private int initNumber = 19600;
        [SerializeField]
        private TMP_Text[] t_megaway;

        //private CanvasGroup[] cg_megawayText;
        protected int currentCnt = 0;

        private void Awake() {
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, int, bool>(eSlotEventType.UpdateMegaWayCounting, UpdateMegaWayCounting);


            //cg_megawayText = new CanvasGroup[t_megaway.Length];
            for (var i = 0; i < t_megaway.Length; i++) {
                //t_megaway[i].TryGetComponent(out cg_megawayText[i]);
                t_megaway[i].text = initNumber.ToString();
            }
        }

        private bool playOpacitytween;
        private bool playtween;
        private bool initTween;

        /// <summary>
        /// 들어온 값에 따라 숫자를 업데이트 합니다.
        /// 기존 tween이 있는 경우 초기화 후에 진행합니다.
        /// 스킵일 경우 마지막 연출만 재생하지만, 순서대로 릴이 들어온다는 보장이 없다는 점을 주의해서 사용해야 합니다.
        /// ex) 0번 이후 5번 릴 이후에 3번릴 값이 들어올 수도 있음.
        /// </summary>
        /// <param name="reelIdx"></param>
        /// <param name="isSkip"></param>
        protected void UpdateMegaWayCounting(int reelIdx, bool isSkip) {
            if (Master_SlotGameBase.instance.Status.IsTumble)
                if (Master_SlotGameBase.instance.Variable.IsTumble[Master_SlotGameBase.instance.Variable.CurrentTurn]) return;

            if (reelIdx < 0) {
                currentCnt = 0;
                playOpacitytween = false;
                playtween = false;
                for (int i = 0; i < t_megaway.Length; i++) {
                    t_megaway[i].text = "";
                    t_megaway[i].transform.position.Scale(Vector3.one);
                }
                //initTween = true;
                //for (int i = 0; i < t_megaway.Length; i++) {
                //    t_megaway[i].DOFade(0, 0.1f)
                //        .OnPlay(() => { t_megaway[i].text = ""; })
                //        .OnComplete(() => { initTween = false; });
                //}
                return;
            }

            //if (initTween) {
            //    for (int i = 0; i < t_megaway.Length; i++) {
            //        t_megaway[i].DOKill();
            //        t_megaway[i].alpha = 0;
            //    }
            //    initTween = false;
            //}

            if (isSkip && reelIdx != Master_SlotGameBase.instance.Status.Width - 1) {
                currentCnt = SetCurrentCnt(reelIdx);
                for (int i = 0; i < t_megaway.Length; i++) {
                    t_megaway[i].text = currentCnt.ToString();
                }
                return;
            }
            if (playOpacitytween) {
                for (int i = 0; i < t_megaway.Length; i++) {
                    t_megaway[i].DOKill();
                    t_megaway[i].alpha = 1;
                }
                playOpacitytween = false;
            } else if (playtween) {
                for (int i = 0; i < t_megaway.Length; i++) {
                    t_megaway[i].transform.DOKill();
                    t_megaway[i].transform.position.Scale(Vector3.one);
                }
                playtween = false;
            }

            for (int i = 0; i < t_megaway.Length; i++) {
                int j = i;
                if (t_megaway[i].alpha == 0) {
                    if (isSkip) t_megaway[i].alpha = 1;
                    else t_megaway[i].DOFade(1f, 0.1f)
                            .OnPlay(() => { playOpacitytween = true; })
                            .OnComplete(() => { playOpacitytween = false; });
                } else {
                    t_megaway[j].transform.DOScale(new Vector3(1.2f, 1.2f), 0.1f)
                        .OnPlay(() => { playtween = true; })
                        .OnComplete(() => {
                            t_megaway[j].transform.DOScale(Vector3.one, 0.1f)
                            .OnComplete(() => { playtween = false; });
                        });
                }
            }

            currentCnt = SetCurrentCnt(reelIdx);
            for (int i = 0; i < t_megaway.Length; i++) {
                t_megaway[i].text = currentCnt.ToString();
            }
        }
        protected int SetCurrentCnt(int _reelIdx) {
            int reelRow = (Master_MegaWaySlot.instance.Variable as Global_MegaWayVariable).GetRandReel(Master_MegaWaySlot.instance.Variable.CurrentTurn)[_reelIdx];
            if (Master_MegaWaySlot.instance.Status.HorizontalReelCount > 0) {
                reelRow += _reelIdx > Master_MegaWaySlot.instance.Status.HorizontalReelCount && _reelIdx < Master_MegaWaySlot.instance.Status.Width - 1 + Master_MegaWaySlot.instance.Status.HorizontalReelCount ? Master_MegaWaySlot.instance.Status.HorizontalReelCount : 0;
            }

            return (currentCnt == 0 ? 1 : currentCnt) * reelRow;
        }
    }
}

