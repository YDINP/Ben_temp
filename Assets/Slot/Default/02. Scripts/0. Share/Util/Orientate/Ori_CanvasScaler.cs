using UnityEngine;
using UnityEngine.UI;

public class Ori_CanvasScaler : Base_Orientate {
    [SerializeField]
    private CanvasScaler cs;
    protected override void Awake() {
        base.Awake();
        if (cs == null)
            TryGetComponent(out cs);
    }
    public override void SetHorizontal() {
        if (cs == null) {
            Debug.Log($"{gameObject.name} : {nameof(Ori_CanvasScaler)} :: NullReference _ Not FInd Object.");
            return;
        }

        cs.referenceResolution = new Vector2(1920, 1080);
    }

    public override void SetVertical() {
        if (cs == null) {
            Debug.Log($"{gameObject.name} : {nameof(Ori_CanvasScaler)} :: NullReference _ Not FInd Object.");
            return;
        }

        cs.referenceResolution = new Vector2(1080, 1920);
    }
}
