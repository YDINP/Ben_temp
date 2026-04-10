using UnityEngine;

public abstract class Base_Orientate : MonoBehaviour
{
    protected virtual void Awake() {
        Master_Orientate.list.Add(this);
    }
    protected virtual void OnDestroy() {
        Master_Orientate.list.Remove(this);
    }
    public abstract void SetHorizontal();
    public abstract void SetVertical();
}
