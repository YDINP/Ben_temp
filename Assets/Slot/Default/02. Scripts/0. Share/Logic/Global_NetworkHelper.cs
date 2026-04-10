using TEMP.Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TEMP.Network {
    public class Global_NetworkHelper : MonoBehaviour {

        private static Global_NetworkHelper _instance;
        public static Global_NetworkHelper Instance {
            get {
                if (null == _instance) {
                    Debug.LogError("Global_NetworkHelper 가 초기화되기 전에 호출했습니다! 치명적입니다!");
                }

                return _instance;
            }
        }

        private Queue<TRForm> _trQueue = new Queue<TRForm>();
        private TRForm _peekTRform;
        private Coroutine _playRoutine = null;
        private Coroutine _timerRoutine = null;

        private void Awake() {
            _instance = this;
            //Application.logMessageReceived += OnLogCallback;
        }

        private void OnDestroy() {
            _instance = null;
        }
        //private void OnLogCallback(string condition, string stackTrace, LogType type) {
        //    switch (type) {
        //        case LogType.Assert:
        //        case LogType.Error:
        //        case LogType.Exception:
        //            // 이건 분명한 땜빵이다! 이 로그가 남는 원인이 뭔지 안다면 애초에 로그가 안남게 수정되어야한다.
        //            if (true == condition.Contains("Releasing render texture that is set as")) { return; }
        //            if (true == condition.Contains("UnityProjectNotLinked")) { return; }
        //            if (true == condition.Contains("<RI.Hid>")) { return; }
        //            if (true == condition.Contains("continue failure")) { return; }
        //            if (true == condition.Contains("No connect exist")) { return; }
        //            if (true == condition.Contains("Cannot open socket")) { return; }
        //            if (true == condition.Contains("Unable to load Firebase")) { return; }
        //            if (true == condition.Contains("To use Unity's dashboard services")) { return; }
        //            break;
        //    }
        //}

        public void AddTR(TRForm form) {
            _trQueue.Enqueue(form);
            PlayTR();
        }

        private void PlayTR() {

            if (null != _playRoutine) { return; }

            // 들고있는게 없으면 한개 가져온다.
            if (null == _peekTRform) {

                // 남은게 없으면 끝
                if (_trQueue.Count <= 0) {
                    return;
                }

                _peekTRform = _trQueue.Dequeue();

                // 들고왔는데 null이면 다음걸 본다.
                if (null == _peekTRform) {
                    PlayTR();
                    return;
                }
            }

            _playRoutine = StartCoroutine(TRPlayRoutine(_peekTRform));
        }

        private IEnumerator TRPlayRoutine(TRForm trForm) {
            yield return trForm._trRoutine;

            EndPlayRoutine();
        }

        private void EndPlayRoutine() {
            ClearRoutine();
            ClearForm();
            PlayTR();
        }

        private void ClearRoutine() {
            if (null != _playRoutine) {
                StopCoroutine(_playRoutine);
                _playRoutine = null;
            }

            if (null != _timerRoutine) {
                StopCoroutine(_timerRoutine);
                _timerRoutine = null;
            }
        }

        private void ClearForm() {
            _peekTRform = null;
        }
    }
}