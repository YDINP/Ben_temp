using TEMP.Slot;
using TEMP.Slot.ThunderOfOlympus;
using TEMP.Sound;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Panel_ThunderOfOlympusScreenTransiton : Panel_ScreenTransition {
    [SerializeField]
    protected SkeletonAnimation zeus;
    protected override IEnumerator CheckReelDimComplete() {
        animationController.SetTrigger("open");
        Master_ThunderOfOlympus.instance.Event.CallEvent(eThunderOfOlympusSlotEventType.OnHideZeus);

        if( zeus != null ) 
            zeus.AnimationState.SetAnimation(0, (Master_SlotGameBase.instance.Variable.IsPrevLastTurn() || Master_SlotGameBase.instance.Variable.IsLastTurn()) ? "TOO_BonusTransition" : "TOO_NormalTransition", false);

        yield return new WaitForSeconds(1f);
        Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_PP_Transition);
        yield return new WaitForSeconds(1.25f);

        if (Master_SlotGameBase.instance.Variable.IsPrevLastTurn() || Master_SlotGameBase.instance.Variable.IsLastTurn()) {
            Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.LoadSnapShot);
        }
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnChangeSpinType, Master_SlotGameBase.instance.Variable.IsPrevLastTurn() || Master_SlotGameBase.instance.Variable.IsLastTurn() ? eSpinType.Normal : Master_SlotGameBase.instance.Variable.NextSpinType());
    }
}
