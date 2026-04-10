//#region 환경 설정
// [뒤로가기 방지]
history.pushState(null, null, location.href);
window.onpopstate = function () {
    history.go(1);
}
//#endregion


//#region 상태 체크
//[현재 플랫폼이 모바일인지를 확인함]
function isMobileDevice() {
    var ua = window.navigator.userAgent.toLowerCase();
    var mobilePattern = /android|iphone|ipad|ipod/i;
    return ua.search(mobilePattern) !== -1 || (ua.indexOf("macintosh") !== -1 && "ontouchend" in document);
}

//[현재 주소를 반환함]
function getUrlParams() {
    var params = {};
    window.location.search.replace(/[?&]+([^=&]+)=([^&]*)/gi, function (str, key, value) { params[key] = value; });
    unityInstance.SendMessage('WebGLBridge', 'ReplayStart', params.value);
}

function openGamePage(url, info) {
    var link = url + "/index.html?value=" + info;
    window.open(link);
}

function InputSpaceBar() {
    unityInstance.SendMessage('WebGLBridge', 'InputSpacebar')
}

function copyLink(text) {
    console.log("Link : " + text);
    window.navigator.clipboard.writeText(text);
}

//[현재 인터넷 연결상태를 확인함]
function checkInterentConnection() {
    return navigator.onLine;
}

//[창이 포커스를 얻을 때]
window.addEventListener('focus', function () {
    unityInstance.SendMessage('WebGLBridge', "OnEnablePage");
    // RequestFullscreen();
});

//[창이 포커스를 잃을 때]
window.addEventListener('blur', function () {
    unityInstance.SendMessage('WebGLBridge', "OnDisablePage");
});

//#endregion

//#region 게임 접속
function startLoading() {
    document.querySelector("#unity-loading-bar").style.display = "none";
    document.querySelector("#unity-logo").style.display = "none";
    // RequestFullscreen();
}

function gameStart() {
    playingCheck = true;
    // RequestFullscreen();
}


function getCurrentURL() {
    var currentUrl = window.location.href;

    unityInstance.SendMessage('WebGLBridge', 'LoadSceneFromUrl', currentUrl);
}

function gameEnd() {
    ExitFullscreen();
    playingCheck = false;
    // window.close();
}

// [가로 세로 변경 이벤트]
window.addEventListener("resize", function () {
    if (window.matchMedia("(orientation: portrait)").matches) {
        // 세로 모드
        unityInstance.SendMessage('WebGLBridge', 'UpdateOrientation', 0);
    } else {
        // 가로 모드
        unityInstance.SendMessage('WebGLBridge', 'UpdateOrientation', 1);
    }
});
//#endregion

// iOS 체크 함수
function isiOS() {
    return /iPhone|iPad|iPod/i.test(navigator.userAgent);
}

// [풀스크린 변경]
function RequestFullscreen() {
    if (!isMobileDevice()) return;

    if (!playingCheck) return;

    // iOS일 경우 풀스크린 요청을 하지 않음
    if (isiOS()) {
        console.log("iOS에서는 requestFullscreen을 지원하지 않습니다.");
        return;
    }

    var canvas = document.getElementById("unity-container");
    if (canvas.requestFullscreen) {
        canvas.requestFullscreen();
    } else if (canvas.mozRequestFullScreen) { // Firefox
        canvas.mozRequestFullScreen();
    } else if (canvas.webkitRequestFullscreen) { // Chrome, Safari, and Opera
        canvas.webkitRequestFullscreen();
    } else if (canvas.msRequestFullscreen) { // IE/Edge
        canvas.msRequestFullscreen();
    }
}


// [풀스크린 해제]
function ExitFullscreen() {
    if (!isMobileDevice()) return;

    if (!playingCheck) return;

    // iOS일 경우 풀스크린 요청을 하지 않음
    if (isiOS()) {
        console.log("iOS에서는 requestFullscreen을 지원하지 않습니다.");
        return;
    }

    if (typeof document === 'undefined')
        return;
    if (document.exitFullscreen) {
        document.exitFullscreen();
    } else if (document.mozCancelFullScreen) { // Firefox
        document.mozCancelFullScreen();
    } else if (document.webkitExitFullscreen) { // Chrome, Safari, and Opera
        document.webkitExitFullscreen();
    } else if (document.msExitFullscreen) { // IE/Edge
        document.msExitFullscreen();
    }
}


//#region 테스트용
function ActFunc(name) {
    unityInstance.SendMessage('WebGLBridge', name);
}

function ActFunc(name, data) {
    unityInstance.SendMessage('WebGLBridge', name, data);
}

function emptyFunc() {
    console.log("빈 함수 실행 확인")
}

function GetGlobal_Data() {
    unityInstance.SendMessage('WebGLBridge', "Global_dataLog");
}

function webLog(text) {
    unityInstance.SendMessage('WebGLBridge', 'WebLog', text);
}
//#endregion
