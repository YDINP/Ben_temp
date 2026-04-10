using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TEMP.Slot {
    public class CameraScript : MonoBehaviour {
        Camera myCamera;
        int myHeight;
        public float size = 5.4f;
        public bool isFrameSetting;
        private float deltaTime;
        public Text t_frame;
        void Awake() {
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
#if !UNITY_WEBGL
            Application.targetFrameRate = 60;
#endif
            myCamera = GetComponent<Camera>();
        }
        void Start() {
            Setting();
        }
        void FixedUpdate() {
            //if (myHeight != Screen.height)
            Setting();
        }

#if UNITY_EDITOR
        void Update() {
            if (isFrameSetting) {
                if (isChangeScreen) {
                    t_frame.text = "Change Resolution";
                    isFrameSetting = false;
                } else {
                    deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
                    CheckFrame();
                }
            }
        }
#elif UNITY_STANDALONE_WIN
 //    private int lastWidth = 0;
 //    private int lastHeight = 0;
 
	//void Update() {
	//	 var width = Screen.width; 
	//	 var height = Screen.height;
 
	//	if (lastWidth != width) // if the user is changing the width
	//	{
	//		// update the height
	//		var heightAccordingToWidth = width / 9.0 * 16.0;
	//		Screen.SetResolution(width, (int)Mathf.Round((float)heightAccordingToWidth), false, 0);
	//	}
	//	else if (lastHeight != height) // if the user is changing the height
	//	{
	//		// update the width
	//		var widthAccordingToHeight = height / 16.0 * 9.0;
	//		Screen.SetResolution((int)Mathf.Round((float)widthAccordingToHeight), height, false, 0);
	//	}
	//	lastWidth = width;
	//	lastHeight = height;
	//}
#endif

        public void Setting() {
            //세로기준 
            //9 : 16 = 1.78 (1.7777)
            //3:4 = 0.75
            //2:1  = 2

#if UNITY_EDITOR
            if (Screen.height > Screen.width) {
                if (Master_SlotGameBase.instance.LockOrientation) return;

                if (((float)Screen.height / Screen.width) > 1.78) myCamera.orthographicSize = Screen.height / (float)Screen.width * size / 1.777f;
                else myCamera.orthographicSize = size;
            } else {
                float asepct = ((float)Screen.width / Screen.height);
                if (asepct > 0.5625 && asepct < 1.78)
                    myCamera.orthographicSize = (float)Screen.height / (float)Screen.width * size / 0.5625f;
                else
                    myCamera.orthographicSize = size;
            }
#else
            if (Screen.height > Screen.width) {
                if (Master_SlotGameBase.instance.LockOrientation) return;

                if (((float)Screen.height / Screen.width) > 1.78) myCamera.orthographicSize = Screen.height / (float)Screen.width * size / 1.777f;
                else myCamera.orthographicSize = size;
            } else {
                float asepct = ((float)Screen.width / Screen.height);
                if (asepct > 0.5625 && asepct < 1.78)
                    myCamera.orthographicSize = (float)Screen.height / (float)Screen.width * size / 0.5625f;
                else myCamera.orthographicSize = size;
            }
#endif
            myHeight = Screen.height;

        }


        bool isChangeScreen = false;
#if UNITY_EDITOR
        private void CheckFrame() {
            float msec = deltaTime * 1000.0f;
            float fps = 1.0f / deltaTime;
            string text = string.Format("{0:0.0} ms ({1:0.} fps)", msec, fps);
            t_frame.text = text;
            if (fps < 80) {
                isChangeScreen = true;
                Screen.SetResolution(1280, 720, true);
            }
        }
#endif
    }
}