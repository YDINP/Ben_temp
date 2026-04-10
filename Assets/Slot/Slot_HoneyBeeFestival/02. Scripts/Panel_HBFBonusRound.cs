using DG.Tweening;
using TEMP.Sound;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TEMP.Slot.HoneyBeeFestival {
    public class Panel_HBFBonusRound : MonoBehaviour {
        [SerializeField]
        public Text FreeSpinResultLabel = null;

        [SerializeField]
        protected SkeletonAnimation Spine_BG = null;

        [SerializeField]
        protected Animator Result_effect = null;

        [SerializeField]
        protected Animator[] Pinata;

        [SerializeField]
        protected Animator[] Pinata_effect;

        [SerializeField]
        protected GameObject Graphic = null;

        [SerializeField]
        protected Text[] Pinata_Count;

        [SerializeField]
        protected Text[] Bee_Result;

        [SerializeField]
        protected Text tempTimer;

        [SerializeField] private CanvasGroup B_AllClear;
        [SerializeField] private GameObject screentuch;

        [SerializeField] private GameObject[] obj_nonActiveList;
        Coroutine Co_Timer;

        private const int maxTimer = 3;


        protected void Awake() {
            Master_SlotGameBase.instance.Event.RegisterEvent(eHBFSlotEventType.BONUS_START, ShowBonusRound);
            Init();
        }

        protected void Init() {
            FreeSpinResultLabel.text = "00";

            for (int i = 0; i < Pinata.Length; i++) {
                if (Pinata[i] == null) continue;
                if (Pinata[i].isActiveAndEnabled)
                    Pinata[i].SetBool("pinta_idle", true);
            }

            for (int i = 0; i < Pinata_effect.Length; i++) {
                Pinata_effect[i].gameObject.SetActive(false);
            }

            for (int i = 0; i < Pinata_Count.Length; i++) {
                Pinata_Count[i].gameObject.SetActive(false);
                Pinata_Count[i].rectTransform.anchoredPosition3D = new Vector3(0, 30f, 0);
            }

            foreach (var result in Bee_Result) {
                result.gameObject.SetActive(false);
                result.text = "";
            }

            tempTimer.color = new Color(1, 1, 1);
            B_AllClear.interactable = true;
            B_AllClear.alpha = 1;
            FreeRandomAmountCount = 0;
            tempTime = maxTimer;
            tempTimer.text = tempTime.ToString();
            clear = false;
            for (int i = 0; i < hitCount.Length; i++) {
                hitCount[i] = 2;
                if (Pinata[i].isActiveAndEnabled)
                    Pinata[i].SetBool("open", false);
                Pinata[i].GetComponent<Button>().interactable = true;
            }
        }

        /// <summary>
        /// 보너스 라운드 진입
        /// </summary>
        protected void ShowBonusRound() {
            Init();

            Master_SlotGameBase.instance.Event.CallEvent<eSlotEventType, Action>(eSlotEventType.ShowTransition, StartLogic);
        }


        private void StartLogic() {
            Master_SlotGameBase.instance.Sound.PlayBGM(eHBFSound.BONUSROUND_BGM);
            StartCoroutine(BonusGame());
        }

        int FreeRandomAmountCount = 0;

        /// <summary>
        /// 보너스 라운드 시작
        /// </summary>
        protected IEnumerator BonusGame() {
            foreach (var obj in obj_nonActiveList) {
                obj.SetActive(false);
            }
            if (Screen.width <= Screen.height) {
                UILibrary.Instance.spinButton.gameObject.SetActive(false);
                UILibrary.Instance.b_betDecrease.gameObject.SetActive(false);
                UILibrary.Instance.b_betIncrease.gameObject.SetActive(false);
            }
            Graphic.SetActive(true);
            for (int i = 0; i < Pinata.Length; i++) {
                Pinata[i].gameObject.SetActive(true);
                Bee_Result[i].gameObject.SetActive(true);
                Bee_Result[i].color = new Vector4(1, 1, 1, 0);
            }
            screentuch.SetActive(false);

            yield return new WaitForSeconds(1.5f);

            Co_Timer = StartCoroutine(Timer());
            yield break;
        }

        /// <summary>
        /// 보너스 라운드 종료
        /// </summary>
        protected IEnumerator BonusEnd() {
            UILibrary.Instance.spinButton.gameObject.SetActive(true);
            UILibrary.Instance.b_betDecrease.gameObject.SetActive(true);
            UILibrary.Instance.b_betIncrease.gameObject.SetActive(true);
            Master_SlotGameBase.instance.Sound.PlaySFX(eHBFSound.BONUSROUND_END);
            yield return new WaitForSeconds(2f);
            Master_SlotGameBase.instance.Event.CallEvent<eSlotEventType, Action>(eSlotEventType.ShowTransition, () => {
                Graphic.SetActive(false);
                foreach (var obj in obj_nonActiveList) {
                    obj.SetActive(true);
                }
                Master_SlotGameBase.instance.Event.CallEvent<eSlotEventType, Action>(eSlotEventType.ShowFreeSpinGained, () => {
                    Master_SlotGameBase.instance.Event.CallEvent(eHBFSlotEventType.BONUS_END);
                });
            });
        }

        private int tempTime = maxTimer;
        private int[] hitCount = new int[9];
        bool clear = false;

        protected IEnumerator Timer() {
            while (true) {
                yield return new WaitForSeconds(1f);


                tempTime--;
                tempTimer.text = tempTime.ToString();

                UpdateTimerColor();

                if (tempTime <= 0) {
                    tempTimer.text = "0";
                    break;
                }
            }

            OnClickAllClear();
        }

        public void UpdateTimerColor() {
            switch (tempTime) {
                case -1:
                case 0:
                //tempTimer.DOKill();
                //tempTimer.DOColor(new Color(1, 0, 0), 0.3f);
                //break;
                case 1:
                    tempTimer.DOKill();
                    tempTimer.DOColor(new Color(1, 0.5f, 0.5f), 0.3f);
                    break;
                case 2:
                    tempTimer.DOKill();
                    tempTimer.DOColor(new Color(1, 0.75f, 0.75f), 0.3f);
                    break;
                case 3:
                case 4:
                    tempTimer.DOKill();
                    tempTimer.DOColor(new Color(1, 1, 1), 0.3f);
                    break;
                default:
                    break;
            }
        }

        public void OnClickBeeHive(int index) {
            Pinata[index].SetTrigger("hit");
            Master_SlotGameBase.instance.Sound.PlaySFX(eHBFSound.BONUSROUND_BEEHIVECLICK);

            hitCount[index]--;

            if (hitCount[index] == 0) {
                hitCount[index] = -1;
                Pinata[index].SetBool("open", true);
                Pinata[index].GetComponent<Button>().interactable = false;

                int FreeRandomCount = (Master_SlotGameBase.instance.Variable as HoneyBeeFestivalVariable).GetFreeRandom()[index];
                Pinata_Count[index].text = FreeRandomCount.ToString();


                Pinata_Count[index].transform.DOMove(FreeSpinResultLabel.transform.position, 0.75f)
                    .OnStart(() => {
                        Pinata_Count[index].gameObject.SetActive(true);
                        Bee_Result[index].text = Pinata_Count[index].text;
                        Bee_Result[index].DOFade(0.3f, 0.1f);
                        Master_SlotGameBase.instance.Sound.PlaySFX(eHBFSound.BONUSROUND_COUNT);
                    })
                    .SetDelay(1f)
                    .OnComplete(() => {
                        Pinata_Count[index].gameObject.SetActive(false);
                        // 결과 값 +
                        FreeRandomAmountCount += FreeRandomCount;
                        FreeSpinResultLabel.text = FreeRandomAmountCount.ToString("00");
                        Master_SlotGameBase.instance.Sound.PlaySFX(eHBFSound.BONUSROUND_COUNT_SUM);
                    });



            }
            bool clearCheck = true;

            foreach (var item in hitCount) {
                if (item != -1) {
                    clearCheck = false;
                    break;
                }
            }

            if (Co_Timer != null) StopCoroutine(Co_Timer);
            Co_Timer = StartCoroutine(Timer());

            if (clearCheck) {
                tempTime = 0;
                tempTimer.text = tempTime.ToString();
            } else {
                tempTime = maxTimer;
                tempTimer.text = tempTime.ToString();
            }

            UpdateTimerColor();
        }

        public void OnClickAllClear() {
            if (clear) return;

            clear = true;
            foreach (var item in Pinata) {
                item.GetComponent<Button>().interactable = false;
            }

            Master_SlotGameBase.instance.Sound.PlaySFX(eHBFSound.BONUSROUND_BEEHIVECLICK);
            StartCoroutine(TempClear());
        }

        private IEnumerator TempClear() {
            if (Co_Timer != null) StopCoroutine(Co_Timer);
            Co_Timer = null;

            List<int> randomPool = new List<int>();

            for (int i = 0; i < hitCount.Length; i++) {
                if (hitCount[i] != -1)
                    randomPool.Add(i);
            }


            int randomCount = randomPool.Count;
            for (int i = randomCount; i > 0; i--) {
                int poolindex = randomPool[UnityEngine.Random.Range(0, randomPool.Count)];
                randomPool.Remove(poolindex);
                if (hitCount[poolindex] != -1) {
                    hitCount[poolindex] = -1;

                    Pinata[poolindex].SetBool("open", true);
                    Pinata[poolindex].SetTrigger("hit");

                    int index = poolindex;

                    int FreeRandomCount = (Master_SlotGameBase.instance.Variable as HoneyBeeFestivalVariable).GetFreeRandom()[index];
                    Pinata_Count[index].text = FreeRandomCount.ToString();

                    Pinata_Count[index].transform.DOMove(FreeSpinResultLabel.transform.position, 0.75f)
                    .OnStart(() => {
                        Pinata_Count[index].gameObject.SetActive(true);
                        Bee_Result[index].text = Pinata_Count[index].text;
                        Bee_Result[index].DOFade(0.3f, 0.1f);
                        Master_SlotGameBase.instance.Sound.PlaySFX(eHBFSound.BONUSROUND_COUNT);
                    })
                    .SetDelay(1f)
                    .OnComplete(() => {
                        Pinata_Count[index].gameObject.SetActive(false);
                        // 결과 값 +
                        FreeRandomAmountCount += FreeRandomCount;
                        FreeSpinResultLabel.text = FreeRandomAmountCount.ToString("00");
                        Master_SlotGameBase.instance.Sound.PlaySFX(eHBFSound.BONUSROUND_COUNT_SUM);
                    });


                    yield return new WaitForSeconds(0.1f);
                }
            }
            B_AllClear.DOFade(0, 0.5f);
            yield return new WaitForSeconds(1.5f);

            screentuch.SetActive(true);
            yield return BonusEnd();
        }
    }
}