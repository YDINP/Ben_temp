using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TEMP.Network;
using TEMP.Slot;
using UnityEngine;
using static TEMP.Slot.Global_SlotCommonData;

public class Panel_HoldemHistoryPopup : MonoBehaviour {
    [SerializeField]
    private Graphic_PopUp PopUp;
    [SerializeField]
    private Transform content;
    [SerializeField]
    private GameObject historyObj;

    List<SlotHistoryData> holdemHistoryDataList = new List<SlotHistoryData>();
    private void Awake() {
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.ShowHoldemHistoryPopup, ShowHoldemHistoryPopup);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.ShowAutoSpinPopup, OnClickClose);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnClickAnyScreenClick, OnClickClose);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.ShowBuyFeaturePopup, OnClickClose);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.OnCloseAutoSpinPopup, OnClickClose);
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.AllClosePopup, OnClickClose);
    }


    public virtual void ShowHoldemHistoryPopup() {
        if (PopUp.IsPopUpShow) {
            PopUp.Hide();
            return;
        }

        Init();
    }
    public virtual void OnClickClose() {
        PopUp.Hide();
    }
    protected virtual void Init() {
        TR.Send(TRSlot.History(Master_SlotGameBase.instance.player.m_PlayerData.UserIdx, Master_SlotGameBase.instance.slot_number, Master_SlotGameBase.instance.player.m_PlayerData.Token, OnLoadHistory));
    }
    private void OnLoadHistory(JToken token) {
        SlotHistoryData[] tempData = TR.TryParseJObject<SlotHistoryDataList>(token).historys;

        if (tempData == null)
            tempData = new SlotHistoryData[0];

        StartCoroutine(AddHistory(tempData));

        PopUp.Show();
    }
    IEnumerator AddHistory(SlotHistoryData[] tempData) {
        for (int i = tempData.Length - 1; i >= 0; i--) {
            if (!holdemHistoryDataList.Any(x => x.roundID == tempData[i].roundID)) {
                holdemHistoryDataList.Add(tempData[i]);
                GameObject obj = GameObject.Instantiate(historyObj, content);
                obj.GetComponent<Graphic_SlotHistoryObject>().SetData(tempData[i], () => { OnClickClose(); });
                obj.transform.SetAsFirstSibling();
            }
            yield return new WaitForEndOfFrame();
        }
    }
}
