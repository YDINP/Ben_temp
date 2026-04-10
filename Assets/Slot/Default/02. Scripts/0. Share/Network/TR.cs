using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using TEMP.Data;
using Newtonsoft.Json.Linq;
using System;
using Newtonsoft.Json;
using TEMP.Slot;
using UnityEngine.SceneManagement;

namespace TEMP.Network {
    public static partial class TR {
        #region 네트워크 팝업
        public static class NetworkPopup {
            private static bool _isDone = false;
            private static bool _isOK = false;

            public static IEnumerator ShowPopup(Action<bool> action, int retryCount) {
                _isDone = false;
                _isOK = false;

                bool isConnected = false;

                yield return (Global_SlotCommonData.ChkNetWork(value => isConnected = value, 2));

                if (!isConnected) {
                    //PopupData data = new PopupData(ConstVar.WEB_ERROR, SetIsDone, SetIsNo);
                    //Global_EventSystem.Event.CallEvent(eEventType.TwoButtonT1, data);
                    SetIsDone();
                } else {
                    //자동 재요청
                    SetIsDone();
                }

                while (false == _isDone) { yield return null; }

                if (!_isOK || 3 < retryCount) {
                    SceneManager.LoadScene("TempScene");

                    //Master_SlotGameBase.instance.ShowMessageBox(WowPoker.MessageBoxType.Popup, ConstVar.INTERNET_ERROR);

                    //Global_EventSystem.Event.CallEvent(eEventType.OneButtonT1, new PopupData(ConstVar.INTERNET_ERROR, () => { Global_Common.ForceQuit(); }));
                    //Global_EventSystem.Event.CallEvent(eEventType.DestroyBlockT1, BlockEnum.TR);
                } else {
                    action(true);
                }
            }

            private static void SetIsDone() {
                _isDone = true;
                _isOK = true;
            }

            private static void SetIsNo() {
                _isDone = true;
                _isOK = false;
            }
        }
        #endregion
        #region 이벤트 시스템
        public static class Global_TREventSystem {
            public delegate void TREventFunc(JToken nData);
            private static Dictionary<int, DelegateList> _trEventTable = null;

            public static void ClearTREvent() {
                if (null != _trEventTable) { _trEventTable.Clear(); }
                Debug.Log("TR Event Cleared");
            }

            public static void RegisterTREvent(eTREvent eventType, TREventFunc func) {
                if (null == _trEventTable) {
                    _trEventTable = new Dictionary<int, DelegateList>();
                }

                int parseType = (int)eventType;

                if (false == _trEventTable.ContainsKey(parseType)) {
                    // 없으면 새로 추가
                    DelegateList list = new DelegateList();
                    list.AddFunction<TREventFunc>(func);

                    _trEventTable.Add(parseType, list);

                } else {
                    // 있으면 있는거에 추가
                    _trEventTable[parseType].AddFunction<TREventFunc>(func);
                }
            }

            public static void CallTREvent(eTREvent eventType, JToken ndata) {
                if (null == _trEventTable) {
                    return;
                }

                int parseType = (int)eventType;

                if (false == _trEventTable.ContainsKey(parseType)) {
                    return;
                }

                // 해당 이벤트에 달린 모든 함수를 실행.
                List<Delegate> eventList = _trEventTable[parseType].GetEventList();
                foreach (TREventFunc func in eventList) {
                    func(ndata);
                }
            }
        }
        #endregion


        #region TR Sender
        public static void Send(IEnumerator func) {

            if (null == Global_NetworkHelper.Instance) {
                return;
            }

            TRForm form = new TRForm();
            form._trRoutine = func;

            Global_NetworkHelper.Instance.AddTR(form);
        }

        public static IEnumerator RequestRoutine(Global_WebAPI webApi, OnResponseSuccess onSuccess, OnResponseError onError = null) {
            if (onError == null) { onError = DefaultErrorHandler; }

            UnityWebRequest request = webApi.WebRequest();
            request.timeout = 10;

            using (request) {
                yield return request.SendWebRequest();
                eErrorSymbol errorSymbol = eErrorSymbol.UNKNOWN;
                //JToken parsedResult = null;
                JToken eventResult = null;

                if (request.result != UnityWebRequest.Result.Success) {
                    // 각종 네트워크 문제가 있을 경우 재접속 팝업을 띄워준다.
                    Debug.Log("TR Network Error Found : " + request.url + "\nError : " + request.error);

                    if (request.error.Contains("Cannot connect"))
                        yield break;

                    webApi.SetRetry();

                    // 재접속 팝업이 정상적으로 뜨면 rv 에 true 가 반환.
                    bool rv = true;
                    if (webApi.RetryCount > 3)
                        rv = false;
                    yield return NetworkPopup.ShowPopup(value => rv = value, webApi.RetryCount);

                    // 재접속 확인 버튼을 누르면 다시 시도한다.
                    if (true == rv) {
                        yield return RequestRoutine(webApi, onSuccess, onError);
                    }

                    yield break;

                } else {
                    try {
                        Debug.Log("Response : " + request.downloadHandler.text + "\nFrom : " + request.url);
                        JObject data = JObject.Parse(request.downloadHandler.text);

                        errorSymbol = (eErrorSymbol)data.Value<int>("errorcode");
                        //parsedResult = data["result"];
                        eventResult = data["events"];

                    } catch (ArgumentException) {
                        errorSymbol = eErrorSymbol.JSONPARSEERROR;
                    } catch (JsonReaderException) {
                        errorSymbol = eErrorSymbol.JSONPARSEERROR;
                    } catch (Exception e) {
                        e.Data.Add("RequestDetail", request.ToString(e));
                        throw e;
                    }
                }

                webApi.SetSuccessful();

                // 결과 처리 콜백!!
                try {
                    if (errorSymbol == eErrorSymbol.SUCCESS) {
                        onSuccess?.Invoke(JObject.Parse(request.downloadHandler.text));
                    } else {
                        onError?.Invoke(errorSymbol);
                    }
                } catch (Exception e) {
                    Debug.Log("TR 콜백에서 에러가 발생 : " + request.url + "\n" + e.ToString() + "\n" + request.downloadHandler.text);
                }

                // 혹시나 이벤트 리스트가 있으면 개별적으로 뿌려준다.
                if (null != eventResult) {
                    TREvents[] events = TryParseJObject<TREvents[]>(eventResult);
                    foreach (TREvents trEvent in events) {
                        Global_TREventSystem.CallTREvent(trEvent.eventcode, trEvent.result);
                    }
                }
            }
            request.Dispose();
        }

        public static void DefaultErrorHandler(eErrorSymbol errorSymbol) {
            //switch (errorSymbol) { }
        }
        #endregion

        #region TR Helper
        public static T TryParseJObject<T>(JToken data, string jsonText) {

#if UNITY_EDITOR
            Debug.Log(jsonText);
#endif

            T rv = default(T);

            try {
                rv = data.ToObject<T>();
            } catch {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OneButtonT1, new PopupData(ConstVar.PARSING_ERROR));

                Debug.Log("TR || 파싱 실패!! : " + '\n'
                    + "|| Types : " + typeof(T) + '\n'
                    + "|| JToken : \n" + jsonText
                    );
            }

            return rv;
        }

        public static T TryParseJObject<T>(JToken data) {
            T rv = default(T);

            try {
                rv = data.ToObject<T>();
            } catch {
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OneButtonT1, new PopupData(ConstVar.PARSING_ERROR));

                Debug.Log("TR " +
                    "|| 파싱 실패!! : " + '\n'
                    + "|| Types : " + typeof(T) + '\n'
                    + "|| JToken : \n" + data.ToString()
                    );
            }

            return rv;
        }

        #endregion

        private static string ToString(this UnityWebRequest webRequest, Exception e) {
            return string.Format("API 호출도중 예외 발생 URL : {0}({1})\n", webRequest.url, webRequest.method);
        }
    }

    #region 부수적
    public class TEMP_NetworkException : Exception {
        public TEMP_NetworkException(string msg) : base(msg) { }
    }

    public class TRForm {
        public IEnumerator _trRoutine;
    }

    public enum eTREvent {
        None = 0,
        ShowNoticePopup, //공지 팝업을 띄웁니다.
        ShowNoticeDetailPopup, //공지 상세 팝업을 띄웁니다.
        ShowProfilePopup, //프로필 팝업을 띄웁니다.
        CloseAvatarEditPopup, //아바타 변경 팝업을 끕니다.
        CloseNickEditPopup, //아바타 변경 팝업을 끕니다.
        ShowInboxGiftTab, //인박스 - 선물함 오픈
        ShowInboxTicketTab, //인박스 - 티켓박스 오픈
        ShowInboxCardTab, //인박스 - 카드덱 오픈
        ShowInboxNoticeTab, //인박스 - 알림 오픈
        ShowShopGemTab, //상점 - 보석 탭 오픈
        ShowShopCardTab, // 상점- 카드 탭 오픈

    }

    public class TREvents {
        public eTREvent eventcode;
        public JToken result;
    }

    public delegate void OnResponseSuccess(JToken nData);
    public delegate void OnResponseSuccessT1(JToken nData, int parameter);
    public delegate void OnResponseError(eErrorSymbol errorSymbol);
    #endregion
}
