using LitJson;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public static class Global_AssetBundleManager {
    //실서버용
    //public static string AssetBundleURL = "https://wowslot.nextpoker.co.kr/assetbundle";

    //개발용
    public static string AssetBundleURL = "https://mag_assetbundle.lnpgames.com/";

    private static BundleData[] bundleList = null;
    private static AssetBundle shareBundle;
    private static AssetBundle sceneBundle;
    private static AssetBundle sceneResourceBundle;

    /// <summary>
    /// 최초 1회 로드하여, 에셋번들 데이터를 갱신합니다.
    /// </summary>
    public static IEnumerator LoadAssetBundleData() {
        using (UnityWebRequest www = UnityWebRequest.Get(string.Format("{0}/{1}/project.json", AssetBundleURL, GetDevice()))) {
            AsyncOperation async = www.SendWebRequest();
            while (async.isDone == false)
                yield return null;

            if (www.result == UnityWebRequest.Result.Success) {
                JsonData rootJson = JsonMapper.ToObject(www.downloadHandler.text);
                JsonData projectJson = rootJson["Project"];
                if (bundleList == null) {
                    bundleList = new BundleData[projectJson.Count];
                    for (int i = 0; i < projectJson.Count; i++) {
                        bundleList[i] = new BundleData(i, projectJson);
                    }
                } else {
                    if (bundleList.Length != projectJson.Count) {
                        bundleList = new BundleData[projectJson.Count];
                        for (int i = 0; i < projectJson.Count; i++) {
                            bundleList[i] = new BundleData(i, projectJson);
                        }
                    } else {
                        for (int i = 0; i < projectJson.Count; i++) {
                            bundleList[i].UpdateData(i, projectJson);
                        }
                    }
                }
            } else {
                Debug.LogError(www.error);
                SceneManager.LoadScene("TempScene");
            }
        }
    }

    public static IEnumerator AssetBundle_Download(BundleData bData) {
        string url = bData.GetDownloadURL();

        // 웹 서버에 요청을 생성한다.
        using (UnityWebRequest request = UnityWebRequest.Get(url)) {
            AsyncOperation async = request.SendWebRequest();

            while (!async.isDone) {
                yield return null;
            }

            //progressBar.gameObject.SetActive (false);
            if (request.result != UnityWebRequest.Result.Success) {
                // 다운로드 실패
                SceneManager.LoadScene("TempScene");
            } else {
                try {
                    string filePath = bData.GetSavePath();
                    // 파일이 저장될 디렉토리가 존재하지 않으면 생성합니다.
                    string directoryPath = Path.GetDirectoryName(filePath);
                    if (!Directory.Exists(directoryPath)) {
                        Directory.CreateDirectory(directoryPath);
                    }
                    using (FileStream fs = new FileStream(filePath, FileMode.Create)) {
                        fs.Write(request.downloadHandler.data, 0, (int)request.downloadedBytes);
                    }
                    bData.DoneDownLoad();
                } catch (System.Exception e) {
                    Debug.LogError(e.ToString());
                }
            }
        }
        yield return null;
    }

    public static IEnumerator AssetBundle_LoadFromLocalDisk(BundleData bData) {
        if (bData.IsShared()) {
            bool IsRequireLoading = true;

            if (shareBundle != null) {
                if (bData.isDownload)
                    shareBundle.Unload(true);
                else
                    IsRequireLoading = false;
            }

            if (IsRequireLoading) {
                shareBundle = AssetBundle.LoadFromFile(bData.GetSavePath(), bData.crc);
                if (shareBundle == null) {
                    bData.SetReDownLoad();
                } else {
                    shareBundle.LoadAllAssets();
                    Debug.Log(string.Format("{0} Successed to load AssetBundle!", bData.bundleName));
                }
            }
        } else {
            //프로젝트 씬 에셋번들 로드
            AssetBundleCreateRequest request = AssetBundle.LoadFromFileAsync(bData.GetSavePath(), bData.crc);

            while (request.isDone == false) {
                yield return null;
            }

            if (request.assetBundle == null) {
                //로드 실패, 다시 다운로드 하도록 버전 내림
                bData.SetReDownLoad();
            } else {

                if (bData.bundleName.Contains("resource"))
                    sceneResourceBundle = request.assetBundle;
                else
                    sceneBundle = request.assetBundle;

                Debug.Log(string.Format("{0} Successed to load AssetBundle!", bData.bundleName));
            }
        }
    }

    public static void ClearAndInitializeAssetBundles() {
        if (bundleList == null) {
            Debug.LogError("초기 에셋번들 리스트 로드는 해야합니다.");
            return;
        }

        // 번들을 제거합니다.
        for (int i = 0; i < bundleList.Length; i++) {
            BundleData bData = bundleList[i];
            string filePath = bData.GetSavePath();

            // 파일이 존재하면 제거합니다.
            if (File.Exists(filePath)) {
                File.Delete(filePath);
                Debug.Log(string.Format("번들 제거: {0}", bData.bundleName));
            }

            bData.clientVersion = 0;
            bData.SetProjectVersion(0);
        }

        Debug.Log("모든 에셋번들이 초기화되었습니다.");
    }

    public static BundleData GetBundleDataByString(string name) {
        bool isFind = false;
        BundleData tempData = bundleList[0];
        for (int i = 0; i < bundleList.Length; i++) {
            if (bundleList[i].bundleName.Equals(name.ToLower())) {
                tempData = bundleList[i];
                isFind = true;
                break;
            }
        }
        if (isFind)
            return tempData;
        else {
            for (int i = 0; i < bundleList.Length; i++) {
                if (bundleList[i].bundleName.Contains(name.ToLower())) {
                    tempData = bundleList[i];
                    break;
                }
            }
            return tempData;
        }
    }

    public static BundleData[] GetSharedBundleData() {
        List<BundleData> tempData = new List<BundleData>();
        for (int i = 0; i < bundleList.Length; i++)
            if (bundleList[i].bundleName.Contains("share"))
                tempData.Add(bundleList[i]);
        try {
            return tempData.ToArray();
        } catch (System.Exception) {
            return null;
        }
    }

    public static bool IsLoadedShareBundle() {
        BundleData[] data = GetSharedBundleData();
        bool isready = true;
        for (int i = 0; i < data.Length; i++) {
            if (isready) {
                isready = data[i].IsReady();
                break;
            }
        }
        return shareBundle != null && isready;
    }

    public static void UnLoadAll() {
        if (sceneBundle != null) {
            sceneBundle.Unload(true);
            sceneBundle = null;
        }

        if (sceneResourceBundle != null) {
            sceneResourceBundle.Unload(true);
            sceneResourceBundle = null;
        }
    }

    public static bool HasSceneAssets() {
        return sceneResourceBundle != null;
    }

    public static AssetBundle LoadSceneAsset() {
        return sceneResourceBundle;
    }

    public static AssetBundle LoadShareSceneAsset() {
        return shareBundle;
    }

    public static string GetDevice() {
#if UNITY_EDITOR
        return "WebGL";
#elif UNITY_ANDROID
        return "Android";
#elif UNITY_IOS
        return "iOS";
#elif UNITY_STANDALONE_WIN
        return "StandaloneWindows";
#elif UNITY_WEBGL
        return "WebGL";
#else
        Debug.LogError("GetDevice Error");
#endif
    }
}

public class BundleData {
    public int uID;
    public string bundleName;
    public int clientVersion = 0;
    public int serverVersion = 1;
    public string hash;
    public uint crc;
    public bool isDownload = false;

    public BundleData(int i, JsonData json) {
        UpdateData(i, json);
    }

    public void UpdateData(int i, JsonData json) {
        uID = i;
        bundleName = json[i]["bundleName"].ToString();
        hash = json[i]["crc"].ToString();
        serverVersion = int.Parse(json[i]["version"].ToString());
        crc = uint.Parse(json[i]["crc"].ToString());
        clientVersion = GetProjectVersion();
    }

    public void SetReDownLoad() {
        clientVersion--;
        if (clientVersion < 0) clientVersion = 0;
        SetProjectVersion(clientVersion);
    }

    public void DoneDownLoad() {
        Debug.Log(string.Format("다운로드 완료: {0} {1}->{2}", bundleName, clientVersion, serverVersion));
        clientVersion = serverVersion;
        SetProjectVersion(serverVersion);
        isDownload = true;
    }

    public void Ready() { isDownload = false; }

    public bool IsReady() {
        if (System.IO.File.Exists(GetSavePath()) == false) return false;
        if (clientVersion != serverVersion) return false;
        return true;
    }

    public bool IsShared() {
        if (bundleName.Contains("share"))
            return true;
        else
            return false;
    }

    public void SetProjectVersion(int value) {
        PlayerPrefs.SetInt(string.Format("PROJECT_{0}_{1}", bundleName, Global_AssetBundleManager.GetDevice()), value);
        PlayerPrefs.Save();
    }

    public int GetProjectVersion() {
        int value = PlayerPrefs.GetInt(string.Format("PROJECT_{0}_{1}", bundleName, Global_AssetBundleManager.GetDevice()), 0);
        return value;
    }

    public string GetDownloadURL() {
        return string.Format("{0}/{1}/{2}.txt", Global_AssetBundleManager.AssetBundleURL, Global_AssetBundleManager.GetDevice(), bundleName);
    }

    public string GetSavePath() {
        return string.Format("{0}/{1}", GetSavePath("bundle"), bundleName);
    }

    public string GetSavePath(string addDirectory) {
        if (string.IsNullOrEmpty(addDirectory))
            return string.Format("{0}/{1}", Application.persistentDataPath, Global_AssetBundleManager.GetDevice());
        else
            return string.Format("{0}/{1}/{2}", Application.persistentDataPath, Global_AssetBundleManager.GetDevice(), addDirectory);
    }

    public override string ToString() {
        return string.Format("[{0}] Client({1}), Server({2}, CRC({3}))", bundleName, clientVersion, serverVersion, crc);
    }
}
