using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot {
    public class Panel_MultiplyDescription : MonoBehaviour {
        public Graphic_NumericText SpinWinMoneyLabel = null;

        public Graphic_NumericText MultiplyAmountLabel = null;

        public Graphic_NumericText EndAnimAmountLabel = null;

        public Graphic_NumericText FlyingMultiply = null;

        public CanvasGroup MultiplyDescription = null;

        public Graphic_NumericText FreeMultiplyer = null;

        protected long _multiAmount = 0;
        protected long _sumAmount = 0;

        protected virtual void Awake() {
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, long, Vector3>(eSlotEventType.OnIncreaseMultifly, OnIncreaseMultiply);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, long, string>(eSlotEventType.OnIncreaseFreespinWinMoney, OnIncreaseFreespinWinMoney);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnHideMultiflyPanel, OnHideMultiflyPanel);
            Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, long>(eSlotEventType.OnMergeMultiflyPanel, OnMergeMultiflyPanel);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.FreeSpinGainedPopupClose, ClearMultiplysum);
            Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnIncreaseSumMultifly, OnIncreaseSumMultifly);
        }

        protected virtual void OnClearFreeMultiply() {
            _multiAmount = 0;
            MultiplyAmountLabel.gameObject.SetActive(false);
        }

        /// <summary>
        /// multiply 연출 패널 초기화 부분
        /// </summary>
        protected virtual void ClearMultiflyPanel() {
            _multiAmount = 0;
            MultiplyAmountLabel.SetText(_multiAmount.ToString());
            EndAnimAmountLabel.gameObject.SetActive(false);
            FlyingMultiply.gameObject.SetActive(false);
            SpinWinMoneyLabel.SetTextWithoutAnim(0);
        }

        /// <summary>
        ///  multiply 연출 처음 시작할때 당첨금 초기화부터
        /// </summary>
        protected virtual void OnShowMultiflyPanel() {
            ClearMultiflyPanel();
            MultiplyDescription.DOFade(1, 0.5f);
        }

        /// <summary>
        /// multiply 연출 끝나서 가려줌
        /// </summary>
        protected virtual void OnHideMultiflyPanel() {
            MultiplyDescription.DOFade(0, 0.5f).OnComplete(() => {
                ClearMultiflyPanel();
            });
        }

        protected virtual void OnIncreaseFreespinWinMoney(long amount, string hitSymbolName) {

            // S1 심볼일때는 show panel 을 따로 해주지 않는다. S1 단독 히트일때는 패널을 보여주면 안되기 때문.
            if (SpinWinMoneyLabel.CurrentNumber() == 0 && hitSymbolName != "S1") {
                OnShowMultiflyPanel();
            }

            SpinWinMoneyLabel.SetLinearText(amount, 2, null);
        }

        /// <summary>
        /// 총합계 배율 UI 에서 배율 올려주는 부분
        /// </summary>
        protected virtual void OnIncreaseSumMultifly() {
            if (_sumAmount <= 0) {
                return;
            }

            StartCoroutine(IncreaseSumMultiplyRoutine());
        }

        protected virtual IEnumerator IncreaseSumMultiplyRoutine() {

            long amount = _sumAmount;

            // 일단 누적 증가
            _multiAmount = _multiAmount + amount;

            // 날라가는 배율 텍스트 세팅 후 날림.. 날라가는 시간은 0.9초
            SetMultiplyAmountText(FlyingMultiply, amount);

            Vector3 worldpos = FreeMultiplyer.transform.position;

            // -0.899 는 멀티플라이어 심볼 프리팹에서 label 이 위로 올라가있는 수치임!!! 정확한 위치 계산을 위해 넣은것이므로 심볼프리팹이 바뀌면 같이 바뀌어야함..
            FlyingMultiply.transform.position = worldpos;

            //FlyingMultiply.transform.GetComponent<Animation>().Play("MultiplyScaleAnim");

            yield return new WaitForSeconds(0.3f);

            PlaySumMultiplierMove();

            FlyingMultiply.transform.DOMove(MultiplyAmountLabel.transform.position, 0.4f).OnComplete(() => {
                FlyingMultiply.gameObject.SetActive(false);
            });

            yield return new WaitForSeconds(0.4f);

            SetMultiplyAmountText(MultiplyAmountLabel, _multiAmount);

            MultiplyAmountLabel.transform.DOScale(new Vector3(1.4f, 1.4f, 1), 0.1f).OnComplete(() => {
                MultiplyAmountLabel.transform.DOScale(Vector3.one, 0.1f);
            });
        }

        protected virtual void PlaySumMultiplierMove() {
            //GateOfOlympusSound._instance.GateOfOlympusSoundList[eGOOSound.SumMultiplierMove].Play();
        }

        /// <summary>
        /// 배수심볼에서 배율 올려주는 부분
        /// </summary>
        protected virtual void OnIncreaseMultiply(long amount, Vector3 fromPos) {
            StartCoroutine(IncreaseMultiplyRoutine(amount, fromPos));
        }

        protected virtual IEnumerator IncreaseMultiplyRoutine(long amount, Vector3 fromPos) {
            // 일단 누적 증가
            _multiAmount = _multiAmount + amount;

            // 날라가는 배율 텍스트 세팅 후 날림.. 날라가는 시간은 0.9초
            SetMultiplyAmountText(FlyingMultiply, amount);

            Vector3 worldpos = fromPos;

            // -0.899 는 멀티플라이어 심볼 프리팹에서 label 이 위로 올라가있는 수치임!!! 정확한 위치 계산을 위해 넣은것이므로 심볼프리팹이 바뀌면 같이 바뀌어야함..
            FlyingMultiply.transform.position = new Vector3(worldpos.x + 0.1f, worldpos.y, 0);
            //FlyingMultiply.transform.position = new Vector3(worldpos.x - 0.251f, worldpos.y - 0.899f, worldpos.z);

            //FlyingMultiply.transform.GetComponent<Animation>().Play("MultiplyScaleAnim");

            PlayMultiplierMoveSound();

            yield return new WaitForSeconds(0.3f);

            FlyingMultiply.transform.DOMove(MultiplyAmountLabel.transform.position, 0.4f).OnComplete(() => {
                FlyingMultiply.gameObject.SetActive(false);
            });

            yield return new WaitForSeconds(0.4f);

            //MultiplyXNode.gameObject.SetActive(true);
            SetMultiplyAmountText(MultiplyAmountLabel, _multiAmount);

            FlyingMultiply.transform.DOScale(new Vector3(1.4f, 1.4f, 1), 0.1f).OnComplete(() => {
                FlyingMultiply.transform.DOScale(Vector3.one, 0.1f);
            });
        }

        protected virtual void SetMultiplyAmountText(Graphic_NumericText mul, long amount) {
            mul.gameObject.SetActive(true);
            mul.transform.localScale = Vector3.one;
            mul.SetText("x" + amount.ToString());
        }

        protected virtual void PlayMultiplierMoveSound() {
            //GateOfOlympusSound._instance.GateOfOlympusSoundList[eGOOSound.MultiplierMove].Play();
        }

        /// <summary>
        /// 현재까지 누적된 배수, 당첨금 총합해서 merge 해주는 부분
        /// </summary>
        protected virtual void OnMergeMultiflyPanel(long result) {
            StartCoroutine(MergeRoutine(result));
        }

        protected virtual IEnumerator MergeRoutine(long result) {
            MultiplyAmountLabel.gameObject.SetActive(false);
            EndAnimAmountLabel.gameObject.SetActive(true);

            EndAnimAmountLabel.SetText(MultiplyAmountLabel.GetText());
            EndAnimAmountLabel.transform.position = MultiplyAmountLabel.transform.position;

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
            //descriptionInfo.BigWinIndex = 0;

            // 윈영역 누적
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowWinArea, descriptionInfo);

            if (0 < bigwin.BigWinIndex) {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowBigWinPopupAndWinArea, bigwin);
            }
        }

        protected virtual void PlayMultiplierMergeSound() {
            //GateOfOlympusSound._instance.GateOfOlympusSoundList[eGOOSound.MultiplierMerge].Play();
        }

        protected virtual void ClearMultiplysum() {
            FreeMultiplyer.gameObject.SetActive(false);
            FreeMultiplyer.SetText("0");
            _sumAmount = 0;
        }

        protected virtual void OnUpdateMultiplySum() {
            long sum = Master_SlotGameBase.instance.Variable.MultiplySum[Master_SlotGameBase.instance.Variable.CurrentTurn];

            FreeMultiplyer.gameObject.SetActive(0 < sum);
            FreeMultiplyer.SetText("x" + sum);

            _sumAmount = sum;

            FreeMultiplyer.transform.DOScale(Vector3.one, 0.1f).OnComplete(() => {
                FreeMultiplyer.transform.DOScale(new Vector3(0.75f, 0.75f, 1), 0.1f);
            });
        }
    }
}
