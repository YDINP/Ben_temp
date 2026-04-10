using DG.Tweening;
using Newtonsoft.Json.Linq;
using System;
using TEMP;
using TEMP.Network;
using TEMP.Slot;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Graphic_SlotHistoryObject : MonoBehaviour {
    [SerializeField]
    private TMP_Text t_Date; // 날짜
    [SerializeField]
    private TMP_Text t_BettingID; // 베팅 ID
    [SerializeField]
    private TMP_Text t_Mul; // 당첨 배수
    [SerializeField]
    private Graphic_NumericText t_BetMoney; // 베팅 금액
    [SerializeField]
    private Graphic_NumericText resultMoney; // 당첨금
    [SerializeField]
    private Button b_show; // 보기 버튼
    [SerializeField]
    private Button b_link; // 링크 버튼

    public void SetData(SlotHistoryData data, UnityAction callback = null) {
        DateTime dateTime = DateTime.Parse(data.betTime);
        t_Date.text = dateTime.ToString("dd.MM.yyyy" + "\n" + "HH:mm:ss");
        resultMoney.SetTextWithoutAnim(data.paysum);
        t_BettingID.text = data.roundID;
        t_BetMoney.SetTextWithoutAnim(data.totalbet);
        t_Mul.text = data.paysum / data.totalbet + "x";

        replayData replaydata = new replayData() {
            useridx = Master_SlotGameBase.instance.player.m_PlayerData.UserIdx,
            usertoken = Master_SlotGameBase.instance.player.m_PlayerData.Token,
            roundId = data.roundID,
            slotnum = Master_SlotGameBase.instance.slot_number
        };

        b_show.onClick.AddListener(() => {
            //#if UNITY_WEBGL && !UNITY_EDITOR
            //            string str = JsonUtility.ToJson(replaydata);
            //            string parsed = TempEncrypt.Encrypt(str);
            //            WebGLBridge.Instance.OpenGamePage("replay", parsed);
            //#elif UNITY_EDITOR
            TR.Send(TRSlot.HistoryDetail(replaydata.useridx, replaydata.slotnum, replaydata.usertoken, replaydata.roundId, (token) => {
                Master_SlotGameBase.instance.isReplayMode = true;
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.AllClosePopup);
                Master_SlotGameBase.instance.Variable.Init(0);
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnPreBetting);
                Master_SlotGameBase.instance.BetResponse(token);
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.HideCurrentCredit);
            }));
            //#endif
        });
        b_link.onClick.AddListener(() => {
            string str = JsonUtility.ToJson(replaydata);
            string parsed = TempEncrypt.Encrypt(str);
            string link = Application.absoluteURL + "/index.html?value=" + parsed;
            GUIUtility.systemCopyBuffer = link;
#if UNITY_WEBGL && !UNITY_EDITOR
            WebGLBridge.Instance.CopyLink(link);
#endif
        });
    }
}
