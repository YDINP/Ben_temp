using UnityEngine;
using UnityEditor;
using LitJson;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;

public class AssetBundlePatchDataManager : EditorWindow
{
    public class Bundle
    {
        public string bundleName = "";
        public int version = 0;
        public string hash = "";
        public uint crc = 1;
    }

    [MenuItem("BundleUpdate/AssetBundleBrowser 데이터 업데이트")]
    public static void ShowWindow()
    {
        EditorWindow.GetWindow(typeof(AssetBundlePatchDataManager));
    }

    public static string dirStr = "";
    public static bool remakeBundle = false;
    private string[] platforms = { "Android", "StandaloneWindows", "StandaloneOSXUniversal", "WebGL", "iOS" };
    public void OnGUI()
    {
        GUILayout.Label("AssetBundle PatchDataManager");
        if (GUILayout.Button("AssetBundle Path"))
        {
            dirStr = EditorUtility.OpenFolderPanel("AssetBundle Path", "", "");
        }
         
        GUILayout.Label(dirStr);
        GUILayout.Space(30);

        if (string.IsNullOrEmpty(dirStr))
        {
            GUILayout.Label("에셋번들이 저장된 루트 폴더를 선택해주세요.\n구조: 루트 폴더에 플랫폼별로 폴더를 만들어서 관리합니다.");
        }
        else
        {            
            for (int i = 0; i < platforms.Length; i++)
            {
                string projectFileFullPath = dirStr + "/" + platforms[i] + "/" + "project.json";
                if (GUILayout.Button("Make \"project.json\" " + platforms[i]))
                {
                    remakeBundle = false;
                    UpdateProjectFile(platforms[i], projectFileFullPath);
                }

                GUILayout.Label(projectFileFullPath);

                GUILayout.Space(10);
            }
        }
 
    }

    private static void UpdateProjectFile(string platform, string projectFileFullPath)
    {
        //1. project 파일 없으면 만들기
        //2. 로드
        //3. crc 체크하여 crc 값과 version 값 업데이트.
        if (File.Exists(projectFileFullPath) == false)
        {
            //if (MakeProjectFile(platform, projectFileName) == false)
            //    Debug.LogError("project.json 파일 생성 에러");
            //else
            //    Debug.Log(string.Format("### project.json 데이터 생성 완료"));
            Debug.LogError(projectFileFullPath + " 파일이 없다");
        }
        else
        {
            using (StreamReader sr = new StreamReader(projectFileFullPath))
            {
                string jstring = sr.ReadToEnd();
                JsonData json = JsonMapper.ToObject(jstring);
                JsonData jsonBundle = json["Project"];
                Bundle[] bundleArray = new Bundle[jsonBundle.Count];
                for (int i = 0; i < jsonBundle.Count; i++)
                {
                    bundleArray[i] = JsonMapper.ToObject<Bundle>(jsonBundle[i].ToJson());
                    string minifestFullPath = string.Format("{0}/{1}/{2}.manifest", dirStr, platform, bundleArray[i].bundleName);
                    SetBundleToFileInfo(minifestFullPath, bundleArray[i].bundleName, bundleArray[i]);
                }
                sr.Close();

                //json["VersionMinor"] = Lobby.LobbyManager.VersionMinor;

                if (remakeBundle)
                {
                    string jsonStr = JsonMapper.ToJson(bundleArray);
                    json["Project"] = JsonMapper.ToObject(jsonStr);
                }

                LitJson.JsonWriter writer = new LitJson.JsonWriter();
                writer.PrettyPrint = true; // 한줄로 JsonText를 생성하지않고 사람이 읽기 쉽게 출력
                writer.IndentValue = 2; // 들여쓰기

                JsonMapper.ToJson(json, writer);
                string newJson = json.ToJson();
                SaveJson(newJson, projectFileFullPath);
            }

            Debug.Log(string.Format("### project.json 업데이트 완료"));
        }
    }

    public static void SaveJson(string jsonStr, string projectFileFullPath)
    {
        //Pretty스타일로 저장
        var parsedJson = JsonConvert.DeserializeObject(jsonStr);
        jsonStr =  JsonConvert.SerializeObject(parsedJson, Formatting.Indented);

        StreamWriter fw = File.CreateText(projectFileFullPath);
        fw.Write(jsonStr);
        fw.Close();
    }

    private static bool SetBundleToFileInfo(string manifestFullPath, string bundleName, Bundle curBundle = null)
    {
        //manifestFullPath 파일을 로드하여 번들 crc 값을 가져와 비교한다.
        using (StreamReader readManifest = new StreamReader(manifestFullPath))
        {
            readManifest.ReadLine();
            readManifest.ReadLine();
            string crcStr = readManifest.ReadLine();
            uint newCRC = uint.Parse(crcStr.Substring(5, crcStr.Length - 5));

            //현재 null인 경우는 없으나.. 
            if (curBundle == null)
            {
                curBundle = new Bundle
                {
                    bundleName = bundleName,
                    crc = newCRC,
                    version = 1
                };
            }
            else
            {
                if (curBundle.crc != newCRC)
                {
                    remakeBundle = true;
                    StringBuilder debugStr = new StringBuilder();
                    debugStr.Append("[업데이트] ");
                    debugStr.Append(bundleName.ToString());
                    debugStr.Append(" Ver.");
                    debugStr.Append(curBundle.version);
                    debugStr.Append("->");

                    curBundle.crc = newCRC;
                    curBundle.version++;

                    debugStr.Append(curBundle.version);
                    Debug.Log(debugStr.ToString());
                }
            }

            readManifest.Close();
        }

        return remakeBundle;
    }
}