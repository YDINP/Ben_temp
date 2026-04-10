using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
[CustomEditor(typeof(Master_Orientate))]
public class InspectorCustomEditor : Editor
{
    public override void OnInspectorGUI() {
        // 기본 인스펙터 그리기
        DrawDefaultInspector();

        Master_Orientate yourScript = (Master_Orientate)target;

        // 버튼 추가
        if (GUILayout.Button("가로")) {
            yourScript.UpdateHorizontal(); // YourFunction은 실행하고자 하는 함수의 이름입니다.
        }
        // 버튼 추가
        if (GUILayout.Button("세로")) {
            yourScript.UpdateVertical(); // YourFunction은 실행하고자 하는 함수의 이름입니다.
        }
    }
}

[CustomEditor(typeof(Ori_RectTransform))]
public class InspectorCustomEditor_Ori_RectTransform: Editor
{
    public override void OnInspectorGUI() {
        // 기본 인스펙터 그리기
        DrawDefaultInspector();
            Ori_RectTransform yourScript = (Ori_RectTransform)target;

        // 버튼 추가
        if (GUILayout.Button("가로저장")) {
            yourScript.SettingH(); // YourFunction은 실행하고자 하는 함수의 이름입니다.
        }
        // 버튼 추가
        if (GUILayout.Button("세로저장")) {
            yourScript.SettingV(); // YourFunction은 실행하고자 하는 함수의 이름입니다.
        }
    }
}


[CustomEditor(typeof(Ori_Transform))]
public class InspectorCustomEditor_Ori_Transform : Editor
{
    public override void OnInspectorGUI() {
        // 기본 인스펙터 그리기
        DrawDefaultInspector();
        Ori_Transform yourScript = (Ori_Transform)target;

        // 버튼 추가
        if (GUILayout.Button("가로저장")) {
            yourScript.SettingH(); // YourFunction은 실행하고자 하는 함수의 이름입니다.
        }
        // 버튼 추가
        if (GUILayout.Button("세로저장")) {
            yourScript.SettingV(); // YourFunction은 실행하고자 하는 함수의 이름입니다.
        }
    }
}

#endif