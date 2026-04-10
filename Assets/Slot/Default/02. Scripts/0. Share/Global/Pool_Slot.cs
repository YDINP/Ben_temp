using EZObjectPools;
using UnityEngine;

public class Pool_Slot : MonoBehaviour {
    [SerializeField]
    private EZObjectPool symbolPool;

    public EZObjectPool GetPool => symbolPool;


    private void Awake() {
        if (!TryGetComponent<EZObjectPool>(out symbolPool))
            symbolPool = gameObject.AddComponent<EZObjectPool>();
    }

    public GameObject GetSymbolPool() {
        return symbolPool.TryGetNextObject();
    }
}
