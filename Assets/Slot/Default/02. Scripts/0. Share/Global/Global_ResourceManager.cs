using EZObjectPools;
using TEMP.Slot;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public struct SymbolThumbnailData {
    public string Name;
    public Sprite Image;
}

[System.Serializable]
public struct SymbolMegawayImageData {
    public string Name;
    public Sprite[] I_base;

    public Sprite[] I_move;

    public Sprite[] I_bg;

    public Sprite[] I_FreeBg;
}

[DefaultExecutionOrder(-10001)]
public class Global_ResourceManager : MonoBehaviour {

    [SerializeField] protected string[] ExceptGraphicList;

    [SerializeField] protected Object_Symbol ObjectSymbol = null;

    [SerializeField] protected GameObject ObjectPool = null;

    [SerializeField] protected GameObject[] SymbolGraphicList;

    [SerializeField] protected SymbolThumbnailData[] SymbolThumbnail;

    [SerializeField] protected SymbolMegawayImageData[] SymbolMegawayImage = null;
    private static Global_ResourceManager instance;

    private Dictionary<string, Pool_Slot> _poolList = new Dictionary<string, Pool_Slot>();

    private static Dictionary<string, Object_Symbol> sampleList = new Dictionary<string, Object_Symbol>();

    private Global_ResourceManager() {
        instance = this;
    }

    private void Awake() {
        GameObject emptyObj = GetObjectSymbol();
        ReturnResourcePrefab(emptyObj.GetComponent<PoolObject>(), instance.ObjectSymbol.name);
        sampleList.Clear();
        for (int i = 0; i < SymbolGraphicList.Length; i++) {
            List<GameObject> tempNode = new List<GameObject>();

            string symbolName = SymbolGraphicList[i].name;
            tempNode.Add(GetNodeWithName(symbolName, SymbolGraphicList[i]));

            // Condition :: 사용되지 않는 심볼이 사용된 경우 심볼값이 null로 채워짐 해당 경우가 있는 경우 생성절차를 생략 
            if (tempNode[0] == null) {
                continue;
            }

            foreach (var temp in tempNode) {
                ReturnResourcePrefab(temp.GetComponent<PoolObject>(), symbolName);
            }
        }
    }

    /// <summary>
    /// 특정한 symbolName 의 심볼 그래픽 프리팹을 반환한다.
    /// </summary>
    /// <param name="symbolName"></param>
    /// <returns></returns>
    public static GameObject GetSymbolGraphic(string symbolName) {

        GameObject rv;
        if (symbolName == null) { symbolName = "ObjectSymbol"; }

        // 조건 & 역할 :: BK심볼을 대체 심볼로 변경하는 부분 
        // 조건(2) :: ExceptGraphicList가 비어 있는 경우, 대체 심볼이 아닌 BK 심볼 그대로를 사용하도록 하는 조건
        if (symbolName == "BK" && instance.ExceptGraphicList.Length != 0) { symbolName = instance.ExceptGraphicList[UnityEngine.Random.Range(0, instance.ExceptGraphicList.Length)]; };

        if (false == instance._poolList.ContainsKey(symbolName)) {
            var obj = Instantiate(Global_ResourceManager.instance.ObjectPool, instance.transform);
            var pool = obj.GetComponent<Pool_Slot>();
            pool.GetPool.PoolName = symbolName;
            pool.GetPool.Template = Array.Find(instance.SymbolGraphicList, x => x.name == symbolName);
            pool.GetPool.Init();
            instance._poolList.Add(symbolName, pool);
        }

        Pool_Slot targetPool = instance._poolList[symbolName];
        rv = targetPool.GetSymbolPool();
        rv.GetComponent<PoolObject>().ReUse();

        return rv;
    }

    /// <summary>
    /// 특정한 프리팹이 죽을 때는 각자 죽이지 말고 꼭 이곳으로 넘겨주자.
    /// </summary>
    /// <param name="targetNode"></param>
    /// <param name="poolName"></param>
    public static void ReturnResourcePrefab(PoolObject targetNode, string poolName = "") {
        if (poolName == "") poolName = instance.ObjectSymbol.name;
        poolName = poolName.Replace("(Clone)", "");

        if (null == targetNode) {
            Debug.Log("node is already null." + "ReturnResourcePrefab");
            return;
        }

        if (false == instance._poolList.ContainsKey(poolName)) {
            Debug.Log("Wrong pool name : " + poolName + "ReturnResourcePrefab");
            return;
        }
        instance._poolList.TryGetValue(poolName, out Pool_Slot pool);
        targetNode.UnUse();
        targetNode.transform.SetParent(pool.transform);
        targetNode.GetComponent<PooledObject>()?.Disable();
    }

    /// <summary>
    /// Object symbol 의 프리팹을 반환한다.
    /// </summary>
    public static GameObject GetObjectSymbol() {
        return GetNodeWithName(instance.ObjectSymbol.name, instance.ObjectSymbol.gameObject);
    }

    /// <summary>
    /// Object symbol 의 셈플 프리팹을 반환한다. 해당 프리팹은 데이터용(구분)으로 활용되며 반환시 초기화없이 리소스매니저로 돌아옵니다. 
    /// </summary>
    public static Object_Symbol GetObjectSymbol(string symbolName) {
        return sampleList[symbolName];
    }

    public static GameObject GetNodeWithName(string poolName, GameObject poolPrefab) {
        GameObject rv;

        if (false == instance._poolList.ContainsKey(poolName)) {
            // Condition :: 리소스 매니저에 등록된 그래픽 심볼 리스트를 기준으로 존재하지 않는 심볼 타입이 있는경우 예외 처리 
            if (!Array.Exists(instance.SymbolGraphicList, x => x.name == poolName) && !poolName.Equals(instance.ObjectSymbol.name)) {
                return null;
            }
            var obj = Instantiate(instance.ObjectPool, instance.transform);
            obj.name = "Pool_" + poolName;
            var pool = obj.GetComponent<Pool_Slot>();
            pool.GetPool.PoolName = poolName;
            pool.GetPool.PoolSize = 100;
            pool.GetPool.AutoResize = true;
            if (poolName != instance.ObjectSymbol.name)
                pool.GetPool.Template = Array.Find(instance.SymbolGraphicList, x => x.name == poolName);
            else
                pool.GetPool.Template = instance.ObjectSymbol.gameObject;
            pool.GetPool.Init();
            instance._poolList.Add(poolName, pool);
        }

        Pool_Slot targetPool = instance._poolList[poolName];
        rv = targetPool.GetSymbolPool();
        rv.GetComponent<PoolObject>().ReUse();

        return rv;
    }

    /// <summary>
    /// 현재 사용 가능한 심볼중 랜덤하게 이름을 반환합니다. 
    /// (최초 보여주기용 릴을 설정할때 사용됨)
    /// </summary>
    /// <returns></returns>
    public static string GetRandomSymbolName() {
        return instance.SymbolGraphicList[UnityEngine.Random.Range(0, instance.SymbolGraphicList.Length)].name;
    }

    /// <summary>
    /// 하단 UI에 표시할 심볼의 썸네일을 반환합니다.
    /// </summary>    
    public static Sprite GetSymbolThumbnail(string symbolName) {
        return instance.SymbolThumbnail.ToList().Find(x => x.Name.Contains(symbolName, StringComparison.OrdinalIgnoreCase)).Image;
    }


    public static Sprite GetSymbolBGSprite_Megaway(string symbolName, int index, bool freeSpin = false) {
        if (freeSpin)
            return instance.SymbolMegawayImage.ToList().Find(x => x.Name.Contains(symbolName, StringComparison.OrdinalIgnoreCase)).I_FreeBg[index];
        else
            return instance.SymbolMegawayImage.ToList().Find(x => x.Name.Contains(symbolName, StringComparison.OrdinalIgnoreCase)).I_bg[index];
    }

    public static Sprite GetSymbolBaseSprite_Megaway(string symbolName, int index) {
        return instance.SymbolMegawayImage.ToList().Find(x => x.Name.Contains(symbolName, StringComparison.OrdinalIgnoreCase)).I_base[index];
    }

    public static Sprite GetSymbolMoveSprite_Megaway(string symbolName, int index) {
        return instance.SymbolMegawayImage.ToList().Find(x => x.Name.Contains(symbolName, StringComparison.OrdinalIgnoreCase)).I_move[index];
    }
}


public class PoolObject : MonoBehaviour {
    public virtual void UnUse() { }
    public virtual void ReUse() { }
}