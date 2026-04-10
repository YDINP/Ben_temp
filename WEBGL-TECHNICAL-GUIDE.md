# Unity WebGL 개발 기술 가이드

**부제**: Unity C# ↔ JavaScript 브릿지 & WebGL 핵심 기술 레퍼런스

이 문서는 Unity WebGL 개발에 필요한 핵심 기술을 다룹니다. 특정 프로젝트가 아닌 모든 Unity WebGL 프로젝트에 적용 가능한 범용 레퍼런스입니다.

---

## 1. WebGL 개요

### 1.1 WebGL이란?

**WebGL (Web Graphics Library)** 은 웹 브라우저에서 3D 그래픽을 렌더링하는 JavaScript API입니다. OpenGL을 기반으로 하며, HTML5 Canvas 요소 위에 2D/3D 그래픽을 직접 그릴 수 있게 합니다.

Unity는 WebGL을 빌드 타겟으로 지원하여, 데스크톱 또는 모바일 앱으로 개발한 게임/앱을 브라우저에서 실행 가능하도록 변환합니다.

### 1.2 Unity → WebGL 빌드 변환 원리

Unity에서 WebGL 빌드를 시도하면 다음 과정을 거칩니다:

1. **C# 코드 컴파일**: IL2CPP(Intermediate Language to C++) 컴파일러가 C# 코드를 중간언어(IL)에서 C++로 변환
2. **WebAssembly 생성**: Emscripten 도구체인이 C++를 WebAssembly(WASM)로 변환
3. **프레임워크 번들**: Unity 런타임, 라이브러리, 에셋 등을 WebGL 호환 형식으로 패킹
4. **HTML 래퍼 생성**: WebGLTemplate을 기반으로 게임을 로드하는 HTML 페이지 생성

**최종 출력물**:
```
Build/
├── index.html              # WebGLTemplate 기반 로더 페이지
├── loader.js              # 게임 부트스트래퍼
├── framework.js.gz        # Unity 런타임 (압축)
├── build.wasm.gz          # 컴파일된 C# 코드 (WebAssembly, 압축)
└── [DATA]/                # 에셋, 씬 데이터 등
```

### 1.3 WebGL vs 네이티브 앱의 차이

| 항목 | WebGL | 네이티브 (Windows/macOS/Android) |
|------|-------|-----------------------------------|
| **배포** | URL만으로 즉시 실행 | 설치 파일 다운로드 필요 |
| **성능** | 브라우저 샌드박스로 약간의 오버헤드 | 최적의 성능 |
| **멀티스레딩** | 제한적 (SharedArrayBuffer) | 완전 지원 |
| **네트워크** | HTTP/WebSocket만 가능 | 모든 프로토콜 가능 |
| **파일 IO** | 브라우저 정책 제약 | 파일시스템 완전 접근 |
| **메모리** | 브라우저별로 제한 (보통 1GB 이하) | 시스템 메모리 활용 |
| **플랫폼** | 모든 OS (브라우저 필요) | 플랫폼별 빌드 필요 |

### 1.4 Emscripten을 통한 C# → WASM 변환

**Emscripten** 은 LLVM 기반 컴파일 도구체인으로, C/C++ 코드를 JavaScript 또는 WebAssembly로 변환합니다.

Unity의 WebGL 빌드 과정:
```
C# 코드
  ↓ (IL2CPP)
C++ 코드
  ↓ (Emscripten clang)
LLVM 중간언어
  ↓ (Binaryen)
WebAssembly (.wasm)
  + 런타임 JavaScript 코드
```

Emscripten은 다음을 제공합니다:
- **WASM 모듈 로더**: .wasm 파일을 메모리에 로드하고 실행
- **JavaScript ↔ WASM 인터페이스**: 양방향 함수 호출 가능
- **메모리 관리**: WASM의 선형 메모리(Linear Memory) 할당/관리
- **런타임 지원**: 표준 라이브러리, 시스템 콜 에뮬레이션 등

개발자 관점에서는 Emscripten의 세부사항을 알 필요가 없습니다. Unity가 자동으로 처리하며, `.jslib` 파일을 통해 JavaScript와의 통신만 구현하면 됩니다.

---

## 2. Unity ↔ JavaScript 양방향 통신

WebGL 앱에서 C# 코드와 JavaScript 코드가 상호작용해야 하는 경우가 많습니다. 예를 들어:
- 브라우저 API 호출 (location, localStorage, fetch 등)
- 광고 네트워크 연동
- 외부 웹 서비스 연동
- 게임 뷰에 HTML UI 오버레이

Unity는 두 가지 메커니즘을 제공합니다:

1. **C# → JavaScript**: `[DllImport]` 속성 + `.jslib` 파일
2. **JavaScript → C#**: `unityInstance.SendMessage()` 함수

### 2.1 방법 A: Unity가 JavaScript 호출 (`[DllImport]`)

C# 코드에서 JavaScript 함수를 직접 호출합니다.

#### 2.1.1 기본 구조

**C# 코드 (Assets/Scripts/JsInterop.cs)**:
```csharp
using System.Runtime.InteropServices;
using UnityEngine;

public class JsInterop : MonoBehaviour
{
    // WebGL에서만 이 함수를 외부에서 호출
    #if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void MyJsFunction(string parameter);
    
    [DllImport("__Internal")]
    private static extern bool CheckBrowserSupport();
    
    [DllImport("__Internal")]
    private static extern int GetRandomInt();
    #endif

    public void CallJavaScript()
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
        MyJsFunction("Hello from Unity!");
        bool supported = CheckBrowserSupport();
        int randomNum = GetRandomInt();
        Debug.Log($"Supported: {supported}, Random: {randomNum}");
        #endif
    }
}
```

**JavaScript (Assets/Plugins/MyPlugin.jslib)**:
```javascript
mergeInto(LibraryManager.library, {
  // C# string 타입은 포인터로 전달되므로 UTF8ToString으로 변환 필수
  MyJsFunction: function(param) {
    var str = UTF8ToString(param);
    console.log("Message from Unity: " + str);
  },

  // bool 반환
  CheckBrowserSupport: function() {
    return typeof WebGL2RenderingContext !== 'undefined';
  },

  // int 반환
  GetRandomInt: function() {
    return Math.floor(Math.random() * 100);
  }
});
```

#### 2.1.2 타입 매핑 및 변환 규칙

| C# 타입 | JavaScript 대응 | 설명 |
|---------|-----------------|------|
| `void` | (반환값 없음) | 단순 실행 |
| `bool` | `true` / `false` | JavaScript boolean |
| `int` | 정수 | 최대 2^31-1 |
| `float` | 실수 | JavaScript number |
| `string` | 포인터 (UTF8) | **반드시 UTF8ToString() 사용** |
| 그 외 | 미지원 | 구조체, 클래스, 배열 등 불가 |

**문자열 변환 필수**:

C#의 string은 메모리 주소를 나타내는 정수(포인터)로 JavaScript에 전달됩니다. 따라서 항상 `UTF8ToString()`으로 변환해야 합니다.

```javascript
// ❌ 잘못된 사용
MyFunction: function(param) {
  console.log(param);  // [object Object] 같은 이상한 값 출력
}

// ✅ 올바른 사용
MyFunction: function(param) {
  var str = UTF8ToString(param);
  console.log(str);  // "Hello from Unity" 출력
}
```

**문자열 전달 (JavaScript → C#)**:

C# 메서드가 string을 받아야 할 때, JavaScript에서는 `stringToUTF8()` 함수로 먼저 변환한 후, `allocate()` 함수로 메모리를 할당합니다.

```javascript
// JS에서 C#로 문자열 전달
var message = "Hello from JavaScript";
var messagePtr = allocate(intArrayFromString(message), 'i8', ALLOC_NORMAL);
SendMessage('Bridge', 'OnMessageReceived', messagePtr);
_free(messagePtr);  // 메모리 해제
```

그러나 실제로는 JavaScript → C# 통신은 **`SendMessage()`** 함수를 사용하므로, 문자열 포인터 조작이 필요한 경우는 드뭅니다. (다음 섹션 참조)

#### 2.1.3 고급 패턴: 복잡한 반환값

JavaScript에서 복잡한 객체를 반환하려면 JSON 문자열로 변환하여 C#으로 전달한 후, C# 측에서 JsonUtility로 파싱합니다.

```javascript
// JavaScript에서 JSON 문자열 반환
GetPlayerStats: function() {
  var stats = {
    name: "Player1",
    score: 1000,
    level: 5
  };
  return allocate(intArrayFromString(JSON.stringify(stats)), 'i8', ALLOC_NORMAL);
}
```

```csharp
[System.Serializable]
public class PlayerStats
{
    public string name;
    public int score;
    public int level;
}

#if UNITY_WEBGL && !UNITY_EDITOR
[DllImport("__Internal")]
private static extern string GetPlayerStats();
#endif

public void FetchPlayerStats()
{
    #if UNITY_WEBGL && !UNITY_EDITOR
    string jsonStr = GetPlayerStats();
    PlayerStats stats = JsonUtility.FromJson<PlayerStats>(jsonStr);
    Debug.Log($"Player: {stats.name}, Score: {stats.score}");
    #endif
}
```

### 2.2 방법 B: JavaScript가 C# 호출 (`SendMessage`)

JavaScript에서 Unity C# 메서드를 호출합니다. 이 방식이 실제로는 더 자주 사용됩니다.

#### 2.2.1 기본 구조

**JavaScript (HTML 또는 jslib 내부)**:
```javascript
// unityInstance.SendMessage() 사용
unityInstance.SendMessage(
  'GameObjectName',    // 씬에 있는 GameObject 이름
  'MethodName',        // public void 메서드명
  'parameter'          // 옵션: string 파라미터
);
```

**C# 메서드 (씬의 GameObject에 attach된 Script)**:
```csharp
using UnityEngine;

public class BridgeListener : MonoBehaviour
{
    // 파라미터 없음
    public void OnButtonClicked()
    {
        Debug.Log("Button clicked from JavaScript!");
    }

    // string 파라미터
    public void OnDataReceived(string data)
    {
        Debug.Log("Data from JS: " + data);
    }

    // int 파라미터 (문자열을 정수로 파싱)
    public void OnScoreUpdated(string score)
    {
        int num = int.Parse(score);
        Debug.Log("Score: " + num);
    }
}
```

#### 2.2.2 SendMessage 호출 패턴

```javascript
// 패턴 1: 파라미터 없음
unityInstance.SendMessage('BridgeListener', 'OnButtonClicked');

// 패턴 2: string 파라미터
unityInstance.SendMessage('BridgeListener', 'OnDataReceived', 'hello world');

// 패턴 3: 숫자를 문자열로 전달
unityInstance.SendMessage('BridgeListener', 'OnScoreUpdated', '12345');

// 패턴 4: 조건부 호출
if (unityInstance) {
  unityInstance.SendMessage('BridgeListener', 'OnApplicationFocused', '1');
}
```

#### 2.2.3 SendMessage 제약사항

SendMessage는 다음과 같은 제약이 있습니다:

| 제약 | 설명 | 해결책 |
|------|------|--------|
| **파라미터 1개 제한** | string 파라미터만 1개 가능 (또는 없음) | JSON으로 여러 값을 1개 문자열로 인코딩 |
| **타입 제약** | string과 일부 숫자 타입만 지원 | JSON 문자열로 변환 후 파싱 |
| **GameObject 필수** | 씬에 존재하는 GameObject여야 함 | Singleton 패턴 또는 static 메서드 대신 instance 메서드 사용 |
| **메서드명 정확성** | 오타 시 런타임 오류 | 정확한 메서드명 사용, 문자열 상수화 |

**다중 파라미터 패턴 (JSON 활용)**:

```javascript
// JavaScript에서 JSON으로 패킹
var data = {
  playerName: "Alice",
  score: 500,
  level: 3
};
unityInstance.SendMessage('GameManager', 'OnPlayerDataReceived', JSON.stringify(data));
```

```csharp
[System.Serializable]
public class PlayerData
{
    public string playerName;
    public int score;
    public int level;
}

public class GameManager : MonoBehaviour
{
    public void OnPlayerDataReceived(string jsonData)
    {
        PlayerData data = JsonUtility.FromJson<PlayerData>(jsonData);
        Debug.Log($"Player: {data.playerName}, Score: {data.score}, Level: {data.level}");
    }
}
```

#### 2.2.4 양방향 통신 예제

실제로는 C# → JS, JS → C# 호출이 모두 필요합니다.

```javascript
// index.html 또는 jslib
mergeInto(LibraryManager.library, {
  RequestPlayerData: function() {
    // 서버에서 플레이어 데이터 조회
    fetch('/api/player')
      .then(res => res.json())
      .then(data => {
        // JS → C#: SendMessage로 결과 전달
        unityInstance.SendMessage('GameManager', 'OnPlayerDataLoaded', 
          JSON.stringify(data));
      });
  }
});
```

```csharp
#if UNITY_WEBGL && !UNITY_EDITOR
[DllImport("__Internal")]
private static extern void RequestPlayerData();
#endif

public class GameManager : MonoBehaviour
{
    public void Start()
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
        // C# → JS: 서버에서 데이터 요청
        RequestPlayerData();
        #endif
    }

    // JS → C#: 데이터 로드 완료 콜백
    public void OnPlayerDataLoaded(string jsonData)
    {
        PlayerData data = JsonUtility.FromJson<PlayerData>(jsonData);
        Debug.Log("Player data loaded: " + data.playerName);
    }
}
```

---

## 3. .jslib 파일 심화

`.jslib` 파일은 JavaScript 함수를 Unity WebGL에 노출하는 특수한 JavaScript 파일입니다. 기본 구조부터 고급 패턴까지 다루겠습니다.

### 3.1 jslib 기본 구조

모든 `.jslib` 파일은 다음과 같은 구조를 가집니다:

```javascript
mergeInto(LibraryManager.library, {
  FunctionName1: function(param1, param2) {
    // 함수 구현
    return value;
  },

  FunctionName2: function(param1) {
    // 함수 구현
  },
  // ... 추가 함수
});
```

**파일 위치**: `Assets/Plugins/WebGL/[filename].jslib`

**핵심 개념**:
- `LibraryManager.library` 객체에 함수들을 추가
- 각 함수는 C#의 `[DllImport("__Internal")]`로 호출 가능
- C# 메서드와 JavaScript 함수 이름이 정확히 일치해야 함

### 3.2 함수 선언 규칙

#### 네이밍 규칙

```javascript
mergeInto(LibraryManager.library, {
  // ✅ 권장: camelCase
  myFunctionName: function() { },
  
  // ❌ 피할 것: 숫자로 시작
  // 1stFunction: function() { },
  
  // ❌ 피할 것: 특수문자
  // my-function: function() { },
  
  // ⚠️ 주의: 네이밍 충돌
  // 같은 이름의 함수가 라이브러리에 이미 있으면 덮어쓰게 됨
  SendMessage: function() { }  // 위험!
});
```

#### 매개변수 처리

```javascript
mergeInto(LibraryManager.library, {
  // 숫자 타입 (int, float, bool)
  SimpleFunction: function(intValue, floatValue, boolValue) {
    console.log(intValue);      // 정수
    console.log(floatValue);    // 실수
    console.log(boolValue);     // 0 또는 1 (true/false)
  },

  // string 타입 (포인터로 전달됨)
  StringFunction: function(stringPtr) {
    // 포인터를 JS 문자열로 변환
    var str = UTF8ToString(stringPtr);
    console.log(str);
  },

  // 배열 또는 버퍼 접근
  BufferFunction: function(bufferPtr, length) {
    // HEAPU8: Uint8Array 뷰로 메모리 접근
    var data = new Uint8Array(Module.HEAPU8.buffer, bufferPtr, length);
    console.log(data);  // byte 배열로 처리
  }
});
```

### 3.3 Module 객체 접근

jslib 내부에서 `Module` 객체를 통해 WASM 런타임에 접근할 수 있습니다.

```javascript
mergeInto(LibraryManager.library, {
  AccessModuleProperties: function() {
    // WASM 선형 메모리에 접근
    console.log(Module.HEAPU8);    // Uint8Array
    console.log(Module.HEAPI32);   // Int32Array
    console.log(Module.HEAPF32);   // Float32Array
    console.log(Module.HEAPF64);   // Float64Array
    
    // 메모리 크기
    console.log(Module.TOTAL_MEMORY);
    
    // 내보낸 함수 호출
    if (Module._MyExportedFunction) {
      Module._MyExportedFunction(42);
    }
  }
});
```

### 3.4 메모리 관리

JavaScript에서 C#로 데이터를 전달할 때 메모리를 할당해야 합니다.

```javascript
mergeInto(LibraryManager.library, {
  ReturnStringToCS: function() {
    var message = "Hello from JavaScript";
    
    // 문자열을 UTF8로 인코딩하고 메모리에 할당
    var buffer = _malloc(lengthBytesUTF8(message) + 1);
    stringToUTF8(message, buffer, lengthBytesUTF8(message) + 1);
    
    return buffer;  // 포인터 반환
  },

  ReturnIntArrayToCS: function() {
    var array = [1, 2, 3, 4, 5];
    
    // int 배열은 4바이트씩
    var buffer = _malloc(array.length * 4);
    for (var i = 0; i < array.length; i++) {
      Module.HEAPI32[(buffer >> 2) + i] = array[i];
    }
    
    return buffer;
  }
});
```

**주의**: `_malloc`으로 할당한 메모리는 C# 측에서 `Marshal.FreeHGlobal()` 등으로 해제하거나, Unity가 자동으로 정리하도록 해야 합니다. 장기간 사용하는 데이터의 경우 메모리 누수 가능성을 고려하세요.

### 3.5 jslib 내부에서 C# 메서드 호출

jslib에서 직접 `SendMessage()`를 호출하여 C# 메서드를 호출할 수 있습니다.

```javascript
mergeInto(LibraryManager.library, {
  FetchDataFromServer: function(urlPtr) {
    var url = UTF8ToString(urlPtr);
    
    fetch(url)
      .then(res => res.json())
      .then(data => {
        // JS → C#: 데이터 로드 완료를 알림
        unityInstance.SendMessage(
          'DataManager',
          'OnDataReceived',
          JSON.stringify(data)
        );
      })
      .catch(error => {
        // 에러 통지
        unityInstance.SendMessage(
          'DataManager',
          'OnDataError',
          error.message
        );
      });
  }
});
```

### 3.6 자동 의존성 추가 (autoAddDeps)

jslib 함수가 다른 jslib 함수에 의존하는 경우, `autoAddDeps` 배열을 사용합니다.

```javascript
mergeInto(LibraryManager.library, {
  HighLevelFunction: function() {
    // LowLevelFunction을 호출
    _LowLevelFunction(42);
  },

  HighLevelFunction__deps: ['$LowLevelFunction'],

  LowLevelFunction: function(value) {
    console.log("Low level: " + value);
  }
});
```

---

## 4. WebGLTemplate 구조

WebGL 빌드의 HTML 레이아웃과 로딩 로직을 제어합니다.

### 4.1 기본 파일 구조

```
Assets/WebGLTemplates/
└── MyTemplate/
    ├── index.html              # 필수: Unity 게임을 로드하는 HTML 파일
    ├── style.css               # 선택: 커스텀 CSS
    ├── script.js               # 선택: 커스텀 JavaScript
    └── [이미지, 폰트 등]
```

Unity는 WebGL 빌드 시 `Assets/WebGLTemplates/` 폴더의 템플릿을 찾아서 사용합니다. 템플릿이 없으면 Unity의 기본 템플릿을 사용합니다.

### 4.2 index.html 최소 필수 구조

```html
<!DOCTYPE html>
<html lang="en-us">
<head>
    <meta charset="utf-8">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8">
    <title>{{{ PRODUCT_NAME }}}</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <style>
        html, body {
            height: 100%;
            margin: 0;
            padding: 0;
        }
        #unity-canvas {
            display: block;
            width: 100%;
            height: 100%;
        }
    </style>
</head>
<body>
    <canvas id="unity-canvas"></canvas>
    
    <script src="Build/{{{ LOADER_FILENAME }}}"></script>
    
    <script>
        var unityInstance;
        
        // unityInstance 전역 변수 설정
        createUnityInstance(document.querySelector("#unity-canvas"), {
            dataUrl: "Build/{{{ DATA_FILENAME }}}",
            frameworkUrl: "Build/{{{ FRAMEWORK_FILENAME }}}",
            codeUrl: "Build/{{{ CODE_FILENAME }}}",
            streamingAssetsUrl: "StreamingAssets",
            companyName: "{{{ COMPANY_NAME }}}",
            productName: "{{{ PRODUCT_NAME }}}",
            productVersion: "{{{ PRODUCT_VERSION }}}",
        }, (progress) => {
            // 로딩 진행률 (0 ~ 1)
            console.log("Loading: " + (progress * 100).toFixed(0) + "%");
        }).then((instance) => {
            unityInstance = instance;
            console.log("Game loaded!");
        }).catch((message) => {
            alert("Failed to load game: " + message);
        });
    </script>
</body>
</html>
```

**핵심 요소**:
1. **Canvas 요소**: `id="unity-canvas"` 필수 (Unity가 여기에 렌더링)
2. **Loader 스크립트**: `{{{ LOADER_FILENAME }}}` 로드 (createUnityInstance 함수 제공)
3. **createUnityInstance() 호출**: 게임 로드 시작
4. **Build 파일 경로**: DATA, FRAMEWORK, CODE 파일 위치 지정

### 4.3 Mustache 플레이스홀더 전체 목록

Unity는 빌드 시 `{{{ }}}` 형식의 플레이스홀더를 자동으로 교체합니다.

| 플레이스홀더 | 설명 | 예 |
|------------|------|-----|
| `{{{ PRODUCT_NAME }}}` | 프로젝트 이름 | MyGame |
| `{{{ COMPANY_NAME }}}` | 회사 이름 | MyCompany |
| `{{{ PRODUCT_VERSION }}}` | 버전 | 1.0.0 |
| `{{{ LOADER_FILENAME }}}` | 로더 JS 파일명 | build.loader.js |
| `{{{ DATA_FILENAME }}}` | 에셋 데이터 파일명 | build.data.gz |
| `{{{ FRAMEWORK_FILENAME }}}` | Unity 런타임 파일명 | build.framework.js.gz |
| `{{{ CODE_FILENAME }}}` | 컴파일된 WASM 파일명 | build.wasm.gz |
| `{{{ TOTAL_MEMORY }}}` | 초기 메모리 크기 (바이트) | 268435456 |
| `{{{ BACKGROUND_FILENAME }}}` | 배경 이미지 파일명 (있으면) | background.jpg |

**주의**: `{{{ }}}` 형식을 사용해야 합니다. `{{ }}` (2개 중괄호)는 HTML 인코딩되므로 동작하지 않습니다.

### 4.4 커스터마이징 패턴

#### 패턴 1: 로딩 진행바

```html
<body>
    <div id="unity-container">
        <canvas id="unity-canvas"></canvas>
    </div>
    
    <div id="loading-bar-container">
        <div id="loading-bar"></div>
        <div id="loading-text">0%</div>
    </div>
    
    <style>
        #loading-bar-container {
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            width: 300px;
            height: 40px;
            border: 2px solid #ccc;
            border-radius: 5px;
        }
        #loading-bar {
            height: 100%;
            width: 0%;
            background: linear-gradient(90deg, #4CAF50, #45a049);
            border-radius: 3px;
            transition: width 0.1s;
        }
    </style>
    
    <script src="Build/{{{ LOADER_FILENAME }}}"></script>
    
    <script>
        var unityInstance;
        createUnityInstance(document.querySelector("#unity-canvas"), {
            dataUrl: "Build/{{{ DATA_FILENAME }}}",
            frameworkUrl: "Build/{{{ FRAMEWORK_FILENAME }}}",
            codeUrl: "Build/{{{ CODE_FILENAME }}}",
            streamingAssetsUrl: "StreamingAssets",
            companyName: "{{{ COMPANY_NAME }}}",
            productName: "{{{ PRODUCT_NAME }}}",
            productVersion: "{{{ PRODUCT_VERSION }}}",
        }, (progress) => {
            // 진행률 갱신
            var percent = (progress * 100).toFixed(0);
            document.getElementById("loading-bar").style.width = percent + "%";
            document.getElementById("loading-text").textContent = percent + "%";
        }).then((instance) => {
            unityInstance = instance;
            // 로딩 바 숨김
            document.getElementById("loading-bar-container").style.display = "none";
        }).catch((message) => {
            alert("Failed to load: " + message);
        });
    </script>
</body>
```

#### 패턴 2: 반응형 캔버스 (모바일 대응)

```html
<style>
    html, body {
        height: 100%;
        margin: 0;
        padding: 0;
        overflow: hidden;
    }
    
    #unity-container {
        width: 100vw;
        height: 100vh;
        display: flex;
        align-items: center;
        justify-content: center;
        background: #222;
    }
    
    #unity-canvas {
        width: 100%;
        height: 100%;
        max-width: 1920px;
        max-height: 1080px;
    }
</style>

<body>
    <div id="unity-container">
        <canvas id="unity-canvas"></canvas>
    </div>
</body>
```

#### 패턴 3: 전체화면 버튼

```html
<div id="fullscreen-btn">Full Screen</div>

<style>
    #fullscreen-btn {
        position: absolute;
        top: 10px;
        right: 10px;
        padding: 10px 15px;
        background: rgba(0, 0, 0, 0.7);
        color: white;
        border: none;
        border-radius: 5px;
        cursor: pointer;
        font-size: 14px;
        z-index: 100;
    }
    #fullscreen-btn:hover {
        background: rgba(0, 0, 0, 0.9);
    }
</style>

<script>
    document.getElementById("fullscreen-btn").addEventListener("click", function() {
        var canvas = document.getElementById("unity-canvas");
        if (canvas.requestFullscreen) {
            canvas.requestFullscreen();
        } else if (canvas.webkitRequestFullscreen) {
            canvas.webkitRequestFullscreen();
        } else if (canvas.mozRequestFullScreen) {
            canvas.mozRequestFullScreen();
        } else if (canvas.msRequestFullscreen) {
            canvas.msRequestFullscreen();
        }
    });
</script>
```

---

## 5. WebGL 빌드 제약사항

WebGL은 브라우저 샌드박스에서 실행되므로 네이티브 앱과 달리 여러 제약이 있습니다. 이들을 미리 알고 설계하는 것이 중요합니다.

### 5.1 멀티스레딩 제약

**제약**: C#의 `Thread` 클래스, `Task` 병렬화, `ThreadPool` 등 전통적인 멀티스레딩 API를 사용할 수 없습니다.

**원인**: WebAssembly(WASM)는 단일 스레드에서만 실행되며, JavaScript의 이벤트 루프와 호환되지 않습니다. (SharedArrayBuffer 실험적 지원이 있지만 제약이 많음)

**대안**:
- **Coroutine**: Unity의 `Coroutine`은 WebGL에서 정상 작동하며, 동기적 작업을 비동기로 분산할 수 있습니다.
- **async/await**: C# 7.1+ 문법으로 비동기 작업 표현 가능
- **유니콘 코루틴 (UniTask)**: 써드파티 라이브러리로 더 강력한 비동기 지원

```csharp
// ❌ 작동하지 않음
public void WrongWay()
{
    Thread thread = new Thread(() => {
        Debug.Log("This won't work on WebGL!");
    });
    thread.Start();
}

// ✅ 올바른 방식
public void CorrectWay()
{
    StartCoroutine(AsyncTask());
}

IEnumerator AsyncTask()
{
    // 매 프레임 대기
    yield return new WaitForSeconds(1f);
    Debug.Log("1 second passed");
    
    // HTTP 요청 완료 대기
    using (UnityWebRequest www = UnityWebRequest.Get("https://example.com"))
    {
        yield return www.SendWebRequest();
        if (www.result == UnityWebRequest.Result.Success)
        {
            Debug.Log(www.downloadHandler.text);
        }
    }
}
```

### 5.2 네트워크 통신 제약

| 프로토콜 | 지원 | 설명 |
|---------|------|------|
| **HTTP/HTTPS** | ✅ | UnityWebRequest 사용 |
| **WebSocket** | ✅ | WebSocketSharp 등 라이브러리 사용 |
| **TCP/UDP** | ❌ | System.Net.Sockets 사용 불가 |
| **Ping** | ❌ | NetworkInformation.Ping 사용 불가 |
| **DNS** | ❌ | 직접 DNS 조회 불가 (CORS 문제) |

**대안**:

```csharp
// ❌ 작동하지 않음
public void WrongNetworking()
{
    var tcpClient = new TcpClient("example.com", 80);  // 실패
}

// ✅ HTTP 사용
public IEnumerator CorrectNetworking()
{
    using (UnityWebRequest www = UnityWebRequest.Get("https://api.example.com/data"))
    {
        yield return www.SendWebRequest();
        if (www.result == UnityWebRequest.Result.Success)
        {
            Debug.Log(www.downloadHandler.text);
        }
    }
}

// ✅ Ping 대체 (HTTP HEAD 요청)
public IEnumerator PingServer(string url)
{
    using (UnityWebRequest www = UnityWebRequest.Head(url))
    {
        yield return www.SendWebRequest();
        if (www.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Server is reachable");
        }
    }
}
```

### 5.3 파일 입출력 제약

**제약**: System.IO의 `File`, `Directory` 클래스를 사용하여 로컬 파일시스템에 직접 접근할 수 없습니다.

**원인**: 브라우저는 보안상 웹 페이지가 사용자의 파일시스템에 접근하는 것을 차단합니다.

**대안**:

| 방법 | 용도 | 설명 |
|------|------|------|
| **PlayerPrefs** | 작은 데이터 저장 | 단순 key-value 저장소 (브라우저 localStorage) |
| **IndexedDB** | 대용량 데이터 | jslib을 통해 IndexedDB 직접 접근 가능 |
| **서버 저장** | 클라우드 동기화 | HTTP POST로 서버에 데이터 전송 |
| **캐시 API** | 오프라인 리소스 | 에셋과 스크립트 캐싱 |

```csharp
// PlayerPrefs (권장)
PlayerPrefs.SetString("playerName", "Alice");
PlayerPrefs.SetInt("score", 1000);
PlayerPrefs.Save();

string name = PlayerPrefs.GetString("playerName", "Unknown");
int score = PlayerPrefs.GetInt("score", 0);
```

```javascript
// JavaScript에서 IndexedDB 직접 사용 (jslib)
mergeInto(LibraryManager.library, {
  SaveToIndexedDB: function(keyPtr, valuePtr) {
    var key = UTF8ToString(keyPtr);
    var value = UTF8ToString(valuePtr);
    
    var request = indexedDB.open("MyGameDB", 1);
    request.onsuccess = function(event) {
      var db = event.target.result;
      var transaction = db.transaction(["data"], "readwrite");
      var store = transaction.objectStore("data");
      store.put({ key: key, value: value });
    };
  }
});
```

### 5.4 Reflection (반사) 제약

**제약**: IL2CPP 컴파일러로 인해 일부 Reflection API가 제한됩니다. 특히 런타임에 어셈블리를 동적으로 로드하거나, 런타임에 존재하지 않는 타입에 접근할 수 없습니다.

**원인**: IL2CPP는 미리 컴파일하는 방식이므로, 런타임 동작 타입 생성이 불가능합니다.

**제약되는 API**:
- `Assembly.Load()` (동적 어셈블리 로드)
- `Activator.CreateInstance()` (동적 인스턴스 생성) - 제약적
- 리플렉션으로 private 메서드/필드 접근 (코드 스트리핑으로 제거될 수 있음)

**해결책**:
- 직접 타입 참조 및 제네릭 사용
- Serialization (JsonUtility, Newtonsoft.Json)
- 사전에 모든 타입을 선언

```csharp
// ❌ 부분적으로 작동하지 않을 수 있음
public void UsingReflection()
{
    Type type = Type.GetType("MyNamespace.MyClass");
    var instance = Activator.CreateInstance(type);  // 위험
}

// ✅ 직접 참조 (권장)
public void DirectReference()
{
    MyClass instance = new MyClass();  // 안전
}

// ✅ Generic 사용
public T CreateInstance<T>() where T : new()
{
    return new T();
}
```

### 5.5 네이티브 플러그인 제약

**제약**: .dll (Windows), .dylib (macOS), .so (Linux) 같은 네이티브 라이브러리를 사용할 수 없습니다.

**해결책**: JavaScript로 동등한 기능을 구현하고, `.jslib` 파일로 노출합니다.

```csharp
// ❌ 작동하지 않음
[DllImport("MyNativeLib")]
private static extern int NativeCalculation(int a, int b);

// ✅ .jslib로 대체
#if UNITY_WEBGL && !UNITY_EDITOR
[DllImport("__Internal")]
private static extern int NativeCalculation(int a, int b);
#endif
```

```javascript
// MyPlugin.jslib
mergeInto(LibraryManager.library, {
  NativeCalculation: function(a, b) {
    return a + b;
  }
});
```

### 5.6 String 전달 메모리 관리

**제약**: C#의 문자열은 메모리 포인터로 전달되며, UTF8 변환 없이 사용할 수 없습니다.

이는 기술적으로는 "제약"이라기보다 "규칙"이지만, 놓치기 쉬운 부분입니다.

```javascript
// ❌ 잘못된 사용
MyFunction: function(param) {
  console.log(param);  // 정수 (포인터) 출력: 123456
}

// ✅ 올바른 사용
MyFunction: function(param) {
  var str = UTF8ToString(param);
  console.log(str);  // 문자열 출력: "hello"
}
```

### 5.7 브라우저 보안 제약 (CORS, HTTPS)

**제약**: 웹 페이지는 다른 도메인의 리소스에 접근할 때 CORS(Cross-Origin Resource Sharing) 정책을 따릅니다. 또한 대부분의 현대 브라우저에서 HTTPS를 사용하지 않으면 일부 API(localStorage, WebSocket 등)가 차단됩니다.

**CORS 해결**:
```csharp
// CORS 오류 발생
using (UnityWebRequest www = UnityWebRequest.Get("https://different-domain.com/api"))
{
    yield return www.SendWebRequest();
    // "No 'Access-Control-Allow-Origin' header" 오류 발생
}
```

**서버 측 해결 (Node.js Express 예)**:
```javascript
app.use((req, res, next) => {
    res.header('Access-Control-Allow-Origin', '*');
    res.header('Access-Control-Allow-Methods', 'GET, POST, PUT, DELETE');
    res.header('Access-Control-Allow-Headers', 'Content-Type');
    next();
});
```

**HTTPS 강제 적용**:
```javascript
// HTTP → HTTPS 리다이렉트
if (location.protocol === 'http:' && location.hostname !== 'localhost') {
    location.protocol = 'https:';
}
```

---

## 6. WebGL 오디오 처리

WebGL에서 오디오를 올바르게 재생하려면 브라우저의 자동재생 정책(Autoplay Policy)을 이해해야 합니다.

### 6.1 자동재생 차단 (Autoplay Policy)

**정책**: 대부분의 모던 브라우저에서는 사용자의 명시적 상호작용(클릭, 터치, 키입력 등) 없이 오디오/비디오를 자동 재생하지 못하도록 제한합니다.

**영향**:
- 게임 시작 시 배경음악 자동 재생 불가
- 효과음 재생 시점이 지연될 수 있음

**해결 방법**:

```csharp
using UnityEngine;

public class AudioInitializer : MonoBehaviour
{
    public static bool IsAudioEnabled { get; private set; }

    void Start()
    {
        // 웹 환경인지 확인
        #if UNITY_WEBGL && !UNITY_EDITOR
        // AudioListener 초기 비활성화
        AudioListener.pause = true;
        IsAudioEnabled = false;
        #endif
    }

    // UI 버튼 클릭 시 호출
    public void OnPlayButtonClicked()
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
        // 첫 사용자 상호작용 후 오디오 활성화
        AudioListener.pause = false;
        AudioListener.volume = 1f;
        IsAudioEnabled = true;
        #endif
    }
}
```

### 6.2 Unity 2021+ 내장 처리

Unity 2021 버전부터는 WebGL 자동재생 정책을 자동으로 처리하는 기능이 추가되었습니다. 그러나 명시적으로 제어하는 것이 더 안정적입니다.

### 6.3 탭 포커스 시 오디오 제어

사용자가 브라우저 탭을 전환할 때 오디오를 일시 정지하는 패턴입니다.

**HTML**:
```html
<script>
    window.addEventListener('focus', function() {
        if (unityInstance) {
            unityInstance.SendMessage('AudioManager', 'OnApplicationFocus', 1);
        }
    });
    
    window.addEventListener('blur', function() {
        if (unityInstance) {
            unityInstance.SendMessage('AudioManager', 'OnApplicationFocus', 0);
        }
    });
</script>
```

**C# (AudioManager.cs)**:
```csharp
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private float _savedVolume = 1f;

    public void OnApplicationFocus(string focusedStr)
    {
        bool focused = focusedStr == "1";
        
        if (focused)
        {
            // 탭 전환 복귀: 오디오 재개
            AudioListener.pause = false;
            AudioListener.volume = _savedVolume;
        }
        else
        {
            // 탭 전환 이탈: 오디오 일시 정지
            _savedVolume = AudioListener.volume;
            AudioListener.pause = true;
        }
    }
}
```

### 6.4 visibilitychange 이벤트 활용

`document.visibilityState`를 감지하여 더 정교한 제어가 가능합니다.

```javascript
document.addEventListener('visibilitychange', function() {
    if (unityInstance) {
        var isVisible = document.visibilityState === 'visible';
        unityInstance.SendMessage('AudioManager', 'OnVisibilityChanged', isVisible ? 1 : 0);
    }
});
```

### 6.5 iOS 특이사항

iOS Safari에서는 추가 제약이 있습니다:

1. **AudioContext Unlock 필수**: 첫 사용자 제스처 후 AudioContext를 unlock해야 합니다.
2. **requestFullscreen API 미지원**: 전체화면 모드 사용 불가
3. **배경음악 자동 일시 정지**: 기본적으로 다른 앱의 오디오가 재생 중이면 억제됨

**iOS 오디오 처리 (선택적)**:
```csharp
using UnityEngine;

public class IOSAudioHelper : MonoBehaviour
{
    #if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void UnlockIOSAudio();
    #endif

    public void InitializeAudioForIOS()
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
        if (Application.platform.ToString().Contains("iOS"))
        {
            UnlockIOSAudio();
        }
        #endif
    }
}
```

```javascript
// MyPlugin.jslib
mergeInto(LibraryManager.library, {
  UnlockIOSAudio: function() {
    // iOS Safari에서 첫 사용자 상호작용 후 오디오 활성화
    var audioContext = new (window.AudioContext || window.webkitAudioContext)();
    if (audioContext.state === 'suspended') {
      audioContext.resume().then(() => {
        console.log("iOS Audio Context unlocked");
      });
    }
  }
});
```

---

## 7. WebGL 모바일 대응

WebGL 게임이 모바일 디바이스에서도 최적의 경험을 제공하려면 추가 고려사항이 필요합니다.

### 7.1 UserAgent 기반 모바일 판별

```javascript
// JavaScript 유틸리티
function isMobile() {
    var userAgent = navigator.userAgent.toLowerCase();
    return /android|iphone|ipad|ipod|webos|blackberry|iemobile|opera mini/i.test(userAgent);
}

function isIOS() {
    var userAgent = navigator.userAgent.toLowerCase();
    return /iphone|ipad|ipod/i.test(userAgent);
}

function isAndroid() {
    return navigator.userAgent.toLowerCase().includes('android');
}
```

```csharp
// C#에서 플랫폼 감지
#if UNITY_WEBGL && !UNITY_EDITOR
[DllImport("__Internal")]
private static extern bool CheckMobileDevice();

[DllImport("__Internal")]
private static extern bool CheckIOSPlatform();
#endif

public void DetectPlatform()
{
    #if UNITY_WEBGL && !UNITY_EDITOR
    bool isMobile = CheckMobileDevice();
    bool isIOS = CheckIOSPlatform();
    Debug.Log($"Mobile: {isMobile}, iOS: {isIOS}");
    #endif
}
```

```javascript
// MyPlugin.jslib
mergeInto(LibraryManager.library, {
  CheckMobileDevice: function() {
    var userAgent = navigator.userAgent.toLowerCase();
    return /android|iphone|ipad|ipod|webos|blackberry|iemobile|opera mini/i.test(userAgent) ? 1 : 0;
  },

  CheckIOSPlatform: function() {
    var userAgent = navigator.userAgent.toLowerCase();
    return /iphone|ipad|ipod/i.test(userAgent) ? 1 : 0;
  }
});
```

### 7.2 반응형 캔버스 크기 조정

```html
<style>
    html, body {
        width: 100%;
        height: 100%;
        margin: 0;
        padding: 0;
        overflow: hidden;
    }
    
    #unity-canvas {
        display: block;
        width: 100%;
        height: 100%;
        background: #222;
    }
</style>

<body>
    <canvas id="unity-canvas"></canvas>
    
    <script src="Build/{{{ LOADER_FILENAME }}}"></script>
    
    <script>
        function setupResponsiveCanvas() {
            var canvas = document.getElementById("unity-canvas");
            
            function resizeCanvas() {
                // 윈도우 크기에 맞춤 (모바일 VH 단위 고려)
                var width = window.innerWidth;
                var height = window.innerHeight;
                
                // 모바일에서는 실제 클라이언트 높이 사용 (주소표시줄 제외)
                if (/android|iphone|ipad/i.test(navigator.userAgent)) {
                    height = window.visualViewport ? window.visualViewport.height : window.innerHeight;
                }
                
                canvas.width = width;
                canvas.height = height;
            }
            
            resizeCanvas();
            window.addEventListener('resize', resizeCanvas);
            window.addEventListener('orientationchange', resizeCanvas);
        }
        
        setupResponsiveCanvas();
    </script>
</body>
```

### 7.3 화면 방향(Orientation) 감지 및 처리

```javascript
// HTML
window.addEventListener('orientationchange', function() {
    var isLandscape = window.innerWidth > window.innerHeight;
    if (unityInstance) {
        unityInstance.SendMessage('UIManager', 'OnOrientationChanged', isLandscape ? 1 : 0);
    }
});

// 또는 screen.orientation API 사용 (최신 브라우저)
if (screen.orientation) {
    screen.orientation.addEventListener('change', function() {
        var isLandscape = screen.orientation.type.includes('landscape');
        if (unityInstance) {
            unityInstance.SendMessage('UIManager', 'OnOrientationChanged', isLandscape ? 1 : 0);
        }
    });
}
```

```csharp
// C# (UIManager.cs)
public class UIManager : MonoBehaviour
{
    public void OnOrientationChanged(string isLandscapeStr)
    {
        bool isLandscape = isLandscapeStr == "1";
        
        if (isLandscape)
        {
            Debug.Log("Switched to Landscape");
            // UI 레이아웃 변경
            RearrangeUIForLandscape();
        }
        else
        {
            Debug.Log("Switched to Portrait");
            // UI 레이아웃 변경
            RearrangeUIForPortrait();
        }
    }

    private void RearrangeUIForLandscape()
    {
        // 가로 모드 UI 조정
    }

    private void RearrangeUIForPortrait()
    {
        // 세로 모드 UI 조정
    }
}
```

### 7.4 터치 vs 마우스 이벤트

모바일과 데스크톱 모두에서 작동하려면 두 이벤트 타입을 모두 처리해야 합니다.

```javascript
// 터치 가능 여부 확인
var isTouchSupported = function() {
    return (('ontouchstart' in window) ||
            ('onmousedown' in window) && ('ontouchstart' in document.documentElement) ||
            navigator.maxTouchPoints > 0 ||
            navigator.msMaxTouchPoints > 0);
};

if (isTouchSupported()) {
    // 터치 이벤트 처리
    document.addEventListener('touchstart', function(e) {
        console.log("Touch detected");
    });
} else {
    // 마우스 이벤트 처리
    document.addEventListener('mousedown', function(e) {
        console.log("Mouse detected");
    });
}
```

Unity의 Input 시스템은 자동으로 터치와 마우스를 처리하므로, C# 코드에서는 별도의 처리가 필요 없습니다.

### 7.5 iOS 뒤로가기 방지

Safari에서는 제스처(스와이프)로 뒤로가기/앞으로가기를 할 수 있습니다. 게임 중 의도하지 않은 이탈을 방지하려면:

```javascript
// 히스토리에 상태 추가하여 뒤로가기 버튼 비활성화
history.pushState(null, null, location.href);
window.onpopstate = function() {
    history.pushState(null, null, location.href);
};

// 또는 터치 제스처 제한 (CSS)
document.body.style.overscrollBehavior = 'contain';
```

---

## 8. WebGL 빌드 최적화

WebGL 빌드 파일의 크기와 초기화 시간을 최소화하는 방법들입니다.

### 8.1 압축 방식 선택

Unity는 두 가지 압축 알고리즘을 지원합니다:

| 압축 방식 | 파일 크기 | 해제 속도 | 브라우저 지원 | 권장 상황 |
|----------|---------|---------|-------------|---------|
| **Gzip** | 중간 | 빠름 | 모든 브라우저 | 일반적 상황 |
| **Brotli** | 매우 작음 | 중간 | 최신 브라우저 | 느린 네트워크 |

**빌드 설정** (Unity Editor):
```
Build Settings → WebGL → Compression Format
- Disabled: 압축 안 함 (로드 빠름, 파일 크기 큼)
- Gzip: 표준 압축 (권장)
- Brotli: 최적 압축 (모던 브라우저, HTTPS 필수)
```

**서버 설정 (Node.js Express 예)**:
```javascript
const compression = require('compression');
const brotli = require('compression-brotli');

app.use(brotli.compress());  // Brotli
app.use(compression());      // Gzip fallback
```

### 8.2 WebAssembly Strip Level

**설정**: Build Settings → WebGL → Strip Engine Code

| 레벨 | 파일 크기 | 위험도 | 권장 |
|------|---------|--------|------|
| **Disabled** | 크게 | 낮음 | 개발 중 (빌드 빠름) |
| **Minimal** | 중간 | 중간 | 베타 테스트 |
| **Aggressive** | 매우 작음 | 높음 | 릴리즈 (테스트 필수) |

주의: Aggressive 레벨에서는 사용하지 않는 코드가 제거되는데, 리플렉션이나 동적 로딩에서 문제가 발생할 수 있습니다.

### 8.3 Exception Support

**설정**: Build Settings → WebGL → Exception Support

| 모드 | 파일 크기 | 설명 |
|------|---------|------|
| **None** | 가장 작음 | 예외 정보 없음 (프로덕션용) |
| **Explicitly Thrown Only** | 중간 | throw문에서만 예외 스택 추적 |
| **Full** | 가장 큼 | 모든 예외 스택 추적 (개발용) |

개발 중에는 "Full"로 디버깅하고, 릴리즈 빌드에서는 "None"으로 설정하여 크기를 줄입니다.

### 8.4 메모리 크기 설정

**WebGL 초기 메모리**:
```
Build Settings → WebGL → WebGL 2.0 → Initial Memory Size
기본값: 268MB (268435456 bytes)
```

적절한 크기를 설정하면:
- **너무 작으면**: "Out of Memory" 오류 (게임 불가)
- **너무 크면**: 초기 로딩 시간 증가

**권장값**:
- **간단한 게임**: 256MB
- **보통 게임**: 512MB~1GB
- **복잡한 게임**: 1GB 이상

```csharp
// C#에서 메모리 사용량 모니터링
#if UNITY_WEBGL && !UNITY_EDITOR
[DllImport("__Internal")]
private static extern int GetTotalMemory();
#endif

public void CheckMemoryUsage()
{
    #if UNITY_WEBGL && !UNITY_EDITOR
    int totalMem = GetTotalMemory();
    Debug.Log($"Total Memory: {totalMem / (1024 * 1024)} MB");
    #endif
}
```

```javascript
// MyPlugin.jslib
mergeInto(LibraryManager.library, {
  GetTotalMemory: function() {
    return Module.TOTAL_MEMORY || 0;
  }
});
```

### 8.5 Code Stripping (관리되는 코드 제거)

**설정**: Build Settings → WebGL → Managed Stripping Level

| 레벨 | 파일 크기 | 위험도 |
|------|---------|--------|
| **Disabled** | 크게 | 낮음 |
| **Low** | 중간 | 낮음 |
| **Medium** | 작음 | 중간 |
| **High** | 매우 작음 | 높음 |

사용하지 않는 코드와 어셈블리를 제거합니다. 높은 수준에서는 리플렉션이나 대리자(Delegate) 사용 시 문제가 발생할 수 있습니다.

**Link.xml으로 코드 보존**:

특정 어셈블리나 클래스를 제거하지 않도록 지정할 수 있습니다.

```xml
<!-- Assets/link.xml -->
<linker>
    <assembly fullname="Assembly-CSharp">
        <type fullname="MyNamespace.ImportantClass" preserve="all" />
    </assembly>
</linker>
```

---

## 9. 디버깅 가이드

WebGL 빌드는 브라우저에서 실행되므로 네이티브 앱과 다른 디버깅 방법이 필요합니다.

### 9.1 브라우저 개발자 도구 활용

**F12 열기**: 대부분의 브라우저에서 F12를 눌러 개발자 도구 열기

**콘솔(Console) 탭**:
- JavaScript 오류, 경고, 로그 확인
- `unityInstance` 객체 검사
- 직접 JavaScript 명령 실행

**네트워크(Network) 탭**:
- 파일 다운로드 상태 확인
- CORS 오류 진단
- 리소스 로딩 시간 분석

**성능(Performance) 탭**:
- 프레임 레이트, CPU 사용률 측정
- 메모리 사용량 분석

### 9.2 Unity 콘솔 로그 확인

Unity의 `Debug.Log()`는 JavaScript 콘솔에도 출력됩니다.

```csharp
Debug.Log("Game started!");      // 브라우저 콘솔에 출력
Debug.LogWarning("Low memory!");  // 경고 출력
Debug.LogError("Critical error!"); // 에러 출력
```

브라우저 콘솔 출력:
```
[Log] Game started!
[Warning] Low memory!
[Error] Critical error!
```

### 9.3 Development Build 옵션

**Build Settings → Development Build** 체크:
- 더 상세한 오류 메시지 포함
- 예외 스택 추적 활성화
- 파일 크기 증가 (프로덕션에선 체크 해제)

### 9.4 CORS 오류 진단

**오류 메시지**:
```
Access to XMLHttpRequest at 'https://api.example.com' from origin 'https://mygame.com'
has been blocked by CORS policy: No 'Access-Control-Allow-Origin' header...
```

**해결 방법**:

1. **서버에서 CORS 헤더 추가**:
```javascript
// Node.js Express
res.setHeader('Access-Control-Allow-Origin', '*');
res.setHeader('Access-Control-Allow-Methods', 'GET, POST, PUT, DELETE');
res.setHeader('Access-Control-Allow-Headers', 'Content-Type');
```

2. **프록시 서버 사용**:
게임 서버에서 제3자 API로 요청을 중계합니다.

3. **JSONP 또는 Server-Sent Events 사용**:
CORS 제약을 우회하는 방법들입니다.

### 9.5 메모리 부족 오류

**오류 메시지**:
```
Out of memory: Allocation failed
```

**원인**: WebGL 초기 메모리 크기가 부족하거나, 메모리 누수가 발생

**진단 및 해결**:

```csharp
// 메모리 사용량 모니터링
public class MemoryMonitor : MonoBehaviour
{
    void Update()
    {
        long totalMemory = System.GC.GetTotalMemory(false);
        Debug.Log($"Managed Memory: {totalMemory / (1024 * 1024)} MB");
    }
}
```

**해결 방법**:
1. WebGL 초기 메모리 크기 증가 (Build Settings)
2. 사용 안 하는 에셋 언로드 (`Resources.UnloadUnusedAssets()`)
3. 메모리 누수 원인 찾아 수정 (이벤트 리스너 미해제 등)

### 9.6 .jslib 디버깅

JavaScript 함수의 동작을 확인하려면 콘솔 로그를 활용합니다.

```javascript
// MyPlugin.jslib
mergeInto(LibraryManager.library, {
  MyDebugFunction: function(value) {
    console.log("MyDebugFunction called with:", value);
    console.trace();  // 호출 스택 출력
    
    try {
      // 위험한 작업
      var result = someOperation(value);
      console.log("Result:", result);
      return result;
    } catch (error) {
      console.error("Error in MyDebugFunction:", error);
      return -1;
    }
  }
});
```

---

## 결론

이 문서는 Unity WebGL 개발의 핵심 기술을 다루고 있습니다. C# ↔ JavaScript 양방향 통신, WebGL 특화 제약사항, 최적화 기법을 이해하면 안정적이고 효율적인 웹 앱을 개발할 수 있습니다.

**핵심 요점**:
- WebGL은 C#을 WebAssembly로 변환하여 브라우저에서 실행
- DllImport + jslib으로 C# → JS 호출, SendMessage()로 JS → C# 호출
- 멀티스레딩, 파일 IO, 네이티브 플러그인 등 네이티브 기능은 제약이 있음
- WebGLTemplate을 커스터마이징하여 UI와 로딩 경험 제어 가능
- 모바일 대응과 성능 최적화는 초기 설계 단계부터 고려 필요

추가 참고자료:
- [Unity WebGL Documentation](https://docs.unity3d.com/Manual/webgl.html)
- [Emscripten Documentation](https://emscripten.org/)
- [WebGL Specification](https://www.khronos.org/webgl/)
- [MDN Web Docs - WebGL](https://developer.mozilla.org/en-US/docs/Web/API/WebGL_API)
