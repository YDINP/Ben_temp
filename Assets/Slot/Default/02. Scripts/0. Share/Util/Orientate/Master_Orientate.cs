using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Master_Orientate : MonoBehaviour {
    public static bool ori = false;

    public static List<Base_Orientate> list = new List<Base_Orientate>();
    private void Start() {
        UpdateOrientation(Screen.width <= Screen.height, true);
    }
#if UNITY_EDITOR
    private void Update() {
        UpdateOrientation(Screen.width <= Screen.height);
    }
#endif
    public void UpdateHorizontal() {
        BroadcastMessage("SetHorizontal", SendMessageOptions.DontRequireReceiver);
    }
    public void UpdateVertical() {
        BroadcastMessage("SetVertical", SendMessageOptions.DontRequireReceiver);
    }

    public static void UpdateOrientation(bool value, bool isInit = false) {
        // true : vertical , false : horizontal

        if (ori == value && !isInit) {
            return;
        }

        ori = value;

        foreach (Base_Orientate o in list) {
            if (ori)
                o.SetVertical();
            else
                o.SetHorizontal();
        }
    }
}
