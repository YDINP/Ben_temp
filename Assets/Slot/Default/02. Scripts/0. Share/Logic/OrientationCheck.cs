using System.Collections;
using TEMP.Slot;
using UnityEngine;
using UnityEngine.UI;

public class OrientationCheck : MonoBehaviour {
    [SerializeField]
    private bool isVertical = false;
    [SerializeField]
    private CanvasGroup cg;
    [SerializeField]
    private GameObject obj;
    [SerializeField]
    private CanvasScaler cs;
    [Header("Transform // 0 : Vertical , 1 : Horizontal")]
    [SerializeField]
    private Transform tf;
    [SerializeField]
    private RectTransform rtf;
    [SerializeField]
    private Vector3[] pos; // 0 : ver , 1 : hor
    [SerializeField]
    private Vector3[] scale; // 0 : ver , 1 : hor
    [SerializeField]
    private Vector2[] size; // 0 : ver , 1 : hor

    private void Start() {
        if (Master_SlotGameBase.instance.LockOrientation) return;

        StartCoroutine(OritentateCo());
    }
    IEnumerator OritentateCo() {
        while (true) {
            yield return new WaitForEndOfFrame();
            OnChangeOrientate();
        }
    }
    /// <summary>
    /// 가로 세로 방향에 따라 알맞는 동작을 시키는 함수
    /// </summary>
    [ContextMenu("convert")]
    void OnChangeOrientate() {
        if (cg != null) {
            if (isVertical) {
                cg.alpha = Screen.width <= Screen.height ? 1f : 0f;
                cg.interactable = Screen.width <= Screen.height ? true : false;
                cg.blocksRaycasts = Screen.width <= Screen.height ? true : false;
            } else {
                cg.alpha = Screen.width > Screen.height ? 1f : 0f;
                cg.interactable = Screen.width > Screen.height ? true : false;
                cg.blocksRaycasts = Screen.width > Screen.height ? true : false;
            }
        }

        if (cs != null) {
            cs.referenceResolution = Screen.width <= Screen.height ? new Vector2(1080f, 1920f) : new Vector2(1920f, 1080f);
        }

        if (tf != null) {
            tf.localPosition = Screen.width <= Screen.height ? pos[0] : pos[1];
            tf.localScale = Screen.width <= Screen.height ? scale[0] : scale[1];
        }
        if (rtf != null) {
            rtf.localPosition = Screen.width <= Screen.height ? pos[0] : pos[1];
            rtf.sizeDelta = Screen.width <= Screen.height ? size[0] : size[1];
        }

        if (obj != null) {
            if (isVertical) {
                obj.SetActive(Screen.width <= Screen.height);
            } else {
                obj.SetActive(Screen.width > Screen.height);
            }
        }
    }

    [ContextMenu("test")]
    void temp() {
        pos[0] = tf.localPosition;
        scale[0] = tf.localScale;
        //size[0] = rtf.sizeDelta;
    }
    [ContextMenu("test1")]
    void tem1p() {
        pos[1] = tf.localPosition;
        scale[1] = tf.localScale;
        //size[1] = rtf.sizeDelta;
    }
}
