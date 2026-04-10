using UnityEngine;

public class Ori_ObjectActive : Base_Orientate {
    [SerializeField]
    GameObject[] g_Horizontal;
    [SerializeField]
    GameObject[] g_Vertical; 
    
    public override void SetHorizontal() {
        foreach (GameObject go in g_Horizontal) {
            go.SetActive(true);
        }
        foreach (GameObject go in g_Vertical) {
            go.SetActive(false);
        }
    }

    public override void SetVertical() {
        foreach (GameObject go in g_Horizontal) {
            go.SetActive(false);
        }
        foreach (GameObject go in g_Vertical) {
            go.SetActive(true);
        }
    }
}
