using UnityEngine;

public class Ori_CanvasGroup : Base_Orientate {
    [SerializeField]
    CanvasGroup[] cg_hor;
    [SerializeField]
    CanvasGroup[] cg_ver;

    public override void SetHorizontal() {
        foreach (CanvasGroup cg in cg_hor) {
            cg.alpha = 1.0f;
            cg.interactable = true;
            cg.blocksRaycasts = true;
        }
        foreach (CanvasGroup cg in cg_ver) {
            cg.alpha = 0f;
            cg.interactable = false;
            cg.blocksRaycasts = false;
        }
    }

    public override void SetVertical() {
        foreach (CanvasGroup cg in cg_hor) {
            cg.alpha = 0f;
            cg.interactable = false;
            cg.blocksRaycasts = false;
        }
        foreach (CanvasGroup cg in cg_ver) {
            cg.alpha = 1.0f;
            cg.interactable = true;
            cg.blocksRaycasts = true;
        }
    }
}
