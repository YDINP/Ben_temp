using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Xml.Linq;

public class Master_TempScene : MonoBehaviour {
    public bool initAssetBundle = false;
    public TMP_Dropdown scene_dropdown_list;
    public TMP_InputField scene_input_field;
    public GameObject loading;
    public static int useridx = 1001;
    private string selectSceneName = "Slot_ThunderOfOlympus";
    public static Master_TempScene instance;
    private void Awake() {
        instance = this;
        scene_dropdown_list.ClearOptions();

        // Dropdown에 원하는 옵션 추가
        scene_dropdown_list.options.Add(new TMP_Dropdown.OptionData("Slot_ThunderOfOlympus"));
        scene_dropdown_list.options.Add(new TMP_Dropdown.OptionData("Slot_FiveBeastsOfMyth"));
        scene_dropdown_list.options.Add(new TMP_Dropdown.OptionData("Slot_HoneyBeeFestival"));

        // 초기 선택값 설정 (옵션에 따라 변경 가능)
        scene_dropdown_list.value = 0;

        //loading.SetActive(true);
        Global_AssetBundleManager.UnLoadAll();
    }
    private void Start() {
#if UNITY_WEBGL && !UNITY_EDITOR
        WebGLBridge.Instance.StartLoading();
#endif
    }

    private IEnumerator LoadBundle() {
        yield return StartCoroutine(Global_AssetBundleManager.LoadAssetBundleData());
        //if (initAssetBundle) {
        //    Global_AssetBundleManager.ClearAndInitializeAssetBundles();
        //}
        if (Global_AssetBundleManager.IsLoadedShareBundle() == false)
            yield return StartCoroutine(AssetBundleSharedLoad());
        //loading.SetActive(false);
    }

    IEnumerator AssetBundleSharedLoad() {
        BundleData[] bData = Global_AssetBundleManager.GetSharedBundleData();
        for (int i = 0; i < bData.Length; i++) {
            bData[i].Ready();
            if (!bData[i].IsReady()) //파일 체크 & 버전 체크
            {
                yield return StartCoroutine(Global_AssetBundleManager.AssetBundle_Download(bData[i]));
            }

            if (bData[i].IsReady()) {
                yield return StartCoroutine(Global_AssetBundleManager.AssetBundle_LoadFromLocalDisk(bData[i]));
            }
        }
    }

    public void OnDropdownValueChanged(int index) {
        selectSceneName = scene_dropdown_list.options[index].text;
    }

    public void OnClickScene() {
        if (!string.IsNullOrEmpty(scene_input_field.text)) {
            useridx = int.Parse(scene_input_field.text);
        }

        loading.SetActive(true);
        StartCoroutine(LoadAssetBunldeAndLoadScene(selectSceneName));
    }
    public void OnLoadScene(int slot_num) {
        loading.SetActive(true);
        string tempSelectSceneName = "";
             switch (slot_num) {
                case 2041:
                    tempSelectSceneName = "Slot_HoneyBeeFestival";
                    break;
                case 2045:
                    tempSelectSceneName = "Slot_FiveBeastsOfMyth";
                    break;
                case 2047:
                    tempSelectSceneName = "Slot_ThunderOfOlympus";
                    break;
                }
        selectSceneName = tempSelectSceneName;
        StartCoroutine(LoadAssetBunldeAndLoadScene(selectSceneName));
    }
    IEnumerator LoadAssetBunldeAndLoadScene(string sceneName) {
        Global_AssetBundleManager.ClearAndInitializeAssetBundles();
        yield return LoadBundle();

        string resourceName = sceneName.Split("_")[1];
        BundleData resourceBundleData = Global_AssetBundleManager.GetBundleDataByString("resource_" + resourceName);
        BundleData targetBundleData = Global_AssetBundleManager.GetBundleDataByString(sceneName);
        if (!resourceBundleData.IsReady()) {
            yield return StartCoroutine(Global_AssetBundleManager.AssetBundle_Download(resourceBundleData));
        }
        if (!targetBundleData.IsReady()) {
            yield return StartCoroutine(Global_AssetBundleManager.AssetBundle_Download(targetBundleData));
        }
        yield return StartCoroutine(Global_AssetBundleManager.AssetBundle_LoadFromLocalDisk(resourceBundleData));
        yield return StartCoroutine(Global_AssetBundleManager.AssetBundle_LoadFromLocalDisk(targetBundleData));
        SceneManager.LoadScene(selectSceneName);
#if UNITY_WEBGL && !UNITY_EDITOR
        WebGLBridge.Instance.GameStart();
#endif
    }
}
