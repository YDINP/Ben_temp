using DG.Tweening;
using TEMP.Slot;
using TEMP.Sound;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Panel_BuyFeaturePopup : MonoBehaviour {

    public enum eFeatureType {
        Free,
        Bonus
    }

    [SerializeField]
    [Tooltip("피쳐 팝업의 종류를 지정할 수 있습니다.")]
    protected eFeatureType FeatureType = eFeatureType.Free;

    [SerializeField]
    protected CanvasGroup graphic = null;
    [SerializeField]
    protected GameObject frame = null;
    [SerializeField]
    protected TMP_Text T_featureCost = null;
    [SerializeField]
    protected Text legacyT_featureCost = null;


    protected virtual void Awake() {
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.ShowBuyFeaturePopup, ShowBuyFeaturePopup);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnInitialized, OnInitialized);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnUpdateTotalBet, OnInitialized);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnChangeBPL, OnInitialized);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnChangeCoinValue, OnInitialized);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickChangeValueType, OnInitialized);
    }

    protected virtual void CloseAnimation(bool isOk) {
        Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_PP_Cancle);

        frame.transform.DOLocalMove(new Vector3(0, -50), 0.1f).OnComplete(() => {
            frame.transform.DOLocalMove(new Vector3(0, 0), 0.1f).OnComplete(() => {
                frame.transform.DOLocalMove(new Vector3(0, -250), 0.2f).OnComplete(() => {
                    frame.transform.DOKill();
                });
            });
        });


        graphic.DOFade(1f, 0.2f).OnComplete(() => {
            graphic.DOFade(0f, 0.2f).OnComplete(() => {
                if (isOk) {
                    switch (FeatureType) {
                        case eFeatureType.Free:
                            Master_SlotGameBase.instance.FeatureBet(Master_SlotGameBase.instance.Status.CashItemData[0].id);
                            break;
                        case eFeatureType.Bonus:
                            Master_SlotGameBase.instance.FeatureBonusBet(Master_SlotGameBase.instance.Status.CashItemData[0].id);
                            break;
                    }
                }
                Master_SlotGameBase.instance.Variable.IsShowBuyFeaturePopup = false;

                graphic.gameObject.SetActive(false);
                graphic.DOKill();
            });
        });

        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateAuto);
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateAutoCount);


        if (Master_SlotGameBase.instance.Variable.AutoSpinCount > 0) {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.TryStartAuto);
        }
    }

    protected virtual void OnInitialized() {
        if (T_featureCost != null) T_featureCost.text = Global_SlotCommonData.CommaString(Master_SlotGameBase.instance.Status.GetBuyFeatureCost() * Master_SlotGameBase.instance.Variable.GetTotalBet());
        else legacyT_featureCost.text = Global_SlotCommonData.CommaString(Master_SlotGameBase.instance.Status.GetBuyFeatureCost() * Master_SlotGameBase.instance.Variable.GetTotalBet());
    }

    protected virtual void ShowBuyFeaturePopup() {
        graphic.gameObject.SetActive(true);

        Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_PP_Open);

        frame.transform.localPosition = new Vector3(0, -250);
        graphic.alpha = 0;

        frame.transform.DOLocalMove(new Vector3(0, 0), 0.8f).SetEase(Ease.OutBounce);
        graphic.DOFade(1f, 0.5f).OnComplete(() => {
            graphic.interactable = true;
        });

        Master_SlotGameBase.instance.Variable.IsShowBuyFeaturePopup = true;
    }

    public virtual void OnClickOK() {
        graphic.interactable = false;
        Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_PP_Ok);

        CloseAnimation(true);
    }

    public virtual void OnClickCancle() {
        graphic.interactable = false;
        CloseAnimation(false);
    }

    public virtual void OnClickDim() {
        graphic.interactable = false;
        CloseAnimation(false);
    }
}
