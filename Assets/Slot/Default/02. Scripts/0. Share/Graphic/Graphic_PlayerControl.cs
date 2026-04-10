using TEMP.Slot;
using UnityEngine;

namespace TEMP.Slot {
    public class Graphic_PlayerControl : MonoBehaviour {
        public virtual Graphic_NumericText GetPlayerMoney() {
            return UILibrary.Instance.PlayerMoney;
        }
        /// <summary>
        /// 최초 INIT 시에 보유 중인 금액을 갱신합니다.
        /// </summary>
        public virtual void OnInitialized() {
            UILibrary.Instance.PlayerMoney.SetTextWithoutAnim((long)Master_SlotGameBase.instance.player.m_PlayerData.GameMoney);
        }
        public virtual void OnClickAnyScreen() {
            UILibrary.Instance.PlayerMoney.StopAnimation();
        }

        public virtual void ShowCreditAndUpdate() {
            if (UILibrary.Instance.PlayerMoney.TargetText_TMP != null)
                UILibrary.Instance.PlayerMoney.TargetText_TMP.color = Color.white;
            if (UILibrary.Instance.PlayerMoney.TargetTextMesh != null)
                UILibrary.Instance.PlayerMoney.TargetTextMesh.color = Color.white;
            if (UILibrary.Instance.PlayerMoney.TargetText != null)
                UILibrary.Instance.PlayerMoney.TargetText.color = Color.white;

            UILibrary.Instance.PlayerMoney.SetTextWithoutAnim((long)Master_SlotGameBase.instance.player.m_PlayerData.GameMoney);
        }

        public virtual void HideCredit() {
            if (UILibrary.Instance.PlayerMoney.TargetText_TMP != null)
                UILibrary.Instance.PlayerMoney.TargetText_TMP.color = Color.clear;
            if (UILibrary.Instance.PlayerMoney.TargetTextMesh != null)
                UILibrary.Instance.PlayerMoney.TargetTextMesh.color = Color.clear;
            if (UILibrary.Instance.PlayerMoney.TargetText != null)
                UILibrary.Instance.PlayerMoney.TargetText.color = Color.clear;
        }

        /// <summary>
        /// 특정 피쳐 이후 마지막 돈으로 한번에 정산하는 연출을 적용합니다.
        /// </summary>
        public virtual void UpdateFeatureLastMoney() {
            var bigwinInfo = new Global_SlotCommonData.SlotWinInfo();
            Global_SlotCommonData.BetResult result = Master_SlotGameBase.instance.Variable.BetResult;
            UILibrary.Instance.PlayerMoney.AddText(result.currentmoney - UILibrary.Instance.PlayerMoney.CurrentNumber(), bigwinInfo);
        }

        /// <summary>
        /// 크레디트 금액을 갱신합니다.
        /// TODO : 서버에서 보내준 값을 한번에 적용하고 있는데, 상황에 따라 크레디트 금액을 마지막에 한번에 올리지 않는 경우도 있는 것으로 파악되었습니다.수정 필요
        /// </summary>
        public virtual void UpdatePlayerMoney(Global_SlotCommonData.SlotWinInfo info) {
            Global_SlotVariable variable = Master_SlotGameBase.instance.Variable;
            Global_SlotStatus status = Master_SlotGameBase.instance.Status;
            Global_SlotCommonData.BetResult result = variable.BetResult;

            if (variable.IsPrevLastTurn() && !variable.CurrentSpinTypeIsFeature() && !variable.BetResult.select) {
                if (!Master_SlotGameBase.instance.Variable.IsForceSkip()) {
                    UILibrary.Instance.PlayerMoney.AddText(result.currentmoney - UILibrary.Instance.PlayerMoney.CurrentNumber(), info);
                } else {
                    UILibrary.Instance.PlayerMoney.SetTextWithoutAnim(result.currentmoney);
                }
            } else if (variable.IsLastTurn() && status.IsTumble && variable.IsTumble[variable.CurrentTurn - 1]) {
                if (gameObject.activeSelf) {
                    UILibrary.Instance.PlayerMoney.SetLinearText(result.currentmoney - UILibrary.Instance.PlayerMoney.CurrentNumber(), 0.5f, null);
                }
            }
        }

    }
}