using TEMP.Slot;
using TEMP.Sound;
using UnityEngine;

public class Panel_AutoSpinDetail : MonoBehaviour {
    [SerializeField] protected GameObject graphic;
    [SerializeField] protected GameObject spinCountListContent;
    [SerializeField] protected Object_SpinCount spinCount;
    [SerializeField] protected int[] autoSpinCntArry = { 10, 25, 50, 100, -1 }; // -1 : Eternity

    private void Awake() {
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.ShowAutoPlayPopup, OnClickAutoPlayDetail);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.FreeSpinEnd, FreeSpinEnd);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.AutoSpinRestore, AutoSpinRestore);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickAnyScreenClick, OnClose);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.ShowBuyFeaturePopup, OnClose);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.AllClosePopup, OnClose);

        onLoadQuickSpin();
    }
    public bool isShow() {
        return graphic.activeSelf;
    }
    private void onLoadQuickSpin() {
        if (Master_SlotGameBase.instance.Variable.CanShowQuickSpinPanel) Master_SlotGameBase.instance.Variable.CanShowQuickSpinPanel = !Master_SlotGameBase.instance.Variable.QuickSpin;
    }

    private void Start() {
        Init();
    }
    protected virtual void Init() {
        //for (int i = 0; i < autoSpinCntArry.Length; i++) {
        //GameObject g = Instantiate(spinCount.gameObject);
        //g.transform.parent = spinCountListContent.transform;
        //g.transform.localScale = Vector3.one;
        //Graphic_SpinCountObj obj = g.GetComponent<Graphic_SpinCountObj>();
        //Graphic_SpinCountObj obj = spinCountListContent.transform.GetChild(i).GetComponent<Graphic_SpinCountObj>();

        //if (autoSpinCntArry[i] == -1) {
        //    // eternity
        //    obj.t_Count.gameObject.SetActive(false);
        //    obj.eternity.gameObject.SetActive(true);
        //    obj.button.onClick.AddListener(() => { OnClickAutoCountButton(-1); });
        //    continue;
        //}

        //obj.t_Count.text = autoSpinCntArry[i].ToString();
        //obj.t_Count.gameObject.SetActive(true);
        //obj.eternity.gameObject.SetActive(false);
        //obj.button.onClick.AddListener(() => { OnClickAutoCountButton(int.Parse(obj.t_Count.text)); });
        //}
    }
    public void OnClickAutoPlayDetail() {
        if (!gameObject.activeInHierarchy) return;

        graphic.SetActive(!graphic.activeSelf);
    }
    public void OnClose() {
        if (!graphic.activeInHierarchy) return;

        graphic.SetActive(false);
    }
    public void OnClickAutoCountButton(int count) {
        graphic.SetActive(false);

        if (!Master_SlotGameBase.instance.CheckEnoughMoney()) {
            return;
        }

        Master_SlotGameBase.instance.Variable.AutoSpinCount = count;
        Master_SlotGameBase.instance.Variable.CanShowQuickSpinPanel = false;
        Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_TabClick);

        if (!Master_SlotGameBase.instance.Variable.IsShowBuyFeaturePopup) {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.TryStartAuto);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateAutoCount);
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnUpdateAuto);
        }
    }
    protected void FreeSpinEnd() {
        AutoSpinRestore();
    }

    protected void AutoSpinRestore() {
        if (Master_SlotGameBase.instance.Variable.AutoCountSave == 0) return;

        Master_SlotGameBase.instance.Variable.AutoSpinCount = Master_SlotGameBase.instance.Variable.AutoCountSave;
        Master_SlotGameBase.instance.Variable.AutoCountSave = 0;
    }
}