using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace TEMP.Network {
    public class Global_WebAPI {
        private enum eWebApiType {
            Post = 0,
            Get = 1,
        }

        private eWebApiType _apiType;

        private WWWForm _form;
        public WWWForm Form { get { return _form; } }

        private string _url;
        public string Url { get { return _url; } }

        private bool _isRetry = false;
        public bool IsRetry { get { return _isRetry; } }

        private int _retryCount = 0;
        public int RetryCount { get { return _retryCount; } }

        public Global_WebAPI(string url) {
            _url = url;
            _form = new WWWForm();
        }

        public Global_WebAPI AddField(string fieldName, int value) {
            _form.AddField(fieldName, value);
            return this;
        }

        public Global_WebAPI AddField(string fieldName, string value) {
            _form.AddField(fieldName, value);
            return this;
        }

        public Global_WebAPI AddField(string fieldName, List<int> value) {
            if (null == value) {
                Debug.LogError("null 로 된 field 를 넣을 수 없습니다! : " + fieldName);
                return this;
            }

            foreach (int field in value) {
                _form.AddField(fieldName, field);
            }

            return this;
        }


        public Global_WebAPI SendPostWebRequest() {
            _apiType = eWebApiType.Post;
            return this;
        }

        public Global_WebAPI SendGetWebRequest() {
            _apiType = eWebApiType.Get;
            return this;
        }

        public UnityWebRequest WebRequest() {
            switch (_apiType) {
                case eWebApiType.Post:
                    return UnityWebRequest.Post(_url, _form);
                case eWebApiType.Get:
                    return UnityWebRequest.Get(_url);
                default:
                    return null;
            }
        }

        public void SetRetry() {
            if (true == _isRetry) {
                _retryCount++;
                return;
            }

            _isRetry = true;
            AddField("retry", 1);
        }

        public void SetSuccessful() {
            if (false == _isRetry) { return; }

            _isRetry = false;
            _retryCount = 0;
        }
    }

}