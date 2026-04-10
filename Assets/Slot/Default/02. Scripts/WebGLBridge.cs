using TEMP.Data;
using TEMP.Network;
using Newtonsoft.Json;
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Windows;
using TEMP.Slot;

public class WebGLBridge : MonoBehaviour {
#if UNITY_WEBGL && !UNITY_EDITOR
    public static WebGLBridge Instance { get; private set; }

    [DllImport("__Internal")]
    private static extern void gameEnd();
    [DllImport("__Internal")]
    private static extern void gameStart();
    [DllImport("__Internal")]
    private static extern bool isMobileDevice();
    [DllImport("__Internal")]
    private static extern void startLoading();
    [DllImport("__Internal")]
    private static extern void sendLocalMessage(string data);
    [DllImport("__Internal")]
    private static extern bool checkInterentConnection();
    [DllImport("__Internal")]
    private static extern void openGamePage(string url, string info);
    [DllImport("__Internal")]
    private static extern void getUrlParams();
    [DllImport("__Internal")]
    private static extern void copyLink(string text);

    public static bool isReplayModeCheck = false;

    private void Awake() {
        if (null == Instance) {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
            WebGLInput.captureAllKeyboardInput = true;
        } else {
            Destroy(this.gameObject);
        }
    }

    public void StartLoading() {
        startLoading();
        GetUrlParams();
    }

    /// <summary>
    /// JS 포커싱 바뀔때마다 호출됨
    /// </summary>
    /// <param name="visibilityState"></param>
    void OnVisibilityChange(string visibilityState) {
        System.Console.WriteLine("[" + System.DateTime.Now + "] the game switched to " + (visibilityState == "visible" ? "foreground" : "background"));
    }
    
    public void UpdateOrientation(int value) {
        Master_Orientate.UpdateOrientation(value == 0);
    }
    public void GameEnd() {
        gameEnd();
    }
    public void GameStart() {
        gameStart();
    }
    public void GetUrlParams() {
        getUrlParams();
    }
    public void ReplayStart(string url) {
        Debug.Log("URL : " + (string)url);
        if ((string)url == "")
            return;
        isReplayModeCheck = true;
        ReplayData.GetCurrentURL();
    }
    public void InputSpacebar() {
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickSpinBtn);    
    }
    /// <summary>
    /// 0 : 돈이 없을 경우.
    /// 1 : 중복 접속.
    /// 2 : 타임아웃.
    /// 3 : 서버 접속 오류.
    /// </summary>
    /// <param name="code"></param>
    public void Disconnect(int code) {
        Debug.Log(code);
        //OnDisconnected(code);
    }

    /// <summary>
    /// 웹 환경에서 현재 모바일인지를 판단합니다. 
    /// <br> 1 : 모바일 </br>
    /// <br> 2 : 그외 + PC </br>
    /// </summary>
    public bool IsMobileDevice() {
        return isMobileDevice();
    }

    public void WebLog(string data) {
        Debug.Log(data);
    }

    /// <summary>
    /// 현재 인터넷이 연결된상태인지를 체크합니다.
    /// </summary>
    public bool IsInterentConnection() {
        return checkInterentConnection();
    }
    
    /// <summary>
    /// 웹상에서 해당 페이지 활성화된 경우에 호출됩니다.
    /// </summary>
    public void OnEnablePage() {
        Debug.Log("OnEnablePage");
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Web_EnablePage);
    }

    /// <summary>
    /// 웹상에서 해당 페이지가 비활성화된 경우 호출됩니다.
    /// </summary>
    public void OnDisablePage() {
        Debug.Log("OnDisablePage");
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Web_DisablePage);
    }
    
    public void OpenGamePage(string url , string data) {
        openGamePage(url, data);
    }
    public void CopyLink(string text) {
        copyLink(text);
    }
#endif
}