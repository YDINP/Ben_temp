using System.Collections.Generic;
using System;
using UnityEngine;

public enum eSlotEventType {
    None = 0,

    #region 슬롯 진행
    OnInitialized,

    /// <summary> 슬롯이 시작했을때 호출되는 이벤트 </summary>
    OnSpinStart,
    /// <summary> 릴의 스핀이 끝나고 바운스가 시작될때 호출되는 이벤트 </summary>
    ReelEndBounce,
    /// <summary> 슬롯이 끝났을때 호출되는 이벤트 </summary>
    OnGameEnd,
    /// <summary> 슬롯이 끝나서 모든 스핀이 멈춘 상태에서 호출되는 이벤트 </summary>
    OnAllSpinEnd,
    /// <summary> 슬롯의 결과중 히트된 내용이 없을때 호출되는 이벤트 </summary>
    NoHitEvent,
    /// <summary> 슬롯의 결과중 히트된 내용이 있을때 호출되는 이벤트 </summary>
    HitEvent,
    /// <summary> 슬롯의 결과중 피쳐 당첨시 호출되는 이벤트</summary>
    FeatureHit,
    #endregion

    #region 슬롯 조작
    OnClickAnyScreenClick,

    TryBet,
    TrySpacebarSkipBtn,
    TryStartAuto,

    OnClickChangeValueType,
    OnClickAutoPlay,
    OnClickSpinBtn,
    OnClickStopBtn,
    OnClickMute,
    OnClickMenuPanel,

    /// <summary> 인접한 다른 릴이 멈추도록 합니다. </summary>
    OnNextReelStop,

    #endregion

    #region 프리스핀
    FreeSpinCountAdded,
    FreeSpinEnd,
    FreeSpinGainedPopupClose,
    ShowFreeSpinGained,
    ShowFreeSpinResult,
    OnClickBuyFeature,

    #endregion


    #region 빅윈 팝업

    EndBigwinPopup,
    ShowBigWinPopupAndWinArea,
    ShowBigwinPopup,

    #endregion

    #region 바이 프리스핀
    /// <summary> 프리스핀 구매 버튼을 감춥니다. </summary>
    HideBuyFreeSpinButton,
    /// <summary> 프리스핀 구매 버튼을 보여줍니다. </summary>
    ShowBuyFreeSpinButton,
    #endregion

    #region 하단 패널 UI

    OnUpdateBottomLayout,
    OnChangeBottomUI,
    OnChangeBottomUI_Orientation,
    OnClickBetContorlByBottomUI,
    OnUpdateDescription,
    OnWinDesciptionEnd,
    WinDescription,
    ClearDescription,
    ShowWinArea,
    UpdateFreeSpinCount,
    UpdateReSpinCount,
    OnUpdateButtonState,
    OnUpdateAutoSpinReset,
    OnMobileBtnUpdate,
    TurnOnOffBetBtn,
    /// <summary> 바텀 UI에서 키는 팝업들을 모두 닫습니다. </summary>
    AllClosePopup,
    #endregion

    OnPreBetting,
    OnSelectReply,
    ShowAutoSpinPopup,

    OnUpdateAuto,
    OnUpdateAutoCount,
    OnUpdateTotalBetBtn,
    TurnFreeSpinCount,
    OnUpdateMuteBtn,

    HideCurrentCredit,
    ShowCurrentCredit,

    OnChangeCoinValue,
    OnChangeBPL,

    EndReelBurning,
    OnProgressInfoClear,
    OnCanSkipSpin,
    OnSkipStopComplete,
    OnCompleteGameActive,
    ShowReelBurning,
    ShowAutoPlayPopup,
    AutoSpinRestore,
    OnUpdateTotalBet,
    OnStopEachReel,
    OnReelInPlace,
    OnBetReply,
    OnBetReplyFeature,
    OnBetReplyProgressgame,
    LoadSnapShot,
    OnChangeSpinType,
    WinAnimationSkip,
    NextReelBurningVFX,
    ShowTransition,
    OnUpdateActiveBtn,
    OnUpdateMoblieSpin,
    OnChangeSpacebar,
    BetControlForceClose,
    OnChangeTotalBetIndex,
    OnUpdateQuickSpinPanel,
    InputEscape,
    InputEscapeEnd,
    ShowBuyFeaturePopup,
    OnCloseAutoSpinPopup,
    SyncQuickToggle,

    #region 공통팝업
    OnClickMenu,
    OnClickPayTable,
    OneButtonT1,
    TwoButtonT1,
    NoButtonT1,
    #endregion


    #region 메가웨이
    UpdateMegaWayCounting,
    #endregion

    #region 텀블 기록 팝업
    OnAddTumbleRecord,
    OnClearTumbleRecord,
    #endregion

    #region 배수 정산 팝업
    OnIncreaseMultifly,
    OnIncreaseFreespinWinMoney,
    OnHideMultiflyPanel,
    OnMergeMultiflyPanel,
    OnIncreaseSumMultifly,
    #endregion

    #region 웹 페이지
    Web_EnablePage,
    Web_DisablePage,
    #endregion

    #region 잭팟
    Jackpot_SetPoint_Grand,
    Jackpot_SetPoint_Mega,
    Jackpot_SetPoint_Major,
    Jackpot_SetPoint_Mini,

    Jackpot_WinAnimation_Grand,
    Jackpot_WinAnimation_Mega,
    Jackpot_WinAnimation_Major,
    Jackpot_WinAnimation_Mini,
    #endregion

    ShowHoldemHistoryPopup,
    PlayPJackpotPopup,

    #region 사용 주의
    /// <summary> 별도의 슬롯 이벤트 타입이 선언된 경우, 초기값을 해당 "SlotEventTypeCount"를 초기값으로 지정하는 용도입니다. </summary>
    SlotEventTypeCount
    #endregion
}
public struct DelegateList {
    private List<Delegate> _funcList;
    public List<Delegate> GetEventList() { return _funcList; }

    public void AddFunction<T>(T func) {
        if (null == _funcList) {
            _funcList = new List<Delegate>();
        }

        _funcList.Add(func as Delegate);
    }
    public void RemoveFunction<T>(T func) {
        if (null == _funcList) {
            return;
        }

        _funcList.Remove(func as Delegate);
    }
    public bool IsEmpty() {
        if (null == _funcList) {
            return true;
        }

        if (_funcList.Count <= 0) {
            return true;
        }

        return false;
    }
}
public class EventSystem_Slot {
    private const string TAG = "EventSystem_Slot";

    // delegate 변수로 사용할 것들.
    public delegate void EventFunc();
    public delegate void EventFunc<T>(T param1);
    public delegate void EventFunc<T1, T2>(T1 param1, T2 param2);


    // 실제 ui event 함수들을 들고있는 dictionary
    protected Dictionary<int, DelegateList> _eventTable = null;

    public void ClearEvent() {
        if (null != _eventTable) {
            _eventTable.Clear();
        }
        Debug.Log(TAG + " UI Event Cleared");
    }

    private bool IsEventTableNull() {
        if (null == _eventTable)
            return true;

        return false;
    }

    #region 이벤트 호출 부분. 원하는 이벤트 이름과 인자로 전달할 내용을 전달하면 된다.
    public void CallEvent<EventType>(EventType eventType) {
        if (null == _eventTable) {
            return;
        }

        int parseType = (int)Enum.ToObject(typeof(EventType), eventType);

        if (false == _eventTable.ContainsKey(parseType)) {
            Debug.Log(TAG + " 등록되지 않은 이벤트입니다 : " + eventType);
            return;
        }

        // 해당 이벤트에 달린 모든 함수를 실행.
        List<Delegate> eventList = _eventTable[parseType].GetEventList();
        for (int idx = 0; idx < eventList.Count; idx++) {
            (eventList[idx] as EventFunc)();
        }
    }

    public void CallEvent<EventType, T>(EventType eventType, T param) {
        if (null == _eventTable) {
            return;
        }

        int parseType = (int)Enum.ToObject(typeof(EventType), eventType);

        if (false == _eventTable.ContainsKey(parseType)) {
            Debug.Log(TAG + "등록되지 않은 이벤트입니다 : " + eventType);
            return;
        }

        // 해당 이벤트에 달린 모든 함수를 실행.
        List<Delegate> eventList = _eventTable[parseType].GetEventList();
        foreach (EventFunc<T> func in eventList) {
            func(param);
        }
    }

    public void CallEvent<EventType, T1, T2>(EventType eventType, T1 param1, T2 param2) {
        if (null == _eventTable) {
            return;
        }

        int parseType = (int)Enum.ToObject(typeof(EventType), eventType);

        if (false == _eventTable.ContainsKey(parseType)) {
            Debug.Log(TAG + " 등록되지 않은 이벤트입니다 : " + eventType);
            return;
        }



        // 해당 이벤트에 달린 모든 함수를 실행.

        List<Delegate> eventList = _eventTable[parseType].GetEventList();
        foreach (EventFunc<T1, T2> func in eventList) {
            func(param1, param2);
        }

    }
    #endregion

    #region  UI 이벤트 등록 부분. 인자 개수에 따라서 다른 RegisterUIEvent 함수로 등록하면 된다.
    public void RegisterEvent<EventType>(EventType eventType, EventFunc func) where EventType : Enum {
        if (null == _eventTable) {
            _eventTable = new Dictionary<int, DelegateList>();
        }

        int parseType = (int)Enum.ToObject(typeof(EventType), eventType);

        // 이벤트가 아얘 없었으면 새로 할당해주어야 한다.
        if (false == _eventTable.ContainsKey(parseType)) {
            DelegateList list = new DelegateList();
            list.AddFunction(func);
            _eventTable.Add(parseType, list);
        } else {
            // 이벤트에 함수 추가.
            _eventTable[parseType].AddFunction(func);
        }
    }

    public void RegisterEvent<EventType, T>(EventType eventType, EventFunc<T> func) where EventType : Enum {
        if (null == _eventTable) {
            _eventTable = new Dictionary<int, DelegateList>();
        }

        int parseType = (int)Enum.ToObject(typeof(EventType), eventType);

        // 이벤트가 아얘 없었으면 새로 할당해주어야 한다.

        if (false == _eventTable.ContainsKey(parseType)) {
            DelegateList list = new DelegateList();
            list.AddFunction<EventFunc<T>>(func);

            _eventTable.Add(parseType, list);
        } else {
            // 이벤트에 함수 추가.
            _eventTable[parseType].AddFunction<EventFunc<T>>(func);
        }
    }
    public void RegisterEvent<EventType, T1, T2>(EventType eventType, EventFunc<T1, T2> func) where EventType : Enum {
        if (null == _eventTable) {
            _eventTable = new Dictionary<int, DelegateList>();
        }

        int parseType = (int)Enum.ToObject(typeof(EventType), eventType);



        // 이벤트가 아얘 없었으면 새로 할당해주어야 한다.

        if (false == _eventTable.ContainsKey(parseType)) {
            DelegateList list = new DelegateList();
            list.AddFunction<EventFunc<T1, T2>>(func);

            _eventTable.Add(parseType, list);

        } else {

            // 이벤트에 함수 추가.

            _eventTable[parseType].AddFunction<EventFunc<T1, T2>>(func);
        }

    }

    public void RemoveEvent<EventType>(EventType eventType, EventFunc func) {
        if (null == _eventTable) {
            return;
        }

        int parseType = (int)Enum.ToObject(typeof(EventType), eventType);

        // 이벤트가 있어야 지워줄 것도 있다..

        if (true == _eventTable.ContainsKey(parseType)) {

            _eventTable[parseType].RemoveFunction<EventFunc>(func);
        }
    }
    public void RemoveEvent<EventType, T>(EventType eventType, EventFunc<T> func) {
        if (null == _eventTable) {
            return;
        }

        int parseType = (int)Enum.ToObject(typeof(EventType), eventType);

        // 이벤트가 있어야 지워줄 것도 있다..
        if (true == _eventTable.ContainsKey(parseType)) {
            _eventTable[parseType].RemoveFunction<EventFunc<T>>(func);
        }
    }
    #endregion
}