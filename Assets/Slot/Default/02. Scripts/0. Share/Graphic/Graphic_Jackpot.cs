using TEMP.Slot;
using UnityEngine;

public class Graphic_Jackpot : MonoBehaviour {
    [SerializeField]
    protected Graphic_NumericText t_grand;
    [SerializeField]
    protected Graphic_NumericText t_mega;
    [SerializeField]
    protected Graphic_NumericText t_major;
    [SerializeField]
    protected Graphic_NumericText t_mini;

    [SerializeField]
    protected float speed = 0.25f;

    public virtual void SetTotalPoint_Grand(long total, bool instantText) {
        if (t_grand == null) return;

        if (instantText || Master_SlotGameBase.instance.Variable.IsForceSkip()) {
            t_grand.SetTextWithoutAnim(total);
        } else {
            if (total < t_grand?.TargetNumber) {
                t_grand.SetTextWithoutAnim(0);
                t_grand.SetLinearText(total, speed);
            } else {
                t_grand.SetLinearText(total - t_grand.CurrentNumber(), speed, null, (v) => { t_grand.SetText(Global_SlotCommonData.CommaString(total)); });
            }
        }
    }

    public virtual void SetTotalPoint_Mega(long total, bool instantText) {
        if (t_mega == null) return;

        if (instantText || Master_SlotGameBase.instance.Variable.IsForceSkip()) {
            t_mega.SetTextWithoutAnim(total);
        } else {
            if (total < t_mega?.TargetNumber) {
                t_mega.SetTextWithoutAnim(0);
                t_mega.SetLinearText(total, speed);
            } else {
                t_mega.SetLinearText(total - t_mega.CurrentNumber(), speed, null, (v) => { t_mega.SetText(Global_SlotCommonData.CommaString(total)); });
            }
        }
    }

    public virtual void SetTotalPoint_Major(long total, bool instantText) {
        if (t_major == null) return;

        if (instantText || Master_SlotGameBase.instance.Variable.IsForceSkip()) {
            t_major.SetTextWithoutAnim(total);
        } else {
            if (total < t_major?.TargetNumber) {
                t_major.SetTextWithoutAnim(0);
                t_major.SetLinearText(total, speed);
            } else {
                t_major.SetLinearText(total - t_major.CurrentNumber(), speed, null, (v) => { t_major.SetText(Global_SlotCommonData.CommaString(total)); });
            }
        }
    }
    public virtual void SetTotalPoint_Mini(long total, bool instantText) {
        if(t_mini == null) return;

        if (instantText || Master_SlotGameBase.instance.Variable.IsForceSkip()) {
            t_mini.SetTextWithoutAnim(total);
        } else {
            if (total < t_mini?.TargetNumber) {
                t_mini.SetTextWithoutAnim(0);
                t_mini.SetLinearText(total, speed);
            } else {
                t_mini.SetLinearText(total - t_mini.CurrentNumber(), speed);
            }
        }
    }
}
