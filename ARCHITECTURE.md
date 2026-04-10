# Unity WebGL 슬롯게임 프레임워크 — 아키텍처 & 개발 가이드

> **대상 독자**: 개발자 및 비개발자 모두
> **프로젝트**: Dev_Folder_03 (alld/Dev_Folder_03)
> **작성일**: 2026-04-10

---

## 목차

| 챕터 | 내용 |
|------|------|
| [Chapter 1](#chapter-1-프로젝트-개요) | 프로젝트 개요 — 무엇을 만들었는가 |
| [Chapter 2](#chapter-2-webgl-브릿지--js-통신) | WebGL 브릿지 & JS 통신 — 브라우저와 게임의 대화 |
| [Chapter 3](#chapter-3-네트워크-레이어--api-통신) | 네트워크 레이어 & API — 서버와 통신하는 방법 |
| [Chapter 4](#chapter-4-게임-아키텍처--릴-시스템) | 게임 아키텍처 & 릴 시스템 — 슬롯 프레임워크 핵심 |
| [Chapter 5](#chapter-5-uipanelsound-시스템) | UI / 패널 / 사운드 시스템 |
| [Chapter 6](#chapter-6-게임별-모듈-분석--신규-게임-추가-가이드) | 게임별 모듈 분석 & 신규 게임 추가 가이드 |

---

# Chapter 1: 프로젝트 개요

## 프로젝트란?

이 프로젝트는 **Unity로 만든 슬롯게임 웹 프레임워크**입니다. 슬롯머신처럼 릴(회전하는 원통)이 돌아가다 멈추면서 같은 그림이 맞으면 상금을 받는 온라인 게임입니다. 핵심은 **한 번 만들어놓은 공통 뼈대를 여러 슬롯게임에 재사용**할 수 있도록 설계된 프레임워크입니다.

## 왜 이런 프레임워크가 필요한가?

슬롯게임의 공통 흐름:

1. 플레이어가 베팅금 설정
2. "스핀" 버튼 클릭 → 릴 회전
3. 릴이 멈추면 결과 확인
4. 같은 그림이 일렬로 맞으면 상금 획득
5. 보너스 게임(프리스핀 등) 실행

매번 처음부터 만들면 시간·비용이 많이 들므로 **공통 부분은 프레임워크로 제공하고, 게임별 독특한 규칙과 디자인만 추가**하도록 설계했습니다.

## 프로젝트 통계

| 항목 | 내용 |
|------|------|
| C# 소스 파일 | 약 775개 |
| 슬롯 타이틀 | 3종 |
| 개발 환경 | Unity + WebGL |
| 서버 통신 | HTTPS REST API |

## 폴더 구조

```
Assets/
├── Plugins/
│   └── WebGLBridgeLib.jslib         # JS↔Unity 중계 브릿지
├── WebGLTemplates/
│   └── SlotTemplate/                # 웹 브라우저 HTML 템플릿
├── Slot/
│   ├── Default/                     # 공통 프레임워크
│   │   ├── 01. Scenes/              # 씬 템플릿
│   │   └── 02. Scripts/
│   │       └── 0. Share/
│   │           ├── Global/          # 전역 상태 관리
│   │           │   ├── Master_SlotGameBase.cs    # 중앙 제어부 (싱글턴)
│   │           │   ├── EventSystem_Slot.cs       # 이벤트 버스
│   │           │   ├── Global_SlotStatus.cs      # 불변 설정값
│   │           │   ├── Global_SlotVariable.cs    # 런타임 상태
│   │           │   ├── Global_Sound.cs           # 사운드 관리
│   │           │   ├── Global_WebAPI.cs          # HTTP 요청 빌더
│   │           │   └── TRSlot.cs                 # API 엔드포인트 정의
│   │           ├── Graphic/         # UI 및 애니메이션
│   │           ├── Panel/           # 게임 화면 패널
│   │           ├── Logic/           # 공통 로직 + 오브젝트풀
│   │           ├── Network/         # 서버 통신 코어
│   │           ├── Special/         # 특수 메카닉 (MegaWay 등)
│   │           └── Util/            # 유틸리티
│   ├── Slot_FiveBeastsOfMyth/       # 신수 테마 게임 (22개 CS)
│   ├── Slot_HoneyBeeFestival/       # 꿀벌 축제 테마 게임 (23개 CS)
│   └── Slot_ThunderOfOlympus/       # 올림포스 천둥 테마 게임 (19개 CS)
└── Spine Examples/                  # Spine 애니메이션 예시
```

## 핵심 기술 스택

| 분야 | 기술 |
|------|------|
| 게임 엔진 | Unity (C#) |
| 배포 방식 | WebGL (브라우저 직접 실행) |
| UI 시스템 | Unity UGUI (Canvas 기반) |
| 애니메이션 | DOTween + Spine |
| 네트워크 | UnityWebRequest (HTTPS POST) |
| JSON 파싱 | Newtonsoft.Json (JObject/JToken) |
| 설계 패턴 | Event-Driven + Builder + Template Method |

## 3개 게임 타이틀

### 1. Five Beasts of Myth
- **테마**: 동양 신화의 5마리 신수 (청용, 적봉, 황룡, 백호, 현무)
- **메카닉**: MegaWay (릴 높이가 매 스핀마다 랜덤으로 변화)
- **특징**: 와일드 선택, 프로그레시브 잭팟 미니게임

### 2. Honey Bee Festival
- **테마**: 꿀벌과 꽃의 축제
- **메카닉**: 보너스 라운드 진입 → 프리스핀
- **특징**: 특수 심볼 추적 시스템, Spine 피처구매 UI

### 3. Thunder of Olympus
- **테마**: 그리스 신화 (제우스, 올림포스)
- **메카닉**: 텀블(Cascade) — 당첨 심볼 제거 후 새 심볼 낙하
- **특징**: 배율 심볼, 연쇄 당첨 배율 누적

---

# Chapter 2: WebGL 브릿지 & JS 통신

## WebGL이란? (비개발자 설명)

**WebGL = 웹 브라우저에서 게임을 실행하는 기술**

일반 게임은 설치가 필요하지만, 이 슬롯게임은 **웹 링크 하나로 바로 실행**됩니다. Unity 게임을 WebGL 형식으로 변환했기 때문입니다. WebGL은 브라우저에서 고품질 2D/3D 그래픽을 그릴 수 있게 해주는 표준 기술입니다.

## 왜 "브릿지"가 필요한가?

Unity(C#)는 게임 로직을 담당하고, JavaScript(JS)는 웹 브라우저를 제어합니다. 이 둘은 서로 다른 언어라 직접 대화할 수 없습니다. **브릿지는 이 둘을 연결하는 번역가 역할**을 합니다.

```
Unity(C#) ←→ [WebGL 브릿지] ←→ JavaScript(웹 브라우저)
```

## 브릿지 파일 구조

```
Assets/
├── Plugins/
│   └── WebGLBridgeLib.jslib       # JS 중계층 (mergeInto 방식)
└── Slot/Default/02. Scripts/
    ├── WebGLBridge.cs             # C# 인터페이스
    └── ReplayData.cs              # 리플레이 URL 파싱
```

**WebGLTemplates/SlotTemplate/**
```
index.html        # 게임 캔버스 컨테이너
gameProc.js       # 이벤트 리스너 및 실제 JS 기능
```

## 양방향 통신 흐름

```
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
[C# → JS] Unity가 브라우저를 제어할 때
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

WebGLBridge.cs 메서드 호출
  → [DllImport("__Internal")] extern 함수
       → WebGLBridgeLib.jslib (중계)
            → gameProc.js 전역 함수 실행


━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
[JS → C#] 브라우저가 게임에 알릴 때
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

gameProc.js 이벤트 핸들러 감지
  → unityInstance.SendMessage('WebGLBridge', '메서드명', 파라미터)
       → WebGLBridge.cs public void 메서드 실행


━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
[특수: jslib 자체 역호출]
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

registerVisibilityChangeEvent() 내부에서
  document.addEventListener('visibilitychange', ...)
    → SendMessage('WebGLBridge', 'OnVisibilityChange', state)
```

## C# extern 함수 전체 목록

| 함수명 | 반환값 | 역할 |
|--------|--------|------|
| `gameStart()` | void | 풀스크린 시작, playingCheck=true |
| `gameEnd()` | void | 풀스크린 해제, playingCheck=false |
| `isMobileDevice()` | bool | UserAgent 기반 모바일 판별 |
| `startLoading()` | void | 로딩바 숨김 (게임 로드 완료 신호) |
| `sendLocalMessage(string)` | void | 로컬 메시지 전송 |
| `checkInterentConnection()` | bool | `navigator.onLine` 확인 |
| `openGamePage(string, string)` | void | 다른 게임 탭 열기 |
| `getUrlParams()` | void | URL 파라미터 파싱 후 C# 역호출 |
| `copyLink(string)` | void | 클립보드 복사 |

## JS → C# public 메서드 목록

| 메서드명 | 파라미터 | 역할 |
|---------|---------|------|
| `InputSpacebar()` | 없음 | 스페이스바 → 스핀 이벤트 발행 |
| `UpdateOrientation(int)` | 0=가로, 1=세로 | 화면 방향 변경 처리 |
| `OnEnablePage()` | 없음 | 탭 포커스 → 사운드 재개 |
| `OnDisablePage()` | 없음 | 탭 블러 → 사운드 정지 |
| `OnVisibilityChange(string)` | "visible"/"hidden" | 탭 숨김 상태 변경 |
| `ReplayStart(string)` | 리플레이 URL | 이전 게임 재생 모드 |
| `LoadSceneFromUrl(string)` | URL | URL 기반 씬 로드 |

## 실제 코드 예시

### C# extern 선언 및 사용

```csharp
// WebGLBridge.cs
public class WebGLBridge : MonoBehaviour
{
    public static WebGLBridge instance { get; private set; }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // 씬 전환 후에도 유지
        }
        else Destroy(gameObject);
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    // WebGL 빌드에서만 컴파일되는 extern 선언
    [DllImport("__Internal")] private static extern void gameStart();
    [DllImport("__Internal")] private static extern void gameEnd();
    [DllImport("__Internal")] private static extern bool isMobileDevice();
    [DllImport("__Internal")] private static extern void copyLink(string text);
    [DllImport("__Internal")] private static extern void getUrlParams();
    [DllImport("__Internal")] private static extern bool checkInterentConnection();
    [DllImport("__Internal")] private static extern void openGamePage(string url, string info);
    [DllImport("__Internal")] private static extern void registerVisibilityChangeEvent();
#endif

    // 게임 시작 시 브라우저 상태 세팅
    public void CallGameStart()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        gameStart();
        registerVisibilityChangeEvent();
#endif
    }

    // JS가 SendMessage로 호출하는 메서드
    public void InputSpacebar()
    {
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnClickSpinBtn);
    }

    public void OnEnablePage()
    {
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Web_EnablePage);
    }

    public void OnDisablePage()
    {
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.Web_DisablePage);
    }

    public void UpdateOrientation(int value)
    {
        Master_Orientate.UpdateOrientation(value == 0); // 0=가로
    }
}
```

### jslib 구현 예시

```javascript
// WebGLBridgeLib.jslib
mergeInto(LibraryManager.library, {

    // C#의 extern void gameStart() 구현체
    gameStart: function () {
        gameStart(); // gameProc.js의 함수 호출
    },

    // 문자열 파라미터는 UTF8ToString 변환 필수
    copyLink: function (text) {
        copyLink(UTF8ToString(text));
    },

    // JS→C# 역호출이 있는 유일한 함수
    registerVisibilityChangeEvent: function () {
        document.addEventListener("visibilitychange", function () {
            // SendMessage(게임오브젝트명, C#메서드명, 파라미터)
            SendMessage("WebGLBridge", "OnVisibilityChange", document.visibilityState);
        });
    },
});
```

### gameProc.js 이벤트 리스너

```javascript
// gameProc.js

// 1. 스페이스바 → 스핀
document.addEventListener('keydown', function(e) {
    if (e.code === 'Space') {
        unityInstance.SendMessage('WebGLBridge', 'InputSpacebar');
    }
});

// 2. 탭 포커스/블러 → 사운드 처리
window.addEventListener('focus', function() {
    unityInstance.SendMessage('WebGLBridge', 'OnEnablePage');
});
window.addEventListener('blur', function() {
    unityInstance.SendMessage('WebGLBridge', 'OnDisablePage');
});

// 3. 화면 방향 변경
window.addEventListener('resize', function() {
    var isLandscape = window.innerWidth > window.innerHeight;
    unityInstance.SendMessage('WebGLBridge', 'UpdateOrientation', isLandscape ? 0 : 1);
});

// 4. 뒤로가기 방지
history.pushState(null, null, location.href);
window.onpopstate = function() { history.go(1); };

// 5. iOS 풀스크린 차단
function isiOS() {
    return /iPad|iPhone|iPod/.test(navigator.userAgent);
}
function requestFullscreen(element) {
    if (!isiOS() && element.requestFullscreen) {
        element.requestFullscreen();
    }
}
```

## WebGLTemplate 구조 및 커스터마이징

### 사용 중인 템플릿: SlotTemplate

```
Assets/WebGLTemplates/SlotTemplate/
├── index.html          # 게임 캔버스 HTML (960x600 → 모바일 반응형)
├── gameProc.js         # 이벤트 리스너 + 브릿지 함수 실제 구현
└── [기타 리소스]
```

**index.html 핵심 구조:**
```html
<!-- Unity WebGL 인스턴스 생성 -->
<script>
createUnityInstance(canvas, {
    dataUrl: "Build/{{{ DATA_FILENAME }}}",
    frameworkUrl: "Build/{{{ FRAMEWORK_FILENAME }}}",
    codeUrl: "Build/{{{ CODE_FILENAME }}}",
    streamingAssetsUrl: "StreamingAssets",
}, (progress) => {
    // 로딩 진행률 표시 (0~1)
    progressBar.style.width = (100 * progress) + "%";
}).then((instance) => {
    unityInstance = instance;
    // 게임 로드 완료 → gameProc.js에 전달
});
</script>
```

### 새 브릿지 함수 추가 방법 (3단계)

**Step 1: C# extern 선언 (WebGLBridge.cs)**
```csharp
[DllImport("__Internal")]
private static extern void myNewFunction(string param);

public void CallMyNewFunction(string param)
{
#if UNITY_WEBGL && !UNITY_EDITOR
    myNewFunction(param);
#endif
}
```

**Step 2: jslib 중계 함수 추가 (WebGLBridgeLib.jslib)**
```javascript
myNewFunction: function (param) {
    myNewFunction(UTF8ToString(param)); // 문자열 변환 필수
},
```

**Step 3: gameProc.js 실제 구현**
```javascript
function myNewFunction(param) {
    // 실제 브라우저 동작 구현
    console.log("Called with:", param);
    // 필요 시 Unity에 역호출
    // unityInstance.SendMessage('WebGLBridge', 'OnMyFunctionDone', result);
}
```

## WebGL 빌드 주의사항

| 항목 | 주의 |
|------|------|
| 조건부 컴파일 | `#if UNITY_WEBGL && !UNITY_EDITOR` 반드시 감싸기 |
| 문자열 변환 | jslib에서 string 파라미터는 `UTF8ToString()` 필수 |
| Ping 불가 | WebGL에서 `System.Net.NetworkInformation.Ping` 사용 불가 |
| 스레딩 제한 | WebGL은 단일 스레드. `Thread` 클래스 사용 불가 |
| 파일 접근 | `File.IO` 직접 접근 불가 → `PlayerPrefs` 또는 서버 사용 |
| iOS 제한 | 풀스크린 API 지원 안 됨, 오디오 자동재생 차단 |
# Chapter 3: 네트워크 레이어 & API 통신

## 개요

Unity 슬롯게임은 게임 로직과 결과를 **서버와 실시간으로 동기화**하여 공정한 게임을 보장합니다. 이 장에서는 게임이 서버와 어떻게 통신하는지, 어떤 구조로 요청을 보내고 응답을 처리하는지 자세히 설명합니다.

---

## 비개발자를 위한 설명

### 게임이 서버와 대화하는 방식

상점에서 물건을 사는 상황으로 생각해봅시다.

1. **손님(게임)**이 상점원(서버)에게 "이 물건 하나 주세요"라고 말합니다 (요청)
2. 상점원은 "알겠습니다" 하고 물건을 챙겨서 돌려줍니다 (응답)
3. 손님은 받은 물건을 확인합니다

게임도 마찬가지입니다:
- **플레이어가 스핀 버튼을 누르면** → 게임이 서버에 "스핀 결과를 계산해주세요"라고 요청
- **서버가 계산을 완료하면** → "당신의 결과는 이렇습니다"라고 응답
- **게임이 응답을 받으면** → 화면에 결과를 표시하고 상금 지급

이 과정을 **통신(Communication)** 또는 **API 호출**이라고 부릅니다.

### 왜 서버와 통신할까?

슬롯머신은 단순히 게임이 아니라 **돈이 오가는 금융 거래**입니다. 다음 이유로 반드시 서버에서 결과를 계산해야 합니다:

- **공정성 보장**: 게임 프로그램 코드를 조작해서 항상 이기는 것이 불가능하도록 보호
- **부정행위 방지**: 누군가 게임을 해킹해도 수익금을 못 가져가도록 서버가 최종 검증
- **플레이어 자산 관리**: 실제 돈(게임머니, 상금)은 서버 데이터베이스(DB)에만 저장

---

## 통신 흐름도 (텍스트 기반)

```
┌─────────────────────────────────────────────────────────────┐
│ 슬롯게임 (클라이언트)                 서버 (mag_server)        │
└─────────────────────────────────────────────────────────────┘

1. 스핀 시작
   플레이어가 스핀 버튼 클릭
   ↓
   TRSlot.Bet() 호출
   ↓
   Global_WebAPI 객체 생성 (요청 데이터 작성)
   ├─ POST 메서드 선택
   ├─ 엔드포인트: /SlotBet/Bet
   └─ 필드 추가: 플레이어ID, 베팅액 등
   ↓
   TR.Send() → 네트워크 큐에 추가
   ↓
   Global_NetworkHelper 큐에서 처리
   ┌────────────────────────────────────────────────────────┐
   │ ★ NETWORK REQUEST (10초 타임아웃)                        │
   │ POST https://mag_server.lnpgames.com/SlotBet/Bet        │
   │ Body: useridx=123&bpl=10&payvalue=1000&...              │
   └────────────────────────────────────────────────────────┘
   ↓                                              ↓
   응답 대기                         서버: 결과 계산, 상금 검증,
   (10초 내에 수신)                    플레이어 잔금 업데이트
   ↓                                   ↓
   ★ NETWORK RESPONSE
   HTTP 200 OK
   {
     "errorcode": 0,           ← 0이면 성공, 그 외는 에러
     "events": [...]           ← 게임 이벤트 목록
   }
   ↓
   JSON 파싱 (데이터 추출)
   ↓
   onSuccess() 콜백 실행
   ├─ 상금 화면에 표시
   ├─ 애니메이션 재생
   └─ 플레이어 잔금 업데이트
   ↓
2. 스핀 완료

★ 연결 실패 시:
   └─ 재시도 팝업 표시 (최대 3회)
      └─ 3회 초과하면 게임 초기화면으로 강제 이동
```

---

## 클래스 구조 및 역할

### 1. Global_WebAPI (요청 빌더)

**역할**: HTTP 요청을 구성하는 객체. **Builder 패턴**을 사용하여 요청 데이터를 단계적으로 추가합니다.

**파일**: `.agents/Dev_Folder_03/Assets/Slot/Default/02. Scripts/0. Share/Global/Global_WebAPI.cs`

#### 주요 메서드

```csharp
// 1. 객체 생성 및 URL 설정
Global_WebAPI webApi = new Global_WebAPI("https://mag_server.lnpgames.com/SlotBet/Bet");

// 2. 필드 추가 (메서드 체이닝)
webApi
    .AddField("useridx", 123)              // 플레이어 ID (정수)
    .AddField("slotnum", 5)                // 슬롯 번호 (정수)
    .AddField("bpl", 10)                   // 베팅액 (정수)
    .AddField("payvalue", 1000)            // 페이 라인 (정수)
    .AddField("userbalance", "50000")      // 현재 잔금 (문자열)
    .SendPostWebRequest();                 // POST 메서드 설정

// 3. UnityWebRequest 생성 (실제 전송은 TR이 담당)
UnityWebRequest request = webApi.WebRequest();
```

#### AddField() 오버로드

| 메서드 | 파라미터 | 용도 |
|-------|---------|------|
| `AddField(string, int)` | 필드명, 정수값 | 정수형 데이터 (ID, 금액 등) |
| `AddField(string, string)` | 필드명, 문자열값 | 문자열 데이터 (토큰, 선택지 등) |
| `AddField(string, List<int>)` | 필드명, 정수 배열 | 배열 데이터 (여러 ID 등) |

#### 재시도 기능

```csharp
// SetRetry(): 네트워크 오류 시 자동으로 retry=1 파라미터 추가
webApi.SetRetry();           // retry 카운트 증가 (최대 3회)
webApi.RetryCount            // 현재 재시도 횟수

// SetSuccessful(): 요청 성공 후 재시도 상태 초기화
webApi.SetSuccessful();      // retry 카운트 = 0, _isRetry = false
```

**설계 주의**: `SetRetry()`가 여러 번 호출되면 `retry` 필드가 중복 추가될 수 있습니다. 현재 코드는 첫 호출 시에만 `AddField("retry", 1)` 실행하여 중복을 방지합니다.

---

### 2. TR (네트워크 핵심)

**역할**: 게임의 모든 네트워크 요청을 관리합니다. 정적(static) 클래스로 구현되어 게임 어디서든 접근 가능합니다.

**파일**: `.agents/Dev_Folder_03/Assets/Slot/Default/02. Scripts/0. Share/Network/TR.cs`

#### 핵심 메서드

**TR.Send(IEnumerator func)**
- 네트워크 요청을 **큐(Queue)** 에 추가하여 순서대로 처리
- 동시에 여러 요청을 보내지 않도록 직렬화(한 번에 1개씩)

```csharp
// 사용 예
IEnumerator myRequest = TRSlot.Bet(
    playerId: 123,
    slotnum: 5,
    userToken: "abc123xyz",
    bpl: 10,
    payvalue: 1000,
    antebet: false,
    cb: OnBetSuccess
);
TR.Send(myRequest);  // 큐에 추가
```

**TR.RequestRoutine(Global_WebAPI webApi, OnResponseSuccess onSuccess, OnResponseError onError)**
- 실제 HTTP 요청을 실행하는 코루틴
- UnityWebRequest로 서버에 POST/GET 전송
- **타임아웃**: 10초 (10초 내에 응답 없으면 실패)
- **응답 처리**: JSON 파싱 → 에러 체크 → 콜백 실행

```csharp
// 내부 동작
yield return request.SendWebRequest();          // 서버 요청 전송, 응답 대기

if (request.result != UnityWebRequest.Result.Success) {
    // 네트워크 오류 처리 (연결 실패, 타임아웃 등)
    webApi.SetRetry();
    if (webApi.RetryCount > 3) {
        // 3회 이상 실패 → 게임 초기화면으로 강제 이동
        yield return NetworkPopup.ShowPopup(value => rv = value, webApi.RetryCount);
    }
} else {
    // 성공: JSON 파싱
    JObject data = JObject.Parse(request.downloadHandler.text);
    int errorcode = data.Value<int>("errorcode");
    JToken events = data["events"];
    
    // 콜백 실행
    if (errorcode == 0) {
        onSuccess?.Invoke(data);           // 성공 콜백
    } else {
        onError?.Invoke((eErrorSymbol)errorcode);  // 에러 콜백
    }
}
```

#### TR 이벤트 시스템

서버로부터 받은 `events` 배열을 자동으로 처리합니다. 각 이벤트는 게임 내 다른 시스템으로 디스패치(전달)됩니다.

```csharp
// 이벤트 등록 (게임 시작 시)
TR.Global_TREventSystem.RegisterTREvent(
    eTREvent.ShowNoticePopup,              // 어떤 이벤트인가?
    (JToken data) => {                     // 이벤트 발생 시 실행할 함수
        // 공지 팝업 표시
    }
);

// 이벤트 자동 호출
// (TR.RequestRoutine() 내에서 자동으로 모든 이벤트를 순회하여 호출)
foreach (TREvents trEvent in events) {
    Global_TREventSystem.CallTREvent(trEvent.eventcode, trEvent.result);
}
```

**등록 가능한 이벤트 타입** (`eTREvent` enum):

| 이벤트 | 설명 |
|-------|------|
| `ShowNoticePopup` | 공지 팝업 표시 |
| `ShowNoticeDetailPopup` | 공지 상세 팝업 표시 |
| `ShowProfilePopup` | 플레이어 프로필 팝업 표시 |
| `CloseAvatarEditPopup` | 아바타 수정 팝업 닫음 |
| `CloseNickEditPopup` | 닉네임 수정 팝업 닫음 |
| `ShowInboxGiftTab` | 인박스 - 선물함 탭 열기 |
| `ShowInboxTicketTab` | 인박스 - 티켓박스 탭 열기 |
| `ShowInboxCardTab` | 인박스 - 카드덱 탭 열기 |
| `ShowInboxNoticeTab` | 인박스 - 알림 탭 열기 |
| `ShowShopGemTab` | 상점 - 보석 탭 열기 |
| `ShowShopCardTab` | 상점 - 카드 탭 열기 |

---

### 3. TRSlot (API 엔드포인트 래퍼)

**역할**: 게임의 모든 API 요청을 **정의된 메서드로 제공**합니다. 각 메서드는 엔드포인트, 파라미터, 콜백을 한 곳에서 관리합니다.

**파일**: `.agents/Dev_Folder_03/Assets/Slot/Default/02. Scripts/0. Share/Global/TRSlot.cs`

#### 서버 주소

```csharp
// 본서버 (심의용)
// private static string serverDomain = "http://lnp.lnpgames.com:50750/";

// 개발서버 (테스트용)
private static string serverDomain = "https://mag_server.lnpgames.com/";
```

#### 주요 API 메서드

**TRSlot.Init()**
```csharp
public static IEnumerator Init(int idx, int slotnum, string userToken, OnResponseSuccess cb) {
    Global_WebAPI request = new Global_WebAPI(serverDomain + "SlotBet/init")
        .AddField("useridx", idx)
        .AddField("slotnum", slotnum)
        .SendPostWebRequest();
    
    yield return TR.RequestRoutine(request, cb);
}
```
- **용도**: 게임 시작 시 플레이어 정보 및 초기 게임 데이터 로드
- **파라미터**:
  - `idx`: 플레이어 고유 ID
  - `slotnum`: 슬롯 머신 번호
  - `userToken`: 플레이어 인증 토큰
  - `cb`: 성공 시 실행할 콜백 함수
- **응답**: 초기 자금, 슬롯 설정 등

**TRSlot.Bet() - 일반 스핀**
```csharp
public static IEnumerator Bet(int idx, int slotnum, string userToken, int bpl, 
                              int payvalue, bool antebet, OnResponseSuccess cb) {
    Global_WebAPI request = new Global_WebAPI(serverDomain + "SlotBet/Bet")
        .AddField("useridx", idx)
        .AddField("slotnum", slotnum)
        .AddField("bpl", bpl)
        .AddField("payvalue", payvalue)
        .AddField("antebet", antebet ? 1 : 0)
        .AddField("userbalance", Master_SlotGameBase.instance.player.m_PlayerData.GameMoney.ToString())
        .SendPostWebRequest();
    
    yield return TR.RequestRoutine(request, cb);
}
```
- **용도**: 일반 스핀 (일반 게임 모드)
- **파라미터**:
  - `bpl`: 라인당 베팅액
  - `payvalue`: 활성화된 페이 라인 수
  - `antebet`: 추가 베팅 여부 (true: 추가 베팅 O, false: 추가 베팅 X)
- **응답**: 스핀 결과, 상금, 게임 상태

**TRSlot.FeatureBet() - 피처 구매**
```csharp
public static IEnumerator FeatureBet(int idx, int slotnum, string userToken, int bpl,
                                     int payvalue, int itemid, long buycredit, OnResponseSuccess cb) {
    Global_WebAPI request = new Global_WebAPI(serverDomain + "SlotBet/Bet")
        .AddField("useridx", idx)
        .AddField("slotnum", slotnum)
        .AddField("bpl", bpl)
        .AddField("payvalue", payvalue)
        .AddField("buyfree", "1")                    // ★ 피처 구매 플래그
        .AddField("itemid", itemid)
        .AddField("buycredit", buycredit.ToString())
        .AddField("userbalance", Master_SlotGameBase.instance.player.m_PlayerData.GameMoney.ToString())
        .SendPostWebRequest();
    
    yield return TR.RequestRoutine(request, cb);
}
```
- **용도**: 프리스핀(무료 스핀) 피처를 게임머니로 구매
- **파라미터**:
  - `buyfree`: "1" (피처 구매 표시)
  - `itemid`: 구매할 아이템 ID (피처 타입)
  - `buycredit`: 구매 비용
- **응답**: 구매 성공 여부, 남은 자금, 프리스핀 획득

**TRSlot.FeatureBonusBet() - 보너스 구매**
```csharp
public static IEnumerator FeatureBonusBet(int idx, int slotnum, string userToken, int bpl,
                                          int payvalue, int itemid, long buycredit, OnResponseSuccess cb) {
    Global_WebAPI request = new Global_WebAPI(serverDomain + "SlotBet/Bet")
        .AddField("useridx", idx)
        .AddField("slotnum", slotnum)
        .AddField("bpl", bpl)
        .AddField("payvalue", payvalue)
        .AddField("buybonus", "2")                   // ★ 보너스 구매 플래그
        .AddField("itemid", itemid)
        .AddField("buycredit", buycredit.ToString())
        .AddField("userbalance", Master_SlotGameBase.instance.player.m_PlayerData.GameMoney.ToString())
        .SendPostWebRequest();
    
    yield return TR.RequestRoutine(request, cb);
}
```
- **용도**: 보너스 게임을 게임머니로 구매
- **파라미터**:
  - `buybonus`: "2" (보너스 구매 표시)
  - `itemid`: 구매할 보너스 타입
  - `buycredit`: 구매 비용

**TRSlot.Select() - 보너스 선택**
```csharp
public static IEnumerator Select(int idx, int slotnum, string userToken, int bpl,
                                 int payvalue, int select, OnResponseSuccess cb) {
    Global_WebAPI request = new Global_WebAPI(serverDomain + "SlotBet/Select")
        .AddField("useridx", idx)
        .AddField("slotnum", slotnum)
        .AddField("bpl", bpl)
        .AddField("payvalue", payvalue)
        .AddField("select", select)                  // ★ 플레이어의 선택지 (보너스 게임 중)
        .SendPostWebRequest();
    
    yield return TR.RequestRoutine(request, cb);
}
```
- **용도**: 보너스 게임 중 플레이어가 선택하는 상황 처리 (예: 3개 상자 중 선택)
- **파라미터**:
  - `select`: 선택한 옵션 번호 (0, 1, 2 등)
- **응답**: 선택 결과, 추가 상금, 게임 진행

**TRSlot.End()**
```csharp
public static IEnumerator End(int idx, int slotnum, string userToken, OnResponseSuccess cb) {
    Global_WebAPI request = new Global_WebAPI(serverDomain + "SlotBet/End")
        .AddField("useridx", idx)
        .AddField("slotnum", slotnum)
        .SendPostWebRequest();
    
    yield return TR.RequestRoutine(request, cb);
}
```
- **용도**: 게임 세션 종료 (게임 종료 버튼 클릭 시)
- **응답**: 최종 자금, 세션 통계

**TRSlot.History() / HistoryDetail()**
```csharp
public static IEnumerator History(int idx, int slotnum, string userToken, OnResponseSuccess cb) {
    // 최근 게임 기록 목록 조회
}

public static IEnumerator HistoryDetail(int idx, int slotnum, string userToken, 
                                        string roundId, OnResponseSuccess cb) {
    // 특정 라운드의 상세 기록 조회
    .AddField("roundId", roundId)  // 확인할 게임 라운드 ID
}
```
- **용도**: 게임 히스토리(과거 플레이 기록) 조회
- **응답**: 게임 결과, 베팅액, 상금 등

---

### 4. Global_NetworkHelper (큐 실행기)

**역할**: 여러 API 요청들을 **순서대로 처리**합니다. 동시에 여러 요청을 보내는 것을 방지하여 네트워크 안정성을 보장합니다.

**파일**: `.agents/Dev_Folder_03/Assets/Slot/Default/02. Scripts/0. Share/Logic/Global_NetworkHelper.cs`

#### 동작 원리 (큐 처리)

```
┌─────────────┐
│  요청 1      │  ← PlayTR()이 여기 실행 중
└──────┬──────┘
       ↓
┌─────────────┐
│  요청 2      │  ← 큐에서 대기
└──────┬──────┘
       ↓
┌─────────────┐
│  요청 3      │  ← 큐에서 대기
└──────┬──────┘
       ↓
    (비어있음)

// 요청 1 완료 → PlayTR() 재귀 호출 → 요청 2 처리 시작
// 요청 2 완료 → PlayTR() 재귀 호출 → 요청 3 처리 시작
// 요청 3 완료 → PlayTR() 재귀 호출 → 큐 비어있으므로 대기
```

#### 주요 메서드

**AddTR(TRForm form)**
```csharp
public void AddTR(TRForm form) {
    _trQueue.Enqueue(form);    // 큐에 추가
    PlayTR();                  // 처리 시작
}
```

**PlayTR() - 큐 처리 메서드**
```csharp
private void PlayTR() {
    if (null != _playRoutine) {
        return;  // 이미 처리 중이면 대기
    }
    
    if (null == _peekTRform) {
        if (_trQueue.Count <= 0) {
            return;  // 큐가 비어있으면 종료
        }
        _peekTRform = _trQueue.Dequeue();  // 다음 요청 가져오기
    }
    
    _playRoutine = StartCoroutine(TRPlayRoutine(_peekTRform));
}
```

**TRPlayRoutine(TRForm trForm)**
```csharp
private IEnumerator TRPlayRoutine(TRForm trForm) {
    yield return trForm._trRoutine;  // 요청 실행 대기
    
    EndPlayRoutine();                // 완료 처리
}

private void EndPlayRoutine() {
    ClearRoutine();  // 코루틴 정리
    ClearForm();     // 현재 요청 제거
    PlayTR();        // 다음 요청 처리 (재귀)
}
```

---

## API 엔드포인트 상세 참조

### 요청 기본 정보

| 항목 | 값 |
|-----|---|
| **기본 URL** | `https://mag_server.lnpgames.com/` |
| **프로토콜** | HTTPS (보안 암호화) |
| **요청 방식** | POST |
| **Content-Type** | `application/x-www-form-urlencoded` (WWWForm) |
| **타임아웃** | 10초 |
| **재시도** | 최대 3회 (자동) |

### 응답 공통 구조

모든 API 응답은 다음 JSON 형식입니다:

```json
{
  "errorcode": 0,
  "events": [
    {
      "eventcode": 1,
      "result": { ... }
    }
  ]
}
```

| 필드 | 타입 | 설명 |
|-----|-----|------|
| `errorcode` | int | 0 = 성공, 기타 = 에러 코드 |
| `events` | array | 서버에서 보낸 이벤트 목록 (게임 UI 업데이트 등) |

### 에러 코드

```csharp
public enum eErrorSymbol {
    SUCCESS = 0,           // 성공
    JSONPARSEERROR = -1,   // JSON 파싱 실패 (서버 응답이 올바른 JSON이 아님)
    UNKNOWN = -2           // 알 수 없는 에러
}
```

---

## API 엔드포인트 전체 가이드

### 1. Init (게임 초기화)

게임 시작 시 호출하여 플레이어 정보와 초기 게임 상태를 로드합니다.

| 항목 | 값 |
|-----|---|
| **엔드포인트** | `/SlotBet/init` |
| **메서드** | POST |
| **호출 시점** | 게임 로딩 완료 후, 플레이 가능 상태 진입 전 |

**요청 파라미터**

| 파라미터 | 타입 | 필수 | 설명 |
|---------|------|------|------|
| `useridx` | int | O | 플레이어 고유 ID |
| `slotnum` | int | O | 슬롯 머신 번호 (어떤 게임인가) |

**요청 예시**
```
POST /SlotBet/init HTTP/1.1
Host: mag_server.lnpgames.com
Content-Type: application/x-www-form-urlencoded

useridx=12345&slotnum=5
```

**응답 예시**
```json
{
  "errorcode": 0,
  "result": {
    "balance": 50000,          // 플레이어 현재 자금
    "roundId": "r123456789",   // 현재 라운드 ID
    "slotConfig": { ... }      // 슬롯 설정 (페이라인, 기호 등)
  },
  "events": []
}
```

---

### 2. Bet (일반 스핀)

플레이어가 스핀 버튼을 누를 때 호출합니다. 서버에서 결과를 계산하고 상금을 지급합니다.

| 항목 | 값 |
|-----|---|
| **엔드포인트** | `/SlotBet/Bet` |
| **메서드** | POST |
| **호출 시점** | 플레이어가 스핀 버튼 클릭 시 |
| **특징** | 실제 상금 지급이 일어나는 **가장 중요한 API** |

**요청 파라미터**

| 파라미터 | 타입 | 필수 | 설명 |
|---------|------|------|------|
| `useridx` | int | O | 플레이어 ID |
| `slotnum` | int | O | 슬롯 머신 번호 |
| `bpl` | int | O | **Bet Per Line**: 한 줄당 베팅액 (예: 10 = 10게임머니/줄) |
| `payvalue` | int | O | **활성화된 페이 라인 수** (예: 20 = 20줄 전부 활성화) |
| `antebet` | int | O | 추가 베팅 여부 (0 = 없음, 1 = 있음) |
| `userbalance` | string | O | 요청 시점의 플레이어 잔금 (검증용) |
| `retry` | int | (자동) | 재시도 횟수 (네트워크 오류 시 자동 추가) |

**요청 예시**
```
POST /SlotBet/Bet HTTP/1.1
Host: mag_server.lnpgames.com
Content-Type: application/x-www-form-urlencoded

useridx=12345&slotnum=5&bpl=10&payvalue=20&antebet=0&userbalance=50000
```

**응답 예시**
```json
{
  "errorcode": 0,
  "result": {
    "roundId": "r123456790",
    "symbols": [1, 2, 3, 2, 1],    // 릴(바퀴)에 나온 기호들
    "winAmount": 500,               // 상금액
    "newBalance": 50500,            // 상금 지급 후 새로운 잔금
    "gameState": "normal"           // 게임 상태 (normal, freespin, bonus 등)
  },
  "events": [
    {
      "eventcode": 10,
      "result": { "message": "대박!" }
    }
  ]
}
```

**중요**: `bpl × payvalue = 총 베팅액`
- 예: `bpl=10, payvalue=20` → 한 스핀에 **200 게임머니** 차감

---

### 3. FeatureBet (피처 구매)

플레이어가 프리스핀(무료 스핀) 피처를 게임머니로 구매할 때 호출합니다.

| 항목 | 값 |
|-----|---|
| **엔드포인트** | `/SlotBet/Bet` (Bet과 동일) |
| **메서드** | POST |
| **호출 시점** | 플레이어가 "프리스핀 구매" 버튼 클릭 시 |
| **특징** | `buyfree=1` 파라미터로 일반 스핀과 구별 |

**요청 파라미터**

| 파라미터 | 타입 | 필수 | 설명 |
|---------|------|------|------|
| `useridx` | int | O | 플레이어 ID |
| `slotnum` | int | O | 슬롯 머신 번호 |
| `bpl` | int | O | 베팅액 |
| `payvalue` | int | O | 페이 라인 수 |
| `buyfree` | string | O | **"1"** (피처 구매 표시, 반드시 문자열 "1") |
| `itemid` | int | O | **구매할 아이템 ID** (피처 타입: 5스핀, 10스핀 등) |
| `buycredit` | string | O | **구매 비용** (예: "1000" = 1000 게임머니) |
| `userbalance` | string | O | 요청 시점의 플레이어 잔금 |

**요청 예시**
```
POST /SlotBet/Bet HTTP/1.1
Host: mag_server.lnpgames.com
Content-Type: application/x-www-form-urlencoded

useridx=12345&slotnum=5&bpl=10&payvalue=20&buyfree=1&itemid=3&buycredit=1000&userbalance=50000
```

**응답 예시**
```json
{
  "errorcode": 0,
  "result": {
    "purchaseSuccess": true,
    "freeSpinsAwarded": 5,         // 획득한 무료 스핀 수
    "newBalance": 49000,           // 구매 비용 차감 후 잔금
    "gameState": "freespin"        // 프리스핀 모드로 전환
  },
  "events": []
}
```

---

### 4. FeatureBonusBet (보너스 구매)

플레이어가 보너스 게임을 게임머니로 구매할 때 호출합니다.

| 항목 | 값 |
|-----|---|
| **엔드포인트** | `/SlotBet/Bet` (Bet과 동일) |
| **메서드** | POST |
| **호출 시점** | 플레이어가 "보너스 구매" 버튼 클릭 시 |
| **특징** | `buybonus=2` 파라미터로 일반 스핀과 구별 |

**요청 파라미터**

| 파라미터 | 타입 | 필수 | 설명 |
|---------|------|------|------|
| `useridx` | int | O | 플레이어 ID |
| `slotnum` | int | O | 슬롯 머신 번호 |
| `bpl` | int | O | 베팅액 |
| `payvalue` | int | O | 페이 라인 수 |
| `buybonus` | string | O | **"2"** (보너스 구매 표시, 반드시 문자열 "2") |
| `itemid` | int | O | **구매할 보너스 타입 ID** |
| `buycredit` | string | O | **구매 비용** |
| `userbalance` | string | O | 요청 시점의 플레이어 잔금 |

**요청 예시**
```
POST /SlotBet/Bet HTTP/1.1
Host: mag_server.lnpgames.com
Content-Type: application/x-www-form-urlencoded

useridx=12345&slotnum=5&bpl=10&payvalue=20&buybonus=2&itemid=1&buycredit=5000&userbalance=50000
```

**응답 예시**
```json
{
  "errorcode": 0,
  "result": {
    "purchaseSuccess": true,
    "bonusStarted": true,          // 보너스 게임 시작 여부
    "newBalance": 45000,           // 구매 비용 차감 후 잔금
    "gameState": "bonus",          // 보너스 게임 모드로 전환
    "bonusInfo": {
      "choices": [1, 2, 3],        // 선택 가능한 옵션들
      "multiplier": 5              // 현재 배수
    }
  },
  "events": []
}
```

---

### 5. Select (보너스 선택)

보너스 게임 진행 중 플레이어의 선택을 서버에 전달합니다.

| 항목 | 값 |
|-----|---|
| **엔드포인트** | `/SlotBet/Select` |
| **메서드** | POST |
| **호출 시점** | 보너스 게임 중 플레이어가 선택 시 |
| **예시** | 3개 상자 중 하나 클릭, 카드 뒤집기 중 선택 등 |

**요청 파라미터**

| 파라미터 | 타입 | 필수 | 설명 |
|---------|-----|------|------|
| `useridx` | int | O | 플레이어 ID |
| `slotnum` | int | O | 슬롯 머신 번호 |
| `bpl` | int | O | 베팅액 (보너스 시작 시의 베팅액) |
| `payvalue` | int | O | 페이 라인 수 |
| `select` | int | O | **선택한 옵션 번호** (0부터 시작) |

**요청 예시**
```
POST /SlotBet/Select HTTP/1.1
Host: mag_server.lnpgames.com
Content-Type: application/x-www-form-urlencoded

useridx=12345&slotnum=5&bpl=10&payvalue=20&select=1
```

**응답 예시**
```json
{
  "errorcode": 0,
  "result": {
    "selectedChoice": 1,
    "revealedValue": 500,          // 선택한 상자의 상금
    "multiplier": 5,               // 현재 배수
    "totalWin": 2500,              // 누적 상금 (500 × 5)
    "bonusState": "continue"       // bonus 계속 진행 or "complete" 완료
  },
  "events": []
}
```

---

### 6. End (게임 종료)

게임 세션을 종료할 때 호출합니다. 최종 통계를 서버에 저장합니다.

| 항목 | 값 |
|-----|---|
| **엔드포인트** | `/SlotBet/End` |
| **메서드** | POST |
| **호출 시점** | 플레이어가 게임 종료 버튼 클릭 또는 게임 시간 종료 시 |

**요청 파라미터**

| 파라미터 | 타입 | 필수 | 설명 |
|---------|------|------|------|
| `useridx` | int | O | 플레이어 ID |
| `slotnum` | int | O | 슬롯 머신 번호 |

**요청 예시**
```
POST /SlotBet/End HTTP/1.1
Host: mag_server.lnpgames.com
Content-Type: application/x-www-form-urlencoded

useridx=12345&slotnum=5
```

**응답 예시**
```json
{
  "errorcode": 0,
  "result": {
    "finalBalance": 52500,         // 최종 잔금
    "sessionStats": {
      "totalBet": 5000,            // 총 베팅액
      "totalWin": 7500,            // 총 상금
      "netProfit": 2500,           // 순이익 (상금 - 베팅액)
      "playDuration": 1800         // 플레이 시간 (초)
    }
  },
  "events": []
}
```

---

### 7. History (게임 기록 목록)

플레이어의 최근 게임 기록 목록을 조회합니다.

| 항목 | 값 |
|-----|---|
| **엔드포인트** | `/SlotBet/history` |
| **메서드** | POST |
| **호출 시점** | 플레이어가 "히스토리" 또는 "기록보기" 버튼 클릭 시 |

**요청 파라미터**

| 파라미터 | 타입 | 필수 | 설명 |
|---------|------|------|------|
| `useridx` | int | O | 플레이어 ID |
| `slotnum` | int | O | 슬롯 머신 번호 |

**요청 예시**
```
POST /SlotBet/history HTTP/1.1
Host: mag_server.lnpgames.com
Content-Type: application/x-www-form-urlencoded

useridx=12345&slotnum=5
```

**응답 예시**
```json
{
  "errorcode": 0,
  "result": {
    "histories": [
      {
        "roundId": "r123456790",
        "playTime": "2024-04-10 14:30:45",
        "betAmount": 200,
        "winAmount": 500,
        "resultType": "normal"
      },
      {
        "roundId": "r123456789",
        "playTime": "2024-04-10 14:25:30",
        "betAmount": 200,
        "winAmount": 0,
        "resultType": "normal"
      }
    ]
  },
  "events": []
}
```

---

### 8. HistoryDetail (게임 기록 상세)

특정 라운드의 상세 게임 기록을 조회합니다.

| 항목 | 값 |
|-----|---|
| **엔드포인트** | `/SlotBet/history_detail` |
| **메서드** | POST |
| **호출 시점** | History 목록에서 특정 라운드 클릭 시 |

**요청 파라미터**

| 파라미터 | 타입 | 필수 | 설명 |
|---------|------|------|------|
| `useridx` | int | O | 플레이어 ID |
| `slotnum` | int | O | 슬롯 머신 번호 |
| `usertoken` | string | O | 플레이어 인증 토큰 |
| `roundId` | string | O | **조회할 라운드 ID** |

**요청 예시**
```
POST /SlotBet/history_detail HTTP/1.1
Host: mag_server.lnpgames.com
Content-Type: application/x-www-form-urlencoded

useridx=12345&slotnum=5&usertoken=abc123xyz&roundId=r123456790
```

**응답 예시**
```json
{
  "errorcode": 0,
  "result": {
    "roundId": "r123456790",
    "playTime": "2024-04-10 14:30:45",
    "gameType": "normal",
    "betPerLine": 10,
    "paylines": 20,
    "betAmount": 200,
    "symbols": [
      [1, 2, 3, 2, 1],
      [2, 1, 4, 3, 2],
      [3, 3, 3, 1, 4]
    ],
    "winLines": [1, 5, 10],          // 상금이 난 페이라인
    "winAmount": 500,
    "beforeBalance": 50000,
    "afterBalance": 50300
  },
  "events": []
}
```

---

## 에러 처리 흐름

### 에러 발생 시나리오별 처리

```
┌─────────────────────────────────────────────────────┐
│ 네트워크 요청 시작 (Bet, FeatureBet 등)               │
└────────────────────┬────────────────────────────────┘
                     ↓
          [10초 타임아웃]
                     ↓
        ┌────────────────────────┐
        │ 응답을 받았는가?         │
        └────┬───────────────┬───┘
             │(YES)          │(NO)
             ↓               ↓
        [JSON 파싱]    [네트워크 오류]
             ↓               ↓
        ┌────────────┐  webApi.SetRetry()
        │errorcode?  │  retryCount++
        └─┬──────┬──┘       ↓
          │      │     ┌──────────────┐
    (0성공)│      │(실패)│retryCount>3?│
          │      │     └──┬────────┬──┘
          ↓      ↓        │        │
     [콜백  [에러    YES(포기) NO(재시도)
      실행] 처리]       │           │
          │      │        ↓           ↓
          │      │   TempScene  재시도 팝업
          │      │   강제 이동    표시
          │      │                 │
          │      │            플레이어 선택
          │      │           ┌────────┬─────┐
          │      │      (재시도)   (포기)
          │      │           │        │
          │      │           ↓        ↓
          │      │    같은 API  TempScene
          │      │    재호출    강제 이동
          │      │           │        │
          └──────┴───────────┴────────┴───────→ [요청 완료]
```

### 단계별 에러 처리

#### 1단계: 네트워크 연결 실패

**발생 상황**: "Cannot connect to server" 등의 네트워크 에러

**코드**
```csharp
if (request.result != UnityWebRequest.Result.Success) {
    Debug.Log("TR Network Error Found : " + request.error);
    
    if (request.error.Contains("Cannot connect")) {
        yield break;  // 즉시 종료 (재시도 안 함)
    }
    
    webApi.SetRetry();  // retry 카운트 증가
}
```

**사용자 경험**
- 1회차: 자동 재시도 (사용자는 느리다고만 생각)
- 2회차: 자동 재시도
- 3회차: 자동 재시도
- 4회차 이상: 재시도 팝업 표시 → 플레이어가 "재시도" 또는 "포기" 선택

#### 2단계: JSON 파싱 실패

**발생 상황**: 서버가 올바른 JSON을 반환하지 않음 (서버 버그 등)

**코드**
```csharp
try {
    JObject data = JObject.Parse(request.downloadHandler.text);
    errorSymbol = (eErrorSymbol)data.Value<int>("errorcode");
} catch (ArgumentException) {
    errorSymbol = eErrorSymbol.JSONPARSEERROR;  // -1
} catch (JsonReaderException) {
    errorSymbol = eErrorSymbol.JSONPARSEERROR;  // -1
}
```

**사용자 경험**
- 팝업: "데이터 파싱 오류"
- 게임 계속 불가능, 게임 초기화면으로 돌아감

#### 3단계: 서버 에러 (errorcode != 0)

**발생 상황**: 서버가 JSON을 반환했지만 errorcode가 0이 아님

**예시**
```json
{
  "errorcode": -100,    // 플레이어 토큰 만료
  "events": []
}
```

**코드**
```csharp
if (errorcode == eErrorSymbol.SUCCESS) {  // 0이면
    onSuccess?.Invoke(data);               // 성공 콜백
} else {
    onError?.Invoke((eErrorSymbol)errorcode);  // 에러 콜백
}
```

**사용자 경험**
- 에러에 따라 다른 처리:
  - 잔금 부족: "잔금이 부족합니다"
  - 토큰 만료: "로그인이 필요합니다" → 로그인 화면
  - 기타: 에러 메시지 표시

---

## 새 API 추가하는 방법

만약 서버에 새로운 기능이 추가되어 새 API를 추가해야 한다면, 다음 단계를 따르세요.

### Step 1: TRSlot.cs에 메서드 추가

```csharp
// TRSlot.cs 파일에 다음을 추가

public static IEnumerator MyNewAPI(int idx, int slotnum, string userToken, 
                                    int customParam, OnResponseSuccess cb) {
    
    // 1. Global_WebAPI 객체 생성 (엔드포인트 지정)
    Global_WebAPI request = new Global_WebAPI(serverDomain + "SlotBet/MyNewEndpoint")
    
    // 2. 필드 추가 (메서드 체이닝)
        .AddField("useridx", idx)
        .AddField("slotnum", slotnum)
        .AddField("customParam", customParam)
    
    // 3. POST 방식 선택
        .SendPostWebRequest();
    
    // 4. TR.RequestRoutine에 위임 (실제 전송 및 응답 처리)
    yield return TR.RequestRoutine(request, cb);
}
```

### Step 2: 게임 로직에서 호출

```csharp
// 게임 로직 코드 어딘가 (예: SpinControl.cs 등)

// 콜백 함수 정의 (성공 시 실행)
private void OnMyNewAPISuccess(JToken response) {
    Debug.Log("성공! 응답: " + response.ToString());
    
    int result = response["result"]["myValue"].Value<int>();
    // 게임 상태 업데이트 등...
}

// 에러 처리 함수 (선택사항)
private void OnMyNewAPIError(eErrorSymbol error) {
    Debug.Log("에러 발생: " + error);
    // 에러 표시 등...
}

// API 호출
IEnumerator myRequest = TRSlot.MyNewAPI(
    idx: playerId,
    slotnum: 5,
    userToken: playerToken,
    customParam: 100,
    cb: OnMyNewAPISuccess
);
TR.Send(myRequest);
```

### Step 3: 이벤트 처리 (필요 시)

만약 새 API 응답에 `events` 배열이 포함되어 있다면, 이벤트를 등록해야 합니다.

```csharp
// 게임 초기화 시
TR.Global_TREventSystem.RegisterTREvent(
    eTREvent.ShowNewFeaturePopup,  // enum에 추가 필요
    (JToken data) => {
        // 새 기능 팝업 표시
        Debug.Log("새 기능 팝업!");
    }
);
```

**eTREvent enum에 추가** (TR.cs 파일)
```csharp
public enum eTREvent {
    // ... 기존 이벤트들 ...
    ShowNewFeaturePopup,     // ← 새 이벤트 추가
}
```

---

## 주의사항 & 알려진 이슈

### ⚠️ 1. retry 필드 중복 추가 가능성

**문제**: `SetRetry()`를 여러 번 호출하면 `retry` 필드가 여러 번 추가될 수 있습니다.

**현재 코드의 방어**
```csharp
public void SetRetry() {
    if (true == _isRetry) {  // ← 이미 retry 중이면
        _retryCount++;        // 카운트만 증가, 필드는 추가 안 함
        return;
    }
    
    _isRetry = true;
    AddField("retry", 1);    // ← 첫 호출 시에만 추가
}
```

**권장사항**: 이 로직을 신뢰하고, `SetRetry()`를 명시적으로 여러 번 호출하지 않아야 합니다.

---

### ⚠️ 2. WebGL 환경에서의 네트워크 체크

**문제**: WebGL 빌드에서는 `Ping` 기능을 사용할 수 없습니다 (보안 제약).

**현재 코드의 대안**
```csharp
// WebGL에서는 이 메서드를 대신 사용해야 함
bool isConnected = navigator.onLine;  // JavaScript 호출 필요
```

**권장사항**: WebGL 빌드 시 연결 체크는 다음과 같이 구현:
```csharp
#if UNITY_WEBGL
    bool isOnline = CheckOnlineViaJS();  // JS로 확인
#else
    bool isOnline = (Ping.result != null);
#endif
```

---

### ⚠️ 3. 타임아웃 설정 (10초)

**현재 설정**
```csharp
request.timeout = 10;  // 10초
```

**상황별 권장값**:
- 느린 네트워크 환경 (모바일 3G): 15초 이상
- 일반적인 환경: 10초 (현재값)
- 매우 빠른 환경: 5초

**만약 타임아웃을 변경하려면**:
```csharp
// TR.cs의 RequestRoutine() 메서드에서
request.timeout = 15;  // 15초로 변경
```

---

### ⚠️ 4. 동시성 문제

**보장 사항**: Global_NetworkHelper의 큐 시스템으로 인해 **한 번에 1개 API만 처리**됩니다.

**따라서**:
- 여러 API를 빠르게 호출해도 안전 (자동으로 대기)
- **하지만** UI 응답성이 저하될 수 있음

**권장사항**: 중요한 요청은 이전 요청 완료 후 보내기

```csharp
// 좋은 예: 순차 처리
yield return TRSlot.Bet(...);      // 1번째 완료 대기
yield return TRSlot.Select(...);   // 2번째 처리
```

---

### ⚠️ 5. 응답 캐싱 없음

**주의**: 매번 서버에 새 요청을 보냅니다. 같은 데이터를 여러 번 요청하면 여러 번 네트워크 호출됩니다.

**개선방안** (필요 시 구현):
```csharp
// 예: 플레이어 정보 캐싱
private static Dictionary<int, PlayerData> _playerCache = new Dictionary<int, PlayerData>();

public static IEnumerator GetPlayerInfo(int playerId, OnResponseSuccess cb) {
    // 캐시에 있으면 반환
    if (_playerCache.ContainsKey(playerId)) {
        cb(_playerCache[playerId].ToJToken());
        yield break;
    }
    
    // 캐시 없으면 서버 요청
    yield return TRSlot.Init(playerId, ...);
    // 응답 후 캐시에 저장
}
```

---

### ⚠️ 6. 에러 콜백 기본값

**특징**: 에러 콜백이 `null`이면 `DefaultErrorHandler` 사용

```csharp
if (onError == null) { 
    onError = DefaultErrorHandler;  // 아무것도 안 함
}
```

**현재 DefaultErrorHandler는 빈 구현**
```csharp
public static void DefaultErrorHandler(eErrorSymbol errorSymbol) {
    // 아무것도 안 함!
}
```

**권장사항**: 모든 중요한 API 호출 시 에러 콜백을 명시적으로 제공

```csharp
yield return TR.RequestRoutine(
    request,
    OnSuccess,
    OnError  // ← 반드시 제공
);
```

---

## 네트워크 통신 체크리스트

새로운 기능 개발 시 다음 항목들을 확인하세요:

- [ ] **엔드포인트 확인**: 서버팀과 엔드포인트 URL, 메서드(POST/GET) 동의
- [ ] **파라미터 검증**: 모든 필수 파라미터 포함되어 있는가?
- [ ] **응답 구조 확인**: JSON 응답 형식과 필드명 확인
- [ ] **에러 처리**: 실패 시나리오에 대한 에러 콜백 구현
- [ ] **이벤트 처리**: 응답에 events가 포함되면 이벤트 등록 필요
- [ ] **타임아웃 고려**: 느린 서버 상황에서 충분한가?
- [ ] **로깅**: Debug.Log로 요청/응답 확인 가능한가?
- [ ] **테스트**: 네트워크 오류 상황 테스트 (Airplane Mode 등)

---

## 개발자를 위한 팁

### 1. 네트워크 요청 로깅 활성화

```csharp
// TR.cs의 RequestRoutine() 내에서 자동으로 로그 출력
Debug.Log("Response : " + request.downloadHandler.text + "\nFrom : " + request.url);
```

콘솔에서 실제 요청/응답을 확인할 수 있습니다.

### 2. JSON 응답 빠르게 파싱하기

```csharp
// Newtonsoft.Json (JObject) 사용
JObject response = JObject.Parse(jsonText);

int errorcode = response.Value<int>("errorcode");
JToken events = response["events"];
string message = response["result"]["message"].Value<string>();
```

### 3. 큐 상태 확인하기

Global_NetworkHelper의 큐 크기를 확인하려면 다음을 추가:

```csharp
// Global_NetworkHelper.cs에 퍼블릭 프로퍼티 추가 (현재는 private)
public int QueueCount { get { return _trQueue.Count; } }
```

그러면 디버그에서 `Global_NetworkHelper.Instance.QueueCount` 확인 가능합니다.

### 4. 재시도 횟수 확인

```csharp
Debug.Log("재시도 횟수: " + webApi.RetryCount);
```

3회 이상이면 팝업이 표시됩니다.

---

## 마치며

이 장에서 배운 내용:

1. **비개발자**: 게임이 서버와 어떻게 대화하는지 이해했습니다
2. **개발자**: 네 가지 핵심 클래스 (`Global_WebAPI`, `TR`, `TRSlot`, `Global_NetworkHelper`)의 역할을 이해했습니다
3. **API 엔드포인트**: 8가지 주요 API와 파라미터, 응답을 파악했습니다
4. **에러 처리**: 네트워크 문제 발생 시 게임이 어떻게 대응하는지 알게 되었습니다
5. **확장성**: 새로운 API를 추가하는 방법을 학습했습니다

**다음 학습 권장 사항**:
- Chapter 4: 게임 로직 & 상태 관리 (게임이 API 응답을 어떻게 처리하는가)
- Chapter 5: 성능 최적화 (네트워크 요청 최소화 등)

# Chapter 4: 게임 아키텍처 & 릴 시스템

> **대상**: 개발자 및 비개발자 모두 이해 가능  
> **핵심**: Unity WebGL 슬롯게임의 계층화된 데이터 흐름과 시각화 시스템

---

## 목차

1. [비개발자를 위한 슬롯 프레임워크 개념](#1-비개발자를-위한-슬롯-프레임워크-개념)
2. [싱글턴 구조: Master_SlotGameBase의 역할](#2-싱글턴-구조-masterslotgamebase의-역할)
3. [초기화 흐름](#3-초기화-흐름)
4. [스핀 생명주기 (Spin Lifecycle)](#4-스핀-생명주기-spin-lifecycle)
5. [EventSystem_Slot 사용 가이드](#5-eventsystem_slot-사용-가이드)
6. [오브젝트 풀링 가이드](#6-오브젝트-풀링-가이드)
7. [MegaWay 메카닉](#7-megaway-메카닉)
8. [BurningReel & 스킵 시스템](#8-burningreel--스킵-시스템)
9. [새 이벤트 타입 추가하기](#9-새-이벤트-타입-추가하기)
10. [설계 원칙](#10-설계-원칙)

---

## 1. 비개발자를 위한 슬롯 프레임워크 개념

### 레고 블록으로 이해하는 슬롯 게임

슬롯게임을 **레고 블록** 조립으로 생각해봅시다.

```
┌─────────────────────────────────────────────────────────┐
│                    게임 화면 (완성품)                     │
│         [릴1] [릴2] [릴3] [릴4] [릴5]  + 당첨금 표시    │
└─────────────────────────────────────────────────────────┘
              ↑                              ↑
              │                              │
        시각화 블록                     점수 계산 블록
        (Graphic_Reel)             (Master_SlotGameBase)
              ↑                              ↑
              └──────────────────┬───────────┘
                                 │
                          조정 허브 블록
                    (Panel_Reel - 중간 관리자)
                                 │
              ┌──────────────────┼──────────────────┐
              │                  │                  │
         릴 제어            데이터 전달         서버 통신
        (회전 속도)         (배팅액)          (당첨 결과)
```

**각 블록의 역할:**

1. **Master_SlotGameBase** — 게임 통제자 (사령부)
   - 서버와 통신 (배팅 요청, 결과 수신)
   - 게임의 상태 관리 (돈, 현재 턴, 스핀 결과)
   - 모든 이벤트 발행

2. **Panel_Reel** — 중간 관리자 (작전팀)
   - Master에서 받은 결과를 Graphic_Reel에 전달
   - 릴들의 회전 순서와 타이밍 조정
   - 히트 연출 LOOP 제어

3. **Graphic_Reel** — 시각화 담당자 (미술팀)
   - 실제 심볼(이미지) 회전/표시
   - 바운스 애니메이션 (튀는 효과)
   - 스킵 상태 관리

4. **Global_ResourceManager** — 자산 보관소 (창고)
   - 심볼 이미지 미리 준비 (오브젝트 풀)
   - 필요할 때 빌려주고, 다 쓰면 반납

5. **Global_SlotVariable** — 메모장 (기록)
   - 배팅액, 자동 회전 횟수, 게임 상태 기록
   - 서버 응답 결과 저장

6. **EventSystem_Slot** — 공지 시스템 (방송국)
   - "당첨되었습니다!" 이벤트 발행
   - "릴이 멈췄습니다!" 이벤트 발행
   - 누가 들을지 미리 등록 (구독 패턴)

### 데이터 흐름의 원칙: 단방향(위→아래)

```
Master (결정)
   ↓ 데이터 전달 (상위가 하위에게 명령)
Panel_Reel (조정)
   ↓
Graphic_Reel (실행)
   ↑ 이벤트 발행 (하위가 상위에 보고)
```

**핵심**: 하위에서 상위로 역주행 절대 금지
- ❌ Graphic_Reel이 직접 Master의 돈을 바꾸면 안됨
- ✅ Graphic_Reel은 이벤트만 발행 → Master가 수신 후 처리

---

## 2. 싱글턴 구조: Master_SlotGameBase의 역할

### Master_SlotGameBase란?

**싱글턴** (유일한 존재) — 게임 전체에서 딱 하나만 존재하는 객체

```csharp
public class Master_SlotGameBase : MonoBehaviour {
    public static Master_SlotGameBase instance;  // 유일한 존재
    
    [DefaultExecutionOrder(-10000)]  // 모든 다른 스크립트보다 먼저 실행됨
}
```

### Master_SlotGameBase가 소유한 것들

| 소유물 | 역할 | 예시 |
|-------|------|------|
| `instance.Event` | 이벤트 발행소 | `Event.CallEvent(OnBetReply)` |
| `instance.Status` | 불변 설정값 | 베팅액 테이블, 릴 설정 |
| `instance.Variable` | 런타임 상태 | 현재 돈, 스핀 결과, 당첨액 |
| `instance.player` | 플레이어 정보 | 보유 돈, 닉네임 |
| `instance.panel_reel` | 릴 관리자 | 릴 회전 제어 |

### 왜 싱글턴인가?

전체 게임이 Master의 결정에 따라 움직이기 때문:
- 어디서든 `Master_SlotGameBase.instance`로 접근 가능
- 데이터를 한곳에서만 수정 (중복 수정 방지)
- ExecutionOrder -10000으로 가장 먼저 실행 (초기화 순서 보장)

### Status vs Variable 차이

| Status | Variable |
|--------|----------|
| **서버에서 온 설정값** | **매번 스핀마다 바뀌는 값** |
| 한 번 Init되면 변경 안 함 | 스핀할 때마다 `Init()` 호출로 리셋 |
| 배팅액 테이블, 릴 개수 | 현재 보유 돈, 스핀 결과, 당첨액 |
| `Global_SlotStatus` | `Global_SlotVariable` |

```csharp
// Status: 게임 시작 시 고정
Status.BplList = [10, 25, 50, 100]  // 가능한 배팅액
Status.HittableLineCount = 25        // 릴 개수

// Variable: 스핀마다 변함
Variable.Init();  // 스핀 전 리셋
Variable.CurrentTurn = 0;
Variable.CurrentWinAmount = 0;
```

---

## 3. 초기화 흐름

### 게임 시작부터 "스핀 가능"까지의 단계

```
┌─────────────────────────────────────────────────────────────┐
│ Step 1: 씬 로드 (Scene Loaded)                               │
│ → Unity가 씬의 모든 GameObject 생성                           │
└────────────────────────┬────────────────────────────────────┘
                         ↓
┌─────────────────────────────────────────────────────────────┐
│ Step 2: Awake() 실행 (순서 보장)                             │
│                                                               │
│ [1] Global_ResourceManager.Awake() [ExecutionOrder -10001]   │
│     → 심볼 이미지 오브젝트풀 사전 구성 (최우선)              │
│                                                               │
│ [2] Master_SlotGameBase.Awake() [ExecutionOrder -10000]      │
│     → instance = this (싱글턴 등록)                          │
│     → InitVariable()                                         │
│       (Variable 객체 생성 / 각 슬롯별로 상속 클래스 사용)    │
│     → Event 등록 (내부 콜백 함수들)                          │
└────────────────────────┬────────────────────────────────────┘
                         ↓
┌─────────────────────────────────────────────────────────────┐
│ Step 3: Start() 실행                                        │
│                                                               │
│ Master_SlotGameBase.Start()                                 │
│   → Init()                                                   │
│       → TR.Send(TRSlot.Init(...))                           │
│           (서버에 Init 요청: 유저 정보, 게임 설정 요청)     │
│       → BGM 재생                                            │
└────────────────────────┬────────────────────────────────────┘
                         ↓
     [네트워크 대기 ~ 서버 응답 오는 동안 플레이어 대기]
                         ↓
┌─────────────────────────────────────────────────────────────┐
│ Step 4: InitResponse() 콜백                                 │
│                                                               │
│ 서버에서 Init 데이터 수신                                     │
│   → ParseInitData(result)                                    │
│       (JSON 파싱: 베팅액 테이블, 릴 설정 등)               │
│   → InitStatus(rv)                                           │
│       (Status 객체 생성 / 서버 데이터 주입)                 │
│   → panel_reel.Init(rv)                                      │
│       (릴 심볼 초기 배치)                                    │
│   → Event.CallEvent(Jackpot_SetPoint_Grand, ...)            │
│       (잭팟 초기값 설정)                                     │
│   → Event.CallEvent(OnInitialized)                          │
│       ⭐ "게임 준비 완료!" 공지                              │
│   → CheckProgressGame()                                      │
│       (중단 게임 복원 여부 확인)                             │
└────────────────────────┬────────────────────────────────────┘
                         ↓
                    스핀 가능! 🎮
```

### 초기화 함수 상세 설명

#### 1. InitVariable()
```csharp
protected virtual void InitVariable() {
    _variable = new Global_SlotVariable();
    // 각 슬롯은 이를 상속해서 자신의 Variable 클래스 생성
    // 예: Master_FiveBeastsOfMyth는 SlotVariableFiveBeastsOfMyth() 생성
}
```

#### 2. Init() — 서버 요청
```csharp
protected virtual void Init() {
    // TR = Transmitter (서버 통신 담당)
    // TRSlot.Init(유저ID, 슬롯번호, 토큰, 콜백)
    TR.Send(TRSlot.Init(
        player.m_PlayerData.UserIdx,
        slot_number,
        player.m_PlayerData.Token,
        InitResponse  // 응답 콜백 함수
    ));
    
    Sound.PlayBGM(eSlot_Sound.BGM_Stay);
}
```

#### 3. InitResponse() — 서버 응답 처리
```csharp
protected virtual void InitResponse(JToken result) {
    // 에러 체크
    if (result["errorcode"] != null) return;
    
    // JSON 파싱
    BetInit rv = ParseInitData(result);  // JToken → BetInit 객체로 변환
    
    // 플레이어 돈 업데이트
    player.m_PlayerData.GameMoney = (ulong)rv.currentmoney;
    
    // Status 생성 (게임 설정값)
    InitStatus(rv);
    
    // 릴 초기화 (심볼 배치)
    panel_reel.Init(rv);
    
    // 잭팟 초기값
    Event.CallEvent(eSlotEventType.Jackpot_SetPoint_Grand, rv.share_jackpot[2], true);
    Event.CallEvent(eSlotEventType.Jackpot_SetPoint_Mega, rv.share_jackpot[1], true);
    Event.CallEvent(eSlotEventType.Jackpot_SetPoint_Major, rv.share_jackpot[0], true);
    
    // ⭐ 게임 초기화 완료 공지
    _event.CallEvent(eSlotEventType.OnInitialized);
    
    // 중단 게임 복원 확인
    StartCoroutine(CheckProgressGame());
}
```

---

## 4. 스핀 생명주기 (Spin Lifecycle)

### 전체 흐름도

```
┌──────────────────────────────────────────────────────────────────┐
│                                                                  │
│  🎮 플레이어: "스핀" 버튼 클릭                                   │
│                                                                  │
└────────────────────────┬─────────────────────────────────────────┘
                         ↓
┌──────────────────────────────────────────────────────────────────┐
│ 1️⃣  Master.Bet() 호출                                           │
│                                                                  │
│  ✓ 돈 충분한가? CheckEnoughMoney()                             │
│  ✓ 이미 스핀 중인가? CheckPossibleTryBet()                    │
│  ✓ Variable.IsCanSpin = false  (중복 스핀 방지)                │
│  ✓ Variable.Init()  (런타임 상태 초기화)                       │
│  ✓ Event(TryBet)  (릴이 스핀 준비 시작)                        │
│  ✓ Event(OnPreBetting)  (배팅 전처리)                         │
│  ✓ TR.Send(Bet(...))  ← 서버에 배팅 요청                      │
│                                                                  │
└────────────────────────┬─────────────────────────────────────────┘
                         │
                    [네트워크 대기]
                         │
                         ↓
┌──────────────────────────────────────────────────────────────────┐
│ 2️⃣  BetResponse() 콜백 (서버 응답)                             │
│                                                                  │
│  JSON 수신: {                                                    │
│    "resultReel": ["P1", "P1", "P2", ...],  ← 결과 심볼         │
│    "paysum": 1000,  ← 당첨액                                   │
│    "currentmoney": 99000  ← 현재 보유 돈                       │
│  }                                                               │
│                                                                  │
│  ✓ ParseBetResult(result)  (JSON 파싱)                         │
│  ✓ Variable.SetBetResult(result, rv)  (결과 주입)              │
│  ✓ player.m_PlayerData.GameMoney 업데이트                      │
│  ✓ Event(OnBetReply)  ← 릴 멈추는 신호!                       │
│                                                                  │
└────────────────────────┬─────────────────────────────────────────┘
                         ↓
┌──────────────────────────────────────────────────────────────────┐
│ 3️⃣  Panel_Reel 순차 정지 (Sequential Stop)                    │
│                                                                  │
│  OnBetReply 이벤트 수신:                                         │
│                                                                  │
│  [1] 릴 #0 정지 시작                                           │
│      ├─ 회전 멈춤 (바운스 포함)                                │
│      └─ Event(OnStopEachReel, 0, ...)                         │
│          Event(OnReelInPlace, 0, ...)                          │
│                                                                  │
│  [2] 0.3초 대기 (StopNextReelTimer)                            │
│                                                                  │
│  [3] 릴 #1 정지 시작                                           │
│      ├─ 회전 멈춤                                              │
│      └─ Event(OnStopEachReel, 1, ...)                         │
│          Event(OnReelInPlace, 1, ...)                          │
│                                                                  │
│  [4] 같은 방식으로 릴 #2, #3, #4 순차 정지                    │
│                                                                  │
│  각 단계: 회전 → 바운스 (튀는 효과) → 확정 위치               │
│                                                                  │
└────────────────────────┬─────────────────────────────────────────┘
                         ↓
┌──────────────────────────────────────────────────────────────────┐
│ 4️⃣  모든 릴 정지 (OnAllSpinEnd)                                │
│                                                                  │
│  ✓ 모든 릴의 바운스 완료 감지                                   │
│  ✓ Event(OnAllSpinEnd)  ← 결과 처리 신호                      │
│                                                                  │
└────────────────────────┬─────────────────────────────────────────┘
                         ↓
┌──────────────────────────────────────────────────────────────────┐
│ 5️⃣  히트 연출 LOOP (Hit Animation Loop)                        │
│                                                                  │
│  Variable.SlotHitInfo 배열 순회:                               │
│                                                                  │
│  for (히트 정보 하나마다) {                                      │
│    ├─ 해당 라인/심볼 강조 표시                                 │
│    ├─ Event(WinDescription, 당첨액)                           │
│    ├─ 당첨금 카운팅 애니메이션                                 │
│    └─ NextHitWaitingTime 대기                                 │
│  }                                                               │
│                                                                  │
│  히트가 없으면 Event(NoHitEvent)                               │
│                                                                  │
└────────────────────────┬─────────────────────────────────────────┘
                         ↓
┌──────────────────────────────────────────────────────────────────┐
│ 6️⃣  다음 턴 판정 (CheckBigwinAndNextTurn)                     │
│                                                                  │
│  현재 턴에서 더 할 게 있나?                                      │
│                                                                  │
│  ├─ 당첨 금액이 크다? (Big Win 조건)                          │
│  │   └─ BigWin 팝업 표시                                      │
│  │                                                              │
│  ├─ 프리스핀 진입 조건?                                        │
│  │   └─ Variable.CurrentTurn++                              │
│  │       Event(OnSpinStart)  ← 다시 스핀!                   │
│  │       → Step 3 반복 (패널 재정지)                         │
│  │                                                              │
│  └─ 더 이상 턴 없음                                            │
│      └─ 게임 끝내기 진행                                      │
│                                                                  │
└────────────────────────┬─────────────────────────────────────────┘
                         ↓
┌──────────────────────────────────────────────────────────────────┐
│ 7️⃣  GamePostProcess() & Master.End()                          │
│                                                                  │
│  ✓ 게임 정산 완료 처리                                         │
│  ✓ Event(OnGameEnd)  ← 최종 완료 신호                         │
│  ✓ TR.Send(End(...))  ← 서버에 게임 종료 보고                 │
│  ✓ Variable.IsCanSpin = true  ← 다음 스핀 가능!              │
│                                                                  │
└──────────────────────────────────────────────────────────────────┘
```

### 스핀 생명주기 코드 예시

#### Step 1: 스핀 버튼 클릭
```csharp
// 버튼 클릭 이벤트가 이를 호출
public virtual bool Bet() {
    // 1. 전제조건 검사
    if (CheckEnoughMoney() == false) return false;      // 돈 없으면 실패
    if (CheckPossibleTryBet() == false) return false;   // 이미 스핀 중이면 실패
    
    // 2. 상태 변경
    Variable.IsCanSpin = false;  // 중복 스핀 방지
    Variable.Init();             // 런타임 상태 리셋
    
    // 3. 이벤트 발행
    Event.CallEvent(eSlotEventType.TryBet);        // 릴 사전 회전 시작
    Event.CallEvent(eSlotEventType.OnPreBetting);  // 배팅 전처리
    
    // 4. 서버 요청
    TR.Send(TRSlot.Bet(
        player.m_PlayerData.UserIdx,
        slot_number,
        player.m_PlayerData.Token,
        Variable.GetBPL(),          // 배팅액
        Variable.GetCoinValue(),    // 코인값
        Variable.Antebet,
        BetResponse  // 응답 콜백
    ));
    
    return true;
}
```

#### Step 2: 서버 응답 처리
```csharp
public virtual void BetResponse(JToken result) {
    // 에러 처리
    if (result["errorcode"] != null) return;
    
    // JSON 파싱 (각 슬롯마다 오버라이드 가능)
    BetResult rv = ParseBetResult(result);  // {"resultReel": [...], "paysum": 1000, ...}
    
    // Variable에 결과 주입
    Variable.Init();  // 이전 스핀 정보 리셋
    Variable.SetBetResult(result, rv);  // ← 핵심: "결과 심볼", "당첨액" 등 저장
    
    // 플레이어 돈 업데이트
    player.m_PlayerData.GameMoney = (ulong)rv.currentmoney;
    
    // 릴 정지 신호
    Event.CallEvent(eSlotEventType.OnBetReply);  // ← Panel_Reel이 이를 수신
}
```

#### Step 3: Panel_Reel 순차 정지
```csharp
// Panel_Reel.cs의 콜백 (OnBetReply 이벤트 수신)
private void OnBetReply() {
    // Master.Variable의 결과를 기반으로 순차 정지 시작
    StartCoroutine(StopReelSequence());
}

private IEnumerator StopReelSequence() {
    for (int reelIdx = 0; reelIdx < ReelList.Length; reelIdx++) {
        // 각 릴 정지 신호
        ReelList[reelIdx].StopSpin(Master_SlotGameBase.instance.Variable.GetReelSymbol(reelIdx));
        
        // 다음 릴 정지 대기
        yield return new WaitForSeconds(ReelList[reelIdx].StopNextReelTimer);
    }
}
```

---

## 5. EventSystem_Slot 사용 가이드

### 이벤트 시스템이란?

**옵저버 패턴** (Observer Pattern)
- 어떤 일이 일어나면 "공지" → 관심있는 모든 객체가 "반응"
- 느슨한 결합: 발행자(Master)가 구독자들을 모르고, 구독자들이 발행자를 전혀 모름

```
Event 발행                    Event 구독
  Master                      →  Panel_Reel
  (Event.CallEvent)               (Event.RegisterEvent)
                              →  UI_Panel
                              →  Sound_Manager
                              →  (등등...)
```

### 이벤트 등록 (구독)

#### 1. 파라미터 없는 이벤트
```csharp
// Awake() 또는 Start()에서 등록
Master_SlotGameBase.instance.Event.RegisterEvent(
    eSlotEventType.OnInitialized,  // 이벤트 타입
    OnGameInitialized              // 콜백 함수
);

// 콜백 함수 정의
private void OnGameInitialized() {
    Debug.Log("게임 초기화 완료!");
    // UI 활성화, 버튼 클릭 가능 등...
}
```

#### 2. 파라미터 1개인 이벤트
```csharp
// 등록
Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, long>(
    eSlotEventType.WinDescription,  // 이벤트 타입
    OnWinAmount                     // 콜백 함수
);

// 콜백 함수 정의
private void OnWinAmount(long winAmount) {
    Debug.Log($"당첨액: {winAmount}");
    // 당첨액 표시, 효과음 재생 등...
}
```

#### 3. 파라미터 2개인 이벤트
```csharp
// 등록
Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, int, bool>(
    eSlotEventType.OnStopEachReel,  // 이벤트 타입
    OnReelStopped                   // 콜백 함수
);

// 콜백 함수 정의
private void OnReelStopped(int reelIndex, bool isCompleted) {
    Debug.Log($"릴 {reelIndex} 정지, 완료: {isCompleted}");
}
```

### 이벤트 발행 (알림)

#### Master에서 발행하는 예시
```csharp
// 1. 파라미터 없음
Event.CallEvent(eSlotEventType.OnInitialized);

// 2. 파라미터 1개
Event.CallEvent(eSlotEventType.WinDescription, 1000);  // 1000원 당첨

// 3. 파라미터 2개
Event.CallEvent(eSlotEventType.OnStopEachReel, 0, true);  // 릴 0번 정지, 완료
```

### 이벤트 등록 해제 (구독 취소)

```csharp
// OnDestroy()에서 정리
private void OnDestroy() {
    Master_SlotGameBase.instance.Event.RemoveEvent(
        eSlotEventType.OnInitialized,
        OnGameInitialized
    );
    
    Master_SlotGameBase.instance.Event.RemoveEvent<eSlotEventType, long>(
        eSlotEventType.WinDescription,
        OnWinAmount
    );
}
```

### 실전 예시: 당첨 연출 UI

```csharp
public class WinDisplayUI : MonoBehaviour {
    
    private void Start() {
        // 게임에서 당첨액이 나올 때마다 반응하도록 등록
        Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, long>(
            eSlotEventType.WinDescription,
            DisplayWin
        );
    }
    
    private void DisplayWin(long winAmount) {
        // 당첨액 표시
        winText.text = $"${winAmount}";
        
        // 페이드인 애니메이션
        StartCoroutine(FadeInWinAnimation());
    }
    
    private IEnumerator FadeInWinAnimation() {
        canvasGroup.alpha = 0;
        float elapsed = 0;
        
        while (elapsed < 0.5f) {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Clamp01(elapsed / 0.5f);
            yield return null;
        }
    }
    
    private void OnDestroy() {
        Master_SlotGameBase.instance.Event.RemoveEvent<eSlotEventType, long>(
            eSlotEventType.WinDescription,
            DisplayWin
        );
    }
}
```

### 주요 이벤트 타입 참조

| 이벤트 | 타입 | 용도 |
|--------|------|------|
| `OnInitialized` | (없음) | 게임 로드 완료 |
| `OnBetReply` | (없음) | 서버 응답 도착, 릴 정지 시작 |
| `OnStopEachReel` | (int, bool) | 개별 릴 정지 |
| `OnReelInPlace` | (int, bool) | 개별 릴 최종 위치 확정 |
| `WinDescription` | (long) | 당첨액 카운팅 |
| `NoHitEvent` | (없음) | 당첨 없음 |
| `HitEvent` | (없음) | 당첨 발생 |
| `FeatureHit` | (없음) | 프리스핀/보너스 진입 |
| `ShowReelBurning` | (int) | BurningReel 표시 (특정 릴) |

---

## 6. 오브젝트 풀링 가이드

### 오브젝트 풀링이란?

**문제**: 게임 중 심볼 GameObject를 계속 생성/삭제하면?
```csharp
❌ 느림: 메모리 할당/해제 반복
❌ 버벅: 프레임 드롭
```

**해결**: 미리 만들어두고 재사용 (창고 개념)
```csharp
✅ 빠름: 이미 생성된 것만 활성화/비활성화
✅ 부드러움: 메모리 할당/해제 없음
```

### 구조

```
Global_ResourceManager (오브젝트풀 관리자)
  ├─ Pool_Slot (심볼 P1 풀)
  │   ├─ P1_Instance_0 (비활성화 중)
  │   ├─ P1_Instance_1 (활성화 중)
  │   ├─ P1_Instance_2 (비활성화 중)
  │   └─ ... (총 100개)
  │
  ├─ Pool_Slot (심볼 P2 풀)
  │   ├─ P2_Instance_0
  │   ├─ P2_Instance_1
  │   └─ ...
  │
  └─ ... (각 심볼 종류마다 풀)
```

### 심볼 꺼내기 (Get)

```csharp
// 심볼 P1이 필요하면
GameObject symbolGO = Global_ResourceManager.GetSymbolGraphic("P1");

// 이제 이 GameObject를 원하는 위치에 배치
symbolGO.transform.position = new Vector3(0, 0, 0);
symbolGO.GetComponent<Image>().sprite = ...;
```

**내부 동작:**
1. "P1" 풀이 없으면 새로 생성
2. 풀에서 "사용 안 하는" P1 인스턴스 찾기
3. 활성화 후 반환 (또는 새로 생성)
4. 반환된 인스턴스를 사용

### 심볼 반납하기 (Return)

```csharp
// 더 이상 이 심볼이 필요 없으면
Global_ResourceManager.ReturnResourcePrefab(
    symbolGO.GetComponent<PoolObject>(),  // 반납할 객체
    "P1"  // 어느 풀에 반납할지 (원칙적으로 생략 가능)
);
```

**내부 동작:**
1. symbolGO를 비활성화
2. P1 풀의 자식으로 부모 변경 (정리)
3. PooledObject 컴포넌트 호출하여 상태 초기화

### 실전 예시: 릴 심볼 배치

```csharp
public class Graphic_Reel : MonoBehaviour {
    
    private List<GameObject> currentSymbols = new List<GameObject>();
    
    // 릴에 심볼 배치
    public void SetupSymbols(string[] symbolNames) {
        // 1. 기존 심볼 반납
        foreach (GameObject go in currentSymbols) {
            Global_ResourceManager.ReturnResourcePrefab(
                go.GetComponent<PoolObject>(),
                go.name.Replace("(Clone)", "")
            );
        }
        currentSymbols.Clear();
        
        // 2. 새 심볼 배치
        for (int i = 0; i < symbolNames.Length; i++) {
            GameObject symbolGO = Global_ResourceManager.GetSymbolGraphic(
                symbolNames[i]
            );
            
            // 릴 내 자식으로 설정
            symbolGO.transform.SetParent(this.transform);
            
            // 위치 설정 (아래부터 위로 쌓기)
            float yPos = -symbolHeight / 2f + (i * symbolHeight);
            symbolGO.transform.localPosition = new Vector3(0, yPos, 0);
            
            currentSymbols.Add(symbolGO);
        }
    }
}
```

### 풀 상태 확인

```csharp
// 풀의 현재 상태 (개발 시 디버깅용)
// 각 풀이 몇 개의 활성화/비활성화 객체를 가지고 있는지 확인 가능
// (실제 코드는 Global_ResourceManager 내부 참조)

Dictionary<string, Pool_Slot> poolList = ...; // 반사로 접근 가능
foreach (var pool in poolList) {
    Debug.Log($"{pool.Key} 풀: {pool.Value.GetPool.Count} 개");
}
```

---

## 7. MegaWay 메카닉

### MegaWay란? (비개발자 설명)

**일반 슬롯**:
```
릴1   릴2   릴3   릴4   릴5
────────────────────────────
┌─────────────────────────┐
│  A   K   Q   J   10     │  항상 같은 높이 (3줄)
│  K   Q   J   10  A      │
│  Q   J   10  A   K      │
└─────────────────────────┘
```

**MegaWay 슬롯**:
```
릴1   릴2   릴3   릴4   릴5
────────────────────────────
      ┌─────────────┐
      │     K       │
┌──────────────────────────┐
│  A   K   Q              │  릴마다 "높이"가 다름!
│  K   Q   J   10         │  (2개 ~ 7개 심볼)
│  Q   J   10  A   K      │
│  J   10  A   Q   J      │
│  10  A   Q   J   10     │
└──────────────────────────┘
```

**특징:**
- 각 릴의 심볼 개수가 다름 (랜덤: 2개~7개)
- 릴 높이가 가변적
- 심볼이 더 많으면 같은 심볼이 여러 번 나올 확률 ↑
- 당첨액이 더 클 수 있음 (더 많은 라인 생성)

### 구현 원리

#### 1. 서버에서 받는 데이터
```json
{
  "randreel": [
    [3, 4, 2, 5, 3],    // Turn 0: 릴1(3줄), 릴2(4줄), 릴3(2줄), ...
    [4, 3, 5, 2, 4]     // Turn 1: 다시 리스핀되면 또 다른 높이
  ],
  "resultReel": ["P1", "P1", "P2", ...]
}
```

#### 2. 릴 높이 계산
```csharp
// 원래 심볼 높이: 2.54f
// 서버에서 온 행 개수: randreel[턴][릴번호]

int newRowCount = randreel[currentTurn][reelIdx];  // 예: 5

// 새로운 심볼 높이 계산
float newSymbolHeight = totalReelHeight / newRowCount;
// 예: 12.7f / 5 = 2.54f

// Graphic_Reel에 적용
ReelList[reelIdx].symbolHeight = newSymbolHeight;
```

#### 3. 스핀 중 프리뷰 (선택적)
```csharp
// 스핀 도중 랜덤하게 보여주기 (2~7 중 하나)
int previewRowCount = Random.Range(2, 8);

// 정지할 때 서버값으로 확정
int actualRowCount = randreel[currentTurn][reelIdx];
```

### Master_MegaWaySlot 예시

```csharp
namespace TEMP.Slot {
    public class Master_MegaWaySlot : Master_SlotGameBase {
        // Variable 생성을 메가웨이 전용으로 오버라이드
        protected override void InitVariable() {
            _variable = new Global_MegaWayVariable();
            // Global_MegaWayVariable에는 randreel 저장
        }
    }
}
```

### Global_MegaWayVariable 구조 (개념)

```csharp
public class Global_MegaWayVariable : Global_SlotVariable {
    public int[][] randreel;  // [턴][릴번호] = 행 개수
    
    public override void SetBetResult(JToken result, BetResult rv) {
        base.SetBetResult(result, rv);
        
        // MegaWay 특화: randreel 파싱
        randreel = ParseRandReel(result["randreel"]);
    }
}
```

### MegaWay 심볼 하이라이트

MegaWay는 같은 심볼이 더 많이 보이므로, 당첨 표시를 구분해야 함:

```csharp
// 메가웨이 심볼 배경 아트 (MegaWay 전용)
Sprite GetSymbolBGSprite_Megaway(
    string symbolName,  // "P1"
    int index,         // 심볼의 순번
    bool freeSpin      // 프리스핀 중인지
);

// 기본 배경
Sprite GetSymbolBaseSprite_Megaway(string symbolName, int index);

// 모션 스프라이트
Sprite GetSymbolMoveSprite_Megaway(string symbolName, int index);
```

---

## 8. BurningReel & 스킵 시스템

### BurningReel이란?

**연출 효과**: 특정 릴 하나에 불이 붙은 효과
- 해당 릴이 특별함을 시각적으로 표현
- 보통 "특정 심볼 보장" 또는 "다시 스핀" 같은 보너스 트리거

```
릴0   릴1   릴2   릴3   릴4
             🔥
             ──
             심볼 애니메이션 (불 붙음)
             이 릴에만 특별 처리!
             ──
             🔥
```

### BurningReel 활성화

#### 1. 이벤트 수신
```csharp
// Master에서 발행
Master_SlotGameBase.instance.Event.CallEvent(
    eSlotEventType.ShowReelBurning,
    2  // 릴 #2에 불을 붙임
);
```

#### 2. Panel_BurningReel 처리
```csharp
public class Panel_BurningReel : MonoBehaviour {
    public GameObject[] BurningReels;  // 각 릴의 불 이펙트
    
    // ShowReelBurning 이벤트 핸들러
    private void OnShowReelBurning(int reelIdx) {
        if (reelIdx >= 0 && reelIdx < BurningReels.Length) {
            BurningReels[reelIdx].SetActive(true);
            
            // 애니메이션 시작
            Animator anim = BurningReels[reelIdx].GetComponent<Animator>();
            anim.Play("BurningReel_Loop");
        }
    }
}
```

#### 3. Graphic_Reel 내 처리
```csharp
public class Graphic_Reel : MonoBehaviour {
    protected bool isburning = false;
    
    // BurningReel 상태 세트
    public void SetBurningStatus(bool burning) {
        isburning = burning;
    }
    
    // 스핀 중 특별 처리
    private IEnumerator SpinRoutine() {
        while (!shouldStop) {
            if (isburning) {
                // 불붙은 릴: 특정 심볼만 보여주기 등의 처리 가능
                // 보통은 일반 회전과 동일하지만, 연출만 다름
            }
            
            yield return null;
        }
    }
}
```

### 스킵 시스템 (Skip System)

**스킵이란**: 당첨 연출을 빠르게 넘어가는 기능

#### 스킵 상태 정의 (eSpreadBounceStatus)

```csharp
public enum eSpreadBounceStatus {
    None = 0,                    // 상태 없음
    NormalBouncing = 1,          // 정상 바운스 (튀는 중)
    BounceWaiting = 2,           // 바운스 대기 (한숨 돌리는 중)
    SkipInBouncing = 3,          // 릴이 1개라도 멈추기 시작 → 즉시 스킵
    SkipContinuously = 4,        // 연속 스킵 (이미 눌려있어서 부드럽게)
}
```

#### 스킵 상태 변화도

```
[None]
  ↓
  → [NormalBouncing]  ← 스핀 시작
  ↓
  → [BounceWaiting]   ← 잠깐 멈춤
  ↓
  → [None]            ← 정상 완료
  
  ──────────── 또는 ────────────
  
  [BounceWaiting] 중에 스킵 버튼 누르면
  ↓
  → [SkipInBouncing]  ← 릴 1개라도 멈추면 즉시 스킵
  ↓
  → [SkipContinuously] ← 계속 눌려있으면 부드럽게
  ↓
  → [None]            ← 완료
```

#### 스킵 로직 (코드)

```csharp
public class Graphic_Reel : MonoBehaviour {
    protected eSpreadBounceStatus _spreadBounceStatus = eSpreadBounceStatus.None;
    
    // 바운스 진행 중
    public void HandleBounce() {
        switch (_spreadBounceStatus) {
            case eSpreadBounceStatus.None:
                _spreadBounceStatus = eSpreadBounceStatus.NormalBouncing;
                // 바운스 애니메이션 시작
                break;
                
            case eSpreadBounceStatus.BounceWaiting:
                // 스킵이 입력되었나?
                if (Master_SlotGameBase.instance.Variable.IsForceSkip()) {
                    _spreadBounceStatus = eSpreadBounceStatus.SkipContinuously;
                    // 부드럽게 정지
                }
                break;
                
            case eSpreadBounceStatus.SkipInBouncing:
                // 릴이 1개 멈추기 시작했으므로 즉시 스킵
                _spreadBounceStatus = eSpreadBounceStatus.SkipContinuously;
                break;
        }
    }
}
```

#### 스킵 트리거

```csharp
// Panel_Reel의 스킵 버튼 콜백
private void OnClickStopBtn() {
    // 모든 릴의 스킵 상태 확인
    for (int i = 0; i < ReelList.Length; i++) {
        Graphic_Reel reel = ReelList[i];
        
        if (reel.SpreadBounceStatus == eSpreadBounceStatus.BounceWaiting) {
            // 바운스 대기 중이면 즉시 스킵 신호
            reel.ForceStop();
        } else if (reel.SpreadBounceStatus == eSpreadBounceStatus.NormalBouncing) {
            // 아직 바운스 중이면 "SkipInBouncing" 표시 (릴이 멈추면 스킵)
            reel.SetSkipFlag();
        }
    }
}
```

---

## 9. 새 이벤트 타입 추가하기

### Step 1: EventSystem_Slot에 타입 등록

**파일**: `.agents/Dev_Folder_03/Assets/Slot/Default/02. Scripts/0. Share/Global/EventSystem_Slot.cs`

```csharp
public enum eSlotEventType {
    // ... 기존 이벤트들 ...
    
    #region 새로운 기능
    MyCustomEvent,           // 파라미터 없음
    MyCustomEventWithParam,  // 파라미터 있음
    #endregion
}
```

### Step 2: 이벤트 발행 (Master_SlotGameBase 또는 다른 곳)

```csharp
// 파라미터 없는 이벤트 발행
Master_SlotGameBase.instance.Event.CallEvent(
    eSlotEventType.MyCustomEvent
);

// 파라미터 1개
Master_SlotGameBase.instance.Event.CallEvent(
    eSlotEventType.MyCustomEventWithParam,
    "이벤트 데이터"
);
```

### Step 3: 이벤트 구독 (수신 쪽)

```csharp
public class MyFeatureUI : MonoBehaviour {
    
    private void Start() {
        // 등록
        Master_SlotGameBase.instance.Event.RegisterEvent(
            eSlotEventType.MyCustomEvent,
            OnMyCustomEvent
        );
        
        // 또는 파라미터 있는 버전
        Master_SlotGameBase.instance.Event.RegisterEvent<eSlotEventType, string>(
            eSlotEventType.MyCustomEventWithParam,
            OnMyCustomEventWithParam
        );
    }
    
    // 콜백 함수
    private void OnMyCustomEvent() {
        Debug.Log("내 이벤트 발생!");
    }
    
    private void OnMyCustomEventWithParam(string data) {
        Debug.Log($"파라미터: {data}");
    }
    
    // 정리
    private void OnDestroy() {
        Master_SlotGameBase.instance.Event.RemoveEvent(
            eSlotEventType.MyCustomEvent,
            OnMyCustomEvent
        );
        
        Master_SlotGameBase.instance.Event.RemoveEvent<eSlotEventType, string>(
            eSlotEventType.MyCustomEventWithParam,
            OnMyCustomEventWithParam
        );
    }
}
```

### Step 4: 이벤트 테스트

```csharp
// 테스트용 코드 (개발 중에만)
if (Input.GetKeyDown(KeyCode.T)) {
    Master_SlotGameBase.instance.Event.CallEvent(
        eSlotEventType.MyCustomEvent
    );
}
```

### 팁: 이벤트 체이닝

여러 이벤트를 연쇄적으로 발행:

```csharp
private void OnMyCustomEvent() {
    Debug.Log("Event 1 발생!");
    
    // 다음 이벤트 발행
    Master_SlotGameBase.instance.Event.CallEvent(
        eSlotEventType.NextEvent
    );
}
```

---

## 10. 설계 원칙

### 10-1. 단방향 데이터 흐름 (Unidirectional Data Flow)

**원칙**: Master → Panel → Graphic (위에서 아래로만)

```
Master_SlotGameBase (결정)
         ↓ 명령 (CallEvent, public 메서드)
Panel_Reel (조정)
         ↓ 명령
Graphic_Reel (실행)
         ↑ 피드백 (이벤트만)
         ↑
```

**위반하면 안 되는 예:**
```csharp
❌ Graphic_Reel에서 직접 Master.Variable 수정
❌ Panel_Reel이 Graphic_Reel의 내부 변수 강제로 바꾸기
❌ UI가 Master를 우회해서 Panel을 직접 제어
```

**올바른 방식:**
```csharp
✅ Graphic_Reel은 Event 발행만 함 → Master가 수신 후 Variable 수정
✅ Panel_Reel은 Graphic_Reel의 public 메서드만 호출
✅ 모든 상태 변경은 Master를 통해서만
```

### 10-2. Variable 패턴 (매번 스핀마다 초기화)

**원칙**: 새 스핀마다 Variable을 깨끗이 초기화

```csharp
// Bet() 호출 시
public virtual bool Bet() {
    Variable.Init();  // ← 중요! 이전 스핀 정보 리셋
    Variable.SetBetResult(result, rv);
    // ...
}
```

**왜?**
- 이전 스핀의 당첨액이 남아있으면 헷갈림
- 턴이 증가해도 초기 상태는 항상 동일
- 프리스핀 진입해도 깨끗한 상태에서 시작

### 10-3. 턴 기반 멀티스핀 (Turn-Based MultiSpin)

**원칙**: 프리스핀 등으로 여러 번 스핀해야 하면 "턴" 단위로 관리

```
1회 스핀 = 1 Turn
├─ Turn 0: 메인 스핀 (결과: 프리스핀 3회 획득)
├─ Turn 1: 프리스핀 #1
├─ Turn 2: 프리스핀 #2
└─ Turn 3: 프리스핀 #3 (최종 완료)
```

```csharp
public class Global_SlotVariable {
    protected int _currentTurn = 0;
    public int CurrentTurn {
        get => _currentTurn;
    }
    
    // 각 턴마다 호출
    public void Init(int turnCount = 0) {
        _currentTurn = turnCount;
        // 다른 런타임 상태들도 리셋
    }
}
```

**Select 이벤트의 턴 유지:**
```csharp
protected virtual void SelectResponse(JToken result) {
    int currentTurn = _variable.CurrentTurn;  // 턴 저장
    _variable.Init(currentTurn);  // ← 턴은 유지하고 나머지만 리셋
    _variable.SetBetResult(result, rv);
}
```

### 10-4. 이벤트 기반 느슨한 결합 (Event-Based Loose Coupling)

**원칙**: Master가 Panel/Graphic을 직접 제어하지 않기

```csharp
❌ 나쁜 예:
Master.Bet() {
    panel_reel.StopReel(0);     // 직접 호출
    panel_reel.PlayAnimation();  // 강한 결합
}

✅ 좋은 예:
Master.Bet() {
    Event.CallEvent(eSlotEventType.TryBet);  // 이벤트 발행
    // Panel_Reel이 이 이벤트를 구독하고 자기가 할 일을 알아서 함
}
```

**장점:**
- Panel_Reel 내부가 바뀌어도 Master 수정 불필요
- 여러 객체가 같은 이벤트를 구독 가능
- 추후 새 기능 추가가 쉬움

### 10-5. ExecutionOrder를 통한 초기화 순서 보장

```csharp
[DefaultExecutionOrder(-10001)]
public class Global_ResourceManager : MonoBehaviour {
    // 가장 먼저 실행: 심볼 풀 준비
}

[DefaultExecutionOrder(-10000)]
public class Master_SlotGameBase : MonoBehaviour {
    // 그 다음 실행: Master 싱글턴 등록 및 초기화
}

// 나머지 스크립트는 기본값 0
public class Panel_Reel : MonoBehaviour {
    // 마지막 실행: Master와 ResourceManager가 준비된 후
}
```

**이유:**
- ResourceManager가 먼저 준비 → Pool이 실제로 존재
- Master가 초기화 → instance가 등록됨
- Panel이 마지막 → Master.instance 접근 가능

---

## 부록: 자주 쓰는 코드 스니펫

### 현재 배팅액 조회
```csharp
long totalBet = Master_SlotGameBase.instance.Variable.GetTotalBetCoinValue();
```

### 현재 보유 돈 조회
```csharp
ulong currentMoney = Master_SlotGameBase.instance.player.m_PlayerData.GameMoney;
```

### 현재 턴의 결과 심볼
```csharp
string[] resultSymbols = Master_SlotGameBase.instance.Variable.GetResultReel(currentTurn);
```

### 당첨액
```csharp
long winAmount = Master_SlotGameBase.instance.Variable.CurrentWinAmount;
```

### 프리스핀 진입 확인
```csharp
if (Master_SlotGameBase.instance.Variable.FreeSpinCount > 0) {
    Debug.Log("프리스핀 진입!");
}
```

### 스핀 종료 (게임 끝내기)
```csharp
Master_SlotGameBase.instance.End();
```

---

**문서 작성일**: 2025-04-10  
**대상 버전**: Unity WebGL Slot Framework v1.0+  
**업데이트 필요시**: Master_SlotGameBase, Panel_Reel, EventSystem_Slot 변경 시
# Chapter 5: UI/패널/사운드 시스템

## 개요

이 장에서는 Unity WebGL 슬롯 게임의 **사용자 인터페이스(UI) 계층 구조, 패널 관리 체계, 사운드 재생 엔진**을 다룹니다. 
게임의 모든 시각적 요소(버튼, 팝업, 숫자 디스플레이)와 오디오 피드백이 어떻게 조직되고 작동하는지 이해할 수 있습니다.

---

## 1. UI 계층 구조 (비개발자를 위한 설명)

게임 화면의 모든 요소는 **계층적으로 구조화**되어 있습니다. 마치 종이를 겹쳐 놓듯이, 뒤쪽부터 앞쪽으로 쌓이는 방식입니다.

```
게임 화면 (Canvas)
│
├─ 게임 영역 (Reel과 심볼들)
│
├─ 하단 UI (Panel_SlotCommonUI) ─────────── 베팅, 스핀, 설정 버튼
│  ├─ 스핀 컨트롤 (Graphic_SpinControl)
│  ├─ 베팅 컨트롤 (Graphic_BetControl)
│  ├─ 플레이어 정보 (Graphic_PlayerControl)
│  ├─ 설정 (Graphic_SettingControl)
│  └─ 당첨 라인 표시 (Graphic_HitLineControl)
│
├─ 팝업 시스템 (Panel_Popup) ──────────── 확인/취소 팝업들
│  ├─ 버튼 팝업 (1개 또는 2개 버튼)
│  └─ 자동 닫기 팝업 (시간 경과 후 자동 닫힘)
│
└─ 독립 패널들
   ├─ 베팅 상세 설정 (Panel_BetDetail)
   ├─ 자동 스핀 팝업 (Panel_AutoSpinPopup)
   ├─ 설정 메뉴 (Panel_Setting)
   └─ 페이 테이블 (Panel_PayTable)
```

**핵심 개념:**
- **z-depth(깊이)**: 화면에서 어느 요소가 앞에 나타나는지 결정. 더 뒤쪽은 숨겨짐.
- **Sibling Order(형제 순서)**: Unity에서 깊이를 제어하는 방식. 숫자가 클수록 앞에 표시됨.

---

## 2. 패널 생명주기 (Panel Lifecycle)

모든 패널과 팝업은 다음과 같은 생명주기를 따릅니다.

### 2.1 기본 상태 전환

```
[숨겨짐 상태]
    ↓ Show() 호출
[전환 애니메이션 재생]
    ↓
[표시됨 상태] ← _isPopUpShow = true
    ↓ Hide() 호출
[퇴장 애니메이션 재생]
    ↓
[숨겨짐 상태] ← _isPopUpShow = false
```

### 2.2 코드 예시

```csharp
// 팝업 표시 (중복 호출 방지됨)
if (_isPopUpShow == false) {
    myPopup.Show(() => {
        Debug.Log("팝업 표시 완료");
    });
}

// 팝업 숨김 (중복 호출 방지됨)
if (_isPopUpShow == true) {
    myPopup.Hide(() => {
        Debug.Log("팝업 숨김 완료");
    });
}

// 토글 (열고 닫기 반복)
myPopup.Toggle();
```

### 2.3 중요한 세부사항

**중복 진입 차단:**
```csharp
public virtual void Show(UnityAction callback = null) {
    if (true == _isPopUpShow) {
        return;  // 이미 표시 중이면 다시 호출 무시
    }
    _isPopUpShow = true;
    ShowAnimation(callback);
}
```

**z-depth 관리 (Sibling Order):**
```csharp
// 팝업을 가장 위에 표시 (z-depth 최대)
transform.SetAsLastSibling();

// 팝업을 가장 아래에 배치 (특수 상황)
transform.SetAsFirstSibling();
```

### 2.4 팝업 스택 관리

현재 설계는 **완전한 스택 구현 없이 sibling order로 관리**합니다.

**알려진 제약:**
- 여러 팝업이 동시에 열릴 때, 가장 위의 팝업(sibling index가 큰)만 ESC 키로 닫힘
- 팝업 닫힘 순서가 예측 불가능할 수 있음

**Escape 키 처리:**
```csharp
protected virtual void InputEscape() {
    // 현재 팝업이 표시 중이고, 가장 앞(sibling 기준)에 있는 경우만 닫힘
    if (_isPopUpShow && transform.GetSiblingIndex() == transform.parent.childCount - 1) {
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.InputEscapeEnd);
        Hide();
    }
}
```

**모든 팝업 강제 닫기:**
```csharp
// AllClosePopup 이벤트 발행하면 모든 팝업 즉시 닫힘
Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.AllClosePopup);
```

---

## 3. 팝업 애니메이션 8가지 타입

팝업이 나타나고 사라질 때 **다양한 애니메이션 효과**를 제공합니다.

### 3.1 애니메이션 타입 목록

| 타입 | 설명 | 사용 시기 |
|------|------|----------|
| `None` | 애니메이션 없음. 즉시 나타남/사라짐 | 시스템 팝업 |
| `Bounce` | 튀어나오는 느낌. 0→1.1→1 스케일 변화 | 알림 팝업 |
| `CuteBounce` | 회전+튕김. 회전하면서 튀어나옴 | 특수 알림 |
| `FromBottom` | 아래에서 위로 슬라이드 | 옵션 패널 |
| `FadeInOut` | 서서히 나타남/사라짐 (투명도 변화) | 부드러운 전환 |
| `RightToLeft` | 오른쪽에서 왼쪽으로 슬라이드 | 메뉴 |
| `LeftToRight` | 왼쪽에서 오른쪽으로 슬라이드 | 메뉴 |
| `BottomToUp` | 아래에서 위로 슬라이드 | 선택 팝업 |

### 3.2 코드 예시

```csharp
public class MyCustomPopup : Graphic_SimplePopUp {
    protected override void Awake() {
        base.Awake();
        
        // Inspector에서 설정 또는 코드로 지정
        popUpAnimationType = PopUpAnimationType.Bounce;
    }
}

// 특정 위치에서 팝업 표시
myPopup.SetTargetPos(new Vector2(100, 200));
myPopup.Show();
```

### 3.3 애니메이션 타이밍

**Show 애니메이션:**
- `Bounce`: 0.2초 확대 → 0.1초 정상 크기 = **총 0.3초**
- `FadeInOut`: **0.5초 페이드**
- `FromBottom`: **0.5초 슬라이드**

**Hide 애니메이션:**
- Show와 대칭적으로 작동하며, 같은 시간이 소요됨

---

## 4. 바텀 UI 이벤트 맵 (Panel_SlotCommonUI)

바텀 UI는 게임 로직과 UI를 연결하는 **이벤트 중추(event hub)**입니다. 30개 이상의 이벤트를 수신/발행합니다.

### 4.1 주요 이벤트 분류

#### 게임 상태 변화
| 이벤트 | 설명 | 발행 시점 |
|--------|------|----------|
| `OnInitialized` | 게임 초기화 완료 | 게임 시작 시 |
| `OnSpinStart` | 스핀 시작 | "스핀" 버튼 클릭 |
| `OnAllSpinEnd` | 모든 스핀 종료 | 결과 확정 후 |
| `OnCanSkipSpin` | 스킵 가능 상태 | 스핀 중 특정 시점 |
| `OnSkipStopComplete` | 스킵 완료 | 스킵 애니메이션 끝 |

#### 베팅 제어
| 이벤트 | 설명 | 발행 시점 |
|--------|------|----------|
| `OnUpdateTotalBet` | 전체 베팅액 변경 | 베팅 설정 변경 |
| `OnChangeBPL` | BPL(라인당 베팅액) 변경 | +/- 버튼 클릭 |
| `OnChangeCoinValue` | 코인 값 변경 | 코인 단위 변경 |
| `OnUpdateTotalBetBtn` | 베팅 버튼 UI 갱신 | 베팅 변경 후 |

#### 자동 스핀
| 이벤트 | 설명 | 발행 시점 |
|--------|------|----------|
| `TryStartAuto` | 자동 스핀 시도 | "자동 재생" 버튼 |
| `OnUpdateAuto` | 자동 스핀 진행 | 스핀마다 |
| `OnUpdateAutoCount` | 자동 스핀 횟수 갱신 | 스핀 후 |
| `OnUpdateAutoSpinReset` | 자동 스핀 리셋 | 자동 스핀 종료 |
| `AutoSpinRestore` | 자동 스핀 복원 | 설정 변경 후 |

#### 당첨 표시
| 이벤트 | 설명 | 발행 시점 |
|--------|------|----------|
| `ShowWinArea` | 당첨 라인 강조 표시 | 당첨 발생 |
| `WinDescription` | 당첨 정보 표시 | 당첨 처리 중 |
| `ShowBigwinPopup` | 빅윈 팝업 표시 | 빅윈 판정 |
| `EndBigwinPopup` | 빅윈 팝업 종료 | 빅윈 애니메이션 끝 |
| `FreeSpinEnd` | 프리스핀 종료 | 프리스핀 모두 사용 |

#### 팝업/UI 제어
| 이벤트 | 설명 | 발행 시점 |
|--------|------|----------|
| `ShowAutoSpinPopup` | 자동 스핀 설정 팝업 | "자동 재생" 클릭 |
| `AllClosePopup` | 모든 팝업 닫기 | 스핀 또는 베팅 |
| `InputEscape` | ESC 키 입력 | ESC 키 누름 |
| `ShowBuyFeaturePopup` | 피처 구매 팝업 | 피처 구매 옵션 |

#### 버튼 상태 제어
| 이벤트 | 설명 | 발행 시점 |
|--------|------|----------|
| `OnUpdateButtonState` | 버튼 상태 변경 | 게임 상태 변화 |
| `OnClickSpinBtn` | 스핀 버튼 클릭 | 버튼 터치 |
| `OnClickMenuPanel` | 메뉴 패널 클릭 | 메뉴 버튼 |

### 4.2 버튼 상태 머신

```csharp
public enum eButtonState_Slot {
    None,      // 상태 미정
    CanSpin,   // 스핀 가능
    CanSkip,   // 스킵 가능
    Spinning,  // 스핀 진행 중
    // ... 기타 상태
}
```

상태 변경 흐름:
```
[CanSpin] → 스핀 버튼 클릭
   ↓
[Spinning] → 스핀 진행 중
   ↓
[CanSkip] (선택적) → 스킵 가능
   ↓
[CanSpin] → 결과 확정
```

---

## 5. 사운드 채널 구조 (Global_Sound)

사운드 시스템은 **5개의 독립적인 오디오 채널**을 사용합니다. 각 채널은 특정 목적으로 설계되었습니다.

### 5.1 채널 구성

```csharp
public class Global_Sound : MonoBehaviour {
    [SerializeField] protected AudioSource ambientPlayer;      // 배경 음향 (루프)
    [SerializeField] protected AudioSource[] bgmPlayer;        // BGM (배경음악, 링 버퍼)
    [SerializeField] protected AudioSource[] sfxPlayer;        // SFX (단발성 효과음, 링 버퍼)
    [SerializeField] protected AudioSource[] hpePlayer;        // HPE (중요한 효과음, 루프 지원)
    [SerializeField] protected AudioSource[] voicePlayer;      // 음성 (인물 음성, 링 버퍼)
}
```

### 5.2 각 채널의 역할과 사용법

#### A. Ambient Player (배경 음향)
**용도:** 지속적인 배경 환경음(새 우는 소리, 바람 소리 등)

```csharp
// 사용 방법: SoundLibraryWithAmbient를 상속받은 클래스에서
public class SoundLibrary_HoneyBeeFestival : SoundLibraryWithAmbient {
    [SerializeField] AudioClip ambientClip;
    
    public AudioClip GetAmbientClip() {
        return ambientClip;
    }
}

// Awake 시 자동으로 등록되고 루프 재생 시작
protected virtual void Awake() {
    Global_Sound.RegisterLocalLibrary(this);  // ambientClip이 자동 시작
}
```

#### B. BGM Player (배경음악)
**용도:** 메인 게임 음악. **링 버퍼 구조**로 2개 채널을 번갈아 사용하여 끊김 없는 크로스페이드 구현

**구조:**
```
bgmPlayer[0] ← 현재 재생
bgmPlayer[1] ← 다음 재생될 곡 로드 (크로스페이드)
```

```csharp
// BGM 재생 (enum으로 참조)
Master_SlotGameBase.instance.Sound.PlayBGM(eSlot_Sound.BGM_Normal);

// 기존 코드 확인: 중복 호출은 자동 방지
if ((_currentBGM == null ? -1 : Convert.ToInt32(_currentBGM)) 
    == Convert.ToInt32(index)) {
    return;  // 같은 BGM이면 다시 재생하지 않음
}
```

#### C. SFX Player (단발성 효과음)
**용도:** 버튼 클릭, 심볼 회전, 당첨 소리 등 짧은 음성. 동시에 여러 개 재생 가능

```csharp
// SFX 재생 (링 버퍼로 자동 순환)
Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFW_SH_MouseClick);

// SFX 재생 + BGM 자동 감소 (페이드)
Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFX_NM_NormalCoinUp, 
    fadeBGM: true);
    // fadeBGM=true일 때: 효과음 재생 중 BGM 볼륨을 0.2로 낮춤
    // 효과음 끝나면 자동으로 원래 볼륨으로 복원
```

#### D. HPE Player (고우선순위 효과음)
**용도:** 길고 중요한 효과음(잭팟 차임, 당첨 환호음 등). **루프 가능하며 외부 제어 가능**

**특징:**
- `PlayHPE()`: 한 번만 재생
- `PlayLoopHPE()`: 루프 재생 (수동 정지 필요)
- 반환값: `Data_SoundID` 구조체로 나중에 정지 가능

```csharp
// 1. 한 번만 재생하는 HPE
Master_SlotGameBase.instance.Sound.PlayHPE(eSlot_Sound.MAGNETJACKPOTCHANCE);

// 2. 루프 재생 (나중에 수동으로 정지 필요)
Data_SoundID loopId = Master_SlotGameBase.instance.Sound.PlayLoopHPE(
    eSlot_Sound.SFX_NM_NormalSpinLooping,
    fadeBGM: true  // BGM을 자동으로 줄임
);

// 3. 나중에 루프 정지
Master_SlotGameBase.instance.Sound.StopHPE(loopId);
// → fadeBGM이 true였다면 자동으로 BGM 복원됨
```

#### E. Voice Player (음성)
**용도:** 인물 음성, 나레이션

```csharp
// 보이스 재생
Master_SlotGameBase.instance.Sound.PlayVoice(eSlot_Sound.Voice_BigWin);

// BGM 감소 옵션
Master_SlotGameBase.instance.Sound.PlayVoice(
    eSlot_Sound.Voice_SuperWin,
    fadeBGM: true
);
```

### 5.3 데이터 구조

```csharp
public struct Data_SoundID {
    public int id;                      // HPE 채널 인덱스 (-1이면 무효)
    public bool fadeBGM;                // BGM 페이드 여부
    public Coroutine fadeTimerRoutine;  // 페이드 타이머 코루틴 참조
}
```

### 5.4 음량 제어

```csharp
// 전체 음량 설정 (0~100)
Master_SlotGameBase.instance.Sound.SetVolume(80);

// 채널별 활성화/음소거
Master_SlotGameBase.instance.Sound.SetActiveBGM(true);    // BGM 활성화
Master_SlotGameBase.instance.Sound.SetActiveSFX(false);   // SFX 음소거
Master_SlotGameBase.instance.Sound.SetActiveVOICE(true);  // 음성 활성화
```

### 5.5 PlayerPrefs 자동 저장

```csharp
// Awake에서 자동 로드
isBgmMute = (PlayerPrefs.HasKey("Music") ? PlayerPrefs.GetInt("Music") == 0 : false);
isSfxMute = (PlayerPrefs.HasKey("Sound") ? PlayerPrefs.GetInt("Sound") == 0 : false);

// 사용자 설정 변경 시 자동 저장
// → UI 설정 패널에서 SetActiveBGM/SetActiveSFX 호출 시 함께 저장됨
```

---

## 6. BGM 크로스페이드 & HPE 사용 패턴

### 6.1 BGM 크로스페이드 메커니즘

**문제:** 게임 중 BGM을 바꿀 때 "뚝" 하고 끊기는 불편함 → **크로스페이드(Cross-Fade)로 해결**

**작동 원리:**
```
시간 →
bgmPlayer[0] ▓▓▓▓▓░░░░░  (기존 BGM, 볼륨 감소)
bgmPlayer[1] ░░░░░▓▓▓▓▓  (새 BGM, 볼륨 증가)
             ↑
          교차점 (자연스러운 전환)
```

```csharp
private void PlayBGM(AudioClip clip) {
    // 이전 BGM 중지
    if (currentBgmPlayerIndex != -1) {
        bgmPlayer[currentBgmPlayerIndex].Stop();
    }
    
    // 다음 플레이어로 순환 (0→1→0→1...)
    currentBgmPlayerIndex = (currentBgmPlayerIndex + 1) % bgmPlayer.Length;
    
    // 새 BGM 재생
    bgmPlayer[currentBgmPlayerIndex].clip = clip;
    bgmPlayer[currentBgmPlayerIndex].Play();
}
```

### 6.2 HPE + BGM 페이드 패턴

**시나리오:** 당첨금 상승 효과음(HPE)이 재생될 때 BGM을 자동으로 줄였다가, 효과음 끝나면 복원

```csharp
// 1단계: HPE 루프 시작 + BGM 페이드
Data_SoundID coinUpId = Master_SlotGameBase.instance.Sound.PlayLoopHPE(
    eSlot_Sound.SFX_NM_NormalCoinUp,
    fadeBGM: true
);
// 이 시점: BGM 볼륨 → 0.2 (fadedBgmVolume)
// fadeRequestCount = 1

// 2단계: 당첨금 카운트업 애니메이션 진행
// (수 초 동안 숫자가 올라감)

// 3단계: 애니메이션 완료, HPE 종료
Master_SlotGameBase.instance.Sound.StopHPE(coinUpId);
// 이 시점: BGM 볼륨 자동 복원 → maxBgmVolume (1.0)
```

**내부 작동:**
```csharp
private int fadeRequestCount = 0;

// HPE 시작 시
private void ManualFadeOutBgm() {
    fadeRequestCount++;  // 1
    if (fadeRequestCount == 1) {
        StartCoroutine(FadeBgmRoutine());  // BGM 페이드 시작
    }
}

// HPE 종료 시
public void StopHPE(Data_SoundID info) {
    hpePlayer[info.id].Stop();
    
    if (info.fadeBGM) {
        ManualFadeInBgm();  // fadeRequestCount--
    }
}

// 페이드 복원 로직
private void ManualFadeInBgm() {
    fadeRequestCount--;  // 0
    if (fadeRequestCount == 0) {
        StartCoroutine(FadeBgmRoutine());  // BGM 원래 볼륨으로 복원
    }
}
```

### 6.3 중첩된 HPE 처리

**만약 여러 HPE가 동시에 재생된다면?**

```csharp
// 첫 번째 HPE (루프)
Data_SoundID id1 = Sound.PlayLoopHPE(Sound1, fadeBGM: true);
// fadeRequestCount = 1, BGM 페이드 시작

// 두 번째 HPE (루프)
Data_SoundID id2 = Sound.PlayLoopHPE(Sound2, fadeBGM: true);
// fadeRequestCount = 2, BGM 이미 페이드 중 (추가 변화 없음)

// 첫 번째 종료
Sound.StopHPE(id1);
// fadeRequestCount = 1, BGM 여전히 페이드 상태 (id2 진행 중)

// 두 번째 종료
Sound.StopHPE(id2);
// fadeRequestCount = 0, BGM 마지막으로 복원
```

---

## 7. 새 사운드 추가하는 법 (SoundLibrary 확장)

### 7.1 단계별 가이드

**Step 1: Enum에 새 사운드 추가**

```csharp
// SoundLibrary.cs의 eSlot_Sound enum
public enum eSlot_Sound {
    // 기존...
    
    #region 새로운 카테고리
    SFX_CUSTOM_MyNewSound,      // ← 추가
    SFX_CUSTOM_AnotherSound,    // ← 추가
    #endregion
    
    DEFALUTSOUND_LENGTH         // 반드시 마지막
}
```

**주의:** `DEFALUTSOUND_LENGTH`는 enum의 총 개수를 나타내므로 마지막에 유지해야 합니다.

**Step 2: 게임별 SoundLibrary 클래스 수정**

```csharp
// SoundLibrary_MyGame.cs
public class SoundLibrary_MyGame : SoundLibrary {
    [SerializeField] protected AudioClip[] defaultClips;
    
    public override AudioClip[] GetClips() {
        return defaultClips;
    }
}
```

Inspector에서:
- `defaultClips` 배열 크기를 `eSlot_Sound.DEFALUTSOUND_LENGTH` 값으로 설정
- 각 인덱스에 대응하는 AudioClip 할당

**예시:**
```
defaultClips[0] = BGM_Stay (enum 값 0)
defaultClips[1] = BGM_Normal (enum 값 1)
...
defaultClips[N] = SFX_CUSTOM_MyNewSound (새로 추가한 enum 값)
...
```

**Step 3: 코드에서 사용**

```csharp
// 어디서든 사용 가능
Master_SlotGameBase.instance.Sound.PlaySFX(eSlot_Sound.SFX_CUSTOM_MyNewSound);
```

### 7.2 배경음 (Ambient) 추가

```csharp
// SoundLibrary.cs의 추상 클래스
public abstract class SoundLibraryWithAmbient : SoundLibrary {
    [Header("Ambient")]
    [SerializeField] AudioClip ambientClip;  // ← 배경음
    
    public AudioClip GetAmbientClip() {
        return ambientClip;
    }
}

// 게임별 구현
public class SoundLibrary_MyGame : SoundLibraryWithAmbient {
    // ambientClip은 자동으로 Inspector에 노출됨
    // Awake 시 자동으로 등록되고 루프 재생 시작
}
```

### 7.3 주의사항

**인덱스 불일치 위험:**
```csharp
// ❌ 나쁜 예: enum과 배열 순서가 다름
public enum eSlot_Sound {
    BGM_Stay,          // 0
    BGM_Normal,        // 1
    SFX_Click,         // 2
    SFX_NewSound,      // 3  ← 새로 추가
}

// 배열 할당할 때 실수
defaultClips[0] = bgm_stay;
defaultClips[1] = bgm_normal;
defaultClips[2] = sfx_click;
// defaultClips[3] 비어있음 → 재생 시 null reference error!

// ✅ 좋은 예: 명시적으로 확인
defaultClips[(int)eSlot_Sound.SFX_NewSound] = myNewClip;
```

---

## 8. 당첨금 숫자 카운트업 (Graphic_NumericText)

### 8.1 개념

당첨금이 발생했을 때, 숫자가 천천히 올라가는 **카운트업 애니메이션**을 담당합니다.
```
시작: 1,000 크레딧
    ↓
애니메이션: 1,200 → 1,400 → ... → 5,000 크레딧
    ↓
종료: 5,000 크레딧 (멈춤)
```

### 8.2 핵심 메서드

#### A. SetTextWithoutAnim(long) - 즉시 설정

```csharp
// 애니메이션 없이 숫자 즉시 표시
graphic_NumericText.SetTextWithoutAnim(10000);
// 결과: UI 텍스트 = "10,000"
```

**사용 시기:**
- 게임 시작 시 초기 크레딧 표시
- 자동 카운트업 중 외부 개입 시

#### B. AddText(long, SlotWinInfo, callback) - 코루틴 카운트업

```csharp
// 기존 숫자에 1000을 더함 (애니메이션과 함께)
SlotWinInfo winInfo = new SlotWinInfo {
    payvalue = 100,          // 배수 (1배, 2배, ...)
    HitFeature = false,      // 피처 당첨 여부
    BigWinIndex = 0,         // 0=일반승, 1=빅윈, 2=메가윈 등
};

graphic_NumericText.AddText(
    targetNumber: 1000,      // 크레딧 수
    wininfo: winInfo,        // 게임 정보
    onEndFunc: (info) => {   // 콜백: 카운트업 완료 후
        Debug.Log("카운트업 완료!");
    }
);
```

**카운트업 시간 계산:**
```
기본 시간 = (증가액 × payvalue) / 게임의 배속계수

예시:
- 증가액 10,000, payvalue=100, 배속=1
- 계산: 10,000 × 100 / 100 = 10,000ms = 약 10초

- 빅윈인 경우 (BigWinIndex ≠ 0)
- 시간 / 3 = 3배 빠른 속도로 표시
```

#### C. SetLinearText(long, float, SlotWinInfo, callback) - 시간 고정 카운트업

```csharp
// 정확히 5초 내에 5000을 더함
graphic_NumericText.SetLinearText(
    targetNumber: 5000,
    targetTime: 5.0f,        // 정확히 5초
    winInfo: null,
    onEndFunc: (info) => {
        Debug.Log("5초 내 카운트업 완료!");
    }
);
```

**사용 시기:**
- 당첨금 상승 애니메이션의 정확한 타이밍 제어 필요
- 다른 UI 애니메이션과의 동기화

### 8.3 실제 사용 예시

```csharp
// 당첨 발생 시 콜백
void OnWinEvent(SlotWinInfo winInfo) {
    long winAmount = 1000;  // 당첨액: 1000 크레딧
    
    // 단계 1: 효과음 재생
    Master_SlotGameBase.instance.Sound.PlaySFX(
        eSlot_Sound.SFX_NM_NormalCoinUp,
        fadeBGM: true
    );
    
    // 단계 2: 당첨금 카운트업
    graphic_NumericText.AddText(
        winAmount,
        winInfo,
        onEndFunc: (info) => {
            // 단계 3: 카운트업 완료 후
            Master_SlotGameBase.instance.Sound.PlaySFX(
                eSlot_Sound.SFX_NM_NormalCoinUpEnd
            );
            Debug.Log($"당첨금 {winAmount} 크레딧 추가 완료");
        }
    );
}
```

### 8.4 숫자 포맷팅

```csharp
// 내부 동작: CommaString()으로 자동 포맷팅
_currentNumber = 1000000;
SetText(CommaString(1000000, OnlyKRData));  // "1,000,000" 표시

// OnlyKRData 옵션
// = true: 한국 단위 사용 (만, 억 등)
// = false: 쉼표 단위 사용 (1,000,000)
```

### 8.5 진행 상태 확인

```csharp
// 카운트업 중인지 확인
if (graphic_NumericText.IsAnimation()) {
    Debug.Log("카운트업 진행 중");
} else {
    Debug.Log("카운트업 완료 또는 미시작");
}

// 현재 표시 숫자 확인
long currentDisplay = graphic_NumericText.CurrentNumber();

// 목표 숫자 확인
long targetDisplay = graphic_NumericText.TargetNumber;
```

### 8.6 카운트업 중단

```csharp
// 진행 중인 카운트업을 즉시 완료
graphic_NumericText.StopAnimation();
// → 목표 숫자로 즉시 변경
```

---

## 9. WebGL 오디오 특이사항

### 9.1 브라우저 Focus/Blur 처리

웹 기반 게임은 **탭 전환**에 따라 오디오 상태를 제어해야 합니다.

```csharp
#if UNITY_WEBGL
    // 웹 빌드일 때만 컴파일됨
    
    // 브라우저 탭이 활성화될 때
    private void OnEnablePage() {
        // 모든 BGM 재개
        for (int i = 0; i < bgmPlayer.Length; i++) {
            bgmPlayer[i].UnPause();
            bgmPlayer[i].mute = isBgmMute;  // 사용자 설정 복원
        }
        
        // 모든 SFX 재개
        for (int i = 0; i < sfxPlayer.Length; i++) {
            sfxPlayer[i].UnPause();
            sfxPlayer[i].mute = isSfxMute;
        }
        
        // HPE도 재개
        for (int i = 0; i < hpePlayer.Length; i++) {
            hpePlayer[i].UnPause();
        }
        
        isPause = false;
        Debug.Log("페이지 활성화 → 사운드 재생");
    }
    
    // 브라우저 탭이 비활성화될 때
    private void OnDisablePage() {
        // 모든 오디오 일시정지
        for (int i = 0; i < bgmPlayer.Length; i++) {
            bgmPlayer[i].Pause();      // 음악 멈춤
            bgmPlayer[i].mute = true;  // 음소거
        }
        
        for (int i = 0; i < sfxPlayer.Length; i++) {
            sfxPlayer[i].Pause();
            sfxPlayer[i].mute = true;
        }
        
        for (int i = 0; i < hpePlayer.Length; i++) {
            hpePlayer[i].Pause();
            hpePlayer[i].mute = true;
        }
        
        isPause = true;
        Debug.Log("페이지 비활성화 → 사운드 일시정지");
    }
#endif
```

**이벤트 등록:**
```csharp
private void Awake() {
    #if UNITY_WEBGL
        Master_SlotGameBase.instance.Event.RegisterEvent(
            eSlotEventType.Web_EnablePage,   // 탭 활성화
            OnEnablePage
        );
        Master_SlotGameBase.instance.Event.RegisterEvent(
            eSlotEventType.Web_DisablePage,  // 탭 비활성화
            OnDisablePage
        );
    #endif
}
```

### 9.2 iOS AudioContext Unlock

**문제:** iOS 사파리에서는 사용자 상호작용(터치) 후에만 오디오 재생 가능

**해결:** Unity 2021+ 자동 처리
```csharp
// Unity가 자동으로 처리함
// → 첫 터치 시 AudioContext 자동 unlock
// → 개발자가 추가 코드 작성할 필요 없음
```

만약 수동으로 처리해야 한다면:
```csharp
// 첫 터치 시 호출
private void OnFirstTouch() {
    // iOS에서는 이 후부터 오디오 재생 가능해짐
}
```

### 9.3 웹 환경에서의 주의사항

| 상황 | 처리 방법 |
|------|----------|
| 탭 전환 시 오디오 끊김 | `OnDisablePage()` 자동 처리 |
| 폰 음소거 설정 | OS 설정으로 결정 (게임에서 제어 불가) |
| 네트워크 지연 | AudioClip 프리로드 권장 |
| 메모리 제약 | 장시간 루프 HPE 주의 |

---

## 10. 알려진 이슈 & 개선 방안

### 10.1 팝업 스택 미구현

**문제:**
```
팝업1, 팝업2, 팝업3을 순서대로 열었을 때
→ ESC 키로 팝업1을 닫고 싶지만, 팝업3(가장 위)만 닫힘
→ "팝업이 안 닫혀"라는 사용자 불만 발생
```

**현재 구조:**
```csharp
// Sibling order 기반 (불완전)
if (_isPopUpShow && transform.GetSiblingIndex() == transform.parent.childCount - 1) {
    Hide();  // 가장 위의 팝업만 닫힘
}
```

**개선 방안:**
```csharp
// 개선 1: 스택 구현
private static Stack<Graphic_SimplePopUp> popupStack = new Stack<Graphic_SimplePopUp>();

public virtual void Show(UnityAction callback = null) {
    if (_isPopUpShow) return;
    _isPopUpShow = true;
    popupStack.Push(this);  // 스택에 추가
    ShowAnimation(callback);
}

public virtual void Hide(UnityAction callback = null) {
    if (_isPopUpShow == false) return;
    _isPopUpShow = false;
    if (popupStack.Peek() == this) {
        popupStack.Pop();  // 스택에서 제거
    }
    HideAnimation(callback);
}

// ESC 키: 항상 최상단 팝업만 닫음 (올바른 동작)
private void InputEscape() {
    if (popupStack.Count > 0 && popupStack.Peek().IsPopUpShow) {
        popupStack.Peek().Hide();
    }
}
```

### 10.2 eSlot_Sound Enum 인덱스 불일치

**문제:**
```csharp
// 개발자가 실수로 enum 순서를 바꿈
public enum eSlot_Sound {
    BGM_Stay,
    BGM_Normal,
    SFX_NewSound,   // ← 삽입 (기존 순서 변경)
    SFX_Click,
}

// 하지만 배열은 여전히 old order
defaultClips = [bgm_stay, bgm_normal, sfx_click];
//             [0]       [1]         [2]

// 결과: eSlot_Sound.SFX_Click (enum 값 3) 재생 시도
//      → defaultClips[3]은 없음! null reference error
```

**개선 방안:**

```csharp
// 명시적 할당 (인덱스 명확히)
[SerializeField] protected AudioClip[] defaultClips;

public override AudioClip[] GetClips() {
    // Enum 값과 배열 인덱스 검증
    Debug.Assert(
        defaultClips.Length >= (int)eSlot_Sound.DEFALUTSOUND_LENGTH,
        $"SoundLibrary 배열 크기 부족: {defaultClips.Length} < {(int)eSlot_Sound.DEFALUTSOUND_LENGTH}"
    );
    
    return defaultClips;
}

// 또는: Dictionary 사용 (더 안전)
private Dictionary<eSlot_Sound, AudioClip> soundMap;

public override AudioClip[] GetClips() {
    soundMap = new Dictionary<eSlot_Sound, AudioClip> {
        { eSlot_Sound.BGM_Stay, bgm_stay },
        { eSlot_Sound.BGM_Normal, bgm_normal },
        { eSlot_Sound.SFX_Click, sfx_click },
        // enum 추가해도 명시적으로 할당
    };
    
    return soundMap.Values.ToArray();
}
```

### 10.3 Panel_ShareUI 설계 원칙 위반

**문제:**
```csharp
// Panel_ShareUI.cs에서 직접 참조 (나쁜 설계)
public class Panel_ShareUI : MonoBehaviour {
    void OnShareClick() {
        Master_MegaWaySlot.instance.DoSomething();  // 직접 의존
    }
}
```

**문제점:**
- Panel이 특정 게임 클래스에 종속됨
- 코드 재사용 불가능
- 유지보수 어려움 (Master_MegaWaySlot 변경 시 Panel도 수정)

**개선 방안:**

```csharp
// 1. 이벤트 기반으로 변경
public class Panel_ShareUI : MonoBehaviour {
    void OnShareClick() {
        // 이벤트 발행 (구체적인 구현은 외부에 맡김)
        Master_SlotGameBase.instance.Event.CallEvent(eSlotEventType.OnShare);
    }
}

// 2. 게임별 구현
public class MegaWaySlot_Handler {
    void Awake() {
        Master_SlotGameBase.instance.Event.RegisterEvent(
            eSlotEventType.OnShare,
            OnShareRequested
        );
    }
    
    void OnShareRequested() {
        // MegaWay 특화 로직만 여기에
        Master_MegaWaySlot.instance.DoSomething();
    }
}
```

**이점:**
- Panel은 이벤트만 발행 (재사용 가능)
- 각 게임에서 자신의 로직 구현
- 느슨한 결합(Loose Coupling)

### 10.4 당첨 카운트업 시간 계산의 복잡성

**문제:**
```csharp
// 여러 변수가 섞여 계산됨
_animationTime = value / speedUp;  // speedUp = totalBet / bigwinSpeed
if (winInfo.BigWinIndex != 0) {
    _animationTime /= bigwinTextSpeed;  // 3배 빠름
}
if (_animationTime > 6f && winInfo.BigWinIndex == 0) {
    _animationTime = 6f;  // 최대 6초
}
```

**개선 방안:**

```csharp
protected float CalculateCountUpTime(long amount, SlotWinInfo info) {
    // 기본 시간 계산
    float baseTime = (float)amount / 1000;  // 1000크레딧 = 1초
    
    // 빅윈 배속 적용
    if (info?.BigWinIndex != 0) {
        baseTime /= 3f;  // 3배 빠름
    }
    
    // 범위 제한
    float minTime = 0.5f;
    float maxTime = 6.0f;
    
    return Mathf.Clamp(baseTime, minTime, maxTime);
}
```

---

## 11. 체크리스트: 새 UI/패널/사운드 추가 시

새로운 UI 요소나 사운드를 추가할 때 확인 사항:

### UI 패널 추가
- [ ] `Graphic_SimplePopUp` 또는 `Graphic_PopUp` 상속
- [ ] `popUpAnimationType` 선택 (8가지 중)
- [ ] `animationTarget` 할당
- [ ] Dim 필요시 `dimObject` 할당
- [ ] 이벤트 리스너 등록 (필요시)
- [ ] z-depth (sibling order) 테스트

### 사운드 추가
- [ ] `eSlot_Sound` enum에 항목 추가
- [ ] 게임별 `SoundLibrary` 배열 크기 증가
- [ ] AudioClip 할당 (enum 인덱스와 일치)
- [ ] 배경음인 경우 `SoundLibraryWithAmbient` 사용
- [ ] 테스트 (정상 재생 확인)

### 카운트업 숫자 추가
- [ ] `Graphic_NumericText` 컴포넌트 할당
- [ ] `AddText()` 또는 `SetLinearText()` 호출 위치 정의
- [ ] 콜백 함수 구현 (필요시)
- [ ] 숫자 포맷 확인 (쉼표, 한국 단위 등)

### 크로스플랫폼 체크
- [ ] `#if UNITY_WEBGL` 조건 확인
- [ ] WebGL 빌드 시 오디오 동작 검증
- [ ] 모바일 화면 크기에서 UI 배치 확인

---

## 요약

| 항목 | 핵심 |
|------|------|
| **UI 계층** | Canvas 기반, sibling order로 z-depth 관리 |
| **패널 생명주기** | Show/Hide + 중복 호출 방지 |
| **팝업 애니메이션** | 8가지 타입 (Bounce, Fade, Slide 등) |
| **바텀 UI 이벤트** | 30개+ 이벤트로 게임 로직과 UI 연결 |
| **사운드 채널** | 5개 (Ambient, BGM, SFX, HPE, Voice) |
| **BGM 크로스페이드** | 링 버퍼로 끊김 없는 전환 |
| **HPE + 페이드** | 루프 사운드 + 자동 BGM 감소 |
| **카운트업** | Coroutine 기반 숫자 애니메이션 |
| **WebGL** | Focus/Blur 자동 처리, iOS 터치 unlock |
| **알려진 이슈** | 팝업 스택, enum 인덱스, 설계 위반 |

이 장의 시스템을 이해하면, **모든 게임의 UI와 사운드를 일관되게 구현 및 확장**할 수 있습니다.
# Chapter 6: 게임별 모듈 분석 & 신규 게임 추가 가이드

## Part A: 게임별 상세 분석

### A-1. FiveBeastsOfMyth (MegaWay 슬롯)

#### 📱 비개발자 관점: 게임 플레이 설명

**FiveBeastsOfMyth**는 "다섯 신수"라는 중국 신화 테마의 고급 슬롯 게임입니다.

**핵심 특수 기능:**

1. **MegaWay 시스템** (동적 릴 높이)
   - 매 스핀마다 각 릴의 높이가 2~7행 사이로 무작위로 변동합니다
   - 높이가 높을수록 당첨 조합이 더 많이 생성될 가능성이 높아집니다
   - 예: 일반적인 슬롯은 5x5 고정이지만, 이 게임은 스핀마다 릴 구조가 달라집니다

2. **와일드 선택 기능**
   - 프리스핀(무료 스핀) 진입 시 플레이어가 6가지 와일드 타입 중 하나를 선택합니다
   - 각 와일드마다 다른 배수(1배~5배)를 가지므로 전략적 선택이 가능합니다
   - 선택 후 프리스핀 중 해당 와일드만 계속 출현합니다

3. **프로그레시브 잭팟 미니게임**
   - 특정 심볼("재신" Caishen)이 화면에 가득 차면 미니게임 진입
   - 미니게임에서 적중하면 누적 잭팟(Major/Mega/Grand)을 획득합니다
   - 게임을 계속할수록 누적액이 커지는 상위 레벨 보너스입니다

#### 💻 개발자 관점: 기술 분석

**클래스 계층:**
```
Master_MegaWaySlot (상위 MegaWay 공통 기능)
    ↓
Master_FiveBeastsOfMyth (게임별 특수 구현)
    ├── SlotVariableFiveBeastsOfMyth (Variable)
    └── SlotStatusFiveBeastsOfMyth (Status)
```

**파일 구성:** 22개 파일
- `Master_FiveBeastsOfMyth.cs` - 게임 마스터 제어 클래스
- `SlotVariableFiveBeastsOfMyth.cs` - 게임 상태 데이터 (턴마다 변함)
- `SlotStatusFiveBeastsOfMyth.cs` - 게임 설정 데이터 (불변)
- `Panel_FiveBeastsOfMythReel.cs` - 릴 패널 확장 (MegaWay 높이 처리)
- `Panel_FiveBeastsOfMythMultipleEff.cs` - 배율 효과 연출
- 기타 UI 패널, 이펙트, 사운드 라이브러리

**고유 데이터 구조:**

```csharp
// SlotVariableFiveBeastsOfMyth.cs의 주요 배열
public int[] wildmul;              // 턴별 와일드 배수 (1~5)
public int[] randomFreeSpinNum;    // 턴별 추가 프리스핀 개수
public int[][] randomWildMul;      // 턴별 와일드 배수 리스트
public int[] remainselectnum;      // 턴별 남은 선택 횟수
public int[][] caishen;            // 턴별 재신 심볼 위치 (좌표 배열)
public int[] JackpotType;          // 턴별 잭팟 타입 (0=Major, 1=Mega, 2=Grand)
public long[] Prize;               // 턴별 당첨 잭팟액
```

**오버라이드 포인트:**

```csharp
// Master_FiveBeastsOfMyth.cs
protected override void InitVariable() {
    _variable = new SlotVariableFiveBeastsOfMyth();
}

protected override void InitStatus(BetInit data) {
    _status = new SlotStatusFiveBeastsOfMyth(data, slotRule, isTumble);
}

protected override BetInit ParseInitData(JToken result) {
    // 서버 Init 응답에서 6개 와일드 릴 세트(reelfreeselect0~5) 파싱
    return TR.TryParseJObject<SlotStatusFiveBeastsOfMyth.FiveLionsMWBetInit>(result);
}
```

**MakeSpe특info() 훅** (Variable 초기화 중):

```csharp
protected override bool MakeSpecialInfo(int turnIdx, BetResult value) {
    // 1. 와일드 배수 파싱
    if (_originResult["turn"][turnIdx]["mul"] != null)
        wildmul[turnIdx] = _originResult["turn"][turnIdx]["mul"].ToObject<int>();

    // 2. 재신 심볼 위치 파싱 (잭팟 미니게임 진입용)
    if (value.turn[turnIdx].isjackpot) {
        caishen[turnIdx] = _originResult["turn"][turnIdx]["caishen"].ToObject<int[]>();
        JackpotType[turnIdx] = _originResult["turn"][turnIdx]["jackpot"][0]["jackpottype"].ToObject<int>();
        Prize[turnIdx] = _originResult["turn"][turnIdx]["jackpot"][0]["prize"].ToObject<long>();
        return true;  // 잭팟 플래그
    }
    
    base.MakeSpecialInfo(turnIdx, value);
    return false;
}
```

**고유 이벤트 타입:**

```csharp
public enum eFiveBeastsOfMythSlotEventType {
    Select_FreeGame_in,           // 프리스핀 와일드 선택 팝업 열기
    Remain_FreeGames,             // 추가 프리스핀 획득 팝업
    ShowProgressiveJackpotMiniGame, // 재신 미니게임 시작
    ShowProgressiveJackpotResult,   // 미니게임 결과 표시
    PlayTitleLight,               // 타이틀 조명 효과
}
```

---

### A-2. HoneyBeeFestival (보너스 라운드 슬롯)

#### 📱 비개발자 관점: 게임 플레이 설명

**HoneyBeeFestival**은 "꿀벌 축제"라는 귀여운 곤충 테마의 슬롯 게임입니다.

**핵심 특수 기능:**

1. **프리스핀 진입 전 보너스 라운드**
   - 프리스핀이 확정되면 먼저 미니게임 보너스 라운드가 시작됩니다
   - 보너스에서 추가 프리스핀 개수를 획득할 수 있습니다
   - 보너스 종료 후 최종 프리스핀 개수로 본 게임이 시작됩니다

2. **특수 심볼 추적 시스템**
   - 각 스핀마다 특수 심볼(W2, W3, W5, S1 등)의 위치를 3차원 배열로 추적합니다
   - 턴별로 새로 등장한 심볼만 필터링하여 연출에 사용합니다
   - 심볼이 누적되면 피처(특수 기능)가 활성화됩니다

3. **W0→실제 심볼 치환 시스템**
   - W0는 프리스핀 진입 시 실제 당첨 심볼로 자동 변환됩니다
   - 플레이어는 W0의 정체를 알 수 없어 기대감과 서스펜스가 생깁니다

4. **Spine 애니메이션 기반 피처 구매 UI**
   - 피처 구매 버튼을 클릭하면 Spine 캐릭터 애니메이션과 함께 연출됩니다
   - 더 몰입감 있는 UI/UX를 제공합니다

#### 💻 개발자 관점: 기술 분석

**클래스 계층:**
```
Master_SlotGameBase (최상위 공통)
    ↓
Master_HoneyBeeFestival (게임별 특수 구현)
    ├── HoneyBeeFestivalVariable (Variable)
    └── HoneyBeeFestivalStatus (Status)
```

**파일 구성:** 23개 파일
- `Master_HoneyBeeFestival.cs` - 게임 마스터 제어
- `HoneyBeeFestivalVariable.cs` - 게임 상태 데이터
- `HoneyBeeFestivalStatus.cs` - 게임 설정 데이터
- `Panel_HBFBonusRound.cs` - 보너스 라운드 미니게임 UI
- `Panel_HBFBuyFeatureSpine.cs` - Spine 기반 피처 구매 UI
- 기타 연출 및 사운드 파일

**고유 데이터 구조:**

```csharp
// HoneyBeeFestivalVariable.cs의 주요 배열
public string[][][] resultSpecialSymbols;    // [턴][릴][행] 3차원 특수 심볼 배열
public List<List<string>> resultSpecialSymbolList;  // 턴별 특수 심볼 리스트
public int[] freerandom;                     // 보너스 미니게임 결과
public int[] sharejackpotchance;             // 턴별 잭팟 진입 확률
public int[] shareJackpotHit;                // 턴별 잭팟 적중 여부
public int[] jackpottype;                    // 턴별 잭팟 타입
public long[] prize;                         // 턴별 잭팟액
public string[] _gameReelEachTurn;          // 턴별 TOP (Normal/Free)
```

**오버라이드 포인트:**

```csharp
// Master_HoneyBeeFestival.cs - 매우 간단함 (상속이 충분)
protected override void InitStatus(BetInit data) {
    _status = new HoneyBeeFestivalStatus(data, slotRule, isTumble);
}

protected override void InitVariable() {
    _variable = new HoneyBeeFestivalVariable();
}
```

**MakeSpecialInfo() 훅:**

```csharp
protected override bool MakeSpecialInfo(int turnIdx, BetResult value) {
    // 1. 보너스 라운드 미니게임 결과 파싱
    if (value.turn[turnIdx].isfree) {
        if (_originResult["turn"][0]["freerandom"].ToObject<int[]>() != null) {
            freerandom = _originResult["turn"][0]["freerandom"].ToObject<int[]>();
        }
        
        // 2. W0 심볼 → 실제 심볼 치환 (프리스핀 진입 직전 턴)
        int[] symbolIndexes = value.turn[turnIdx - 1].symbols;
        for (int reelIdx = 0; reelIdx < Master_SlotGameBase.instance.Status.Width; reelIdx++) {
            for (int rowIdx = 0; rowIdx < Master_SlotGameBase.instance.Status.Height; rowIdx++) {
                if (_resultSymbolNames[turnIdx - 1][reelIdx][rowIdx] == "W0") {
                    // 심볼 인덱스로 실제 심볼명 조회
                    _resultSymbolNames[turnIdx - 1][reelIdx][rowIdx] = 
                        Master_SlotGameBase.instance.Status.Symbols[symbolIndexes[...]];
                }
            }
        }
    }

    // 3. 특수 심볼 추적 (3차원 배열 구성)
    sharejackpotchance[turnIdx] = _originResult["turn"][turnIdx]["sharejackpotchance"].ToObject<int>();
    
    // 4. 잭팟 처리
    if (value.turn[turnIdx].isjackpot) {
        shareJackpotHit[turnIdx] = _originResult["turn"][turnIdx]["sharejackpothit"].ToObject<int>();
        jackpottype[turnIdx] = _originResult["turn"][turnIdx]["jackpot"][0]["jackpottype"].ToObject<int>();
        prize[turnIdx] = _originResult["turn"][turnIdx]["jackpot"][0]["prize"].ToObject<long>();
        return true;  // 잭팟 플래그
    }
    
    _gameReelEachTurn[turnIdx] = value.turn[turnIdx].gamereel;
    base.MakeSpecialInfo(turnIdx, value);
    return false;
}
```

**특수 심볼 필터링 메서드:**

```csharp
/// 이번 턴에 새롭게 등장한 심볼만 필터링
public List<string> GetNewSpecialSymbolList(int turn, string symbolName) {
    List<string> newSymbolList = new List<string>();
    
    if (turn == 0) {
        newSymbolList = resultSpecialSymbolList[turn];
    } else {
        newSymbolList.AddRange(resultSpecialSymbolList[turn]);
        // 이전 턴 심볼 제거 (새로 등장한 것만)
        for (int i = 0; i < resultSpecialSymbolList[turn - 1].Count; i++) {
            newSymbolList.Remove(resultSpecialSymbolList[turn - 1][i]);
        }
    }
    
    return newSymbolList.Where(item => item.Contains(symbolName)).ToList();
}
```

**고유 이벤트 타입:**

```csharp
public enum eHBFSlotEventType {
    BONUS_START,              // 보너스 라운드 시작
    BONUS_END,                // 보너스 라운드 종료
    OnInitCharacterAction,    // 캐릭터 애니메이션 초기화
    OnPlayCharacterCenterAni, // 배수 심볼 전조 애니메이션
    OnMultiCharacterAction,   // 배수 심볼 연출
    ShowJackpot,              // 잭팟 당첨 연출
    ShowReelBurningBee,       // Wild 심볼 연출
}
```

---

### A-3. ThunderOfOlympus (텀블 + 배율 슬롯)

#### 📱 비개발자 관점: 게임 플레이 설명

**ThunderOfOlympus**는 "올림푸스의 번개"라는 그리스 신화 테마의 현대식 슬롯 게임입니다.

**핵심 특수 기능:**

1. **텀블(Cascade) 시스템**
   - 당첨된 심볼들이 화면에서 제거됩니다
   - 위의 심볼들이 중력에 의해 아래로 떨어집니다(낙하 애니메이션)
   - 새로운 심볼들이 위에서 떨어져 내려옵니다
   - 새로운 조합이 당첨되면 다시 제거되고, 이 과정이 반복됩니다
   - 한 스핀에 여러 번의 당첨을 경험할 수 있어 흥미로운 경험을 제공합니다

2. **배율 심볼(Multiplier)**
   - 특수 배율 심볼이 화면에 나타나면 당첨금에 2배, 3배, 5배 등을 곱합니다
   - 텀블이 진행되면서 여러 배율 심볼이 누적되어 엄청난 배수를 만들 수 있습니다
   - 예: 3배 + 5배 + 2배 = 최대 30배까지 배수 증대

3. **제우스(Zeus) 캐릭터 상호작용**
   - 특정 조건 충족 시 그리스 신 제우스가 무대에 나타납니다
   - 제우스가 번개를 내리쳐 심볼을 변환하거나 배율을 추가합니다
   - 게임에 드라마틱한 스토리텔링을 더합니다

#### 💻 개발자 관점: 기술 분석

**클래스 계층:**
```
Master_SlotGameBase (최상위 공통)
    ↓
Master_ThunderOfOlympus (게임별 특수 구현)
    ├── ThunderOfOlympusVariable (Variable)
    └── ThunderOfOlympusStatus (Status)
```

**파일 구성:** 19개 파일
- `Master_ThunderOfOlympus.cs` - 게임 마스터 제어
- `ThunderOfOlympusVariable.cs` - 게임 상태 데이터
- `ThunderOfOlympusStatus.cs` - 게임 설정 데이터
- `Panel_ThunderOfOlympusReel.cs` - 텀블 릴 패널 확장
- `Graphic_ThunderOfOlympusReel.cs` - 텀블 그래픽 처리
- 기타 제우스 이펙트 및 연출 파일

**고유 데이터 구조:**

```csharp
// ThunderOfOlympusVariable.cs
protected decimal[] _mulPrizeList;      // 턴별 배율 가중치(곱셈용)
protected long[][] _mulAmountList;      // 턴별 배율별 당첨금액 배열
                                        // [턴][심볼인덱스 * 릴개수 + 릴인덱스]
protected string[] _gameReelType;       // 턴별 릴 타입 (Normal/Free)
protected long[] _multiplySum;          // 턴별 누적 배율

// ThunderOfOlympusBetResult (서버 응답)
public decimal mulprize;                // 턴별 배율값
public long[] tb;                       // 턴별 배율별 당첨금액 (동적 계산)
public string gamereel;                 // 턴별 릴 상태
```

**오버라이드 포인트:**

```csharp
// Master_ThunderOfOlympus.cs
protected override void InitStatus(BetInit data) {
    _status = new ThunderOfOlympusStatus(data, slotRule, isTumble);
}

protected override void InitVariable() {
    _variable = new ThunderOfOlympusVariable();
}

// 중요: ThunderOfOlympus는 BetResult 구조가 고유하므로 파싱 오버라이드 필수
protected override BetResult ParseBetResult(JToken result) {
    BetResult temp = TR.TryParseJObject<ThunderOfOlympusBetResult>(result);
    temp.turn = (temp as ThunderOfOlympusBetResult).turn;
    return temp;
}
```

**MakeSpecialInfo() 훅:**

```csharp
protected override bool MakeSpecialInfo(int turnIdx, BetResult value) {
    ThunderOfOlympusBetResult newBetResult = (value as ThunderOfOlympusBetResult);
    
    // 1. 배율 데이터 파싱
    _mulPrizeList[turnIdx] = newBetResult.turn[turnIdx].mulprize;
    _mulAmountList[turnIdx] = newBetResult.turn[turnIdx].tb;  // long[] 배열
    
    // 2. 릴 타입 저장 (Normal/Free 구분)
    _gameReelType[turnIdx] = newBetResult.turn[turnIdx].gamereel;
    
    // 3. 누적 배율
    _multiplySum[turnIdx] = newBetResult.turn[turnIdx].summul;
    
    return base.MakeSpecialInfo(turnIdx, value);
}
```

**텀블 관련 메서드:**

```csharp
/// 텀블의 마지막 턴 판별 (FreeSpin 중 텀블 연출 종료용)
public override bool IsLastTumble() {
    bool isNormalSpin = CurrentSpinType() == eSpinType.Normal;
    bool isFreeSpin = CurrentSpinType() == eSpinType.FreeSpin;

    if (isNormalSpin) {
        return _istumble[_currentTurn] && _istumble.Length < _currentTurn + 1;
    } else if (isFreeSpin) {
        bool hasNextTurn = _istumble.Length > _currentTurn + 1;
        bool nextTurnIsFalse = hasNextTurn && !_istumble[_currentTurn + 1];
        return _istumble[_currentTurn] && hasNextTurn && nextTurnIsFalse;
    }
    return false;
}

/// 배율별 당첨금액 조회
public long GetMulAmount(int reelIdx, int symbolIdx, int reelCount) {
    return _mulAmountList[_currentTurn][symbolIdx * reelCount + reelIdx];
}
```

**텀블 플래그:**

```csharp
// Global_SlotVariable에서 상속
public bool[] _istumble;  // 턴별 텀블 여부 (true = 텀블 발생)

// Master_SlotGameBase에서 활용
public bool isTumble = false;  // 게임 초기화 시 설정
```

**고유 이벤트 타입:**

```csharp
public enum eThunderOfOlympusSlotEventType {
    GOOChangeIngameObj,      // 게임 오브젝트 변환
    OnTryZeusAction,         // 제우스 액션 시도
    OnInitZeusAction,        // 제우스 액션 초기화
    OnHideZeus,              // 제우스 숨기기
    OnUpdateMultiplySum,     // 배율 합계 업데이트
    OnShowHitAmount,         // 당첨금액 표시
}
```

---

## Part B: 신규 슬롯 게임 추가 완전 가이드

### 개요

Unity WebGL 슬롯 프레임워크에 신규 게임을 추가하려면 **8개의 체계적인 단계**를 따라야 합니다. 각 단계에서 필요한 클래스, 파일, 설정을 명확히 제시합니다.

---

### Step 1: 폴더 & 씬 생성

#### 1-1. 폴더 구조 생성

```
Assets/Slot/Slot_YourGameName/
├── 01. Scenes/
│   └── YourGameName.unity          # 메인 게임 씬
├── 02. Scripts/
│   ├── Master_YourGameName.cs
│   ├── YourGameNameVariable.cs
│   ├── YourGameNameStatus.cs
│   ├── Panel_YourGameNameReel.cs
│   └── ... (기타 게임별 UI 패널)
├── 03. Prefabs/
│   ├── YourGameNameSymbol.prefab
│   └── ... (기타 프리팹)
├── 04. Resources/
│   ├── Sprites/
│   ├── Spine/
│   └── Sounds/
└── 05. Animations/
    └── ... (애니메이션 클립)
```

#### 1-2. 씬 구조 (Hierarchy)

```
Canvas
├── Panel_BG
├── Panel_Reel (또는 Panel_YourGameNameReel - 게임별 확장)
│   ├── Reel_0
│   ├── Reel_1
│   ├── Reel_2
│   ├── Reel_3
│   └── Reel_4
├── Panel_SlotCommonUI
│   ├── WinArea
│   ├── TopUI
│   └── BottomUI
├── Panel_Popup
├── Panel_ScreenTransition
└── Master_YourGameName (게임 마스터, Monobehaviour)
    └── Global_Sound (AudioSource)
```

#### 1-3. Master 오브젝트 설정

```csharp
// 인스펙터에 지정할 항목:
- slot_number: 게임 번호 (e.g., 1 = 첫 번째 게임)
- has_select: bool (프리스핀 선택 기능 여부)
- isTumble: bool (텀블 기능 여부)
- horizontal_reel_count: int (가로 릴 개수, 0 = 없음)
- slotRule: eSlotRule (LineGame / WayGame / MegaWayGame)
- panel_reel: Panel_Reel (씬에서 할당)
- sound: Global_Sound (음성 라이브러리 할당)
```

---

### Step 2: Variable 클래스 작성

#### 2-1. 기본 Variable 클래스

```csharp
using Newtonsoft.Json.Linq;
using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot.YourGameName {
    /// <summary>
    /// 각 스핀마다 변하는 게임 상태 데이터를 저장합니다.
    /// 서버에서 받은 배팅 결과를 여기에 파싱하여 저장합니다.
    /// </summary>
    public class YourGameNameVariable : Global_SlotVariable {
        // (선택) 게임별 고유 배열들
        // 예: 특수 심볼 위치, 배율, 추가 프리스핀 등
        
        public override void Init(int turn = 0) {
            // 스핀마다 변수 초기화
            base.Init(turn);
        }
    }
}
```

#### 2-2. 고급 Variable 클래스 (특수 기능 포함)

만약 게임에 텀블, 배율, 특수 심볼 추적 등이 있다면:

```csharp
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Linq;
using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot.YourGameName {
    public class YourGameNameVariable : Global_FreespinVariable {  // 주의: FreeSpin이 있으면 상속
        // 게임 고유 데이터
        public int[] specialMultiplier;        // 배율 배열
        public string[][] specialSymbolPos;    // 특수 심볼 위치
        
        protected override void SetDataSize(BetResult value) {
            base.SetDataSize(value);
            
            // 턴 개수만큼 배열 할당
            specialMultiplier = new int[_totalTurnCount];
            specialSymbolPos = new string[_totalTurnCount][];
        }
        
        /// 서버 응답 데이터를 게임별 형식으로 파싱
        protected override bool MakeSpecialInfo(int turnIdx, BetResult value) {
            // JSON에서 게임별 필드 추출
            if (_originResult["turn"][turnIdx]["specialmul"] != null) {
                specialMultiplier[turnIdx] = 
                    _originResult["turn"][turnIdx]["specialmul"].ToObject<int>();
            }
            
            // 기본 로직 호출
            return base.MakeSpecialInfo(turnIdx, value);
        }
    }
}
```

#### 2-3. Variable 상속 계층 선택 기준

| 상황 | 상속할 클래스 |
|------|-------------|
| 기본 슬롯 (일반 스핀만) | `Global_SlotVariable` |
| 프리스핀이 있음 | `Global_FreespinVariable` |
| MegaWay 게임 | `Global_MegaWayVariable` |
| 텀블 + 특수 데이터 | `Global_FreespinVariable` (텀블은 Status에서 관리) |

---

### Step 3: Status 클래스 작성

#### 3-1. 기본 Status 클래스

```csharp
using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot.YourGameName {
    /// <summary>
    /// 게임의 불변 설정 데이터를 저장합니다.
    /// 서버 Init 응답에서 한 번만 로드되며, 그 후 변하지 않습니다.
    /// (릴 구조, 심볼 목록, 배팅 정보, 페이 테이블 등)
    /// </summary>
    public class YourGameNameStatus : Global_SlotStatus {
        // 대부분의 경우 기본 생성자만으로 충분합니다
        public YourGameNameStatus(
            BetInit data,           // 서버에서 받은 Init 데이터
            eSlotRule gameRule,     // LineGame / WayGame / MegaWayGame
            bool isTumble)          // 텀블 여부
            : base(data, gameRule, isTumble) {
        }
    }
}
```

#### 3-2. 고급 Status 클래스 (서버 응답 확장)

만약 서버 Init 응답에 게임별 추가 필드가 있다면:

```csharp
using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot.YourGameName {
    public class YourGameNameStatus : Global_SlotStatus {
        /// <summary>
        /// 서버 BetInit을 게임별로 확장한 클래스
        /// reelA, reelB 등 추가 릴이 있다면 여기에 정의합니다
        /// </summary>
        public class YourGameNameBetInit : BetInit {
            // 예: MegaWay 게임처럼 선택지별 릴이 여러 개
            public string[][] reelSelectA;
            public string[][] reelSelectB;
            // ... 더 필요한 필드들
        }
        
        public YourGameNameStatus(
            BetInit data,
            eSlotRule gameRule,
            bool isTumble)
            : base(data, gameRule, isTumble) {
        }
        
        // (필요시) 게임별 데이터 조회 메서드
        public string[][] GetSelectedReel(string selectName) {
            switch(selectName) {
                case "reelA":
                    return (_initData as YourGameNameBetInit).reelSelectA;
                case "reelB":
                    return (_initData as YourGameNameBetInit).reelSelectB;
                default:
                    return null;
            }
        }
    }
}
```

---

### Step 4: Master 클래스 작성

#### 4-1. 기본 Master 클래스

```csharp
using TEMP.Network;
using Newtonsoft.Json.Linq;
using UnityEngine;
using static TEMP.Slot.Global_SlotCommonData;

namespace TEMP.Slot.YourGameName {
    [DefaultExecutionOrder(-10000)]  // 다른 객체보다 먼저 초기화
    public class Master_YourGameName : Master_SlotGameBase {
        // 게임별 버전
        public static string slot_YourGameName_version = "0.0.1";

        protected override void Awake() {
            base.Awake();
            slot_version = slot_YourGameName_version;
        }

        /// Step 4-A: Variable 초기화
        protected override void InitVariable() {
            _variable = new YourGameNameVariable();
        }

        /// Step 4-B: Status 초기화
        protected override void InitStatus(BetInit data) {
            _status = new YourGameNameStatus(data, slotRule, isTumble);
        }

        /// Step 4-C: (선택) Init 데이터 파싱 커스터마이징
        /// 만약 Status에 확장된 BetInit이 있다면:
        protected override BetInit ParseInitData(JToken result) {
            // 기본: return TR.TryParseJObject<BetInit>(result);
            // 확장: return TR.TryParseJObject<YourGameNameStatus.YourGameNameBetInit>(result);
            return TR.TryParseJObject<BetInit>(result);
        }

        /// Step 4-D: (선택) Bet 결과 파싱 커스터마이징
        /// 만약 서버 응답이 특수 구조라면:
        protected override BetResult ParseBetResult(JToken result) {
            // 기본: return TR.TryParseJObject<BetResult>(result);
            // 예: return TR.TryParseJObject<YourGameNameBetResult>(result);
            return TR.TryParseJObject<BetResult>(result);
        }
    }
}
```

#### 4-2. Master 클래스 작성 체크리스트

```csharp
// ✓ 반드시 구현
1. public static string slot_YourGameName_version  // 게임 버전
2. protected override void Awake()                   // 버전 등록
3. protected override void InitVariable()            // Variable 클래스 지정
4. protected override void InitStatus()              // Status 클래스 지정

// ○ 선택 사항 (필요에 따라)
5. protected override BetInit ParseInitData()       // 커스텀 Init 구조
6. protected override BetResult ParseBetResult()    // 커스텀 결과 구조
7. protected override void SelectResponse()         // 선택 기능 (has_select=true)
```

---

### Step 5: Panel_Reel 확장 (게임별 연출)

#### 5-1. 기본 Reel 패널 (상속 없음)

```csharp
using UnityEngine;
using TEMP.Sound;

namespace TEMP.Slot.YourGameName {
    public class Panel_YourGameNameReel : Panel_Reel {
        // 대부분의 게임은 Panel_Reel을 그대로 사용합니다
        // 특별한 연출이 없다면 이 파일을 만들 필요가 없습니다
    }
}
```

#### 5-2. 커스텀 Reel 패널 (특수 연출 추가)

만약 게임에 특수 연출(배율 표시, 특수 심볼 강조 등)이 있다면:

```csharp
using UnityEngine;
using System.Collections;

namespace TEMP.Slot.YourGameName {
    public class Panel_YourGameNameReel : Panel_Reel {
        
        /// (선택) 게임별 특수 연출 필드
        [SerializeField]
        private GameObject multiplierEffect;  // 배율 이펙트
        
        [SerializeField]
        private SkeletonGraphic[] specialSymbolAnim;  // 특수 심볼 애니메이션
        
        /// Panel_Reel의 메서드 오버라이드 예시
        /// (게임별 연출을 추가하려면)
        
        /// 게임 시작 시 호출
        public override void Init(BetInit data) {
            base.Init(data);
            // 게임별 추가 초기화
            SetupSpecialEffects();
        }
        
        /// 스핀 완료 후 호출되는 당첨 연출
        /// (Panel_Reel에서 히트 결과 처리 직후)
        protected override IEnumerator OnEndAllReel() {
            // 게임별 특수 연출 (배율 표시 등)
            yield return StartCoroutine(ShowMultiplierEffect());
            
            // 기본 당첨 연출
            yield return StartCoroutine(base.OnEndAllReel());
        }
        
        /// 배율 이펙트 재생 코루틴
        private IEnumerator ShowMultiplierEffect() {
            if (Master_SlotGameBase.instance.Variable is YourGameNameVariable var) {
                int multiplier = var.GetCurrentMultiplier();
                if (multiplier > 1) {
                    multiplierEffect.SetActive(true);
                    // 배율값 텍스트 업데이트
                    multiplierEffect.GetComponentInChildren<TextMeshProUGUI>().text 
                        = "x" + multiplier.ToString();
                    
                    yield return new WaitForSeconds(2f);
                    multiplierEffect.SetActive(false);
                }
            }
            yield return null;
        }
        
        private void SetupSpecialEffects() {
            // 특수 이펙트 초기 설정
        }
    }
}
```

#### 5-3. Reel 패널 오버라이드 가능 메서드

```csharp
// Panel_Reel 내 주요 오버라이드 포인트

protected virtual void Init(BetInit data)
    // 게임 초기화 시 호출

protected virtual IEnumerator OnEndAllReel()
    // 모든 릴 정지 후 당첨 연출 루프

protected virtual void PlayDimAnimation()
    // 미당첨 심볼 DIM 처리

protected virtual IEnumerator WaitNextAutoSpin()
    // 오토스핀 간 대기 시간

protected virtual void OnTryBet()
    // 스핀 시작 직전
```

---

### Step 6: SoundLibrary 작성

#### 6-1. 게임별 사운드 라이브러리

```csharp
using TEMP.Sound;
using UnityEngine;

namespace TEMP.Slot.YourGameName {
    [RequireComponent(typeof(AudioSource))]
    public class SoundLibrary_YourGameName : SoundLibraryWithAmbient {
        
        [SerializeField] private AudioClip[] yourGameSoundClips;
        
        public override AudioClip[] GetClips() {
            // eSlot_Sound enum 순서와 일치하도록 배열 구성
            // 기본 순서: BGM, Normal SFX, BigWin, Popup, Share, 게임별 특수음
            
            return new AudioClip[] {
                // BGM (0~2)
                yourGameSoundClips[0],    // BGM_Stay
                yourGameSoundClips[1],    // BGM_Normal
                yourGameSoundClips[2],    // BGM_FreeGames
                
                // Normal SFX (3~17)
                yourGameSoundClips[3],    // SFX_NM_FreeGamesEnd
                yourGameSoundClips[4],    // SFX_NM_NormalCoinUp
                // ... (eSlot_Sound enum 모든 항목)
                
                // 게임별 특수 사운드 (필요시)
                yourGameSoundClips[18],   // 특수음 1
                yourGameSoundClips[19],   // 특수음 2
            };
        }
    }
}
```

#### 6-2. SoundLibrary 인스펙터 설정

```
// Unity Inspector에서:
1. Canvas 또는 Master 오브젝트에 컴포넌트 추가
2. "yourGameSoundClips" 배열 크기 설정 (20개 이상)
3. Resources/Audio에서 사운드 파일 할당
4. 인스펙터에서 순서대로 drag & drop

순서:
[0] BGM_Stay
[1] BGM_Normal
[2] BGM_FreeGames
[3] SFX_NM_FreeGamesEnd
[4] SFX_NM_NormalCoinUp
[5] SFX_NM_NormalCoinUpEnd
... (eSlot_Sound enum 순서대로)
```

---

### Step 7: 이벤트 타입 확장 (선택)

#### 7-1. 게임별 이벤트 enum 정의

만약 게임에 특수 연출 이벤트가 필요하다면:

```csharp
namespace TEMP.Slot.YourGameName {
    public enum eYourGameNameSlotEventType {
        // eSlotEventType.SlotEventTypeCount부터 시작
        None = eSlotEventType.SlotEventTypeCount,
        
        // 게임별 이벤트들
        OnSpecialMultiplier,      // 배율 심볼 등장
        OnFeatureStart,           // 피처 시작
        OnShowCharacterAction,    // 캐릭터 애니메이션
        OnBonusEnd,               // 보너스 종료
        
        // ... 더 필요한 이벤트들
    }
}
```

#### 7-2. 이벤트 호출

```csharp
// Master_YourGameName.cs에서
protected override bool MakeSpecialInfo(int turnIdx, BetResult value) {
    YourGameNameVariable var = _variable as YourGameNameVariable;
    
    if (var.GetCurrentMultiplier() > 1) {
        _event.CallEvent(
            (int)eYourGameNameSlotEventType.OnSpecialMultiplier,
            var.GetCurrentMultiplier()
        );
    }
    
    return base.MakeSpecialInfo(turnIdx, value);
}
```

#### 7-3. 이벤트 구독

```csharp
// UI 패널에서
protected virtual void Awake() {
    Master_SlotGameBase.instance.Event.RegisterEvent(
        (int)eYourGameNameSlotEventType.OnSpecialMultiplier,
        OnShowMultiplier
    );
}

private void OnShowMultiplier(int multiplier) {
    // 배율 UI 업데이트
    multiplierText.text = "x" + multiplier.ToString();
}
```

---

### Step 8: WebGL 빌드 설정 확인

#### 8-1. PlayerSettings 확인

```
Edit → Project Settings → Player
  ├─ Resolution and Presentation
  │  ├─ Full Screen: OFF
  │  ├─ Default Screen Width: 1920
  │  └─ Default Screen Height: 1080
  ├─ WebGL
  │  ├─ Memory Size: 512MB (필요시 1024)
  │  ├─ Data Caching: ON
  │  └─ Linker Target: WebAssembly
  └─ Graphics
     └─ Graphics APIs: WebGL 2.0
```

#### 8-2. 씬 빌드 설정

```
File → Build Settings
  ├─ Scenes In Build
  │  ├─ 0: StartScene.unity (로딩/초기화)
  │  └─ 1: YourGameName.unity (게임씬)
  └─ Platform: WebGL
     ├─ Compression Format: Disabled
     └─ Upload Progress: ON
```

#### 8-3. 리소스 폴더 확인

```
Assets/Resources/YourGameName/
├─ Sprites/       # 모든 심볼 이미지
├─ Spine/         # Spine 애니메이션 (있다면)
├─ Audio/         # 사운드 파일
├─ Fonts/         # 폰트 (필요시)
└─ Materials/     # 셰이더 (필요시)

⚠️ Resources 폴더 내 파일은 빌드에 자동으로 포함됩니다
```

#### 8-4. 빌드 명령어

```bash
# Unity CLI로 WebGL 빌드 (batchmode)
unity -projectPath "C:/Projects/YourGameName" \
  -executeMethod BuildScript.BuildWebGL \
  -buildTarget WebGL \
  -quit -batchmode

# BuildScript.BuildWebGL 예시 (Editor 폴더에 위치)
// BuildScript.cs
// using UnityEditor;
// public class BuildScript {
//     public static void BuildWebGL() {
//         BuildPipeline.BuildPlayer(
//             new[] { "Assets/Slot/Slot_YourGame/01. Scenes/YourGame.unity" },
//             "Builds/WebGL/YourGameName",
//             BuildTarget.WebGL,
//             BuildOptions.None
//         );
//     }
// }
```

---

## Part C: 체크리스트 & 테스트 포인트

### C-1. 신규 게임 추가 완전 체크리스트

#### 폴더/파일 생성
- [ ] `Assets/Slot/Slot_YourGameName/` 폴더 생성
- [ ] `02. Scripts/` 폴더 내 5개 파일 생성:
  - [ ] `Master_YourGameName.cs`
  - [ ] `YourGameNameVariable.cs`
  - [ ] `YourGameNameStatus.cs`
  - [ ] `Panel_YourGameNameReel.cs` (필요시)
  - [ ] `SoundLibrary_YourGameName.cs`
- [ ] `01. Scenes/YourGameName.unity` 생성
- [ ] `04. Resources/` 하위 폴더 생성

#### 코드 구현
- [ ] **Master 클래스**
  - [ ] `InitVariable()` 오버라이드
  - [ ] `InitStatus()` 오버라이드
  - [ ] `ParseInitData()` 오버라이드 (필요시)
  - [ ] `ParseBetResult()` 오버라이드 (필요시)
  - [ ] 게임 버전 상수 정의
- [ ] **Variable 클래스**
  - [ ] 올바른 부모 클래스 선택 (Global_SlotVariable / Global_FreespinVariable)
  - [ ] `SetDataSize()` 구현 (배열 할당)
  - [ ] `MakeSpecialInfo()` 구현 (서버 데이터 파싱)
- [ ] **Status 클래스**
  - [ ] 기본 생성자 구현
  - [ ] (필요시) BetInit 확장 클래스 정의

#### 씬 구성
- [ ] **Hierarchy 구성**
  - [ ] Master 오브젝트 + Monobehaviour 컴포넌트 추가
  - [ ] Panel_Reel 오브젝트 및 자식 Reel들
  - [ ] Panel_SlotCommonUI (기본 UI)
  - [ ] Global_Sound 연결
- [ ] **인스펙터 설정**
  - [ ] slot_number 지정
  - [ ] has_select, isTumble, slotRule 설정
  - [ ] panel_reel 할당
  - [ ] sound (SoundLibrary) 할당

#### 사운드 설정
- [ ] `SoundLibrary_YourGameName` 인스펙터 설정
  - [ ] 필요한 모든 사운드 파일 할당
  - [ ] eSlot_Sound enum 순서대로 배열 구성
  - [ ] Ambient 클립 할당 (필요시)

#### 리소스
- [ ] `Resources/YourGameName/Sprites/` - 모든 심볼 이미지 저장
- [ ] `Resources/YourGameName/Audio/` - 모든 사운드 파일 저장
- [ ] `Resources/YourGameName/Spine/` - Spine 애니메이션 저장 (필요시)

#### 빌드 설정
- [ ] Build Settings에 게임 씬 추가
- [ ] PlayerSettings 확인 (메모리, WebGL 2.0)
- [ ] Resources 폴더 내 모든 파일 최종 확인

---

### C-2. 게임 테스트 체크리스트

#### 기본 게임플레이
- [ ] **Initialization**
  - [ ] 게임 시작 시 서버에서 Init 데이터 정상 로드
  - [ ] Variable/Status 초기화 확인
  - [ ] 버전 정보 올바르게 표시
  
- [ ] **Spin & Result**
  - [ ] 스핀 버튼 동작
  - [ ] 릴 회전 애니메이션 정상 작동
  - [ ] 당첨 심볼 올바르게 표시
  - [ ] 당첨금액 계산 정확
  
- [ ] **Free Spin (있다면)**
  - [ ] 프리스핀 진입 조건 정상 작동
  - [ ] 프리스핀 카운트 표시 정확
  - [ ] 추가 프리스핀 획득 처리
  - [ ] 프리스핀 종료 후 정상 복귀

#### 특수 기능
- [ ] **게임별 특수 기능**
  - [ ] MegaWay: 릴 높이 변동 정상 작동
  - [ ] 텀블: 심볼 제거 및 낙하 애니메이션
  - [ ] 배율: 배율값 적용 및 표시 정확
  - [ ] 선택 기능: 선택 UI 표시 및 처리

#### UI/사운드
- [ ] **UI**
  - [ ] 모든 패널 정상 표시
  - [ ] 버튼 반응성
  - [ ] 텍스트 렌더링 정상
  - [ ] 이미지 로드 정상
  
- [ ] **Sound**
  - [ ] BGM 정상 재생
  - [ ] 스핀 SFX 정상 재생
  - [ ] 당첨 SFX 정상 재생
  - [ ] 음소거 토글 동작

#### WebGL 빌드
- [ ] **빌드 결과**
  - [ ] 빌드 완료 (에러 없음)
  - [ ] WebGL 빌드 결과 실행 가능
  - [ ] 브라우저 로드 시간 < 10초
  - [ ] 메모리 사용량 < 512MB

#### 네트워크
- [ ] **서버 통신**
  - [ ] Init 요청/응답 정상
  - [ ] Bet 요청/응답 정상
  - [ ] 타임아웃 처리 정상
  - [ ] 에러 응답 처리 정상

---

### C-3. 자주 하는 실수 & 해결법

#### ❌ 실수 1: Variable 초기화 오류

**증상:** "NullReferenceException: Object reference not set to an instance of an object"

**원인:** `InitVariable()`에서 Variable을 생성하지 않음

```csharp
// ❌ 잘못된 예
protected override void InitVariable() {
    // _variable = new YourGameNameVariable();  // 주석 처리됨!
}

// ✓ 올바른 예
protected override void InitVariable() {
    _variable = new YourGameNameVariable();
}
```

#### ❌ 실수 2: Status 상속 오류

**증상:** "Cannot cast from 'Global_SlotStatus' to 'YourGameNameStatus'"

**원인:** `InitStatus()`에서 잘못된 클래스 인스턴스화

```csharp
// ❌ 잘못된 예
protected override void InitStatus(BetInit data) {
    _status = new Global_SlotStatus(data, slotRule, isTumble);  // 기본 클래스 사용
}

// ✓ 올바른 예
protected override void InitStatus(BetInit data) {
    _status = new YourGameNameStatus(data, slotRule, isTumble);  // 게임별 클래스
}
```

#### ❌ 실수 3: 이벤트 등록 누락

**증상:** 특수 연출이 실행되지 않음

**원인:** 이벤트 구독 코드 누락 또는 이벤트 호출 코드 누락

```csharp
// ✓ 해결: Panel에서 이벤트 구독
protected virtual void Awake() {
    Master_SlotGameBase.instance.Event.RegisterEvent(
        eSlotEventType.HitEvent,
        OnHitAnimation
    );
}

private void OnHitAnimation() {
    // 당첨 연출 로직
}
```

#### ❌ 실수 4: 사운드 배열 순서 오류

**증상:** 사운드가 틀리게 재생됨 (기대와 다른 음성 재생)

**원인:** `SoundLibrary.GetClips()` 배열 순서가 `eSlot_Sound` enum과 맞지 않음

```csharp
// ✓ 올바른 매핑
eSlot_Sound.BGM_Stay           → clips[0]
eSlot_Sound.BGM_Normal         → clips[1]
eSlot_Sound.BGM_FreeGames      → clips[2]
eSlot_Sound.SFX_NM_FreeGamesEnd → clips[3]
// ... eSlot_Sound enum 순서대로 일대일 매칭
```

#### ❌ 실수 5: ParseBetResult() 오버라이드 누락

**증상:** 커스텀 응답 구조의 데이터가 로드되지 않음

**원인:** BetResult 구조가 특수하지만 `ParseBetResult()`를 오버라이드하지 않음

```csharp
// ✓ 커스텀 응답 구조가 있다면 반드시 오버라이드
public class ThunderOfOlympusBetResult : BetResult {
    [JsonProperty("turn")]
    public new ThunderOfOlympusTurnData[] turn;  // 커스텀 TurnData
}

// Master에서
protected override BetResult ParseBetResult(JToken result) {
    BetResult temp = TR.TryParseJObject<ThunderOfOlympusBetResult>(result);
    temp.turn = (temp as ThunderOfOlympusBetResult).turn;
    return temp;
}
```

---

### C-4. 디버깅 팁

#### 게임 로드 문제

```csharp
// 콘솔에서 확인할 로그
Debug.Log($"[Slot] Initializing {Master_SlotGameBase.instance.slot_number}");
Debug.Log($"[Slot] Variable Type: {_variable.GetType().Name}");
Debug.Log($"[Slot] Status Width: {_status.Width}, Height: {_status.Height}");
Debug.Log($"[Slot] Reel Count: {Master_SlotGameBase.instance.horizontal_reel_count}");
```

#### Variable 데이터 검증

```csharp
// MakeSpecialInfo()에서 파싱 확인
if (_originResult["turn"][turnIdx]["customfield"] != null) {
    Debug.Log($"[Slot] Turn {turnIdx} customfield: {_originResult["turn"][turnIdx]["customfield"]}");
    customArray[turnIdx] = _originResult["turn"][turnIdx]["customfield"].ToObject<int>();
} else {
    Debug.LogWarning($"[Slot] Turn {turnIdx} customfield is null!");
}
```

#### 이벤트 호출 추적

```csharp
// 게임별 이벤트가 정상 호출되는지 확인
_event.CallEvent((int)eYourGameNameSlotEventType.OnFeatureStart);
// 이벤트 수신 측
private void OnFeatureStart() {
    Debug.Log("[Slot] Feature Start Event Received!");
}
```

---

## 요약

신규 슬롯 게임을 추가하는 8가지 단계:

| 단계 | 작업 | 파일 수 | 주요 클래스 |
|------|------|--------|-----------|
| 1 | 폴더 & 씬 생성 | 1 scene | - |
| 2 | Variable 작성 | 1 | YourGameNameVariable |
| 3 | Status 작성 | 1 | YourGameNameStatus |
| 4 | Master 작성 | 1 | Master_YourGameName |
| 5 | Reel 패널 확장 | 1 (선택) | Panel_YourGameNameReel |
| 6 | SoundLibrary 작성 | 1 | SoundLibrary_YourGameName |
| 7 | 이벤트 확장 | - (선택) | eYourGameNameSlotEventType |
| 8 | WebGL 빌드 설정 | - | - |

**최소 필수 파일 수: 4개** (Master, Variable, Status, SoundLibrary)  
**권장 파일 수: 5~6개** (+ Panel_Reel, + 게임별 이벤트)  
**전체 폴더 파일 수: 15~25개** (UI, 이펙트, 아트 포함)

모든 파일은 **네임스페이스 일관성 유지**와 **상속 계층 구조 준수**를 따라야 합니다.
