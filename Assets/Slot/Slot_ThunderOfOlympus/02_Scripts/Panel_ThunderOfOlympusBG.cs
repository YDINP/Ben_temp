using TEMP.Slot;
using TEMP.Slot.ThunderOfOlympus;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static TEMP.Slot.ThunderOfOlympus.SoundLibrary_ThunderOfOlympus;

public class Panel_ThunderOfOlympusBG : Panel_BG {
    //[SerializeField]
    //protected GameObject Zeus_Normal;
    //[SerializeField]
    //protected GameObject Zeus_Free;
    [SerializeField]
    protected SkeletonGraphic Zeus_Normal;
    [SerializeField]
    protected SkeletonGraphic Zeus_Free;

    protected override void Awake() {
        base.Awake();

        Master_SlotGameBase.instance.Event.RegisterEvent(eThunderOfOlympusSlotEventType.OnInitZeusAction, OnPlayIdleZeus);
        Master_SlotGameBase.instance.Event.RegisterEvent(eThunderOfOlympusSlotEventType.OnTryZeusAction, OnPlayMulZeus);
        Master_SlotGameBase.instance.Event.RegisterEvent(eThunderOfOlympusSlotEventType.OnHideZeus, OnPlayHideZeus);
    }
    protected override void OnChangeSpinType(eSpinType spinType) {
        if (_currentSpinType == spinType) {
            return;
        }

        base.OnChangeSpinType(spinType);

        OnPlayIdleZeus();
    }
    protected void OnPlayIdleZeus() {
        Zeus_Normal.gameObject.SetActive(true);
        Zeus_Free.gameObject.SetActive(true);
        Zeus_Normal.AnimationState.AddAnimation(0, "TOO_NormalIdle", true, 0f);
        Zeus_Free.AnimationState.AddAnimation(0, "TOO_BonusIdle", true, 0f);
    }
    protected void OnPlayMulZeus() {
        Zeus_Normal.gameObject.SetActive(true);
        Zeus_Free.gameObject.SetActive(true);
        Master_SlotGameBase.instance.Sound.PlaySFX(GOO_Sound.ZeusHandUp);
        if (Master_ThunderOfOlympus.instance.Variable.CurrentSpinTypeIsFeature()) {
            Zeus_Free.AnimationState.SetAnimation(0, "TOO_BonusMul", false);
            Zeus_Free.AnimationState.AddAnimation(0, "TOO_BonusIdle", true, 0f);
        } else {
            Zeus_Normal.AnimationState.SetAnimation(0, "TOO_NormalMul", false);
            Zeus_Normal.AnimationState.AddAnimation(0, "TOO_NormalIdle", true, 0f);
        }
    }
    protected void OnPlayHideZeus() {
        //Zeus_Normal.AnimationState.SetAnimation(0, "TOO_NormalMul", false);
        //Zeus_Free.AnimationState.SetAnimation(0, "TOO_BonusMul", false);
        Zeus_Normal.gameObject.SetActive(false);
        Zeus_Free.gameObject.SetActive(false);
    }
}
