using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static TEMP.Slot.ThunderOfOlympus.SoundLibrary_ThunderOfOlympus;
using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot.ThunderOfOlympus {
    public class Panel_ThunderOfOlympusMultiplyDescription : Panel_MultiplyDescription {
        [SerializeField]
        private GameObject g_freeMul;
        [SerializeField]
        private Image i_roundwin;

        protected override void Awake() {
            base.Awake();
            ClearMultiflyPanel();
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, eSpinType>(eSlotEventType.OnChangeSpinType, OnChangeReel);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnSpinStart, OnSpinStart);
        }
        protected override IEnumerator IncreaseMultiplyRoutine(long amount, Vector3 fromPos) {
            if (!Master_ThunderOfOlympus.instance.Variable.CurrentSpinTypeIsFeature()) {
                StartCoroutine(base.IncreaseMultiplyRoutine(amount, fromPos));
                yield break;
            }

            // 일단 누적 증가
            _multiAmount = _multiAmount + amount;

            // 날라가는 배율 텍스트 세팅 후 날림.. 날라가는 시간은 0.9초
            SetMultiplyAmountText(FlyingMultiply, amount);

            Vector3 worldpos = fromPos;

            // -0.899 는 멀티플라이어 심볼 프리팹에서 label 이 위로 올라가있는 수치임!!! 정확한 위치 계산을 위해 넣은것이므로 심볼프리팹이 바뀌면 같이 바뀌어야함..
            FlyingMultiply.transform.position = new Vector3(worldpos.x + 0.1f, worldpos.y, 0);

            //FlyingMultiply.transform.GetComponent<Animation>().Play("MultiplyScaleAnim");

            PlayMultiplierMoveSound();

            yield return new WaitForSeconds(0.3f);

            FlyingMultiply.transform.DOMove(FreeMultiplyer.transform.position, 0.4f).OnComplete(() => {
                FlyingMultiply.gameObject.SetActive(false);

                SetMultiplyAmountText(FreeMultiplyer, _multiAmount);

                FreeMultiplyer.transform.DOScale(Vector3.one, 0.1f).OnComplete(() => {
                    FreeMultiplyer.transform.DOScale(new Vector3(0.75f, 0.75f, 1), 0.1f);
                });
            });
        }

        protected override void OnIncreaseFreespinWinMoney(long amount, string hitSymbolName) {

            // S1 심볼일때는 show panel 을 따로 해주지 않는다. S1 단독 히트일때는 패널을 보여주면 안되기 때문. 
            if (SpinWinMoneyLabel.CurrentNumber() == 0 && hitSymbolName != "S1") {
                OnShowMultiflyPanel();
            }

            SpinWinMoneyLabel.SetLinearText(amount, 1f, null);
        }
        protected override void ClearMultiflyPanel() {
            if (!Master_ThunderOfOlympus.instance.Variable.CurrentSpinTypeIsFeature()) {
                _sumAmount = 0;
                _multiAmount = 0;
            }
            MultiplyAmountLabel.SetText("");
            EndAnimAmountLabel.gameObject.SetActive(false);
            FlyingMultiply.gameObject.SetActive(false);
            SpinWinMoneyLabel.SetTextWithoutAnim(0);
            SpinWinMoneyLabel.SetText("");
        }
        protected override void OnIncreaseSumMultifly() {
            //base.OnIncreaseSumMultifly();

            if (!Master_ThunderOfOlympus.instance.Variable.CurrentSpinTypeIsFeature()) i_roundwin.gameObject.SetActive(false);

        }
        protected override void SetMultiplyAmountText(Graphic_NumericText mul, long amount) {
            mul.gameObject.SetActive(true);
            mul.transform.localScale = Vector3.one;
            mul.SetText("x"+ amount);

            if(mul.TargetText != null) {
                mul.TargetText.gameObject.transform.localScale = amount < 100 ? Vector3.one : new Vector3(0.75f,0.75f);
            }
        }
        protected virtual void OnChangeReel(eSpinType spinType) {
            //g_freeMul.SetActive(spinType == eSpinType.FreeSpin);
            //MultiplyAmountLabel.gameObject.SetActive(spinType != eSpinType.FreeSpin);
            _multiAmount = 0;
            _sumAmount = 0;
            FreeMultiplyer.SetText("");
            FlyingMultiply.SetText("");
            EndAnimAmountLabel.SetText("");
        }

        /// <summary>
        ///  multiply 연출 처음 시작할때 당첨금 초기화부터
        /// </summary>
        protected override void OnShowMultiflyPanel() {
            ClearMultiflyPanel();
        }

        /// <summary>
        /// FADE를 넣어주지 않습니다.
        /// </summary>
        protected override void OnHideMultiflyPanel() {
            ClearMultiflyPanel();
        }
        protected override void ClearMultiplysum() {
            Global_FreespinVariable Variable = Master_SlotGameBase.instance.Variable as Global_FreespinVariable;
            bool isRetrigger = Variable.FreeSpinCounter != 0;
            if (isRetrigger) return;

            FreeMultiplyer.gameObject.SetActive(false);
            FreeMultiplyer.SetText("");
            _sumAmount = 0;
        }
        protected void OnSpinStart() {
            i_roundwin.gameObject.SetActive(true);
        }

        protected override void OnUpdateMultiplySum() {
            long sum = Master_SlotGameBase.instance.Variable.MultiplySum[Master_SlotGameBase.instance.Variable.CurrentTurn];
            _sumAmount = sum;
        }
        protected override IEnumerator MergeRoutine(long result) {
            if (!Master_ThunderOfOlympus.instance.Variable.CurrentSpinTypeIsFeature()) {
                StartCoroutine(base.MergeRoutine(result));
                yield break;
            }

            FlyingMultiply.gameObject.SetActive(false);
            EndAnimAmountLabel.gameObject.SetActive(true);

            EndAnimAmountLabel.SetText(FreeMultiplyer.GetText());
            EndAnimAmountLabel.transform.position = FreeMultiplyer.transform.position;

            EndAnimAmountLabel.transform.DOMove(SpinWinMoneyLabel.transform.position, 0.4f).OnComplete(() => {
                EndAnimAmountLabel.gameObject.SetActive(false);
            });

            yield return new WaitForSeconds(0.3f);

            // 머지 사운드
            PlayMultiplierMergeSound();

            long resultMoney = SpinWinMoneyLabel.CurrentNumber() + result;

            SpinWinMoneyLabel.SetTextWithoutAnim(resultMoney);

            // 돈 합쳐지기 전에 multiply sum 도 같이 갱신
            OnUpdateMultiplySum();

            SpinWinMoneyLabel.transform.DOScale(Vector3.one, 0.1f).OnComplete(() => {
                SpinWinMoneyLabel.transform.DOScale(new Vector3(0.5f, 0.5f, 1), 0.1f);
            });

            yield return new WaitForSeconds(0.2f);

            int currentTurn = Master_SlotGameBase.instance.Variable.CurrentTurn;

            // 윈영역 금액 증가 부분. 한가지 주의할점은 bigwinindex 계산 시 이후 나오는 bigwin 의 winindex 로 덮어씌워야 한다는 거임
            // 안그러면 빅윈하고 윈영역하고 실제 넘어가는 wininfo 의 prize 가 달라서 bigwinindex 또한 달라져 연출이 이상해질 위험이 있음.
            SlotWinInfo descriptionInfo = SlotWinInfo.CalculateWinInfo(Master_SlotGameBase.instance.Variable.GetTotalBet(), result, false, "B1", currentTurn);
            descriptionInfo.IsAccumulate = true;

            // 누적금액 정보 들고있는곳이 여기라 여기서 그냥 빅윈 만들어줘버린다!!
            SlotWinInfo bigwin = SlotWinInfo.CalculateWinInfo(Master_SlotGameBase.instance.Variable.GetTotalBet(), resultMoney, false, "B1", currentTurn);
            bigwin.IsAccumulate = true;

            // 여기서 반드시 덮어씌움
            descriptionInfo.BigWinIndex = bigwin.BigWinIndex;

            // 윈영역 누적
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowWinArea, descriptionInfo);

            if (0 < bigwin.BigWinIndex) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowBigWinPopupAndWinArea, bigwin);
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.WinDescription, Master_SlotGameBase.instance.Variable.TurnTotalHit[currentTurn], bigwin);
            }
        }
        protected override void PlayMultiplierMoveSound() {
            Master_ThunderOfOlympus.instance.Sound.PlaySFX(GOO_Sound.MultiplierMove);
        }
    }
}