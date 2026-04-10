using UnityEngine;

public class Ori_RectTransform : Base_Orientate {
    [SerializeField]
    private RectTransform rect;

    [Header("UsedSetting")]
    [SerializeField]
    private bool used_Pos = true;
    [SerializeField]
    private bool used_Size = true;

    [Header("Horizontal")]
    [SerializeField]
    private Vector2 pos_Horizontal;
    [SerializeField]
    private Vector2 size_Horizontal;
    [Header("Vertical")]
    [SerializeField]
    private Vector2 pos_Vertical;
    [SerializeField]
    private Vector2 size_Vertical;

    protected override void Awake() {
        base.Awake();
        if (rect == null)
            TryGetComponent(out rect);
    }


    public override void SetHorizontal() {
        if (rect == null) {
            Debug.Log($"{gameObject.name} : {nameof(Ori_RectTransform)} :: NullReference _ Not FInd Object.");
            return;
        }

        if (used_Pos)
            rect.anchoredPosition = pos_Horizontal;

        if (used_Size)
            rect.sizeDelta = size_Horizontal;
    }

    public override void SetVertical() {
        if (rect == null) {
            Debug.Log($"{gameObject.name} : {nameof(Ori_RectTransform)} :: NullReference _ Not FInd Object.");
            return;
        }

        if (used_Pos)
            rect.anchoredPosition = pos_Vertical;

        if (used_Size)
            rect.sizeDelta = size_Vertical;
    }

    [ContextMenu("SetH")]
    public void SettingH() {
        if (used_Pos)
             pos_Horizontal = rect.anchoredPosition;
        if (used_Size)
            size_Horizontal = rect.sizeDelta;
    }
    [ContextMenu("SetV")]
    public void SettingV() {
        if (used_Pos)
            pos_Vertical = rect.anchoredPosition;
        if (used_Size)
            size_Vertical = rect.sizeDelta;
    }
}
