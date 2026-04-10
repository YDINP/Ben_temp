using System;
using System.Collections;
using System.Collections.Generic;
using TEMP.Slot;
using TEMP.Slot.FiveBeastsOfMyth;
using UnityEngine;

public class Panel_FiveBeastsOfMythProgressiveJackpotMiniGame : MonoBehaviour {
    [SerializeField]
    protected GameObject Popup;
    [SerializeField]
    protected Graphic_FiveBeastsOfMythPJSelectObj[] selectObjList;
    [SerializeField]
    protected Sprite[] resultSpriteList; // 선택하면 나오는 결과 이미지들
    [SerializeField]
    protected Animator[] resultAniList;

    protected Coroutine co_autoStart;
    protected int autoTimer;
    protected const int resetTimer = 10;
    protected List<int> resultList = new List<int>();
    protected bool[] selectCheck;

    protected int selectCount = 0;

    Action onEndAction = null;
    private void Awake() {
        Master_SlotGameBase.instance.Event.RegisterEvent<eFiveBeastsOfMythSlotEventType, Action>(eFiveBeastsOfMythSlotEventType.ShowProgressiveJackpotMiniGame, JoinMiniGame);
    }
    public void JoinMiniGame(Action ac) {
        onEndAction = ac;
        InitSelectObjList();
        Popup.SetActive(true);

        if (Master_SlotGameBase.instance.AutoTest || Master_SlotGameBase.instance.isReplayMode)
            co_autoStart = StartCoroutine(AutoStartTimer());
    }
    public void InitSelectObjList() {
        foreach (Graphic_FiveBeastsOfMythPJSelectObj obj in selectObjList) {
            obj.button.interactable = !Master_SlotGameBase.instance.isReplayMode;
            if (obj.isActiveAndEnabled)
                obj.ani.Play("SelectObj_Idle", 0, 0);
        }
        resultList = new List<int>() { 0, 0, 0, 1, 1, 1, 2, 2, 2, 3, 3, 3 };
        selectCheck = new bool[selectObjList.Length];
        selectCount = 0;
    }

    protected IEnumerator EndMiniGame() {
        autoTimer = -resetTimer;

        SlotVariableFiveBeastsOfMyth variable = Master_FiveBeastsOfMyth.instance.Variable as SlotVariableFiveBeastsOfMyth;

        for (int i = 0; i < selectObjList.Length; i++) {
            if (selectCheck[i]) continue;
            int rnd = UnityEngine.Random.Range(0, resultList.Count);
            selectObjList[i].button.interactable = false;
            StartCoroutine(RoutineShowAll(selectObjList[i], resultList[rnd]));
            resultList.Remove(resultList[rnd]);
        }

        yield return new WaitForSeconds(1f);

        resultAniList[variable.JackpotType[variable.CurrentTurn]].Play("JackpotUI_Win", 0, 0);

        switch (variable.JackpotType[variable.CurrentTurn]) {
            case 3:
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Jackpot_SetPoint_Grand, variable.BetResult.after_share_jackpot[2], false);
                break;
            case 2:
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Jackpot_SetPoint_Mega, variable.BetResult.after_share_jackpot[1], false);
                break;
            case 1:
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Jackpot_SetPoint_Major, variable.BetResult.after_share_jackpot[0], false);
                break;
            default:
                Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Jackpot_SetPoint_Mini, false);
                break;
        }


        yield return new WaitForSeconds(4f);
        Popup.SetActive(false);

        Master_SlotGameBase.instance.Event.CallEvent<eFiveBeastsOfMythSlotEventType, long, Action>(eFiveBeastsOfMythSlotEventType.ShowProgressiveJackpotResult, variable.Prize[variable.CurrentTurn], () => {
            if (onEndAction != null) {
                onEndAction();
                onEndAction = null;
            }
        });
    }
    private IEnumerator RoutineShowAll(Graphic_FiveBeastsOfMythPJSelectObj obj, int rnd) {
        yield return new WaitForSeconds(2f);
        obj.i_result.sprite = resultSpriteList[rnd];
        obj.ani.Play("SelectObj_SelectNone", 0, 0);
    }

    public IEnumerator AutoStartTimer() {
        autoTimer = Master_SlotGameBase.instance.isReplayMode ? 1 : resetTimer;

        while (autoTimer > 0) {
            yield return new WaitForSeconds(1f);
            autoTimer--;
        }

        if (autoTimer > -resetTimer)
            StartCoroutine(AutoSelectMode());
    }

    public IEnumerator AutoSelectMode() {
        SlotVariableFiveBeastsOfMyth variable = Master_FiveBeastsOfMyth.instance.Variable as SlotVariableFiveBeastsOfMyth;
        int nextLevel = 0;

        for (int i = 0; i < selectObjList.Length; i++) {
            selectObjList[i].button.interactable = false;
        }

        while (variable.GetSelectCaishen(selectCount) != -1) {
            if (!selectCheck[nextLevel]) {

                yield return new WaitForSeconds(0.2f);

                Select(nextLevel++);
            } else {
                nextLevel++;
            }
        }
    }

    #region Button CallBack
    public void Select(int idx) {
        SlotVariableFiveBeastsOfMyth variable = Master_FiveBeastsOfMyth.instance.Variable as SlotVariableFiveBeastsOfMyth;
        selectCheck[idx] = true;
        selectObjList[idx].button.interactable = false;
        resultList.Remove(variable.GetSelectCaishen(selectCount));
        selectObjList[idx].i_result.sprite = resultSpriteList[variable.GetSelectCaishen(selectCount++)];
        selectObjList[idx].ani.Play("SelectObj_Select", 0, 0);

        if (variable.GetSelectCaishen(selectCount) == -1) {
            StartCoroutine(EndMiniGame());
        } else {
            if (Master_SlotGameBase.instance.AutoTest || Master_SlotGameBase.instance.isReplayMode) {
                if (co_autoStart != null)
                    StopCoroutine(co_autoStart);
                co_autoStart = StartCoroutine(AutoStartTimer());
            }
        }
    }
    #endregion
}
