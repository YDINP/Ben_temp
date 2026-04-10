using UnityEngine;

public class Ori_Transform : Base_Orientate {
    [SerializeField]
    private Transform trns;

    [Header("UsedSetting")]
    [SerializeField]
    private bool used_Pos = true;
    [SerializeField]
    private bool used_Scale = true;

    [Header("Horizontal")]
    [SerializeField]
    private Vector2 pos_Horizontal;
    [SerializeField]
    private Vector2 scale_Horizontal;
    [Header("Vertical")]
    [SerializeField]
    private Vector2 pos_Vertical;
    [SerializeField]
    private Vector2 scale_Vertical;

    protected override void Awake() {
        base.Awake();
        if (trns == null)
            TryGetComponent(out trns);
    }

    public override void SetHorizontal() {
        if (trns == null) {
            Debug.Log($"{gameObject.name} : {nameof(Ori_Transform)} :: NullReference _ Not FInd Object.");
            return;
        }

        if (used_Pos)
            trns.localPosition = pos_Horizontal;

        if (used_Scale)
            trns.localScale = scale_Horizontal;
    }

    public override void SetVertical() {
        if (trns == null) {
            Debug.Log($"{gameObject.name} : {nameof(Ori_Transform)} :: NullReference _ Not FInd Object.");
            return;
        }

        if (used_Pos)
            trns.localPosition = pos_Vertical;

        if (used_Scale)
            trns.localScale = scale_Vertical;
    }

    [ContextMenu("SetH")]
    public void SettingH() {
        if (used_Pos)
            pos_Horizontal = trns.localPosition;
        if (used_Scale)
            scale_Horizontal = trns.localScale;
    }
    [ContextMenu("SetV")]
    public void SettingV() {
        if (used_Pos)
            pos_Vertical = trns.localPosition;
        if (used_Scale)
            scale_Vertical = trns.localScale;
    }
}
