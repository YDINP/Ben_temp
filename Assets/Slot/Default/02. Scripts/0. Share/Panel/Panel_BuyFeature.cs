using TEMP.Slot;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Panel_BuyFeature : MonoBehaviour {
    [SerializeField]
    protected CanvasGroup canvasGroup = null;
    [SerializeField]
    protected GameObject contents = null;
    [SerializeField]
    protected Graphic_NumericText featrueCostLabel = null;
    [SerializeField]
    protected Text legacy_featrueCostLabel = null;
    [SerializeField]
    protected GameObject canBuyNode = null;
    [SerializeField]
    protected GameObject alreadyBuyNode = null;

    [Tooltip("비활성화 되었을때 버튼의 투명도를 설정합니다.")]
    [SerializeField]
    [Range(0f, 1f)]
    protected float popupAlpha = 0.5f;

    private eButtonState_Slot currentButtonStatus = eButtonState_Slot.None;

    protected virtual void Awake() {
        Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, eButtonState_Slot>(eSlotEventType.OnUpdateButtonState, OnUpdateBuyFeatureBtn);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnInitialized, OnInitialized);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnUpdateTotalBet, OnInitialized);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnChangeBPL, OnInitialized);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnChangeCoinValue, OnInitialized);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickChangeValueType, OnInitialized);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickBuyFeature, OnClickBuyFeature);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnGameEnd, OnGameEnd);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.HideBuyFreeSpinButton, UnActiveContetns);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.ShowBuyFreeSpinButton, ActiveContents);

        if (Master_SlotGameBase.instance.isReplayMode) {
            this.gameObject.SetActive(false);
        }
    }

    private void OnEnable() {
        if (Master_SlotGameBase.instance.Status != null) {
            OnInitialized();
        }
    }


    protected virtual void ActiveContents() {
        canvasGroup.gameObject.SetActive(true);
        canvasGroup.alpha = 1;
        canvasGroup.interactable = true;
    }

    protected virtual void UnActiveContetns() {
        canvasGroup.gameObject.SetActive(false);
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
    }

    protected virtual void HidePanel() {
        canvasGroup.alpha = popupAlpha;
        canvasGroup.interactable = false;
    }

    protected virtual void ShowPanel() {
        if (Master_SlotGameBase.instance.player.m_PlayerData.GameMoney >= (ulong)(Master_SlotGameBase.instance.Status.GetBuyFeatureCost() * Master_SlotGameBase.instance.Variable.GetTotalBet())) {
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
        } else HidePanel();
    }

    protected virtual void ActivePanel(bool active) {
        if (canBuyNode != null) canBuyNode.SetActive(active);
        if (alreadyBuyNode != null) alreadyBuyNode.SetActive(!active);
        if (featrueCostLabel != null) featrueCostLabel.gameObject.SetActive(active);
        if (legacy_featrueCostLabel != null) legacy_featrueCostLabel.gameObject.SetActive(active);
    }

    protected virtual void OnInitialized() {
        if (featrueCostLabel != null) featrueCostLabel.SetText(Global_SlotCommonData.CommaString(Master_SlotGameBase.instance.Status.GetBuyFeatureCost() * Master_SlotGameBase.instance.Variable.GetTotalBet()));
        else legacy_featrueCostLabel.text = Global_SlotCommonData.CommaString(Master_SlotGameBase.instance.Status.GetBuyFeatureCost() * Master_SlotGameBase.instance.Variable.GetTotalBet());
        OnGameEnd();

        if (CheckIsFeatureDisable()) {
            HidePanel();
        } else {
            if (currentButtonStatus == eButtonState_Slot.None || currentButtonStatus == eButtonState_Slot.CanSpin) {
                ShowPanel();
            }
        }
    }

    protected virtual bool CheckIsFeatureDisable() {
        return Master_SlotGameBase.instance.player.GetGameMoney() < (ulong)(Master_SlotGameBase.instance.Status.GetBuyFeatureCost() * Master_SlotGameBase.instance.Variable.GetTotalBetCoinValue());
    }

    protected virtual void OnClickBuyFeature() {
        ActivePanel(false);
    }

    protected virtual void OnGameEnd() {
        if (Master_SlotGameBase.instance.Variable.AutoSpinCount != 0) {
            HidePanel();
        } else {
            ActivePanel(true);
            ShowPanel();
        }
    }

    /// <summary>
    /// 버튼 활성화 유무를 체크합니다.
    /// 1. 현재 보유 금액이 피쳐 구매 금액보다 낮을 경우 비활성화
    /// 2. BottomUI에서 ButtonState를 넘겨 받아, CansSpin 혹은 Nothing인 경우에만 활성화되도록 합니다.
    /// </summary>
    protected virtual void OnUpdateBuyFeatureBtn(eButtonState_Slot _currentButtonStatus) {
        currentButtonStatus = _currentButtonStatus;

        if (Master_SlotGameBase.instance.player.GetGameMoney() < (ulong)(Master_SlotGameBase.instance.Status.GetBuyFeatureCost() * Master_SlotGameBase.instance.Variable.GetTotalBetCoinValue())) {
            HidePanel();
            return;
        }

        if (Master_SlotGameBase.instance.Variable.RemainAutoSpinCount()) {
            HidePanel();
            return;
        }

        if (Master_SlotGameBase.instance.Variable.Antebet) {
            HidePanel();
            return;
        }

        switch (_currentButtonStatus) {
            case eButtonState_Slot.None:
                ShowPanel();
                break;
            case eButtonState_Slot.CanSpin:
                ShowPanel();
                break;
            case eButtonState_Slot.CanSkip:
                HidePanel();
                break;
            case eButtonState_Slot.DoNothing:
                HidePanel();
                break;
        }
    }

    public virtual void OnClickBtn() {
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowBuyFeaturePopup);
    }
}
