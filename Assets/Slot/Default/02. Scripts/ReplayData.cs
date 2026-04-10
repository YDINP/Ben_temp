using Newtonsoft.Json.Linq;
using TEMP.Network;
using UnityEngine;
using TEMP.Slot;
using TEMP;
using System.Runtime.InteropServices;

public class ReplayData : MonoBehaviour {
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void getCurrentURL();

    public static void GetCurrentURL() {
        getCurrentURL();
    }
#endif
    static public replayData replaydata;

    public void LoadSceneFromUrl(string str) {
        string[] data = str.Split("?");

        if (!string.IsNullOrEmpty(str) || data.Length > 1) {
            int index = data[1].IndexOf('=');
            string value;

            if (index != -1) {
                value = data[1].Substring(index + 1);

                value = TempEncrypt.Decrypt(value);
                Debug.Log("value : " + value);
                replaydata = JsonUtility.FromJson<replayData>(value);
                Debug.Log("replaydata.slotnum : " + replaydata.slotnum);
                Master_TempScene.instance.OnLoadScene(replaydata.slotnum);
            }
        }
    }


    public static void GetReplay() {
        replayData data = replaydata;
        TR.Send(TRSlot.HistoryDetail(data.useridx, data.slotnum, data.usertoken, data.roundId, StartReplay));
    }
    public static void StartReplay(JToken token) {
        Master_SlotGameBase.instance.Variable.Init(0);
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnPreBetting);
        Master_SlotGameBase.instance.BetResponse(token);
    }
}

public class SlotHistoryData {
    public string betTime;
    public string roundID;
    public long paysum;
    public long totalbet;
}
public class replayData {
    public int useridx;
    public int slotnum;
    public string usertoken;
    public string roundId;
}
