using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build;

/// <summary>
/// Adds the given define symbols to PlayerSettings define symbols.
/// Just add your own define symbols to the Symbols property at the below.
/// </summary>
[InitializeOnLoad]
public class AddDefineSymbols : Editor {

    /// <summary>
    /// Symbols that will be added to the editor
    /// 
    /// !!!!!!!!!!!!!!!!!!!!!! 주의 !!!!!!!!!!!!!!!!!!!!!! : 
    /// 이 곳에 새로운 define 을 추가할 때는 반드시 적절한 사람과 의논 후에 추가하세요.
    /// define 이 많아지는 것은 결코 좋은 상황이 아닙니다.
    /// 
    /// </summary>
    public static readonly string[] Symbols = new string[] {
        "DEBUG",
        //"RELEASE",
    };

    /// <summary>
    /// Add define symbols as soon as Unity gets done compiling.
    /// </summary>
    static AddDefineSymbols() {
        List<string> allDefines = new List<string>();
        allDefines.AddRange(Symbols.Except(allDefines));

        PlayerSettings.SetScriptingDefineSymbols(
            NamedBuildTarget.WebGL,
        string.Join(";", allDefines.ToArray()));

    }
}