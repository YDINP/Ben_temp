using TMPro;
using UnityEngine;

public class Graphic_AutoSpinUpdate : MonoBehaviour {
    public virtual void AutoSpinCountUpdate(int n) {
        //GetComponent<Text?>().text = "남은 자동 스핀 " + (n == -1 ? "∞".ToString() : (n - 1).ToString());

        GetComponent<TMP_Text>().text = "남은 자동 스핀 " + (n == -1 ? "∞".ToString() : (n - 1).ToString());
        //GetComponent<TMP_Text>().text = (n == -1 ? "∞".ToString() : (n - 1).ToString());
        //GetComponent<TMP_Text>().fontSize = (n == -1 ? 75 : 25);
    }
}
