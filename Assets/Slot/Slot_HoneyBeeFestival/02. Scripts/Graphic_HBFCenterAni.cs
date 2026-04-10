using TEMP.Slot.HoneyBeeFestival;
using TEMP.Slot;
using UnityEngine;
using Spine.Unity;
using System.Collections;

public class Graphic_HBFCenterAni : MonoBehaviour {
    [SerializeField]
    private SkeletonGraphic character;
    private void Awake() {
        Master_SlotGameBase.instance.Event.RegisterEvent(eHBFSlotEventType.OnPlayCharacterCenterAni, OnPlayCenterSpine);
    }

    private void OnPlayCenterSpine() {
        if (character == null) return;
        StartCoroutine(RoutinePlayAni());
    }

    IEnumerator RoutinePlayAni() {
        character.gameObject.SetActive(true);
        // BigWin 애니메이션 재생
        character.AnimationState.SetAnimation(0, "CenterAni", false);
        Master_SlotGameBase.instance.Sound.PlaySFX(eHBFSound.CENTERANI);
        yield return new WaitForSeconds(3f);
        character.gameObject.SetActive(false);
    }
}
