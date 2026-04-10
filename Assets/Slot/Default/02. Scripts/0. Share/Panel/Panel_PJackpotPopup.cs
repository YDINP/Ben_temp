using TEMP.Slot;
using TEMP.Sound;
using UnityEngine;

public class Panel_PJackpotPopup : MonoBehaviour
{
    [SerializeField]
    protected GameObject popup;
    [SerializeField]
    protected Animator ani;

    private void Awake() {
        Master_SlotGameBase.instance.Event.RegisterEvent(eSlotEventType.PlayPJackpotPopup, PlayPJackpotPopup);
    }

    protected void PlayPJackpotPopup() {
        popup.SetActive(true);

        Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.MAGNETJACKPOTCHANCE);
        ani.Play("PJackpotPopupShow", 0, 0);
    }
}
