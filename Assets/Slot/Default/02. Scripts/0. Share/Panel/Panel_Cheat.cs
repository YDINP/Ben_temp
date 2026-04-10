using UnityEngine;
using UnityEngine.UI;
using TEMP.Slot;
using TMPro;
using Newtonsoft.Json.Linq;
using TEMP.Network;
using static TEMP.Slot.Global_SlotCommonData;
using System;

public class Panel_Cheat : MonoBehaviour {
    [SerializeField]
    private GameObject BtnCheat = null;
    [SerializeField]
    private GameObject CheatPanel = null;


    public static bool isActiveCheatWindow = false;

    [SerializeField]
    protected TMP_InputField EditBox = null;
    [SerializeField]
    private TMP_Text versionLabel = null;
    [SerializeField]
    private TMP_Text engine_versionLabel = null;
    //[SerializeField]
    //private Text server_versionLabel = null;
    //[SerializeField]
    //private Text json_versionLabel = null;
    [SerializeField]
    private GameObject SymbolHitPanel = null;
    [SerializeField]
    private GameObject BigwinPanel = null;
    [SerializeField]
    private GameObject VersionNode = null;
    [SerializeField]
    private Text FrameEditBox = null;
    private void Awake() {
#if RELEASE
        Destroy(gameObject);
#endif
    }

    private void OnInitialized() {
        //server_versionLabel.text = Master_SlotGameBase.instance.Status.ServerVersion;
        //json_versionLabel.text = "JSON 버전 : " + Master_SlotGameBase.instance.Status.JsonVersion;
        //FrameEditBox.text = Application.targetFrameRate.ToString();
    }

    private void Start() {
        versionLabel.text = "슬롯 버전 : " + Master_SlotGameBase.slot_version;
        engine_versionLabel.text = "엔진 버전 : " + Global_SlotCommonData.engine_Version;
    }

    public void OnClickCheatOpen() {
        BtnCheat.SetActive(false);
        CheatPanel.SetActive(true);

        isActiveCheatWindow = true;
    }

    public void OnClickVersionOpen() {
        VersionNode.SetActive(!VersionNode.activeSelf);
    }

    public void OnClickOK() {
        ParseCheat(EditBox.text);
    }

    public void OnClickClose() {
        BtnCheat.SetActive(true);
        CheatPanel.SetActive(false);

        isActiveCheatWindow = false;
    }

    public void OnClickSymbolHitPanel() {
        BigwinPanel.SetActive(false);
        SymbolHitPanel.SetActive(!SymbolHitPanel.activeSelf);
    }

    public void OnClickBigwinPanel() {
        SymbolHitPanel.SetActive(false);
        BigwinPanel.SetActive(!BigwinPanel.activeSelf);
    }
    public void OnClickDisconnect() {
        //Global_Common.Slot.Disconnect(() => {
        //    NoticeInfo info = new NoticeInfo();
        //    info.ContentTxt = "로그인하십시오!";
        //    info.NoticeType = eNoticeType.ForceQuit;
        //    Global_EventSystem.CallParam1(eEventType.ShowNotice, info);
        //    Global_EventSystem.Call(eEventType.Disconnect);
        //});
    }

    private void ParseCheat(string txt) {
        string[] tokens = txt.ToLower().Split(' ');


        switch (tokens[0]) {
            case "/symbol":
                SymbolCheat(tokens);
                break;
            case "/symbolante":
                SymbolAnteCheat(tokens);
                break;
            case "/json":
                Master_SlotGameBase.instance.Variable.IsCheatData = true;
                Master_SlotGameBase.instance.Variable.Init(0);
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnPreBetting);
                Master_SlotGameBase.instance.BetResponse(JObject.Parse(tokens[1]));
                Master_SlotGameBase.instance.Variable.IsCheatData = (!Master_SlotGameBase.instance.Variable.BetResult.select);
                //Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnBetReply);
                break;
            case "/stoppos":
                StopPosCheat(tokens);
                break;
            case "/fixed":
                FixedCheat(tokens);
                break;
            case "/fixedspecial":
                FixedCheatSpecial(tokens);
                break;
            case "/fixedrandreel":
                FixedRandReel(tokens);
                break;
            case "/progressjson":
                Master_SlotGameBase.instance.Status.ProgressGame = TR.TryParseJObject<BetResult>(tokens[1]);
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnCompleteGameActive);
                FixedSpecialList(tokens);
                break;
            case "/fixedspeciallist":
                FixedSpecialList(tokens);
                break;
        }
    }
    private void SymbolCheat(string[] tokens) {
        // tokens 배열에서 index 2부터 끝까지의 부분 배열을 가져옵니다.
        string[] symbolTokens = new ArraySegment<string>(tokens, 2, tokens.Length - 2).ToArray();

        // ','를 사용하여 문자열 배열을 결합합니다.
        string symbolString = string.Join(",", symbolTokens);

        TR.Send(TRSlot.SetSymbolHit(Master_SlotGameBase.instance.player.m_PlayerData.UserIdx, Master_SlotGameBase.instance.slot_number, Master_SlotGameBase.instance.player.m_PlayerData.Token, tokens[1], symbolString, null));
    }
    private void SymbolAnteCheat(string[] tokens) {
        //string symbolString = tokens.splice(2, tokens.length - 2).join(",");

        //Global_Network.Post("/slotbet/setsymbolhit", { user: Global_Common.UserInfo.PlayerID, slotnum: Master_Slot.SlotNum, row: tokens[1], symbols: symbolString, antebet: 1 }, null);
    }
    private void StopPosCheat(string[] tokens) {
        //string beforeTokens = "";
        //string freeTokens = "";

        //string beforeRow = "-1";
        //string freeRow = "-1";

        int sperateIndex = -1;

        for (int idx = 2; idx < tokens.Length; idx++) {
            if (tokens[idx] == "|") {
                sperateIndex = idx;
                break;
            }
        }
        //if (0 < sperateIndex) {
        //    beforeTokens =tokens.splice.(2, sperateIndex - 2).join(",");
        //    beforeRow = tokens[1];

        //    freeTokens = tokens.splice(4, sperateIndex - 2).join(",");
        //    freeRow = tokens[3];
        //} else {
        //    beforeTokens = tokens.splice(2, tokens.length - 2).join(",");
        //    beforeRow = tokens[1];
        //}

        //      Global_Network.Post(
        //          "/slotbet/setpositions",

        //          {
        //          user: Global_Common.UserInfo.PlayerID,
        //		slotnum: Master_Slot.SlotNum,
        //		row: beforeRow,
        //		row_free: freeRow,
        //		positions: beforeTokens,
        //		positions_free: freeTokens,
        //	},
        //	null
        //);
    }
    private void FixedCheat(string[] tokens) {
        TR.Send(TRSlot.SetFixed(Master_SlotGameBase.instance.player.m_PlayerData.UserIdx, Master_SlotGameBase.instance.slot_number, Master_SlotGameBase.instance.player.m_PlayerData.Token, tokens[1], null));
    }

    private void FixedCheatSpecial(string[] tokens) {
        TR.Send(TRSlot.SetFixedSpecial(Master_SlotGameBase.instance.player.m_PlayerData.UserIdx, Master_SlotGameBase.instance.slot_number, Master_SlotGameBase.instance.player.m_PlayerData.Token, tokens[1], null));
    }

    private void FixedRandReel(string[] tokens) {
        //string symbolString = tokens.splice(1, tokens.length - 1).join(",");
        //Global_Network.Post("/slotbet/fixedrandreel", { slotnum: Master_Slot.SlotNum, user: Global_Common.UserInfo.PlayerID, randreel: "[" + symbolString + "]" }, null);
    }

    private void FixedSpecialList(string[] tokens) {
        TR.Send(TRSlot.SetFixedSpecialList(Master_SlotGameBase.instance.player.m_PlayerData.UserIdx, Master_SlotGameBase.instance.slot_number, Master_SlotGameBase.instance.player.m_PlayerData.Token, tokens[1], null));
        //Global_Network.Post("/slotbet/fixed", { slotnum: Master_Slot.SlotNum, user: Global_Common.UserInfo.PlayerID, fixedspeciallist: tokens[1] }, null);
    }

    public void OnClickGetFreeSpin() {
        // 프리스핀보기
        ParseCheat("/symbol 1 s1 x s1 x s1");
        OnClickClose();
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.TrySpacebarSkipBtn);
    }
    public void OnClickHitSymbol(string symbol) {
        Debug.Log(symbol);
        symbol = symbol.ToLower();
        string tmp = "/symbol 1 " + symbol + " " + symbol + " " + symbol + " p1 p2";
        //let tmp = "/symbol 1 " + symbol + " " + symbol + " " + symbol + " " + symbol + " " + symbol;
        ParseCheat(tmp);
        OnClickClose();
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.TrySpacebarSkipBtn);
    }

    public void OnClickHitAppear() {
        string tmp = "/symbol 1 x w0 w0 w0 x";
        ParseCheat(tmp);
        OnClickClose();
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.TrySpacebarSkipBtn);
    }

    public void OnClickReplay() {
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnPreBetting);
        //Master_SlotGameBase.BetResponse(JSON.parse(Global_Network.InputReplayLog));
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnBetReply);
        OnClickClose();
    }

    public void OnClickAutoPlayInifinte() {
        Master_SlotGameBase.instance.Variable.IsInfiniteAutoPlayMode = !Master_SlotGameBase.instance.Variable.IsInfiniteAutoPlayMode;
    }

    public void OnChangeFrame() {
        Application.targetFrameRate = int.Parse(FrameEditBox.text);
    }

    /// <summary>
    /// [치트] 인덱스를 입력받아서 플레이어 아이디및, 유저인덱스를 변경합니다.
    /// </summary>
    public void OnChangeInputIndex(string index) {
        Master_SlotGameBase.instance.player.m_PlayerData.UserIdx = int.Parse(index);
    }

    public void ChangeAutoClick(bool auto) {
        Master_SlotGameBase.instance.AutoTest = auto;
    }
}
