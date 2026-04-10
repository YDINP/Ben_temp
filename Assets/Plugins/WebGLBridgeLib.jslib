mergeInto(LibraryManager.library, {
	OnDisconnected: function (code) {
		//!< Redirect or something.
		onDisconnected(code);
	},
	gameEnd: function () {
		gameEnd();
	},
	gameStart: function () {
		gameStart();
	},
	getCurrentURL: function () {
		getCurrentURL();
	},
	openBaccarat: function (info) {
		openBaccarat(UTF8ToString(info));
	},
	openGamePage: function (url, info) {
		openGamePage(UTF8ToString(url), UTF8ToString(info));
	},
	copyLink: function (text) {
		copyLink(UTF8ToString(text));
	},
	getUrlParams: function () {
		getUrlParams();
	},
	isMobileDevice: function () {
		return isMobileDevice();
	},
	startLoading: function () {
		startLoading();
	},
	sendLocalMessage: function (data) {
		sendLocalMessage(UTF8ToString(data));
	},
	checkInterentConnection: function () {
		return checkInterentConnection();
	},
	registerVisibilityChangeEvent: function () {
		document.addEventListener("visibilitychange", function () {
			SendMessage("WebGLBridge", "OnVisibilityChange", document.visibilityState);
		});
		if (document.visibilityState != "visible") SendMessage("WebGLBridge", "OnVisibilityChange", document.visibilityState);
	},
});
