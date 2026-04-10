using TEMP.Slot;
using UnityEngine;

public class Panel_Jackpot : MonoBehaviour {
    [SerializeField]
    protected Graphic_Jackpot[] jackpots;



    protected virtual void Awake() {
        Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, long, bool>(eSlotEventType.Jackpot_SetPoint_Grand, SetTotalPoint_Grand);
        Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, long, bool>(eSlotEventType.Jackpot_SetPoint_Mega, SetTotalPoint_Mega);
        Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, long, bool>(eSlotEventType.Jackpot_SetPoint_Major, SetTotalPoint_Major);
        Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, bool>(eSlotEventType.Jackpot_SetPoint_Mini, SetTotalPoint_Mini);
        Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, long, bool>(eSlotEventType.Jackpot_WinAnimation_Grand, SetTotalPoint_Grand);
        Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, long, bool>(eSlotEventType.Jackpot_WinAnimation_Mega, SetTotalPoint_Mega);
        Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, long, bool>(eSlotEventType.Jackpot_WinAnimation_Major, SetTotalPoint_Major);
        Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, bool>(eSlotEventType.Jackpot_WinAnimation_Mini, SetTotalPoint_Mini);
    }

    protected virtual void JackPotWinUpdate() {
        var variable = Master_SlotGameBase.instance.Variable;
        if (variable.BetResult == null) // 처음 인잇 들어오는 부분 예외처리
            return;
        if (variable.IsLastTurn()) // 턴이 끝난후 잭팟금액 갱신 하는곳에 대한 예외처리
            return;
        Global_SlotCommonData.TurnData jackpotTurn = variable.BetResult.turn[variable.CurrentTurn];
        if (!jackpotTurn.isjackpot) // 잭팟인 경우에만 처리해야함. 
            return;

        // 잭팟 당첨 금액을 담아서 WinInfo를 만들어냄
        Global_SlotCommonData.SlotWinInfo winInfo = Global_SlotCommonData.SlotWinInfo.CalculateWinInfo(Master_SlotGameBase.instance.Variable.GetTotalBet(), jackpotTurn.prize, false, "J0", variable.CurrentTurn, 1f);
        winInfo.IsAccumulate = true;
        // 윈영역 누적
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.ShowWinArea, winInfo);
    }


    public virtual void SetTotalPoint_Grand(long total, bool instantText = false) {
        JackPotWinUpdate();
        foreach (var graphic in jackpots) {
            graphic.SetTotalPoint_Grand(total, instantText);
        }
    }

    public virtual void SetTotalPoint_Mega(long total, bool instantText = false) {
        JackPotWinUpdate();
        foreach (var graphic in jackpots) {
            graphic.SetTotalPoint_Mega(total, instantText);
        }
    }

    public virtual void SetTotalPoint_Major(long total, bool instantText = false) {
        JackPotWinUpdate();
        foreach (var graphic in jackpots) {
            graphic.SetTotalPoint_Major(total, instantText);
        }
    }

    public virtual void SetTotalPoint_Mini(bool instantText = false) {
        JackPotWinUpdate();
        foreach (var graphic in jackpots) {
            graphic.SetTotalPoint_Mini(Master_SlotGameBase.instance.Variable.GetTotalBet() * 10, instantText);
        }
    }
}
