function getUrlParams() {
    var params = {};
    window.location.search.replace(/[?&]+([^=&]+)=([^&]*)/gi, function (str, key, value) { params[key] = value; });
    return params;
}

function gameStart() {
    console.log("gameStart실행확인");
    var params = getUrlParams();

    const args = [
        params.memberCode, params.accessCode
    ]

    unityInstance.SendMessage('WebGLBridge', 'Login', args.join());
}

function getCurrentURL() {
    console.log("실행확인");

    var currentUrl = window.location.href;

    unityInstance.SendMessage('Master', 'LoadSceneFromUrl', currentUrl)
}


function OpenGameTab(link) {
    window.location.href = link;
    window.location.replace(link);
    window.open(link);
}

function gameEnd() {
    window.close();
}
